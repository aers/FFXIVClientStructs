using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using FFXIVClientStructs.Attributes;
using InteropGenerator.Runtime.Attributes;

namespace CExporter;

public partial class Exporter {
    private const string ExcelSheetNamespace = "Component::Exd::Sheets::";
    private const string StdTypePrefix = "Std";
    private static readonly FrozenDictionary<string, string> StdNameOverrides = new Dictionary<string, string> {
        ["std::unorderedmap"] = "std::unordered_map"
    }.ToFrozenDictionary();
    private static readonly string[] StdContainersHoldingPointers = ["Vector", "Span"];
    private static readonly string[] StdTreeWrapperFieldNames = ["WithOps", "Tree"];

    private static string ExcelSheetType(string sheetName, bool pointer = true) =>
        $"{ExcelSheetNamespace}{sheetName}{(pointer ? "*" : "")}";

    private static string StdMapIteratorType(Type nodePointerType) =>
        $"std::map<{string.Join(',', nodePointerType.GetGenericArguments()[0].GetGenericArguments().Select(t => t.FixTypeName()))}>::iterator";

    private static bool IsStdMapNodePointer(Type type) =>
        type is { Namespace: ExporterStatics.StdHelperNamespacePrefix, Name: "Node*" };

    private void ProcessType(ProcessingType type) {
        switch (PreProcessType(type)) {
            case ProcessedStruct s:
                AddOrMergeStruct(s);
                break;
            case ProcessedEnum e:
                AddEnum(e);
                break;
        }
    }

    private void AddOrMergeStruct(ProcessedStruct s) {
        var existingIndex = FindStructIndex(s.StructTypeName);
        if (existingIndex < 0) {
            AddStruct(s);
            return;
        }
        if (s.TemplateTypes.Length == 0 || _structs[existingIndex].TemplateTypes.Length != 0) return;

        var nonGeneric = _structs[existingIndex];
        s.Fields = [.. s.Fields.Where(field => !field.IsBase || field.FieldType != nonGeneric.StructType)];
        s.VirtualFunctions ??= nonGeneric.VirtualFunctions;
        s.VirtualFunctionSize = Math.Max(s.VirtualFunctionSize, nonGeneric.VirtualFunctionSize);
        s.MemberFunctions = [.. nonGeneric.MemberFunctions, .. s.MemberFunctions];
        var genericSelfType = $"{nonGeneric.StructTypeName}<{string.Join(", ", s.TemplateTypes)}>*";
        foreach (var virtualFunction in s.VirtualFunctions ?? []) {
            foreach (var parameter in virtualFunction.VirtualFunctionParameters ?? [])
                retargetSelf(parameter);
            if (isPointerToNonGeneric(virtualFunction.VirtualFunctionReturnType))
                virtualFunction.VirtualFunctionReturnTypeOverride = genericSelfType;
        }
        foreach (var memberFunction in s.MemberFunctions) {
            foreach (var parameter in memberFunction.MemberFunctionParameters)
                retargetSelf(parameter);
            if (isPointerToNonGeneric(memberFunction.MemberFunctionReturnType.Type))
                memberFunction.MemberFunctionReturnType.OverrideType = genericSelfType;
        }
        _structs[existingIndex] = s;

        bool isPointerToNonGeneric(Type? type) => type != null && type.IsPointer() && type.GetPointerType() == nonGeneric.StructType;

        void retargetSelf(ProcessedField parameter) {
            if (parameter.FieldName == "self" && isPointerToNonGeneric(parameter.FieldType))
                parameter.FieldTypeOverride = genericSelfType;
        }
    }

