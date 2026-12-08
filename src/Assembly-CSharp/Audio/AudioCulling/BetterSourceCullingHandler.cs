// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.AuxiliaryAudioUtils;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AudioCulling;

[Token(Token = "0x200122A")]
public class BetterSourceCullingHandler : ICullingHandler<BetterSource>
{
    [Token(Token = "0x200122B")]
    private struct BetterSourceData
    {
        [Token(Token = "0x4006F27")]
        [FieldOffset(Offset = "0x0")]
        public float sqrCullDistance;

        [Token(Token = "0x4006F28")]
        [FieldOffset(Offset = "0x4")]
        public float cachedMaxDistance;

        [Token(Token = "0x4006F29")]
        [FieldOffset(Offset = "0x8")]
        public bool wasRegisteredByCulling;

        [Token(Token = "0x4006F2A")]
        [FieldOffset(Offset = "0x10")]
        public BetterSource source;
    }

    [Token(Token = "0x4006F24")]
    [FieldOffset(Offset = "0x10")]
    private readonly AudioSourcePriorityCalculator _priorityCalculator;

    [Token(Token = "0x4006F25")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<EntityId, BetterSourceData> _sourceDataCache;

    [Token(Token = "0x4006F26")]
    [FieldOffset(Offset = "0x20")]
    private readonly AudioSourcePrewarmer _prewarmer;

    [Token(Token = "0x60076ED")]
    [Address(RVA = "0x22335E0", Offset = "0x2231FE0", VA = "0x1822335E0")]
    public BetterSourceCullingHandler(AudioSourcePriorityCalculator priorityCalculator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076ED token=0x60076ED RVA=0x22335E0");
    }

    [Token(Token = "0x60076EE")]
    [Address(RVA = "0x2233800", Offset = "0x2232200", VA = "0x182233800", Slot = "4")]
    public Vector3 GetPosition(BetterSource obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076EE token=0x60076EE RVA=0x2233800");
    }

    [Token(Token = "0x60076EF")]
    [Address(RVA = "0x2233840", Offset = "0x2232240", VA = "0x182233840", Slot = "5")]
    public float GetSqrMaxDistance(BetterSource obj, bool wasInRange)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076EF token=0x60076EF RVA=0x2233840");
    }

    [Token(Token = "0x60076F0")]
    [Address(RVA = "0x2233AB0", Offset = "0x22324B0", VA = "0x182233AB0")]
    private void UpdateSourceData(BetterSource source, ref BetterSourceData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076F0 token=0x60076F0 RVA=0x2233AB0");
    }

    [Token(Token = "0x60076F1")]
    [Address(RVA = "0x2233AF0", Offset = "0x22324F0", VA = "0x182233AF0", Slot = "6")]
    public void OnEnterRange(BetterSource obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076F1 token=0x60076F1 RVA=0x2233AF0");
    }

    [Token(Token = "0x60076F2")]
    [Address(RVA = "0x2233C90", Offset = "0x2232690", VA = "0x182233C90", Slot = "7")]
    public void OnExitRange(BetterSource obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076F2 token=0x60076F2 RVA=0x2233C90");
    }

    [Token(Token = "0x60076F3")]
    [Address(RVA = "0x2233DE0", Offset = "0x22327E0", VA = "0x182233DE0", Slot = "8")]
    public void UpdatePriority(BetterSource obj, float sqrDistance, float sqrMaxDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076F3 token=0x60076F3 RVA=0x2233DE0");
    }

    [Token(Token = "0x60076F4")]
    [Address(RVA = "0x2233EF0", Offset = "0x22328F0", VA = "0x182233EF0", Slot = "9")]
    public bool IsValid(BetterSource obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076F4 token=0x60076F4 RVA=0x2233EF0");
    }

    [Token(Token = "0x60076F5")]
    [Address(RVA = "0x2233FD0", Offset = "0x22329D0", VA = "0x182233FD0", Slot = "13")]
    public void OnAfterRegister(BetterSource obj, Transform listenerTransform, bool wasAlreadyRegistered)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076F5 token=0x60076F5 RVA=0x2233FD0");
    }

    [Token(Token = "0x60076F6")]
    [Address(RVA = "0x22342F0", Offset = "0x2232CF0", VA = "0x1822342F0", Slot = "10")]
    public void RegisterInHandler(BetterSource obj, bool restartSource = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076F6 token=0x60076F6 RVA=0x22342F0");
    }

    [Token(Token = "0x60076F7")]
    [Address(RVA = "0x2234320", Offset = "0x2232D20", VA = "0x182234320", Slot = "11")]
    public void RemoveFromHandler(BetterSource obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076F7 token=0x60076F7 RVA=0x2234320");
    }

    [Token(Token = "0x60076F8")]
    [Address(RVA = "0x2234420", Offset = "0x2232E20", VA = "0x182234420")]
    public void RegisterSource(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076F8 token=0x60076F8 RVA=0x2234420");
    }

    [Token(Token = "0x60076F9")]
    [Address(RVA = "0x2234700", Offset = "0x2233100", VA = "0x182234700")]
    public void RemoveSource(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076F9 token=0x60076F9 RVA=0x2234700");
    }

    [Token(Token = "0x60076FA")]
    [Address(RVA = "0x2234770", Offset = "0x2233170", VA = "0x182234770", Slot = "14")]
    public void TickCulled(BetterSource obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076FA token=0x60076FA RVA=0x2234770");
    }

    [Token(Token = "0x60076FB")]
    [Address(RVA = "0x22347B0", Offset = "0x22331B0", VA = "0x1822347B0", Slot = "12")]
    public void ClearCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076FB token=0x60076FB RVA=0x22347B0");
    }
}
