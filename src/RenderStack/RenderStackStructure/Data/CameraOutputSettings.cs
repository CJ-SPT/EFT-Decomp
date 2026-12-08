// REVIEWED RENDERER SUPPORT. Original identities retained; enclosing partial/abstract contracts stay explicit.
// Evidence: evidence/renderstack-camera-renderer-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Data;

[Serializable]
[Token(Token = "0x200039A")]
public class CameraOutputSettings
{
    [Token(Token = "0x400186D")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private float _nearPlane = 0.3f;

    [Token(Token = "0x400186E")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    private float _farPlane = 1000f;

    [Token(Token = "0x400186F")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private float _fov = 90f;

    [Token(Token = "0x4001870")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    private bool _isOrthographic;

    [Token(Token = "0x4001871")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private CameraClearFlags _clearFlags = CameraClearFlags.Skybox;

    [Token(Token = "0x4001872")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private int _depth;

    [Token(Token = "0x170008FB")]
    public float NearPlane
    {
        [Token(Token = "0x6001852")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        get
        {
            // Reimplemented token=0x06001852 nativeRVA=0x7262B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._nearPlane;
        }
    }

    [Token(Token = "0x170008FC")]
    public float FarPlane
    {
        [Token(Token = "0x6001853")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        get
        {
            // Reimplemented token=0x06001853 nativeRVA=0xA52A40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._farPlane;
        }
    }

    [Token(Token = "0x170008FD")]
    public float FOV
    {
        [Token(Token = "0x6001854")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get
        {
            // Reimplemented token=0x06001854 nativeRVA=0x8B9A90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._fov;
        }
    }

    [Token(Token = "0x170008FE")]
    public bool IsOrthographic
    {
        [Token(Token = "0x6001855")]
        [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80")]
        get
        {
            // Reimplemented token=0x06001855 nativeRVA=0x804E80.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._isOrthographic;
        }
    }

    [Token(Token = "0x170008FF")]
    public CameraClearFlags ClearFlags
    {
        [Token(Token = "0x6001856")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x06001856 nativeRVA=0x8093C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._clearFlags;
        }
    }

    [Token(Token = "0x17000900")]
    public int Depth
    {
        [Token(Token = "0x6001857")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        get
        {
            // Reimplemented token=0x06001857 nativeRVA=0x70EAE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._depth;
        }
    }

    [Token(Token = "0x6001858")]
    [Address(RVA = "0x4A75C10", Offset = "0x4A74610", VA = "0x184A75C10")]
    public CameraOutputSettings(Camera camera)
    {
        // Reimplemented token=0x06001858 nativeRVA=0x4A75C10.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        _nearPlane = camera.nearClipPlane;
        _farPlane = camera.farClipPlane;
        _fov = camera.fieldOfView;
        _isOrthographic = camera.orthographic;
        _clearFlags = camera.clearFlags;
        float depth = camera.depth;
        _depth = depth >= -2147483648f && depth < 2147483648f ? (int)depth : int.MinValue;
    }

    [Token(Token = "0x6001859")]
    [Address(RVA = "0x4A75F40", Offset = "0x4A74940", VA = "0x184A75F40")]
    public CameraOutputSettings(CameraOutputSettings other)
    {
        // Reimplemented token=0x06001859 nativeRVA=0x4A75F40.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        _nearPlane = other._nearPlane;
        _farPlane = other._farPlane;
        _fov = other._fov;
        _isOrthographic = other._isOrthographic;
        _clearFlags = other._clearFlags;
        _depth = other._depth;
    }

    [Token(Token = "0x600185A")]
    [Address(RVA = "0x4A75FA0", Offset = "0x4A749A0", VA = "0x184A75FA0")]
    public CameraOutputSettings(float nearPlane, float farPlane, float fov, bool isOrthographic, CameraClearFlags clearFlags, int depth)
    {
        // Reimplemented token=0x0600185A nativeRVA=0x4A75FA0.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
        _isOrthographic = isOrthographic;
        _clearFlags = clearFlags;
        _depth = depth;
        _nearPlane = nearPlane;
        _farPlane = farPlane;
        _fov = fov;
    }
}
