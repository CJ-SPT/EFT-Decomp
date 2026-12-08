// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x20041B1")]
[Obfuscation(Exclude = true)]
public sealed class ConditionGlobalVariableValue : ConditionOneTarget
{
    [Token(Token = "0x40154EF")]
    [FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private bool ShowCounter__BackingField;

    [Token(Token = "0x17003E82")]
    [JsonProperty("showCounter")]
    public bool ShowCounter
    {
        [Token(Token = "0x6019057")]
        [Address(RVA = "0x14DB6A0", Offset = "0x14DA0A0", VA = "0x1814DB6A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06019057 nativeRVA=0x14DB6A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShowCounter__BackingField;
        }
        [Token(Token = "0x6019058")]
        [Address(RVA = "0x156DFD0", Offset = "0x156C9D0", VA = "0x18156DFD0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06019058 nativeRVA=0x156DFD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ShowCounter__BackingField = value;
        }
    }

    [Token(Token = "0x17003E83")]
    public override string FormattedDescription
    {
        [Token(Token = "0x6019059")]
        [Address(RVA = "0x19DAD90", Offset = "0x19D9790", VA = "0x1819DAD90", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019059 token=0x6019059 RVA=0x19DAD90"); }
    }

    [Token(Token = "0x17003E84")]
    public override bool HiddenByDefault
    {
        [Token(Token = "0x601905A")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "10")]
        get
        {
            // Reimplemented token=0x0601905A nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x601905B")]
    [Address(RVA = "0x19D0F40", Offset = "0x19CF940", VA = "0x1819D0F40")]
    public ConditionGlobalVariableValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601905B token=0x601905B RVA=0x19D0F40");
    }
}
