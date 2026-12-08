using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using FFXIVClientStructs.Attributes;
using InteropGenerator.Runtime.Attributes;
using Pastel;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace CExporter;

public partial class Exporter {
    private static List<ProcessedEnum> _enums = [];
    private static List<ProcessedStruct> _structs = [];
    private static HashSet<ProcessingType> _processType = [];

    public static string PassString(int i) => i switch {
        1 => "First pass",
        2 => "Second pass",
        3 => "Third pass",
        4 => "Fourth pass",
        5 => "Fifth pass",
        6 => "Sixth pass",
        7 => "Seventh pass",
        8 => "Eighth pass",
        9 => "Ninth pass",
        10 => "Tenth pass",
        11 => "Eleventh pass",
        12 => "Twelfth pass",
        13 => "Thirteenth pass",
        14 => "Fourteenth pass",
        15 => "Fifteenth pass",
        16 => "Sixteenth pass",
        17 => "Seventeenth pass",
        18 => "Eighteenth pass",
        19 => "Nineteenth pass",
        _ => $"Pass {i}"
    };

    public static void ProcessTypes(bool quiet) {
        var havokTypes = ExporterStatics.GetHavokTypes();
        var xivTypes = ExporterStatics.GetXIVTypes();

        if (!quiet) {
            Console.WriteLine("::group::Discovered Info");
            Console.WriteLine($"Found {havokTypes.Length} havok types");
            Console.WriteLine($"Found {xivTypes.Length} xiv types");
        }


        var havokStructs = havokTypes.Where(t => t.IsStruct() && !t.IsGenericType && !t.IsFixedBuffer()).ToArray();
        var xivStructs = xivTypes.Where(t => t.IsStruct() && !t.IsGenericType && !t.IsFixedBuffer()).ToArray();

        if (!quiet) {
            Console.WriteLine($"Filtered havok to {havokStructs.Length} structs");
            Console.WriteLine($"Filtered xiv to {xivStructs.Length} structs");
            Console.WriteLine("::endgroup::");
        }


        var structs = xivStructs.Concat(havokStructs).ToArray();
        var now = DateTime.UtcNow;
        var count = 1;
        if (!quiet) {
            Console.WriteLine("::group::Processed Struct");
            Console.WriteLine($"{PassString(count)} with {structs.Length} structs and enum types");
        }


        foreach (var sStruct in structs) {
            ProcessType(sStruct, quiet);
        }

        if (!quiet) Console.WriteLine($"{PassString(count++)} took {DateTime.UtcNow - now:g}");

        now = DateTime.UtcNow;

        while (_processType.Count > 0) {
            if (!quiet) Console.WriteLine($"{PassString(count)} with {_processType.Count} structs and enum types");
            var tmp = _processType
                .Where(t => t.Type is { IsUnmanagedFunctionPointer: false, IsFunctionPointer: false } and not { Namespace: ExporterStatics.StdNamespacePrefix or ExporterStatics.StdHelperNamespacePrefix } || t.Type.Name.StartsWith("StdLinkedList"))
                .ToArray();
            _processType.Clear();
            foreach (var @struct in tmp) {
                ProcessType(@struct, quiet);
            }

            if (!quiet) Console.WriteLine($"{PassString(count++)} took {DateTime.UtcNow - now:g}");

            now = DateTime.UtcNow;
        }

        if (!quiet) {
            Console.WriteLine("::endgroup::");
            Console.WriteLine();
            Console.WriteLine($"Processed {_enums.Count} enums and {_structs.Count} structs");
            Console.WriteLine();
        }

    }

