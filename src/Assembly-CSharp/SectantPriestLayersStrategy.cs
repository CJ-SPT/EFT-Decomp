// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004C6")]
public class SectantPriestLayersStrategy : StrategyLayersWithCorePositions
{
    [Serializable]
    [Token(Token = "0x20004C7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001A37")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001A38")]
        [FieldOffset(Offset = "0x8")]
        public static Func<bool> _003C_003E9__16_0;

        [Token(Token = "0x6002350")]
        [Address(RVA = "0x1A88BC0", Offset = "0x1A875C0", VA = "0x181A88BC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002350 token=0x6002350 RVA=0x1A88BC0");
        }

        [Token(Token = "0x6002351")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002351 token=0x6002351 RVA=0x6C2000");
        }

        [Token(Token = "0x6002352")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
        internal bool _003C_002Ector_003Eb__16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002352 token=0x6002352 RVA=0x746A10");
        }
    }

    [Token(Token = "0x4001A27")]
    private const float CHEAT_VISION_DIST = 30f;

    [Token(Token = "0x4001A28")]
    private const int SUICIDE = 1;

    [Token(Token = "0x4001A29")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x4001A2A")]
    private const int TARGET_LOGIC = 3;

    [Token(Token = "0x4001A2B")]
    private const int RUN_HIDE = 4;

    [Token(Token = "0x4001A2C")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x4001A2D")]
    private const int LEAVE_LAYER = 7;

    [Token(Token = "0x4001A2E")]
    private const int WARNS_LAYER = 11;

    [Token(Token = "0x4001A2F")]
    private const int MALFUNCTION_LAYER = 12;

    [Token(Token = "0x4001A30")]
    [FieldOffset(Offset = "0x58")]
    private float _nextCheckIsInside;

    [Token(Token = "0x4001A31")]
    [FieldOffset(Offset = "0x5C")]
    private bool _isInside;

    [Token(Token = "0x4001A32")]
    [FieldOffset(Offset = "0x60")]
    private readonly PatrolStayAtPositionLayer _patrolLogic;

    [Token(Token = "0x4001A33")]
    [FieldOffset(Offset = "0x68")]
    private readonly HideAndSuicideLayer _hideAndSuicide;

    [Token(Token = "0x4001A34")]
    [FieldOffset(Offset = "0x70")]
    private readonly RunAndHideFightLayer _runAndHide;

    [Token(Token = "0x4001A35")]
    [FieldOffset(Offset = "0x78")]
    private readonly LeaveMapLayer _leave;

    [Token(Token = "0x4001A36")]
    [FieldOffset(Offset = "0x80")]
    private float _nextCheckTime;

    [Token(Token = "0x6002346")]
    [Address(RVA = "0x1A87C70", Offset = "0x1A86670", VA = "0x181A87C70")]
    public SectantPriestLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002346 token=0x6002346 RVA=0x1A87C70");
    }

    [Token(Token = "0x6002347")]
    [Address(RVA = "0x1A88290", Offset = "0x1A86C90", VA = "0x181A88290", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002347 token=0x6002347 RVA=0x1A88290");
    }

    [Token(Token = "0x6002348")]
    [Address(RVA = "0x1A882F0", Offset = "0x1A86CF0", VA = "0x181A882F0", Slot = "4")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002348 token=0x6002348 RVA=0x1A882F0");
    }

    [Token(Token = "0x6002349")]
    [Address(RVA = "0x1A876B0", Offset = "0x1A860B0", VA = "0x181A876B0", Slot = "8")]
    public override void SetCorePosition(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002349 token=0x6002349 RVA=0x1A876B0");
    }

    [Token(Token = "0x600234A")]
    [Address(RVA = "0x1A883D0", Offset = "0x1A86DD0", VA = "0x181A883D0", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600234A token=0x600234A RVA=0x1A883D0");
    }

    [Token(Token = "0x600234B")]
    [Address(RVA = "0x1A88410", Offset = "0x1A86E10", VA = "0x181A88410")]
    protected void CheckIsInside()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600234B token=0x600234B RVA=0x1A88410");
    }

    [Token(Token = "0x600234C")]
    [Address(RVA = "0x1A88670", Offset = "0x1A87070", VA = "0x181A88670")]
    private void OnFollowerStatusChange(IBotOwner arg1, FollowerStatusChange arg2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600234C token=0x600234C RVA=0x1A88670");
    }

    [Token(Token = "0x600234D")]
    [Address(RVA = "0x1A887A0", Offset = "0x1A871A0", VA = "0x181A887A0")]
    private void TryChangeToSuicide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600234D token=0x600234D RVA=0x1A887A0");
    }

    [Token(Token = "0x600234E")]
    [Address(RVA = "0x1A88860", Offset = "0x1A87260", VA = "0x181A88860")]
    private void CheckEnemiesWithCheatVision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600234E token=0x600234E RVA=0x1A88860");
    }

    [Token(Token = "0x600234F")]
    [Address(RVA = "0x1A88AF0", Offset = "0x1A874F0", VA = "0x181A88AF0", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600234F token=0x600234F RVA=0x1A88AF0");
    }
}
