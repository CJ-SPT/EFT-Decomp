// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DA2")]
public class RecodableComponent : ItemComponent
{
    [Serializable]
    [Token(Token = "0x2002DA3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F546")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F547")]
        [FieldOffset(Offset = "0x8")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__8_1;

        [Token(Token = "0x60119C8")]
        [Address(RVA = "0x1073200", Offset = "0x1071C00", VA = "0x181073200")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119C8 token=0x60119C8 RVA=0x1073200");
        }

        [Token(Token = "0x60119C9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119C9 token=0x60119C9 RVA=0x6C2000");
        }

        [Token(Token = "0x60119CA")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003CAddRecodableAttribute_003Eb__8_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119CA token=0x60119CA RVA=0xB5B000");
        }
    }

    [Token(Token = "0x400F541")]
    protected const string ENCODED = "RecodableItem/AttributeValues/Encoded";

    [Token(Token = "0x400F542")]
    protected const string DECODED = "RecodableItem/AttributeValues/Decoded";

    [Token(Token = "0x400F543")]
    [FieldOffset(Offset = "0x18")]
    [Diffable]
    public bool IsEncoded;

    [Token(Token = "0x400F544")]
    [FieldOffset(Offset = "0x20")]
    private readonly IRecodableItemTemplate _template;

    [Token(Token = "0x400F545")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<bool> m_OnRecodableStateChanged;

    [Token(Token = "0x1400039E")]
    public event Action<bool> OnRecodableStateChanged
    {
        [Token(Token = "0x60119C1")]
        [Address(RVA = "0x1072A50", Offset = "0x1071450", VA = "0x181072A50")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119C1 token=0x60119C1 RVA=0x1072A50"); }
        [Token(Token = "0x60119C2")]
        [Address(RVA = "0x1072B60", Offset = "0x1071560", VA = "0x181072B60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119C2 token=0x60119C2 RVA=0x1072B60"); }
    }

    [Token(Token = "0x60119C3")]
    [Address(RVA = "0x1072C70", Offset = "0x1071670", VA = "0x181072C70")]
    public RecodableComponent(Item item, IRecodableItemTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119C3 token=0x60119C3 RVA=0x1072C70");
    }

    [Token(Token = "0x60119C4")]
    [Address(RVA = "0x1072D30", Offset = "0x1071730", VA = "0x181072D30")]
    protected void AddRecodableAttribute(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119C4 token=0x60119C4 RVA=0x1072D30");
    }

    [Token(Token = "0x60119C5")]
    [Address(RVA = "0x1073070", Offset = "0x1071A70", VA = "0x181073070", Slot = "6")]
    protected virtual string GetAttributeValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119C5 token=0x60119C5 RVA=0x1073070");
    }

    [Token(Token = "0x60119C6")]
    [Address(RVA = "0x10731A0", Offset = "0x1071BA0", VA = "0x1810731A0", Slot = "7")]
    public virtual void SetEncoded(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119C6 token=0x60119C6 RVA=0x10731A0");
    }

    [Token(Token = "0x60119C7")]
    [Address(RVA = "0xED29A0", Offset = "0xED13A0", VA = "0x180ED29A0")]
    [CompilerGenerated]
    private string _003CAddRecodableAttribute_003Eb__8_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119C7 token=0x60119C7 RVA=0xED29A0");
    }
}
