// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.Hideout;

[Token(Token = "0x2002664")]
public sealed class TraderRequirementPanel : UIElement, IRequirementPanel, IUIView, IDisposable
{
    [Token(Token = "0x2002665")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x400D732")]
        [FieldOffset(Offset = "0x10")]
        public TraderRequirementPanel _003C_003E4__this;

        [Token(Token = "0x400D733")]
        [FieldOffset(Offset = "0x18")]
        public bool ignoreFulfillment;

        [Token(Token = "0x600F0A0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0A0 token=0x600F0A0 RVA=0x6C2000");
        }

        [Token(Token = "0x600F0A1")]
        [Address(RVA = "0xDBDF60", Offset = "0xDBC960", VA = "0x180DBDF60")]
        internal void _003CShow_003Eg__UpdateFulfillment_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F0A1 token=0x600F0A1 RVA=0xDBDF60");
        }
    }

    [Token(Token = "0x400D72C")]
    private const string TRADER_LOYALTY_REQUIREMENT_TEXT = "Required <b>{0}</b>, level <b>{1}</b>";

    [Token(Token = "0x400D72D")]
    private const string TRADER_UNLOCK_TEXT = "Required <b>{0}</b> to be unlocked";

    [Token(Token = "0x400D72E")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TraderRequirementIcon _traderRequirementIcon;

    [Token(Token = "0x400D72F")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RequirementFulfilledStatus _fulfilledStatus;

    [Token(Token = "0x400D730")]
    [FieldOffset(Offset = "0x80")]
    private TraderRequirement _traderRequirement;

    [Token(Token = "0x400D731")]
    [FieldOffset(Offset = "0x88")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x600F09A")]
    [Address(RVA = "0xDBD5A0", Offset = "0xDBBFA0", VA = "0x180DBD5A0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F09A token=0x600F09A RVA=0xDBD5A0");
    }

    [Token(Token = "0x600F09B")]
    [Address(RVA = "0xDBD760", Offset = "0xDBC160", VA = "0x180DBD760", Slot = "19")]
    public void Show(
        ItemUiContext itemUiContext,
        InventoryController inventoryController,
        Requirement requirement,
        EAreaType areaType,
        bool ignoreFulfillment
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F09B token=0x600F09B RVA=0xDBD760");
    }

    [Token(Token = "0x600F09C")]
    [Address(RVA = "0xDBDB70", Offset = "0xDBC570", VA = "0x180DBDB70", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F09C token=0x600F09C RVA=0xDBDB70");
    }

    [Token(Token = "0x600F09D")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public TraderRequirementPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F09D token=0x600F09D RVA=0xBD6320");
    }

    [Token(Token = "0x600F09E")]
    [Address(RVA = "0xDBDCD0", Offset = "0xDBC6D0", VA = "0x180DBDCD0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__6_0(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F09E token=0x600F09E RVA=0xDBDCD0");
    }

    [Token(Token = "0x600F09F")]
    [Address(RVA = "0xDBDF30", Offset = "0xDBC930", VA = "0x180DBDF30")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__6_1(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F09F token=0x600F09F RVA=0xDBDF30");
    }
}
