// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000E9D")]
internal struct SnowRendererData
{
    [Token(Token = "0x4005A9B")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _wetOffMask;

    [Token(Token = "0x4005A9C")]
    [FieldOffset(Offset = "0x0")]
    internal RenderTexture ShadowMap;

    [Token(Token = "0x4005A9D")]
    [FieldOffset(Offset = "0x8")]
    internal RenderTexture DisableSnowMask;

    [Token(Token = "0x4005A9E")]
    [FieldOffset(Offset = "0x10")]
    internal RenderTargetIdentifier[] Targets;

    [Token(Token = "0x6006360")]
    [Address(RVA = "0x2064900", Offset = "0x2063300", VA = "0x182064900")]
    internal static SnowRendererData Create(int width, int height, bool allowHDR)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006360 token=0x6006360 RVA=0x2064900");
    }

    [Token(Token = "0x6006361")]
    [Address(RVA = "0x2064D40", Offset = "0x2063740", VA = "0x182064D40")]
    internal static void Dispose(in SnowRendererData rendererData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006361 token=0x6006361 RVA=0x2064D40");
    }

    [Token(Token = "0x6006362")]
    [Address(RVA = "0x2064E90", Offset = "0x2063890", VA = "0x182064E90")]
    static SnowRendererData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006362 token=0x6006362 RVA=0x2064E90");
    }
}
