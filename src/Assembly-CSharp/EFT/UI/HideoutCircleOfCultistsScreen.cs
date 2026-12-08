// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UI.Hideout;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003889")]
[UsedImplicitly]
public sealed class HideoutCircleOfCultistsScreen
    : AbstractHideoutAreaTransferItemsScreen<
        HideoutCircleOfCultistsScreen.HideoutCircleOfCultistsScreenController,
        HideoutCircleOfCultistsScreen
    >
{
    [Token(Token = "0x200388A")]
    public sealed class HideoutCircleOfCultistsScreenController : BaseHideoutAreaTransferItemsScreenController
    {
        [Token(Token = "0x17003831")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6015A54")]
            [Address(RVA = "0xF0CBB0", Offset = "0xF0B5B0", VA = "0x180F0CBB0", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A54 token=0x6015A54 RVA=0xF0CBB0"); }
        }

        [Token(Token = "0x17003832")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6015A55")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A55 token=0x6015A55 RVA=0xB5B000"); }
        }

        [Token(Token = "0x17003833")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6015A56")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A56 token=0x6015A56 RVA=0xB5B000"); }
        }

        [Token(Token = "0x6015A57")]
        [Address(RVA = "0x1521B60", Offset = "0x1520560", VA = "0x181521B60")]
        public HideoutCircleOfCultistsScreenController(AreaData areaData, IEftSession session, InventoryController inventoryController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A57 token=0x6015A57 RVA=0x1521B60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200388B")]
    [CompilerGenerated]
    private struct _003CTryDonateItems_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x4012352")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012353")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012354")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutCircleOfCultistsScreen _003C_003E4__this;

        [Token(Token = "0x4012355")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015A58")]
        [Address(RVA = "0x1521BE0", Offset = "0x15205E0", VA = "0x181521BE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A58 token=0x6015A58 RVA=0x1521BE0");
        }

        [Token(Token = "0x6015A59")]
        [Address(RVA = "0x15221B0", Offset = "0x1520BB0", VA = "0x1815221B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A59 token=0x6015A59 RVA=0x15221B0");
        }
    }

    [Token(Token = "0x401234E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [SerializeField]
    private DefaultUIButton _donateButton;

    [Token(Token = "0x401234F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private BaseHideoutScheme _productionScheme;

    [Token(Token = "0x4012350")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private ItemsProducerBase _producer;

    [Token(Token = "0x4012351")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private bool _canSendFinishCraftRequest;

    [Token(Token = "0x6015A48")]
    [Address(RVA = "0x1520940", Offset = "0x151F340", VA = "0x181520940", Slot = "27")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A48 token=0x6015A48 RVA=0x1520940");
    }

    [Token(Token = "0x6015A49")]
    [Address(RVA = "0x1520A10", Offset = "0x151F410", VA = "0x181520A10", Slot = "25")]
    public override void Show(HideoutCircleOfCultistsScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A49 token=0x6015A49 RVA=0x1520A10");
    }

    [Token(Token = "0x6015A4A")]
    [Address(RVA = "0x15211E0", Offset = "0x151FBE0", VA = "0x1815211E0")]
    private void OnItemRemoved(RemoveItemEventArgs removeInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A4A token=0x6015A4A RVA=0x15211E0");
    }

    [Token(Token = "0x6015A4B")]
    [Address(RVA = "0x15211E0", Offset = "0x151FBE0", VA = "0x1815211E0")]
    private void OnItemAdded(AddItemEventArgs addInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A4B token=0x6015A4B RVA=0x15211E0");
    }

    [Token(Token = "0x6015A4C")]
    [Address(RVA = "0x1521240", Offset = "0x151FC40", VA = "0x181521240")]
    private void FinishProduction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A4C token=0x6015A4C RVA=0x1521240");
    }

    [Token(Token = "0x6015A4D")]
    [Address(RVA = "0x15212E0", Offset = "0x151FCE0", VA = "0x1815212E0")]
    private void SetInteractivityAndFinishCraft()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A4D token=0x6015A4D RVA=0x15212E0");
    }

    [Token(Token = "0x6015A4E")]
    [Address(RVA = "0x1521470", Offset = "0x151FE70", VA = "0x181521470")]
    private void UpdateDonateButtonBlock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A4E token=0x6015A4E RVA=0x1521470");
    }

    [Token(Token = "0x6015A4F")]
    [Address(RVA = "0x15215E0", Offset = "0x151FFE0", VA = "0x1815215E0")]
    private void OnDonateButtonClick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A4F token=0x6015A4F RVA=0x15215E0");
    }

    [Token(Token = "0x6015A50")]
    [Address(RVA = "0x1521820", Offset = "0x1520220", VA = "0x181521820")]
    [AsyncStateMachine(typeof(_003CTryDonateItems_003Ed__13))]
    private Task TryDonateItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A50 token=0x6015A50 RVA=0x1521820");
    }

    [Token(Token = "0x6015A51")]
    [Address(RVA = "0x15219D0", Offset = "0x15203D0", VA = "0x1815219D0")]
    public HideoutCircleOfCultistsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A51 token=0x6015A51 RVA=0x15219D0");
    }

    [Token(Token = "0x6015A52")]
    [Address(RVA = "0x1521A20", Offset = "0x1520420", VA = "0x181521A20")]
    [CompilerGenerated]
    private void _003CShow_003Eb__6_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A52 token=0x6015A52 RVA=0x1521A20");
    }

    [Token(Token = "0x6015A53")]
    [Address(RVA = "0x1521AC0", Offset = "0x15204C0", VA = "0x181521AC0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__6_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015A53 token=0x6015A53 RVA=0x1521AC0");
    }
}
