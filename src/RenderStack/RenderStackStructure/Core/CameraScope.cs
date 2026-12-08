// REIMPLEMENTED GAME SOURCE. Native-backed camera keyword scope and command-buffer lifetime.
// Evidence: evidence/renderstack-feature-context-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003CC")]
internal sealed class CameraScope : IDisposable
{
    [Token(Token = "0x40018F9")]
    private const string TaaKeyword = "TAA";

    [Token(Token = "0x40018FA")]
    private const string DlssKeyword = "DLSS";

    [Token(Token = "0x40018FB")]
    [FieldOffset(Offset = "0x10")]
    private readonly Camera _camera;

    [Token(Token = "0x40018FC")]
    [FieldOffset(Offset = "0x18")]
    private readonly CommandBuffer _beforeGBuffer;

    [Token(Token = "0x40018FD")]
    [FieldOffset(Offset = "0x20")]
    private readonly CommandBuffer _beforeForwardOpaque;

    [Token(Token = "0x40018FE")]
    [FieldOffset(Offset = "0x28")]
    private bool _taaEnabled;

    [Token(Token = "0x40018FF")]
    [FieldOffset(Offset = "0x29")]
    private bool _dlssEnabled;

    [Token(Token = "0x600199E")]
    [Address(RVA = "0x4A87300", Offset = "0x4A85D00", VA = "0x184A87300")]
    public CameraScope(Camera camera)
    {
        // Reimplemented token=0x0600199E nativeRVA=0x4A87300.
        // Evidence: evidence/renderstack-feature-context-recovery.json.
        _camera = camera;
        _beforeGBuffer = new CommandBuffer { name = "[rs] Camera Shader State (Deferred)" };
        _beforeForwardOpaque = new CommandBuffer { name = "[rs] Camera Shader State (Forward)" };
        _camera.AddCommandBuffer(CameraEvent.BeforeGBuffer, _beforeGBuffer);
        _camera.AddCommandBuffer(CameraEvent.BeforeForwardOpaque, _beforeForwardOpaque);
        RebuildBuffers();
    }

    [Token(Token = "0x600199F")]
    [Address(RVA = "0x4A87580", Offset = "0x4A85F80", VA = "0x184A87580")]
    public void SetTemporalKeywords(bool taaEnabled, bool dlssEnabled)
    {
        // Reimplemented token=0x0600199F nativeRVA=0x4A87580.
        // Evidence: evidence/renderstack-feature-context-recovery.json.
        if (_taaEnabled != taaEnabled || _dlssEnabled != dlssEnabled)
        {
            _taaEnabled = taaEnabled;
            _dlssEnabled = dlssEnabled;
            RebuildBuffers();
        }
    }

    [Token(Token = "0x60019A0")]
    [Address(RVA = "0x4A875D0", Offset = "0x4A85FD0", VA = "0x184A875D0", Slot = "4")]
    public void Dispose()
    {
        // Reimplemented token=0x060019A0 nativeRVA=0x4A875D0.
        // Evidence: evidence/renderstack-feature-context-recovery.json.
        if (_camera)
        {
            _camera.RemoveCommandBuffer(CameraEvent.BeforeGBuffer, _beforeGBuffer);
            _camera.RemoveCommandBuffer(CameraEvent.BeforeForwardOpaque, _beforeForwardOpaque);
        }
        _beforeGBuffer.Dispose();
        _beforeForwardOpaque.Dispose();
    }

    [Token(Token = "0x60019A1")]
    [Address(RVA = "0x4A87700", Offset = "0x4A86100", VA = "0x184A87700")]
    private void RebuildBuffers()
    {
        // Reimplemented token=0x060019A1 nativeRVA=0x4A87700.
        // Evidence: evidence/renderstack-feature-context-recovery.json.
        FillBuffer(_beforeGBuffer);
        FillBuffer(_beforeForwardOpaque);
    }

    [Token(Token = "0x60019A2")]
    [Address(RVA = "0x4A87730", Offset = "0x4A86130", VA = "0x184A87730")]
    private void FillBuffer(CommandBuffer commandBuffer)
    {
        // Reimplemented token=0x060019A2 nativeRVA=0x4A87730.
        // Evidence: evidence/renderstack-feature-context-recovery.json.
        commandBuffer.Clear();
        SetKeyword(commandBuffer, TaaKeyword, _taaEnabled);
        SetKeyword(commandBuffer, DlssKeyword, _dlssEnabled);
    }

    [Token(Token = "0x60019A3")]
    [Address(RVA = "0xC01590", Offset = "0xBFFF90", VA = "0x180C01590")]
    private static void SetKeyword(CommandBuffer commandBuffer, string keyword, bool enabled)
    {
        // Reimplemented token=0x060019A3 nativeRVA=0xC01590.
        // Evidence: evidence/renderstack-feature-context-recovery.json.
        if (enabled)
        {
            commandBuffer.EnableShaderKeyword(keyword);
        }
        else
        {
            commandBuffer.DisableShaderKeyword(keyword);
        }
    }
}