    public static (ProcessedStruct s, int c) ProcessStaticFunction(ProcessedStruct currentStruct)
    {
        var methods = currentStruct.StructType.GetMethods(ExporterStatics.StaticBindingFlags);
        foreach (var methodInfo in methods) {
            var staticAddress = methodInfo.GetCustomAttribute<StaticAddressAttribute>();
            if (staticAddress != null) {
                var name = methodInfo.Name;
                if (name.StartsWith("Get")) {
                    name = name[3..];
                }
                currentStruct.StaticMembers ??= [];
                currentStruct.StaticMembers = [.. currentStruct.StaticMembers,
                    new ProcessedStaticMembers {
                        Name = name,
                        Signature = staticAddress.Signature,
                        RelativeFollowOffsets = staticAddress.RelativeFollowOffsets,
                        IsPointer = staticAddress.IsPointer,
                        ReturnType = methodInfo.ReturnType.GetPointerType()
                    }];
            }
            var memberFunction = methodInfo.GetCustomAttribute<MemberFunctionAttribute>();
            if (memberFunction != null || staticAddress != null)
                _processType.Add(methodInfo.ReturnType);
            if (memberFunction == null) continue;
            var returnType = methodInfo.ReturnType;
            var pointerCount = 0;
            while (returnType.IsPointer()) {
                pointerCount++;
                returnType = returnType.GetPointerType();
            }
            string? overrideType = null;
            if (returnType is { Namespace: ExporterStatics.StdNamespacePrefix }) {
                (overrideType, var requiredTypes) = ProcessStdType(returnType);
                foreach (var requiredType in requiredTypes) {
                    _processType.Add(requiredType);
                }
                overrideType += new string('*', pointerCount);
            } else {
                overrideType = GetGenericTypeOverride(methodInfo.ReturnType);
            }
            var memberFunctionReturnType = new ProcessedMemberFunctionReturn(methodInfo.ReturnType, overrideType);
            if (methodInfo.GetCustomAttribute<CExporterExcelAttribute>() is not { } excelAttribute)
                _processType.Add(memberFunctionReturnType.Type);
            else
                memberFunctionReturnType.OverrideType = $"Component::Exd::Sheets::{excelAttribute.SheetName}*";
            currentStruct.StaticMemberFunctions ??= [];
            currentStruct.StaticMemberFunctions = [.. currentStruct.StaticMemberFunctions,
                new ProcessedMemberFunction {
                    MemberFunctionSignature = memberFunction.Signature,
                    MemberFunctionName = methodInfo.Name,
                    MemberFunctionReturnType = memberFunctionReturnType,
                    MemberFunctionParameters = methodInfo.GetParameters().Select(ProcessParameter).ToArray()
                }];
        }
        return (currentStruct, methods.Length);
    }

    public static (ProcessedStruct[] inlineStruct, (uint s, uint c)) ProcessStaticFunctionsInline(ProcessedStruct[] inlineStruct)
    {
        var membersCount = 0u;
        var structCount = 0u;
        for (var currentStructIndex = 0; currentStructIndex < inlineStruct.Length; currentStructIndex++) {
            var (s, c) = ProcessStaticFunction(inlineStruct[currentStructIndex]);
            inlineStruct[currentStructIndex] = s;
            structCount++;
            membersCount += (uint)c;
            if(inlineStruct[currentStructIndex].InlineStructs != null) {
                var (inline, (inlineCount, memberCount)) = ProcessStaticFunctionsInline(_structs[currentStructIndex].InlineStructs!);
                _structs[currentStructIndex].InlineStructs = inline;
                structCount += inlineCount;
                membersCount += memberCount;
            }
        }
        return (inlineStruct, (structCount, membersCount));
    }

    public static void ProcessStaticFunctions(bool quiet) {
        if (!quiet) Console.WriteLine("::group::Processed Struct Static Members");
        uint structCount = 0, members = 0;
        for (var currentStructIndex = 0; currentStructIndex < _structs.Count; currentStructIndex++) {
            var (s, c) = ProcessStaticFunction(_structs[currentStructIndex]);
            _structs[currentStructIndex] = s;
            structCount++;
            members += (uint)c;
            if(_structs[currentStructIndex].InlineStructs != null) {
                var (inline, (inlineCount, memberCount)) = ProcessStaticFunctionsInline(_structs[currentStructIndex].InlineStructs!);
                _structs[currentStructIndex].InlineStructs = inline;
                structCount += inlineCount;
                members += memberCount;
            }
        }

        if (!quiet) {
            Console.WriteLine("::endgroup::");
            Console.WriteLine("::group::Processed Struct 2nd pass");
        }
        var now = DateTime.UtcNow;
        var count = 1;
        var structsCount = _structs.Count;
        var enumsCount = _enums.Count;

        while (_processType.Count > 0) {
            if (!quiet) Console.WriteLine($"{PassString(count)} with {_processType.Count} structs and enum types");
            var tmp = _processType
                .Where(t => t.Type is { IsUnmanagedFunctionPointer: false, IsFunctionPointer: false })
                .ToArray();
            _processType.Clear();
            foreach (var @struct in tmp) {
                ProcessType(@struct, quiet);
            }

            if (!quiet) Console.WriteLine($"{PassString(count++)} took {DateTime.UtcNow - now:g}");

            now = DateTime.UtcNow;
        }
        if (!quiet) {
            Console.WriteLine("::endgroup::");
            Console.WriteLine();
            Console.WriteLine($"Processed {_enums.Count - enumsCount} enums and {_structs.Count - structsCount} structs");
            Console.WriteLine($"Processed {structCount} structs with {members} members");
            Console.WriteLine();
            Console.WriteLine($"Processed total {_enums.Count} enums and {_structs.Count} structs");
        }

    }

