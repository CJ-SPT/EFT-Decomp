// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.CloudsStructure.CloudSystem;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.CloudsStructure.Rendering;

[Token(Token = "0x2000351")]
internal readonly struct CloudCameraState
{
    [Token(Token = "0x400163F")]
    [FieldOffset(Offset = "0x0")]
    public readonly int Hash;

    [Token(Token = "0x4001640")]
    [FieldOffset(Offset = "0x4")]
    public readonly Matrix4x4 PixelCoordToViewDirMatrix;

    [Token(Token = "0x4001641")]
    [FieldOffset(Offset = "0x48")]
    public readonly RenderTargetIdentifier ColorBuffer;

    [Token(Token = "0x4001642")]
    [FieldOffset(Offset = "0x70")]
    public readonly RenderTargetIdentifier DepthBuffer;

    [Token(Token = "0x4001643")]
    [FieldOffset(Offset = "0x98")]
    public readonly bool RenderForCubemap;

    [Token(Token = "0x6001665")]
    [Address(RVA = "0x4A4E150", Offset = "0x4A4CB50", VA = "0x184A4E150")]
    private CloudCameraState(
        int hash,
        Matrix4x4 pixelCoordToViewDirMatrix,
        RenderTargetIdentifier colorBuffer,
        RenderTargetIdentifier depthBuffer,
        bool renderForCubemap
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001665 token=0x6001665 RVA=0x4A4E150");
    }

    [Token(Token = "0x6001666")]
    [Address(RVA = "0x4A4E1D0", Offset = "0x4A4CBD0", VA = "0x184A4E1D0")]
    public static CloudCameraState Create(FeatureContext featureContext, CloudsResources resources, InjectionPoint injectionPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001666 token=0x6001666 RVA=0x4A4E1D0");
    }

    [Token(Token = "0x6001667")]
    [Address(RVA = "0x4A4E7D0", Offset = "0x4A4D1D0", VA = "0x184A4E7D0")]
    private static int GetHash(
        int commandHash,
        RenderTargetIdentifier colorBuffer,
        RenderTargetIdentifier depthBuffer,
        Matrix4x4 pixelCoordToViewDirMatrix,
        Vector2Int outputSize,
        bool renderForCubemap
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001667 token=0x6001667 RVA=0x4A4E7D0");
    }
}
