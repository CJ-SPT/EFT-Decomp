// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200051B")]
public class BotMoverDebug : BotData
{
    [Token(Token = "0x200051C")]
    private struct DebugImpostorStruct
    {
        [Token(Token = "0x4001C52")]
        [FieldOffset(Offset = "0x0")]
        public Vector3 WayPos;

        [Token(Token = "0x4001C53")]
        [FieldOffset(Offset = "0xC")]
        public Vector3 Pos;

        [Token(Token = "0x4001C54")]
        [FieldOffset(Offset = "0x18")]
        public Vector3 StartPos;

        [Token(Token = "0x4001C55")]
        [FieldOffset(Offset = "0x24")]
        public EBotLinkResult Type;
    }

    [Token(Token = "0x4001C4F")]
    private const int MAX_POS_COUNT = 100;

    [Token(Token = "0x4001C50")]
    [FieldOffset(Offset = "0x18")]
    private int _curIndex;

    [Token(Token = "0x4001C51")]
    [FieldOffset(Offset = "0x20")]
    private readonly DebugImpostorStruct[] _debugPos;

    [Token(Token = "0x6002637")]
    [Address(RVA = "0x1ACE840", Offset = "0x1ACD240", VA = "0x181ACE840")]
    public BotMoverDebug(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002637 token=0x6002637 RVA=0x1ACE840");
    }

    [Token(Token = "0x6002638")]
    [Address(RVA = "0x1ACE940", Offset = "0x1ACD340", VA = "0x181ACE940")]
    public void OnDrawGizmosPrevWay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002638 token=0x6002638 RVA=0x1ACE940");
    }

    [Token(Token = "0x6002639")]
    [Address(RVA = "0x1ACF160", Offset = "0x1ACDB60", VA = "0x181ACF160")]
    public void CantFindWayErrorTraceLog()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002639 token=0x6002639 RVA=0x1ACF160");
    }

    [Token(Token = "0x600263A")]
    [Address(RVA = "0x1ACF490", Offset = "0x1ACDE90", VA = "0x181ACF490")]
    public void AddDebugPos(EBotLinkResult debugType, Vector3 startPos, Vector3 realWorldPos, Vector3 originalWayPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600263A token=0x600263A RVA=0x1ACF490");
    }

    [Token(Token = "0x600263B")]
    [Address(RVA = "0x1ACF550", Offset = "0x1ACDF50", VA = "0x181ACF550")]
    private void SetGizmosColor(EBotLinkResult type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600263B token=0x600263B RVA=0x1ACF550");
    }
}
