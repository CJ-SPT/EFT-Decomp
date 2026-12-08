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

[Token(Token = "0x2002662")]
public sealed class SkillRequirementPanel : UIElement, IRequirementPanel, IUIView, IDisposable
{
    [Token(Token = "0x2002663")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x400D729")]
        [FieldOffset(Offset = "0x10")]
        public SkillRequirement skillRequirement;

        [Token(Token = "0x400D72A")]
        [FieldOffset(Offset = "0x18")]
        public SkillRequirementPanel _003C_003E4__this;

        [Token(Token = "0x400D72B")]
        [FieldOffset(Offset = "0x20")]
        public bool ignoreFulfillment;

        [Token(Token = "0x600F097")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F097 token=0x600F097 RVA=0x6C2000");
        }

        [Token(Token = "0x600F098")]
        [Address(RVA = "0xDBD310", Offset = "0xDBBD10", VA = "0x180DBD310")]
        internal void _003CShow_003Eb__0(bool hover, PointerEventData eventData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F098 token=0x600F098 RVA=0xDBD310");
        }

        [Token(Token = "0x600F099")]
        [Address(RVA = "0xDBD4C0", Offset = "0xDBBEC0", VA = "0x180DBD4C0")]
        internal void _003CShow_003Eg__UpdateFulfillment_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F099 token=0x600F099 RVA=0xDBD4C0");
        }
    }

    [Token(Token = "0x400D725")]
    private const string SKILL_REQUIREMENT_TEXT = "Required skill <b>{0}</b>, level <b>{1}</b>";

    [Token(Token = "0x400D726")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private SkillRequirementIcon _skillIcon;

    [Token(Token = "0x400D727")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RequirementFulfilledStatus _fulfilledStatus;

    [Token(Token = "0x400D728")]
    [FieldOffset(Offset = "0x80")]
    private SimpleTooltip _tooltip;

    [Token(Token = "0x600F094")]
    [Address(RVA = "0xDBCE50", Offset = "0xDBB850", VA = "0x180DBCE50", Slot = "19")]
    public void Show(
        ItemUiContext itemUiContext,
        InventoryController inventoryController,
        Requirement requirement,
        EAreaType areaType,
        bool ignoreFulfillment
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F094 token=0x600F094 RVA=0xDBCE50");
    }

    [Token(Token = "0x600F095")]
    [Address(RVA = "0xDBD1B0", Offset = "0xDBBBB0", VA = "0x180DBD1B0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F095 token=0x600F095 RVA=0xDBD1B0");
    }

    [Token(Token = "0x600F096")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public SkillRequirementPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F096 token=0x600F096 RVA=0xBD6320");
    }
}
