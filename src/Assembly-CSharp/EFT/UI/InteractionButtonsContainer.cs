// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x2003916")]
public sealed class InteractionButtonsContainer : UIElement, ISubInteractionsWrapper, IPointerExitHandler, IEventSystemHandler
{
    [Token(Token = "0x2003917")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass25_0<T>
        where T : struct, Enum
    {
        [Token(Token = "0x40125E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ContextInteractions<T> contextInteractions;

        [Token(Token = "0x40125E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public InteractionButtonsContainer _003C_003E4__this;

        [Token(Token = "0x40125E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public List<T> prohibitedInteractions;

        [Token(Token = "0x40125E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IReadOnlyDictionary<T, string> names;

        [Token(Token = "0x40125E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IReadOnlyDictionary<T, Sprite> icons;

        [Token(Token = "0x40125EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool autoClose;

        [Token(Token = "0x6015D76")]
        public _003C_003Ec__DisplayClass25_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D76 token=0x6015D76 RVA=unavailable");
        }

        [Token(Token = "0x6015D77")]
        internal void _003CShow_003Eg__EffectsChangeHandler_007C0(IHealthEffect effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D77 token=0x6015D77 RVA=unavailable");
        }

        [Token(Token = "0x6015D78")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D78 token=0x6015D78 RVA=unavailable");
        }

        [Token(Token = "0x6015D79")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D79 token=0x6015D79 RVA=unavailable");
        }

        [Token(Token = "0x6015D7A")]
        internal void _003CShow_003Eg__RequestRedraw_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D7A token=0x6015D7A RVA=unavailable");
        }

        [Token(Token = "0x6015D7B")]
        internal void _003CShow_003Eg__Redraw_007C4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D7B token=0x6015D7B RVA=unavailable");
        }
    }

    [Token(Token = "0x2003918")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x40125EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool autoClose;

        [Token(Token = "0x40125EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public InteractionButtonsContainer _003C_003E4__this;

        [Token(Token = "0x40125ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action onButtonClicked;

        [Token(Token = "0x40125EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action onMouseHover;

        [Token(Token = "0x6015D7C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D7C token=0x6015D7C RVA=0x6C2000");
        }

        [Token(Token = "0x6015D7D")]
        [Address(RVA = "0x1569580", Offset = "0x1567F80", VA = "0x181569580")]
        internal void _003CCreateContextButton_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D7D token=0x6015D7D RVA=0x1569580");
        }

        [Token(Token = "0x6015D7E")]
        [Address(RVA = "0xEB1020", Offset = "0xEAFA20", VA = "0x180EB1020")]
        internal void _003CCreateContextButton_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D7E token=0x6015D7E RVA=0xEB1020");
        }
    }

    [Token(Token = "0x2003919")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass29_0<T>
        where T : struct, Enum
    {
        [Token(Token = "0x40125EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public InteractionButtonsContainer _003C_003E4__this;

        [Token(Token = "0x40125F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SimpleContextMenuButton button;

        [Token(Token = "0x40125F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ContextInteractions<T> contextInteractions;

        [Token(Token = "0x40125F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public T interaction;

        [Token(Token = "0x6015D7F")]
        public _003C_003Ec__DisplayClass29_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D7F token=0x6015D7F RVA=unavailable");
        }

        [Token(Token = "0x6015D80")]
        internal void _003CCreateInternalContextButton_003Eg__OnMouseHover_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D80 token=0x6015D80 RVA=unavailable");
        }

        [Token(Token = "0x6015D81")]
        internal void _003CCreateInternalContextButton_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D81 token=0x6015D81 RVA=unavailable");
        }
    }

    [Token(Token = "0x200391A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass31_0<T>
        where T : struct, Enum
    {
        [Token(Token = "0x40125F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public SimpleContextMenuButton subMenuButton;

        [Token(Token = "0x40125F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public InteractionButtonsContainer _003C_003E4__this;

        [Token(Token = "0x6015D82")]
        public _003C_003Ec__DisplayClass31_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D82 token=0x6015D82 RVA=unavailable");
        }

        [Token(Token = "0x6015D83")]
        internal void _003CSetSubInteractions_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D83 token=0x6015D83 RVA=unavailable");
        }
    }

    [Token(Token = "0x200391B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass33_0
    {
        [Token(Token = "0x40125F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SimpleContextMenuButton button;

        [Token(Token = "0x40125F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public InteractionButtonsContainer _003C_003E4__this;

        [Token(Token = "0x6015D84")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass33_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D84 token=0x6015D84 RVA=0x6C2000");
        }

        [Token(Token = "0x6015D85")]
        [Address(RVA = "0x15695E0", Offset = "0x1567FE0", VA = "0x1815695E0")]
        internal void _003CBindButton_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D85 token=0x6015D85 RVA=0x15695E0");
        }
    }

    [Token(Token = "0x40125D3")]
    private const string ICONS_PATH = "Characteristics/Icons/";

    [Token(Token = "0x40125D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action m__onRealRedraw;

    [Token(Token = "0x40125D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action m_OnCloseRequired;

    [Token(Token = "0x40125D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    public SimpleContextMenu SubMenuTemplate;

    [Token(Token = "0x40125D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    public Transform SubMenuContainer;

    [Token(Token = "0x40125D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private SimpleContextMenuButton _buttonTemplate;

    [Token(Token = "0x40125D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private RectTransform _buttonsContainer;

    [Token(Token = "0x40125DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _background;

    [Token(Token = "0x40125DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private SimpleSpecifiedContextButtons _specifiedButtons;

    [Token(Token = "0x40125DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private UIParent _redrawBinder;

    [Token(Token = "0x40125DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private UIParent _subMenuBinder;

    [Token(Token = "0x40125DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private bool _hasBackground;

    [Token(Token = "0x40125DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private SimpleContextMenu _subMenu;

    [Token(Token = "0x40125E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private SimpleContextMenuButton _subMenuButton;

    [Token(Token = "0x40125E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private readonly Dictionary<SimpleContextMenuButton, UiElementPool<SimpleContextMenuButton>> _buttonPools;

    [Token(Token = "0x40125E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private readonly Dictionary<SimpleContextMenuButton, UiElementPool<SimpleContextMenuButton>> _buttonInstancePools;

    [Token(Token = "0x40125E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private bool _hasIcons;

    [Token(Token = "0x40125E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE9")]
    private bool _redrawRequired;

    [Token(Token = "0x1400045F")]
    private event Action _onRealRedraw
    {
        [Token(Token = "0x6015D65")]
        [Address(RVA = "0x1568240", Offset = "0x1566C40", VA = "0x181568240")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D65 token=0x6015D65 RVA=0x1568240"); }
        [Token(Token = "0x6015D66")]
        [Address(RVA = "0x1568330", Offset = "0x1566D30", VA = "0x181568330")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D66 token=0x6015D66 RVA=0x1568330"); }
    }

    [Token(Token = "0x14000460")]
    public event Action OnCloseRequired
    {
        [Token(Token = "0x6015D67")]
        [Address(RVA = "0x1568420", Offset = "0x1566E20", VA = "0x181568420")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D67 token=0x6015D67 RVA=0x1568420"); }
        [Token(Token = "0x6015D68")]
        [Address(RVA = "0x1568510", Offset = "0x1566F10", VA = "0x181568510")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D68 token=0x6015D68 RVA=0x1568510"); }
    }

    [Token(Token = "0x6015D69")]
    [Address(RVA = "0xCA2AF0", Offset = "0xCA14F0", VA = "0x180CA2AF0")]
    public void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D69 token=0x6015D69 RVA=0xCA2AF0");
    }

    [Token(Token = "0x6015D6A")]
    [Address(RVA = "0x1568600", Offset = "0x1567000", VA = "0x181568600")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D6A token=0x6015D6A RVA=0x1568600");
    }

    [Token(Token = "0x6015D6B")]
    [Address(RVA = "0x1568710", Offset = "0x1567110", VA = "0x181568710")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D6B token=0x6015D6B RVA=0x1568710");
    }

    [Token(Token = "0x6015D6C")]
    public void Show<T>(
        ContextInteractions<T> contextInteractions,
        [Optional] IReadOnlyDictionary<T, string> names,
        [Optional] List<T> prohibitedInteractions,
        [Optional] Item item,
        [Optional] IReadOnlyDictionary<T, Sprite> icons,
        bool autoClose = true
    )
        where T : struct, Enum
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D6C token=0x6015D6C RVA=unavailable");
    }

    [Token(Token = "0x6015D6D")]
    private SimpleContextMenuButton CreateContextButton<T>(
        T key,
        string caption,
        [CanBeNull] Sprite sprite,
        [CanBeNull] Action onButtonClicked,
        [Optional] [CanBeNull] Action onMouseHover,
        bool subMenu = false,
        bool autoClose = true
    )
        where T : Enum
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D6D token=0x6015D6D RVA=unavailable");
    }

    [Token(Token = "0x6015D6E")]
    [Address(RVA = "0x1568740", Offset = "0x1567140", VA = "0x181568740")]
    private SimpleContextMenuButton CreateContextButton(
        string key,
        string caption,
        SimpleContextMenuButton template,
        RectTransform container,
        [CanBeNull] Sprite sprite,
        [CanBeNull] Action onButtonClicked,
        [CanBeNull] Action onMouseHover,
        bool subMenu = false,
        bool autoClose = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D6E token=0x6015D6E RVA=0x1568740");
    }

    [Token(Token = "0x6015D6F")]
    [Address(RVA = "0x1568C10", Offset = "0x1567610", VA = "0x181568C10", Slot = "20")]
    public void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D6F token=0x6015D6F RVA=0x1568C10");
    }

    [Token(Token = "0x6015D70")]
    private void CreateInternalContextButton<T>(
        T interaction,
        ContextInteractions<T> contextInteractions,
        string caption,
        [CanBeNull] Sprite sprite,
        bool autoClose
    )
        where T : struct, Enum
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D70 token=0x6015D70 RVA=unavailable");
    }

    [Token(Token = "0x6015D71")]
    [Address(RVA = "0x1568F70", Offset = "0x1567970", VA = "0x181568F70")]
    private void CreateDynamicContextButton(DynamicContextInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D71 token=0x6015D71 RVA=0x1568F70");
    }

    [Token(Token = "0x6015D72")]
    public void SetSubInteractions<T>(ContextInteractions<T> contextInteractions)
        where T : struct, Enum
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D72 token=0x6015D72 RVA=unavailable");
    }

    [Token(Token = "0x6015D73")]
    [Address(RVA = "0x1569120", Offset = "0x1567B20", VA = "0x181569120")]
    private void CloseSubMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D73 token=0x6015D73 RVA=0x1569120");
    }

    [Token(Token = "0x6015D74")]
    [Address(RVA = "0x1569150", Offset = "0x1567B50", VA = "0x181569150")]
    private void BindButton(SimpleContextMenuButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D74 token=0x6015D74 RVA=0x1569150");
    }

    [Token(Token = "0x6015D75")]
    [Address(RVA = "0x15692C0", Offset = "0x1567CC0", VA = "0x1815692C0")]
    public InteractionButtonsContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015D75 token=0x6015D75 RVA=0x15692C0");
    }
}
