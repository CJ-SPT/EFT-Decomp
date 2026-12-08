// REIMPLEMENTED GAME SOURCE. Original render-order bodies and declarations reviewed.
// Evidence: evidence/renderstack-render-order-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003D0")]
public class UnityCameraHandle : ICameraHandle
{
    [Token(Token = "0x400190D")]
    [FieldOffset(Offset = "0x10")]
    private readonly Camera _camera;

    [Token(Token = "0x60019C4")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public UnityCameraHandle(Camera camera)
    {
        // Reimplemented token=0x060019C4 nativeRVA=0x700780.
        // Evidence: evidence/renderstack-render-order-native.json.
        _camera = camera;
    }

    [Token(Token = "0x60019C5")]
    [Address(RVA = "0x4A88EC0", Offset = "0x4A878C0", VA = "0x184A88EC0", Slot = "4")]
    public void RemoveCommandBuffer(CameraEvent cameraEvent, CommandBuffer buffer)
    {
        // Reimplemented token=0x060019C5 nativeRVA=0x4A88EC0.
        // Evidence: evidence/renderstack-render-order-native.json.
        if (_camera != null)
        {
            _camera.RemoveCommandBuffer(cameraEvent, buffer);
        }
    }

    [Token(Token = "0x60019C6")]
    [Address(RVA = "0x4A88FC0", Offset = "0x4A879C0", VA = "0x184A88FC0", Slot = "5")]
    public void AddCommandBuffer(CameraEvent cameraEvent, CommandBuffer buffer)
    {
        // Reimplemented token=0x060019C6 nativeRVA=0x4A88FC0.
        // Evidence: evidence/renderstack-render-order-native.json.
        if (_camera != null)
        {
            _camera.AddCommandBuffer(cameraEvent, buffer);
        }
    }
}
