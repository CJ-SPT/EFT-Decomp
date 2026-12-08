// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000DD9")]
public class MuzzleSparks : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000DDA")]
    public class CurveValue
    {
        [Token(Token = "0x4005487")]
        [FieldOffset(Offset = "0x10")]
        public AnimationCurve Curve;

        [Token(Token = "0x4005488")]
        [FieldOffset(Offset = "0x18")]
        public float Value;

        [Token(Token = "0x4005489")]
        [FieldOffset(Offset = "0x20")]
        public float[] Values;

        [Token(Token = "0x6005E54")]
        [Address(RVA = "0x1FDABB0", Offset = "0x1FD95B0", VA = "0x181FDABB0")]
        public void RecalcVals()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E54 token=0x6005E54 RVA=0x1FDABB0");
        }

        [Token(Token = "0x6005E55")]
        [Address(RVA = "0x1FDACB0", Offset = "0x1FD96B0", VA = "0x181FDACB0")]
        public void RecalcVals(Func<float, float> func)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E55 token=0x6005E55 RVA=0x1FDACB0");
        }

        [Token(Token = "0x6005E56")]
        [Address(RVA = "0x1FDADD0", Offset = "0x1FD97D0", VA = "0x181FDADD0")]
        public CurveValue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E56 token=0x6005E56 RVA=0x1FDADD0");
        }
    }

    [Serializable]
    [Token(Token = "0x2000DDB")]
    public class ByteCurveValue
    {
        [Token(Token = "0x400548A")]
        [FieldOffset(Offset = "0x10")]
        public AnimationCurve Curve;

        [Token(Token = "0x400548B")]
        [FieldOffset(Offset = "0x18")]
        public byte Value;

        [Token(Token = "0x400548C")]
        [FieldOffset(Offset = "0x20")]
        public byte[] Values;

        [Token(Token = "0x6005E57")]
        [Address(RVA = "0x1FDAF00", Offset = "0x1FD9900", VA = "0x181FDAF00")]
        public void RecalcVals()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E57 token=0x6005E57 RVA=0x1FDAF00");
        }

        [Token(Token = "0x6005E58")]
        [Address(RVA = "0x1FDB010", Offset = "0x1FD9A10", VA = "0x181FDB010")]
        public void RecalcVals(Func<float, float> func)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E58 token=0x6005E58 RVA=0x1FDB010");
        }

        [Token(Token = "0x6005E59")]
        [Address(RVA = "0x1FDB140", Offset = "0x1FD9B40", VA = "0x181FDB140")]
        public ByteCurveValue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E59 token=0x6005E59 RVA=0x1FDB140");
        }
    }

    [Token(Token = "0x2000DDC")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400548D")]
        [FieldOffset(Offset = "0x0")]
        public static Func<float, float> _003C0_003E__LimitDrag;
    }

    [Token(Token = "0x4005476")]
    [FieldOffset(Offset = "0x20")]
    public float StartPos;

    [Token(Token = "0x4005477")]
    [FieldOffset(Offset = "0x24")]
    public float EmitterRadius;

    [Token(Token = "0x4005478")]
    [FieldOffset(Offset = "0x28")]
    public float ConusSize;

    [Token(Token = "0x4005479")]
    [FieldOffset(Offset = "0x2C")]
    public int CountMin;

    [Token(Token = "0x400547A")]
    [FieldOffset(Offset = "0x30")]
    public int CountRange;

    [Token(Token = "0x400547B")]
    [FieldOffset(Offset = "0x38")]
    [UberDraw("Curve 240;Value 60", true)]
    public CurveValue LifetimeCurve;

    [Token(Token = "0x400547C")]
    [FieldOffset(Offset = "0x40")]
    [UberDraw("Curve 240;Value 60", true)]
    public CurveValue SpeedCurve;

    [Token(Token = "0x400547D")]
    [FieldOffset(Offset = "0x48")]
    [UberDraw("Curve 240;Value 60", true)]
    public CurveValue GravityCurve;

    [Token(Token = "0x400547E")]
    [FieldOffset(Offset = "0x50")]
    [UberDraw("Curve 240;Value 60", true)]
    public CurveValue DragCurve;

    [Token(Token = "0x400547F")]
    [FieldOffset(Offset = "0x58")]
    [UberDraw("Curve 240;Value 120 S 0 255", true)]
    public ByteCurveValue EmissionCurve;

    [Token(Token = "0x4005480")]
    [FieldOffset(Offset = "0x60")]
    [UberDraw("Curve 240;Value 120 S 0 255", true)]
    public ByteCurveValue SizeCurve;

    [Token(Token = "0x4005481")]
    [FieldOffset(Offset = "0x68")]
    [UberDraw("Curve 240;Value 120 S 0 255", true)]
    public ByteCurveValue TurbulenceAmplitudeCurve;

    [Token(Token = "0x4005482")]
    [FieldOffset(Offset = "0x70")]
    [UberDraw("Curve 240;Value 120 S 0 255", true)]
    public ByteCurveValue TurbulenceFrequencyCurve;

    [Token(Token = "0x4005483")]
    [FieldOffset(Offset = "0x78")]
    public float EmissionTimeShift;

    [Token(Token = "0x4005484")]
    [FieldOffset(Offset = "0x80")]
    private Transform _transform;

    [Token(Token = "0x4005485")]
    private const int Count = 128;

    [Token(Token = "0x4005486")]
    private const float Step = 1f / 128f;

    [Token(Token = "0x6005E4E")]
    [Address(RVA = "0x1FDA0C0", Offset = "0x1FD8AC0", VA = "0x181FDA0C0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E4E token=0x6005E4E RVA=0x1FDA0C0");
    }

    [Token(Token = "0x6005E4F")]
    [Address(RVA = "0x1FDA370", Offset = "0x1FD8D70", VA = "0x181FDA370")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E4F token=0x6005E4F RVA=0x1FDA370");
    }

    [Token(Token = "0x6005E50")]
    [Address(RVA = "0x1FDA370", Offset = "0x1FD8D70", VA = "0x181FDA370")]
    private void OnEnabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E50 token=0x6005E50 RVA=0x1FDA370");
    }

    [Token(Token = "0x6005E51")]
    [Address(RVA = "0x1FDA3E0", Offset = "0x1FD8DE0", VA = "0x181FDA3E0")]
    public void Emit(ISparksEmitter emitter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E51 token=0x6005E51 RVA=0x1FDA3E0");
    }

    [Token(Token = "0x6005E52")]
    [Address(RVA = "0x1FDAA90", Offset = "0x1FD9490", VA = "0x181FDAA90")]
    private static float LimitDrag(float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E52 token=0x6005E52 RVA=0x1FDAA90");
    }

    [Token(Token = "0x6005E53")]
    [Address(RVA = "0x1FDAB50", Offset = "0x1FD9550", VA = "0x181FDAB50")]
    public MuzzleSparks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E53 token=0x6005E53 RVA=0x1FDAB50");
    }
}
