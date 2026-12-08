// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using EFT.UI.Ragfair;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003F04")]
public sealed class RagfairOfferItemView : StaticGridItemView
{
    [Serializable]
    [Token(Token = "0x2003F05")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014664")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014665")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Predicate<ItemAttribute> _003C_003E9__18_0;

        [Token(Token = "0x60180A2")]
        [Address(RVA = "0x18785E0", Offset = "0x1876FE0", VA = "0x1818785E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180A2 token=0x60180A2 RVA=0x18785E0");
        }

        [Token(Token = "0x60180A3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180A3 token=0x60180A3 RVA=0x6C2000");
        }

        [Token(Token = "0x60180A4")]
        [Address(RVA = "0x1878680", Offset = "0x1877080", VA = "0x181878680")]
        internal bool _003CShow_003Eb__18_0(ItemAttribute x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180A4 token=0x60180A4 RVA=0x1878680");
        }
    }

    [Token(Token = "0x401465C")]
    private const float DURABILITY_THRESHOLD = 10f;

    [Token(Token = "0x401465D")]
    private const int MAXIMUM_X_VALUE = 330;

    [Token(Token = "0x401465E")]
    private const int MAXIMUM_Y_VALUE = 125;

    [Token(Token = "0x401465F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E0")]
    [SerializeField]
    private LayoutElement _layoutElement;

    [Token(Token = "0x4014660")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E8")]
    [SerializeField]
    private DurabilitySlider _durabilitySlider;

    [Token(Token = "0x4014661")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F0")]
    private ItemAttribute _durabilityItemAttribute;

    [Token(Token = "0x4014662")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F8")]
    private bool _expanded;

    [Token(Token = "0x4014663")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x300")]
    private Offer _offer;

    [Token(Token = "0x17003C7C")]
    public override ItemRotation ItemRotation
    {
        [Token(Token = "0x6018093")]
        [Address(RVA = "0x109BF10", Offset = "0x109A910", VA = "0x18109BF10", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018093 token=0x6018093 RVA=0x109BF10"); }
        [Token(Token = "0x6018094")]
        [Address(RVA = "0x1877340", Offset = "0x1875D40", VA = "0x181877340", Slot = "24")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018094 token=0x6018094 RVA=0x1877340"); }
    }

    [Token(Token = "0x17003C7D")]
    protected override IBindable<float> Transparency
    {
        [Token(Token = "0x6018095")]
        [Address(RVA = "0x1877650", Offset = "0x1876050", VA = "0x181877650", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018095 token=0x6018095 RVA=0x1877650"); }
    }

    [Token(Token = "0x17003C7E")]
    protected override bool PropagateClicks
    {
        [Token(Token = "0x6018096")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "21")]
        get
        {
            // Reimplemented token=0x06018096 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003C7F")]
    private bool ShowDurabilitySlider
    {
        [Token(Token = "0x6018097")]
        [Address(RVA = "0x18776D0", Offset = "0x18760D0", VA = "0x1818776D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018097 token=0x6018097 RVA=0x18776D0"); }
    }

    [Token(Token = "0x6018098")]
    [Address(RVA = "0x1877740", Offset = "0x1876140", VA = "0x181877740")]
    public static GridItemView Create(
        Item item,
        ItemRotation rotation,
        ItemController itemController,
        IItemOwner itemOwner,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018098 token=0x6018098 RVA=0x1877740");
    }

    [Token(Token = "0x6018099")]
    [Address(RVA = "0x1877840", Offset = "0x1876240", VA = "0x181877840")]
    public void Show(
        Offer offer,
        Item item,
        ItemRotation rotation,
        bool expanded,
        ItemController itemController,
        IItemOwner itemOwner,
        ItemUiContext itemUiContext,
        InsuranceCompany insurance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018099 token=0x6018099 RVA=0x1877840");
    }

    [Token(Token = "0x601809A")]
    [Address(RVA = "0x1878030", Offset = "0x1876A30", VA = "0x181878030", Slot = "30")]
    protected override void OnBeingExaminedChanged(bool isBeingExamined)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601809A token=0x601809A RVA=0x1878030");
    }

    [Token(Token = "0x601809B")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "66")]
    protected override string GetErrorText()
    {
        // Reimplemented token=0x0601809B nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x601809C")]
    [Address(RVA = "0x18781A0", Offset = "0x1876BA0", VA = "0x1818781A0")]
    private void UpdateDurabilitySlider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601809C token=0x601809C RVA=0x18781A0");
    }

    [Token(Token = "0x601809D")]
    [Address(RVA = "0x18781F0", Offset = "0x1876BF0", VA = "0x1818781F0", Slot = "46")]
    protected override void UpdateScale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601809D token=0x601809D RVA=0x18781F0");
    }

    [Token(Token = "0x601809E")]
    [Address(RVA = "0x18782E0", Offset = "0x1876CE0", VA = "0x1818782E0", Slot = "70")]
    protected override void SetItemValue(
        EItemValueFormat format,
        bool display,
        string color,
        object arg1,
        [Optional] object arg2,
        [Optional] string color2
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601809E token=0x601809E RVA=0x18782E0");
    }

    [Token(Token = "0x601809F")]
    [Address(RVA = "0x18591C0", Offset = "0x1857BC0", VA = "0x1818591C0", Slot = "37")]
    public override void UpdateInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601809F token=0x601809F RVA=0x18591C0");
    }

    [Token(Token = "0x60180A0")]
    [Address(RVA = "0x18784D0", Offset = "0x1876ED0", VA = "0x1818784D0", Slot = "45")]
    protected override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180A0 token=0x60180A0 RVA=0x18784D0");
    }

    [Token(Token = "0x60180A1")]
    [Address(RVA = "0x14DAA50", Offset = "0x14D9450", VA = "0x1814DAA50")]
    public RagfairOfferItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060180A1 token=0x60180A1 RVA=0x14DAA50");
    }
}
