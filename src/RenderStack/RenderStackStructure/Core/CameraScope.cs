// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600199E token=0x600199E RVA=0x4A87300");
    }

    [Token(Token = "0x600199F")]
    [Address(RVA = "0x4A87580", Offset = "0x4A85F80", VA = "0x184A87580")]
    public void SetTemporalKeywords(bool taaEnabled, bool dlssEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600199F token=0x600199F RVA=0x4A87580");
    }

    [Token(Token = "0x60019A0")]
    [Address(RVA = "0x4A875D0", Offset = "0x4A85FD0", VA = "0x184A875D0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019A0 token=0x60019A0 RVA=0x4A875D0");
    }

    [Token(Token = "0x60019A1")]
    [Address(RVA = "0x4A87700", Offset = "0x4A86100", VA = "0x184A87700")]
    private void RebuildBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019A1 token=0x60019A1 RVA=0x4A87700");
    }

    [Token(Token = "0x60019A2")]
    [Address(RVA = "0x4A87730", Offset = "0x4A86130", VA = "0x184A87730")]
    private void FillBuffer(CommandBuffer commandBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019A2 token=0x60019A2 RVA=0x4A87730");
    }

    [Token(Token = "0x60019A3")]
    [Address(RVA = "0xC01590", Offset = "0xBFFF90", VA = "0x180C01590")]
    private static void SetKeyword(CommandBuffer commandBuffer, string keyword, bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019A3 token=0x60019A3 RVA=0xC01590");
    }
}
