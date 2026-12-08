// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D73")]
public sealed class FoldableComponent : ItemComponent
{
    [Token(Token = "0x2002D74")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x400F4E7")]
        [FieldOffset(Offset = "0x10")]
        public IFoldableComponentTemplate template;

        [Token(Token = "0x601191F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601191F token=0x601191F RVA=0x6C2000");
        }

        [Token(Token = "0x6011920")]
        [Address(RVA = "0x106B160", Offset = "0x1069B60", VA = "0x18106B160")]
        internal bool _003C_002Ector_003Eb__0(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011920 token=0x6011920 RVA=0x106B160");
        }
    }

    [Token(Token = "0x400F4E3")]
    [FieldOffset(Offset = "0x18")]
    [CanBeNull]
    public readonly Slot FoldedSlot;

    [Token(Token = "0x400F4E4")]
    [FieldOffset(Offset = "0x20")]
    [Diffable]
    public bool Folded;

    [NonSerialized]
    [Token(Token = "0x400F4E5")]
    [FieldOffset(Offset = "0x28")]
    public readonly BindableEvent OnChanged;

    [Token(Token = "0x400F4E6")]
    [FieldOffset(Offset = "0x30")]
    private readonly IFoldableComponentTemplate _template;

    [Token(Token = "0x17002B5E")]
    public int SizeReduceRight
    {
        [Token(Token = "0x601191B")]
        [Address(RVA = "0x106ABB0", Offset = "0x10695B0", VA = "0x18106ABB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601191B token=0x601191B RVA=0x106ABB0"); }
    }

    [Token(Token = "0x17002B5F")]
    public bool CanBeFolded
    {
        [Token(Token = "0x601191C")]
        [Address(RVA = "0x106AC00", Offset = "0x1069600", VA = "0x18106AC00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601191C token=0x601191C RVA=0x106AC00"); }
    }

    [Token(Token = "0x601191D")]
    [Address(RVA = "0x106AC40", Offset = "0x1069640", VA = "0x18106AC40")]
    public void SetFolded(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601191D token=0x601191D RVA=0x106AC40");
    }

    [Token(Token = "0x601191E")]
    [Address(RVA = "0x106AC90", Offset = "0x1069690", VA = "0x18106AC90")]
    public FoldableComponent(Item item, IFoldableComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601191E token=0x601191E RVA=0x106AC90");
    }
}
