using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using FFXIVClientStructs.Attributes;
using InteropGenerator.Runtime;
using InteropGenerator.Runtime.Attributes;
namespace CExporter;

public static partial class TypeExtensions {
    [GeneratedRegex(@"^`[1-9]\+Node", RegexOptions.Compiled)]
    public static partial Regex StdNodeRegex();

    private static readonly ConcurrentDictionary<Type, string> TypeNameCache = new();
    private static readonly ConcurrentDictionary<Type, int> SizeCache = new();
    private static readonly ConcurrentDictionary<Type, int> PackSizeCache = new();
    private static readonly ConcurrentDictionary<Type, Type[]> InheritsCache = new();
    private static readonly ConcurrentDictionary<Type, HashSet<(string Name, Type FieldType)>> InstanceFieldCache = new();

    extension(Type type) {
        public bool IsFixedBuffer() {
            return type.Name.EndsWith("e__FixedBuffer");
        }

        public bool IsStruct() {
            return type != typeof(decimal) && type is { IsValueType: true, IsPrimitive: false, IsEnum: false };
        }

        public bool IsBaseType() {
            while (true) {
                if (type.IsPointer) {
                    type = type.GetElementType()!;
                    continue;
                }
                if (type.IsGenericPointer()) {
                    type = type.GenericTypeArguments[0];
                    continue;
                }
                return type == typeof(void) || type == typeof(bool) || type == typeof(char) ||
                       type == typeof(sbyte) || type == typeof(byte) || type == typeof(short) ||
                       type == typeof(ushort) || type == typeof(int) || type == typeof(uint) ||
                       type == typeof(long) || type == typeof(ulong) || type == typeof(float) ||
                       type == typeof(double) || type == typeof(decimal) || type == typeof(nint) ||
                       type == typeof(nuint) || type == typeof(Half) || type == typeof(CStringPointer);
            }
        }

        public Type[] GetInheritsTypes() => InheritsCache.GetOrAdd(type, static type => {
            var inheritances = new List<Type>();
            foreach (var attr in type.GetCustomAttributes()) {
                if (attr.GetType().IsInstanceOfGeneric(typeof(InheritsAttribute<>))) {
                    inheritances.Add(attr.GetType().GetGenericArguments()[0]);
                }
            }
            return [.. inheritances];
        });

        public bool IsInstanceOfGeneric(Type genericTypeDefinition) =>
            type.IsGenericType && type.GetGenericTypeDefinition() == genericTypeDefinition;

        public bool IsInheritance(FieldInfo field) {
            var inheritances = type.GetInheritsTypes();
            if (inheritances.Length == 0) return false;
            foreach (var inheritance in inheritances) {
                if (inheritance.IsFieldInType(field)) return true;
                if (IsInheritance(inheritance, field)) return true;
            }
            return false;
        }

        public bool IsFieldInType(FieldInfo field) {
            var fields = InstanceFieldCache.GetOrAdd(type, static type =>
                type.GetFields(ExporterStatics.BindingFlags).Select(f => (f.Name, f.FieldType)).ToHashSet());
            var nameStrings = field.Name.Split('_');
            var index = Array.IndexOf(nameStrings, type.Name);
            if (index <= 0) return fields.Contains((field.Name, field.FieldType));
            var name = string.Join("_", nameStrings[(index + 1)..]);
            return fields.Contains((name, field.FieldType)) || fields.Contains((field.Name, field.FieldType));
        }

