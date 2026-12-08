// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.Binding;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.BufferZone;

[Token(Token = "0x20034D9")]
public class BufferOuterBattleZone : MonoBehaviour, IPhysicsTrigger
{
    [Token(Token = "0x4010EA0")]
    [FieldOffset(Offset = "0x20")]
    private readonly BindableList<Player> _playersInZone;

    [Token(Token = "0x4010EA1")]
    [FieldOffset(Offset = "0x28")]
    private readonly BindableList<Player> _playersDeadInZone;

    [Token(Token = "0x170034EE")]
    public string Description
    {
        [Token(Token = "0x60141D0")]
        [Address(RVA = "0x12F68F0", Offset = "0x12F52F0", VA = "0x1812F68F0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141D0 token=0x60141D0 RVA=0x12F68F0"); }
    }

    [Token(Token = "0x60141D1")]
    [Address(RVA = "0x12F6930", Offset = "0x12F5330", VA = "0x1812F6930", Slot = "4")]
    private void IPhysicsTrigger_002EOnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141D1 token=0x60141D1 RVA=0x12F6930");
    }

    [Token(Token = "0x60141D2")]
    [Address(RVA = "0x12F6B10", Offset = "0x12F5510", VA = "0x1812F6B10", Slot = "5")]
    private void IPhysicsTrigger_002EOnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141D2 token=0x60141D2 RVA=0x12F6B10");
    }

    [Token(Token = "0x60141D3")]
    [Address(RVA = "0x12F6DB0", Offset = "0x12F57B0", VA = "0x1812F6DB0")]
    public bool IsPlayerInZone(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141D3 token=0x60141D3 RVA=0x12F6DB0");
    }

    [Token(Token = "0x60141D4")]
    [Address(RVA = "0x12F6E10", Offset = "0x12F5810", VA = "0x1812F6E10")]
    public bool IsPlayerDyingInZone(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141D4 token=0x60141D4 RVA=0x12F6E10");
    }

    [Token(Token = "0x60141D5")]
    [Address(RVA = "0x12F6EA0", Offset = "0x12F58A0", VA = "0x1812F6EA0")]
    private void OnPlayerDeadOrUnspawn(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141D5 token=0x60141D5 RVA=0x12F6EA0");
    }

    [Token(Token = "0x60141D6")]
    [Address(RVA = "0x12F6FB0", Offset = "0x12F59B0", VA = "0x1812F6FB0")]
    public BufferOuterBattleZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141D6 token=0x60141D6 RVA=0x12F6FB0");
    }

    [Token(Token = "0x60141D7")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141D7 token=0x60141D7 RVA=0x8209B0");
    }

    [Token(Token = "0x60141D8")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "7")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141D8 token=0x60141D8 RVA=0x820A50");
    }
}