    private (string typeOverride, Type[] typeOverrideTemplates) ProcessStdType(Type fieldType) {
        var pointerCount = 0;
        while (fieldType.IsPointer()) {
            fieldType = fieldType.GetPointerType();
            pointerCount++;
        }
        var name = fieldType.Name[StdTypePrefix.Length..];
        if (name.Equals("BasicString", StringComparison.InvariantCultureIgnoreCase))
            throw new NotImplementedException("A non generic StdBasicString can't be exported.");
        var backtick = name.IndexOf('`');
        var stdName = ExporterStatics.StdCppNamespace + (backtick < 0 ? name : name[..backtick]).ToLower();
        // A pointer to std::string also becomes std::string.
        if (stdName == "std::string") return (stdName, []);
        stdName = StdNameOverrides.GetValueOrDefault(stdName, stdName);

        var holdsPointers = StdContainersHoldingPointers.Any(container => name.StartsWith(container, StringComparison.Ordinal));
        var templateArguments = fieldType.GenericTypeArguments.Select(argument => {
            var argumentPointerCount = 0;
            while (argument.IsPointer()) {
                argument = argument.GetPointerType();
                argumentPointerCount++;
            }

            if (argument is { Namespace: ExporterStatics.StdNamespacePrefix }) {
                var (typeOverride, requiredTypes) = ProcessStdType(argument);
                return (typeOverride: typeOverride + new string('*', argumentPointerCount), requiredTypes);
            }

            for (; argumentPointerCount > 0; argumentPointerCount--)
                argument = argument.MakePointerType();
            return (typeOverride: argument.FixTypeName(), requiredTypes: new[] { holdsPointers ? argument.MakePointerType() : argument });
        }).ToArray();
        if (stdName == "std::vector")
            templateArguments = [templateArguments[0]]; // std::vector can only have 1 template argument even tho allocator is optional in its ctor.
        return (
            $"{stdName}<{string.Join(',', templateArguments.Select(t => t.typeOverride))}>{new string('*', pointerCount)}",
            templateArguments.SelectMany(t => t.requiredTypes).ToArray());
    }

    private void QueueStdType(Type type, out string typeOverride, out Type[] requiredTypes) {
        (typeOverride, requiredTypes) = ProcessStdType(type);
        foreach (var requiredType in requiredTypes)
            _processType.Add(requiredType);
    }

    // Fields

    private ProcessedField ProcessField(FieldInfo field, int offset) {
        var fieldUsage = $"{field.DeclaringType!.FixTypeName()} {field.Name}";
        VerifyEnumCastSize(field.FieldType, fieldUsage);
        var fieldOffset = field.GetFieldOffset() - offset;
        return ProcessStdField(field, fieldOffset)
               ?? ProcessStdMapIteratorField(field, fieldOffset)
               ?? ProcessFunctionPointerField(field, fieldOffset, fieldUsage)
               ?? ProcessFixedBufferField(field, fieldOffset)
               ?? ProcessInlineArrayField(field, fieldOffset, fieldUsage)
               ?? ProcessExcelField(field, fieldOffset)
               ?? ProcessTypeForceField(field, fieldOffset)
               ?? ProcessBitField(field, fieldOffset)
               ?? ProcessPlainField(field, fieldOffset);
    }

    private ProcessedField? ProcessStdField(FieldInfo field, int fieldOffset) {
        if (field.FieldType is not { Namespace: ExporterStatics.StdNamespacePrefix } || field.FieldType.IsGenericTypeParameterOrPointer()) return null;
        // StdLinkedList and its fields stay as they are.
        var declaredInLinkedList = field.DeclaringType?.FullName!.Contains("StdLinkedList") ?? false;
        if (!field.FieldType.Name.StartsWith("StdLinkedList") && !declaredInLinkedList) {
            var (typeOverride, typeOverrideTemplates) = ProcessStdType(field.FieldType);
            return new ProcessedField {
                FieldType = field.FieldType,
                FieldOffset = fieldOffset,
                FieldName = field.Name,
                IsBase = field.IsDirectBase(),
                FieldTypeOverride = typeOverride,
                FieldTypeOverrideTemplates = typeOverrideTemplates
            };
        }
        _processType.Add(field.FieldType);
        return new ProcessedField {
            FieldType = field.FieldType,
            FieldOffset = fieldOffset,
            FieldName = field.Name,
            IsBase = field.IsDirectBase(),
            FieldTypeOverride = declaredInLinkedList ? null : "StdLinkedList",
            FieldTypeOverrideTemplates = declaredInLinkedList ? null : field.FieldType.GetGenericArguments()
        };
    }

    private static ProcessedField? ProcessStdMapIteratorField(FieldInfo field, int fieldOffset) {
        if (!IsStdMapNodePointer(field.FieldType)) return null;
        return new ProcessedField {
            FieldType = field.FieldType,
            FieldOffset = fieldOffset,
            FieldName = field.Name,
            IsBase = field.IsDirectBase(),
            FieldTypeOverride = StdMapIteratorType(field.FieldType)
        };
    }

