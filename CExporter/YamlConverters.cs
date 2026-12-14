using System;
using System.Collections.Generic;
using System.Linq;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace CExporter;

internal static class EmitterExtensions {
    extension(IEmitter emitter) {
        public void BeginMapping() => emitter.Emit(new MappingStart());
        public void EndMapping() => emitter.Emit(new MappingEnd());

        public void BeginSequence(string key, bool flow = false) {
            emitter.Emit(new Scalar(key));
            emitter.Emit(new SequenceStart(null, null, true, flow ? SequenceStyle.Flow : SequenceStyle.Block));
        }

        public void EndSequence() => emitter.Emit(new SequenceEnd());

        public void Pair(string key, string value) {
            emitter.Emit(new Scalar(key));
            emitter.Emit(new Scalar(value));
        }

        public void Pair(string key, int value) => emitter.Pair(key, value.ToString());

        public void Pair(string key, bool value) => emitter.Pair(key, value ? "True" : "False");

        public void Sequence(string key, IEnumerable<string> values, bool flow = false) {
            emitter.BeginSequence(key, flow);
            foreach (var value in values)
                emitter.Emit(new Scalar(value));
            emitter.EndSequence();
        }
    }
}

public class ProcessedEnumConverter : IYamlTypeConverter {
    public bool Accepts(Type type) => type == typeof(ProcessedEnum);
    public object? ReadYaml(IParser parser, Type type, ObjectDeserializer rootDeserializer) => throw new NotImplementedException();
    public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer) {
        if (value is not ProcessedEnum e) return;
        emitter.BeginMapping();
        emitter.Pair("type", e.EnumType.FixTypeName());
        emitter.Pair("name", e.EnumName);
        emitter.Pair("underlying", e.UnderlyingType.FixTypeName());
        emitter.Pair("namespace", e.EnumNamespace);
        emitter.Pair("flags", e.IsFlags);
        emitter.Emit(new Scalar("values"));
        emitter.BeginMapping();
        foreach (var (key, val) in e.EnumValues) {
            emitter.Emit(new Scalar(AnchorName.Empty, TagName.Empty, key, ScalarStyle.DoubleQuoted, true, false));
            emitter.Emit(new Scalar(val));
        }
        emitter.EndMapping();
        emitter.EndMapping();
    }

    public static readonly IYamlTypeConverter Instance = new ProcessedEnumConverter();
}

public class ProcessedFieldConverter : IYamlTypeConverter {
    public bool Accepts(Type type) => type == typeof(ProcessedField);
    public object? ReadYaml(IParser parser, Type type, ObjectDeserializer rootDeserializer) => throw new NotImplementedException();
    public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer) {
        if (value is not ProcessedField f) return;
        emitter.BeginMapping();
        emitter.Pair("type", f.FieldType.IsFunctionPointer || f.FieldType.IsUnmanagedFunctionPointer
            ? "__fastcall"
            : f.FieldTypeOverride ?? f.FieldType.FixTypeName());
        emitter.Pair("name", f.FieldName);
        if (f.FieldOffset >= 0)
            emitter.Pair("offset", f.FieldOffset);
        if (f.Bits.Length > 0) {
            emitter.BeginSequence("bits");
            foreach (var bit in f.Bits) {
                emitter.BeginMapping();
                emitter.Pair("type", bit.Type.FixTypeName());
                emitter.Pair("offset", bit.Offset);
                emitter.Pair("size", bit.Size);
                emitter.Pair("name", bit.Name);
                emitter.EndMapping();
            }
            emitter.EndSequence();
        }
        if (f.IsBase)
            emitter.Pair("base", true);
        switch (f) {
            case ProcessedFunctionField func:
                emitter.Pair("return_type", func.FunctionReturnType.FixTypeName());
                emitter.BeginSequence("parameters");
                foreach (var p in func.FunctionParameters)
                    WriteNamedType(emitter, p.FieldTypeOverride ?? p.FieldType.FixTypeName(), p.FieldName);
                emitter.EndSequence();
                break;
            case ProcessedFixedField fix:
                emitter.Pair("size", fix.FixedSize);
                emitter.Pair("is_string", fix.FixedString);
                break;
        }
        if (f.IsUnion) {
            emitter.BeginSequence("union_values");
            foreach (var unionValue in f.UnionValues)
                WriteNamedType(emitter, unionValue.FieldTypeOverride ?? unionValue.FieldType.FixTypeName(), unionValue.FieldName);
            emitter.EndSequence();
        }
        // Std containers and other overrides get their arguments from FieldTypeOverrideTemplates.
        var templateArgs = f.FieldType.IsConstructedGenericType && !f.FieldType.IsStdDefiniton() && !f.FieldType.IsEnumCast()
            ? f.FieldType.GenericTypeArguments
            : f.FieldTypeOverrideTemplates ?? [];
        if (templateArgs.Length > 0)
            emitter.Sequence("template_args", templateArgs.Select(t => t.FixTypeName()), flow: true);
        emitter.EndMapping();
    }

    private static void WriteNamedType(IEmitter emitter, string type, string name) {
        emitter.BeginMapping();
        emitter.Pair("type", type);
        emitter.Pair("name", name);
        emitter.EndMapping();
    }

    public static readonly IYamlTypeConverter Instance = new ProcessedFieldConverter();
}

