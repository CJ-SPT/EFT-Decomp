// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x20041AF")]
[Obfuscation(Exclude = true)]
public class ConditionFindItem : ConditionItem
{
    [Serializable]
    [Token(Token = "0x20041B0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40154EC")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40154ED")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string, bool> _003C_003E9__8_0;

        [Token(Token = "0x40154EE")]
        [FieldOffset(Offset = "0x10")]
        public static Func<string, string> _003C_003E9__11_0;

        [Token(Token = "0x6019053")]
        [Address(RVA = "0x19DAC60", Offset = "0x19D9660", VA = "0x1819DAC60")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019053 token=0x6019053 RVA=0x19DAC60");
        }

        [Token(Token = "0x6019054")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019054 token=0x6019054 RVA=0x6C2000");
        }

        [Token(Token = "0x6019055")]
        [Address(RVA = "0x19DAD00", Offset = "0x19D9700", VA = "0x1819DAD00")]
        internal bool _003Cget_TargetIsCategory_003Eb__8_0(string t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019055 token=0x6019055 RVA=0x19DAD00");
        }

        [Token(Token = "0x6019056")]
        [Address(RVA = "0x1455930", Offset = "0x1454330", VA = "0x181455930")]
        internal string _003Cget_FormattedDescription_003Eb__11_0(string t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019056 token=0x6019056 RVA=0x1455930");
        }
    }

    [Token(Token = "0x40154EA")]
    [FieldOffset(Offset = "0xF8")]
    public bool countInRaid;

    [Token(Token = "0x40154EB")]
    [FieldOffset(Offset = "0xF9")]
    private bool? _targetIsCategory;

    [Token(Token = "0x17003E7D")]
    [JsonIgnore]
    public override bool SaveCompletionOnBacked
    {
        [Token(Token = "0x601904D")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "13")]
        get
        {
            // Reimplemented token=0x0601904D nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003E7E")]
    public override bool ResetOnSessionEnd
    {
        [Token(Token = "0x601904E")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "11")]
        get
        {
            // Reimplemented token=0x0601904E nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17003E7F")]
    [JsonIgnore]
    public override bool Reversible
    {
        [Token(Token = "0x601904F")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "8")]
        get
        {
            // Reimplemented token=0x0601904F nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17003E80")]
    public bool TargetIsCategory
    {
        [Token(Token = "0x6019050")]
        [Address(RVA = "0x19DA800", Offset = "0x19D9200", VA = "0x1819DA800")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019050 token=0x6019050 RVA=0x19DA800"); }
    }

    [Token(Token = "0x17003E81")]
    public override string FormattedDescription
    {
        [Token(Token = "0x6019051")]
        [Address(RVA = "0x19DA9E0", Offset = "0x19D93E0", VA = "0x1819DA9E0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019051 token=0x6019051 RVA=0x19DA9E0"); }
    }

    [Token(Token = "0x6019052")]
    [Address(RVA = "0x19D0F40", Offset = "0x19CF940", VA = "0x1819D0F40")]
    public ConditionFindItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019052 token=0x6019052 RVA=0x19D0F40");
    }
}