    private ProcessedField? ProcessFunctionPointerField(FieldInfo field, int fieldOffset, string fieldUsage) {
        if (!field.FieldType.IsFunctionPointer && !field.FieldType.IsUnmanagedFunctionPointer) return null;
        _processType.Add(field.FieldType.GetFunctionPointerReturnType());
        return new ProcessedFunctionField {
            FieldType = field.FieldType,
            FieldOffset = fieldOffset,
            FieldName = field.Name,
            FunctionReturnType = field.FieldType.GetFunctionPointerReturnType(),
            FunctionParameters = field.FieldType.GetFunctionPointerParameterTypes().Select((parameter, i) => {
                VerifyEnumCastSize(parameter, $"{fieldUsage} parameter {i + 1}");
                _processType.Add(parameter);
                return new ProcessedField { FieldType = parameter, FieldOffset = -1, FieldName = $"a{i + 1}" };
            }).ToArray()
        };
    }

    private ProcessedField? ProcessFixedBufferField(FieldInfo field, int fieldOffset) {
        if (!field.FieldType.IsFixedBuffer()) return null;
        var size = field.FieldType.StructLayoutAttribute!.Size;
        var elementType = field.FieldType.GetFields()[0].FieldType;
        _processType.Add(elementType);
        if (elementType.IsBaseType())
            size /= elementType.SizeOf();
        var sheetName = elementType == typeof(nint) ? field.GetCustomAttribute<CExporterExcelAttribute>()?.SheetName : null;
        return new ProcessedFixedField {
            FieldType = elementType,
            FieldOffset = fieldOffset,
            FieldName = field.Name,
            FixedSize = size,
            FieldTypeOverride = sheetName == null ? null : ExcelSheetType(sheetName)
        };
    }

    private ProcessedField? ProcessInlineArrayField(FieldInfo field, int fieldOffset, string fieldUsage) {
        if (field.FieldType.GetCustomAttribute<InlineArrayAttribute>() is not { } inlineArray) return null;
        var elementType = field.FieldType.GetGenericArguments()[0];
        VerifyEnumCastSize(elementType, fieldUsage);
        var isString = field.GetCustomAttribute<FixedSizeArrayAttribute>()?.IsString ?? false;
        var sheetName = elementType == typeof(nint) ? field.GetCustomAttribute<CExporterExcelAttribute>()?.SheetName : null;
        var fieldOverrideType = sheetName == null ? null : ExcelSheetType(sheetName);
        Type[] requiredOverrideTypes = [];
        if (isString && elementType == typeof(byte))
            fieldOverrideType = "char";
        if (elementType.IsPointer() && elementType.GetPointerType() is { Namespace: ExporterStatics.StdNamespacePrefix } || elementType is { Namespace: ExporterStatics.StdNamespacePrefix })
            QueueStdType(elementType, out fieldOverrideType, out requiredOverrideTypes);
        else
            _processType.Add(elementType);
        return new ProcessedFixedField {
            FieldType = elementType,
            FieldOffset = fieldOffset,
            // _backingField becomes BackingField.
            FieldName = field.Name[1].ToString().ToUpper() + field.Name[2..],
            FixedSize = inlineArray.Length,
            FixedString = isString,
            FieldTypeOverride = fieldOverrideType,
            FieldTypeOverrideTemplates = requiredOverrideTypes
        };
    }

    private static ProcessedField? ProcessExcelField(FieldInfo field, int fieldOffset) {
        // The first field of an inline sheet row replaces the full row. Refer to ProcessFields.
        if (field.GetCustomAttribute<CExporterExcelBeginAttribute>() is { } excelBegin) {
            return new ProcessedField {
                FieldType = field.FieldType,
                FieldOffset = fieldOffset,
                FieldName = $"{excelBegin.SheetName}Sheet",
                FieldTypeOverride = ExcelSheetType(excelBegin.SheetName, pointer: false)
            };
        }
        if (field.GetCustomAttribute<CExporterExcelAttribute>() is { } excel) {
            return new ProcessedField {
                FieldType = field.FieldType,
                FieldOffset = fieldOffset,
                FieldName = field.Name,
                FieldTypeOverride = ExcelSheetType(excel.SheetName)
            };
        }
        return null;
    }

