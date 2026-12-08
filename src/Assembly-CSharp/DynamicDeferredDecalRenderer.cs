// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D40")]
public class DynamicDeferredDecalRenderer : MonoBehaviour
{
    [Token(Token = "0x4004EBF")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Material DecalMaterial__BackingField;

    [Token(Token = "0x4004EC0")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Transform TransformHelper__BackingField;

    [Token(Token = "0x4004EC1")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private GameObject GameObjectHelper__BackingField;

    [Token(Token = "0x4004EC2")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private int CullingGroupSphereIndex__BackingField;

    [Token(Token = "0x4004EC3")]
    [FieldOffset(Offset = "0x40")]
    private Action<BallisticCollider> _onColliderDestroy;

    [Token(Token = "0x4004EC4")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _uvStartEnd;

    [Token(Token = "0x17000D9C")]
    public Material DecalMaterial
    {
        [Token(Token = "0x6005A8A")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005A8A nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DecalMaterial__BackingField;
        }
        [Token(Token = "0x6005A8B")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A8B token=0x6005A8B RVA=0x710A20"); }
    }

    [Token(Token = "0x17000D9D")]
    public Matrix4x4 ModelMatrix
    {
        [Token(Token = "0x6005A8C")]
        [Address(RVA = "0x1F5CF00", Offset = "0x1F5B900", VA = "0x181F5CF00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A8C token=0x6005A8C RVA=0x1F5CF00"); }
    }

    [Token(Token = "0x17000D9E")]
    public Vector3 Position
    {
        [Token(Token = "0x6005A8D")]
        [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A8D token=0x6005A8D RVA=0x11FD4B0"); }
    }

    [Token(Token = "0x17000D9F")]
    public Transform TransformHelper
    {
        [Token(Token = "0x6005A8E")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005A8E nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TransformHelper__BackingField;
        }
        [Token(Token = "0x6005A8F")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A8F token=0x6005A8F RVA=0x7246B0"); }
    }

    [Token(Token = "0x17000DA0")]
    public GameObject GameObjectHelper
    {
        [Token(Token = "0x6005A90")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005A90 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameObjectHelper__BackingField;
        }
        [Token(Token = "0x6005A91")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A91 token=0x6005A91 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17000DA1")]
    public int CullingGroupSphereIndex
    {
        [Token(Token = "0x6005A92")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005A92 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CullingGroupSphereIndex__BackingField;
        }
        [Token(Token = "0x6005A93")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06005A93 nativeRVA=0x7C4DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CullingGroupSphereIndex__BackingField = value;
        }
    }

    [Token(Token = "0x6005A94")]
    [Address(RVA = "0x1F5D000", Offset = "0x1F5BA00", VA = "0x181F5D000")]
    public void Init(Material mat, Mesh mesh, Vector3 projectionDirection, Vector4 uvStartEnd, bool tiled, int cullingGroupIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A94 token=0x6005A94 RVA=0x1F5D000");
    }

    [Token(Token = "0x6005A95")]
    [Address(RVA = "0x1F5D140", Offset = "0x1F5BB40", VA = "0x181F5D140")]
    public bool ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A95 token=0x6005A95 RVA=0x1F5D140");
    }

    [Token(Token = "0x6005A96")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public DynamicDeferredDecalRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A96 token=0x6005A96 RVA=0x6C3700");
    }

    [Token(Token = "0x6005A97")]
    [Address(RVA = "0x1F5D500", Offset = "0x1F5BF00", VA = "0x181F5D500")]
    static DynamicDeferredDecalRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A97 token=0x6005A97 RVA=0x1F5D500");
    }
}
