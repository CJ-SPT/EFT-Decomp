// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D85")]
public class KeyComponent : ItemComponent, IRelativeComponent, IItemComponent
{
    [Serializable]
    [Token(Token = "0x2002D86")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F506")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F507")]
        [FieldOffset(Offset = "0x8")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__10_1;

        [Token(Token = "0x400F508")]
        [FieldOffset(Offset = "0x10")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__10_3;

        [Token(Token = "0x601194E")]
        [Address(RVA = "0x106D990", Offset = "0x106C390", VA = "0x18106D990")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601194E token=0x601194E RVA=0x106D990");
        }

        [Token(Token = "0x601194F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601194F token=0x601194F RVA=0x6C2000");
        }

        [Token(Token = "0x6011950")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__10_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011950 token=0x6011950 RVA=0xB5B000");
        }

        [Token(Token = "0x6011951")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__10_3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011951 token=0x6011951 RVA=0xB5B000");
        }
    }

    [Token(Token = "0x2002D87")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x400F509")]
        [FieldOffset(Offset = "0x10")]
        public KeyComponent _003C_003E4__this;

        [Token(Token = "0x400F50A")]
        [FieldOffset(Offset = "0x18")]
        public IKeyComponentTemplate template;

        [Token(Token = "0x400F50B")]
        [FieldOffset(Offset = "0x20")]
        public int maximumUsages;

        [Token(Token = "0x6011952")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011952 token=0x6011952 RVA=0x6C2000");
        }

        [Token(Token = "0x6011953")]
        [Address(RVA = "0x106DA30", Offset = "0x106C430", VA = "0x18106DA30")]
        internal string _003C_002Ector_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011953 token=0x6011953 RVA=0x106DA30");
        }

        [Token(Token = "0x6011954")]
        [Address(RVA = "0x106DBC0", Offset = "0x106C5C0", VA = "0x18106DBC0")]
        internal string _003C_002Ector_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011954 token=0x6011954 RVA=0x106DBC0");
        }
    }

    [Token(Token = "0x400F4FE")]
    private const string SINGLE_KEYCARD = "keycard_single";

    [Token(Token = "0x400F4FF")]
    private const string REUSABLE_KEYCARD = "keycard_reusable";

    [Token(Token = "0x400F500")]
    private const string UNLIMITED_KEYCARD = "keycard_unlimited";

    [Token(Token = "0x400F501")]
    [FieldOffset(Offset = "0x18")]
    [Diffable]
    public int NumberOfUsages;

    [Token(Token = "0x400F502")]
    [FieldOffset(Offset = "0x20")]
    public readonly IKeyComponentTemplate Template;

    [Token(Token = "0x400F503")]
    [FieldOffset(Offset = "0x0")]
    public static readonly string RedColorFormat;

    [Token(Token = "0x400F504")]
    [FieldOffset(Offset = "0x8")]
    public static readonly string WhiteColorFormat;

    [Token(Token = "0x400F505")]
    [FieldOffset(Offset = "0x10")]
    public static readonly string CyanColorFormat;

    [Token(Token = "0x17002B72")]
    public float RelativeValue
    {
        [Token(Token = "0x601194A")]
        [Address(RVA = "0x106CE50", Offset = "0x106B850", VA = "0x18106CE50", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601194A token=0x601194A RVA=0x106CE50"); }
    }

    [Token(Token = "0x601194B")]
    [Address(RVA = "0x106CED0", Offset = "0x106B8D0", VA = "0x18106CED0")]
    public KeyComponent(Item item, IKeyComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601194B token=0x601194B RVA=0x106CED0");
    }

    [Token(Token = "0x601194C")]
    [Address(RVA = "0x106D660", Offset = "0x106C060", VA = "0x18106D660")]
    private string KeycardType(int usage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601194C token=0x601194C RVA=0x106D660");
    }

    [Token(Token = "0x601194D")]
    [Address(RVA = "0x106D7E0", Offset = "0x106C1E0", VA = "0x18106D7E0")]
    static KeyComponent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601194D token=0x601194D RVA=0x106D7E0");
    }
}
