// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diz.Binding;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003C4C")]
public abstract class BaseDropDownBox : InteractableElement, IPointerExitHandler, IEventSystemHandler, IPointerEnterHandler
{
    [Token(Token = "0x2003C4D")]
    private struct DropDownItem
    {
        [Token(Token = "0x40137F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string Label;

        [Token(Token = "0x40137F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public bool Enabled;
    }

    [Token(Token = "0x2003C4E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass31_0
    {
        [Token(Token = "0x40137FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BaseDropDownBox _003C_003E4__this;

        [Token(Token = "0x40137FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Func<IEnumerable<string>> values;

        [Token(Token = "0x40137FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Func<int, bool> validator;

        [Token(Token = "0x6016EE1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass31_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EE1 token=0x6016EE1 RVA=0x6C2000");
        }

        [Token(Token = "0x6016EE2")]
        [Address(RVA = "0x1744B90", Offset = "0x1743590", VA = "0x181744B90")]
        internal void _003CShow_003Eg__UpdateValues_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EE2 token=0x6016EE2 RVA=0x1744B90");
        }
    }

    [Token(Token = "0x2003C4F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass33_0
    {
        [Token(Token = "0x40137FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int index;

        [Token(Token = "0x40137FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BaseDropDownBox _003C_003E4__this;

        [Token(Token = "0x6016EE3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass33_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EE3 token=0x6016EE3 RVA=0x6C2000");
        }

        [Token(Token = "0x6016EE4")]
        [Address(RVA = "0x1744E00", Offset = "0x1743800", VA = "0x181744E00")]
        internal void _003CToggleMenu_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EE4 token=0x6016EE4 RVA=0x1744E00");
        }
    }

    [Token(Token = "0x40137EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private RectTransform _openPanel;

    [Token(Token = "0x40137ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private RectTransform _elementsContainer;

    [Token(Token = "0x40137EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Button _elementTemplate;

    [Token(Token = "0x40137EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private readonly BindableEvent<int> _onValueChanged;

    [Token(Token = "0x40137F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private readonly BindableEvent<int> _onDropdownClosed;

    [Token(Token = "0x40137F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private Vector2 _openPanelPosition;

    [Token(Token = "0x40137F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private bool _currentToggleState;

    [Token(Token = "0x40137F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC9")]
    private bool _hover;

    [Token(Token = "0x40137F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private readonly List<DropDownItem> _values;

    [Token(Token = "0x40137F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private bool _isInit;

    [Token(Token = "0x40137F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private Func<int, bool> _validator;

    [Token(Token = "0x40137F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private int CurrentIndex__BackingField;

    [Token(Token = "0x17003A4A")]
    public IBindableEvent<int> OnValueChanged
    {
        [Token(Token = "0x6016EC3")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EC3 token=0x6016EC3 RVA=0x722BC0"); }
    }

    [Token(Token = "0x17003A4B")]
    public IBindableEvent<int> OnDropdownClosed
    {
        [Token(Token = "0x6016EC4")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EC4 token=0x6016EC4 RVA=0x722C30"); }
    }

    [Token(Token = "0x17003A4C")]
    public int CurrentIndex
    {
        [Token(Token = "0x6016EC5")]
        [Address(RVA = "0x729AF0", Offset = "0x7284F0", VA = "0x180729AF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016EC5 nativeRVA=0x729AF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentIndex__BackingField;
        }
        [Token(Token = "0x6016EC6")]
        [Address(RVA = "0x729B00", Offset = "0x728500", VA = "0x180729B00")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06016EC6 nativeRVA=0x729B00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentIndex__BackingField = value;
        }
    }

    [Token(Token = "0x17003A4D")]
    protected bool CurrentState
    {
        [Token(Token = "0x6016EC7")]
        [Address(RVA = "0x171B860", Offset = "0x171A260", VA = "0x18171B860")]
        get
        {
            // Reimplemented token=0x06016EC7 nativeRVA=0x171B860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentToggleState;
        }
    }

    [Token(Token = "0x17003A4E")]
    protected RectTransform ElementsContainer
    {
        [Token(Token = "0x6016EC8")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        get
        {
            // Reimplemented token=0x06016EC8 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._elementsContainer;
        }
    }

    [Token(Token = "0x17003A4F")]
    public override bool Interactable
    {
        [Token(Token = "0x6016EC9")]
        [Address(RVA = "0x1485540", Offset = "0x1483F40", VA = "0x181485540", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EC9 token=0x6016EC9 RVA=0x1485540"); }
        [Token(Token = "0x6016ECA")]
        [Address(RVA = "0x1743230", Offset = "0x1741C30", VA = "0x181743230", Slot = "20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ECA token=0x6016ECA RVA=0x1743230"); }
    }

    [Token(Token = "0x17003A50")]
    protected RectTransform OpenPanel
    {
        [Token(Token = "0x6016ECB")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        get
        {
            // Reimplemented token=0x06016ECB nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._openPanel;
        }
    }

    [Token(Token = "0x6016ECC")]
    [Address(RVA = "0x17432C0", Offset = "0x1741CC0", VA = "0x1817432C0")]
    [UsedImplicitly]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ECC token=0x6016ECC RVA=0x17432C0");
    }

    [Token(Token = "0x6016ECD")]
    [Address(RVA = "0x17432E0", Offset = "0x1741CE0", VA = "0x1817432E0", Slot = "23")]
    protected virtual void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ECD token=0x6016ECD RVA=0x17432E0");
    }

    [Token(Token = "0x6016ECE")]
    [Address(RVA = "0x1743470", Offset = "0x1741E70", VA = "0x181743470")]
    public void Show(Func<IEnumerable<string>> values, [Optional] Func<int, bool> validator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ECE token=0x6016ECE RVA=0x1743470");
    }

    [Token(Token = "0x6016ECF")]
    [Address(RVA = "0x17435E0", Offset = "0x1741FE0", VA = "0x1817435E0", Slot = "24")]
    public virtual void Show(IEnumerable<string> values, [Optional] Func<int, bool> validator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ECF token=0x6016ECF RVA=0x17435E0");
    }

    [Token(Token = "0x6016ED0")]
    [Address(RVA = "0x1743A70", Offset = "0x1742470", VA = "0x181743A70")]
    protected void ToggleMenu(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ED0 token=0x6016ED0 RVA=0x1743A70");
    }

    [Token(Token = "0x6016ED1")]
    [Address(RVA = "0x1744240", Offset = "0x1742C40", VA = "0x181744240")]
    internal void ClearContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ED1 token=0x6016ED1 RVA=0x1744240");
    }

    [Token(Token = "0x6016ED2")]
    [Address(RVA = "0x17444F0", Offset = "0x1742EF0", VA = "0x1817444F0")]
    public void UpdateValue(
        int value,
        [Optional] [DefaultParameterValue(true)] bool sendCallback,
        [Optional] int? min,
        [Optional] int? max,
        bool playSound = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ED2 token=0x6016ED2 RVA=0x17444F0");
    }

    [Token(Token = "0x6016ED3")]
    [Address(RVA = "0x17446C0", Offset = "0x17430C0", VA = "0x1817446C0", Slot = "25")]
    [UsedImplicitly]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ED3 token=0x6016ED3 RVA=0x17446C0");
    }

    [Token(Token = "0x6016ED4")]
    [Address(RVA = "0x17447D0", Offset = "0x17431D0", VA = "0x1817447D0", Slot = "26")]
    protected virtual void HoverDropDownEventHandler(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ED4 token=0x6016ED4 RVA=0x17447D0");
    }

    [Token(Token = "0x6016ED5")]
    [Address(RVA = "0x17447E0", Offset = "0x17431E0", VA = "0x1817447E0")]
    public void SetState(bool open)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ED5 token=0x6016ED5 RVA=0x17447E0");
    }

    [Token(Token = "0x6016ED6")]
    [Address(RVA = "0x1744830", Offset = "0x1743230", VA = "0x181744830", Slot = "22")]
    private void UnityEngine_002EEventSystems_002EIPointerEnterHandler_002EOnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ED6 token=0x6016ED6 RVA=0x1744830");
    }

    [Token(Token = "0x6016ED7")]
    [Address(RVA = "0x1744880", Offset = "0x1743280", VA = "0x181744880", Slot = "21")]
    private void UnityEngine_002EEventSystems_002EIPointerExitHandler_002EOnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ED7 token=0x6016ED7 RVA=0x1744880");
    }

    [Token(Token = "0x6016ED8")]
    [Address(RVA = "0x17448A0", Offset = "0x17432A0", VA = "0x1817448A0")]
    public void SetLabelText(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ED8 token=0x6016ED8 RVA=0x17448A0");
    }

    [Token(Token = "0x6016ED9")]
    [Address(RVA = "0x17448C0", Offset = "0x17432C0", VA = "0x1817448C0", Slot = "27")]
    public virtual void SetSpriteAsset(TMP_SpriteAsset asset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016ED9 token=0x6016ED9 RVA=0x17448C0");
    }

    [Token(Token = "0x6016EDA")]
    [Address(RVA = "0x1744980", Offset = "0x1743380", VA = "0x181744980", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EDA token=0x6016EDA RVA=0x1744980");
    }

    [Token(Token = "0x6016EDB")]
    protected abstract void SetPanelState(bool open);

    [Token(Token = "0x6016EDC")]
    protected abstract void SetTextInternal(string text);

    [Token(Token = "0x6016EDD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "30")]
    protected virtual void OnMenuStateChanged(bool open)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EDD token=0x6016EDD RVA=0x6C2000");
    }

    [Token(Token = "0x6016EDE")]
    [Address(RVA = "0x17449B0", Offset = "0x17433B0", VA = "0x1817449B0")]
    protected BaseDropDownBox()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EDE token=0x6016EDE RVA=0x17449B0");
    }

    [Token(Token = "0x6016EDF")]
    [Address(RVA = "0x1744B70", Offset = "0x1743570", VA = "0x181744B70")]
    [CompilerGenerated]
    private void _003CInit_003Eb__30_0(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EDF token=0x6016EDF RVA=0x1744B70");
    }

    [Token(Token = "0x6016EE0")]
    [Address(RVA = "0x1744880", Offset = "0x1743280", VA = "0x181744880")]
    [CompilerGenerated]
    private void _003CInit_003Eb__30_1(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EE0 token=0x6016EE0 RVA=0x1744880");
    }
}
