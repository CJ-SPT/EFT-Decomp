// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20002B3")]
public class NavGraphWayCalc
{
    [Token(Token = "0x4000DE3")]
    private const float COEF = 1f;

    [Token(Token = "0x4000DE4")]
    [FieldOffset(Offset = "0x10")]
    private readonly NavGraphEditorPoint _from;

    [Token(Token = "0x4000DE5")]
    [FieldOffset(Offset = "0x18")]
    private readonly NavGraphEditorPoint _to;

    [Token(Token = "0x4000DE6")]
    [FieldOffset(Offset = "0x20")]
    private readonly HashSet<int> _sortedsIds;

    [Token(Token = "0x4000DE7")]
    [FieldOffset(Offset = "0x28")]
    private readonly SortedSet<FloatNavGraphPoint> _sorted;

    [Token(Token = "0x4000DE8")]
    [FieldOffset(Offset = "0x30")]
    private int _stepCount;

    [Token(Token = "0x4000DE9")]
    [FieldOffset(Offset = "0x38")]
    private NavGraphContainer _container;

    [Token(Token = "0x4000DEA")]
    [FieldOffset(Offset = "0x40")]
    private List<FloatNavGraphPoint> _way;

    [Token(Token = "0x4000DEB")]
    [FieldOffset(Offset = "0x48")]
    private bool _haveWay;

    [Token(Token = "0x6001008")]
    [Address(RVA = "0x22DDD80", Offset = "0x22DC780", VA = "0x1822DDD80")]
    public NavGraphWayCalc(NavGraphEditorPoint from, NavGraphEditorPoint to, NavGraphContainer container, bool calcNow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001008 token=0x6001008 RVA=0x22DDD80");
    }

    [Token(Token = "0x6001009")]
    [Address(RVA = "0x22DE120", Offset = "0x22DCB20", VA = "0x1822DE120")]
    public float CalcDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001009 token=0x6001009 RVA=0x22DE120");
    }

    [Token(Token = "0x600100A")]
    [Address(RVA = "0x22DE340", Offset = "0x22DCD40", VA = "0x1822DE340")]
    public bool Calc(out List<NavGraphEditorPoint> resWay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600100A token=0x600100A RVA=0x22DE340");
    }

    [Token(Token = "0x600100B")]
    [Address(RVA = "0x22DE640", Offset = "0x22DD040", VA = "0x1822DE640")]
    public void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600100B token=0x600100B RVA=0x22DE640");
    }

    [Token(Token = "0x600100C")]
    [Address(RVA = "0x22DEC90", Offset = "0x22DD690", VA = "0x1822DEC90")]
    public int CountCorners()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600100C token=0x600100C RVA=0x22DEC90");
    }

    [Token(Token = "0x600100D")]
    [Address(RVA = "0x22DECE0", Offset = "0x22DD6E0", VA = "0x1822DECE0")]
    private void OnFinish(bool arg1, FloatNavGraphPoint lastPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600100D token=0x600100D RVA=0x22DECE0");
    }

    [Token(Token = "0x600100E")]
    [Address(RVA = "0x22DEEA0", Offset = "0x22DD8A0", VA = "0x1822DEEA0")]
    private void Step(FloatNavGraphPoint from)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600100E token=0x600100E RVA=0x22DEEA0");
    }

    [Token(Token = "0x600100F")]
    [Address(RVA = "0x22DF0F0", Offset = "0x22DDAF0", VA = "0x1822DF0F0")]
    private bool CheckPoint(FloatNavGraphPoint from)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600100F token=0x600100F RVA=0x22DF0F0");
    }
}
