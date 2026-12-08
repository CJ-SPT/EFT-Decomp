// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Utils;

[Token(Token = "0x20002BC")]
internal sealed class GpuBufferCompactor : IDisposable
{
    [Token(Token = "0x20002BD")]
    private static class ShaderIds
    {
        [Token(Token = "0x4001253")]
        [FieldOffset(Offset = "0x0")]
        public static readonly int CopySource;

        [Token(Token = "0x4001254")]
        [FieldOffset(Offset = "0x4")]
        public static readonly int CopyDestination;

        [Token(Token = "0x4001255")]
        [FieldOffset(Offset = "0x8")]
        public static readonly int CopyRanges;

        [Token(Token = "0x4001256")]
        [FieldOffset(Offset = "0xC")]
        public static readonly int CopyGroups;

        [Token(Token = "0x4001257")]
        [FieldOffset(Offset = "0x10")]
        public static readonly int CopyRangeCount;

        [Token(Token = "0x4001258")]
        [FieldOffset(Offset = "0x14")]
        public static readonly int CopyGroupCount;

        [Token(Token = "0x4001259")]
        [FieldOffset(Offset = "0x18")]
        public static readonly int CopyGroupStart;

        [Token(Token = "0x400125A")]
        [FieldOffset(Offset = "0x1C")]
        public static readonly int CopyElementsPerItem;

        [Token(Token = "0x400125B")]
        [FieldOffset(Offset = "0x20")]
        public static readonly int CopyCount;

        [Token(Token = "0x400125C")]
        [FieldOffset(Offset = "0x24")]
        public static readonly int CopySourceStart;

        [Token(Token = "0x400125D")]
        [FieldOffset(Offset = "0x28")]
        public static readonly int CopyDestinationStart;

        [Token(Token = "0x6001289")]
        [Address(RVA = "0x4B762D0", Offset = "0x4B74CD0", VA = "0x184B762D0")]
        static ShaderIds()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001289 token=0x6001289 RVA=0x4B762D0");
        }
    }

    [Token(Token = "0x400124A")]
    private const int MaxThreadGroups = 65535;

    [Token(Token = "0x400124B")]
    private const int RangeStride = 16;

    [Token(Token = "0x400124C")]
    private const int GroupStride = 16;

    [Token(Token = "0x400124D")]
    [FieldOffset(Offset = "0x10")]
    private readonly ComputeShader _compute;

    [Token(Token = "0x400124E")]
    [FieldOffset(Offset = "0x18")]
    private readonly int _buildGroupsKernel;

    [Token(Token = "0x400124F")]
    [FieldOffset(Offset = "0x1C")]
    private readonly int _copyKernel;

    [Token(Token = "0x4001250")]
    [FieldOffset(Offset = "0x20")]
    private readonly int _copyElementsKernel;

    [Token(Token = "0x4001251")]
    [FieldOffset(Offset = "0x28")]
    private GraphicsBuffer _ranges;

    [Token(Token = "0x4001252")]
    [FieldOffset(Offset = "0x30")]
    private GraphicsBuffer _groups;

    [Token(Token = "0x600127E")]
    [Address(RVA = "0x4B75640", Offset = "0x4B74040", VA = "0x184B75640")]
    public GpuBufferCompactor(ComputeShader compute)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600127E token=0x600127E RVA=0x4B75640");
    }

    [Token(Token = "0x600127F")]
    [Address(RVA = "0x4B75740", Offset = "0x4B74140", VA = "0x184B75740")]
    public int Prepare(GpuCopyRange[] ranges, int rangeCount, int groupCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600127F token=0x600127F RVA=0x4B75740");
    }

    [Token(Token = "0x6001280")]
    [Address(RVA = "0x4B758F0", Offset = "0x4B742F0", VA = "0x184B758F0")]
    public int Copy(GraphicsBuffer source, GraphicsBuffer destination, int groupCount, int elementsPerItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001280 token=0x6001280 RVA=0x4B758F0");
    }

    [Token(Token = "0x6001281")]
    [Address(RVA = "0x4B75A80", Offset = "0x4B74480", VA = "0x184B75A80")]
    public int CopyElements(GraphicsBuffer source, GraphicsBuffer destination, int sourceStart, int destinationStart, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001281 token=0x6001281 RVA=0x4B75A80");
    }

    [Token(Token = "0x6001282")]
    [Address(RVA = "0x4B75C20", Offset = "0x4B74620", VA = "0x184B75C20", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001282 token=0x6001282 RVA=0x4B75C20");
    }

    [Token(Token = "0x6001283")]
    [Address(RVA = "0x4B75C50", Offset = "0x4B74650", VA = "0x184B75C50")]
    private int DispatchThreads(int kernel, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001283 token=0x6001283 RVA=0x4B75C50");
    }

    [Token(Token = "0x6001284")]
    [Address(RVA = "0x4B75E60", Offset = "0x4B74860", VA = "0x184B75E60")]
    private int DispatchGroups(int kernel, int groupCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001284 token=0x6001284 RVA=0x4B75E60");
    }

    [Token(Token = "0x6001285")]
    [Address(RVA = "0x4B76060", Offset = "0x4B74A60", VA = "0x184B76060")]
    private void EnsureRangeCapacity(int required)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001285 token=0x6001285 RVA=0x4B76060");
    }

    [Token(Token = "0x6001286")]
    [Address(RVA = "0x4B76080", Offset = "0x4B74A80", VA = "0x184B76080")]
    private void EnsureGroupCapacity(int required)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001286 token=0x6001286 RVA=0x4B76080");
    }

    [Token(Token = "0x6001287")]
    [Address(RVA = "0x4B760A0", Offset = "0x4B74AA0", VA = "0x184B760A0")]
    private static void EnsureBuffer(ref GraphicsBuffer buffer, int required, int stride)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001287 token=0x6001287 RVA=0x4B760A0");
    }

    [Token(Token = "0x6001288")]
    [Address(RVA = "0x4B76260", Offset = "0x4B74C60", VA = "0x184B76260")]
    private static void Release(ref GraphicsBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001288 token=0x6001288 RVA=0x4B76260");
    }
}
