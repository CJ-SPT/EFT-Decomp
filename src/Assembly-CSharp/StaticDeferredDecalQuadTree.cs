// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000D49")]
public class StaticDeferredDecalQuadTree : QuadTree<StaticDeferredDecal, StaticDeferredDecalQuadrant>
{
    [Token(Token = "0x2000D4A")]
    private class WorkThreadParams
    {
        [Token(Token = "0x4004F2C")]
        [FieldOffset(Offset = "0x10")]
        public StaticDeferredDecalQuadTree tree;

        [Token(Token = "0x6005B04")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public WorkThreadParams()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B04 token=0x6005B04 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000D4B")]
    private class UpdateParams
    {
        [Token(Token = "0x4004F2D")]
        [FieldOffset(Offset = "0x10")]
        public BoundingFrustum frustum;

        [Token(Token = "0x4004F2E")]
        [FieldOffset(Offset = "0x18")]
        public int maxDepth;

        [Token(Token = "0x4004F2F")]
        [FieldOffset(Offset = "0x20")]
        public List<CommandBuffer> threadResults;

        [Token(Token = "0x6005B05")]
        [Address(RVA = "0x1F64830", Offset = "0x1F63230", VA = "0x181F64830")]
        public UpdateParams()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B05 token=0x6005B05 RVA=0x1F64830");
        }
    }

    [Token(Token = "0x2000D4C")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4004F30")]
        [FieldOffset(Offset = "0x0")]
        public static ParameterizedThreadStart _003C0_003E__WorkThread;
    }

    [Token(Token = "0x4004F24")]
    [FieldOffset(Offset = "0x38")]
    private Thread _workThreads;

    [Token(Token = "0x4004F25")]
    [FieldOffset(Offset = "0x0")]
    private static CancellationTokenSource _terminateTokenSource;

    [Token(Token = "0x4004F26")]
    [FieldOffset(Offset = "0x8")]
    private static CancellationToken _terminateToken;

    [Token(Token = "0x4004F27")]
    [FieldOffset(Offset = "0x10")]
    public static int ThreadSleepTime;

    [Token(Token = "0x4004F28")]
    [FieldOffset(Offset = "0x14")]
    public static bool ThreadSkipJob;

    [Token(Token = "0x4004F29")]
    [FieldOffset(Offset = "0x40")]
    private object updateParamsLock;

    [Token(Token = "0x4004F2A")]
    [FieldOffset(Offset = "0x48")]
    private object updateResultLock;

    [Token(Token = "0x4004F2B")]
    [FieldOffset(Offset = "0x18")]
    private static UpdateParams _updateParams;

    [Token(Token = "0x6005AF8")]
    [Address(RVA = "0x1F62A90", Offset = "0x1F61490", VA = "0x181F62A90")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AF8 token=0x6005AF8 RVA=0x1F62A90");
    }

    [Token(Token = "0x6005AF9")]
    [Address(RVA = "0x1F62CF0", Offset = "0x1F616F0", VA = "0x181F62CF0")]
    public StaticDeferredDecalQuadTree()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AF9 token=0x6005AF9 RVA=0x1F62CF0");
    }

    [Token(Token = "0x6005AFA")]
    [Address(RVA = "0x1F62F70", Offset = "0x1F61970", VA = "0x181F62F70", Slot = "4")]
    protected override Quadrant<StaticDeferredDecal> CreateQuadrant(Quadrant<StaticDeferredDecal> parent, Rect bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AFA token=0x6005AFA RVA=0x1F62F70");
    }

    [Token(Token = "0x6005AFB")]
    [Address(RVA = "0x1F63060", Offset = "0x1F61A60", VA = "0x181F63060")]
    public void Insert(StaticDeferredDecal decal, Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AFB token=0x6005AFB RVA=0x1F63060");
    }

    [Token(Token = "0x6005AFC")]
    [Address(RVA = "0x1F63200", Offset = "0x1F61C00", VA = "0x181F63200")]
    public Dictionary<Texture2D, TextureQuadTree> ConstructCommandBuffersAndTexturesTrees(
        Mesh mesh,
        StaticDeferredDecalQuadrant.CommandBufferPreDrawDelegate preDrawCallback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AFC token=0x6005AFC RVA=0x1F63200");
    }

    [Token(Token = "0x6005AFD")]
    [Address(RVA = "0x1F63990", Offset = "0x1F62390", VA = "0x181F63990")]
    public CommandBuffer GetRootCommandBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AFD token=0x6005AFD RVA=0x1F63990");
    }

    [Token(Token = "0x6005AFE")]
    [Address(RVA = "0x1F63A30", Offset = "0x1F62430", VA = "0x181F63A30")]
    public void GetCommandBuffers(BoundingFrustum frustum, ref List<CommandBuffer> commandBuffers, int maxDepth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AFE token=0x6005AFE RVA=0x1F63A30");
    }

    [Token(Token = "0x6005AFF")]
    [Address(RVA = "0x1F63B40", Offset = "0x1F62540", VA = "0x181F63B40")]
    public void RecordCommandBuffer(
        BoundingFrustum frustum,
        CommandBuffer commandBuffer,
        int maxDepth,
        StaticDeferredDecalQuadrant.CommandBufferPreDrawDelegate preDrawCallback,
        Mesh mesh
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AFF token=0x6005AFF RVA=0x1F63B40");
    }

    [Token(Token = "0x6005B00")]
    [Address(RVA = "0x1F63CB0", Offset = "0x1F626B0", VA = "0x181F63CB0")]
    public void SetThreadParams(BoundingFrustum frustum, int maxDepth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B00 token=0x6005B00 RVA=0x1F63CB0");
    }

    [Token(Token = "0x6005B01")]
    [Address(RVA = "0x1F64020", Offset = "0x1F62A20", VA = "0x181F64020")]
    public bool GetThreadResults(ref List<CommandBuffer> commandBuffers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B01 token=0x6005B01 RVA=0x1F64020");
    }

    [Token(Token = "0x6005B02")]
    [Address(RVA = "0x1F641C0", Offset = "0x1F62BC0", VA = "0x181F641C0")]
    private static void WorkThread(object p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B02 token=0x6005B02 RVA=0x1F641C0");
    }

    [Token(Token = "0x6005B03")]
    [Address(RVA = "0x1F64610", Offset = "0x1F63010", VA = "0x181F64610")]
    static StaticDeferredDecalQuadTree()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B03 token=0x6005B03 RVA=0x1F64610");
    }
}