    private static ProcessedField? ProcessTypeForceField(FieldInfo field, int fieldOffset) {
        if (field.GetCustomAttribute<CExporterTypeForceAttribute>() is not { } typeForce) return null;
        return new ProcessedField {
            FieldType = field.FieldType,
            FieldOffset = fieldOffset,
            FieldName = field.Name,
            FieldTypeOverride = typeForce.TypeName,
            FieldTypeOverrideCheck = typeForce.DontCheck
        };
    }

    private ProcessedField? ProcessBitField(FieldInfo field, int fieldOffset) {
        var bitFields = field.GetBitFieldAttributes();
        if (bitFields.Length == 0) return null;
        var definedBits = bitFields.Select(attribute => {
            var attributeType = attribute.GetType();
            var size = (int)attributeType.GetProperty(nameof(BitFieldAttribute<byte>.Length))!.GetValue(attribute)!;
            _processType.Add(attributeType.GenericTypeArguments[0]);
            return new ProcessedBitField {
                Name = (string)attributeType.GetProperty(nameof(BitFieldAttribute<byte>.Name))!.GetValue(attribute)!,
                Offset = (int)attributeType.GetProperty(nameof(BitFieldAttribute<byte>.Index))!.GetValue(attribute)!,
                Size = size,
                Type = ExporterStatics.GetBestMatchFromSize(size)
            };
        }).OrderBy(bit => bit.Offset).ToArray();

        var bits = new List<ProcessedBitField>();
        foreach (var bit in definedBits) {
            if (bits.Count == 0 && bit.Offset != 0)
                bits.Add(unknownBits(0, bit.Offset));
            else if (bit.Offset == 0) {
                bits.Add(bit);
                continue;
            }
            var last = bits[^1];
            var gapStart = last.Offset + last.Size;
            if (gapStart != bit.Offset)
                bits.Add(unknownBits(gapStart, bit.Offset - gapStart));
            bits.Add(bit);
        }
        return new ProcessedField {
            FieldType = field.FieldType,
            FieldOffset = fieldOffset,
            FieldName = field.Name,
            IsBase = field.IsDirectBase(),
            Bits = [.. bits]
        };

        static ProcessedBitField unknownBits(int offset, int size) => new() {
            Name = $"UnkBits{offset}",
            Offset = offset,
            Size = size,
            Type = ExporterStatics.GetBestMatchFromSize(size)
        };
    }

    private ProcessedField ProcessPlainField(FieldInfo field, int fieldOffset) {
        _processType.Add(field.FieldType);
        return new ProcessedField {
            FieldType = field.FieldType,
            FieldOffset = fieldOffset,
            FieldName = field.Name,
            IsBase = field.IsDirectBase(),
            // template_args only covers generic structs held by value
            FieldTypeOverride = field.FieldType.IsPointer() ? GetGenericTypeOverride(field.FieldType) : null
        };
    }

    public ProcessedField[] ProcessFields(FieldInfo[] fields) {
        var fieldsToProcess = fields.Where(isExportedField).ToArray();
        while (fieldsToProcess is [var wrapper] && StdTreeWrapperFieldNames.Contains(wrapper.Name)) {
            fieldsToProcess = wrapper.FieldType.GetFields(ExporterStatics.BindingFlags).Where(isExportedField).ToArray();
        }

        // The [start, end) index ranges of fieldsToProcess to export.
        var ranges = new List<(int Start, int End)>();
        var isExcel = false;
        var currentField = 0;
        for (var i = 0; i < fieldsToProcess.Length; i++) {
            var field = fieldsToProcess[i];
            if (field.FieldType.ContainsGenericParameters && !field.FieldType.IsGenericTypeParameterOrPointer()) continue;
            if (field.GetCustomAttribute<CExporterForceAttribute>() != null)
                _processType.Add(field.FieldType);
            if (field.GetCustomAttribute<CExporterExcelBeginAttribute>() != null) {
                isExcel = true;
                ranges.Add((currentField, i + 1));
                continue;
            }
            if (field.GetCustomAttribute<CExporterExcelEndAttribute>() != null) {
                if (isExcel)
                    currentField = i + 1;
                isExcel = false;
            }
        }
        if (ranges.Count == 0) return fieldsToProcess.Select(f => ProcessField(f, 0)).ToArray();
        ranges.Add((currentField, fieldsToProcess.Length));
        return ranges.SelectMany(range => fieldsToProcess[range.Start..range.End].Select(f => ProcessField(f, 0))).ToArray();

        static bool isExportedField(FieldInfo field) =>
            !ExporterStatics.IgnoredTypeNames.Contains(field.Name)
            && field.GetCustomAttribute<ObsoleteAttribute>() == null
            && field.GetCustomAttribute<CExporterIgnoreAttribute>() == null
            && field.GetCustomAttribute<CExporterUnionAttribute>() == null;
    }

