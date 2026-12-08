// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.GlobalFogStructure;

[Token(Token = "0x2000284")]
[CreateAssetMenu(menuName = "RenderStack/Features/Global Fog")]
public class GlobalFogProfile : FeatureProfile<GlobalFog>
{
    [Token(Token = "0x4001110")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x4001111")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4001112")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private bool _isEnabled;

    [Token(Token = "0x4001113")]
    [FieldOffset(Offset = "0x31")]
    [SerializeField]
    [Tooltip("Apply distance-based fog?")]
    private bool _distanceFog;

    [Token(Token = "0x4001114")]
    [FieldOffset(Offset = "0x32")]
    [SerializeField]
    [Tooltip("Distance fog is based on radial distance from camera when checked")]
    private bool _useRadialDistance;

    [Token(Token = "0x4001115")]
    [FieldOffset(Offset = "0x33")]
    [SerializeField]
    [Tooltip("Apply height-based fog?")]
    private bool _heightFog;

    [Token(Token = "0x4001116")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [Tooltip("Fog top Y coordinate")]
    private float _height;

    [Token(Token = "0x4001117")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(0.001f, 10f)]
    private float _heightDensity;

    [Token(Token = "0x4001118")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [Tooltip("Push fog away from the camera by this amount")]
    private float _startDistance;

    [Token(Token = "0x170006B0")]
    public Shader Shader
    {
        [Token(Token = "0x60010ED")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060010ED nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x170006B1")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x60010EE")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060010EE nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x170006B2")]
    public bool IsEnabled
    {
        [Token(Token = "0x60010EF")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        get
        {
            // Reimplemented token=0x060010EF nativeRVA=0x70EAC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._isEnabled;
        }
    }

    [Token(Token = "0x170006B3")]
    public bool DistanceFog
    {
        [Token(Token = "0x60010F0")]
        [Address(RVA = "0xC814D0", Offset = "0xC7FED0", VA = "0x180C814D0")]
        get
        {
            // Reimplemented token=0x060010F0 nativeRVA=0xC814D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._distanceFog;
        }
    }

    [Token(Token = "0x170006B4")]
    public bool UseRadialDistance
    {
        [Token(Token = "0x60010F1")]
        [Address(RVA = "0xD5CA20", Offset = "0xD5B420", VA = "0x180D5CA20")]
        get
        {
            // Reimplemented token=0x060010F1 nativeRVA=0xD5CA20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._useRadialDistance;
        }
    }

    [Token(Token = "0x170006B5")]
    public bool HeightFog
    {
        [Token(Token = "0x60010F2")]
        [Address(RVA = "0x4B5E300", Offset = "0x4B5CD00", VA = "0x184B5E300")]
        get
        {
            // Reimplemented token=0x060010F2 nativeRVA=0x4B5E300.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._heightFog;
        }
    }

    [Token(Token = "0x170006B6")]
    public float Height
    {
        [Token(Token = "0x60010F3")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x060010F3 nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._height;
        }
    }

    [Token(Token = "0x170006B7")]
    public float HeightDensity
    {
        [Token(Token = "0x60010F4")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x060010F4 nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._heightDensity;
        }
    }

    [Token(Token = "0x170006B8")]
    public float StartDistance
    {
        [Token(Token = "0x60010F5")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x060010F5 nativeRVA=0x715F20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._startDistance;
        }
    }

    [Token(Token = "0x60010F6")]
    [Address(RVA = "0x4B5E310", Offset = "0x4B5CD10", VA = "0x184B5E310", Slot = "5")]
    protected override GlobalFog CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010F6 token=0x60010F6 RVA=0x4B5E310");
    }

    [Token(Token = "0x60010F7")]
    [Address(RVA = "0x4B5E3B0", Offset = "0x4B5CDB0", VA = "0x184B5E3B0")]
    public GlobalFogProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010F7 token=0x60010F7 RVA=0x4B5E3B0");
    }
}
