// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D9E")]
public class NightVisionComponent
    : ItemComponent,
        ITogglableComponentContainer<TogglableComponent>,
        ITogglableComponentContainer,
        IItemComponent
{
    [Token(Token = "0x2002D9F")]
    public enum EMask
    {
        [Token(Token = "0x400F537")]
        Thermal,

        [Token(Token = "0x400F538")]
        Anvis,

        [Token(Token = "0x400F539")]
        Binocular,

        [Token(Token = "0x400F53A")]
        GasMask,

        [Token(Token = "0x400F53B")]
        OldMonocular,
    }

    [Token(Token = "0x400F534")]
    [FieldOffset(Offset = "0x18")]
    public readonly INightVisionComponentTemplate Template;

    [Token(Token = "0x400F535")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly TogglableComponent Togglable__BackingField;

    [Token(Token = "0x17002BA3")]
    public TogglableComponent Togglable
    {
        [Token(Token = "0x60119B1")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060119B1 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Togglable__BackingField;
        }
    }

    [Token(Token = "0x17002BA4")]
    private ITogglableComponent EFT_002EInventoryLogic_002EITogglableComponentContainer_002ETogglable
    {
        [Token(Token = "0x60119B2")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119B2 token=0x60119B2 RVA=0x710A10"); }
    }

    [Token(Token = "0x60119B3")]
    [Address(RVA = "0x8E6B80", Offset = "0x8E5580", VA = "0x1808E6B80")]
    public NightVisionComponent(Item item, INightVisionComponentTemplate template, TogglableComponent togglable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119B3 token=0x60119B3 RVA=0x8E6B80");
    }
}