public class ProcessedStructConverter : IYamlTypeConverter {
    public bool Accepts(Type type) => type == typeof(ProcessedStruct);
    public object? ReadYaml(IParser parser, Type type, ObjectDeserializer rootDeserializer) => throw new NotImplementedException();
    public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer) {
        if (value is not ProcessedStruct s) return;
        emitter.BeginMapping();
        emitter.Pair("type", !string.IsNullOrWhiteSpace(s.StructTypeOverride) ? s.StructTypeOverride : s.StructType.FixTypeName());
        emitter.Pair("name", s.StructName);
        emitter.Pair("namespace", s.StructNamespace);
        emitter.Pair("union", s.IsUnion);
        if (s.StructSize > 1 || s.Fields.Length > 0)
            emitter.Pair("size", s.StructSize);
        emitter.BeginSequence("fields");
        foreach (var field in s.Fields)
            ProcessedFieldConverter.Instance.WriteYaml(emitter, field, field.GetType(), serializer);
        emitter.EndSequence();
        if (s.VirtualFunctionSize != 0)
            emitter.Pair("vtable_size", s.VirtualFunctionSize);
        if (s.VirtualFunctions != null) {
            emitter.BeginSequence("virtual_functions");
            foreach (var virtualFunction in s.VirtualFunctions.OrderBy(t => t.Offset))
                ProcessedVirtualFunctionConverter.Instance.WriteYaml(emitter, virtualFunction, virtualFunction.GetType(), serializer);
            emitter.EndSequence();
        }
        if (s.MemberFunctions.Length > 0) {
            emitter.BeginSequence("member_functions");
            foreach (var memberFunction in s.MemberFunctions)
                ProcessedMemberFunctionConverter.Instance.WriteYaml(emitter, memberFunction, memberFunction.GetType(), serializer);
            emitter.EndSequence();
        }
        if (s.StaticMembers != null) {
            emitter.BeginSequence("static_members");
            foreach (var staticMember in s.StaticMembers)
                ProcessedStaticMembersConverter.Instance.WriteYaml(emitter, staticMember, staticMember.GetType(), serializer);
            emitter.EndSequence();
        }
        if (s.StaticMemberFunctions != null) {
            emitter.BeginSequence("static_member_functions");
            foreach (var staticMemberFunction in s.StaticMemberFunctions)
                ProcessedMemberFunctionConverter.Instance.WriteYaml(emitter, staticMemberFunction, staticMemberFunction.GetType(), serializer);
            emitter.EndSequence();
        }
        if (s.TemplateTypes.Length > 0)
            emitter.Sequence("template_types", s.TemplateTypes, flow: true);
        if (s.InlineStructs != null) {
            emitter.BeginSequence("inline_structs");
            foreach (var inlineStruct in s.InlineStructs)
                Instance.WriteYaml(emitter, inlineStruct, inlineStruct.GetType(), serializer);
            emitter.EndSequence();
        }
        if (s.InlineEnums != null) {
            emitter.BeginSequence("inline_enums");
            foreach (var inlineEnum in s.InlineEnums)
                ProcessedEnumConverter.Instance.WriteYaml(emitter, inlineEnum, inlineEnum.GetType(), serializer);
            emitter.EndSequence();
        }
        if (s.IsSequential)
            emitter.Pair("is_sequential", s.IsSequential);
        emitter.EndMapping();
    }

    public static readonly IYamlTypeConverter Instance = new ProcessedStructConverter();
}

