// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.DistantShadowsStructure;

[Token(Token = "0x20002A6")]
internal sealed class DistantShadowCache : IDisposable
{
    [Token(Token = "0x20002A7")]
    private enum Rebuild
    {
        [Token(Token = "0x40011CA")]
        None,

        [Token(Token = "0x40011CB")]
        Gradual,

        [Token(Token = "0x40011CC")]
        Instant,
    }

    [Token(Token = "0x40011B7")]
    private const int MapCount = 3;

    [Token(Token = "0x40011B8")]
    private const float TeleportFraction = 0.5f;

    [Token(Token = "0x40011B9")]
    [FieldOffset(Offset = "0x0")]
    private static readonly ProfilerMarker UpdateMarker;

    [Token(Token = "0x40011BA")]
    [FieldOffset(Offset = "0x10")]
    private readonly DistantShadowsProfile _profile;

    [Token(Token = "0x40011BB")]
    [FieldOffset(Offset = "0x18")]
    private readonly DistantShadowMap[] _maps;

    [Token(Token = "0x40011BC")]
    [FieldOffset(Offset = "0x20")]
    private readonly DistantShadowBuilder _builder;

    [Token(Token = "0x40011BD")]
    [FieldOffset(Offset = "0x28")]
    private DistantShadowMap _current;

    [Token(Token = "0x40011BE")]
    [FieldOffset(Offset = "0x30")]
    private DistantShadowMap _previous;

    [Token(Token = "0x40011BF")]
    [FieldOffset(Offset = "0x38")]
    private float _lightOffset;

    [Token(Token = "0x40011C0")]
    [FieldOffset(Offset = "0x3C")]
    private float _depth;

    [Token(Token = "0x40011C1")]
    [FieldOffset(Offset = "0x40")]
    private float _blend;

    [Token(Token = "0x40011C2")]
    [FieldOffset(Offset = "0x44")]
    private float _blendTime;

    [Token(Token = "0x40011C3")]
    [FieldOffset(Offset = "0x48")]
    private float _buildTime;

    [Token(Token = "0x40011C4")]
    [FieldOffset(Offset = "0x50")]
    private double _completeTime;

    [Token(Token = "0x40011C5")]
    [FieldOffset(Offset = "0x58")]
    private double _time;

    [Token(Token = "0x40011C6")]
    [FieldOffset(Offset = "0x60")]
    private bool _invalid;

    [Token(Token = "0x40011C7")]
    [FieldOffset(Offset = "0x61")]
    private bool _instant;

