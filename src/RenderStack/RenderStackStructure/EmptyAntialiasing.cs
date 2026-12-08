// REVIEWED RENDERER SUPPORT. Original identities retained; enclosing partial/abstract contracts stay explicit.
// Evidence: evidence/renderstack-camera-renderer-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure;

[Token(Token = "0x200001B")]
public class EmptyAntialiasing : IAntialiasing
{
    [Token(Token = "0x17000024")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x600006F")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600006F nativeRVA=0x6C36F0.
            // Evidence: evidence/renderstack-camera-renderer-native.json.
            return DepthTextureMode.None;
        }
    }

    [Token(Token = "0x6000070")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void Dispose()
    {
        // Reimplemented token=0x06000070 nativeRVA=0x6C2000.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
    }

    [Token(Token = "0x6000071")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void Render(FeatureContext context)
    {
        // Reimplemented token=0x06000071 nativeRVA=0x6C2000.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
    }

    [Token(Token = "0x6000072")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void PrepareRender(FeatureContext context)
    {
        // Reimplemented token=0x06000072 nativeRVA=0x6C2000.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
    }

    [Token(Token = "0x6000073")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void NotifySizeChanged()
    {
        // Reimplemented token=0x06000073 nativeRVA=0x6C2000.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
    }

    [Token(Token = "0x6000074")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public EmptyAntialiasing()
    {
        // Reimplemented token=0x06000074 nativeRVA=0x6C2000.
        // Evidence: evidence/renderstack-camera-renderer-native.json.
    }
}