        public string FixTypeName(bool shouldLower = true) {
            if (TypeNameCache.TryGetValue(type, out var cached)) return cached;
            var name = type switch {
                _ when type == typeof(void) => "void",
                _ when type == typeof(char) => "wchar_t",
                _ when type == typeof(CStringPointer) => "char*",
                _ when type == typeof(float) => "float",
                _ when type == typeof(double) => "double",
                _ when type == typeof(bool) => "bool",
                _ when type == typeof(byte) => "uint8_t",
                _ when type == typeof(sbyte) => "int8_t",
                _ when type == typeof(ushort) || type == typeof(Half) => "uint16_t",
                _ when type == typeof(short) => "int16_t",
                _ when type == typeof(uint) => "uint32_t",
                _ when type == typeof(int) => "int32_t",
                _ when type == typeof(long) || type == typeof(nint) => "int64_t",
                _ when type == typeof(ulong) || type == typeof(nuint) => "uint64_t",
                _ when type.IsPointer() && !type.IsGenericPointer() => $"{type.GetElementType()!.FixTypeName(shouldLower)}*", // able to handle infinite amount of pointers until stack size says no but this should never happen
                _ when type.IsGenericPointer() => $"{type.GenericTypeArguments[0].FixTypeName(shouldLower)}*",
                _ when type.IsGenericTypeParameter || type.IsGenericParameter => type.Name,
                _ when type.IsEnumCast() => type.GetEnumCastNamespace() is { Length: > 0 } ns ? $"{ns}.{type.GetEnumCastName()}" : type.GetEnumCastName(),
                _ when type.IsConstructedGenericType || type.IsGenericTypeDefinition => type.SanitizeName(true),
                _ => type.SanitizeName()
            };
            var fixedName = name.Replace("+", ExporterStatics.Separator).Replace(".", ExporterStatics.Separator);
            TypeNameCache.TryAdd(type, fixedName);
            return fixedName;
        }

        public int SizeOf() {
            if (SizeCache.TryGetValue(type, out var cached)) return cached;
            var size = type.ComputeSizeOf();
            SizeCache.TryAdd(type, size);
            return size;
        }

        private int ComputeSizeOf() {
            return type switch {
                _ when type == typeof(sbyte) || type == typeof(byte) || type == typeof(bool) => 1,
                _ when type == typeof(char) || type == typeof(short) || type == typeof(ushort) || type == typeof(Half) => 2,
                _ when type == typeof(int) || type == typeof(uint) || type == typeof(float) => 4,
                _ when type == typeof(long) || type == typeof(ulong) || type == typeof(double) || type.IsPointer || type.IsFunctionPointer || type.IsUnmanagedFunctionPointer || (type.Name == "Pointer`1" && type.Namespace.AsSpan().SequenceEqual(ExporterStatics.InteropNamespacePrefix)) || type == typeof(CStringPointer) => 8,
                _ when type.Name.StartsWith("FixedSizeArray") => type.GetGenericArguments()[0].SizeOf() * int.Parse(type.Name[14..type.Name.IndexOf('`')]),
                _ when type.GetCustomAttribute<InlineArrayAttribute>() is { Length: var length } => type.GetGenericArguments()[0].SizeOf() * length,
                _ when type.IsEnumCast() => type.GenericTypeArguments[1].SizeOf(),
                _ when type.IsStruct() && !type.IsGenericType && (type.StructLayoutAttribute?.Value ?? LayoutKind.Sequential) != LayoutKind.Sequential => type.StructLayoutAttribute?.Size ?? (int?)typeof(Unsafe).GetMethod("SizeOf")?.MakeGenericMethod(type).Invoke(null, null) ?? 0,
                _ when type.IsEnum => Enum.GetUnderlyingType(type).SizeOf(),
                _ when type.ContainsGenericParameters => 1,
                _ when type.IsGenericType => Marshal.SizeOf(Activator.CreateInstance(type)!),
                _ => type.GetSizeOf()
            };
        }

        private int GetSizeOf() {
            try {
                return Marshal.SizeOf(Activator.CreateInstance(type)!);
            } catch {
                return 0;
            }
        }

        public string GetNamespace() {
            var ns = type.Namespace!;
            if (ns.StartsWith("System")) {
                return ns;
            }
            var offset = ns.IndexOf('.') + 1;
            ns = offset == 0 ? "" : ns[offset..];
            if (ns.StartsWith("SQEX")) return ns;
            offset = ns.IndexOf('.') + 1;
            return offset == 0 ? "" : ns[offset..];
        }

        public string GetFullname() {
            return type.Namespace + "." + type.Name;
        }

        private bool IsHavokStdXivOrInterop() {
            var ns = type.Namespace.AsSpan();
            const string cs = "FFXIVClientStructs.";
            if (!ns.StartsWith(cs))
                return false;
            ns = ns[cs.Length..];

            return ns.StartsWith("FFXIV")
                   || ns.StartsWith("STD")
                   || ns.StartsWith("Interop")
                   || ns.StartsWith("Havok");
        }
        
