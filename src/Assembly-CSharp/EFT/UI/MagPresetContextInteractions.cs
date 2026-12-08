// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.Builds;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20038C1")]
public sealed class MagPresetContextInteractions : ContextInteractions<MagPresetContextInteractions.EMagPresetInteraction>
{
    [Token(Token = "0x20038C2")]
    public enum EMagPresetInteraction
    {
        [Token(Token = "0x4012417")]
        PresetManager,
    }

    [Token(Token = "0x20038C3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x4012418")]
        [FieldOffset(Offset = "0x10")]
        public MagPresetContextInteractions _003C_003E4__this;

        [Token(Token = "0x4012419")]
        [FieldOffset(Offset = "0x18")]
        public Magazine magazine;

        [Token(Token = "0x6015B95")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B95 token=0x6015B95 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20038C4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_1
    {
        [Token(Token = "0x401241A")]
        [FieldOffset(Offset = "0x10")]
        public MagPreset preset;

        [Token(Token = "0x401241B")]
        [FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6015B96")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B96 token=0x6015B96 RVA=0x6C2000");
        }

        [Token(Token = "0x6015B97")]
        [Address(RVA = "0x153D440", Offset = "0x153BE40", VA = "0x18153D440")]
        internal void _003C_002Ector_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B97 token=0x6015B97 RVA=0x153D440");
        }
    }

    [Token(Token = "0x4012412")]
    [FieldOffset(Offset = "0x38")]
    private readonly InventorySelectableItemContext _itemContext;

    [Token(Token = "0x4012413")]
    [FieldOffset(Offset = "0x40")]
    private readonly ItemFactory _itemFactory;

    [Token(Token = "0x4012414")]
    [FieldOffset(Offset = "0x48")]
    private readonly ItemUiContext _uiContext;

    [Token(Token = "0x4012415")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<string, Item> _itemCache;

    [Token(Token = "0x1700386B")]
    public override bool HasIcons
    {
        [Token(Token = "0x6015B8D")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "8")]
        get
        {
            // Reimplemented token=0x06015B8D nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6015B8E")]
    [Address(RVA = "0x153C270", Offset = "0x153AC70", VA = "0x18153C270")]
    public MagPresetContextInteractions(InventorySelectableItemContext itemContext, MagBuildsStorage storage, ItemUiContext uiContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B8E token=0x6015B8E RVA=0x153C270");
    }

    [Token(Token = "0x6015B8F")]
    [Address(RVA = "0x153CA70", Offset = "0x153B470", VA = "0x18153CA70")]
    private void PresetSelectHandler(MagPreset preset, Magazine magazine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B8F token=0x6015B8F RVA=0x153CA70");
    }

    [Token(Token = "0x6015B90")]
    [Address(RVA = "0x153CDA0", Offset = "0x153B7A0", VA = "0x18153CDA0", Slot = "10")]
    protected override void ExecuteInteractionInternal(EMagPresetInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B90 token=0x6015B90 RVA=0x153CDA0");
    }

    [Token(Token = "0x6015B91")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "11")]
    public override bool IsActive(EMagPresetInteraction button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B91 token=0x6015B91 RVA=0x746A10");
    }

    [Token(Token = "0x6015B92")]
    [Address(RVA = "0x153CE60", Offset = "0x153B860", VA = "0x18153CE60", Slot = "12")]
    public override IResult IsInteractive(EMagPresetInteraction button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B92 token=0x6015B92 RVA=0x153CE60");
    }

    [Token(Token = "0x6015B93")]
    [Address(RVA = "0x153CEC0", Offset = "0x153B8C0", VA = "0x18153CEC0")]
    private bool IsPresetCompatible(MagPreset preset, Magazine magazine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B93 token=0x6015B93 RVA=0x153CEC0");
    }

    [Token(Token = "0x6015B94")]
    [Address(RVA = "0x153D360", Offset = "0x153BD60", VA = "0x18153D360")]
    static MagPresetContextInteractions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B94 token=0x6015B94 RVA=0x153D360");
    }
}
