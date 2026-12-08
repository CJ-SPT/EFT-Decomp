// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000596")]
public class NoSuppressData : AbstractSuppressStationary
{
    [Token(Token = "0x17000680")]
    public override bool Usable
    {
        [Token(Token = "0x60029A3")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x060029A3 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x60029A2")]
    [Address(RVA = "0x1B20D80", Offset = "0x1B1F780", VA = "0x181B20D80")]
    public NoSuppressData(BotSuppressStationary suppressStationary, BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029A2 token=0x60029A2 RVA=0x1B20D80");
    }

    [Token(Token = "0x60029A4")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "5")]
    public override bool CanStartSuppressAt(Vector3 enemyPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029A4 token=0x60029A4 RVA=0x6C3680");
    }

    [Token(Token = "0x60029A5")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
    public override bool CanStartSupressEnemy(EnemyInfo memoryGoalEnemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029A5 token=0x60029A5 RVA=0x6C3680");
    }

    [Token(Token = "0x60029A6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public override void StopExternal(Vector3 badPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029A6 token=0x60029A6 RVA=0x6C2000");
    }

    [Token(Token = "0x60029A7")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
    public override bool IsReady()
    {
        // Reimplemented token=0x060029A7 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }
}
