// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using Il2CppDummyDll;

namespace UI.Hideout;

[Token(Token = "0x2000FDA")]
public sealed class HideoutAreaTransferItemsScreen
    : AbstractHideoutAreaTransferItemsScreen<
        HideoutAreaTransferItemsScreen.HideoutAreaTransferItemsScreenController,
        HideoutAreaTransferItemsScreen
    >
{
    [Token(Token = "0x2000FDB")]
    public sealed class HideoutAreaTransferItemsScreenController : BaseHideoutAreaTransferItemsScreenController
    {
        [Token(Token = "0x17001061")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6006ADB")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ADB token=0x6006ADB RVA=0xB5B000"); }
        }

        [Token(Token = "0x17001062")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6006ADC")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ADC token=0x6006ADC RVA=0xB5B000"); }
        }

        [Token(Token = "0x6006ADA")]
        [Address(RVA = "0x213DA30", Offset = "0x213C430", VA = "0x18213DA30")]
        public HideoutAreaTransferItemsScreenController(AreaData areaData, InventoryController inventoryController, IEftSession session)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ADA token=0x6006ADA RVA=0x213DA30");
        }

        [Token(Token = "0x6006ADD")]
        [Address(RVA = "0x213DAB0", Offset = "0x213C4B0", VA = "0x18213DAB0", Slot = "32")]
        protected override void CloseAction(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ADD token=0x6006ADD RVA=0x213DAB0");
        }
    }

    [Token(Token = "0x6006AD8")]
    [Address(RVA = "0x213D960", Offset = "0x213C360", VA = "0x18213D960", Slot = "25")]
    public override void Show(HideoutAreaTransferItemsScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AD8 token=0x6006AD8 RVA=0x213D960");
    }

    [Token(Token = "0x6006AD9")]
    [Address(RVA = "0x213D9E0", Offset = "0x213C3E0", VA = "0x18213D9E0")]
    public HideoutAreaTransferItemsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AD9 token=0x6006AD9 RVA=0x213D9E0");
    }
}
