// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.UI;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[Token(Token = "0x2000CB3")]
public class Tab : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000CB4")]
    [CompilerGenerated]
    private struct _003CDeselect_003Ed__25 : IAsyncStateMachine
    {
        [Token(Token = "0x4004BE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004BE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4004BE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Tab _003C_003E4__this;

        [Token(Token = "0x4004BE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600581D")]
        [Address(RVA = "0x1F242B0", Offset = "0x1F22CB0", VA = "0x181F242B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600581D token=0x600581D RVA=0x1F242B0");
        }

        [Token(Token = "0x600581E")]
        [Address(RVA = "0x1F24570", Offset = "0x1F22F70", VA = "0x181F24570", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600581E token=0x600581E RVA=0x1F24570");
        }
    }

    [Token(Token = "0x4004BD7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<Tab, bool> m_OnSelectionChanged;

    [Token(Token = "0x4004BD8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    protected GameObject _normalVersion;

    [Token(Token = "0x4004BD9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    protected GameObject _selectedVersion;

    [Token(Token = "0x4004BDA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    protected CanvasGroup _canvasGroup;

    [Token(Token = "0x4004BDB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    protected Image _targetImage;

    [Token(Token = "0x4004BDC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [SerializeField]
    protected Sprite _hoverSprite;

    [Token(Token = "0x4004BDD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [SerializeField]
    protected GameObject _hoverGraphic;

    [Token(Token = "0x4004BDE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    protected GameObject _idleGraphic;

    [Token(Token = "0x4004BDF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    private HoverTooltipArea _disabledTooltip;

    [Token(Token = "0x4004BE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public LocalizedText LocalizedText;

    [Token(Token = "0x4004BE1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public bool Interactable;

    [Token(Token = "0x4004BE2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    protected Sprite _normalSprite;

    [Token(Token = "0x4004BE3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private bool _selected;

    [Token(Token = "0x4004BE4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x81")]
    protected bool _uiSelected;

    [Token(Token = "0x4004BE5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    protected ITabController Controller;

    [Token(Token = "0x17000D62")]
    protected virtual bool CanHandlePointerClick
    {
        [Token(Token = "0x600580C")]
        [Address(RVA = "0x1F23620", Offset = "0x1F22020", VA = "0x181F23620", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600580C token=0x600580C RVA=0x1F23620"); }
    }

    [Token(Token = "0x1400010E")]
    public event Action<Tab, bool> OnSelectionChanged
    {
        [Token(Token = "0x600580A")]
        [Address(RVA = "0x1F23400", Offset = "0x1F21E00", VA = "0x181F23400")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600580A token=0x600580A RVA=0x1F23400"); }
        [Token(Token = "0x600580B")]
        [Address(RVA = "0x1F23510", Offset = "0x1F21F10", VA = "0x181F23510")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600580B token=0x600580B RVA=0x1F23510"); }
    }

    [Token(Token = "0x600580D")]
    [Address(RVA = "0xB5B6F0", Offset = "0xB5A0F0", VA = "0x180B5B6F0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600580D token=0x600580D RVA=0xB5B6F0");
    }

    [Token(Token = "0x600580E")]
    [Address(RVA = "0x1F23640", Offset = "0x1F22040", VA = "0x181F23640", Slot = "8")]
    protected virtual void OnAwake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600580E token=0x600580E RVA=0x1F23640");
    }

    [Token(Token = "0x600580F")]
    [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0", Slot = "9")]
    public virtual void Init(ITabController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600580F token=0x600580F RVA=0x7229E0");
    }

    [Token(Token = "0x6005810")]
    [Address(RVA = "0x1F237F0", Offset = "0x1F221F0", VA = "0x181F237F0", Slot = "4")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005810 token=0x6005810 RVA=0x1F237F0");
    }

    [Token(Token = "0x6005811")]
    [Address(RVA = "0x1F23850", Offset = "0x1F22250", VA = "0x181F23850", Slot = "10")]
    public virtual void HandlePointerClick(bool isSelectedNow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005811 token=0x6005811 RVA=0x1F23850");
    }

    [Token(Token = "0x6005812")]
    [Address(RVA = "0x1F23880", Offset = "0x1F22280", VA = "0x181F23880", Slot = "11")]
    public virtual void Select(bool sendCallback = true, bool uiOnly = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005812 token=0x6005812 RVA=0x1F23880");
    }

    [Token(Token = "0x6005813")]
    [Address(RVA = "0x1F23910", Offset = "0x1F22310", VA = "0x181F23910", Slot = "12")]
    [AsyncStateMachine(typeof(_003CDeselect_003Ed__25))]
    public virtual Task<bool> Deselect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005813 token=0x6005813 RVA=0x1F23910");
    }

    [Token(Token = "0x6005814")]
    [Address(RVA = "0x1F23A90", Offset = "0x1F22490", VA = "0x181F23A90", Slot = "13")]
    protected virtual void UpdateVisual(bool selected, bool uiOnly = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005814 token=0x6005814 RVA=0x1F23A90");
    }

    [Token(Token = "0x6005815")]
    [Address(RVA = "0x1F23B10", Offset = "0x1F22510", VA = "0x181F23B10", Slot = "14")]
    internal virtual void SetInteractable(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005815 token=0x6005815 RVA=0x1F23B10");
    }

    [Token(Token = "0x6005816")]
    [Address(RVA = "0x1F23DB0", Offset = "0x1F227B0", VA = "0x181F23DB0")]
    public void SetDisabledTooltip(string tooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005816 token=0x6005816 RVA=0x1F23DB0");
    }

    [Token(Token = "0x6005817")]
    [Address(RVA = "0x1F23EC0", Offset = "0x1F228C0", VA = "0x181F23EC0")]
    private void UpdateDisabledTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005817 token=0x6005817 RVA=0x1F23EC0");
    }

    [Token(Token = "0x6005818")]
    [Address(RVA = "0x1F23FB0", Offset = "0x1F229B0", VA = "0x181F23FB0")]
    private void UpdateVersion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005818 token=0x6005818 RVA=0x1F23FB0");
    }

    [Token(Token = "0x6005819")]
    [Address(RVA = "0x1F24020", Offset = "0x1F22A20", VA = "0x181F24020", Slot = "15")]
    public virtual void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005819 token=0x6005819 RVA=0x1F24020");
    }

    [Token(Token = "0x600581A")]
    [Address(RVA = "0xBC2860", Offset = "0xBC1260", VA = "0x180BC2860", Slot = "16")]
    public virtual void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600581A token=0x600581A RVA=0xBC2860");
    }

    [Token(Token = "0x600581B")]
    [Address(RVA = "0x1F24040", Offset = "0x1F22A40", VA = "0x181F24040", Slot = "17")]
    public virtual void Hover(bool isHovered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600581B token=0x600581B RVA=0x1F24040");
    }

    [Token(Token = "0x600581C")]
    [Address(RVA = "0x1681220", Offset = "0x167FC20", VA = "0x181681220")]
    public Tab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600581C token=0x600581C RVA=0x1681220");
    }
}
