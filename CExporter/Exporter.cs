using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using InteropGenerator.Runtime.Attributes;
using Pastel;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace CExporter;

public partial class Exporter {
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

    public void ProcessTypes() {
        var havokTypes = ExporterStatics.GetHavokTypes();
        var xivTypes = ExporterStatics.GetXIVTypes();

        _log.BeginGroup("Discovered Info");
        _log.Info($"Found {havokTypes.Length} havok types");
        _log.Info($"Found {xivTypes.Length} xiv types");

        var havokStructs = havokTypes.Where(t => t.IsStruct() && !t.IsGenericType && !t.IsFixedBuffer()).ToArray();
        var xivStructs = xivTypes.Where(t => t.IsStruct() && !t.IsGenericType && !t.IsFixedBuffer()).ToArray();

        _log.Info($"Filtered havok to {havokStructs.Length} structs");
        _log.Info($"Filtered xiv to {xivStructs.Length} structs");
        _log.EndGroup();

        var structs = xivStructs.Concat(havokStructs).ToArray();
        _log.BeginGroup("Processed Struct");
        _log.Info($"{PassString(1)} with {structs.Length} structs and enum types");
        var passTimer = Stopwatch.StartNew();
        foreach (var sStruct in structs) {
            ProcessType(sStruct);
        }
        _log.Info($"{PassString(1)} took {passTimer.Elapsed:g}");

        ProcessQueuedTypes(firstPass: 2, IsExportedFromStructs);
        _log.EndGroup();
        _log.Info();
        _log.Info($"Processed {_enums.Count} enums and {_structs.Count} structs");
        _log.Info();
    }

    private static bool IsExportedFromStructs(ProcessingType type) =>
        type.Type is { IsUnmanagedFunctionPointer: false, IsFunctionPointer: false } and not { Namespace: ExporterStatics.StdNamespacePrefix or ExporterStatics.StdHelperNamespacePrefix }
        || type.Type.Name.StartsWith("StdLinkedList");

    private static bool IsExportedFromStaticFunctions(ProcessingType type) =>
        type.Type is { IsUnmanagedFunctionPointer: false, IsFunctionPointer: false };

    private void ProcessQueuedTypes(int firstPass, Func<ProcessingType, bool> shouldProcess) {
        for (var pass = firstPass; _processType.Count > 0; pass++) {
            _log.Info($"{PassString(pass)} with {_processType.Count} structs and enum types");
            var passTimer = Stopwatch.StartNew();
            var queued = _processType.Where(shouldProcess).ToArray();
            _processType.Clear();
            foreach (var type in queued) {
                ProcessType(type);
            }
            _log.Info($"{PassString(pass)} took {passTimer.Elapsed:g}");
        }
    }

    public void ProcessStaticFunctions() {
        _log.BeginGroup("Processed Struct Static Members");
        uint structCount = 0, members = 0;
        foreach (var processedStruct in _structs) {
            collect(processedStruct);
        }
        _log.EndGroup();

        _log.BeginGroup("Processed Struct 2nd pass");
        var structsCount = _structs.Count;
        var enumsCount = _enums.Count;
        ProcessQueuedTypes(firstPass: 1, IsExportedFromStaticFunctions);
        _log.EndGroup();
        _log.Info();
        _log.Info($"Processed {_enums.Count - enumsCount} enums and {_structs.Count - structsCount} structs");
        _log.Info($"Processed {structCount} structs with {members} members");
        _log.Info();
        _log.Info($"Processed total {_enums.Count} enums and {_structs.Count} structs");

        void collect(ProcessedStruct processedStruct) {
            members += (uint)CollectStaticFunctions(processedStruct);
            structCount++;
            foreach (var inlineStruct in processedStruct.InlineStructs ?? [])
                collect(inlineStruct);
        }
    }

