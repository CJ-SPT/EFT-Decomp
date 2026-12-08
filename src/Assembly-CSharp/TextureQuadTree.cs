// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D54")]
public class TextureQuadTree : QuadTree<TextureQuadrantInfo, TextureTreeQuadrant>
{
    [Token(Token = "0x2000D55")]
    private class ThreadResults
    {
        [Token(Token = "0x4004F8F")]
        [FieldOffset(Offset = "0x10")]
        public int updatedDuringFrame;

        [Token(Token = "0x4004F90")]
        [FieldOffset(Offset = "0x14")]
        public int requestedMipMapLevel;

        [Token(Token = "0x4004F91")]
        [FieldOffset(Offset = "0x18")]
        public float pixelsHBuf;

        [Token(Token = "0x4004F92")]
        [FieldOffset(Offset = "0x1C")]
        public float pixelsVBuf;

        [Token(Token = "0x4004F93")]
        [FieldOffset(Offset = "0x20")]
        public float closestDist;

        [Token(Token = "0x6005B66")]
        [Address(RVA = "0x1F75C20", Offset = "0x1F74620", VA = "0x181F75C20")]
        public ThreadResults()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B66 token=0x6005B66 RVA=0x1F75C20");
        }
    }

    [Token(Token = "0x2000D56")]
    private class WorkThreadParams
    {
        [Token(Token = "0x4004F94")]
        [FieldOffset(Offset = "0x10")]
        public TextureQuadTree tree;

        [Token(Token = "0x6005B67")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public WorkThreadParams()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B67 token=0x6005B67 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000D57")]
    private class UpdateParams
    {
        [Token(Token = "0x4004F95")]
        [FieldOffset(Offset = "0x10")]
        public BoundingFrustum frustum;

        [Token(Token = "0x4004F96")]
        [FieldOffset(Offset = "0x18")]
        public float maxScreenHScale;

        [Token(Token = "0x4004F97")]
        [FieldOffset(Offset = "0x1C")]
        public float maxScreenVScale;

        [Token(Token = "0x4004F98")]
        [FieldOffset(Offset = "0x20")]
        public EntityId cameraEntityId;

        [Token(Token = "0x4004F99")]
        [FieldOffset(Offset = "0x28")]
        public int frameIndex;

        [Token(Token = "0x6005B68")]
        [Address(RVA = "0x1F75C30", Offset = "0x1F74630", VA = "0x181F75C30")]
        public UpdateParams()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B68 token=0x6005B68 RVA=0x1F75C30");
        }
    }

    [Token(Token = "0x2000D58")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4004F9A")]
        [FieldOffset(Offset = "0x0")]
        public static ParameterizedThreadStart _003C0_003E__WorkThread;
    }

    [Token(Token = "0x4004F7D")]
    [FieldOffset(Offset = "0x0")]
    private static Thread _workThreads;

    [Token(Token = "0x4004F7E")]
    [FieldOffset(Offset = "0x8")]
    private static CancellationTokenSource _terminateTokenSource;

    [Token(Token = "0x4004F7F")]
    [FieldOffset(Offset = "0x10")]
    private static CancellationToken _terminateToken;

    [Token(Token = "0x4004F80")]
    [FieldOffset(Offset = "0x18")]
    public static int ThreadSleepTime;

    [Token(Token = "0x4004F81")]
    [FieldOffset(Offset = "0x1C")]
    public static int ThreadMinSleepTime;

    [Token(Token = "0x4004F82")]
    [FieldOffset(Offset = "0x20")]
    public static bool ThreadSkipJob;

    [Token(Token = "0x4004F83")]
    [FieldOffset(Offset = "0x24")]
    public static int MipOffset;

    [Token(Token = "0x4004F84")]
    [FieldOffset(Offset = "0x28")]
    public static int DropResultsAfterFramesCount;

    [Token(Token = "0x4004F85")]
    [FieldOffset(Offset = "0x30")]
    private static HashSet<TextureQuadTree> _trees;

    [Token(Token = "0x4004F86")]
    [FieldOffset(Offset = "0x38")]
    private static object _treesLock;

    [Token(Token = "0x4004F87")]
    [FieldOffset(Offset = "0x38")]
    private Texture2D _texture;

    [Token(Token = "0x4004F88")]
    [FieldOffset(Offset = "0x40")]
    private int _mipmapCount;

    [Token(Token = "0x4004F89")]
    [FieldOffset(Offset = "0x44")]
    private int _textureWidth;

    [Token(Token = "0x4004F8A")]
    [FieldOffset(Offset = "0x48")]
    private int _textureHeight;

    [Token(Token = "0x4004F8B")]
    [FieldOffset(Offset = "0x50")]
    private string _name;

    [Token(Token = "0x4004F8C")]
    [FieldOffset(Offset = "0x58")]
    private Dictionary<EntityId, ThreadResults> _results;

    [Token(Token = "0x4004F8D")]
    [FieldOffset(Offset = "0x60")]
    private object updateParamsLock;

    [Token(Token = "0x4004F8E")]
    [FieldOffset(Offset = "0x40")]
    private static UpdateParams _updateParams;

    [Token(Token = "0x17000DBF")]
    public Texture2D Texture
    {
        [Token(Token = "0x6005B5C")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06005B5C nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._texture;
        }
    }

    [Token(Token = "0x6005B5D")]
    [Address(RVA = "0x1F73710", Offset = "0x1F72110", VA = "0x181F73710")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B5D token=0x6005B5D RVA=0x1F73710");
    }

    [Token(Token = "0x6005B5E")]
    [Address(RVA = "0x1F73A80", Offset = "0x1F72480", VA = "0x181F73A80")]
    public TextureQuadTree()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B5E token=0x6005B5E RVA=0x1F73A80");
    }

    [Token(Token = "0x6005B5F")]
    [Address(RVA = "0x1F73DF0", Offset = "0x1F727F0", VA = "0x181F73DF0", Slot = "4")]
    protected override Quadrant<TextureQuadrantInfo> CreateQuadrant(Quadrant<TextureQuadrantInfo> parent, Rect bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B5F token=0x6005B5F RVA=0x1F73DF0");
    }

    [Token(Token = "0x6005B60")]
    [Address(RVA = "0x1F73EE0", Offset = "0x1F728E0", VA = "0x181F73EE0")]
    public void SetThreadParams(Camera camera, BoundingFrustum frustum, float maxScreenHScale, float maxScreenVScale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B60 token=0x6005B60 RVA=0x1F73EE0");
    }

    [Token(Token = "0x6005B61")]
    [Address(RVA = "0x1F74370", Offset = "0x1F72D70", VA = "0x181F74370")]
    public void UpdateTextureRequestedMipMapLevel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B61 token=0x6005B61 RVA=0x1F74370");
    }

    [Token(Token = "0x6005B62")]
    [Address(RVA = "0x1F74840", Offset = "0x1F73240", VA = "0x181F74840")]
    public void Insert(ref List<TextureQuadrantInfo> infosList, Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B62 token=0x6005B62 RVA=0x1F74840");
    }

    [Token(Token = "0x6005B63")]
    [Address(RVA = "0x1F74E70", Offset = "0x1F73870", VA = "0x181F74E70")]
    private (float, float, float) GetMaxMipFactor(BoundingFrustum frustum)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B63 token=0x6005B63 RVA=0x1F74E70");
    }

    [Token(Token = "0x6005B64")]
    [Address(RVA = "0x1F74F60", Offset = "0x1F73960", VA = "0x181F74F60")]
    private static void WorkThread(object p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B64 token=0x6005B64 RVA=0x1F74F60");
    }

    [Token(Token = "0x6005B65")]
    [Address(RVA = "0x1F75910", Offset = "0x1F74310", VA = "0x181F75910")]
    static TextureQuadTree()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B65 token=0x6005B65 RVA=0x1F75910");
    }
}
