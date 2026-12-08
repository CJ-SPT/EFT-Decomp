// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Ragfair;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.HandBook;

[Token(Token = "0x20031F2")]
public sealed class HandbookScreen : EftScreen<HandbookScreen.HandbookScreenController, HandbookScreen>
{
    [Token(Token = "0x20031F3")]
    public sealed class HandbookScreenController : EftScreenManager.EftScreenController<HandbookScreenController, HandbookScreen>
    {
        [Token(Token = "0x40102B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public readonly InventoryController InventoryController;

        [Token(Token = "0x40102B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public readonly IEftSession Session;

        [Token(Token = "0x40102B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public readonly Handbook Handbook;

        [Token(Token = "0x40102B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public readonly IHealthController HealthController;

        [Token(Token = "0x40102B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        [CompilerGenerated]
        private string ShowAtCategory__BackingField;

        [Token(Token = "0x40102B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        [CompilerGenerated]
        private string ShowAtItem__BackingField;

        [Token(Token = "0x170030C6")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6012F35")]
            [Address(RVA = "0xF196C0", Offset = "0xF180C0", VA = "0x180F196C0", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F35 token=0x6012F35 RVA=0xF196C0"); }
        }

        [Token(Token = "0x170030C7")]
        public string ShowAtCategory
        {
            [Token(Token = "0x6012F36")]
            [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06012F36 nativeRVA=0x722900.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ShowAtCategory__BackingField;
            }
            [Token(Token = "0x6012F37")]
            [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F37 token=0x6012F37 RVA=0x722910"); }
        }

        [Token(Token = "0x170030C8")]
        public string ShowAtItem
        {
            [Token(Token = "0x6012F38")]
            [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06012F38 nativeRVA=0x702D60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ShowAtItem__BackingField;
            }
            [Token(Token = "0x6012F39")]
            [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F39 token=0x6012F39 RVA=0x722970"); }
        }

        [Token(Token = "0x6012F3A")]
        [Address(RVA = "0x11CC6D0", Offset = "0x11CB0D0", VA = "0x1811CC6D0")]
        public HandbookScreenController(
            InventoryController inventoryController,
            IEftSession session,
            Handbook handbook,
            IHealthController healthController
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F3A token=0x6012F3A RVA=0x11CC6D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20031F4")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x40102B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40102BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40102BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HandbookScreen _003C_003E4__this;

        [Token(Token = "0x40102BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public InventoryController inventoryController;

        [Token(Token = "0x40102BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IEftSession session;

        [Token(Token = "0x40102BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public IHealthController healthController;

        [Token(Token = "0x40102BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Handbook handbook;

        [Token(Token = "0x40102C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public string showAtCategory;

        [Token(Token = "0x40102C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public string showAtItem;

        [Token(Token = "0x40102C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012F3B")]
        [Address(RVA = "0x11CC870", Offset = "0x11CB270", VA = "0x1811CC870", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F3B token=0x6012F3B RVA=0x11CC870");
        }

        [Token(Token = "0x6012F3C")]
        [Address(RVA = "0x11CD090", Offset = "0x11CBA90", VA = "0x1811CD090", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F3C token=0x6012F3C RVA=0x11CD090");
        }
    }

    [Token(Token = "0x40102AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x40102B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private HandbookCategoriesPanel _categoriesPanel;

    [Token(Token = "0x40102B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x40102B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private NodeBaseView _selectedItemPanel;

    [Token(Token = "0x6012F2B")]
    [Address(RVA = "0x11CBC80", Offset = "0x11CA680", VA = "0x1811CBC80")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F2B token=0x6012F2B RVA=0x11CBC80");
    }

    [Token(Token = "0x6012F2C")]
    [Address(RVA = "0x11CBD30", Offset = "0x11CA730", VA = "0x1811CBD30", Slot = "25")]
    public override void Show(HandbookScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F2C token=0x6012F2C RVA=0x11CBD30");
    }

    [Token(Token = "0x6012F2D")]
    [Address(RVA = "0x11CBE30", Offset = "0x11CA830", VA = "0x1811CBE30")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__7))]
    private Task Show(
        InventoryController inventoryController,
        IEftSession session,
        Handbook handbook,
        IHealthController healthController,
        string showAtCategory,
        string showAtItem
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F2D token=0x6012F2D RVA=0x11CBE30");
    }

    [Token(Token = "0x6012F2E")]
    [Address(RVA = "0x11CC1F0", Offset = "0x11CABF0", VA = "0x1811CC1F0")]
    public void SelectCategory(string categoryId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F2E token=0x6012F2E RVA=0x11CC1F0");
    }

    [Token(Token = "0x6012F2F")]
    [Address(RVA = "0x11CC2D0", Offset = "0x11CACD0", VA = "0x1811CC2D0")]
    public void SelectItem(string itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F2F token=0x6012F2F RVA=0x11CC2D0");
    }

    [Token(Token = "0x6012F30")]
    [Address(RVA = "0x11CC360", Offset = "0x11CAD60", VA = "0x1811CC360", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F30 token=0x6012F30 RVA=0x11CC360");
    }

    [Token(Token = "0x6012F31")]
    [Address(RVA = "0x11CC480", Offset = "0x11CAE80", VA = "0x1811CC480", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F31 token=0x6012F31 RVA=0x11CC480");
    }

    [Token(Token = "0x6012F32")]
    [Address(RVA = "0x11CC4F0", Offset = "0x11CAEF0", VA = "0x1811CC4F0")]
    public HandbookScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F32 token=0x6012F32 RVA=0x11CC4F0");
    }

    [Token(Token = "0x6012F33")]
    [Address(RVA = "0x11CC530", Offset = "0x11CAF30", VA = "0x1811CC530")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__5_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F33 token=0x6012F33 RVA=0x11CC530");
    }

    [Token(Token = "0x6012F34")]
    [Address(RVA = "0x11CC580", Offset = "0x11CAF80", VA = "0x1811CC580")]
    [CompilerGenerated]
    private void _003CShow_003Eb__7_0(NodeBaseView view, string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F34 token=0x6012F34 RVA=0x11CC580");
    }
}
