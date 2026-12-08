// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.CloudsStructure.CloudSystem;
using RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.CloudsStructure;

[Token(Token = "0x200034F")]
[CreateAssetMenu(menuName = "RenderStack/Features/Clouds")]
public class CloudsProfile : FeatureProfile<Clouds>
{
    [Token(Token = "0x4001639")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Gradient _ambientColor;

    [Token(Token = "0x400163A")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private CloudLayer _settings;

    [Token(Token = "0x400163B")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private CloudRemapData _cloudRemapData;

    [Token(Token = "0x400163C")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private InjectionPoint _drawCloudsPoint;

    [Token(Token = "0x400163D")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private InjectionPoint _drawCloudShadowsPoint;

    [Token(Token = "0x400163E")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private CameraPurpose _shadowsCameraPurpose;

    [Token(Token = "0x17000839")]
    public Gradient AmbientColor
    {
        [Token(Token = "0x600165B")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600165B nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._ambientColor;
        }
    }

    [Token(Token = "0x1700083A")]
    public CloudLayer Settings
    {
        [Token(Token = "0x600165C")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600165C nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._settings;
        }
    }

    [Token(Token = "0x1700083B")]
    public CloudRemapData CloudRemapData
    {
        [Token(Token = "0x600165D")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600165D nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cloudRemapData;
        }
    }

    [Token(Token = "0x1700083C")]
    public InjectionPoint DrawCloudsPoint
    {
        [Token(Token = "0x600165E")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x0600165E nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._drawCloudsPoint;
        }
    }

    [Token(Token = "0x1700083D")]
    public InjectionPoint DrawCloudShadowsPoint
    {
        [Token(Token = "0x600165F")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x0600165F nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._drawCloudShadowsPoint;
        }
    }

    [Token(Token = "0x1700083E")]
    public CameraPurpose ShadowsCameraPurpose
    {
        [Token(Token = "0x6001660")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06001660 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shadowsCameraPurpose;
        }
    }

    [Token(Token = "0x6001661")]
    [Address(RVA = "0x4A4E0B0", Offset = "0x4A4CAB0", VA = "0x184A4E0B0", Slot = "5")]
    protected override Clouds CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001661 token=0x6001661 RVA=0x4A4E0B0");
    }

    [Token(Token = "0x6001662")]
    [Address(RVA = "0x4A4E110", Offset = "0x4A4CB10", VA = "0x184A4E110")]
    public CloudsProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001662 token=0x6001662 RVA=0x4A4E110");
    }
}
