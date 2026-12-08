// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005DB")]
public class AIBossPlayer : IBossToFollow
{
    [Token(Token = "0x4001FEC")]
    [FieldOffset(Offset = "0x10")]
    private readonly Player _player;

    [Token(Token = "0x4001FED")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly bool IAmBoos__BackingField;

    [Token(Token = "0x4001FEE")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private PatrollingData PatrollingData__BackingField;

    [Token(Token = "0x4001FEF")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly List<IBotOwner> Followers__BackingField;

    [Token(Token = "0x170006D5")]
    public bool IAmBoos
    {
        [Token(Token = "0x6002BB4")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BB4 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IAmBoos__BackingField;
        }
    }

    [Token(Token = "0x170006D6")]
    public bool NeedProtection
    {
        [Token(Token = "0x6002BB5")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x06002BB5 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170006D7")]
    public PatrollingData PatrollingData
    {
        [Token(Token = "0x6002BB6")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BB6 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PatrollingData__BackingField;
        }
        [Token(Token = "0x6002BB7")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BB7 token=0x6002BB7 RVA=0x710A20"); }
    }

    [Token(Token = "0x170006D8")]
    public Vector3 Position
    {
        [Token(Token = "0x6002BB8")]
        [Address(RVA = "0x1B70950", Offset = "0x1B6F350", VA = "0x181B70950", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BB8 token=0x6002BB8 RVA=0x1B70950"); }
    }

    [Token(Token = "0x170006D9")]
    public Vector3 PositionOrTargetCover
    {
        [Token(Token = "0x6002BB9")]
        [Address(RVA = "0x1B70950", Offset = "0x1B6F350", VA = "0x181B70950", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BB9 token=0x6002BB9 RVA=0x1B70950"); }
    }

    [Token(Token = "0x170006DA")]
    public List<IBotOwner> Followers
    {
        [Token(Token = "0x6002BBA")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BBA nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Followers__BackingField;
        }
    }

    [Token(Token = "0x170006DB")]
    public int FollowersTargetCount
    {
        [Token(Token = "0x6002BBB")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "12")]
        get
        {
            // Reimplemented token=0x06002BBB nativeRVA=0xB5B000.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 1;
        }
    }

    [Token(Token = "0x170006DC")]
    public bool IsAlive
    {
        [Token(Token = "0x6002BBC")]
        [Address(RVA = "0x1B709B0", Offset = "0x1B6F3B0", VA = "0x181B709B0", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BBC token=0x6002BBC RVA=0x1B709B0"); }
    }

    [Token(Token = "0x170006DD")]
    public Vector3 PositionIfInCover
    {
        [Token(Token = "0x6002BBD")]
        [Address(RVA = "0x1B70950", Offset = "0x1B6F350", VA = "0x181B70950", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BBD token=0x6002BBD RVA=0x1B70950"); }
    }

    [Token(Token = "0x170006DE")]
    public float MoveSpeed
    {
        [Token(Token = "0x6002BBE")]
        [Address(RVA = "0x1B70A10", Offset = "0x1B6F410", VA = "0x181B70A10", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BBE token=0x6002BBE RVA=0x1B70A10"); }
    }

    [Token(Token = "0x170006DF")]
    public bool IsAI
    {
        [Token(Token = "0x6002BBF")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "10")]
        get
        {
            // Reimplemented token=0x06002BBF nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6002BC0")]
    [Address(RVA = "0x1B70A20", Offset = "0x1B6F420", VA = "0x181B70A20")]
    public AIBossPlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BC0 token=0x6002BC0 RVA=0x1B70A20");
    }

    [Token(Token = "0x6002BC1")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "19")]
    public PatrolPoint GetPatrolPosByIndex(int botFollowerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BC1 token=0x6002BC1 RVA=0x6C36F0");
    }

    [Token(Token = "0x6002BC2")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "20")]
    public ABossLogic GetBossLogic()
    {
        // Reimplemented token=0x06002BC2 nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x6002BC3")]
    [Address(RVA = "0x1B70BD0", Offset = "0x1B6F5D0", VA = "0x181B70BD0", Slot = "14")]
    public void RemoveFollower(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BC3 token=0x6002BC3 RVA=0x1B70BD0");
    }

    [Token(Token = "0x6002BC4")]
    [Address(RVA = "0xB01860", Offset = "0xB00260", VA = "0x180B01860", Slot = "15")]
    public bool IsMe(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BC4 token=0x6002BC4 RVA=0xB01860");
    }

    [Token(Token = "0x6002BC5")]
    [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "16")]
    public IPlayer Player()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BC5 token=0x6002BC5 RVA=0x747140");
    }

    [Token(Token = "0x6002BC6")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "17")]
    public EnemyInfo CurEnemy()
    {
        // Reimplemented token=0x06002BC6 nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x6002BC7")]
    [Address(RVA = "0x1B70C30", Offset = "0x1B6F630", VA = "0x181B70C30", Slot = "18")]
    public IBotOwner GetFirstFollower(bool withGrenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BC7 token=0x6002BC7 RVA=0x1B70C30");
    }

    [Token(Token = "0x6002BC8")]
    [Address(RVA = "0x1B70DB0", Offset = "0x1B6F7B0", VA = "0x181B70DB0")]
    public void OfferBot(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BC8 token=0x6002BC8 RVA=0x1B70DB0");
    }

    [Token(Token = "0x6002BC9")]
    [Address(RVA = "0x1B70E80", Offset = "0x1B6F880", VA = "0x181B70E80")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BC9 token=0x6002BC9 RVA=0x1B70E80");
    }
}
