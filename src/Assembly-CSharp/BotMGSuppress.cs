// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000591")]
public class BotMGSuppress : AbstractSuppressStationary
{
    [Token(Token = "0x1700067A")]
    public override bool Usable
    {
        [Token(Token = "0x6002973")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x06002973 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6002972")]
    [Address(RVA = "0x1B20D80", Offset = "0x1B1F780", VA = "0x181B20D80")]
    public BotMGSuppress(BotSuppressStationary suppressStationary, BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002972 token=0x6002972 RVA=0x1B20D80");
    }

    [Token(Token = "0x6002974")]
    [Address(RVA = "0x1B20D90", Offset = "0x1B1F790", VA = "0x181B20D90", Slot = "5")]
    public override bool CanStartSuppressAt(Vector3 enemyPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002974 token=0x6002974 RVA=0x1B20D90");
    }

    [Token(Token = "0x6002975")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
    public override bool CanStartSupressEnemy(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002975 token=0x6002975 RVA=0x746A10");
    }

    [Token(Token = "0x6002976")]
    [Address(RVA = "0x926400", Offset = "0x924E00", VA = "0x180926400", Slot = "8")]
    public override void StopExternal(Vector3 badPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002976 token=0x6002976 RVA=0x926400");
    }
}