public class ProcessedMemberFunctionConverter : IYamlTypeConverter {
    public bool Accepts(Type type) => type == typeof(ProcessedMemberFunction);
    public object? ReadYaml(IParser parser, Type type, ObjectDeserializer rootDeserializer) => throw new NotImplementedException();
    public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer) {
        if (value is not ProcessedMemberFunction m) return;
        emitter.BeginMapping();
        emitter.Pair("signature", m.MemberFunctionSignature);
        emitter.Pair("return_type", m.MemberFunctionReturnType);
        emitter.Pair("name", m.MemberFunctionName);
        emitter.BeginSequence("parameters");
        foreach (var parameter in m.MemberFunctionParameters)
            ProcessedFieldConverter.Instance.WriteYaml(emitter, parameter, parameter.GetType(), serializer);
        emitter.EndSequence();
        emitter.EndMapping();
    }

    public static readonly IYamlTypeConverter Instance = new ProcessedMemberFunctionConverter();
}

public class ProcessedVirtualFunctionConverter : IYamlTypeConverter {
    public bool Accepts(Type type) => type == typeof(ProcessedVirtualFunction);
    public object? ReadYaml(IParser parser, Type type, ObjectDeserializer rootDeserializer) => throw new NotImplementedException();
    public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer) {
        if (value is not ProcessedVirtualFunction v) return;
        emitter.BeginMapping();
        emitter.Pair("name", v.VirtualFunctionName);
        emitter.Pair("offset", v.Offset);
        if (v.VirtualFunctionReturnType != null)
            emitter.Pair("return_type", v.VirtualFunctionReturnTypeOverride ?? v.VirtualFunctionReturnType.FixTypeName());
        if (v.VirtualFunctionParameters != null) {
            emitter.BeginSequence("parameters");
            foreach (var parameter in v.VirtualFunctionParameters)
                ProcessedFieldConverter.Instance.WriteYaml(emitter, parameter, parameter.GetType(), serializer);
            emitter.EndSequence();
        }
        emitter.EndMapping();
    }

    public static readonly IYamlTypeConverter Instance = new ProcessedVirtualFunctionConverter();
}

public class ProcessedStaticMembersConverter : IYamlTypeConverter {
    public bool Accepts(Type type) => type == typeof(ProcessedStaticMembers);
    public object? ReadYaml(IParser parser, Type type, ObjectDeserializer rootDeserializer) => throw new NotImplementedException();
    public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer) {
        if (value is not ProcessedStaticMembers s) return;
        emitter.BeginMapping();
        emitter.Pair("name", s.Name);
        emitter.Pair("signature", s.Signature);
        emitter.Sequence("relative_follow_offsets", s.RelativeFollowOffsets.Select(offset => offset.ToString()));
        emitter.Pair("is_pointer", s.IsPointer);
        emitter.Pair("return_type", s.ReturnType.FixTypeName());
        emitter.EndMapping();
    }

    public static readonly IYamlTypeConverter Instance = new ProcessedStaticMembersConverter();
}
