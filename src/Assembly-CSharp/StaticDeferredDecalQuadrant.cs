// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000D4E")]
public class StaticDeferredDecalQuadrant : Quadrant<StaticDeferredDecal>
{
    [Token(Token = "0x2000D4F")]
    public struct TextureMaxSize
    {
        [Token(Token = "0x4004F48")]
        [FieldOffset(Offset = "0x0")]
        public Texture2D Texture;

        [Token(Token = "0x4004F49")]
        [FieldOffset(Offset = "0x8")]
        public float MaxSize;

        [Token(Token = "0x4004F4A")]
        [FieldOffset(Offset = "0xC")]
        public Vector3 Position;

        [Token(Token = "0x4004F4B")]
        [FieldOffset(Offset = "0x18")]
        public Vector4 uvStartEnd;
    }

    [Token(Token = "0x2000D50")]
    public delegate void CommandBufferPreDrawDelegate(CommandBuffer cbBuf);

    [Token(Token = "0x4004F42")]
    [FieldOffset(Offset = "0x50")]
    public CommandBuffer _subtreeCommandBuffer;

    [Token(Token = "0x4004F43")]
    [FieldOffset(Offset = "0x58")]
    public CommandBuffer _ownDecalsCommandBuffer;

    [Token(Token = "0x4004F44")]
    [FieldOffset(Offset = "0x60")]
    private SortedList<string, StaticDeferredDecalQuadTreeDrawInstance> _subtreeDrawInstances;

    [Token(Token = "0x4004F45")]
    [FieldOffset(Offset = "0x68")]
    private SortedList<string, StaticDeferredDecalQuadTreeDrawInstance> _ownDecalsDrawInstances;

    [Token(Token = "0x4004F46")]
    [FieldOffset(Offset = "0x70")]
    private Bounds _bounds;

    [Token(Token = "0x4004F47")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Bounds s_emptyBound;

    [Token(Token = "0x6005B1E")]
    [Address(RVA = "0x1F66450", Offset = "0x1F64E50", VA = "0x181F66450")]
    private TextureMaxSize ConstructTextureMaxSizeElement(StaticDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B1E token=0x6005B1E RVA=0x1F66450");
    }

    [Token(Token = "0x6005B1F")]
    [Address(RVA = "0x1F666E0", Offset = "0x1F650E0", VA = "0x181F666E0")]
    public StaticDeferredDecalQuadrant(StaticDeferredDecalQuadrant parent, Rect bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B1F token=0x6005B1F RVA=0x1F666E0");
    }

    [Token(Token = "0x6005B20")]
    [Address(RVA = "0x1F66750", Offset = "0x1F65150", VA = "0x181F66750", Slot = "4")]
    protected override Quadrant<StaticDeferredDecal> CreateQuadrant(Quadrant<StaticDeferredDecal> parent, Rect bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B20 token=0x6005B20 RVA=0x1F66750");
    }

    [Token(Token = "0x6005B21")]
    [Address(RVA = "0x1F66840", Offset = "0x1F65240", VA = "0x181F66840")]
    private static Bounds CreateEmptyBound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B21 token=0x6005B21 RVA=0x1F66840");
    }

    [Token(Token = "0x6005B22")]
    [Address(RVA = "0x1F66930", Offset = "0x1F65330", VA = "0x181F66930")]
    private void ConstructSubtreeCommandBuffers(
        StaticDeferredDecalQuadrant quadrant,
        Mesh mesh,
        CommandBufferPreDrawDelegate preDrawCallback,
        ref List<StaticDeferredDecal> decalsList,
        ref List<TextureMaxSize> texturesList,
        ref Bounds boundsToSet
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B22 token=0x6005B22 RVA=0x1F66930");
    }

    [Token(Token = "0x6005B23")]
    [Address(RVA = "0x1F66BB0", Offset = "0x1F655B0", VA = "0x181F66BB0")]
    private bool IsEmptyBound(ref Bounds b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B23 token=0x6005B23 RVA=0x1F66BB0");
    }

    [Token(Token = "0x6005B24")]
    [Address(RVA = "0x1F66C00", Offset = "0x1F65600", VA = "0x181F66C00")]
    public (List<StaticDeferredDecal>, List<TextureMaxSize>, Bounds) ConstructSubtreeCommandBuffers(
        Mesh mesh,
        CommandBufferPreDrawDelegate preDrawCallback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B24 token=0x6005B24 RVA=0x1F66C00");
    }

