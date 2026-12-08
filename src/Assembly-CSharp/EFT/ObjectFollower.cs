// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x200203F")]
public class ObjectFollower : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2002040")]
    public struct Line
    {
        [Token(Token = "0x400BB58")]
        [FieldOffset(Offset = "0x0")]
        public Vector3 Point1;

        [Token(Token = "0x400BB59")]
        [FieldOffset(Offset = "0xC")]
        public Vector3 Point2;

        [Token(Token = "0x600D041")]
        [Address(RVA = "0xB0CC40", Offset = "0xB0B640", VA = "0x180B0CC40")]
        public Vector3 GetNearestPointOnLine(Vector3 position)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D041 token=0x600D041 RVA=0xB0CC40");
        }
    }

    [Token(Token = "0x400BB56")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Transform _object;

    [Token(Token = "0x400BB57")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private List<Line> _lines;

    [Token(Token = "0x600D03E")]
    [Address(RVA = "0xB0C6A0", Offset = "0xB0B0A0", VA = "0x180B0C6A0")]
    public void Follow(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D03E token=0x600D03E RVA=0xB0C6A0");
    }

    [Token(Token = "0x600D03F")]
    [Address(RVA = "0xB0C930", Offset = "0xB0B330", VA = "0x180B0C930")]
    private Vector3 GetNearestPoint(Vector3 worldPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D03F token=0x600D03F RVA=0xB0C930");
    }

    [Token(Token = "0x600D040")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ObjectFollower()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D040 token=0x600D040 RVA=0x6C3700");
    }
}
