// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using uLipSync;
using UnityEngine;

namespace Cutscene;

[Token(Token = "0x2001045")]
[CreateAssetMenu(menuName = "uLipSync/Backed data with curves")]
public class BakedDataWithCurves : BakedData
{
    [Serializable]
    [Token(Token = "0x2001046")]
    public class CurveData
    {
        [Token(Token = "0x40064FD")]
        [FieldOffset(Offset = "0x10")]
        public bool isBlendShape;

        [Token(Token = "0x40064FE")]
        [FieldOffset(Offset = "0x14")]
        public int blendShapeIndex;

        [Token(Token = "0x40064FF")]
        [FieldOffset(Offset = "0x18")]
        public string paramName;

        [Token(Token = "0x4006500")]
        [FieldOffset(Offset = "0x20")]
        public AnimationCurve curve;

        [Token(Token = "0x4006501")]
        [FieldOffset(Offset = "0x28")]
        public float resetValue;

        [Token(Token = "0x6006C7F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public CurveData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C7F token=0x6006C7F RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40064FC")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    public List<CurveData> curves;

    [Token(Token = "0x6006C7E")]
    [Address(RVA = "0x2185200", Offset = "0x2183C00", VA = "0x182185200")]
    public BakedDataWithCurves()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C7E token=0x6006C7E RVA=0x2185200");
    }
}
