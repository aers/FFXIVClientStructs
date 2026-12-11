using System.ComponentModel;
using System.Drawing;
using Pastel;

namespace CompatChecker;

/* Breaking changes has the format of 
CP0002: Member 'long FFXIVClientStructs.FFXIV.Client.Game.Object.GameObjectManager.<ObjectList3>e__FixedBuffer.FixedElementField' exists on ida/cs-main/FFXIVClientStructs.dll but not on ida/cs-pr/FFXIVClientStructs.dll
CP0002: Member 'long FFXIVClientStructs.FFXIV.Client.Game.Object.GameObjectManager.<ObjectList>e__FixedBuffer.FixedElementField' exists on ida/cs-main/FFXIVClientStructs.dll but not on ida/cs-pr/FFXIVClientStructs.dll
CP0002: Member 'long FFXIVClientStructs.FFXIV.Client.Game.Object.GameObjectManager.<ObjectListFiltered>e__FixedBuffer.FixedElementField' exists on ida/cs-main/FFXIVClientStructs.dll but not on ida/cs-pr/FFXIVClientStructs.dll
CP0001: Type 'FFXIVClientStructs.STD.StdList<T>.Node' exists on ida/cs-main/FFXIVClientStructs.dll but not on ida/cs-pr/FFXIVClientStructs.dll
CP0002: Member 'FFXIVClientStructs.STD.StdList<T>.Node* FFXIVClientStructs.STD.StdList<T>.Head' exists on ida/cs-main/FFXIVClientStructs.dll but not on ida/cs-pr/FFXIVClientStructs.dll
CP0002: Member 'ulong FFXIVClientStructs.STD.StdList<T>.Size' exists on ida/cs-main/FFXIVClientStructs.dll but not on ida/cs-pr/FFXIVClientStructs.dll
CP0001: Type 'FFXIVClientStructs.STD.StdMap<TKey, TValue>.Enumerator' exists on ida/cs-main/FFXIVClientStructs.dll but not on ida/cs-pr/FFXIVClientStructs.dll
CP0001: Type 'FFXIVClientStructs.STD.StdMap<TKey, TValue>.Node' exists on ida/cs-main/FFXIVClientStructs.dll but not on ida/cs-pr/FFXIVClientStructs.dll
CP0002: Member 'FFXIVClientStructs.STD.StdMap<TKey, TValue>.Node* FFXIVClientStructs.STD.StdMap<TKey, TValue>.Head' exists on ida/cs-main/FFXIVClientStructs.dll but not on ida/cs-pr/FFXIVClientStructs.dll
CP0002: Member 'ulong FFXIVClientStructs.STD.StdMap<TKey, TValue>.Count' exists on ida/cs-main/FFXIVClientStructs.dll but not on ida/cs-pr/FFXIVClientStructs.dll
CP0002: Member 'FFXIVClientStructs.STD.StdMap<TKey, TValue>.Node* FFXIVClientStructs.STD.StdMap<TKey, TValue>.SmallestValue.get' exists on ida/cs-main/FFXIVClientStructs.dll but not on ida/cs-pr/FFXIVClientStructs.dll
CP0002: Member 'FFXIVClientStructs.STD.StdMap<TKey, TValue>.Node* FFXIVClientStructs.STD.StdMap<TKey, TValue>.LargestValue.get' exists on ida/cs-main/FFXIVClientStructs.dll but not on ida/cs-pr/FFXIVClientStructs.dll
CP0002: Member 'FFXIVClientStructs.STD.StdMap<TKey, TValue>.Enumerator FFXIVClientStructs.STD.StdMap<TKey, TValue>.GetEnumerator()' exists on ida/cs-main/FFXIVClientStructs.dll but not on ida/cs-pr/FFXIVClientStructs.dll
CP0001: Type 'FFXIVClientStructs.STD.StdSet<TKey>' exists on ida/cs-main/FFXIVClientStructs.dll but not on ida/cs-pr/FFXIVClientStructs.dll
CP0002: Member 'System.ReadOnlySpan<byte> FFXIVClientStructs.STD.StdString.AsSpan()' exists on ida/cs-main/FFXIVClientStructs.dll but not on ida/cs-pr/FFXIVClientStructs.dll
CP0002: Member 'FFXIVClientStructs.FFXIV.Client.Game.HouseId.implicit operator long(FFXIVClientStructs.FFXIV.Client.Game.HouseId)' exists on ida/cs-main/FFXIVClientStructs.dll but not on ida/cs-pr/FFXIVClientStructs.dll
CP0007: Type 'FFXIVClientStructs.FFXIV.Component.SteamApi.SteamTypes' does not inherit from base type 'System.Object' on D:\source\repos\dotnet-compat-checker\test_files\fail\FFXIVClientStructs-pr.dll but it does on D:\source\repos\dotnet-compat-checker\test_files\fail\FFXIVClientStructs-main.dll
CP0021: Cannot add constraint 'T:FFXIVClientStructs.FFXIV.Client.System.Memory.ICreatable{``0}' on type parameter 'T' of 'FFXIVClientStructs.FFXIV.Client.System.Memory.IMemorySpace.Create<T>()'.
CP0006: Cannot add interface member 'string ValidateMe.IAnimal.Sound' to C:\Users\me\source\repos\ValidateMe\bin\Release\net8.0\ValidateMe.dll because it does not exist on bin\Release\net8.0\ValidateMeV1.dll
 */
