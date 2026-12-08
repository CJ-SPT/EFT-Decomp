// RECONSTRUCTED GAME SOURCE. Original declarations and native-backed camera resource methods.
// Evidence: evidence/renderstack-camera-resources-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003BA")]
internal sealed class CameraTarget
{
    [Token(Token = "0x40018AF")]
    [FieldOffset(Offset = "0x10")]
    private readonly Camera _camera;

    [Token(Token = "0x40018B0")]
    [FieldOffset(Offset = "0x18")]
    private RenderTexture _assigned;

    [Token(Token = "0x60018EE")]
    [Address(RVA = "0x4A7B730", Offset = "0x4A7A130", VA = "0x184A7B730")]
    public CameraTarget(Camera camera)
    {
        // Reimplemented token=0x060018EE nativeRVA=0x4A7B730.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        _camera = camera;
        _assigned = camera.targetTexture;
    }

    [Token(Token = "0x60018EF")]
    [Address(RVA = "0x4A7B810", Offset = "0x4A7A210", VA = "0x184A7B810")]
    public void Set(RenderTexture target)
    {
        // Reimplemented token=0x060018EF nativeRVA=0x4A7B810.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        if (!IsManualRender(target))
        {
            Assign(target);
        }
    }

    [Token(Token = "0x60018F0")]
    [Address(RVA = "0x4A7B990", Offset = "0x4A7A390", VA = "0x184A7B990")]
    private bool IsManualRender(RenderTexture target)
    {
        // Reimplemented token=0x060018F0 nativeRVA=0x4A7B990.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        RenderTexture current = _camera.targetTexture;
        return current && !ReferenceEquals(current, _assigned) && ReferenceEquals(target, _assigned);
    }

    [Token(Token = "0x60018F1")]
    [Address(RVA = "0x4A7BAA0", Offset = "0x4A7A4A0", VA = "0x184A7BAA0")]
    private void Assign(RenderTexture target)
    {
        // Reimplemented token=0x060018F1 nativeRVA=0x4A7BAA0.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        if (!ReferenceEquals(_camera.targetTexture, target))
        {
            _camera.targetTexture = target;
        }
        _assigned = target;
    }
}
