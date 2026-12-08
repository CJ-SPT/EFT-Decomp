// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005F7")]
public class SuppressionFireRequest : BotRequest
{
    [Token(Token = "0x20005F8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x4002092")]
        [FieldOffset(Offset = "0x10")]
        public BotOwner requester;

        [Token(Token = "0x6002D69")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D69 token=0x6002D69 RVA=0x6C2000");
        }

        [Token(Token = "0x6002D6A")]
        [Address(RVA = "0x1B81E30", Offset = "0x1B80830", VA = "0x181B81E30")]
        internal bool _003CCanRequest_003Eb__0(KeyValuePair<IPlayer, BotGroupEnemyInfo> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D6A token=0x6002D6A RVA=0x1B81E30");
        }
    }

    [Token(Token = "0x400208A")]
    private const int BASE_SHOOTS = 15;

    [Token(Token = "0x400208B")]
    private const int DIST_TO_OTHER_ENEMIES_SQRT = 2500;

    [Token(Token = "0x400208C")]
    [FieldOffset(Offset = "0x70")]
    protected readonly SuppressionData _suppressionData;

    [Token(Token = "0x400208D")]
    [FieldOffset(Offset = "0x78")]
    private bool _phraseSayed;

    [Token(Token = "0x400208E")]
    [FieldOffset(Offset = "0x7C")]
    private int _shootsDone;

    [Token(Token = "0x400208F")]
    [FieldOffset(Offset = "0x80")]
    private int _shoot2End;

    [Token(Token = "0x4002090")]
    [FieldOffset(Offset = "0x84")]
    private bool _canShootLastTime;

    [Token(Token = "0x4002091")]
    [FieldOffset(Offset = "0x88")]
    private float _nextShootTimeCheck;

    [Token(Token = "0x17000776")]
    public override EBotRequestMode RequestMode
    {
        [Token(Token = "0x6002D5B")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D5B token=0x6002D5B RVA=0x6C36F0"); }
    }

    [Token(Token = "0x6002D5C")]
    [Address(RVA = "0x1B81050", Offset = "0x1B7FA50", VA = "0x181B81050")]
    public SuppressionFireRequest(Player requester, EnemyInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D5C token=0x6002D5C RVA=0x1B81050");
    }

    [Token(Token = "0x6002D5D")]
    [Address(RVA = "0x1B81170", Offset = "0x1B7FB70", VA = "0x181B81170")]
    public SuppressionFireRequest(Player requester, Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D5D token=0x6002D5D RVA=0x1B81170");
    }

    [Token(Token = "0x6002D5E")]
    [Address(RVA = "0x1B81240", Offset = "0x1B7FC40", VA = "0x181B81240", Slot = "6")]
    public override bool CanStartExecute(BotOwner executor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D5E token=0x6002D5E RVA=0x1B81240");
    }

    [Token(Token = "0x6002D5F")]
    [Address(RVA = "0x1B81270", Offset = "0x1B7FC70", VA = "0x181B81270", Slot = "11")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D5F token=0x6002D5F RVA=0x1B81270");
    }

    [Token(Token = "0x6002D60")]
    [Address(RVA = "0x1B81410", Offset = "0x1B7FE10", VA = "0x181B81410", Slot = "7")]
    public override bool CanRequest(BotOwner requester)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D60 token=0x6002D60 RVA=0x1B81410");
    }

    [Token(Token = "0x6002D61")]
    [Address(RVA = "0x1B815E0", Offset = "0x1B7FFE0", VA = "0x181B815E0", Slot = "8")]
    public override bool CanProceed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D61 token=0x6002D61 RVA=0x1B815E0");
    }

    [Token(Token = "0x6002D62")]
    [Address(RVA = "0x1B81650", Offset = "0x1B80050", VA = "0x181B81650", Slot = "9")]
    public override void PlayerDestroy(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D62 token=0x6002D62 RVA=0x1B81650");
    }

    [Token(Token = "0x6002D63")]
    [Address(RVA = "0x1B816A0", Offset = "0x1B800A0", VA = "0x181B816A0", Slot = "10")]
    public override void Take(BotOwner executor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D63 token=0x6002D63 RVA=0x1B816A0");
    }

    [Token(Token = "0x6002D64")]
    [Address(RVA = "0x1B81820", Offset = "0x1B80220", VA = "0x181B81820")]
    public ShootToPoint GetShootPos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D64 token=0x6002D64 RVA=0x1B81820");
    }

    [Token(Token = "0x6002D65")]
    [Address(RVA = "0x1B81930", Offset = "0x1B80330", VA = "0x181B81930")]
    public bool CanShootNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D65 token=0x6002D65 RVA=0x1B81930");
    }

    [Token(Token = "0x6002D66")]
    [Address(RVA = "0x1B81B00", Offset = "0x1B80500", VA = "0x181B81B00")]
    private void OnGoalEnemyChanged(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D66 token=0x6002D66 RVA=0x1B81B00");
    }

    [Token(Token = "0x6002D67")]
    [Address(RVA = "0x1B81B40", Offset = "0x1B80540", VA = "0x181B81B40")]
    private void OnTriggerPressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D67 token=0x6002D67 RVA=0x1B81B40");
    }

    [Token(Token = "0x6002D68")]
    [Address(RVA = "0x1B81BD0", Offset = "0x1B805D0", VA = "0x181B81BD0", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D68 token=0x6002D68 RVA=0x1B81BD0");
    }
}
