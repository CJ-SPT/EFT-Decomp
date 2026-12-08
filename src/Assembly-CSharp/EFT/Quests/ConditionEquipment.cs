// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x20041A9")]
[Obfuscation(Exclude = true)]
public sealed class ConditionEquipment : Condition
{
    [Serializable]
    [Token(Token = "0x20041AA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40154E3")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40154E4")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string, bool> _003C_003E9__4_1;

        [Token(Token = "0x40154E5")]
        [FieldOffset(Offset = "0x10")]
        public static Func<string[], bool> _003C_003E9__4_0;

        [Token(Token = "0x40154E6")]
        [FieldOffset(Offset = "0x18")]
        public static Func<string[], IEnumerable<string>> _003C_003E9__7_0;

        [Token(Token = "0x40154E7")]
        [FieldOffset(Offset = "0x20")]
        public static Func<string, string> _003C_003E9__7_1;

        [Token(Token = "0x601903E")]
        [Address(RVA = "0x19DA1A0", Offset = "0x19D8BA0", VA = "0x1819DA1A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601903E token=0x601903E RVA=0x19DA1A0");
        }

        [Token(Token = "0x601903F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601903F token=0x601903F RVA=0x6C2000");
        }

        [Token(Token = "0x6019040")]
        [Address(RVA = "0x19DA240", Offset = "0x19D8C40", VA = "0x1819DA240")]
        internal bool _003Cget_TargetIsCategory_003Eb__4_0(string[] group)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019040 token=0x6019040 RVA=0x19DA240");
        }

        [Token(Token = "0x6019041")]
        [Address(RVA = "0x19DA3A0", Offset = "0x19D8DA0", VA = "0x1819DA3A0")]
        internal bool _003Cget_TargetIsCategory_003Eb__4_1(string target)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019041 token=0x6019041 RVA=0x19DA3A0");
        }

        [Token(Token = "0x6019042")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal IEnumerable<string> _003Cget_FormattedDescription_003Eb__7_0(string[] e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019042 token=0x6019042 RVA=0x7BF0C0");
        }

        [Token(Token = "0x6019043")]
        [Address(RVA = "0x1455930", Offset = "0x1454330", VA = "0x181455930")]
        internal string _003Cget_FormattedDescription_003Eb__7_1(string t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019043 token=0x6019043 RVA=0x1455930");
        }
    }

    [Token(Token = "0x40154DF")]
    [FieldOffset(Offset = "0xE0")]
    public bool IncludeNotEquippedItems;

    [Token(Token = "0x40154E0")]
    [FieldOffset(Offset = "0xE8")]
    public string[][] equipmentInclusive;

    [Token(Token = "0x40154E1")]
    [FieldOffset(Offset = "0xF0")]
    public string[][] equipmentExclusive;

    [Token(Token = "0x40154E2")]
    [FieldOffset(Offset = "0xF8")]
    private bool? _targetIsCategory;

    [Token(Token = "0x17003E77")]
    public bool TargetIsCategory
    {
        [Token(Token = "0x601903B")]
        [Address(RVA = "0x19D9B60", Offset = "0x19D8560", VA = "0x1819D9B60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601903B token=0x601903B RVA=0x19D9B60"); }
    }

    [Token(Token = "0x17003E78")]
    public override string FormattedDescription
    {
        [Token(Token = "0x601903C")]
        [Address(RVA = "0x19D9D40", Offset = "0x19D8740", VA = "0x1819D9D40", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601903C token=0x601903C RVA=0x19D9D40"); }
    }

    [Token(Token = "0x601903D")]
    [Address(RVA = "0x19D0F40", Offset = "0x19CF940", VA = "0x1819D0F40")]
    public ConditionEquipment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601903D token=0x601903D RVA=0x19D0F40");
    }
}
