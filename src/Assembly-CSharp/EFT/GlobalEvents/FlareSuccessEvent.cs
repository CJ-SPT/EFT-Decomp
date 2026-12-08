// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032A4")]
public class FlareSuccessEvent : BaseEvent
{
    [Token(Token = "0x40105A4")]
    [FieldOffset(Offset = "0x18")]
    private IPlayer _firedPlayer;

    [Token(Token = "0x40105A5")]
    [FieldOffset(Offset = "0x20")]
    private Vector3 _playerPosOnFiredFlare;

    [Token(Token = "0x40105A6")]
    [FieldOffset(Offset = "0x2C")]
    private Vector3 _flarePosition;

    [Token(Token = "0x40105A7")]
    [FieldOffset(Offset = "0x38")]
    private AmmoTemplate _ammoTemplate;

    [Token(Token = "0x1700314B")]
    public IPlayer FiredPlayer
    {
        [Token(Token = "0x6013321")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06013321 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._firedPlayer;
        }
    }

    [Token(Token = "0x1700314C")]
    public Vector3 PlayerPosOnFiredFlare
    {
        [Token(Token = "0x6013322")]
        [Address(RVA = "0xBC81E0", Offset = "0xBC6BE0", VA = "0x180BC81E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013322 token=0x6013322 RVA=0xBC81E0"); }
    }

    [Token(Token = "0x1700314D")]
    public AmmoTemplate AmmoTemplate
    {
        [Token(Token = "0x6013323")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06013323 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._ammoTemplate;
        }
    }

    [Token(Token = "0x6013324")]
    [Address(RVA = "0x1221360", Offset = "0x121FD60", VA = "0x181221360")]
    public void Invoke(IPlayer firedPlayer, Vector3 playerPosOnFiredFlare, Vector3 flarePosition, AmmoTemplate ammoTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013324 token=0x6013324 RVA=0x1221360");
    }

    [Token(Token = "0x6013325")]
    [Address(RVA = "0xA46840", Offset = "0xA45240", VA = "0x180A46840", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013325 token=0x6013325 RVA=0xA46840");
    }

    [Token(Token = "0x6013326")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public FlareSuccessEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013326 token=0x6013326 RVA=0x6C2000");
    }
}
