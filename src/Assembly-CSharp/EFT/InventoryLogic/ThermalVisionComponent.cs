// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DB9")]
public class ThermalVisionComponent
    : ItemComponent,
        ITogglableComponentContainer<TogglableComponent>,
        ITogglableComponentContainer,
        IItemComponent
{
    [Token(Token = "0x2002DBA")]
    public enum SelectablePalette
    {
        [Token(Token = "0x400F57A")]
        Fusion,

        [Token(Token = "0x400F57B")]
        Rainbow,

        [Token(Token = "0x400F57C")]
        WhiteHot,

        [Token(Token = "0x400F57D")]
        BlackHot,
    }

    [Token(Token = "0x400F577")]
    [FieldOffset(Offset = "0x18")]
    public readonly IThermalVisionComponentTemplate Template;

    [Token(Token = "0x400F578")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly TogglableComponent Togglable__BackingField;

    [Token(Token = "0x17002BE5")]
    public TogglableComponent Togglable
    {
        [Token(Token = "0x6011A45")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011A45 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Togglable__BackingField;
        }
    }

    [Token(Token = "0x17002BE6")]
    private ITogglableComponent EFT_002EInventoryLogic_002EITogglableComponentContainer_002ETogglable
    {
        [Token(Token = "0x6011A46")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A46 token=0x6011A46 RVA=0x710A10"); }
    }

    [Token(Token = "0x6011A47")]
    [Address(RVA = "0x8E6B80", Offset = "0x8E5580", VA = "0x1808E6B80")]
    public ThermalVisionComponent(Item item, IThermalVisionComponentTemplate template, TogglableComponent togglable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A47 token=0x6011A47 RVA=0x8E6B80");
    }
}
