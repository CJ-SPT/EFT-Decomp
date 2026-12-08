// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.CloudsStructure.CloudSystem;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.CloudsStructure.Rendering;

[Token(Token = "0x2000353")]
internal sealed class CloudSharedRenderer : IDisposable
{
    [Token(Token = "0x400164B")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int CloudTextureID;

    [Token(Token = "0x400164C")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int CloudShadowsID;

    [Token(Token = "0x400164D")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int CloudMapAid;

    [Token(Token = "0x400164E")]
    [FieldOffset(Offset = "0x10")]
    private readonly ComputeShader _bakeCloudTextureCs;

    [Token(Token = "0x400164F")]
    [FieldOffset(Offset = "0x18")]
    private readonly ComputeShader _bakeCloudShadowsCs;

    [Token(Token = "0x4001650")]
    [FieldOffset(Offset = "0x20")]
    private readonly int _bakeCloudTextureKernel;

    [Token(Token = "0x4001651")]
    [FieldOffset(Offset = "0x24")]
    private readonly int _bakeCloudShadowsKernel;

    [Token(Token = "0x4001652")]
    [FieldOffset(Offset = "0x28")]
    private readonly CommandBuffer _textureBuffer;

    [Token(Token = "0x6001671")]
    [Address(RVA = "0x4A4FF70", Offset = "0x4A4E970", VA = "0x184A4FF70")]
    public CloudSharedRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001671 token=0x6001671 RVA=0x4A4FF70");
    }

    [Token(Token = "0x6001672")]
    [Address(RVA = "0x4A501A0", Offset = "0x4A4EBA0", VA = "0x184A501A0")]
    public void Render(CloudsResources resources)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001672 token=0x6001672 RVA=0x4A501A0");
    }

    [Token(Token = "0x6001673")]
    [Address(RVA = "0x4A502E0", Offset = "0x4A4ECE0", VA = "0x184A502E0")]
    public void RecordShadows(CommandBuffer cmd, CloudsResources resources)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001673 token=0x6001673 RVA=0x4A502E0");
    }

    [Token(Token = "0x6001674")]
    [Address(RVA = "0x4A50530", Offset = "0x4A4EF30", VA = "0x184A50530", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001674 token=0x6001674 RVA=0x4A50530");
    }

    [Token(Token = "0x6001675")]
    [Address(RVA = "0x4A50550", Offset = "0x4A4EF50", VA = "0x184A50550")]
    private void RecordAndExecuteTextureBake(CloudsResources resources)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001675 token=0x6001675 RVA=0x4A50550");
    }

    [Token(Token = "0x6001676")]
    [Address(RVA = "0x4A50660", Offset = "0x4A4F060", VA = "0x184A50660")]
    private void RecordTextureBake(CommandBuffer cmd, CloudsResources resources)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001676 token=0x6001676 RVA=0x4A50660");
    }

    [Token(Token = "0x6001677")]
    [Address(RVA = "0x4A50D40", Offset = "0x4A4F740", VA = "0x184A50D40")]
    private void RecordShadowBake(CommandBuffer cmd, CloudsResources resources)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001677 token=0x6001677 RVA=0x4A50D40");
    }

    [Token(Token = "0x6001678")]
    [Address(RVA = "0x4A517A0", Offset = "0x4A501A0", VA = "0x184A517A0")]
    private static void Dispatch(CommandBuffer cmd, ComputeShader compute, int kernel, int width, int height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001678 token=0x6001678 RVA=0x4A517A0");
    }

    [Token(Token = "0x6001679")]
    [Address(RVA = "0x4A51800", Offset = "0x4A50200", VA = "0x184A51800")]
    static CloudSharedRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001679 token=0x6001679 RVA=0x4A51800");
    }
}
