// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200014A")]
public class NearCoverGroupsCache
{
    [Token(Token = "0x200014B")]
    public delegate int AddPointByDistDelegate(CustomNavigationPoint point, CoverSearchData data);

    [Token(Token = "0x40007B0")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<HashSet<CustomNavigationPoint>> _cachedPoints;

    [Token(Token = "0x40007B1")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<int> _cachedPointsCount;

    [Token(Token = "0x40007B2")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<float> _searchRadius;

    [Token(Token = "0x40007B3")]
    [FieldOffset(Offset = "0x28")]
    private readonly HashSet<CustomNavigationPoint> _emptyHashSet;

    [Token(Token = "0x6000852")]
    [Address(RVA = "0x1B636D0", Offset = "0x1B620D0", VA = "0x181B636D0")]
    public Tuple<float, float> GetSearchRadius(int iteration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000852 token=0x6000852 RVA=0x1B636D0");
    }

    [Token(Token = "0x6000853")]
    [Address(RVA = "0x1B63800", Offset = "0x1B62200", VA = "0x181B63800")]
    public HashSet<CustomNavigationPoint> GetNearGroups(CustomNavigationPoint[] allCoverPoints, CoverSearchData data, int recursionLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000853 token=0x6000853 RVA=0x1B63800");
    }

    [Token(Token = "0x6000854")]
    [Address(RVA = "0x1B64070", Offset = "0x1B62A70", VA = "0x181B64070")]
    private void ComputeRadiusPool(CoverSearchData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000854 token=0x6000854 RVA=0x1B64070");
    }

    [Token(Token = "0x6000855")]
    [Address(RVA = "0x1B64660", Offset = "0x1B63060", VA = "0x181B64660")]
    private int ShallAddPointDist(CustomNavigationPoint point, CoverSearchData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000855 token=0x6000855 RVA=0x1B64660");
    }

    [Token(Token = "0x6000856")]
    [Address(RVA = "0x1B646E0", Offset = "0x1B630E0", VA = "0x181B646E0")]
    private int GetRadiusIndexByBinarySearch(float sDist, int maxIterations)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000856 token=0x6000856 RVA=0x1B646E0");
    }

    [Token(Token = "0x6000857")]
    [Address(RVA = "0x1B64930", Offset = "0x1B63330", VA = "0x181B64930")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000857 token=0x6000857 RVA=0x1B64930");
    }

    [Token(Token = "0x6000858")]
    [Address(RVA = "0x1B64A00", Offset = "0x1B63400", VA = "0x181B64A00")]
    public NearCoverGroupsCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000858 token=0x6000858 RVA=0x1B64A00");
    }
}
