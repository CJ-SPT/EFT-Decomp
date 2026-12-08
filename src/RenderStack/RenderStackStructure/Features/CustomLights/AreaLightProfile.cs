// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.Features.CustomLights;

[Token(Token = "0x2000332")]
[CreateAssetMenu(menuName = "RenderStack/Features/Area Lights")]
public sealed class AreaLightProfile : FeatureProfile<AreaLightFeature>
{
    [Token(Token = "0x4001581")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x4001582")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4001583")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Mesh _mesh;

    [Token(Token = "0x4001584")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private RenderStackStructure.Data.CameraType _opticCameraType;

    [Token(Token = "0x4001585")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private bool _enabledInstancing;

    [Token(Token = "0x17000805")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x6001573")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06001573 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x17000806")]
    public Shader Shader
    {
        [Token(Token = "0x6001574")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06001574 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000807")]
    public Mesh Mesh
    {
        [Token(Token = "0x6001575")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06001575 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._mesh;
        }
    }

    [Token(Token = "0x17000808")]
    public RenderStackStructure.Data.CameraType OpticCameraType
    {
        [Token(Token = "0x6001576")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06001576 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._opticCameraType;
        }
    }

    [Token(Token = "0x17000809")]
    public bool EnabledInstancing
    {
        [Token(Token = "0x6001577")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        get
        {
            // Reimplemented token=0x06001577 nativeRVA=0x756830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabledInstancing;
        }
    }

    [Token(Token = "0x6001578")]
    [Address(RVA = "0x4A3E660", Offset = "0x4A3D060", VA = "0x184A3E660", Slot = "5")]
    protected override AreaLightFeature CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001578 token=0x6001578 RVA=0x4A3E660");
    }

    [Token(Token = "0x6001579")]
    [Address(RVA = "0x4A3E6C0", Offset = "0x4A3D0C0", VA = "0x184A3E6C0")]
    public AreaLightProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001579 token=0x6001579 RVA=0x4A3E6C0");
    }
}
