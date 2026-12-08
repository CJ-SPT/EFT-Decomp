// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000578")]
public class PatrolMoveBossStayAtPlace : PatrolMoveSimple
{
    [Serializable]
    [Token(Token = "0x2000579")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001DFC")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001DFD")]
        [FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__6_1;

        [Token(Token = "0x60028BE")]
        [Address(RVA = "0x1B11900", Offset = "0x1B10300", VA = "0x181B11900")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028BE token=0x60028BE RVA=0x1B11900");
        }

        [Token(Token = "0x60028BF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028BF token=0x60028BF RVA=0x6C2000");
        }

        [Token(Token = "0x60028C0")]
        [Address(RVA = "0x1B119A0", Offset = "0x1B103A0", VA = "0x181B119A0")]
        internal void _003CUpdate_003Eb__6_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028C0 token=0x60028C0 RVA=0x1B119A0");
        }
    }

    [Token(Token = "0x4001DF8")]
    private const float DIST_TO_SLOW = 4f;

    [Token(Token = "0x4001DF9")]
    [FieldOffset(Offset = "0x30")]
    private float _nextTimeRefreshCover;

    [Token(Token = "0x4001DFA")]
    [FieldOffset(Offset = "0x38")]
    private readonly IPatrolMoveBossStayAtPlace _patrolMoveStay;

    [Token(Token = "0x4001DFB")]
    [FieldOffset(Offset = "0x40")]
    private CustomNavigationPoint _point;

    [Token(Token = "0x60028B5")]
    [Address(RVA = "0x1B101B0", Offset = "0x1B0EBB0", VA = "0x181B101B0")]
    public PatrolMoveBossStayAtPlace(BotOwner owner, PatrollingData data, IPatrolMoveBossStayAtPlace bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028B5 token=0x60028B5 RVA=0x1B101B0");
    }

    [Token(Token = "0x60028B6")]
    [Address(RVA = "0x1B104C0", Offset = "0x1B0EEC0", VA = "0x181B104C0")]
    public Vector3 GetLookToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028B6 token=0x60028B6 RVA=0x1B104C0");
    }

    [Token(Token = "0x60028B7")]
    [Address(RVA = "0x1B10540", Offset = "0x1B0EF40", VA = "0x181B10540", Slot = "7")]
    public override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028B7 token=0x60028B7 RVA=0x1B10540");
    }

    [Token(Token = "0x60028B8")]
    [Address(RVA = "0x1B10B00", Offset = "0x1B0F500", VA = "0x181B10B00", Slot = "8")]
    public override void DrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028B8 token=0x60028B8 RVA=0x1B10B00");
    }

    [Token(Token = "0x60028B9")]
    [Address(RVA = "0x1B10DA0", Offset = "0x1B0F7A0", VA = "0x181B10DA0")]
    private void OnPositionsRecalculated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028B9 token=0x60028B9 RVA=0x1B10DA0");
    }

    [Token(Token = "0x60028BA")]
    [Address(RVA = "0x1B112D0", Offset = "0x1B0FCD0", VA = "0x181B112D0")]
    private void AddBot(IBotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028BA token=0x60028BA RVA=0x1B112D0");
    }

    [Token(Token = "0x60028BB")]
    [Address(RVA = "0x1B115D0", Offset = "0x1B0FFD0", VA = "0x181B115D0")]
    private void OnFollowerStatusChange(IBotOwner bot, FollowerStatusChange status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028BB token=0x60028BB RVA=0x1B115D0");
    }

    [Token(Token = "0x60028BC")]
    [Address(RVA = "0x1B115E0", Offset = "0x1B0FFE0", VA = "0x181B115E0", Slot = "9")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028BC token=0x60028BC RVA=0x1B115E0");
    }

    [Token(Token = "0x60028BD")]
    [Address(RVA = "0x1B11690", Offset = "0x1B10090", VA = "0x181B11690")]
    [CompilerGenerated]
    private void _003CUpdate_003Eb__6_0(CustomNavigationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028BD token=0x60028BD RVA=0x1B11690");
    }
}
