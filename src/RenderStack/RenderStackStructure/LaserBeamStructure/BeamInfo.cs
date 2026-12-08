// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.LaserBeamStructure;

[Token(Token = "0x20001BE")]
public class BeamInfo
{
    [Token(Token = "0x4000D6B")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int DistanceId;

    [Token(Token = "0x4000D6C")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int IntensityId;

    [Token(Token = "0x4000D6D")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int SizeId;

    [Token(Token = "0x4000D6E")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int MaxDistIdId;

    [Token(Token = "0x4000D6F")]
    [FieldOffset(Offset = "0x10")]
    private float _maxDistance;

    [Token(Token = "0x4000D70")]
    [FieldOffset(Offset = "0x14")]
    private float _distance;

    [Token(Token = "0x4000D71")]
    [FieldOffset(Offset = "0x18")]
    private float _intensity;

    [Token(Token = "0x4000D72")]
    [FieldOffset(Offset = "0x1C")]
    private float _pointSize;

    [Token(Token = "0x4000D73")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly MaterialPropertyBlock BeamBlock__BackingField;

    [Token(Token = "0x4000D74")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly MaterialPropertyBlock PointBlock__BackingField;

    [Token(Token = "0x4000D75")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Mesh BeamMesh__BackingField;

    [Token(Token = "0x4000D76")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Matrix4x4 BeamTransform__BackingField;

    [Token(Token = "0x4000D77")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Matrix4x4 PointTransform__BackingField;

    [Token(Token = "0x4000D78")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private Material BeamMaterial__BackingField;

    [Token(Token = "0x4000D79")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private Material PointMaterial__BackingField;

    [Token(Token = "0x4000D7A")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private float BeamSize__BackingField;

    [Token(Token = "0x4000D7B")]
    [FieldOffset(Offset = "0xCC")]
    [CompilerGenerated]
    private bool DrawPoint__BackingField;

    [Token(Token = "0x17000543")]
    internal MaterialPropertyBlock BeamBlock
    {
        [Token(Token = "0x6000C76")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C76 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.BeamBlock__BackingField;
        }
    }

    [Token(Token = "0x17000544")]
    internal MaterialPropertyBlock PointBlock
    {
        [Token(Token = "0x6000C77")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C77 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.PointBlock__BackingField;
        }
    }

    [Token(Token = "0x17000545")]
    internal Mesh BeamMesh
    {
        [Token(Token = "0x6000C78")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C78 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.BeamMesh__BackingField;
        }
        [Token(Token = "0x6000C79")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C79 token=0x6000C79 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17000546")]
    public Matrix4x4 BeamTransform
    {
        [Token(Token = "0x6000C7A")]
        [Address(RVA = "0x4A9EE00", Offset = "0x4A9D800", VA = "0x184A9EE00")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C7A token=0x6000C7A RVA=0x4A9EE00"); }
        [Token(Token = "0x6000C7B")]
        [Address(RVA = "0x4B1FBE0", Offset = "0x4B1E5E0", VA = "0x184B1FBE0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C7B token=0x6000C7B RVA=0x4B1FBE0"); }
    }

    [Token(Token = "0x17000547")]
    public Matrix4x4 PointTransform
    {
        [Token(Token = "0x6000C7C")]
        [Address(RVA = "0x4B1FC00", Offset = "0x4B1E600", VA = "0x184B1FC00")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C7C token=0x6000C7C RVA=0x4B1FC00"); }
        [Token(Token = "0x6000C7D")]
        [Address(RVA = "0x4B1FC30", Offset = "0x4B1E630", VA = "0x184B1FC30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C7D token=0x6000C7D RVA=0x4B1FC30"); }
    }

    [Token(Token = "0x17000548")]
    public Material BeamMaterial
    {
        [Token(Token = "0x6000C7E")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C7E nativeRVA=0x722C30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.BeamMaterial__BackingField;
        }
        [Token(Token = "0x6000C7F")]
        [Address(RVA = "0x722C40", Offset = "0x721640", VA = "0x180722C40")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C7F token=0x6000C7F RVA=0x722C40"); }
    }

    [Token(Token = "0x17000549")]
    public Material PointMaterial
    {
        [Token(Token = "0x6000C80")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C80 nativeRVA=0x722CA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.PointMaterial__BackingField;
        }
        [Token(Token = "0x6000C81")]
        [Address(RVA = "0x722CB0", Offset = "0x7216B0", VA = "0x180722CB0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C81 token=0x6000C81 RVA=0x722CB0"); }
    }

    [Token(Token = "0x1700054A")]
    public float BeamSize
    {
        [Token(Token = "0x6000C82")]
        [Address(RVA = "0x12DDB50", Offset = "0x12DC550", VA = "0x1812DDB50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C82 nativeRVA=0x12DDB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.BeamSize__BackingField;
        }
        [Token(Token = "0x6000C83")]
        [Address(RVA = "0x1B9A4B0", Offset = "0x1B98EB0", VA = "0x181B9A4B0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000C83 nativeRVA=0x1B9A4B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.BeamSize__BackingField = value;
        }
    }

    [Token(Token = "0x1700054B")]
    public float MaxDistance
    {
        [Token(Token = "0x6000C84")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        get
        {
            // Reimplemented token=0x06000C84 nativeRVA=0x7262B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maxDistance;
        }
        [Token(Token = "0x6000C85")]
        [Address(RVA = "0x4B1FC60", Offset = "0x4B1E660", VA = "0x184B1FC60")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C85 token=0x6000C85 RVA=0x4B1FC60"); }
    }

    [Token(Token = "0x1700054C")]
    public float Distance
    {
        [Token(Token = "0x6000C86")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        get
        {
            // Reimplemented token=0x06000C86 nativeRVA=0xA52A40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._distance;
        }
        [Token(Token = "0x6000C87")]
        [Address(RVA = "0x4B1FDD0", Offset = "0x4B1E7D0", VA = "0x184B1FDD0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C87 token=0x6000C87 RVA=0x4B1FDD0"); }
    }

    [Token(Token = "0x1700054D")]
    public float Intensity
    {
        [Token(Token = "0x6000C88")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get
        {
            // Reimplemented token=0x06000C88 nativeRVA=0x8B9A90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._intensity;
        }
        [Token(Token = "0x6000C89")]
        [Address(RVA = "0x4B1FEB0", Offset = "0x4B1E8B0", VA = "0x184B1FEB0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C89 token=0x6000C89 RVA=0x4B1FEB0"); }
    }

    [Token(Token = "0x1700054E")]
    public float PointSize
    {
        [Token(Token = "0x6000C8A")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10")]
        get
        {
            // Reimplemented token=0x06000C8A nativeRVA=0x8ADD10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._pointSize;
        }
        [Token(Token = "0x6000C8B")]
        [Address(RVA = "0x4B20020", Offset = "0x4B1EA20", VA = "0x184B20020")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C8B token=0x6000C8B RVA=0x4B20020"); }
    }

    [Token(Token = "0x1700054F")]
    public bool DrawPoint
    {
        [Token(Token = "0x6000C8C")]
        [Address(RVA = "0x17E0D40", Offset = "0x17DF740", VA = "0x1817E0D40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000C8C nativeRVA=0x17E0D40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.DrawPoint__BackingField;
        }
        [Token(Token = "0x6000C8D")]
        [Address(RVA = "0x17E0D50", Offset = "0x17DF750", VA = "0x1817E0D50")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000C8D nativeRVA=0x17E0D50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.DrawPoint__BackingField = value;
        }
    }

    [Token(Token = "0x6000C8E")]
    [Address(RVA = "0x4B20100", Offset = "0x4B1EB00", VA = "0x184B20100")]
    public BeamInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C8E token=0x6000C8E RVA=0x4B20100");
    }

    [Token(Token = "0x6000C8F")]
    [Address(RVA = "0x4B202A0", Offset = "0x4B1ECA0", VA = "0x184B202A0")]
    static BeamInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C8F token=0x6000C8F RVA=0x4B202A0");
    }
}
