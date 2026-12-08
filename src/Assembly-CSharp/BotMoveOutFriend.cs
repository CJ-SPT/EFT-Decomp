// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000516")]
public class BotMoveOutFriend : BotData
{
    [Token(Token = "0x4001BFA")]
    [FieldOffset(Offset = "0x18")]
    private float _nextCheckDistPos;

    [Token(Token = "0x4001BFB")]
    [FieldOffset(Offset = "0x1C")]
    private float _dontUseStop;

    [Token(Token = "0x4001BFC")]
    [FieldOffset(Offset = "0x20")]
    private float _offsetDist;

    [Token(Token = "0x4001BFD")]
    [FieldOffset(Offset = "0x24")]
    private float _sDistToMoveOut;

    [Token(Token = "0x4001BFE")]
    [FieldOffset(Offset = "0x28")]
    private int MAX_TO_CHECK_CLOSE;

    [Token(Token = "0x170005FB")]
    public float DontUseStop
    {
        [Token(Token = "0x60025A9")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10")]
        get
        {
            // Reimplemented token=0x060025A9 nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._dontUseStop;
        }
    }

    [Token(Token = "0x60025AA")]
    [Address(RVA = "0x1AC16B0", Offset = "0x1AC00B0", VA = "0x181AC16B0")]
    public void UpdateMoveOutFriend()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025AA token=0x60025AA RVA=0x1AC16B0");
    }

    [Token(Token = "0x60025AB")]
    [Address(RVA = "0x1AC1F00", Offset = "0x1AC0900", VA = "0x181AC1F00")]
    private Vector3 ResolveMoveOutDirection(Vector3 normDir, Vector3 dirFromFriend)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025AB token=0x60025AB RVA=0x1AC1F00");
    }

    [Token(Token = "0x60025AC")]
    [Address(RVA = "0x1AC2150", Offset = "0x1AC0B50", VA = "0x181AC2150")]
    private static bool IsVector3Finite(Vector3 v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025AC token=0x60025AC RVA=0x1AC2150");
    }

    [Token(Token = "0x60025AD")]
    [Address(RVA = "0x1AC21B0", Offset = "0x1AC0BB0", VA = "0x181AC21B0")]
    public BotMoveOutFriend(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025AD token=0x60025AD RVA=0x1AC21B0");
    }
}
