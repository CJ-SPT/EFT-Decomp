// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200081D")]
public class EllipseCalculator
{
    [Token(Token = "0x200081E")]
    public struct Ellipse
    {
        [Token(Token = "0x4002F6B")]
        [FieldOffset(Offset = "0x0")]
        public double Width;

        [Token(Token = "0x4002F6C")]
        [FieldOffset(Offset = "0x8")]
        public double Height;

        [Token(Token = "0x4002F6D")]
        [FieldOffset(Offset = "0x10")]
        public double PowTwoWidth;

        [Token(Token = "0x4002F6E")]
        [FieldOffset(Offset = "0x18")]
        public double PowTwoHeight;

        [Token(Token = "0x4002F6F")]
        [FieldOffset(Offset = "0x20")]
        public double PowTwoEccentricity;

        [Token(Token = "0x4002F70")]
        [FieldOffset(Offset = "0x28")]
        public int CalcAccuracy;

        [Token(Token = "0x4002F71")]
        [FieldOffset(Offset = "0x30")]
        public double Length;

        [Token(Token = "0x4002F72")]
        [FieldOffset(Offset = "0x38")]
        public double[] CachedLengths;

        [Token(Token = "0x600399E")]
        [Address(RVA = "0x1C9A680", Offset = "0x1C99080", VA = "0x181C9A680")]
        public Ellipse(double width, double height, int calcAccuracy)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600399E token=0x600399E RVA=0x1C9A680");
        }

        [Token(Token = "0x600399F")]
        [Address(RVA = "0x1C9A770", Offset = "0x1C99170", VA = "0x181C9A770")]
        public void CalculateLengthCash()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600399F token=0x600399F RVA=0x1C9A770");
        }

        [Token(Token = "0x60039A0")]
        [Address(RVA = "0x1C9A860", Offset = "0x1C99260", VA = "0x181C9A860")]
        public double GetCurveLength(double startAngle, double angle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039A0 token=0x60039A0 RVA=0x1C9A860");
        }

        [Token(Token = "0x60039A1")]
        [Address(RVA = "0x1C9AB90", Offset = "0x1C99590", VA = "0x181C9AB90")]
        public float GetAngle(float length)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039A1 token=0x60039A1 RVA=0x1C9AB90");
        }

        [Token(Token = "0x60039A2")]
        [Address(RVA = "0x1C9ADD0", Offset = "0x1C997D0", VA = "0x181C9ADD0")]
        public double GetCashLength(int angle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039A2 token=0x60039A2 RVA=0x1C9ADD0");
        }

        [Token(Token = "0x60039A3")]
        [Address(RVA = "0x1C9AFE0", Offset = "0x1C999E0", VA = "0x181C9AFE0")]
        private float GetNearestAngle(float length)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039A3 token=0x60039A3 RVA=0x1C9AFE0");
        }
    }

    [Token(Token = "0x4002F6A")]
    [FieldOffset(Offset = "0x10")]
    private List<Ellipse> _cachedEllipses;

    [Token(Token = "0x6003999")]
    [Address(RVA = "0x1C9A0E0", Offset = "0x1C98AE0", VA = "0x181C9A0E0")]
    public float LengthFromAngle(double widthHalf, double heightHalf, float angle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003999 token=0x6003999 RVA=0x1C9A0E0");
    }

    [Token(Token = "0x600399A")]
    [Address(RVA = "0x1C9A220", Offset = "0x1C98C20", VA = "0x181C9A220")]
    public float AngleFromLength(float widthHalf, float heightHalf, float length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600399A token=0x600399A RVA=0x1C9A220");
    }

    [Token(Token = "0x600399B")]
    [Address(RVA = "0x1C9A2D0", Offset = "0x1C98CD0", VA = "0x181C9A2D0")]
    public float GetLength(double widthHalf, double heightHalf)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600399B token=0x600399B RVA=0x1C9A2D0");
    }

    [Token(Token = "0x600399C")]
    [Address(RVA = "0x1C9A310", Offset = "0x1C98D10", VA = "0x181C9A310")]
    private Ellipse GetEllipse(double widthHalf, double heightHalf)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600399C token=0x600399C RVA=0x1C9A310");
    }

    [Token(Token = "0x600399D")]
    [Address(RVA = "0x1C9A550", Offset = "0x1C98F50", VA = "0x181C9A550")]
    public EllipseCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600399D token=0x600399D RVA=0x1C9A550");
    }
}
