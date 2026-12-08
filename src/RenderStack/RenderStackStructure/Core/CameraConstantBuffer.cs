// RECONSTRUCTED GAME SOURCE. Original declarations and native-backed camera resource methods.
// Evidence: evidence/renderstack-camera-resources-recovery.json.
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
        get
        {
            // Reimplemented token=0x0600197A nativeRVA=0x747140.
            // Evidence: evidence/renderstack-camera-resources-recovery.json.
            return _buffer;
        }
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
        get
        {
            // Reimplemented token=0x0600197C nativeRVA=0x12EF890.
            // Evidence: evidence/renderstack-camera-resources-recovery.json.
            return Position__BackingField;
        }
        [Token(Token = "0x600197D")]
        [Address(RVA = "0x1B8CF80", Offset = "0x1B8B980", VA = "0x181B8CF80")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600197D nativeRVA=0x1B8CF80.
            // Evidence: evidence/renderstack-camera-resources-recovery.json.
            Position__BackingField = value;
        }
    }

    [Token(Token = "0x6001979")]
    [Address(RVA = "0x4A83AD0", Offset = "0x4A824D0", VA = "0x184A83AD0")]
    internal CameraConstantBuffer()
    {
        // Reimplemented token=0x06001979 nativeRVA=0x4A83AD0.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        _buffer = new ConstantBuffer<CameraConstant>(default, CameraConstant.Name);
        _planes = new Plane[6];
        _frame = -1;
    }

    [Token(Token = "0x600197E")]
    [Address(RVA = "0x4A83CF0", Offset = "0x4A826F0", VA = "0x184A83CF0")]
    internal void Update(Camera camera, Vector2Int inputSize)
    {
        // Reimplemented token=0x0600197E nativeRVA=0x4A83CF0.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        CameraConstant.CalculateFrustumPlanes(camera, _planes);
        CameraConstant data = CameraConstant.Create(camera, inputSize, _planes);
        if (HasHistory(inputSize))
        {
            data.PreviousNonJitteredViewProjection = _previous;
        }
        _previous = data.NonJitteredViewProjection;
        _inputSize = inputSize;
        _frame = Time.frameCount;
        Position = data.Position;
        _buffer.Data = data;
    }

    [Token(Token = "0x600197F")]
    [Address(RVA = "0x4A83FF0", Offset = "0x4A829F0", VA = "0x184A83FF0")]
    internal void Dispose()
    {
        // Reimplemented token=0x0600197F nativeRVA=0x4A83FF0.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        _buffer.Dispose();
    }

    [Token(Token = "0x6001980")]
    [Address(RVA = "0x4A840C0", Offset = "0x4A82AC0", VA = "0x184A840C0")]
    private bool HasHistory(Vector2Int inputSize)
    {
        // Reimplemented token=0x06001980 nativeRVA=0x4A840C0.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        return _frame >= 0 && unchecked(Time.frameCount - _frame) <= 1 && inputSize == _inputSize;
    }
}