        private bool IsSQEX() {
            var ns = type.Namespace.AsSpan();
            const string cs = "FFXIVClientStructs.";
            if (!ns.StartsWith(cs))
                return false;
            ns = ns[cs.Length..];

            return ns.StartsWith("SQEX");
        }

        public Type GetPointerType() {
            while (type.IsPointer()) {
                if (type.IsPointer) type = type.GetElementType()!;
                else if (type.IsGenericPointer()) type = type.GenericTypeArguments[0];
                else if (type.IsFunctionPointer || type.IsUnmanagedFunctionPointer) type = type.GetFunctionPointerReturnType();
            }
            return type;
        }

        public bool IsPointer() {
            return type.IsPointer || type.IsFunctionPointer || type.IsUnmanagedFunctionPointer || type.IsGenericPointer();
        }

        public bool IsGenericPointer() {
            return type is { Name: "Pointer`1", Namespace: ExporterStatics.InteropNamespacePrefix } || (type.Name == "hkRefPtr`1" && type.Namespace!.StartsWith(ExporterStatics.HavokNamespacePrefix));
        }

        public string SanitizeName(bool ignoreGenericTypes = false) {
            if (type.IsPointer || type.IsFunctionPointer || type.IsUnmanagedFunctionPointer) return type.GetElementType()!.FixTypeName() + "*";
            var name = (type.FullName ?? type.GetFullname()).AsSpan();
            if (type.IsHavokStdXivOrInterop()) {
                name = name[(name.IndexOf('.') + 1)..];
                name = name[(name.IndexOf('.') + 1)..];
            }
            if (type.IsSQEX()) {
                name = name[(name.IndexOf('.') + 1)..];
            }
            if (!type.IsGenericType) return name.ToString();
            if (type.IsGenericPointer())
                return type.GenericTypeArguments[0].FixTypeName() + "*";

            var builder = new StringBuilder();
            if (name.IndexOf('`') != -1){

                var afterBacktick = name[name.IndexOf('`')..];
                name = name[..^afterBacktick.Length];

                builder.Append(name);

                var me = StdNodeRegex().EnumerateMatches(afterBacktick);
                if (me.MoveNext())
                    builder.Append('.').Append(afterBacktick.Slice(me.Current.Index + 3, me.Current.Length - 3));
            }
            else
                builder.Append(name);

            if (!ignoreGenericTypes)
            {
                builder.Append('<');
                var gta = type.GenericTypeArguments;
                for (var i = 0; i < gta.Length; i++) {
                    if (i != 0)
                        builder.Append(", ");
                    builder.Append(gta[i].FixTypeName());
                }
                builder.Append('>');
            }

            return builder.ToString();
        }
        public int PackSize() {
            if (PackSizeCache.TryGetValue(type, out var cached)) return cached;
            var packSize = type.ComputePackSize();
            PackSizeCache.TryAdd(type, packSize);
            return packSize;
        }

        private int ComputePackSize() {
            if (type.GetCustomAttribute<FixedSizeArrayAttribute>() != null) return 1; // FixedSizeArrayAttribute is always packed to 1 as the generated struct gets generated with Pack = 1
            if (!type.IsStruct()) return type.SizeOf();
            var pack = type.StructLayoutAttribute?.Pack ?? 8;
            if (pack == 0) pack = 8;
            var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (fields.Length == 0) return 1;
            return fields.Max(t => Math.Min(pack, t.FieldType.PackSize()));
        }

        public bool ShouldNotExportType() => type.IsPointer() || type.IsPrimitive || type.IsFixedBuffer() || type.IsEnum || type.IsEnumCast() || type.IsBaseType();

        public bool IsEnumCast() => type.IsConstructedGenericType && type.GetGenericTypeDefinition() == typeof(FFXIVClientStructs.Interop.EnumCast<,>);

        public string GetEnumCastName() {
            var enumType = type.GenericTypeArguments[0];
            var name = enumType.Name;
            for (var declaringType = enumType.DeclaringType; declaringType != null; declaringType = declaringType.DeclaringType) {
                var declaringName = declaringType.Name;
                if (declaringName.IndexOf('`') is var tick and >= 0) declaringName = declaringName[..tick];
                name = $"{declaringName}_{name}";
            }
            return $"{name}_{type.GenericTypeArguments[1].FixTypeName()}";
        }

