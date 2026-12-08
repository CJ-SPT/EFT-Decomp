// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Diz.Binding;
using EFT.InventoryLogic;
using EFT.Prestige;
using EFT.SeasonBP;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Seasons;

[Token(Token = "0x2003FAD")]
public sealed class BattlePassExchangeDocumentView
    : UIElement,
        IPointerDownHandler,
        IEventSystemHandler,
        IPointerUpHandler,
        IPointerEnterHandler,
        IPointerExitHandler
{
    [Token(Token = "0x2003FAE")]
    private enum EDocumentState
    {
        [Token(Token = "0x4014A98")]
        Loading,

        [Token(Token = "0x4014A99")]
        Present,
    }

    [Token(Token = "0x2003FAF")]
    public enum EDocumentPresentSubState
    {
        [Token(Token = "0x4014A9B")]
        DefaultPresented,

        [Token(Token = "0x4014A9C")]
        Selected,

        [Token(Token = "0x4014A9D")]
        Disabled,
    }

    [Serializable]
    [Token(Token = "0x2003FB0")]
    public struct BattlePassDocumentStatePair
    {
        [Token(Token = "0x4014A9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EDocumentPresentSubState StateType;

        [Token(Token = "0x4014A9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public GameObject Target;
    }

    [Serializable]
    [Token(Token = "0x2003FB1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4014AA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014AA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<BattlePassItem, int> _003C_003E9__29_2;

        [Token(Token = "0x4014AA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Image, bool> _003C_003E9__39_0;

        [Token(Token = "0x60184D8")]
        [Address(RVA = "0x18EF3C0", Offset = "0x18EDDC0", VA = "0x1818EF3C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184D8 token=0x60184D8 RVA=0x18EF3C0");
        }

        [Token(Token = "0x60184D9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184D9 token=0x60184D9 RVA=0x6C2000");
        }

        [Token(Token = "0x60184DA")]
        [Address(RVA = "0x768970", Offset = "0x767370", VA = "0x180768970")]
        internal int _003CShow_003Eb__29_2(BattlePassItem item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184DA token=0x60184DA RVA=0x768970");
        }

        [Token(Token = "0x60184DB")]
        [Address(RVA = "0x18EF460", Offset = "0x18EDE60", VA = "0x1818EF460")]
        internal bool _003CUpdateIcon_003Eb__39_0(Image icon)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184DB token=0x60184DB RVA=0x18EF460");
        }
    }

    [Token(Token = "0x2003FB2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass29_0
    {
        [Token(Token = "0x4014AA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IBindableList<BattlePassItem> items;

        [Token(Token = "0x4014AA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public IBindableListWithEvent<BattlePassDocumentScheme> selectedDocuments;

        [Token(Token = "0x4014AA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassDocumentScheme document;

        [Token(Token = "0x4014AA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BattlePassExchangeDocumentView _003C_003E4__this;

        [Token(Token = "0x60184DC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass29_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184DC token=0x60184DC RVA=0x6C2000");
        }

        [Token(Token = "0x60184DD")]
        [Address(RVA = "0x18EF530", Offset = "0x18EDF30", VA = "0x1818EF530")]
        internal void _003CShow_003Eb__0(BattlePassItem _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184DD token=0x60184DD RVA=0x18EF530");
        }

        [Token(Token = "0x60184DE")]
        [Address(RVA = "0x18EF540", Offset = "0x18EDF40", VA = "0x1818EF540")]
        internal void _003CShow_003Eg__UpdateCount_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184DE token=0x60184DE RVA=0x18EF540");
        }

        [Token(Token = "0x60184DF")]
        [Address(RVA = "0x18EF760", Offset = "0x18EE160", VA = "0x1818EF760")]
        internal bool _003CShow_003Eb__3(BattlePassDocumentScheme scheme)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184DF token=0x60184DF RVA=0x18EF760");
        }
    }

    [Token(Token = "0x2003FB3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass32_0
    {
        [Token(Token = "0x4014AA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BattlePassExchangeDocumentView _003C_003E4__this;

        [Token(Token = "0x4014AA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Item item;

        [Token(Token = "0x60184E0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass32_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184E0 token=0x60184E0 RVA=0x6C2000");
        }

        [Token(Token = "0x60184E1")]
        [Address(RVA = "0x18EF770", Offset = "0x18EE170", VA = "0x1818EF770")]
        internal void _003CShowInternal_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184E1 token=0x60184E1 RVA=0x18EF770");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FB4")]
    [CompilerGenerated]
    private struct _003CUpdateIcon_003Ed__39 : IAsyncStateMachine
    {
        [Token(Token = "0x4014AA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014AAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014AAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassExchangeDocumentView _003C_003E4__this;

        [Token(Token = "0x4014AAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ImageData image;

        [Token(Token = "0x4014AAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IImageLoader imageLoader;

        [Token(Token = "0x4014AAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Image _003CfirstIcon_003E5__2;

        [Token(Token = "0x4014AAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private CancellationToken _003CcancellationToken_003E5__3;

        [Token(Token = "0x4014AB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60184E2")]
        [Address(RVA = "0x18EF880", Offset = "0x18EE280", VA = "0x1818EF880", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184E2 token=0x60184E2 RVA=0x18EF880");
        }

        [Token(Token = "0x60184E3")]
        [Address(RVA = "0x18F0280", Offset = "0x18EEC80", VA = "0x1818F0280", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184E3 token=0x60184E3 RVA=0x18F0280");
        }
    }

    [Token(Token = "0x4014A83")]
    private const float COUNT_PUNCH_DURATION = 0.15f;

    [Token(Token = "0x4014A84")]
    private const float PRESS_SCALE_DURATION = 0.08f;

    [Token(Token = "0x4014A85")]
    private const float PRESS_SCALE = 0.97f;

    [Token(Token = "0x4014A86")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Vector3 COUNT_PUNCH_SCALE;

    [Token(Token = "0x4014A87")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Button _button;

    [Token(Token = "0x4014A88")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image[] _icons;

    [Token(Token = "0x4014A89")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    public TMP_Text[] _countFields;

    [Token(Token = "0x4014A8A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _chooseOnOtherSideIcon;

    [Token(Token = "0x4014A8B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _chooseOnOtherSide;

    [Token(Token = "0x4014A8C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _presentState;

    [Token(Token = "0x4014A8D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _loadingState;

    [Token(Token = "0x4014A8E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private BattlePassDocumentStatePair[] _exchangeStates;

    [Token(Token = "0x4014A8F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private bool? _setSelectedOnOtherSideLastState;

    [Token(Token = "0x4014A90")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB4")]
    private EDocumentPresentSubState _presentLastState;

    [Token(Token = "0x4014A91")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private BattlePassDocumentScheme _documentScheme;

    [Token(Token = "0x4014A92")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private EUISoundType _clickSound;

    [Token(Token = "0x4014A93")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    [SerializeField]
    private EUISoundType _hoverSound;

    [Token(Token = "0x4014A94")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private LayoutElement _layoutElement;

    [Token(Token = "0x4014A95")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private readonly BindableEvent<(Item, BattlePassExchangeDocumentView)> _onClick;

    [Token(Token = "0x4014A96")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private int _count;

    [Token(Token = "0x17003CC6")]
    public LayoutElement LayoutElement
    {
        [Token(Token = "0x60184C4")]
        [Address(RVA = "0x18ED5F0", Offset = "0x18EBFF0", VA = "0x1818ED5F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184C4 token=0x60184C4 RVA=0x18ED5F0"); }
    }

    [Token(Token = "0x17003CC7")]
    public IBindableEvent<(Item, BattlePassExchangeDocumentView)> OnClick
    {
        [Token(Token = "0x60184C5")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184C5 token=0x60184C5 RVA=0x702D70"); }
    }

    [Token(Token = "0x17003CC8")]
    public int Count
    {
        [Token(Token = "0x60184C6")]
        [Address(RVA = "0x18ED750", Offset = "0x18EC150", VA = "0x1818ED750")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184C6 token=0x60184C6 RVA=0x18ED750"); }
    }

    [Token(Token = "0x60184C7")]
    [Address(RVA = "0x18EDA20", Offset = "0x18EC420", VA = "0x1818EDA20")]
    public void Show(
        BattlePassController controller,
        BattlePassDocumentScheme document,
        IBindableListWithEvent<BattlePassDocumentScheme> selectedDocuments,
        IImageLoader imageLoader
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184C7 token=0x60184C7 RVA=0x18EDA20");
    }

    [Token(Token = "0x60184C8")]
    [Address(RVA = "0x18EDEA0", Offset = "0x18EC8A0", VA = "0x1818EDEA0")]
    public void Show(BattlePassDocumentScheme target, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184C8 token=0x60184C8 RVA=0x18EDEA0");
    }

    [Token(Token = "0x60184C9")]
    [Address(RVA = "0x18EDF60", Offset = "0x18EC960", VA = "0x1818EDF60")]
    public void Show(BattlePassItemExchangeSettings exchangeSettings, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184C9 token=0x60184C9 RVA=0x18EDF60");
    }

    [Token(Token = "0x60184CA")]
    [Address(RVA = "0x18EE000", Offset = "0x18ECA00", VA = "0x1818EE000")]
    private void ShowInternal(Item item, ImageData image, int count, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184CA token=0x60184CA RVA=0x18EE000");
    }

    [Token(Token = "0x60184CB")]
    [Address(RVA = "0x18EE330", Offset = "0x18ECD30", VA = "0x1818EE330", Slot = "19")]
    public void OnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184CB token=0x60184CB RVA=0x18EE330");
    }

    [Token(Token = "0x60184CC")]
    [Address(RVA = "0x18EE3B0", Offset = "0x18ECDB0", VA = "0x1818EE3B0", Slot = "20")]
    public void OnPointerUp(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184CC token=0x60184CC RVA=0x18EE3B0");
    }

    [Token(Token = "0x60184CD")]
    [Address(RVA = "0x18EE4B0", Offset = "0x18ECEB0", VA = "0x1818EE4B0")]
    private void TryPlayButtonSound(EUISoundType soundType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184CD token=0x60184CD RVA=0x18EE4B0");
    }

    [Token(Token = "0x60184CE")]
    [Address(RVA = "0x18EE500", Offset = "0x18ECF00", VA = "0x1818EE500")]
    private void OnButtonClicked(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184CE token=0x60184CE RVA=0x18EE500");
    }

    [Token(Token = "0x60184CF")]
    [Address(RVA = "0x18EE600", Offset = "0x18ED000", VA = "0x1818EE600", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184CF token=0x60184CF RVA=0x18EE600");
    }

    [Token(Token = "0x60184D0")]
    [Address(RVA = "0x18EE830", Offset = "0x18ED230", VA = "0x1818EE830")]
    public void SetPresentState(EDocumentPresentSubState subState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184D0 token=0x60184D0 RVA=0x18EE830");
    }

    [Token(Token = "0x60184D1")]
    [Address(RVA = "0x18EE960", Offset = "0x18ED360", VA = "0x1818EE960")]
    [AsyncStateMachine(typeof(_003CUpdateIcon_003Ed__39))]
    private Task UpdateIcon(ImageData image, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184D1 token=0x60184D1 RVA=0x18EE960");
    }

    [Token(Token = "0x60184D2")]
    [Address(RVA = "0x18EEBE0", Offset = "0x18ED5E0", VA = "0x1818EEBE0")]
    public void SetSelectedOnOtherSide(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184D2 token=0x60184D2 RVA=0x18EEBE0");
    }

    [Token(Token = "0x60184D3")]
    [Address(RVA = "0x18EF020", Offset = "0x18EDA20", VA = "0x1818EF020")]
    private void SetState(EDocumentState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184D3 token=0x60184D3 RVA=0x18EF020");
    }

    [Token(Token = "0x60184D4")]
    [Address(RVA = "0x18EF080", Offset = "0x18EDA80", VA = "0x1818EF080", Slot = "21")]
    public void OnPointerEnter(PointerEventData _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184D4 token=0x60184D4 RVA=0x18EF080");
    }

    [Token(Token = "0x60184D5")]
    [Address(RVA = "0x18EF230", Offset = "0x18EDC30", VA = "0x1818EF230", Slot = "22")]
    public void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184D5 token=0x60184D5 RVA=0x18EF230");
    }

    [Token(Token = "0x60184D6")]
    [Address(RVA = "0x18EF2A0", Offset = "0x18EDCA0", VA = "0x1818EF2A0")]
    public BattlePassExchangeDocumentView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184D6 token=0x60184D6 RVA=0x18EF2A0");
    }

    [Token(Token = "0x60184D7")]
    [Address(RVA = "0x18EF360", Offset = "0x18EDD60", VA = "0x1818EF360")]
    static BattlePassExchangeDocumentView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184D7 token=0x60184D7 RVA=0x18EF360");
    }
}
