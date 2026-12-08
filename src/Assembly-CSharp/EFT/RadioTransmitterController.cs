// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using EFT.ClientItems.ClientSpecItems;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B6B")]
internal class RadioTransmitterController : Player.UsableItemController
{
    [Token(Token = "0x2001B6C")]
    protected class RadioTransmitterDropBackpack : DropBackpackOperation
    {
        [Token(Token = "0x600B356")]
        [Address(RVA = "0x7DA6B0", Offset = "0x7D90B0", VA = "0x1807DA6B0")]
        public RadioTransmitterDropBackpack(RadioTransmitterController controller)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B356 token=0x600B356 RVA=0x7DA6B0");
        }

        [Token(Token = "0x600B357")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "30")]
        public override void SetAiming(bool isAiming)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B357 token=0x600B357 RVA=0x6C2000");
        }

        [Token(Token = "0x600B358")]
        [Address(RVA = "0x849930", Offset = "0x848330", VA = "0x180849930", Slot = "36")]
        protected override void InitiateIdlingOperation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B358 token=0x600B358 RVA=0x849930");
        }
    }

    [Token(Token = "0x2001B6D")]
    public sealed class ServerRadioTransmitterDropBackpackOperation : ServerDropBackpackOperation
    {
        [Token(Token = "0x600B359")]
        [Address(RVA = "0x7DA6B0", Offset = "0x7D90B0", VA = "0x1807DA6B0")]
        public ServerRadioTransmitterDropBackpackOperation(RadioTransmitterController controller)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B359 token=0x600B359 RVA=0x7DA6B0");
        }
    }

    [Token(Token = "0x2001B6E")]
    internal class RadioTransmitterIdling : Idling
    {
        [Token(Token = "0x600B35A")]
        [Address(RVA = "0x7DA6B0", Offset = "0x7D90B0", VA = "0x1807DA6B0")]
        public RadioTransmitterIdling(RadioTransmitterController controller)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B35A token=0x600B35A RVA=0x7DA6B0");
        }

        [Token(Token = "0x600B35B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "30")]
        public override void SetAiming(bool isAiming)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B35B token=0x600B35B RVA=0x6C2000");
        }

        [Token(Token = "0x600B35C")]
        [Address(RVA = "0x8499A0", Offset = "0x8483A0", VA = "0x1808499A0", Slot = "29")]
        public override void HideWeapon(Action onHidden, bool fastDrop)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B35C token=0x600B35C RVA=0x8499A0");
        }

        [Token(Token = "0x600B35D")]
        [Address(RVA = "0x849A50", Offset = "0x848450", VA = "0x180849A50", Slot = "35")]
        protected override void InitiateDropBackpackOperation(IOneItemOperation oneItemOperation, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B35D token=0x600B35D RVA=0x849A50");
        }
    }

    [Token(Token = "0x2001B6F")]
    protected class RadioTransmitterRemove : Remove
    {
        [Token(Token = "0x600B35E")]
        [Address(RVA = "0x7DA6B0", Offset = "0x7D90B0", VA = "0x1807DA6B0")]
        public RadioTransmitterRemove(RadioTransmitterController controller)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B35E token=0x600B35E RVA=0x7DA6B0");
        }
    }

    [Token(Token = "0x2001B70")]
    protected class RadioTransmitterSpawn : SpawnOperation
    {
        [Token(Token = "0x600B35F")]
        [Address(RVA = "0x7DA6B0", Offset = "0x7D90B0", VA = "0x1807DA6B0")]
        public RadioTransmitterSpawn(RadioTransmitterController controller)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B35F token=0x600B35F RVA=0x7DA6B0");
        }

        [Token(Token = "0x600B360")]
        [Address(RVA = "0x849B00", Offset = "0x848500", VA = "0x180849B00", Slot = "35")]
        protected override void SetIdlingOperation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B360 token=0x600B360 RVA=0x849B00");
        }

        [Token(Token = "0x600B361")]
        [Address(RVA = "0x7974F0", Offset = "0x795EF0", VA = "0x1807974F0", Slot = "10")]
        protected override void SetLeftStanceAnimOnStartOperation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B361 token=0x600B361 RVA=0x7974F0");
        }
    }

    [Token(Token = "0x4009F8B")]
    [FieldOffset(Offset = "0xE0")]
    private RadioTransmitterView _radioTransmitterView;

    [Token(Token = "0x600B352")]
    [Address(RVA = "0x849610", Offset = "0x848010", VA = "0x180849610", Slot = "184")]
    protected override void InitializeController(Player player, WeaponPrefab weaponPrefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B352 token=0x600B352 RVA=0x849610");
    }

    [Token(Token = "0x600B353")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "190")]
    protected override void StateChangedHandler(EPlayerState previousstate, EPlayerState nextstate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B353 token=0x600B353 RVA=0x6C2000");
    }

    [Token(Token = "0x600B354")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "187")]
    public override void SetAim(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B354 token=0x600B354 RVA=0x6C2000");
    }

    [Token(Token = "0x600B355")]
    [Address(RVA = "0x8498E0", Offset = "0x8482E0", VA = "0x1808498E0")]
    public RadioTransmitterController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B355 token=0x600B355 RVA=0x8498E0");
    }
}
