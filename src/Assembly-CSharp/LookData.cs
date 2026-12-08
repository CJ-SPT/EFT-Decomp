// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200052B")]
public class LookData : BotData
{
    [Token(Token = "0x4001C85")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    protected int _lastSideSign;

    [Token(Token = "0x4001C86")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    protected float _nextCheckTimeSetLookAnotherSide;

    [Token(Token = "0x4001C87")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    protected float LOOK_TO_ENEMY_TIME;

    [Token(Token = "0x4001C88")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    protected float _nextCheckTimeSetLookHearing;

    [Token(Token = "0x6002697")]
    [Address(RVA = "0x1AD6680", Offset = "0x1AD5080", VA = "0x181AD6680")]
    public static LookData Create(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002697 token=0x6002697 RVA=0x1AD6680");
    }

    [Token(Token = "0x6002698")]
    [Address(RVA = "0x1AD6770", Offset = "0x1AD5170", VA = "0x181AD6770")]
    public LookData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002698 token=0x6002698 RVA=0x1AD6770");
    }

    [Token(Token = "0x6002699")]
    [Address(RVA = "0x1AD6810", Offset = "0x1AD5210", VA = "0x181AD6810")]
    public void ResetUpdateTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002699 token=0x6002699 RVA=0x1AD6810");
    }

    [Token(Token = "0x600269A")]
    [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0", Slot = "4")]
    protected virtual bool IsLookPointExistAndValid(CustomNavigationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600269A token=0x600269A RVA=0x76A2A0");
    }

    [Token(Token = "0x600269B")]
    [Address(RVA = "0x1AD6830", Offset = "0x1AD5230", VA = "0x181AD6830", Slot = "5")]
    public virtual void SetLookPointByHearing([Optional] CustomNavigationPoint closestPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600269B token=0x600269B RVA=0x1AD6830");
    }

    [Token(Token = "0x600269C")]
    [Address(RVA = "0x1AD7F00", Offset = "0x1AD6900", VA = "0x181AD7F00")]
    public Vector3 RotateWallBySide(CustomNavigationPoint covPoint, int side = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600269C token=0x600269C RVA=0x1AD7F00");
    }

    [Token(Token = "0x600269D")]
    [Address(RVA = "0x1AD8090", Offset = "0x1AD6A90", VA = "0x181AD8090")]
    protected Vector3 UsePlaceForCheck(PlaceForCheck palce)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600269D token=0x600269D RVA=0x1AD8090");
    }

    [Token(Token = "0x600269E")]
    [Address(RVA = "0x1AD84C0", Offset = "0x1AD6EC0", VA = "0x181AD84C0")]
    private static Vector3 ClampVerticalIfIndoor(Vector3 source, bool isIndoor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600269E token=0x600269E RVA=0x1AD84C0");
    }
}