    private int CollectStaticFunctions(ProcessedStruct currentStruct) {
        if (currentStruct.IsUnionHelper) return 0;
        var methods = currentStruct.StructType.GetMethods(ExporterStatics.StaticBindingFlags);
        var staticMembers = new List<ProcessedStaticMembers>();
        var staticMemberFunctions = new List<ProcessedMemberFunction>();
        foreach (var methodInfo in methods) {
            var staticAddress = methodInfo.GetCustomAttribute<StaticAddressAttribute>();
            if (staticAddress != null) {
                staticMembers.Add(new ProcessedStaticMembers {
                    Name = methodInfo.Name.StartsWith("Get") ? methodInfo.Name[3..] : methodInfo.Name,
                    Signature = staticAddress.Signature,
                    RelativeFollowOffsets = staticAddress.RelativeFollowOffsets,
                    IsPointer = staticAddress.IsPointer,
                    ReturnType = methodInfo.ReturnType.GetPointerType()
                });
            }
            var memberFunction = methodInfo.GetCustomAttribute<MemberFunctionAttribute>();
            if (memberFunction != null || staticAddress != null)
                _processType.Add(methodInfo.ReturnType);
            if (memberFunction == null) continue;
            var returnType = ProcessReturnType(methodInfo, functionPointerAsInt64: false);
            staticMemberFunctions.Add(new ProcessedMemberFunction {
                MemberFunctionSignature = memberFunction.Signature,
                MemberFunctionName = methodInfo.Name,
                MemberFunctionReturnType = returnType,
                MemberFunctionParameters = methodInfo.GetParameters().Select(ProcessParameter).ToArray()
            });
        }
        // The YAML does not show keys with null values.
        if (staticMembers.Count > 0)
            currentStruct.StaticMembers = [.. currentStruct.StaticMembers ?? [], .. staticMembers];
        if (staticMemberFunctions.Count > 0)
            currentStruct.StaticMemberFunctions = [.. currentStruct.StaticMemberFunctions ?? [], .. staticMemberFunctions];
        return methods.Length;
    }

    public void VerifyNoOverlap() {
        foreach (var processedStruct in _structs.Where(t => !t.IsUnion)) {
            var sizes = processedStruct.Fields.Select(t => (StartOffset: t.FieldOffset, EndOffset: t.FieldOffset + t.FieldSize, Field: t.FieldName)).ToArray();
            // A field overlaps when a field that starts before it ends after its start.
            // furthestEnd[i] is the largest end offset of the fields 0 to i in start order.
            var byStart = sizes.OrderBy(t => t.StartOffset).ToArray();
            var starts = byStart.Select(t => t.StartOffset).ToArray();
            var furthestEnd = new int[byStart.Length];
            for (var i = 0; i < byStart.Length; i++)
                furthestEnd[i] = i == 0 ? byStart[i].EndOffset : Math.Max(furthestEnd[i - 1], byStart[i].EndOffset);
            var structName = processedStruct.StructType.FixTypeName().Pastel(Color.MediumSlateBlue);
            foreach (var size in sizes) {
                var startingBefore = LowerBound(starts, size.StartOffset);
                if (startingBefore > 0 && furthestEnd[startingBefore - 1] > size.StartOffset)
                    AddError($"Field overlap detected in {structName} with field {size.Field.Pastel(Color.BlueViolet)}");
                if (size.StartOffset >= processedStruct.StructSize)
                    AddError($"Field offset exceeds struct size in {structName} with field {size.Field.Pastel(Color.BlueViolet)}");
                if (size.EndOffset > processedStruct.StructSize)
                    AddError($"Field size exceeds struct size in {structName} with field {size.Field.Pastel(Color.BlueViolet)}");
            }
        }

        static int LowerBound(int[] sorted, int value) {
            int low = 0, high = sorted.Length;
            while (low < high) {
                var mid = (low + high) / 2;
                if (sorted[mid] < value) low = mid + 1;
                else high = mid;
            }
            return low;
        }
    }

    public void VerifyNoNameOverlap(DataDefinition data) {
        var functionNames = new Dictionary<string, HashSet<string>>();
        foreach (var (className, definition) in data.classes) {
            if (definition == null) continue;
            var names = (definition.funcs?.Values ?? Enumerable.Empty<string>()).Concat(definition.vfuncs?.Values ?? Enumerable.Empty<string>()).ToHashSet();
            if (names.Count > 0) functionNames[className] = names;
        }

        foreach (var processedStruct in _structs) {
            var structName = processedStruct.StructType.FixTypeName();
            if (!functionNames.TryGetValue(structName, out var names)) continue;
            foreach (var field in processedStruct.Fields) {
                if (!names.Contains(field.FieldName)) continue;
                AddError($"Field name overlap detected in {structName.Pastel(Color.MediumSlateBlue)} with field {field.FieldName.Pastel(Color.Red)} in data.yml {(structName + "_" + field.FieldName).Pastel(Color.BlueViolet)}");
            }
        }
    }

