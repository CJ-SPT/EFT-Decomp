// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Token(Token = "0x200166D")]
public struct DoubleVector3
{
    [Token(Token = "0x4008672")]
    [FieldOffset(Offset = "0x0")]
    public double x;

    [Token(Token = "0x4008673")]
    [FieldOffset(Offset = "0x8")]
    public double y;

    [Token(Token = "0x4008674")]
    [FieldOffset(Offset = "0x10")]
    public double z;

    [Token(Token = "0x17001530")]
    public double this[int index]
    {
        [Token(Token = "0x6009096")]
        [Address(RVA = "0x24A4540", Offset = "0x24A2F40", VA = "0x1824A4540")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009096 token=0x6009096 RVA=0x24A4540"); }
        [Token(Token = "0x6009097")]
        [Address(RVA = "0x24A45D0", Offset = "0x24A2FD0", VA = "0x1824A45D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009097 token=0x6009097 RVA=0x24A45D0"); }
    }

    [Token(Token = "0x17001531")]
    public DoubleVector3 normalized
    {
        [Token(Token = "0x600909C")]
        [Address(RVA = "0x24A4750", Offset = "0x24A3150", VA = "0x1824A4750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600909C token=0x600909C RVA=0x24A4750"); }
    }

    [Token(Token = "0x17001532")]
    public double magnitude
    {
        [Token(Token = "0x600909D")]
        [Address(RVA = "0x24A47D0", Offset = "0x24A31D0", VA = "0x1824A47D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600909D token=0x600909D RVA=0x24A47D0"); }
    }

    [Token(Token = "0x17001533")]
    public double sqrMagnitude
    {
        [Token(Token = "0x600909E")]
        [Address(RVA = "0x24A48B0", Offset = "0x24A32B0", VA = "0x1824A48B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600909E token=0x600909E RVA=0x24A48B0"); }
    }

    [Token(Token = "0x17001534")]
    public static DoubleVector3 zero
    {
        [Token(Token = "0x600909F")]
        [Address(RVA = "0x24A48E0", Offset = "0x24A32E0", VA = "0x1824A48E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600909F token=0x600909F RVA=0x24A48E0"); }
    }

    [Token(Token = "0x17001535")]
    public static DoubleVector3 one
    {
        [Token(Token = "0x60090A0")]
        [Address(RVA = "0x24A4900", Offset = "0x24A3300", VA = "0x1824A4900")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090A0 token=0x60090A0 RVA=0x24A4900"); }
    }

    [Token(Token = "0x17001536")]
    public static DoubleVector3 forward
    {
        [Token(Token = "0x60090A1")]
        [Address(RVA = "0x24A4920", Offset = "0x24A3320", VA = "0x1824A4920")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090A1 token=0x60090A1 RVA=0x24A4920"); }
    }

    [Token(Token = "0x17001537")]
    public static DoubleVector3 back
    {
        [Token(Token = "0x60090A2")]
        [Address(RVA = "0x24A4940", Offset = "0x24A3340", VA = "0x1824A4940")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090A2 token=0x60090A2 RVA=0x24A4940"); }
    }

    [Token(Token = "0x17001538")]
    public static DoubleVector3 up
    {
        [Token(Token = "0x60090A3")]
        [Address(RVA = "0x24A4960", Offset = "0x24A3360", VA = "0x1824A4960")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090A3 token=0x60090A3 RVA=0x24A4960"); }
    }

    [Token(Token = "0x17001539")]
    public static DoubleVector3 down
    {
        [Token(Token = "0x60090A4")]
        [Address(RVA = "0x24A4980", Offset = "0x24A3380", VA = "0x1824A4980")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090A4 token=0x60090A4 RVA=0x24A4980"); }
    }

    [Token(Token = "0x1700153A")]
    public static DoubleVector3 left
    {
        [Token(Token = "0x60090A5")]
        [Address(RVA = "0x24A49A0", Offset = "0x24A33A0", VA = "0x1824A49A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090A5 token=0x60090A5 RVA=0x24A49A0"); }
    }

    [Token(Token = "0x1700153B")]
    public static DoubleVector3 right
    {
        [Token(Token = "0x60090A6")]
        [Address(RVA = "0x24A49C0", Offset = "0x24A33C0", VA = "0x1824A49C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090A6 token=0x60090A6 RVA=0x24A49C0"); }
    }

    [Token(Token = "0x1700153C")]
    [Obsolete("Use DoubleVector3.forward instead.")]
    public static DoubleVector3 fwd
    {
        [Token(Token = "0x60090A7")]
        [Address(RVA = "0x24A4920", Offset = "0x24A3320", VA = "0x1824A4920")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090A7 token=0x60090A7 RVA=0x24A4920"); }
    }

    [Token(Token = "0x6009098")]
    [Address(RVA = "0x24A4660", Offset = "0x24A3060", VA = "0x1824A4660")]
    public Vector2 ToVector2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009098 token=0x6009098 RVA=0x24A4660");
    }

    [Token(Token = "0x6009099")]
    [Address(RVA = "0x24A4680", Offset = "0x24A3080", VA = "0x1824A4680")]
    public Vector3 ToVector3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009099 token=0x6009099 RVA=0x24A4680");
    }

    [Token(Token = "0x600909A")]
    [Address(RVA = "0x24A46B0", Offset = "0x24A30B0", VA = "0x1824A46B0")]
    public DoubleVector4 ToDoubleVector4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600909A token=0x600909A RVA=0x24A46B0");
    }

    [Token(Token = "0x600909B")]
    [Address(RVA = "0x24A4730", Offset = "0x24A3130", VA = "0x1824A4730")]
    public DoubleVector2 ToDoubleVector2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600909B token=0x600909B RVA=0x24A4730");
    }

    [Token(Token = "0x60090A8")]
    [Address(RVA = "0x24A49E0", Offset = "0x24A33E0", VA = "0x1824A49E0")]
    public DoubleVector3(double x, double y, double z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090A8 token=0x60090A8 RVA=0x24A49E0");
    }

    [Token(Token = "0x60090A9")]
    [Address(RVA = "0x24A49F0", Offset = "0x24A33F0", VA = "0x1824A49F0")]
    public DoubleVector3(double x, double y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090A9 token=0x60090A9 RVA=0x24A49F0");
    }

    [Token(Token = "0x60090AA")]
    [Address(RVA = "0x24A4A10", Offset = "0x24A3410", VA = "0x1824A4A10")]
    public static DoubleVector3 Lerp(DoubleVector3 a, DoubleVector3 b, double t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090AA token=0x60090AA RVA=0x24A4A10");
    }

    [Token(Token = "0x60090AB")]
    [Address(RVA = "0x24A4B50", Offset = "0x24A3550", VA = "0x1824A4B50")]
    public static DoubleVector3 LerpUnclamped(DoubleVector3 a, DoubleVector3 b, double t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090AB token=0x60090AB RVA=0x24A4B50");
    }

    [Token(Token = "0x60090AC")]
    [Address(RVA = "0x24A4BA0", Offset = "0x24A35A0", VA = "0x1824A4BA0")]
    public static DoubleVector3 MoveTowards(DoubleVector3 current, DoubleVector3 target, double maxDistanceDelta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090AC token=0x60090AC RVA=0x24A4BA0");
    }

    [Token(Token = "0x60090AD")]
    [Address(RVA = "0x24A49E0", Offset = "0x24A33E0", VA = "0x1824A49E0")]
    public void Set(double new_x, double new_y, double new_z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090AD token=0x60090AD RVA=0x24A49E0");
    }

    [Token(Token = "0x60090AE")]
    [Address(RVA = "0x24A4CD0", Offset = "0x24A36D0", VA = "0x1824A4CD0")]
    public static DoubleVector3 Scale(DoubleVector3 a, DoubleVector3 b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090AE token=0x60090AE RVA=0x24A4CD0");
    }

    [Token(Token = "0x60090AF")]
    [Address(RVA = "0x24A4D10", Offset = "0x24A3710", VA = "0x1824A4D10")]
    public void Scale(DoubleVector3 scale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090AF token=0x60090AF RVA=0x24A4D10");
    }

    [Token(Token = "0x60090B0")]
    [Address(RVA = "0x24A4D40", Offset = "0x24A3740", VA = "0x1824A4D40")]
    public static DoubleVector3 Cross(DoubleVector3 lhs, DoubleVector3 rhs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090B0 token=0x60090B0 RVA=0x24A4D40");
    }

    [Token(Token = "0x60090B1")]
    [Address(RVA = "0x24A4DA0", Offset = "0x24A37A0", VA = "0x1824A4DA0", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090B1 token=0x60090B1 RVA=0x24A4DA0");
    }

    [Token(Token = "0x60090B2")]
    [Address(RVA = "0x24A4E20", Offset = "0x24A3820", VA = "0x1824A4E20", Slot = "0")]
    public override bool Equals(object other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090B2 token=0x60090B2 RVA=0x24A4E20");
    }

    [Token(Token = "0x60090B3")]
    [Address(RVA = "0x24A4F60", Offset = "0x24A3960", VA = "0x1824A4F60")]
    public static DoubleVector3 Reflect(DoubleVector3 inDirection, DoubleVector3 inNormal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090B3 token=0x60090B3 RVA=0x24A4F60");
    }

    [Token(Token = "0x60090B4")]
    [Address(RVA = "0x24A5000", Offset = "0x24A3A00", VA = "0x1824A5000")]
    public static DoubleVector3 Normalize(DoubleVector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090B4 token=0x60090B4 RVA=0x24A5000");
    }

    [Token(Token = "0x60090B5")]
    [Address(RVA = "0x24A50A0", Offset = "0x24A3AA0", VA = "0x1824A50A0")]
    public void Normalize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090B5 token=0x60090B5 RVA=0x24A50A0");
    }

    [Token(Token = "0x60090B6")]
    [Address(RVA = "0x24A5120", Offset = "0x24A3B20", VA = "0x1824A5120")]
    public static double Dot(DoubleVector3 lhs, DoubleVector3 rhs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090B6 token=0x60090B6 RVA=0x24A5120");
    }

    [Token(Token = "0x60090B7")]
    [Address(RVA = "0x24A5150", Offset = "0x24A3B50", VA = "0x1824A5150")]
    public static double Distance(DoubleVector3 a, DoubleVector3 b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090B7 token=0x60090B7 RVA=0x24A5150");
    }

    [Token(Token = "0x60090B8")]
    [Address(RVA = "0x24A5220", Offset = "0x24A3C20", VA = "0x1824A5220")]
    public static DoubleVector3 ClampMagnitude(DoubleVector3 vector, double maxLength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090B8 token=0x60090B8 RVA=0x24A5220");
    }

    [Token(Token = "0x60090B9")]
    [Address(RVA = "0x24A5310", Offset = "0x24A3D10", VA = "0x1824A5310")]
    public static double Magnitude(DoubleVector3 a)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090B9 token=0x60090B9 RVA=0x24A5310");
    }

    [Token(Token = "0x60090BA")]
    [Address(RVA = "0x24A48B0", Offset = "0x24A32B0", VA = "0x1824A48B0")]
    public static double SqrMagnitude(DoubleVector3 a)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090BA token=0x60090BA RVA=0x24A48B0");
    }

    [Token(Token = "0x60090BB")]
    [Address(RVA = "0x24A5400", Offset = "0x24A3E00", VA = "0x1824A5400")]
    public static DoubleVector3 Min(DoubleVector3 lhs, DoubleVector3 rhs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090BB token=0x60090BB RVA=0x24A5400");
    }

    [Token(Token = "0x60090BC")]
    [Address(RVA = "0x24A5500", Offset = "0x24A3F00", VA = "0x1824A5500")]
    public static DoubleVector3 Max(DoubleVector3 lhs, DoubleVector3 rhs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090BC token=0x60090BC RVA=0x24A5500");
    }

    [Token(Token = "0x60090BD")]
    [Address(RVA = "0x24A5600", Offset = "0x24A4000", VA = "0x1824A5600")]
    public static DoubleVector3 operator +(DoubleVector3 a, DoubleVector3 b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090BD token=0x60090BD RVA=0x24A5600");
    }

    [Token(Token = "0x60090BE")]
    [Address(RVA = "0x24A5640", Offset = "0x24A4040", VA = "0x1824A5640")]
    public static DoubleVector3 operator -(DoubleVector3 a, DoubleVector3 b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090BE token=0x60090BE RVA=0x24A5640");
    }

    [Token(Token = "0x60090BF")]
    [Address(RVA = "0x24A5680", Offset = "0x24A4080", VA = "0x1824A5680")]
    public static DoubleVector3 operator -(DoubleVector3 a)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090BF token=0x60090BF RVA=0x24A5680");
    }

