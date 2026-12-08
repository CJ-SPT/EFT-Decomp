// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000561")]
public class SitReservWay : AReserveWayAction
{
    [Token(Token = "0x4001D87")]
    [FieldOffset(Offset = "0x30")]
    public Transform lookToPoint;

    [Token(Token = "0x4001D88")]
    [FieldOffset(Offset = "0x38")]
    public bool ShallLoot;

    [Token(Token = "0x4001D89")]
    [FieldOffset(Offset = "0x40")]
    public string LootableContainerId;

    [Token(Token = "0x4001D8A")]
    [FieldOffset(Offset = "0x48")]
    private bool _containerSearch;

    [Token(Token = "0x4001D8B")]
    [FieldOffset(Offset = "0x49")]
    private bool _haveContainer;

    [Token(Token = "0x4001D8C")]
    [FieldOffset(Offset = "0x4A")]
    private bool _shallStartInteract;

    [Token(Token = "0x4001D8D")]
    [FieldOffset(Offset = "0x4B")]
    private bool _errorCreated;

    [Token(Token = "0x4001D8E")]
    [FieldOffset(Offset = "0x4C")]
    private float _startTimeInteract;

    [Token(Token = "0x4001D8F")]
    [FieldOffset(Offset = "0x50")]
    private LootableContainer _lootContainer;

    [Token(Token = "0x17000654")]
    public override Vector3 GoTo
    {
        [Token(Token = "0x6002822")]
        [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002822 token=0x6002822 RVA=0x11FD4B0"); }
    }

    [Token(Token = "0x17000655")]
    public override Vector3 LookShootTo
    {
        [Token(Token = "0x6002823")]
        [Address(RVA = "0x1AFFA10", Offset = "0x1AFE410", VA = "0x181AFFA10", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002823 token=0x6002823 RVA=0x1AFFA10"); }
    }

    [Token(Token = "0x6002824")]
    [Address(RVA = "0x1B02EF0", Offset = "0x1B018F0", VA = "0x181B02EF0", Slot = "6")]
    public override EReserveWayResult ManualUpdate(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002824 token=0x6002824 RVA=0x1B02EF0");
    }

    [Token(Token = "0x6002825")]
    [Address(RVA = "0x1B02F90", Offset = "0x1B01990", VA = "0x181B02F90", Slot = "13")]
    public override void SetLeaveUser(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002825 token=0x6002825 RVA=0x1B02F90");
    }

    [Token(Token = "0x6002826")]
    [Address(RVA = "0x1B02FA0", Offset = "0x1B019A0", VA = "0x181B02FA0", Slot = "7")]
    public override void RefreshData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002826 token=0x6002826 RVA=0x1B02FA0");
    }

    [Token(Token = "0x6002827")]
    [Address(RVA = "0x1B00270", Offset = "0x1AFEC70", VA = "0x181B00270", Slot = "8")]
    public override void RefreshBot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002827 token=0x6002827 RVA=0x1B00270");
    }

    [Token(Token = "0x6002828")]
    [Address(RVA = "0x1B01370", Offset = "0x1AFFD70", VA = "0x181B01370", Slot = "12")]
    public override float TimeToUse(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002828 token=0x6002828 RVA=0x1B01370");
    }

    [Token(Token = "0x6002829")]
    [Address(RVA = "0x1B034E0", Offset = "0x1B01EE0", VA = "0x181B034E0", Slot = "11")]
    public override void ComeTo(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002829 token=0x6002829 RVA=0x1B034E0");
    }

    [Token(Token = "0x600282A")]
    [Address(RVA = "0x1B002F0", Offset = "0x1AFECF0", VA = "0x181B002F0", Slot = "10")]
    public override void AutoFix()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600282A token=0x600282A RVA=0x1B002F0");
    }

    [Token(Token = "0x600282B")]
    [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
    public void SetLootId(string lootableContainerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600282B token=0x600282B RVA=0x7397B0");
    }

    [Token(Token = "0x600282C")]
    [Address(RVA = "0x1B03560", Offset = "0x1B01F60", VA = "0x181B03560", Slot = "9")]
    public override void DrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600282C token=0x600282C RVA=0x1B03560");
    }

    [Token(Token = "0x600282D")]
    [Address(RVA = "0x1B02F90", Offset = "0x1B01990", VA = "0x181B02F90")]
    private void TryCloseContainer(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600282D token=0x600282D RVA=0x1B02F90");
    }

    [Token(Token = "0x600282E")]
    [Address(RVA = "0x1B03BE0", Offset = "0x1B025E0", VA = "0x181B03BE0")]
    private void TryFind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600282E token=0x600282E RVA=0x1B03BE0");
    }

    [Token(Token = "0x600282F")]
    [Address(RVA = "0x136B500", Offset = "0x1369F00", VA = "0x18136B500")]
    public SitReservWay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600282F token=0x600282F RVA=0x136B500");
    }

    [Token(Token = "0x6002830")]
    [Address(RVA = "0x1B03F20", Offset = "0x1B02920", VA = "0x181B03F20")]
    [CompilerGenerated]
    private bool _003CTryFind_003Eb__23_0(LootableContainer x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002830 token=0x6002830 RVA=0x1B03F20");
    }
}
