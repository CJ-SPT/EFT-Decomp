// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.LaserBeamStructure;

[Token(Token = "0x20001C0")]
public class LaserBeam : ILaserBeam, IFeature
{
    [Token(Token = "0x4000D7C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int ColorId;

    [Token(Token = "0x4000D7D")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int FactorId;

    [Token(Token = "0x4000D7E")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly LaserBeamProfile Profile__BackingField;

    [Token(Token = "0x4000D7F")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly Mesh PointMesh__BackingField;

    [Token(Token = "0x4000D80")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly Mesh BeamMesh__BackingField;

    [Token(Token = "0x4000D81")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly HashSet<BeamInfo> Beams__BackingField;

    [Token(Token = "0x4000D82")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<float, Mesh> _beamMeshes;

    [Token(Token = "0x4000D83")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly Color BeamColor__BackingField;

    [Token(Token = "0x4000D84")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private readonly float LightFactor__BackingField;

    [Token(Token = "0x17000552")]
    public LaserBeamProfile Profile
    {
        [Token(Token = "0x6000C94")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C94 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x17000553")]
    public Mesh PointMesh
    {
        [Token(Token = "0x6000C95")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C95 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.PointMesh__BackingField;
        }
    }

    [Token(Token = "0x17000554")]
    public Mesh BeamMesh
    {
        [Token(Token = "0x6000C96")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C96 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.BeamMesh__BackingField;
        }
    }

    [Token(Token = "0x17000555")]
    public HashSet<BeamInfo> Beams
    {
        [Token(Token = "0x6000C97")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C97 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Beams__BackingField;
        }
    }

    [Token(Token = "0x17000556")]
    public Color BeamColor
    {
        [Token(Token = "0x6000C98")]
        [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C98 token=0x6000C98 RVA=0xF21D40"); }
    }

    [Token(Token = "0x17000557")]
    public float LightFactor
    {
        [Token(Token = "0x6000C99")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C99 nativeRVA=0xCCD1F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.LightFactor__BackingField;
        }
    }

    [Token(Token = "0x6000C9A")]
    [Address(RVA = "0x4B20390", Offset = "0x4B1ED90", VA = "0x184B20390")]
    public LaserBeam(LaserBeamProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C9A token=0x6000C9A RVA=0x4B20390");
    }

    [Token(Token = "0x6000C9B")]
    [Address(RVA = "0x4B20900", Offset = "0x4B1F300", VA = "0x184B20900", Slot = "12")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C9B token=0x6000C9B RVA=0x4B20900");
    }

    [Token(Token = "0x6000C9C")]
    [Address(RVA = "0x4B20C00", Offset = "0x4B1F600", VA = "0x184B20C00", Slot = "8")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C9C token=0x6000C9C RVA=0x4B20C00");
    }

    [Token(Token = "0x6000C9D")]
    [Address(RVA = "0x4B20C70", Offset = "0x4B1F670", VA = "0x184B20C70", Slot = "6")]
    public void Add(BeamInfo beamInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C9D token=0x6000C9D RVA=0x4B20C70");
    }

    [Token(Token = "0x6000C9E")]
    [Address(RVA = "0x4B20D60", Offset = "0x4B1F760", VA = "0x184B20D60", Slot = "7")]
    public void Remove(BeamInfo beamInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C9E token=0x6000C9E RVA=0x4B20D60");
    }

    [Token(Token = "0x6000C9F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C9F token=0x6000C9F RVA=0x6C2000");
    }

    [Token(Token = "0x6000CA0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CA0 token=0x6000CA0 RVA=0x6C2000");
    }

    [Token(Token = "0x6000CA1")]
    [Address(RVA = "0x4B20DC0", Offset = "0x4B1F7C0", VA = "0x184B20DC0")]
    private Mesh GetOrCreateBeamMesh(float beamSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CA1 token=0x6000CA1 RVA=0x4B20DC0");
    }

    [Token(Token = "0x6000CA2")]
    [Address(RVA = "0x4B212C0", Offset = "0x4B1FCC0", VA = "0x184B212C0")]
    static LaserBeam()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CA2 token=0x6000CA2 RVA=0x4B212C0");
    }
}
