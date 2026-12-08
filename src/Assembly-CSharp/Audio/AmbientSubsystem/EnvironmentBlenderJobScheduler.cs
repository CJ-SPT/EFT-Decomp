// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Audio.SpatialSystem.Data;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x200126F")]
public class EnvironmentBlenderJobScheduler : IDisposable
{
    [Token(Token = "0x400703B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private JobHandle _jobHandle;

    [Token(Token = "0x400703C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private NativeArray<PortalData> _outdoorPortalsData;

    [Token(Token = "0x400703D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private NativeArray<float> _distances;

    [Token(Token = "0x400703E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private NativeArray<PortalCalculatedData> _calculatedPortalData;

    [Token(Token = "0x400703F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private NativeArray<PortalCalculatedData> _optimalCalculatedPortalData;

    [Token(Token = "0x4007040")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private NativeArray<short> _indoorRoomsIds;

    [Token(Token = "0x4007041")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private NativeArray<short> _neighborRoomIDs;

    [Token(Token = "0x4007042")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private bool _nativeArraysDisposed;

    [Token(Token = "0x1700124B")]
    public bool IsCompleted
    {
        [Token(Token = "0x60078B6")]
        [Address(RVA = "0x224B280", Offset = "0x2249C80", VA = "0x18224B280")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078B6 token=0x60078B6 RVA=0x224B280"); }
    }

    [Token(Token = "0x1700124C")]
    public PortalCalculatedData OptimalCalculatedData
    {
        [Token(Token = "0x60078B7")]
        [Address(RVA = "0x224B2D0", Offset = "0x2249CD0", VA = "0x18224B2D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078B7 token=0x60078B7 RVA=0x224B2D0"); }
    }

    [Token(Token = "0x60078B8")]
    [Address(RVA = "0x224B350", Offset = "0x2249D50", VA = "0x18224B350")]
    public void Complete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078B8 token=0x60078B8 RVA=0x224B350");
    }

    [Token(Token = "0x60078B9")]
    [Address(RVA = "0x224B3B0", Offset = "0x2249DB0", VA = "0x18224B3B0")]
    public void PrepareData(PortalData[] currentOutPortalsData, short[] currentIndoorRoomsIDs, short[] neighborRoomIDs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078B9 token=0x60078B9 RVA=0x224B3B0");
    }

    [Token(Token = "0x60078BA")]
    [Address(RVA = "0x224B8D0", Offset = "0x224A2D0", VA = "0x18224B8D0")]
    public void Schedule(
        Vector3 listenerPosition,
        int currentInRoomID,
        float listenerHeightWeight,
        float depthCalculationMult,
        float connectedRoomPenalty,
        float neighborRoomPenalty,
        bool ignoreDistanceRatio,
        [Optional] JobHandle jobHandle
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078BA token=0x60078BA RVA=0x224B8D0");
    }

    [Token(Token = "0x60078BB")]
    [Address(RVA = "0x224BEA0", Offset = "0x224A8A0", VA = "0x18224BEA0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078BB token=0x60078BB RVA=0x224BEA0");
    }

    [Token(Token = "0x60078BC")]
    [Address(RVA = "0xC65EC0", Offset = "0xC648C0", VA = "0x180C65EC0")]
    public EnvironmentBlenderJobScheduler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078BC token=0x60078BC RVA=0xC65EC0");
    }
}