    public static void VerifyNoOverlap() {
        foreach (var processedStruct in _structs.Where(t => !t.IsUnion)) {
            var sizes = processedStruct.Fields.Select(t => new { StartOffset = t.FieldOffset, EndOffset = t.FieldOffset + t.FieldSize, Field = t.FieldName }).ToArray();
            foreach (var size in sizes) {
                var checks = sizes.Where(t => t != size && t.StartOffset <= size.StartOffset).ToArray();
                if (checks.Any(t => t.EndOffset > size.StartOffset && t.StartOffset != size.StartOffset))
                    ExporterStatics.ErrorList.Add($"Field overlap detected in {processedStruct.StructType.FixTypeName().Pastel(Color.MediumSlateBlue)} with field {size.Field.Pastel(Color.BlueViolet)}");
                if (size.StartOffset >= processedStruct.StructSize)
                    ExporterStatics.ErrorList.Add($"Field offset exceeds struct size in {processedStruct.StructType.FixTypeName().Pastel(Color.MediumSlateBlue)} with field {size.Field.Pastel(Color.BlueViolet)}");
                if (size.EndOffset > processedStruct.StructSize)
                    ExporterStatics.ErrorList.Add($"Field size exceeds struct size in {processedStruct.StructType.FixTypeName().Pastel(Color.MediumSlateBlue)} with field {size.Field.Pastel(Color.BlueViolet)}");
            }
        }
    }

    public static void VerifyNoNameOverlap(Dictionary<string, List<string>> check) {
        foreach (var processedStruct in _structs) {
            foreach (var processedStructField in processedStruct.Fields) {
                if (!check.TryGetValue(processedStruct.StructType.FixTypeName(), out var checkStrings)) continue;
                if (checkStrings.Contains(processedStructField.FieldName)) {
                    var structName = processedStruct.StructType.FixTypeName();
                    var fieldName = processedStructField.FieldName;
                    ExporterStatics.ErrorList.Add($"Field name overlap detected in {structName.Pastel(Color.MediumSlateBlue)} with field {fieldName.Pastel(Color.Red)} in data.yml {(structName + "_" + fieldName).Pastel(Color.BlueViolet)}");
                }
            }
        }
    }

    public static void ProcessDefinedVTables(DataDefinition def) {
        foreach (var c in def.classes) {
            if (c.Value == null || (c.Value.vfuncs == null || c.Value.vfuncs.Count == 0) && (c.Value.vtbls == null || c.Value.vtbls.Count == 0)) continue;
            var s = _structs.Find(s => s.StructTypeName == c.Key);
            if (s == null) continue;
            s.VirtualFunctions ??= [];
            if (c.Value.vfuncs == null) continue;
            foreach (var (index, name) in c.Value.vfuncs) {
                var offset = (int)index * 8;
                var vf = s.VirtualFunctions.FirstOrDefault(vf => vf.Offset == offset);
                ProcessedField[]? vparams = null;
                Type? vreturnType = null;
                if (name == "dtor") {
                    vreturnType = s.StructType.MakePointerType();
                    vparams = [
                        new ProcessedField{
                            FieldType = vreturnType, 
                            FieldName = "self",
                            Bits = [],
                            IsUnion = false,
                            UnionValues = [],
                            FieldOffset = -1
                        },
                        new ProcessedField{
                            FieldType = typeof(byte),
                            FieldName = "freeFlags",
                            Bits = [],
                            IsUnion = false,
                            UnionValues = [],
                            FieldOffset = -1
                        }
                    ];
                }
                if (vf == null)
                    s.VirtualFunctions = [.. s.VirtualFunctions, new() { VirtualFunctionName = name, Offset = offset, VirtualFunctionParameters = vparams, VirtualFunctionReturnType = vreturnType, VirtualFunctionReturnTypeOverride = null }];
                else if (vf.VirtualFunctionName != name)
                    ExporterStatics.WarningList.Add($"Virtual function name mismatch: {c.Key} vf#{index}, '{vf.VirtualFunctionName}' in CS, '{name}' in data.yml");
            }
        }
    }