    [Token(Token = "0x40011C8")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly CommandBuffer Commands__BackingField;

    [Token(Token = "0x17000709")]
    public CommandBuffer Commands
    {
        [Token(Token = "0x60011D3")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060011D3 nativeRVA=0x722830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Commands__BackingField;
        }
    }

    [Token(Token = "0x1700070A")]
    public DistantShadowMap Current
    {
        [Token(Token = "0x60011D4")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060011D4 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._current;
        }
    }

    [Token(Token = "0x1700070B")]
    public float Blend
    {
        [Token(Token = "0x60011D5")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x060011D5 nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blend;
        }
    }

    [Token(Token = "0x1700070C")]
    public bool IsBuilding
    {
        [Token(Token = "0x60011D6")]
        [Address(RVA = "0x4B6ADD0", Offset = "0x4B697D0", VA = "0x184B6ADD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011D6 token=0x60011D6 RVA=0x4B6ADD0"); }
    }

    [Token(Token = "0x1700070D")]
    public float BuildProgress
    {
        [Token(Token = "0x60011D7")]
        [Address(RVA = "0x4B6ADF0", Offset = "0x4B697F0", VA = "0x184B6ADF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011D7 token=0x60011D7 RVA=0x4B6ADF0"); }
    }

    [Token(Token = "0x1700070E")]
    public float BuildTime
    {
        [Token(Token = "0x60011D8")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get
        {
            // Reimplemented token=0x060011D8 nativeRVA=0xCCD1F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._buildTime;
        }
    }

    [Token(Token = "0x1700070F")]
    private bool CanPromote
    {
        [Token(Token = "0x60011D9")]
        [Address(RVA = "0x4B6AE50", Offset = "0x4B69850", VA = "0x184B6AE50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011D9 token=0x60011D9 RVA=0x4B6AE50"); }
    }

    [Token(Token = "0x17000710")]
    private bool IsRecording
    {
        [Token(Token = "0x60011DA")]
        [Address(RVA = "0x4B6AEB0", Offset = "0x4B698B0", VA = "0x184B6AEB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011DA token=0x60011DA RVA=0x4B6AEB0"); }
    }

    [Token(Token = "0x60011DB")]
    [Address(RVA = "0x4B6AEF0", Offset = "0x4B698F0", VA = "0x184B6AEF0")]
    public DistantShadowCache(DistantShadowsProfile profile, float lightOffset, float depth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011DB token=0x60011DB RVA=0x4B6AEF0");
    }

    [Token(Token = "0x60011DC")]
    [Address(RVA = "0x4B6B250", Offset = "0x4B69C50", VA = "0x184B6B250", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011DC token=0x60011DC RVA=0x4B6B250");
    }

    [Token(Token = "0x60011DD")]
    [Address(RVA = "0x4B6B3C0", Offset = "0x4B69DC0", VA = "0x184B6B3C0")]
    public void SetVolume(float lightOffset, float depth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011DD token=0x60011DD RVA=0x4B6B3C0");
    }

    [Token(Token = "0x60011DE")]
    [Address(RVA = "0x4B6B3E0", Offset = "0x4B69DE0", VA = "0x184B6B3E0")]
    public void Invalidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011DE token=0x60011DE RVA=0x4B6B3E0");
    }

    [Token(Token = "0x60011DF")]
    [Address(RVA = "0x4B6B470", Offset = "0x4B69E70", VA = "0x184B6B470")]
    public void Update(
        Camera camera,
        DistantShadowSun sun,
        DistantShadowCaster[] casters,
        IReadOnlyList<IDistantShadowCasters> sources,
        double time
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011DF token=0x60011DF RVA=0x4B6B470");
    }

    [Token(Token = "0x60011E0")]
    [Address(RVA = "0x4B6BDD0", Offset = "0x4B6A7D0", VA = "0x184B6BDD0")]
    public void Publish(int cascadeCount, float farVegetationLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E0 token=0x60011E0 RVA=0x4B6BDD0");
    }

    [Token(Token = "0x60011E1")]
    [Address(RVA = "0x4B6C600", Offset = "0x4B6B000", VA = "0x184B6C600")]
    private DistantShadowProjection CreateRequest(Vector3 origin, DistantShadowSun sun)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E1 token=0x60011E1 RVA=0x4B6C600");
    }

    [Token(Token = "0x60011E2")]
    [Address(RVA = "0x4B6C800", Offset = "0x4B6B200", VA = "0x184B6C800")]
    private Rebuild SelectRebuild(in DistantShadowProjection request, Vector3 sunDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E2 token=0x60011E2 RVA=0x4B6C800");
    }

    [Token(Token = "0x60011E3")]
    [Address(RVA = "0x4B6CC30", Offset = "0x4B6B630", VA = "0x184B6CC30")]
    private void Begin(
        in DistantShadowProjection request,
        DistantShadowCaster[] casters,
        IReadOnlyList<IDistantShadowCasters> sources,
        double time,
        bool instant
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E3 token=0x60011E3 RVA=0x4B6CC30");
    }

    [Token(Token = "0x60011E4")]
    [Address(RVA = "0x4B6CE60", Offset = "0x4B6B860", VA = "0x184B6CE60")]
    private void Record(double time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E4 token=0x60011E4 RVA=0x4B6CE60");
    }

    [Token(Token = "0x60011E5")]
    [Address(RVA = "0x4B6CEE0", Offset = "0x4B6B8E0", VA = "0x184B6CEE0")]
    private void Promote()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E5 token=0x60011E5 RVA=0x4B6CEE0");
    }

    [Token(Token = "0x60011E6")]
    [Address(RVA = "0x4B6D030", Offset = "0x4B6BA30", VA = "0x184B6D030")]
    private void AdvanceBlend(double time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E6 token=0x60011E6 RVA=0x4B6D030");
    }

    [Token(Token = "0x60011E7")]
    [Address(RVA = "0x4B6D0F0", Offset = "0x4B6BAF0", VA = "0x184B6D0F0")]
    private DistantShadowMap FindFreeMap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E7 token=0x60011E7 RVA=0x4B6D0F0");
    }

    [Token(Token = "0x60011E8")]
    [Address(RVA = "0x4B6D1A0", Offset = "0x4B6BBA0", VA = "0x184B6D1A0")]
    private bool IsJump(in DistantShadowProjection latest, Vector3 origin, Vector3 sunDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E8 token=0x60011E8 RVA=0x4B6D1A0");
    }

    [Token(Token = "0x60011E9")]
    [Address(RVA = "0x4B6D2D0", Offset = "0x4B6BCD0", VA = "0x184B6D2D0")]
    private bool IsStale(DistantShadowMap map, in DistantShadowProjection request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011E9 token=0x60011E9 RVA=0x4B6D2D0");
    }

    [Token(Token = "0x60011EA")]
    [Address(RVA = "0x4B6D530", Offset = "0x4B6BF30", VA = "0x184B6D530")]
    private static DistantShadowMap[] CreateMaps(int resolution)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011EA token=0x60011EA RVA=0x4B6D530");
    }

    [Token(Token = "0x60011EB")]
    [Address(RVA = "0xA7F470", Offset = "0xA7DE70", VA = "0x180A7F470")]
    private static float Square(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011EB token=0x60011EB RVA=0xA7F470");
    }

    [Token(Token = "0x60011EC")]
    [Address(RVA = "0x4B6D740", Offset = "0x4B6C140", VA = "0x184B6D740")]
    static DistantShadowCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011EC token=0x60011EC RVA=0x4B6D740");
    }
}