    // Parameters and return types

    private ProcessedField ProcessParameter(ParameterInfo parameter) {
        return ProcessParameter(
            parameter.ParameterType,
            parameter.Name!,
            $"{parameter.Member.DeclaringType!.FixTypeName()}::{parameter.Member.Name}",
            parameter.GetCustomAttribute<CExporterExcelAttribute>(),
            parameter.GetCustomAttribute<CExporterTypeForceAttribute>());
    }

    private ProcessedField ProcessVirtualParameter(Type parameter, int i, ParameterInfo[]? parameters, string functionUsage) {
        var parameterInfo = i == 0 ? null : parameters?[i - 1];
        var name = i == 0 ? "self" : parameterInfo?.Name ?? $"a{i + 1}";
        return ProcessParameter(
            parameter,
            name,
            functionUsage,
            parameter.GetCustomAttribute<CExporterExcelAttribute>(),
            parameterInfo?.GetCustomAttribute<CExporterTypeForceAttribute>());
    }

    private ProcessedField ProcessParameter(
        Type parameterType,
        string parameterName,
        string functionUsage,
        CExporterExcelAttribute? excelAttribute,
        CExporterTypeForceAttribute? typeForceAttribute) {
        VerifyEnumCastSize(parameterType, $"{functionUsage} parameter {parameterName}");
        string? typeOverride;
        Type[]? typeOverrideTemplates = null;

        if (parameterType is { Namespace: ExporterStatics.StdNamespacePrefix }) {
            (typeOverride, typeOverrideTemplates) = ProcessStdType(parameterType);
        } else if (IsStdMapNodePointer(parameterType)) {
            typeOverride = StdMapIteratorType(parameterType);
        } else if (excelAttribute != null) {
            typeOverride = ExcelSheetType(excelAttribute.SheetName);
        } else if (typeForceAttribute != null) {
            typeOverride = typeForceAttribute.TypeName;
        } else {
            typeOverride = GetGenericTypeOverride(parameterType);
            _processType.Add(parameterType);
        }

        return new ProcessedField {
            FieldType = parameterType,
            FieldOffset = -1,
            FieldName = parameterName,
            FieldTypeOverride = typeOverride,
            FieldTypeOverrideTemplates = typeOverrideTemplates
        };
    }

    private ProcessedMemberFunctionReturn ProcessReturnType(MethodInfo method, bool functionPointerAsInt64) {
        var returnType = method.ReturnType;
        string? overrideType = functionPointerAsInt64 && returnType.IsFunctionPointer ? "__int64" : null;
        var pointerCount = 0;
        var elementType = returnType;
        while (elementType.IsPointer()) {
            pointerCount++;
            elementType = elementType.GetPointerType();
        }
        if (elementType is { Namespace: ExporterStatics.StdNamespacePrefix }) {
            QueueStdType(elementType, out var stdType, out _);
            overrideType = stdType + new string('*', pointerCount);
        } else {
            overrideType ??= GetGenericTypeOverride(returnType);
        }

        var processedReturn = new ProcessedMemberFunctionReturn(returnType, overrideType);
        if (method.GetCustomAttribute<CExporterExcelAttribute>() is { } excelAttribute)
            processedReturn.OverrideType = ExcelSheetType(excelAttribute.SheetName);
        else
            _processType.Add(returnType);
        return processedReturn;
    }

    /// <summary>
    /// Builds the type name with its generic arguments for constructed non std generic structs (ex. hkArray&lt;hkQsTransformf&gt;*).
    /// <see cref="TypeExtensions.FixTypeName"/> drops the arguments as fields export them separately through template_args.
    /// </summary>
    private static string? GetGenericTypeOverride(Type type) {
        if (type.IsFunctionPointer || type.IsUnmanagedFunctionPointer) return null;
        var pointerCount = 0;
        while (type.IsPointer()) {
            if (type.IsPointer) type = type.GetElementType()!;
            else type = type.GenericTypeArguments[0];
            if (type.IsFunctionPointer || type.IsUnmanagedFunctionPointer) return null;
            pointerCount++;
        }
        if (!type.IsConstructedGenericType || type.IsStdDefiniton() || type.IsFixedBuffer() || type.IsEnumCast()) return null;
        var arguments = type.GenericTypeArguments.Select(t => GetGenericTypeOverride(t) ?? t.FixTypeName());
        return $"{type.FixTypeName()}<{string.Join(',', arguments)}>{new string('*', pointerCount)}";
    }

