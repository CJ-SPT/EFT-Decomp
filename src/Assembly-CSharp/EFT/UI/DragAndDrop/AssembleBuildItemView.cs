// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EE0")]
public sealed class AssembleBuildItemView : StaticGridItemView
{
    [Token(Token = "0x17003C41")]
    public override ItemRotation ItemRotation
    {
        [Token(Token = "0x6017F16")]
        [Address(RVA = "0x109BF10", Offset = "0x109A910", VA = "0x18109BF10", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F16 token=0x6017F16 RVA=0x109BF10"); }
        [Token(Token = "0x6017F17")]
        [Address(RVA = "0x1858E10", Offset = "0x1857810", VA = "0x181858E10", Slot = "24")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F17 token=0x6017F17 RVA=0x1858E10"); }
    }

    [Token(Token = "0x6017F18")]
    [Address(RVA = "0x1858E20", Offset = "0x1857820", VA = "0x181858E20")]
    public void Show(
        Item item,
        ItemRotation rotation,
        ItemController inventoryController,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F18 token=0x6017F18 RVA=0x1858E20");
    }

    [Token(Token = "0x6017F19")]
    [Address(RVA = "0x1859120", Offset = "0x1857B20", VA = "0x181859120", Slot = "46")]
    protected override void UpdateScale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F19 token=0x6017F19 RVA=0x1859120");
    }

    [Token(Token = "0x6017F1A")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "66")]
    protected override string GetErrorText()
    {
        // Reimplemented token=0x06017F1A nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x6017F1B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "70")]
    protected override void SetItemValue(
        EItemValueFormat format,
        bool display,
        string color,
        object arg1,
        [Optional] object arg2,
        [Optional] string color2
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F1B token=0x6017F1B RVA=0x6C2000");
    }

    [Token(Token = "0x6017F1C")]
    [Address(RVA = "0x18591C0", Offset = "0x1857BC0", VA = "0x1818591C0", Slot = "37")]
    public override void UpdateInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F1C token=0x6017F1C RVA=0x18591C0");
    }

    [Token(Token = "0x6017F1D")]
    [Address(RVA = "0x1859290", Offset = "0x1857C90", VA = "0x181859290", Slot = "45")]
    protected override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F1D token=0x6017F1D RVA=0x1859290");
    }

    [Token(Token = "0x6017F1E")]
    [Address(RVA = "0x14DAA50", Offset = "0x14D9450", VA = "0x1814DAA50")]
    public AssembleBuildItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017F1E token=0x6017F1E RVA=0x14DAA50");
    }
}
