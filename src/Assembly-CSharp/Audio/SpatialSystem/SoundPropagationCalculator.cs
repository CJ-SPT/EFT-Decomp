// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001160")]
public sealed class SoundPropagationCalculator : AbstractSpatialAudioCalculator
{
    [Token(Token = "0x4006A7D")]
    private const int MIN_PROPAGATION_EFFECT = 0;

    [Token(Token = "0x4006A7E")]
    private const int MAX_PROPAGATION_EFFECT = 1;

    [Token(Token = "0x4006A7F")]
    private const float MIN_VECTOR_MAGNITUDE = 0.05f;

    [Token(Token = "0x4006A80")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<int, AudioNode> _portalClosestPointNodes;

    [Token(Token = "0x4006A81")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<AudioNode> _routeNodes;

    [Token(Token = "0x4006A82")]
    [FieldOffset(Offset = "0x30")]
    private readonly uint _maxPropagationDepths;

    [Token(Token = "0x4006A83")]
    [FieldOffset(Offset = "0x34")]
    private float _currentLowestCost;

    [Token(Token = "0x60072A2")]
    [Address(RVA = "0x21E8180", Offset = "0x21E6B80", VA = "0x1821E8180")]
    public SoundPropagationCalculator(uint maxPropagationDepths, SpatialAudioSystem audioSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072A2 token=0x60072A2 RVA=0x21E8180");
    }

    [Token(Token = "0x60072A3")]
    [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970", Slot = "8")]
    public override float GetScore()
    {
        // Reimplemented token=0x060072A3 nativeRVA=0xCE5970.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._currentLowestCost;
    }

    [Token(Token = "0x60072A4")]
    [Address(RVA = "0x21E83C0", Offset = "0x21E6DC0", VA = "0x1821E83C0", Slot = "9")]
    public override float CalculateScore(Vector3 listenerPosition, AudioSourceContainer sourceContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072A4 token=0x60072A4 RVA=0x21E83C0");
    }

    [Token(Token = "0x60072A5")]
    [Address(RVA = "0x21E8740", Offset = "0x21E7140", VA = "0x1821E8740")]
    private void UpdatePortalClosestPoints(Vector3 listenerPosition, Vector3 sourcePosition, BaseSpatialAudioPortal portal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072A5 token=0x60072A5 RVA=0x21E8740");
    }

    [Token(Token = "0x60072A6")]
    [Address(RVA = "0x21E8B00", Offset = "0x21E7500", VA = "0x1821E8B00")]
    private Vector3 ClampPointInBounds(Vector3 point, Collider portalCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072A6 token=0x60072A6 RVA=0x21E8B00");
    }

    [Token(Token = "0x60072A7")]
    [Address(RVA = "0x21E8D70", Offset = "0x21E7770", VA = "0x1821E8D70")]
    private void UpdateRouteNodes(Vector3 sourcePosition, Vector3 listenerPosition, BaseSpatialAudioPortal[] portals)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072A7 token=0x60072A7 RVA=0x21E8D70");
    }

    [Token(Token = "0x60072A8")]
    [Address(RVA = "0x21E9120", Offset = "0x21E7B20", VA = "0x1821E9120")]
    private void GetRouteCostAndDistance(out float cost, out float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072A8 token=0x60072A8 RVA=0x21E9120");
    }
}
