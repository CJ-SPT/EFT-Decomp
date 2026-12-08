// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D60")]
public sealed class DogtagComponent : ItemComponent
{
    [Serializable]
    [Token(Token = "0x2002D61")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F4BB")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F4BC")]
        [FieldOffset(Offset = "0x8")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__15_1;

        [Token(Token = "0x400F4BD")]
        [FieldOffset(Offset = "0x10")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__15_3;

        [Token(Token = "0x400F4BE")]
        [FieldOffset(Offset = "0x18")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__15_5;

        [Token(Token = "0x400F4BF")]
        [FieldOffset(Offset = "0x20")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__15_7;

        [Token(Token = "0x400F4C0")]
        [FieldOffset(Offset = "0x28")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__15_9;

        [Token(Token = "0x400F4C1")]
        [FieldOffset(Offset = "0x30")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__15_11;

        [Token(Token = "0x60118C9")]
        [Address(RVA = "0x1067AB0", Offset = "0x10664B0", VA = "0x181067AB0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118C9 token=0x60118C9 RVA=0x1067AB0");
        }

        [Token(Token = "0x60118CA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118CA token=0x60118CA RVA=0x6C2000");
        }

        [Token(Token = "0x60118CB")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__15_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118CB token=0x60118CB RVA=0xB5B000");
        }

        [Token(Token = "0x60118CC")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__15_3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118CC token=0x60118CC RVA=0xB5B000");
        }

        [Token(Token = "0x60118CD")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__15_5()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118CD token=0x60118CD RVA=0xB5B000");
        }

        [Token(Token = "0x60118CE")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__15_7()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118CE token=0x60118CE RVA=0xB5B000");
        }

        [Token(Token = "0x60118CF")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__15_9()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118CF token=0x60118CF RVA=0xB5B000");
        }

        [Token(Token = "0x60118D0")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__15_11()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118D0 token=0x60118D0 RVA=0xB5B000");
        }
    }

    [Token(Token = "0x400F4AC")]
    public const string BearDogtagsTemplate = "59f32bb586f774757e1e8442";

    [Token(Token = "0x400F4AD")]
    public const string UsecDogtagsTemplate = "59f32c3b86f77472a31742f0";

    [Token(Token = "0x400F4AE")]
    [FieldOffset(Offset = "0x18")]
    public string GroupId;

    [Token(Token = "0x400F4AF")]
    [FieldOffset(Offset = "0x20")]
    [Diffable]
    public string AccountId;

    [Token(Token = "0x400F4B0")]
    [FieldOffset(Offset = "0x28")]
    [Diffable]
    public string ProfileId;

    [Token(Token = "0x400F4B1")]
    [FieldOffset(Offset = "0x30")]
    [Diffable]
    public string Nickname;

    [Token(Token = "0x400F4B2")]
    [FieldOffset(Offset = "0x38")]
    [Diffable]
    public EPlayerSide Side;

    [Token(Token = "0x400F4B3")]
    [FieldOffset(Offset = "0x3C")]
    [Diffable]
    public int Level;

    [Token(Token = "0x400F4B4")]
    [FieldOffset(Offset = "0x40")]
    [Diffable]
    public DateTime Time;

    [Token(Token = "0x400F4B5")]
    [FieldOffset(Offset = "0x48")]
    [Diffable]
    public string Status;

    [Token(Token = "0x400F4B6")]
    [FieldOffset(Offset = "0x50")]
    [Diffable]
    public string KillerAccountId;

    [Token(Token = "0x400F4B7")]
    [FieldOffset(Offset = "0x58")]
    [Diffable]
    public string KillerProfileId;

    [Token(Token = "0x400F4B8")]
    [FieldOffset(Offset = "0x60")]
    [Diffable]
    public string KillerName;

    [Token(Token = "0x400F4B9")]
    [FieldOffset(Offset = "0x68")]
    [Diffable]
    public string WeaponName;

    [Token(Token = "0x400F4BA")]
    [FieldOffset(Offset = "0x70")]
    [Diffable]
    public bool CarriedByGroupMember;

    [Token(Token = "0x60118C1")]
    [Address(RVA = "0x10660F0", Offset = "0x1064AF0", VA = "0x1810660F0")]
    public DogtagComponent(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118C1 token=0x60118C1 RVA=0x10660F0");
    }

    [Token(Token = "0x60118C2")]
    [Address(RVA = "0x1067010", Offset = "0x1065A10", VA = "0x181067010")]
    public DogTagComponentDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118C2 token=0x60118C2 RVA=0x1067010");
    }

    [Token(Token = "0x60118C3")]
    [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__15_0()
    {
        // Reimplemented token=0x060118C3 nativeRVA=0x78C440.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.Nickname;
    }

    [Token(Token = "0x60118C4")]
    [Address(RVA = "0x1067670", Offset = "0x1066070", VA = "0x181067670")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__15_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118C4 token=0x60118C4 RVA=0x1067670");
    }

    [Token(Token = "0x60118C5")]
    [Address(RVA = "0x1067740", Offset = "0x1066140", VA = "0x181067740")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__15_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118C5 token=0x60118C5 RVA=0x1067740");
    }

    [Token(Token = "0x60118C6")]
    [Address(RVA = "0x1067750", Offset = "0x1066150", VA = "0x181067750")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__15_6()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118C6 token=0x60118C6 RVA=0x1067750");
    }

    [Token(Token = "0x60118C7")]
    [Address(RVA = "0x1067860", Offset = "0x1066260", VA = "0x181067860")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__15_8()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118C7 token=0x60118C7 RVA=0x1067860");
    }

    [Token(Token = "0x60118C8")]
    [Address(RVA = "0x1067A30", Offset = "0x1066430", VA = "0x181067A30")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__15_10()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060118C8 token=0x60118C8 RVA=0x1067A30");
    }
}