    // Types

    private object? PreProcessType(ProcessingType processingType) {
        var (type, overrideType) = processingType;
        if (type.IsFixedBuffer() || type.IsBaseType() || type.IsGenericTypeParameterOrPointer()) return null;
        while (type.IsPointer) type = type.GetElementType()!;
        while (type.IsGenericPointer()) type = type.GenericTypeArguments[0];

        if (type.IsEnumCast() || type.IsEnum) return ProcessEnum(type);
        if (type.IsStruct()) return ProcessStruct(type, overrideType);
        return null;
    }

    private ProcessedEnum? ProcessEnum(Type type) {
        if (_enumTypes.Contains(type)) return null;
        var isEnumCast = type.IsEnumCast();
        var enumType = isEnumCast ? type.GenericTypeArguments[0] : type;
        var backingType = isEnumCast ? type.GenericTypeArguments[1] : null;
        var processedEnum = new ProcessedEnum {
            EnumType = type,
            EnumName = isEnumCast ? type.GetEnumCastName() : type.Name,
            EnumNamespace = isEnumCast ? type.GetEnumCastNamespace() : type.GetNamespace(),
            IsFlags = enumType.GetCustomAttribute<FlagsAttribute>() != null,
            // An EnumCast does not include the values that the backing type cannot hold.
            EnumValues = enumType.GetFields()
                .Where(f => f.GetCustomAttribute<ObsoleteAttribute>() == null && f.FieldType == enumType && (backingType == null || backingType.FitsInBackingType(f.GetRawConstantValue()!)))
                .ToDictionary(f => f.Name, f => f.GetRawConstantValue()!.ToString()!)
        };

        _log.Info($"Processed {processedEnum.EnumNamespace.Replace(".", "::")}::{processedEnum.EnumName} with {processedEnum.EnumValues.Count} fields");
        return processedEnum;
    }

