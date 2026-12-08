// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DG.Tweening;
using EFT.Customization;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200391E")]
public class InventoryCustomizationSelector : MonoBehaviour
{
    [Token(Token = "0x200391F")]
    public class TooltipController
    {
        [Token(Token = "0x4012615")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly SimpleTooltip _tooltip;

        [Token(Token = "0x4012616")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _owner;

        [Token(Token = "0x6015D99")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public TooltipController(SimpleTooltip tooltip)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D99 token=0x6015D99 RVA=0x700780");
        }

        [Token(Token = "0x6015D9A")]
        [Address(RVA = "0x158B150", Offset = "0x1589B50", VA = "0x18158B150")]
        public void ShowTooltip(string message, object owner)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D9A token=0x6015D9A RVA=0x158B150");
        }

        [Token(Token = "0x6015D9B")]
        [Address(RVA = "0x158B1F0", Offset = "0x1589BF0", VA = "0x18158B1F0")]
        public void HideTooltip(object owner)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D9B token=0x6015D9B RVA=0x158B1F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003920")]
    [CompilerGenerated]
    private struct _003CValidateRoot_003Ed__30 : IAsyncStateMachine
    {
        [Token(Token = "0x4012617")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012618")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012619")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public InventoryCustomizationSelector _003C_003E4__this;

        [Token(Token = "0x401261A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015D9C")]
        [Address(RVA = "0x158B280", Offset = "0x1589C80", VA = "0x18158B280", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D9C token=0x6015D9C RVA=0x158B280");
        }

        [Token(Token = "0x6015D9D")]
        [Address(RVA = "0x158B720", Offset = "0x158A120", VA = "0x18158B720", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D9D token=0x6015D9D RVA=0x158B720");
        }
    }

    [Token(Token = "0x4012602")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InventoryCustomizationSelectorButton _selectedItem;

    [Token(Token = "0x4012603")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private InventoryCustomizationSelectorButton _buttonTemplate;

    [Token(Token = "0x4012604")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private TMP_Text _label;

    [Token(Token = "0x4012605")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Transform _buttonsContainer;

    [Token(Token = "0x4012606")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    private CanvasGroup _buttonsRoot;

    [Token(Token = "0x4012607")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Button _toggleButton;

    [Token(Token = "0x4012608")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Image _toggleBackground;

    [Token(Token = "0x4012609")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Transform _buttonArrow;

    [Token(Token = "0x401260A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    private RectTransform _closeSafeClickArea;

    [Token(Token = "0x401260B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [SerializeField]
    private RectTransform _openSafeClickArea;

    [Token(Token = "0x401260C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CanvasGroup _canvasToHide;

    [Token(Token = "0x401260D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private float _tweenTime;

    [Token(Token = "0x401260E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private List<InventoryCustomizationSelectorButton> _buttons;

    [Token(Token = "0x401260F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private bool _isOpen;

    [Token(Token = "0x4012610")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private Action<CustomizationSuite> _suitSelectedHandler;

    [Token(Token = "0x4012611")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private InventoryCustomizationSelectorButton _activeElement;

    [Token(Token = "0x4012612")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private TooltipController _tooltipController;

    [Token(Token = "0x4012613")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private bool _rootSizeValidated;

    [Token(Token = "0x4012614")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private Tween _fadeTween;

    [Token(Token = "0x170038A0")]
    private RectTransform SafeClickArea
    {
        [Token(Token = "0x6015D8D")]
        [Address(RVA = "0x156A150", Offset = "0x1568B50", VA = "0x18156A150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D8D token=0x6015D8D RVA=0x156A150"); }
    }

    [Token(Token = "0x170038A1")]
    public bool IsPointerOverlap
    {
        [Token(Token = "0x6015D8E")]
        [Address(RVA = "0x156A170", Offset = "0x1568B70", VA = "0x18156A170")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D8E token=0x6015D8E RVA=0x156A170"); }
    }

    [Token(Token = "0x6015D8F")]
    [Address(RVA = "0x156A250", Offset = "0x1568C50", VA = "0x18156A250")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D8F token=0x6015D8F RVA=0x156A250");
    }

    [Token(Token = "0x6015D90")]
    [Address(RVA = "0x156A300", Offset = "0x1568D00", VA = "0x18156A300")]
    public void Init(
        IEnumerable<CustomizationSuite> suits,
        CustomizationSuite selectedItem,
        Action<CustomizationSuite> suitSelectedHandler,
        bool isMatching
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D90 token=0x6015D90 RVA=0x156A300");
    }

    [Token(Token = "0x6015D91")]
    [Address(RVA = "0x156AB60", Offset = "0x1569560", VA = "0x18156AB60")]
    public void SetOpenState(bool isOpen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D91 token=0x6015D91 RVA=0x156AB60");
    }

    [Token(Token = "0x6015D92")]
    [Address(RVA = "0x156AB70", Offset = "0x1569570", VA = "0x18156AB70")]
    private void MainButtonClickHandler(InventoryCustomizationSelectorButton _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D92 token=0x6015D92 RVA=0x156AB70");
    }

    [Token(Token = "0x6015D93")]
    [Address(RVA = "0x156AB80", Offset = "0x1569580", VA = "0x18156AB80")]
    private void ButtonClickHandler(InventoryCustomizationSelectorButton sender)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D93 token=0x6015D93 RVA=0x156AB80");
    }

    [Token(Token = "0x6015D94")]
    [Address(RVA = "0x156AE40", Offset = "0x1569840", VA = "0x18156AE40")]
    private void ToggleOpenState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D94 token=0x6015D94 RVA=0x156AE40");
    }

    [Token(Token = "0x6015D95")]
    [Address(RVA = "0x156B410", Offset = "0x1569E10", VA = "0x18156B410")]
    [AsyncStateMachine(typeof(_003CValidateRoot_003Ed__30))]
    private Task ValidateRoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D95 token=0x6015D95 RVA=0x156B410");
    }

    [Token(Token = "0x6015D96")]
    [Address(RVA = "0x156B5C0", Offset = "0x1569FC0", VA = "0x18156B5C0")]
    private Tween DoShow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D96 token=0x6015D96 RVA=0x156B5C0");
    }

    [Token(Token = "0x6015D97")]
    [Address(RVA = "0x156B6A0", Offset = "0x156A0A0", VA = "0x18156B6A0")]
    public void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D97 token=0x6015D97 RVA=0x156B6A0");
    }

    [Token(Token = "0x6015D98")]
    [Address(RVA = "0x156BA70", Offset = "0x156A470", VA = "0x18156BA70")]
    public InventoryCustomizationSelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D98 token=0x6015D98 RVA=0x156BA70");
    }
}