    public static void VerifyDependencies() => ResolveFullDependencies();

    private static Dictionary<string, HashSet<string>> ResolveFullDependencies() {
        var structs = _structs.SelectMany(t => t.ChildrenAndSelf).DistinctBy(x => x.StructTypeName).ToFrozenDictionary(x => x.StructTypeName, x => x);
        var structToFullDeps = new Dictionary<string, HashSet<string>>();
        var resolving = new List<string>();

        foreach (var processedStruct in structs.Values)
            resolve(processedStruct);

        return structToFullDeps;

        HashSet<string> resolve(ProcessedStruct s) {
            if (structToFullDeps.TryGetValue(s.StructTypeName, out var deps))
                return deps;
            var cycleStart = resolving.IndexOf(s.StructTypeName);
            if (cycleStart >= 0) {
                var cycle = resolving.Skip(cycleStart).Append(s.StructTypeName).ToArray();
                var error = $"Cyclic type dependency detected: {string.Join(" -> ", cycle)}";
                if (!ExporterStatics.ErrorList.Contains(error)) ExporterStatics.ErrorList.Add(error);
                return [];
            }

            resolving.Add(s.StructTypeName);
            var fullDeps = s.DependencyNames.ToHashSet();
            foreach (var dependencyName in s.DependencyNames) {
                if (!structs.TryGetValue(dependencyName, out var dependency)) {
                    var error = $"Unable to resolve type dependency {dependencyName} referenced by {s.StructTypeName}";
                    if (!ExporterStatics.ErrorList.Contains(error)) ExporterStatics.ErrorList.Add(error);
                    continue;
                }

                fullDeps.UnionWith(resolve(dependency));
                if (dependency.StructType.DeclaringType is not null) {
                    var owner = dependency.StructType;
                    while (owner.DeclaringType is not null) owner = owner.DeclaringType;
                    var ownerName = owner.FixTypeName();
                    var sourceOwner = s.StructType;
                    while (sourceOwner.DeclaringType is not null) sourceOwner = sourceOwner.DeclaringType;
                    if (ownerName != sourceOwner.FixTypeName() && structs.TryGetValue(ownerName, out var ownerStruct)) {
                        fullDeps.Add(ownerName);
                        fullDeps.UnionWith(resolve(ownerStruct));
                    }
                }
            }
            resolving.RemoveAt(resolving.Count - 1);
            return structToFullDeps[s.StructTypeName] = fullDeps;
        }
    }

    [GeneratedRegex(@"[A-Za-z_]\w*(::[A-Za-z_]\w*)*")]
    private static partial Regex TypeNameRegex();