    [Token(Token = "0x6005B25")]
    [Address(RVA = "0x1F67EB0", Offset = "0x1F668B0", VA = "0x181F67EB0")]
    public void GetCommandBuffers(BoundingFrustum frustum, ref List<CommandBuffer> commandBuffers, int maxDepth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B25 token=0x6005B25 RVA=0x1F67EB0");
    }

    [Token(Token = "0x6005B26")]
    [Address(RVA = "0x1F68170", Offset = "0x1F66B70", VA = "0x181F68170")]
    public void RecordCommandBuffer(BoundingFrustum frustum, CommandBuffer commandBuffer, int maxDepth, Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B26 token=0x6005B26 RVA=0x1F68170");
    }

    [Token(Token = "0x6005B27")]
    [Address(RVA = "0x1F68450", Offset = "0x1F66E50", VA = "0x181F68450")]
    private static string ComputeHash(StaticDeferredDecal decal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B27 token=0x6005B27 RVA=0x1F68450");
    }

    [Token(Token = "0x6005B28")]
    [Address(RVA = "0x1F685B0", Offset = "0x1F66FB0", VA = "0x181F685B0")]
    private static Dictionary<string, List<StaticDeferredDecal>> GroupDecals(List<StaticDeferredDecal> decals)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B28 token=0x6005B28 RVA=0x1F685B0");
    }

    [Token(Token = "0x6005B29")]
    [Address(RVA = "0x1F68A20", Offset = "0x1F67420", VA = "0x181F68A20")]
    public static void GenerateCommandBufferForQuadrant(
        StaticDeferredDecalQuadrant q,
        List<StaticDeferredDecal> decals,
        Mesh mesh,
        CommandBufferPreDrawDelegate preDrawCallback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B29 token=0x6005B29 RVA=0x1F68A20");
    }

    [Token(Token = "0x6005B2A")]
    [Address(RVA = "0x1F692E0", Offset = "0x1F67CE0", VA = "0x181F692E0")]
    public static void GenerateOwnCommandBufferForQuadrant(
        StaticDeferredDecalQuadrant q,
        List<StaticDeferredDecal> decals,
        Mesh mesh,
        CommandBufferPreDrawDelegate preDrawCallback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B2A token=0x6005B2A RVA=0x1F692E0");
    }

    [Token(Token = "0x6005B2B")]
    [Address(RVA = "0x1F69BA0", Offset = "0x1F685A0", VA = "0x181F69BA0")]
    public static void RecordCommandBufferForQuadrant(StaticDeferredDecalQuadrant q, CommandBuffer cmdBuf, Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B2B token=0x6005B2B RVA=0x1F69BA0");
    }

    [Token(Token = "0x6005B2C")]
    [Address(RVA = "0x1F6A030", Offset = "0x1F68A30", VA = "0x181F6A030")]
    public static void ComputeDecalMinMaxPoints(StaticDeferredDecal decal, ref Vector3 minPoint, ref Vector3 maxPoint, Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B2C token=0x6005B2C RVA=0x1F6A030");
    }

    [Token(Token = "0x6005B2D")]
    [Address(RVA = "0x1F6A470", Offset = "0x1F68E70", VA = "0x181F6A470")]
    private void ClearDrawInstances()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B2D token=0x6005B2D RVA=0x1F6A470");
    }

    [Token(Token = "0x6005B2E")]
    [Address(RVA = "0x1F6A780", Offset = "0x1F69180", VA = "0x181F6A780")]
    private void ClearOwnDecalsDrawInstances()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B2E token=0x6005B2E RVA=0x1F6A780");
    }

    [Token(Token = "0x6005B2F")]
    [Address(RVA = "0x1F6AA90", Offset = "0x1F69490", VA = "0x181F6AA90")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B2F token=0x6005B2F RVA=0x1F6AA90");
    }

    [Token(Token = "0x6005B30")]
    [Address(RVA = "0x1F6AD60", Offset = "0x1F69760", VA = "0x181F6AD60")]
    static StaticDeferredDecalQuadrant()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B30 token=0x6005B30 RVA=0x1F6AD60");
    }
}