    [Token(Token = "0x60090C0")]
    [Address(RVA = "0x24A56B0", Offset = "0x24A40B0", VA = "0x1824A56B0")]
    public static DoubleVector3 operator *(DoubleVector3 a, double d)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090C0 token=0x60090C0 RVA=0x24A56B0");
    }

    [Token(Token = "0x60090C1")]
    [Address(RVA = "0x24A56D0", Offset = "0x24A40D0", VA = "0x1824A56D0")]
    public static DoubleVector3 operator *(double d, DoubleVector3 a)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090C1 token=0x60090C1 RVA=0x24A56D0");
    }

    [Token(Token = "0x60090C2")]
    [Address(RVA = "0x24A56F0", Offset = "0x24A40F0", VA = "0x1824A56F0")]
    public static DoubleVector3 operator /(DoubleVector3 a, double d)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090C2 token=0x60090C2 RVA=0x24A56F0");
    }

    [Token(Token = "0x60090C3")]
    [Address(RVA = "0x24A5710", Offset = "0x24A4110", VA = "0x1824A5710")]
    public static bool operator ==(DoubleVector3 lhs, DoubleVector3 rhs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090C3 token=0x60090C3 RVA=0x24A5710");
    }

    [Token(Token = "0x60090C4")]
    [Address(RVA = "0x24A5760", Offset = "0x24A4160", VA = "0x1824A5760")]
    public static bool operator !=(DoubleVector3 lhs, DoubleVector3 rhs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090C4 token=0x60090C4 RVA=0x24A5760");
    }

    [Token(Token = "0x60090C5")]
    [Address(RVA = "0x24A57B0", Offset = "0x24A41B0", VA = "0x1824A57B0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090C5 token=0x60090C5 RVA=0x24A57B0");
    }

    [Token(Token = "0x60090C6")]
    [Address(RVA = "0x24A5990", Offset = "0x24A4390", VA = "0x1824A5990")]
    public string ToString(string format)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060090C6 token=0x60090C6 RVA=0x24A5990");
    }
}
