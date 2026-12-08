// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E12")]
public class SimpleSparksAdapter : Emitter
{
    [Serializable]
    [Token(Token = "0x2000E13")]
    public class CurveValue
    {
        [Token(Token = "0x40055CE")]
        [FieldOffset(Offset = "0x10")]
        public AnimationCurve Curve;

        [Token(Token = "0x40055CF")]
        [FieldOffset(Offset = "0x18")]
        public float Value;

        [Token(Token = "0x40055D0")]
        [FieldOffset(Offset = "0x20")]
        public float[] Values;

        [Token(Token = "0x6005FD2")]
        [Address(RVA = "0x1FDABB0", Offset = "0x1FD95B0", VA = "0x181FDABB0")]
        public void RecalcVals()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FD2 token=0x6005FD2 RVA=0x1FDABB0");
        }

        [Token(Token = "0x6005FD3")]
        [Address(RVA = "0x1FDACB0", Offset = "0x1FD96B0", VA = "0x181FDACB0")]
        public void RecalcVals(Func<float, float> func)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FD3 token=0x6005FD3 RVA=0x1FDACB0");
        }

        [Token(Token = "0x6005FD4")]
        [Address(RVA = "0x20085B0", Offset = "0x2006FB0", VA = "0x1820085B0")]
        public CurveValue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FD4 token=0x6005FD4 RVA=0x20085B0");
        }
    }

    [Serializable]
    [Token(Token = "0x2000E14")]
    public class ByteCurveValue
    {
        [Token(Token = "0x40055D1")]
        [FieldOffset(Offset = "0x10")]
        public AnimationCurve Curve;

        [Token(Token = "0x40055D2")]
        [FieldOffset(Offset = "0x18")]
        public byte Value;

        [Token(Token = "0x40055D3")]
        [FieldOffset(Offset = "0x20")]
        public byte[] Values;

        [Token(Token = "0x6005FD5")]
        [Address(RVA = "0x1FDAF00", Offset = "0x1FD9900", VA = "0x181FDAF00")]
        public void RecalcVals()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FD5 token=0x6005FD5 RVA=0x1FDAF00");
        }

        [Token(Token = "0x6005FD6")]
        [Address(RVA = "0x1FDB010", Offset = "0x1FD9A10", VA = "0x181FDB010")]
        public void RecalcVals(Func<float, float> func)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FD6 token=0x6005FD6 RVA=0x1FDB010");
        }

        [Token(Token = "0x6005FD7")]
        [Address(RVA = "0x20086E0", Offset = "0x20070E0", VA = "0x1820086E0")]
        public ByteCurveValue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FD7 token=0x6005FD7 RVA=0x20086E0");
        }
    }

    [Token(Token = "0x2000E15")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40055D4")]
        [FieldOffset(Offset = "0x0")]
        public static Func<float, float> _003C0_003E__LimitDrag;
    }

    [Token(Token = "0x40055C2")]
    [FieldOffset(Offset = "0x20")]
    public SimpleSparksRenderer SimpleSparksObject;

    [Token(Token = "0x40055C3")]
    [FieldOffset(Offset = "0x28")]
    [UberDraw("Curve 240;Value 60", true)]
    public CurveValue LifetimeCurve;

    [Token(Token = "0x40055C4")]
    [FieldOffset(Offset = "0x30")]
    [UberDraw("Curve 240;Value 60", true)]
    public CurveValue SpeedCurve;

    [Token(Token = "0x40055C5")]
    [FieldOffset(Offset = "0x38")]
    [UberDraw("Curve 240;Value 60", true)]
    public CurveValue GravityCurve;

    [Token(Token = "0x40055C6")]
    [FieldOffset(Offset = "0x40")]
    [UberDraw("Curve 240;Value 60", true)]
    public CurveValue DragCurve;

    [Token(Token = "0x40055C7")]
    [FieldOffset(Offset = "0x48")]
    [UberDraw("Curve 240;Value 120 S 0 255", true)]
    public ByteCurveValue EmissionCurve;

    [Token(Token = "0x40055C8")]
    [FieldOffset(Offset = "0x50")]
    [UberDraw("Curve 240;Value 120 S 0 255", true)]
    public ByteCurveValue SizeCurve;

    [Token(Token = "0x40055C9")]
    [FieldOffset(Offset = "0x58")]
    [UberDraw("Curve 240;Value 120 S 0 255", true)]
    public ByteCurveValue TurbulenceAmplitudeCurve;

    [Token(Token = "0x40055CA")]
    [FieldOffset(Offset = "0x60")]
    [UberDraw("Curve 240;Value 120 S 0 255", true)]
    public ByteCurveValue TurbulenceFrequencyCurve;

    [Token(Token = "0x40055CB")]
    [FieldOffset(Offset = "0x68")]
    public float EmissionTimeShift;

    [Token(Token = "0x40055CC")]
    private const int Count = 128;

    [Token(Token = "0x40055CD")]
    private const float Step = 1f / 128f;

    [Token(Token = "0x6005FCD")]
    [Address(RVA = "0x2007D90", Offset = "0x2006790", VA = "0x182007D90")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FCD token=0x6005FCD RVA=0x2007D90");
    }

    [Token(Token = "0x6005FCE")]
    [Address(RVA = "0x2007ED0", Offset = "0x20068D0", VA = "0x182007ED0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FCE token=0x6005FCE RVA=0x2007ED0");
    }

    [Token(Token = "0x6005FCF")]
    [Address(RVA = "0x2008180", Offset = "0x2006B80", VA = "0x182008180")]
    private static float LimitDrag(float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FCF token=0x6005FCF RVA=0x2008180");
    }

    [Token(Token = "0x6005FD0")]
    [Address(RVA = "0x2008240", Offset = "0x2006C40", VA = "0x182008240", Slot = "4")]
    public override void Emit(Vector3 pos, Vector3 vel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FD0 token=0x6005FD0 RVA=0x2008240");
    }

    [Token(Token = "0x6005FD1")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public SimpleSparksAdapter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FD1 token=0x6005FD1 RVA=0x6C3700");
    }
}