    private ProcessedStruct? ProcessStruct(Type type, string? overrideType) {
        var size = type.SizeOf();
        if (type.Name.Contains('`')) {
            type = type.GetGenericTypeDefinition();
        }
        var typeName = type.FixTypeName();
        var existingIndex = FindStructIndex(typeName);
        // The generic parameters of the declaring type are not template types of the nested type.
        var templateTypes = type.IsGenericTypeDefinition
            && !type.GetGenericArguments().GenericSequenceEqual(type.DeclaringType?.GetGenericArguments() ?? [])
                ? type.GetGenericArguments().Select(t => t.Name).ToArray()
                : [];
        // A generic definition of an existing non-generic struct continues. Refer to AddOrMergeStruct.
        if (existingIndex >= 0 && (templateTypes.Length == 0 || _structs[existingIndex].TemplateTypes.Length > 0))
            return null;
        if (overrideType != null && FindStructIndex(overrideType) >= 0) return null;

        // Do not change the order of these steps. It sets the order of the enums in the YAML.
        var virtualFunctions = ProcessVirtualFunctions(type, typeName, out var vtableSize);
        var memberFunctions = ProcessMemberFunctions(type);

        var fields = type.GetFields(ExporterStatics.BindingFlags).Where(t => !type.IsInheritance(t)).ToArray();
        // Union name -> (struct name -> fields). The struct name "" holds the direct members of the union.
        var unionInfoFields = fields.Where(t => t.GetCustomAttribute<ObsoleteAttribute>() == null && t.GetCustomAttribute<CExporterIgnoreAttribute>() == null && t.GetCustomAttribute<CExporterUnionAttribute>() != null)
            .GroupBy(t => t.GetCustomAttribute<CExporterUnionAttribute>()!.Union)
            .ToFrozenDictionary(t => t.Key, t => t.GroupBy(k => k.GetCustomAttribute<CExporterUnionAttribute>()!.Struct).OrderBy(k => k.Key).ToFrozenDictionary(k => k.Key, k => k.ToArray()));

        var nestedTypes = ((TypeInfo)type).DeclaredNestedTypes.Where(t => !ExporterStatics.IgnoredTypeNames.Contains(t.Name) && !t.Name.EndsWith("VirtualTable", StringComparison.Ordinal) && t.GetCustomAttribute<ObsoleteAttribute>() == null && t.GetCustomAttribute<CExporterIgnoreAttribute>() == null).ToArray();

        var processedFields = ProcessFields(fields);
        var inlineStructs = nestedTypes.Where(t => t.IsStruct()).Select(t => (ProcessedStruct?)PreProcessType(t)).OfType<ProcessedStruct>().ToArray();
        var inlineEnums = nestedTypes.Where(t => t.IsEnum).Select(t => (ProcessedEnum?)PreProcessType(t)).OfType<ProcessedEnum>().ToArray();
        var processedStruct = new ProcessedStruct {
            StructType = type,
            IsUnion = type.GetCustomAttribute<CExporterStructUnionAttribute>() != null,
            StructName = type.Name.IndexOf('`') != -1 ? type.Name[..type.Name.IndexOf('`')] : type.Name,
            StructNamespace = type.GetNamespace(),
            StructSize = size,
            VirtualFunctionSize = vtableSize,
            Fields = processedFields,
            VirtualFunctions = virtualFunctions,
            MemberFunctions = memberFunctions,
            StructTypeOverride = overrideType,
            TemplateTypes = templateTypes,
            InlineStructs = inlineStructs,
            InlineEnums = inlineEnums,
            IsSequential = type.StructLayoutAttribute?.Value == LayoutKind.Sequential,
            StaticMemberFunctions = null,
            StaticMembers = null,
        };

        foreach (var (unionName, unionInfos) in unionInfoFields)
            AddUnionField(processedStruct, type, typeName, unionName, unionInfos);

        _log.Info($"Processed {processedStruct.StructTypeName} with {processedStruct.Fields.Length + (processedStruct.VirtualFunctions?.Length ?? 0) + processedStruct.MemberFunctions.Length} fields and methods");
        return processedStruct;
    }

    private ProcessedVirtualFunction[]? ProcessVirtualFunctions(Type type, string typeName, out int vtableSize) {
        vtableSize = 0;
        var vtable = type.GetField("VirtualTable", ExporterStatics.BindingFlags)?.FieldType;
        if (vtable == null) return null;
        vtable = vtable.GetElementType()!;
        // The parameter names come from these methods.
        var methods = type.GetMethods(ExporterStatics.BindingFlags).Select(t => (t.Name, Parameters: t.GetParameters(), t.ReturnType)).ToArray();
        var virtualFunctions = vtable.GetFields(ExporterStatics.BindingFlags).Where(t => t.GetCustomAttribute<ObsoleteAttribute>() == null && t.GetCustomAttribute<CExporterIgnoreAttribute>() == null).Select(f => {
            var parameterTypes = f.FieldType.GetFunctionPointerParameterTypes();
            var returnType = f.FieldType.GetFunctionPointerReturnType();
            var method = methods.FirstOrDefault(t => t.Name == f.Name && t.Parameters.Length == parameterTypes.Length - 1);
            var methodParameters = method.Name != null && method.ReturnType == returnType ? method.Parameters : null;
            string? returnTypeOverride = null;
            if (returnType is { Namespace: ExporterStatics.StdNamespacePrefix })
                QueueStdType(returnType, out returnTypeOverride, out _);
            else
                _processType.Add(returnType);
            return new ProcessedVirtualFunction {
                VirtualFunctionName = f.Name.GetCorrectedName(),
                Offset = f.GetFieldOffset(),
                VirtualFunctionReturnType = returnType,
                VirtualFunctionParameters = parameterTypes.Select((p, i) => ProcessVirtualParameter(p, i, methodParameters, $"{typeName}::{f.Name}")).ToArray(),
                VirtualFunctionReturnTypeOverride = returnTypeOverride
            };
        }).ToArray();
        vtableSize = vtable.StructLayoutAttribute?.Size ?? vtableSize;
        return virtualFunctions;
    }