    // A nested type can't be forward declared in C++, so any reference to one (even through a pointer or a
    // function signature) needs the struct that declares it to be emitted first.
    private static void OrderByNestedTypeReferences(Dictionary<string, HashSet<string>> structToFullDeps) {
        var inlineOwners = new Dictionary<string, string>();
        var inlineTypes = _structs.SelectMany(t => t.ChildrenAndSelf.Skip(1)).Select(t => t.StructTypeName).ToHashSet();
        var topLevel = _structs.Where(t => !inlineTypes.Contains(t.StructTypeName)).ToArray();
        foreach (var owner in topLevel)
            foreach (var inline in owner.ChildrenAndSelf.Skip(1))
                inlineOwners.TryAdd(inline.StructTypeName, owner.StructTypeName);

        var topLevelNames = topLevel.Select(t => t.StructTypeName).ToHashSet();
        var dependencies = new Dictionary<string, HashSet<string>>();
        foreach (var s in topLevel) {
            var deps = new HashSet<string>();
            foreach (var dependency in structToFullDeps[s.StructTypeName])
                addDependency(dependency);
            foreach (var reference in s.ChildrenAndSelf.SelectMany(typeReferences))
                foreach (Match match in TypeNameRegex().Matches(reference))
                    if (inlineOwners.ContainsKey(match.Value)) addDependency(match.Value);
            dependencies[s.StructTypeName] = deps;

            void addDependency(string name) {
                if (inlineOwners.TryGetValue(name, out var owner)) name = owner;
                if (name != s.StructTypeName && topLevelNames.Contains(name)) deps.Add(name);
            }
        }

        // keeps the existing order wherever it already satisfies the dependencies
        var remaining = topLevel.ToList();
        var ordered = new List<ProcessedStruct>(_structs.Count);
        var emitted = new HashSet<string>();
        while (remaining.Count > 0) {
            var index = remaining.FindIndex(t => dependencies[t.StructTypeName].IsSubsetOf(emitted));
            if (index < 0) index = 0; // cyclic, the importer falls back to an opaque pointer for these
            ordered.Add(remaining[index]);
            emitted.Add(remaining[index].StructTypeName);
            remaining.RemoveAt(index);
        }
        ordered.AddRange(_structs.Where(t => inlineTypes.Contains(t.StructTypeName)));
        _structs = ordered;

        static IEnumerable<string> typeReferences(ProcessedStruct s) {
            foreach (var field in s.Fields) {
                foreach (var reference in fieldReferences(field))
                    yield return reference;
                if (field is not ProcessedFunctionField functionField) continue;
                yield return functionField.FunctionReturnType.FixTypeName();
                foreach (var reference in functionField.FunctionParameters.SelectMany(fieldReferences))
                    yield return reference;
            }
            foreach (var virtualFunction in s.VirtualFunctions ?? []) {
                if (virtualFunction.VirtualFunctionReturnType != null)
                    yield return virtualFunction.VirtualFunctionReturnTypeOverride ?? virtualFunction.VirtualFunctionReturnType.FixTypeName();
                foreach (var reference in (virtualFunction.VirtualFunctionParameters ?? []).SelectMany(fieldReferences))
                    yield return reference;
            }
        }

        static IEnumerable<string> fieldReferences(ProcessedField field) {
            if (field.FieldType.IsFunctionPointer || field.FieldType.IsUnmanagedFunctionPointer) yield break;
            yield return field.FieldTypeOverride ?? field.FieldType.FixTypeName();
            var templateArguments = field.FieldType.IsConstructedGenericType && !field.FieldType.IsStdDefiniton() && !field.FieldType.IsEnumCast()
                ? field.FieldType.GenericTypeArguments
                : field.FieldTypeOverrideTemplates ?? [];
            foreach (var templateArgument in templateArguments)
                yield return templateArgument.FixTypeName();
            foreach (var unionValue in field.UnionValues) {
                if (unionValue.FieldType.IsFunctionPointer || unionValue.FieldType.IsUnmanagedFunctionPointer) continue;
                yield return unionValue.FieldTypeOverride ?? unionValue.FieldType.FixTypeName();
            }
        }
    }

    public static void Write(DirectoryInfo dir) {
        // make sure we have all the dependencies for each struct before we write them
        var structToFullDeps = ResolveFullDependencies();
        _structs.Sort((a, b) => {
            var cmp = structToFullDeps[a.StructTypeName].Count.CompareTo(structToFullDeps[b.StructTypeName].Count);
            return cmp != 0 ? cmp : string.Compare(a.StructTypeName, b.StructTypeName, StringComparison.Ordinal);
        });

        OrderByNestedTypeReferences(structToFullDeps);

        void orderInlineStructs(ProcessedStruct parent) {
            if (parent.InlineStructs == null) return;
            parent.InlineStructs = [.. parent.InlineStructs
                .OrderBy(t => structToFullDeps[t.StructTypeName].Count)
                .ThenBy(t => t.StructTypeName, StringComparer.Ordinal)];
            foreach (var inlineStruct in parent.InlineStructs)
                orderInlineStructs(inlineStruct);
        }

        foreach (var s in _structs)
            orderInlineStructs(s);

        var serializer = new SerializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance)
            .WithTypeConverter(ProcessedStructConverter.Instance)
            .WithTypeConverter(ProcessedEnumConverter.Instance)
            .WithTypeConverter(ProcessedFieldConverter.Instance)
            .WithTypeConverter(ProcessedVirtualFunctionConverter.Instance)
            .WithTypeConverter(ProcessedMemberFunctionConverter.Instance)
            .Build();
        var yaml = serializer.Serialize(new YamlExport {
            Enums = [.. _enums],
            Structs = _structs.Select(t => t.FixOrder()).ToArray()
        });

        new FileInfo(Path.Join(dir.FullName, "structs.yml")).WriteFile(yaml);
    }

}
