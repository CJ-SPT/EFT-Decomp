// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.EyeBurnStructure;

[Token(Token = "0x2000023")]
public class EyeBurnSpot
{
    [Token(Token = "0x40000A7")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly Vector3 ScreenPosition__BackingField;

    [Token(Token = "0x40000A8")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private readonly Vector3 Scale__BackingField;

    [Token(Token = "0x40000A9")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly Material Material__BackingField;

    [Token(Token = "0x40000AA")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly float Rotation__BackingField;

    [Token(Token = "0x40000AB")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private readonly float StartTime__BackingField;

    [Token(Token = "0x40000AC")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly float MaxTime__BackingField;

    [Token(Token = "0x1700002F")]
    public Vector3 ScreenPosition
    {
        [Token(Token = "0x6000097")]
        [Address(RVA = "0xBDCA10", Offset = "0xBDB410", VA = "0x180BDCA10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000097 token=0x6000097 RVA=0xBDCA10"); }
    }

    [Token(Token = "0x17000030")]
    public Vector3 Scale
    {
        [Token(Token = "0x6000098")]
        [Address(RVA = "0x1228DE0", Offset = "0x12277E0", VA = "0x181228DE0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000098 token=0x6000098 RVA=0x1228DE0"); }
    }

    [Token(Token = "0x17000031")]
    public Material Material
    {
        [Token(Token = "0x6000099")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000099 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Material__BackingField;
        }
    }

    [Token(Token = "0x17000032")]
    public float Rotation
    {
        [Token(Token = "0x600009A")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600009A nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Rotation__BackingField;
        }
    }

    [Token(Token = "0x17000033")]
    public float StartTime
    {
        [Token(Token = "0x600009B")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600009B nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.StartTime__BackingField;
        }
    }

    [Token(Token = "0x17000034")]
    public float MaxTime
    {
        [Token(Token = "0x600009C")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600009C nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.MaxTime__BackingField;
        }
    }

    [Token(Token = "0x600009D")]
    [Address(RVA = "0x49F8910", Offset = "0x49F7310", VA = "0x1849F8910")]
    public EyeBurnSpot(Vector3 screenPosition, Material material, float rotation, Vector3 scale, float startTime, float maxTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009D token=0x600009D RVA=0x49F8910");
    }
}