    private ProcessedMemberFunction[] ProcessMemberFunctions(Type type) {
        // The generated MemberFunctionPointers struct is in the type that declares the functions.
        var memberFunctionClass = type.GetMember("MemberFunctionPointers", ExporterStatics.BindingFlags).FirstOrDefault()?.DeclaringType;
        if (memberFunctionClass == null) return [];
        var memberFunctions = new List<ProcessedMemberFunction>();
        foreach (var method in memberFunctionClass.GetMethods(ExporterStatics.BindingFlags).Where(t => t.GetCustomAttribute<ObsoleteAttribute>() == null && t.GetCustomAttribute<CExporterIgnoreAttribute>() == null)) {
            var memberFunctionAddress = method.GetCustomAttribute<MemberFunctionAttribute>();
            if (memberFunctionAddress == null) continue;
            var returnType = ProcessReturnType(method, functionPointerAsInt64: true);
            memberFunctions.Add(new ProcessedMemberFunction {
                MemberFunctionSignature = memberFunctionAddress.Signature,
                MemberFunctionName = method.Name.GetCorrectedName(),
                MemberFunctionReturnType = returnType,
                MemberFunctionParameters = [
                    new ProcessedField {
                        FieldTypeOverride = memberFunctionClass.FixTypeName() + "*",
                        FieldType = memberFunctionClass,
                        FieldOffset = -1,
                        FieldName = "self"
                    },
                    .. method.GetParameters().Select(ProcessParameter)]
            });
        }
        return [.. memberFunctions];
    }

    private void AddUnionField(ProcessedStruct processedStruct, Type type, string typeName, string unionName, FrozenDictionary<string, FieldInfo[]> unionInfos) {
        var unionStructMembers = new List<ProcessedFieldUnion>();
        if (unionInfos.Count > 1) {
            foreach (var unionStructName in unionInfos.Keys.Where(t => t != "")) {
                var structFields = unionInfos[unionStructName];
                var offsetStart = structFields[0].GetCustomAttribute<FieldOffsetAttribute>()!.Value;
                var unionStructType = $"{type.GetNamespace().Replace(".", "::")}::{type.Name}_union_{unionStructName}";
                AddStruct(new ProcessedStruct {
                    MemberFunctions = [],
                    StructName = $"{type.Name}_union_{unionStructName}",
                    StructNamespace = type.GetNamespace(),
                    StructSize = unionInfos[""][0].FieldType.SizeOf(),
                    StructType = type,
                    TemplateTypes = [],
                    VirtualFunctionSize = 0,
                    StructTypeOverride = unionStructType,
                    Fields = structFields.Select(t => ProcessField(t, offsetStart)).ToArray(),
                    IsUnion = false,
                    InlineStructs = null,
                    InlineEnums = null,
                    IsSequential = false,
                    StaticMemberFunctions = null,
                    StaticMembers = null,
                    VirtualFunctions = null,
                    IsUnionHelper = true,
                });
                unionStructMembers.Add(new ProcessedFieldUnion {
                    FieldType = structFields[0].FieldType,
                    FieldName = unionStructName,
                    FieldTypeOverride = unionStructType
                });
            }
        }

        var unionFields = unionInfos[""];
        var unionMembers = unionFields.Select(unionField => {
            VerifyEnumCastSize(unionField.FieldType, $"{typeName} {unionField.Name}");
            string? typeOverride = null;
            Type[] typeOverrideTemplates = [];
            if (unionField.FieldType is { Namespace: ExporterStatics.StdNamespacePrefix })
                QueueStdType(unionField.FieldType, out typeOverride, out typeOverrideTemplates);
            else
                _processType.Add(unionField.FieldType);
            return new ProcessedFieldUnion {
                FieldName = unionField.Name,
                FieldType = unionField.FieldType,
                FieldTypeOverride = typeOverride,
                FieldTypeOverrideTemplates = typeOverrideTemplates
            };
        }).ToArray();

        processedStruct.Fields = [.. processedStruct.Fields, new ProcessedField {
            FieldName = unionName,
            FieldOffset = unionFields[0].GetCustomAttribute<FieldOffsetAttribute>()!.Value,
            FieldType = unionFields[0].FieldType,
            IsUnion = true,
            UnionValues = [.. unionMembers, .. unionStructMembers],
            FieldTypeOverrideTemplates = unionMembers.SelectMany(t => t.FieldTypeOverrideTemplates!).ToArray()
        }];
    }
}