internal class Parse {
    public static ChangeType? ParseBreakingChange(string line) {
        if (line.Contains("e__FixedBuffer")) return null;
        var parts = line.Split(": ");
        var code = Enum.Parse<Code>(parts[0]);
        string? message, change;
        if (code is not (Code.CP0006 or Code.CP0021)) {
            var type = Enum.Parse<Type>(parts[1].Split(' ')[0]);
            message = parts[1][parts[1].IndexOf(' ')..].Trim();
            change = message[..message.IndexOf(" on", StringComparison.InvariantCulture)];
            message = message[change.Length..].Trim();
            change = change.Replace("'", "").Replace("exists", "").Replace(", ", ",").Trim();

            return code switch {
                Code.CP0002 => ParseMember(code, type, change, message),
                Code.CP0007 => ParseNotInherit(code, type, change, message),
                Code.CP0001 => new ChangeType(code, type, new Change(null, GetLocation(change)), message),
                _ => new ChangeType(code, type, new Change(change), message)
            };
        }
        if (code == Code.CP0006) {
            message = parts[1].Trim();
            change = message.Split("'")[1];
            return new ChangeType(code, Type.Member, new Change(change[..change.IndexOf(' ')], GetLocation(change[(change.IndexOf(' ') + 1)..])), message);
        }
        message = parts[1].Trim();
        change = message[(message.IndexOf("of ", StringComparison.InvariantCulture) + 3)..].Replace("'", "").Trim().Trim('.');
        return new ChangeType(code, Type.Type, new Change(null, GetLocation(change)), message);
    }

    public static Location GetLocation(string location) {
        if (string.IsNullOrWhiteSpace(location)) return new Location("", "");
        var count = location.IndexOf('(');
        string @namespace;
        string @class;
        if ((count == -1 ? location : location[..count]).Count(f => f == '.') == 1) {
            @namespace = location[..location.IndexOf('.')];
            @class = location[location.IndexOf('.')..];
            return new Location(@namespace.Trim('.').Replace(",", ", "), @class.Trim('.').Replace(",", ", "));
        }
        if (count == -1 && location.LastIndexOf('.') == -1) {
            return new Location("", location);
        }
        var field = count == -1 ? location[location.LastIndexOf('.')..] : location[location[..count].LastIndexOf('.')..];
        @namespace = count == -1 ? location[..location.LastIndexOf('.')] : location[..location[..count].LastIndexOf('.')];
        @class = @namespace[@namespace.LastIndexOf('.')..];
        @namespace = @namespace[..@namespace.LastIndexOf('.')];
        return new Location(@namespace.Trim('.').Replace(",", ", "), @class.Trim('.').Replace(",", ", "), field.Trim('.').Replace(",", ", "));
    }

