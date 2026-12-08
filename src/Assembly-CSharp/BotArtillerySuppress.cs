// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000590")]
public class BotArtillerySuppress : AbstractSuppressStationary
{
    [Token(Token = "0x4001E93")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<Vector3> _blockedPositions;

    [Token(Token = "0x4001E94")]
    [FieldOffset(Offset = "0x30")]
    private readonly float BLOCKED_SDIST;

    [Token(Token = "0x4001E95")]
    [FieldOffset(Offset = "0x34")]
    private readonly int MAX_BLOCKED_COUNT;

    [Token(Token = "0x17000679")]
    public override bool Usable
    {
        [Token(Token = "0x600296E")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600296E nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x600296D")]
    [Address(RVA = "0x1B20850", Offset = "0x1B1F250", VA = "0x181B20850")]
    public BotArtillerySuppress(BotSuppressStationary suppressStationary, BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600296D token=0x600296D RVA=0x1B20850");
    }

    [Token(Token = "0x600296F")]
    [Address(RVA = "0x1B20940", Offset = "0x1B1F340", VA = "0x181B20940", Slot = "5")]
    public override bool CanStartSuppressAt(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600296F token=0x600296F RVA=0x1B20940");
    }

    [Token(Token = "0x6002970")]
    [Address(RVA = "0x1B20B30", Offset = "0x1B1F530", VA = "0x181B20B30", Slot = "6")]
    public override bool CanStartSupressEnemy(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002970 token=0x6002970 RVA=0x1B20B30");
    }

    [Token(Token = "0x6002971")]
    [Address(RVA = "0x1B20BE0", Offset = "0x1B1F5E0", VA = "0x181B20BE0", Slot = "8")]
    public override void StopExternal(Vector3 badPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002971 token=0x6002971 RVA=0x1B20BE0");
    }
}
