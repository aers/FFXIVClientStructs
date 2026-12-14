using System;
using System.Collections.Generic;

namespace CExporter;

public partial class Exporter(Log log) {
    private readonly Log _log = log;

    private readonly List<ProcessedEnum> _enums = [];
    private readonly HashSet<Type> _enumTypes = [];

    private List<ProcessedStruct> _structs = [];
    // The indexes are not correct after Serialize sorts _structs.
    private readonly Dictionary<string, int> _structIndexByName = [];

    private readonly HashSet<ProcessingType> _processType = [];

    private Dictionary<string, HashSet<string>>? _fullDependencies;

    private readonly List<string> _warnings = [];
    private readonly List<string> _errors = [];
    private readonly HashSet<string> _errorSet = [];

    public IReadOnlyList<string> Warnings => _warnings;
    public IReadOnlyList<string> Errors => _errors;

    private void AddWarning(string warning) => _warnings.Add(warning);

    private void AddError(string error) {
        _errors.Add(error);
        _errorSet.Add(error);
    }

    private void AddErrorOnce(string error) {
        if (_errorSet.Add(error)) _errors.Add(error);
    }

    private void AddStruct(ProcessedStruct processedStruct) {
        _structIndexByName.TryAdd(processedStruct.StructTypeName, _structs.Count);
        _structs.Add(processedStruct);
    }

    private int FindStructIndex(string structTypeName) =>
        _structIndexByName.TryGetValue(structTypeName, out var index) ? index : -1;

    private void AddEnum(ProcessedEnum processedEnum) {
        _enums.Add(processedEnum);
        _enumTypes.Add(processedEnum.EnumType);
    }

    private void VerifyEnumCastSize(Type type, string usage) {
        while (type.IsPointer || type.IsGenericPointer()) type = type.IsPointer ? type.GetElementType()! : type.GenericTypeArguments[0];
        if (!type.IsEnumCast()) return;
        var enumType = type.GenericTypeArguments[0];
        var backingType = type.GenericTypeArguments[1];
        if (enumType.SizeOf() != backingType.SizeOf()) return;
        AddErrorOnce($"{usage} uses EnumCast with a backing type of the same size as {enumType.FixTypeName()}");
    }
}
