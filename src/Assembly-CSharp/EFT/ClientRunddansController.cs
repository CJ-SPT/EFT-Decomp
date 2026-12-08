// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using JsonType;

namespace EFT;

[Token(Token = "0x2001D1E")]
public class ClientRunddansController : RunddansController
{
    [Token(Token = "0x2001D1F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x400AB04")]
        [FieldOffset(Offset = "0x10")]
        public Player player;

        [Token(Token = "0x400AB05")]
        [FieldOffset(Offset = "0x18")]
        public ClientRunddansController _003C_003E4__this;

        [Token(Token = "0x400AB06")]
        [FieldOffset(Offset = "0x20")]
        public int objectId;

        [Token(Token = "0x600BFEF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFEF token=0x600BFEF RVA=0x6C2000");
        }

        [Token(Token = "0x600BFF0")]
        [Address(RVA = "0x9549E0", Offset = "0x9533E0", VA = "0x1809549E0")]
        internal void _003CRepair_003Eb__0(bool successful)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFF0 token=0x600BFF0 RVA=0x9549E0");
        }
    }

    [Token(Token = "0x2001D20")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x400AB07")]
        [FieldOffset(Offset = "0x10")]
        public ClientRunddansController _003C_003E4__this;

        [Token(Token = "0x400AB08")]
        [FieldOffset(Offset = "0x18")]
        public Player player;

        [Token(Token = "0x400AB09")]
        [FieldOffset(Offset = "0x20")]
        public int objectId;

        [Token(Token = "0x400AB0A")]
        [FieldOffset(Offset = "0x28")]
        public GamePlayerOwner owner;

        [Token(Token = "0x600BFF1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFF1 token=0x600BFF1 RVA=0x6C2000");
        }

        [Token(Token = "0x600BFF2")]
        [Address(RVA = "0x954B20", Offset = "0x953520", VA = "0x180954B20")]
        internal void _003CGetAvailableInteraction_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFF2 token=0x600BFF2 RVA=0x954B20");
        }

        [Token(Token = "0x600BFF3")]
        [Address(RVA = "0x954BC0", Offset = "0x9535C0", VA = "0x180954BC0")]
        internal void _003CGetAvailableInteraction_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFF3 token=0x600BFF3 RVA=0x954BC0");
        }
    }

    [Token(Token = "0x400AAFD")]
    private const string FILL_THE_TANK = "Generator/FillTheTank";

    [Token(Token = "0x400AAFE")]
    private const string REPAIR = "Generator/Repair";

    [Token(Token = "0x400AAFF")]
    private const string NO_ITEM = "Generator/NoRequiredItem";

    [Token(Token = "0x400AB00")]
    private const string IDLE_REQUIRED = "Generator/NeedIdle";

    [Token(Token = "0x400AB01")]
    private const string NON_INTERACTIVE = "Generator/NonInteractive";

    [Token(Token = "0x400AB02")]
    private const string REPAIRING = "Repairing generator {0:F1}";

    [Token(Token = "0x400AB03")]
    [FieldOffset(Offset = "0x40")]
    private AvailableInteractionState _availableInteractionState;

    [Token(Token = "0x600BFE4")]
    [Address(RVA = "0x9537B0", Offset = "0x9521B0", VA = "0x1809537B0")]
    public ClientRunddansController(RunddansGlobalSettings settings, LocationSettings.Location location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFE4 token=0x600BFE4 RVA=0x9537B0");
    }

    [Token(Token = "0x600BFE5")]
    [Address(RVA = "0x9537C0", Offset = "0x9521C0", VA = "0x1809537C0")]
    public AvailableInteractionState GetAvailableInteraction(GamePlayerOwner owner, int objectId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFE5 token=0x600BFE5 RVA=0x9537C0");
    }

    [Token(Token = "0x600BFE6")]
    [Address(RVA = "0x953C90", Offset = "0x952690", VA = "0x180953C90")]
    private AvailableInteractionState TryGetCachedInteractionAction(string name, Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFE6 token=0x600BFE6 RVA=0x953C90");
    }

    [Token(Token = "0x600BFE7")]
    [Address(RVA = "0x953E80", Offset = "0x952880", VA = "0x180953E80")]
    private void FillTheTank(Player player, int objectId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFE7 token=0x600BFE7 RVA=0x953E80");
    }

    [Token(Token = "0x600BFE8")]
    [Address(RVA = "0x953F10", Offset = "0x952910", VA = "0x180953F10")]
    private void Repair(GamePlayerOwner owner, int objectId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFE8 token=0x600BFE8 RVA=0x953F10");
    }

    [Token(Token = "0x600BFE9")]
    [Address(RVA = "0x954370", Offset = "0x952D70", VA = "0x180954370")]
    protected bool TryRemoveConsumableItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFE9 token=0x600BFE9 RVA=0x954370");
    }

    [Token(Token = "0x600BFEA")]
    [Address(RVA = "0x9544C0", Offset = "0x952EC0", VA = "0x1809544C0")]
    protected float GetRepairTime(Player player, out bool hasMultiTool)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFEA token=0x600BFEA RVA=0x9544C0");
    }

    [Token(Token = "0x600BFEB")]
    [Address(RVA = "0x9545B0", Offset = "0x952FB0", VA = "0x1809545B0", Slot = "7")]
    protected override void OnTriggerStateChanged(EventObject.EState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFEB token=0x600BFEB RVA=0x9545B0");
    }

    [Token(Token = "0x600BFEC")]
    [Address(RVA = "0x9547B0", Offset = "0x9531B0", VA = "0x1809547B0")]
    protected void IdleRequiredNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFEC token=0x600BFEC RVA=0x9547B0");
    }

    [Token(Token = "0x600BFED")]
    [Address(RVA = "0x954880", Offset = "0x953280", VA = "0x180954880")]
    protected void NoRequiredItemNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFED token=0x600BFED RVA=0x954880");
    }

    [Token(Token = "0x600BFEE")]
    [Address(RVA = "0x954930", Offset = "0x953330", VA = "0x180954930")]
    protected void NonInteractiveNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFEE token=0x600BFEE RVA=0x954930");
    }
}
