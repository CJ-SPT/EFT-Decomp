// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005A5")]
public class BotItemTaker : BotData
{
    [Token(Token = "0x20005A6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x4001EDD")]
        [FieldOffset(Offset = "0x10")]
        public IOperationResult possibleAction;

        [Token(Token = "0x4001EDE")]
        [FieldOffset(Offset = "0x18")]
        public IPlayer lootItemLastOwner;

        [Token(Token = "0x4001EDF")]
        [FieldOffset(Offset = "0x20")]
        public Player owner;

        [Token(Token = "0x4001EE0")]
        [FieldOffset(Offset = "0x28")]
        public Item rootItem;

        [Token(Token = "0x4001EE1")]
        [FieldOffset(Offset = "0x30")]
        public BotItemTaker _003C_003E4__this;

        [Token(Token = "0x4001EE2")]
        [FieldOffset(Offset = "0x38")]
        public Callback _003C_003E9__1;

        [Token(Token = "0x6002A13")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A13 token=0x6002A13 RVA=0x6C2000");
        }

        [Token(Token = "0x6002A14")]
        [Address(RVA = "0x1B2B340", Offset = "0x1B29D40", VA = "0x181B2B340")]
        internal void _003CPickupAction_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A14 token=0x6002A14 RVA=0x1B2B340");
        }

        [Token(Token = "0x6002A15")]
        [Address(RVA = "0x1B2B890", Offset = "0x1B2A290", VA = "0x181B2B890")]
        internal void _003CPickupAction_003Eb__1(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A15 token=0x6002A15 RVA=0x1B2B890");
        }
    }

    [Token(Token = "0x20005A7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass38_0
    {
        [Token(Token = "0x4001EE3")]
        [FieldOffset(Offset = "0x10")]
        public BotItemTaker _003C_003E4__this;

        [Token(Token = "0x4001EE4")]
        [FieldOffset(Offset = "0x18")]
        public LootItem item;

        [Token(Token = "0x6002A16")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass38_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A16 token=0x6002A16 RVA=0x6C2000");
        }

        [Token(Token = "0x6002A17")]
        [Address(RVA = "0x1B2B960", Offset = "0x1B2A360", VA = "0x181B2B960")]
        internal void _003COnThrowItem_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A17 token=0x6002A17 RVA=0x1B2B960");
        }
    }

    [Token(Token = "0x4001ECC")]
    private const float DIST_TO_TAKE = 1.5f;

    [Token(Token = "0x4001ECD")]
    private const float LOOK_PERIOD = 1.5f;

    [Token(Token = "0x4001ECE")]
    private const float PERIOD_REFRESH_IF_NO_PLACE = 60f;

    [Token(Token = "0x4001ECF")]
    private const float SDIST_TO_TAKE = 2.25f;

    [Token(Token = "0x4001ED0")]
    [FieldOffset(Offset = "0x18")]
    private readonly HashSet<LootItem> _thrownItems;

    [Token(Token = "0x4001ED1")]
    [FieldOffset(Offset = "0x20")]
    private readonly HashSet<LootItem> _preThrownItems;

    [Token(Token = "0x4001ED2")]
    [FieldOffset(Offset = "0x28")]
    private LootItem _itemToTake;

    [Token(Token = "0x4001ED3")]
    [FieldOffset(Offset = "0x30")]
    private bool _isCome;

    [Token(Token = "0x4001ED4")]
    [FieldOffset(Offset = "0x34")]
    private float _timeToTake;

    [Token(Token = "0x4001ED5")]
    [FieldOffset(Offset = "0x38")]
    private float _nextTimeToTake;

    [Token(Token = "0x4001ED6")]
    [FieldOffset(Offset = "0x3C")]
    private float _nextRefreshTime;

    [Token(Token = "0x4001ED7")]
    [FieldOffset(Offset = "0x40")]
    private bool canPickUpMeds;

    [Token(Token = "0x4001ED8")]
    [FieldOffset(Offset = "0x41")]
    private bool canPickUpWeapons;

    [Token(Token = "0x4001ED9")]
    [FieldOffset(Offset = "0x44")]
    private Vector3 dir;

    [Token(Token = "0x4001EDA")]
    [FieldOffset(Offset = "0x50")]
    private float _prevDirUpdateTime;

    [Token(Token = "0x4001EDB")]
    private const float DIR_UPDATE_PERIOD = 2f;

    [Token(Token = "0x4001EDC")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action<Item, IPlayer> m_OnItemTaken;

    [Token(Token = "0x17000685")]
    private BotGlobalsMindSettings Mind
    {
        [Token(Token = "0x60029FF")]
        [Address(RVA = "0x1B281B0", Offset = "0x1B26BB0", VA = "0x181B281B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029FF token=0x60029FF RVA=0x1B281B0"); }
    }

    [Token(Token = "0x1400004F")]
    public event Action<Item, IPlayer> OnItemTaken
    {
        [Token(Token = "0x60029FD")]
        [Address(RVA = "0x1B27F90", Offset = "0x1B26990", VA = "0x181B27F90")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029FD token=0x60029FD RVA=0x1B27F90"); }
        [Token(Token = "0x60029FE")]
        [Address(RVA = "0x1B280A0", Offset = "0x1B26AA0", VA = "0x181B280A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029FE token=0x60029FE RVA=0x1B280A0"); }
    }

    [Token(Token = "0x6002A00")]
    [Address(RVA = "0x1B281E0", Offset = "0x1B26BE0", VA = "0x181B281E0")]
    public BotItemTaker(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A00 token=0x6002A00 RVA=0x1B281E0");
    }

    [Token(Token = "0x6002A01")]
    [Address(RVA = "0x1B28390", Offset = "0x1B26D90", VA = "0x181B28390")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A01 token=0x6002A01 RVA=0x1B28390");
    }

    [Token(Token = "0x6002A02")]
    [Address(RVA = "0x1B28730", Offset = "0x1B27130", VA = "0x181B28730")]
    public bool HaveItemToTake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A02 token=0x6002A02 RVA=0x1B28730");
    }

    [Token(Token = "0x6002A03")]
    [Address(RVA = "0x1B28880", Offset = "0x1B27280", VA = "0x181B28880")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A03 token=0x6002A03 RVA=0x1B28880");
    }

    [Token(Token = "0x6002A04")]
    [Address(RVA = "0x1B28A10", Offset = "0x1B27410", VA = "0x181B28A10")]
    public void RefreshClosestItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A04 token=0x6002A04 RVA=0x1B28A10");
    }

    [Token(Token = "0x6002A05")]
    [Address(RVA = "0x1B28FE0", Offset = "0x1B279E0", VA = "0x181B28FE0")]
    private ItemAddress GetItemAddress(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A05 token=0x6002A05 RVA=0x1B28FE0");
    }

    [Token(Token = "0x6002A06")]
    [Address(RVA = "0x1B29150", Offset = "0x1B27B50", VA = "0x181B29150")]
    private void PickupAction(Player owner, IOperationResult possibleAction, Item rootItem, IPlayer lootItemLastOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A06 token=0x6002A06 RVA=0x1B29150");
    }

    [Token(Token = "0x6002A07")]
    [Address(RVA = "0x1B29530", Offset = "0x1B27F30", VA = "0x181B29530")]
    private bool SomebodyTargetItem(LootItem throwedItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A07 token=0x6002A07 RVA=0x1B29530");
    }

    [Token(Token = "0x6002A08")]
    [Address(RVA = "0x1B29770", Offset = "0x1B28170", VA = "0x181B29770")]
    private void OnTakeItem(LootItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A08 token=0x6002A08 RVA=0x1B29770");
    }

    [Token(Token = "0x6002A09")]
    [Address(RVA = "0x1B297F0", Offset = "0x1B281F0", VA = "0x181B297F0")]
    private void LookAndTakeItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A09 token=0x6002A09 RVA=0x1B297F0");
    }

    [Token(Token = "0x6002A0A")]
    [Address(RVA = "0x1B29BB0", Offset = "0x1B285B0", VA = "0x181B29BB0")]
    private void Take(LootItem itemToTake)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A0A token=0x6002A0A RVA=0x1B29BB0");
    }

    [Token(Token = "0x6002A0B")]
    [Address(RVA = "0x1B29C80", Offset = "0x1B28680", VA = "0x181B29C80")]
    private void MoveTo(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A0B token=0x6002A0B RVA=0x1B29C80");
    }

    [Token(Token = "0x6002A0C")]
    [Address(RVA = "0x1B2A120", Offset = "0x1B28B20", VA = "0x181B2A120")]
    private void RemoveLootItem(LootItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A0C token=0x6002A0C RVA=0x1B2A120");
    }

    [Token(Token = "0x6002A0D")]
    [Address(RVA = "0x1B2A1E0", Offset = "0x1B28BE0", VA = "0x181B2A1E0")]
    private bool CanFindWay(Vector3 transformPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A0D token=0x6002A0D RVA=0x1B2A1E0");
    }

    [Token(Token = "0x6002A0E")]
    [Address(RVA = "0x1B2A3D0", Offset = "0x1B28DD0", VA = "0x181B2A3D0")]
    private void GetAvailableInteractionState(LootItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A0E token=0x6002A0E RVA=0x1B2A3D0");
    }

    [Token(Token = "0x6002A0F")]
    [Address(RVA = "0x1B2A8E0", Offset = "0x1B292E0", VA = "0x181B2A8E0")]
    private bool TryPlaceToContainerInSlot(EquipmentSlot slot, LootItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A0F token=0x6002A0F RVA=0x1B2A8E0");
    }

    [Token(Token = "0x6002A10")]
    [Address(RVA = "0x1B2AB30", Offset = "0x1B29530", VA = "0x181B2AB30")]
    private bool HaveSpace(LootItem thrownItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A10 token=0x6002A10 RVA=0x1B2AB30");
    }

    [Token(Token = "0x6002A11")]
    [Address(RVA = "0x1B2AC90", Offset = "0x1B29690", VA = "0x181B2AC90")]
    private void OnThrowItem(LootItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A11 token=0x6002A11 RVA=0x1B2AC90");
    }

    [Token(Token = "0x6002A12")]
    [Address(RVA = "0x1B2AFC0", Offset = "0x1B299C0", VA = "0x181B2AFC0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A12 token=0x6002A12 RVA=0x1B2AFC0");
    }
}
