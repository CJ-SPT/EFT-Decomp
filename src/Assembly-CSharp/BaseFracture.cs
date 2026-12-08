// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E69")]
public abstract class BaseFracture : MonoBehaviour
{
    [Token(Token = "0x4005913")]
    [FieldOffset(Offset = "0x0")]
    protected static readonly Vector4[] InitPlanes;

    [Token(Token = "0x4005914")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private bool _immediate;

    [Token(Token = "0x4005915")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    protected RangedInt Shards;

    [Token(Token = "0x4005916")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    protected int ShardsPerFrame;

    [Token(Token = "0x4005917")]
    [FieldOffset(Offset = "0x38")]
    protected List<Shard> FinishedShards;

    [Token(Token = "0x4005918")]
    [FieldOffset(Offset = "0x40")]
    protected Vector3 MaxBounds;

    [Token(Token = "0x4005919")]
    [FieldOffset(Offset = "0x4C")]
    protected Vector3 MinBounds;

    [Token(Token = "0x400591A")]
    [FieldOffset(Offset = "0x58")]
    protected Vector3[] NewVertices;

    [Token(Token = "0x400591B")]
    [FieldOffset(Offset = "0x60")]
    protected Vector2[] NewUVs;

    [Token(Token = "0x400591C")]
    [FieldOffset(Offset = "0x68")]
    protected int[] NewTriangles;

    [Token(Token = "0x400591D")]
    [FieldOffset(Offset = "0x70")]
    protected List<Vector3> Vertices;

    [Token(Token = "0x400591E")]
    [FieldOffset(Offset = "0x78")]
    protected List<int> PlaneIndices;

    [Token(Token = "0x400591F")]
    [FieldOffset(Offset = "0x80")]
    protected readonly List<Vector4> Planes;

    [Token(Token = "0x4005920")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private bool Complete__BackingField;

    [Token(Token = "0x17000F11")]
    private bool Complete
    {
        [Token(Token = "0x600620A")]
        [Address(RVA = "0x742320", Offset = "0x740D20", VA = "0x180742320")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600620A nativeRVA=0x742320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Complete__BackingField;
        }
        [Token(Token = "0x600620B")]
        [Address(RVA = "0x742330", Offset = "0x740D30", VA = "0x180742330")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600620B nativeRVA=0x742330.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Complete__BackingField = value;
        }
    }

    [Token(Token = "0x17000F12")]
    internal List<Shard> FinalShards
    {
        [Token(Token = "0x600620C")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x0600620C nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FinishedShards;
        }
    }

    [Token(Token = "0x600620D")]
    protected abstract IEnumerator SpreadFracture(Vector3[] points);

    [Token(Token = "0x600620E")]
    protected abstract void ImmediateFracture(Vector3[] points);

    [Token(Token = "0x600620F")]
    [Address(RVA = "0x204C640", Offset = "0x204B040", VA = "0x18204C640")]
    protected void BeginFracture(Vector3 point, float size = 0.5f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600620F token=0x600620F RVA=0x204C640");
    }

    [Token(Token = "0x6006210")]
    [Address(RVA = "0x204C9F0", Offset = "0x204B3F0", VA = "0x18204C9F0")]
    public void Destroy(Vector3 point, float force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006210 token=0x6006210 RVA=0x204C9F0");
    }

    [Token(Token = "0x6006211")]
    [Address(RVA = "0x204CA20", Offset = "0x204B420", VA = "0x18204CA20")]
    protected void InitializeDestruction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006211 token=0x6006211 RVA=0x204CA20");
    }

    [Token(Token = "0x6006212")]
    [Address(RVA = "0x204CC70", Offset = "0x204B670", VA = "0x18204CC70")]
    protected void FinalizeDestruction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006212 token=0x6006212 RVA=0x204CC70");
    }

    [Token(Token = "0x6006213")]
    [Address(RVA = "0x204CFC0", Offset = "0x204B9C0", VA = "0x18204CFC0")]
    protected void GetVerticesInPlane()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006213 token=0x6006213 RVA=0x204CFC0");
    }

    [Token(Token = "0x6006214")]
    [Address(RVA = "0x204D8B0", Offset = "0x204C2B0", VA = "0x18204D8B0")]
    protected void CreateShardMesh(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006214 token=0x6006214 RVA=0x204D8B0");
    }

    [Token(Token = "0x6006215")]
    [Address(RVA = "0x204DEB0", Offset = "0x204C8B0", VA = "0x18204DEB0")]
    protected BaseFracture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006215 token=0x6006215 RVA=0x204DEB0");
    }

    [Token(Token = "0x6006216")]
    [Address(RVA = "0x204E170", Offset = "0x204CB70", VA = "0x18204E170")]
    static BaseFracture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006216 token=0x6006216 RVA=0x204E170");
    }
}
