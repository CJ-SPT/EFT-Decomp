// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x200115E")]
public abstract class SoundObstructionCalculator : AbstractSpatialAudioCalculator
{
    [Token(Token = "0x200115F")]
    protected readonly struct SoundRay
    {
        [Token(Token = "0x4006A7A")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private readonly Vector3 StartPoint__BackingField;

        [Token(Token = "0x4006A7B")]
        [FieldOffset(Offset = "0xC")]
        [CompilerGenerated]
        private readonly Vector3 EndPoint__BackingField;

        [Token(Token = "0x4006A7C")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private readonly float Distance__BackingField;

        [Token(Token = "0x1700115D")]
        public Vector3 StartPoint
        {
            [Token(Token = "0x600729F")]
            [Address(RVA = "0xBE4030", Offset = "0xBE2A30", VA = "0x180BE4030")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600729F token=0x600729F RVA=0xBE4030"); }
        }

        [Token(Token = "0x1700115E")]
        public Vector3 EndPoint
        {
            [Token(Token = "0x60072A0")]
            [Address(RVA = "0xE91BF0", Offset = "0xE905F0", VA = "0x180E91BF0")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072A0 token=0x60072A0 RVA=0xE91BF0"); }
        }

        [Token(Token = "0x1700115F")]
        public float Distance
        {
            [Token(Token = "0x60072A1")]
            [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072A1 token=0x60072A1 RVA=0x8B9A90"); }
        }

        [Token(Token = "0x600729E")]
        [Address(RVA = "0x21E8080", Offset = "0x21E6A80", VA = "0x1821E8080")]
        public SoundRay(Vector3 startPoint, Vector3 endPoint)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600729E token=0x600729E RVA=0x21E8080");
        }
    }

    [Token(Token = "0x4006A77")]
    protected const int MAX_RAYS_COUNT = 11;

    [Token(Token = "0x4006A78")]
    protected const int MAX_HITS_COUNT = 5;

    [Token(Token = "0x4006A79")]
    [FieldOffset(Offset = "0x20")]
    protected readonly HashSet<DebugSoundOcclusionLine> DebugRaysInfo;

    [Token(Token = "0x1700115C")]
    protected static int OcclusionMask
    {
        [Token(Token = "0x600729B")]
        [Address(RVA = "0x21E7F40", Offset = "0x21E6940", VA = "0x1821E7F40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600729B token=0x600729B RVA=0x21E7F40"); }
    }

    [Token(Token = "0x600729A")]
    [Address(RVA = "0x21E7E20", Offset = "0x21E6820", VA = "0x1821E7E20")]
    protected SoundObstructionCalculator(SpatialAudioSystem audioSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600729A token=0x600729A RVA=0x21E7E20");
    }

    [Token(Token = "0x600729C")]
    [Address(RVA = "0x21E7F50", Offset = "0x21E6950", VA = "0x1821E7F50")]
    protected static Vector3 CalculatePoint(Vector3 soundPos, Vector3 listenerPos, float offset, bool positive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600729C token=0x600729C RVA=0x21E7F50");
    }

    [Token(Token = "0x600729D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected void DrawDebugRays(float duration = 0.5f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600729D token=0x600729D RVA=0x6C2000");
    }
}