    public static Location GetOperatorLocation(string location) {
        if (string.IsNullOrWhiteSpace(location)) return new Location("", "");
        var firstSpace = location.IndexOf(' ');
        var lastSpace = location.LastIndexOf(' ');
        var @namespace = location[..firstSpace];
        @namespace = @namespace[..@namespace.LastIndexOf('.')];
        var @class = @namespace[@namespace.LastIndexOf('.')..];
        @namespace = @namespace[..@namespace.LastIndexOf('.')];
        var field = location[lastSpace..];
        field = field[..(field.IndexOf('(') + 1)] + field[field.LastIndexOf('.')..].Trim('.');
        if (field.Contains('.')) field = field[(field.IndexOf('(') + 1)..];
        return new Location(@namespace.Trim('.').Replace(",", ", "), @class.Trim('.').Replace(",", ", "), field.Trim('.').Replace(",", ", "));
    }

    public static ChangeType ParseMember(Code code, Type type, string change, string message) {
        var count = change.IndexOf('(');
        if (change.Split(' ').Length > 1 && change.Split(' ')[1] == "operator") {
            return new ChangeType(code, type, new Change("operator", GetOperatorLocation(change)), message);
        }
        var lastSpace = count == -1 ? change.LastIndexOf(' ') : change[..count].LastIndexOf(' ');
        if (lastSpace == -1)
            lastSpace = change.Length;
        var location = change[lastSpace..].Trim().Replace(".get", "");
        return new ChangeType(code, type, new Change(change[..lastSpace].Trim(), GetLocation(location)), message);
    }

    public static ChangeType ParseNotInherit(Code code, Type type, string change, string message) {
        var main = change[..change.IndexOf(' ')].Trim();
        var parent = change[change.LastIndexOf(' ')..].Trim();
        return new ChangeType(code, type, new Change(null, GetLocation(main), GetLocation(parent)), message);
    }
}

public enum Code {
    [Description("Type exists in left but not in right")]
    CP0001,
    [Description("Member exists in left but not in right")]
    CP0002,
    CP0003,
    CP0004,
    CP0005,
    [Description("Member added without default implementation")]
    CP0006,
    [Description("Type does not inherit from base type")]
    CP0007,
    [Description("Type has changed inheritance")]
    CP0008,
    [Description("Type has changed sealed/non-sealed status")]
    CP0009,
    CP0010,
    CP0011,
    CP0012,
    CP0013,
    CP0014,
    CP0015,
    CP0016,
    CP0017,
    CP0018,
    CP0019,
    CP0020,
    [Description("Constraint type changed")]
    CP0021
}

public enum Type {
    Type,
    Member
}

public record ChangeType(Code Code, Type Type, Change Change, string Message);

public record Change(string? Type, Location? Main = null, Location? Parent = null) {
    public override string ToString() => string.IsNullOrWhiteSpace(Type)
        ?
        $"{Main?.ToString() ?? ""} {(Parent != null ? $"does not inherit {Parent}" : "")}".Trim()
        :
        $"{Type.Pastel(Color.DarkMagenta)} {Main?.ToString() ?? ""} {(Parent != null ? $"does not inherit {Parent}" : "")}".Trim();
}

public record Location(string Namespace, string Class, string? Member = null) {
    public override string ToString() => !string.IsNullOrWhiteSpace(Member) ? Member.Pastel(Color.SkyBlue) : !string.IsNullOrWhiteSpace(Namespace) ? $"{Namespace}.{Class}".Pastel(Color.SkyBlue) : $"{Class}".Pastel(Color.SkyBlue);
    public bool IsCompat() => !Namespace.Contains("FFXIVClientStructs.Interop") &&
                              Class != "Addresses" &&
                              Class != "MemberFunctionPointers" &&
                              Class != "StaticAddressPointers" &&
                              Class != "Delegates" &&
                              !Class.Contains("VirtualTable");
}
