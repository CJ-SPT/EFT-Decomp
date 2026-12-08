// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003C9")]
public sealed class CameraConstantBuffer
{
    [Token(Token = "0x40018E8")]
    [FieldOffset(Offset = "0x10")]
    private readonly ConstantBuffer<CameraConstant> _buffer;

    [Token(Token = "0x40018E9")]
    [FieldOffset(Offset = "0x18")]
    private readonly Plane[] _planes;

    [Token(Token = "0x40018EA")]
    [FieldOffset(Offset = "0x20")]
    private Matrix4x4 _previous;

    [Token(Token = "0x40018EB")]
    [FieldOffset(Offset = "0x60")]
    private Vector2Int _inputSize;

    [Token(Token = "0x40018EC")]
    [FieldOffset(Offset = "0x68")]
    private int _frame;

    [Token(Token = "0x40018ED")]
    [FieldOffset(Offset = "0x6C")]
    [CompilerGenerated]
    private Vector3 Position__BackingField;

    [Token(Token = "0x17000938")]
    public IBindGraphicsBuffer Buffer
    {
        [Token(Token = "0x600197A")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600197A token=0x600197A RVA=0x747140"); }
    }

    [Token(Token = "0x17000939")]
    public Plane[] Planes
    {
        [Token(Token = "0x600197B")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600197B nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._planes;
        }
    }

    [Token(Token = "0x1700093A")]
    public Vector3 Position
    {
        [Token(Token = "0x600197C")]
        [Address(RVA = "0x12EF890", Offset = "0x12EE290", VA = "0x1812EF890")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600197C token=0x600197C RVA=0x12EF890"); }
        [Token(Token = "0x600197D")]
        [Address(RVA = "0x1B8CF80", Offset = "0x1B8B980", VA = "0x181B8CF80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600197D token=0x600197D RVA=0x1B8CF80"); }
    }

    [Token(Token = "0x6001979")]
    [Address(RVA = "0x4A83AD0", Offset = "0x4A824D0", VA = "0x184A83AD0")]
    internal CameraConstantBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001979 token=0x6001979 RVA=0x4A83AD0");
    }

    [Token(Token = "0x600197E")]
    [Address(RVA = "0x4A83CF0", Offset = "0x4A826F0", VA = "0x184A83CF0")]
    internal void Update(Camera camera, Vector2Int inputSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600197E token=0x600197E RVA=0x4A83CF0");
    }

    [Token(Token = "0x600197F")]
    [Address(RVA = "0x4A83FF0", Offset = "0x4A829F0", VA = "0x184A83FF0")]
    internal void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600197F token=0x600197F RVA=0x4A83FF0");
    }

    [Token(Token = "0x6001980")]
    [Address(RVA = "0x4A840C0", Offset = "0x4A82AC0", VA = "0x184A840C0")]
    private bool HasHistory(Vector2Int inputSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001980 token=0x6001980 RVA=0x4A840C0");
    }
}
