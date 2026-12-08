// RECONSTRUCTED GAME SOURCE. Original declarations and native-backed camera resource methods.
// Evidence: evidence/renderstack-camera-resources-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003A5")]
public class DynamicRenderTarget
{
    [Token(Token = "0x4001884")]
    [FieldOffset(Offset = "0x10")]
    private RenderTexture _renderTexture;

    [Token(Token = "0x17000913")]
    public RenderTextureDescriptor Descriptor
    {
        [Token(Token = "0x600188D")]
        [Address(RVA = "0x4A76500", Offset = "0x4A74F00", VA = "0x184A76500")]
        get
        {
            // Reimplemented token=0x0600188D nativeRVA=0x4A76500.
            // Evidence: evidence/renderstack-camera-resources-recovery.json.
            return _renderTexture.descriptor;
        }
    }

    [Token(Token = "0x17000914")]
    public Vector2Int Size
    {
        [Token(Token = "0x600188E")]
        [Address(RVA = "0x4A76550", Offset = "0x4A74F50", VA = "0x184A76550")]
        get
        {
            // Reimplemented token=0x0600188E nativeRVA=0x4A76550.
            // Evidence: evidence/renderstack-camera-resources-recovery.json.
            return new Vector2Int(_renderTexture.width, _renderTexture.height);
        }
    }

    [Token(Token = "0x600188F")]
    [Address(RVA = "0x4A765B0", Offset = "0x4A74FB0", VA = "0x184A765B0")]
    public DynamicRenderTarget(string name, RenderTextureFormat format, Vector2Int size)
    {
        // Reimplemented token=0x0600188F nativeRVA=0x4A765B0.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        _renderTexture = new RenderTexture(size.x, size.y, 24, format)
        {
            name = name,
            enableRandomWrite = true,
            filterMode = FilterMode.Point,
        };
        _renderTexture.Create();
    }

    [Token(Token = "0x6001890")]
    [Address(RVA = "0x4A76740", Offset = "0x4A75140", VA = "0x184A76740")]
    public void ReCreate(Vector2Int size)
    {
        // Reimplemented token=0x06001890 nativeRVA=0x4A76740.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        _renderTexture.Release();
        _renderTexture.width = size.x;
        _renderTexture.height = size.y;
        _renderTexture.Create();
    }

    [Token(Token = "0x6001891")]
    [Address(RVA = "0xC02640", Offset = "0xC01040", VA = "0x180C02640")]
    public static implicit operator RenderTexture(DynamicRenderTarget target)
    {
        // Reimplemented token=0x06001891 nativeRVA=0xC02640.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        return target._renderTexture;
    }

    [Token(Token = "0x6001892")]
    [Address(RVA = "0x4A768D0", Offset = "0x4A752D0", VA = "0x184A768D0")]
    public static implicit operator RenderTargetIdentifier(DynamicRenderTarget target)
    {
        // Reimplemented token=0x06001892 nativeRVA=0x4A768D0.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        return new RenderTargetIdentifier(target._renderTexture);
    }

    [Token(Token = "0x6001893")]
    [Address(RVA = "0x4A76910", Offset = "0x4A75310", VA = "0x184A76910")]
    public static implicit operator bool(DynamicRenderTarget target)
    {
        // Reimplemented token=0x06001893 nativeRVA=0x4A76910.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        return target._renderTexture;
    }

    [Token(Token = "0x6001894")]
    [Address(RVA = "0x4A769F0", Offset = "0x4A753F0", VA = "0x184A769F0")]
    public void Release()
    {
        // Reimplemented token=0x06001894 nativeRVA=0x4A769F0.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        RenderStackUtils.ReleaseAndDestroyRt(ref _renderTexture);
    }
}