        public string GetEnumCastNamespace() => type.GenericTypeArguments[0].GetNamespace();

        public bool FitsInBackingType(object value) {
            if (value.GetType().SizeOf() < type.SizeOf()) return true;
            Int128 raw = value is sbyte or short or int or long ? Convert.ToInt64(value) : Convert.ToUInt64(value);
            var bits = type.SizeOf() * 8;
            var isSigned = type == typeof(sbyte) || type == typeof(short) || type == typeof(int) || type == typeof(long) || type == typeof(nint);
            var min = isSigned ? -(Int128.One << (bits - 1)) : Int128.Zero;
            var max = (Int128.One << (isSigned ? bits - 1 : bits)) - 1;
            return raw >= min && raw <= max;
        }

        public bool IsGenericTypeParameterOrPointer() => type.IsGenericTypeParameter || (type.IsPointer() && type.GetPointerType().IsGenericTypeParameterOrPointer());

        public bool IsStdDefiniton() => type.Namespace.AsSpan().SequenceEqual(ExporterStatics.StdNamespacePrefix);
    }

}

public static class FieldInfoExtensions {
    private static readonly ConcurrentDictionary<Type, Dictionary<FieldInfo, int>> SequentialOffsetCache = new();

    extension(FieldInfo info) {

        public int GetFieldOffset() {
            var attrs = info.GetCustomAttributes(typeof(FieldOffsetAttribute), false);
            return attrs.Length != 0 ? attrs.Cast<FieldOffsetAttribute>().Single().Value : GetFieldOffsetSequential(info);
        }

        public int GetFieldOffsetSequential() {
            if (info.DeclaringType is not { } declaring)
                throw new Exception($"Unable to access declaring type of field {info.Name}");
            var offsets = SequentialOffsetCache.GetOrAdd(declaring, ComputeSequentialOffsets);
            if (offsets.TryGetValue(info, out var cached)) return cached;
            // The pass stopped on an exception. Calculate each field to get the same exception.
            var pack = declaring.StructLayoutAttribute?.Pack ?? 0;
            var offset = 0;
            foreach (var field in declaring.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)) {
                offset = AlignFieldOffset(offset, field, pack);
                if (field == info) return offset;
                offset += field.FieldType.SizeOf();
            }
            throw new Exception("Field not found");
        }
    }

    private static Dictionary<FieldInfo, int> ComputeSequentialOffsets(Type declaring) {
        var pack = declaring.StructLayoutAttribute?.Pack ?? 0; // Default to 0 if no pack is specified
        var offsets = new Dictionary<FieldInfo, int>();
        var offset = 0;
        try {
            foreach (var field in declaring.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)) {
                offset = AlignFieldOffset(offset, field, pack);
                offsets[field] = offset;
                offset += field.FieldType.SizeOf();
            }
        } catch {
            // The size of a subsequent field is not available. The remaining fields use the slow procedure.
        }
        return offsets;
    }

    private static int AlignFieldOffset(int offset, FieldInfo field, int pack) {
        var fieldPack = field.FieldType.PackSize();
        if (pack != 0) {
            fieldPack = Math.Min(pack, fieldPack);
        }
        return (offset + fieldPack - 1) / fieldPack * fieldPack;
    }

    extension(FieldInfo info) {

        public bool IsDirectBase() {
            var bases = info.DeclaringType?.GetInheritsTypes() ?? [];
            return bases.Any(b => info.FieldType == b && info.Name == (b.Name == info.DeclaringType?.Name ? b.Name + "Base" : b.Name)) || info.GetCustomAttribute<CExporterBaseTypeAttribute>() != null;
        }

        public Attribute[] GetBitFieldAttributes() =>
            info.GetCustomAttributes().Where(t => t.GetType().IsInstanceOfGeneric(typeof(BitFieldAttribute<>))).ToArray();
    }
}
public static class Extensions {
    public static void WriteFile(this FileInfo file, string content) {
        using var stream = file.CreateText();
        stream.Write(content);
    }

    extension(string name) {
        public string GetCorrectedName() => name is "Dtor" or "Ctor" ? name.ToLower() : name;
    }

    extension(Type[] span){
        public bool GenericSequenceEqual(Type[] other){
            return span.Select(t => t.Name).SequenceEqual(other.Select(t => t.Name));
        }
    }
}
