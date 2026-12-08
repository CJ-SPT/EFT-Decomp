// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem.Data;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001161")]
public class SoundPropagationJobScheduler : IDisposable
{
    [Token(Token = "0x4006A84")]
    private const byte ENDPOINT_NODES_COUNT = 2;

    [Token(Token = "0x4006A85")]
    private const short MIN_DYNAMIC_ROUTES = 350;

    [Token(Token = "0x4006A86")]
    [FieldOffset(Offset = "0x10")]
    private readonly PropagationSettings _settings;

    [Token(Token = "0x4006A87")]
    [FieldOffset(Offset = "0x18")]
    private NativeArray<AudioNode> _routeNodesData;

    [Token(Token = "0x4006A88")]
    [FieldOffset(Offset = "0x28")]
    private NativeArray<AudioRouteData> _routesSettingsData;

    [Token(Token = "0x4006A89")]
    [FieldOffset(Offset = "0x38")]
    private NativeArray<int> _routesPortalIndicesData;

    [Token(Token = "0x4006A8A")]
    [FieldOffset(Offset = "0x48")]
    private NativeList<RoomPair.AudioPortalData> _staticPortalDataList;

    [Token(Token = "0x4006A8B")]
    [FieldOffset(Offset = "0x50")]
    private NativeArray<float> _lowestCost;

    [Token(Token = "0x4006A8C")]
    [FieldOffset(Offset = "0x60")]
    private NativeArray<float> _bestCost;

    [Token(Token = "0x4006A8D")]
    [FieldOffset(Offset = "0x70")]
    private NativeArray<float> _lowestDistance;

    [Token(Token = "0x4006A8E")]
    [FieldOffset(Offset = "0x80")]
    private NativeArray<float> _bestDistance;

    [Token(Token = "0x4006A8F")]
    [FieldOffset(Offset = "0x90")]
    private float _propagationScore;

    [Token(Token = "0x4006A90")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private JobHandle LastHandle__BackingField;

    [Token(Token = "0x17001160")]
    public float PropagationScore
    {
        [Token(Token = "0x60072AA")]
        [Address(RVA = "0x21E9C90", Offset = "0x21E8690", VA = "0x1821E9C90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072AA token=0x60072AA RVA=0x21E9C90"); }
    }

    [Token(Token = "0x17001161")]
    public bool DataDisposed
    {
        [Token(Token = "0x60072AB")]
        [Address(RVA = "0x21E9CB0", Offset = "0x21E86B0", VA = "0x1821E9CB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072AB token=0x60072AB RVA=0x21E9CB0"); }
    }

    [Token(Token = "0x17001162")]
    public JobHandle LastHandle
    {
        [Token(Token = "0x60072AC")]
        [Address(RVA = "0x21E9CF0", Offset = "0x21E86F0", VA = "0x1821E9CF0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072AC token=0x60072AC RVA=0x21E9CF0"); }
        [Token(Token = "0x60072AD")]
        [Address(RVA = "0x21E9D00", Offset = "0x21E8700", VA = "0x1821E9D00")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072AD token=0x60072AD RVA=0x21E9D00"); }
    }

    [Token(Token = "0x60072A9")]
    [Address(RVA = "0x21E97A0", Offset = "0x21E81A0", VA = "0x1821E97A0")]
    public SoundPropagationJobScheduler(SpatialAudioLocationInfo locationInfo, PropagationSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072A9 token=0x60072A9 RVA=0x21E97A0");
    }

    [Token(Token = "0x60072AE")]
    [Address(RVA = "0x21E9D10", Offset = "0x21E8710", VA = "0x1821E9D10")]
    public void PrepareData(RoomPair roomPair, bool isGlobalDataNeedUpdate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072AE token=0x60072AE RVA=0x21E9D10");
    }

    [Token(Token = "0x60072AF")]
    [Address(RVA = "0x21EA040", Offset = "0x21E8A40", VA = "0x1821EA040")]
    public JobHandle Schedule(in Vector3 sourcePosition, in Vector3 listenerPosition, bool isReversed, float qualityFactor = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072AF token=0x60072AF RVA=0x21EA040");
    }

    [Token(Token = "0x60072B0")]
    [Address(RVA = "0x21EA7B0", Offset = "0x21E91B0", VA = "0x1821EA7B0")]
    public void CompleteAndDisposeData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072B0 token=0x60072B0 RVA=0x21EA7B0");
    }

    [Token(Token = "0x60072B1")]
    [Address(RVA = "0x21EA7D0", Offset = "0x21E91D0", VA = "0x1821EA7D0")]
    public void Complete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072B1 token=0x60072B1 RVA=0x21EA7D0");
    }

    [Token(Token = "0x60072B2")]
    [Address(RVA = "0x21EA870", Offset = "0x21E9270", VA = "0x1821EA870")]
    public void DisposeData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072B2 token=0x60072B2 RVA=0x21EA870");
    }

    [Token(Token = "0x60072B3")]
    [Address(RVA = "0x21EA960", Offset = "0x21E9360", VA = "0x1821EA960", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072B3 token=0x60072B3 RVA=0x21EA960");
    }
}
