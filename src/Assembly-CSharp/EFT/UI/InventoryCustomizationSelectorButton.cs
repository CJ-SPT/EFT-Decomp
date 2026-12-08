// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.Customization;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003921")]
public class InventoryCustomizationSelectorButton
    : MonoBehaviour,
        IPointerEnterHandler,
        IEventSystemHandler,
        IPointerExitHandler,
        IPointerClickHandler
{
    [Token(Token = "0x2003922")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x4012627")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public InventoryCustomizationSelectorButton _003C_003E4__this;

        [Token(Token = "0x4012628")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ClothingIcon icon;

        [Token(Token = "0x6015DAB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DAB token=0x6015DAB RVA=0x6C2000");
        }

        [Token(Token = "0x6015DAC")]
        [Address(RVA = "0x158C2B0", Offset = "0x158ACB0", VA = "0x18158C2B0")]
        internal void _003CUpdateValue_003Eg__IconChangedHandler_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DAC token=0x6015DAC RVA=0x158C2B0");
        }
    }

    [Token(Token = "0x401261B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x401261C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x401261D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Image _border;

    [Token(Token = "0x401261E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Color _backgroundActiveColor;

    [Token(Token = "0x401261F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Color _backgroundInactiveColor;

    [Token(Token = "0x4012620")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Color _borderActiveColor;

    [Token(Token = "0x4012621")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [SerializeField]
    private Color _borderInactiveColor;

    [Token(Token = "0x4012622")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private CustomizationSuite CustomizationSuite__BackingField;

    [Token(Token = "0x4012623")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private InventoryCustomizationSelector.TooltipController _tooltipController;

    [Token(Token = "0x4012624")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private CompositeDisposable _dispose;

    [Token(Token = "0x4012625")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private string _tooltipText;

    [Token(Token = "0x4012626")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Action<InventoryCustomizationSelectorButton> m_OnClick;

    [Token(Token = "0x170038A2")]
    public CustomizationSuite CustomizationSuite
    {
        [Token(Token = "0x6015D9E")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06015D9E nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CustomizationSuite__BackingField;
        }
        [Token(Token = "0x6015D9F")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D9F token=0x6015D9F RVA=0x722910"); }
    }

    [Token(Token = "0x170038A3")]
    public Sprite IconSprite
    {
        [Token(Token = "0x6015DA0")]
        [Address(RVA = "0x158B780", Offset = "0x158A180", VA = "0x18158B780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DA0 token=0x6015DA0 RVA=0x158B780"); }
    }

    [Token(Token = "0x14000461")]
    public event Action<InventoryCustomizationSelectorButton> OnClick
    {
        [Token(Token = "0x6015DA1")]
        [Address(RVA = "0x158B7A0", Offset = "0x158A1A0", VA = "0x18158B7A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DA1 token=0x6015DA1 RVA=0x158B7A0"); }
        [Token(Token = "0x6015DA2")]
        [Address(RVA = "0x158B8C0", Offset = "0x158A2C0", VA = "0x18158B8C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DA2 token=0x6015DA2 RVA=0x158B8C0"); }
    }

    [Token(Token = "0x6015DA3")]
    [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970")]
    public void Init(InventoryCustomizationSelector.TooltipController tooltipController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DA3 token=0x6015DA3 RVA=0x722970");
    }

    [Token(Token = "0x6015DA4")]
    [Address(RVA = "0x158B9E0", Offset = "0x158A3E0", VA = "0x18158B9E0")]
    public void UpdateValue(CustomizationSuite suite, [Optional] string tooltipText, [Optional] Sprite sprite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DA4 token=0x6015DA4 RVA=0x158B9E0");
    }

    [Token(Token = "0x6015DA5")]
    [Address(RVA = "0x158BF60", Offset = "0x158A960", VA = "0x18158BF60")]
    public void SetSelected(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DA5 token=0x6015DA5 RVA=0x158BF60");
    }

    [Token(Token = "0x6015DA6")]
    [Address(RVA = "0x158BFF0", Offset = "0x158A9F0", VA = "0x18158BFF0", Slot = "4")]
    public void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DA6 token=0x6015DA6 RVA=0x158BFF0");
    }

    [Token(Token = "0x6015DA7")]
    [Address(RVA = "0x158C0A0", Offset = "0x158AAA0", VA = "0x18158C0A0", Slot = "5")]
    public void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DA7 token=0x6015DA7 RVA=0x158C0A0");
    }

    [Token(Token = "0x6015DA8")]
    [Address(RVA = "0x158C130", Offset = "0x158AB30", VA = "0x18158C130", Slot = "6")]
    public void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DA8 token=0x6015DA8 RVA=0x158C130");
    }

    [Token(Token = "0x6015DA9")]
    [Address(RVA = "0x158C150", Offset = "0x158AB50", VA = "0x18158C150")]
    public void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DA9 token=0x6015DA9 RVA=0x158C150");
    }

    [Token(Token = "0x6015DAA")]
    [Address(RVA = "0x158C180", Offset = "0x158AB80", VA = "0x18158C180")]
    public InventoryCustomizationSelectorButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015DAA token=0x6015DAA RVA=0x158C180");
    }
}
