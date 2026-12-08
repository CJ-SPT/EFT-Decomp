// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem.Utils;

[Token(Token = "0x20011AA")]
public class PositionChangeChecker
{
    [Token(Token = "0x4006C3F")]
    [FieldOffset(Offset = "0x10")]
    private Vector3 _previousListenerPos;

    [Token(Token = "0x4006C40")]
    [FieldOffset(Offset = "0x1C")]
    private Vector3 _previousSourcePos;

    [Token(Token = "0x4006C41")]
    [FieldOffset(Offset = "0x28")]
    private float _positionChangeThreshold;

    [Token(Token = "0x600751E")]
    [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
    public void SetThreshold(float threshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600751E token=0x600751E RVA=0x8BCB60");
    }

    [Token(Token = "0x600751F")]
    [Address(RVA = "0x2214D90", Offset = "0x2213790", VA = "0x182214D90")]
    public bool IsPositionChanged(Vector3 sourcePos, Vector3 listenerPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600751F token=0x600751F RVA=0x2214D90");
    }

    [Token(Token = "0x6007520")]
    [Address(RVA = "0x2214E70", Offset = "0x2213870", VA = "0x182214E70")]
    public PositionChangeChecker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007520 token=0x6007520 RVA=0x2214E70");
    }
}