    public void ProcessDefinedVTables(DataDefinition def) {
        foreach (var c in def.classes) {
            if (c.Value == null || (c.Value.vfuncs == null || c.Value.vfuncs.Count == 0) && (c.Value.vtbls == null || c.Value.vtbls.Count == 0)) continue;
            var structIndex = FindStructIndex(c.Key);
            if (structIndex < 0) continue;
            var s = _structs[structIndex];
            s.VirtualFunctions ??= [];
            if (c.Value.vfuncs == null) continue;
            var virtualFunctions = s.VirtualFunctions.ToList();
            foreach (var (index, name) in c.Value.vfuncs) {
                var offset = (int)index * 8;
                var vf = virtualFunctions.Find(vf => vf.Offset == offset);
                if (vf == null)
                    virtualFunctions.Add(DefinedVirtualFunction(s, name, offset));
                else if (vf.VirtualFunctionName != name)
                    AddWarning($"Virtual function name mismatch: {c.Key} vf#{index}, '{vf.VirtualFunctionName}' in CS, '{name}' in data.yml");
            }
            s.VirtualFunctions = [.. virtualFunctions];
        }

        static ProcessedVirtualFunction DefinedVirtualFunction(ProcessedStruct s, string name, int offset) {
            if (name != "dtor")
                return new ProcessedVirtualFunction { VirtualFunctionName = name, Offset = offset, VirtualFunctionParameters = null, VirtualFunctionReturnType = null, VirtualFunctionReturnTypeOverride = null };
            var selfType = s.StructType.MakePointerType();
            return new ProcessedVirtualFunction {
                VirtualFunctionName = name,
                Offset = offset,
                VirtualFunctionReturnType = selfType,
                VirtualFunctionReturnTypeOverride = null,
                VirtualFunctionParameters = [
                    new ProcessedField { FieldType = selfType, FieldName = "self", FieldOffset = -1 },
                    new ProcessedField { FieldType = typeof(byte), FieldName = "freeFlags", FieldOffset = -1 }
                ]
            };
        }
    }

    public void VerifyDependencies() => _fullDependencies = ResolveFullDependencies();

    private Dictionary<string, HashSet<string>> ResolveFullDependencies() {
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
                AddErrorOnce($"Cyclic type dependency detected: {string.Join(" -> ", cycle)}");
                return [];
            }

            resolving.Add(s.StructTypeName);
            var fullDeps = s.DependencyNames.ToHashSet();
            foreach (var dependencyName in s.DependencyNames) {
                if (!structs.TryGetValue(dependencyName, out var dependency)) {
                    AddErrorOnce($"Unable to resolve type dependency {dependencyName} referenced by {s.StructTypeName}");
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
    private void OrderByNestedTypeReferences(Dictionary<string, HashSet<string>> structToFullDeps) {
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
            var templateArguments = field.FieldType.IsConstructedGenericType && !field.FieldType.IsStdDefiniton() &&!field.FieldType.IsEnumCast()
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

    public static void Write(DirectoryInfo dir, string yaml) =>
        new FileInfo(Path.Join(dir.FullName, "structs.yml")).WriteFile(yaml);

    public string Serialize() {
        // make sure we have all the dependencies for each struct before we write them
        var structToFullDeps = _fullDependencies ?? ResolveFullDependencies();
        _structs.Sort((a, b) => {
            var cmp = structToFullDeps[a.StructTypeName].Count.CompareTo(structToFullDeps[b.StructTypeName].Count);
            return cmp != 0 ? cmp : string.Compare(a.StructTypeName, b.StructTypeName, StringComparison.Ordinal);
        });

        OrderByNestedTypeReferences(structToFullDeps);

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
        return serializer.Serialize(new YamlExport {
            Enums = [.. _enums],
            Structs = _structs.Select(t => t.FixOrder()).ToArray()
        });

        void orderInlineStructs(ProcessedStruct parent) {
            if (parent.InlineStructs == null) return;
            parent.InlineStructs = [.. parent.InlineStructs
                .OrderBy(t => structToFullDeps[t.StructTypeName].Count)
                .ThenBy(t => t.StructTypeName, StringComparer.Ordinal)];
            foreach (var inlineStruct in parent.InlineStructs)
                orderInlineStructs(inlineStruct);
        }
    }
}
