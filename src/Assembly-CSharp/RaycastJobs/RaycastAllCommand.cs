// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace RaycastJobs;

[Token(Token = "0x2000FAF")]
public struct RaycastAllCommand
{
    [Token(Token = "0x2000FB0")]
    private struct CreateCommandsJob : IJobParallelFor
    {
        [Token(Token = "0x4006203")]
        [FieldOffset(Offset = "0x0")]
        [ReadOnly]
        public NativeArray<RaycastCommand> PreviousCommands;

        [Token(Token = "0x4006204")]
        [FieldOffset(Offset = "0x10")]
        [ReadOnly]
        public NativeArray<RaycastHit> RaycastHits;

        [Token(Token = "0x4006205")]
        [FieldOffset(Offset = "0x20")]
        [WriteOnly]
        public NativeArray<RaycastCommand> RaycastCommands;

        [Token(Token = "0x4006206")]
        [FieldOffset(Offset = "0x30")]
        [ReadOnly]
        public float MINStep;

        [Token(Token = "0x6006A18")]
        [Address(RVA = "0x212F3A0", Offset = "0x212DDA0", VA = "0x18212F3A0", Slot = "4")]
        public void Execute(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A18 token=0x6006A18 RVA=0x212F3A0");
        }
    }

    [Token(Token = "0x2000FB1")]
    private struct CombineResultsJob : IJob
    {
        [Token(Token = "0x4006207")]
        [FieldOffset(Offset = "0x0")]
        public int MAXHits;

        [Token(Token = "0x4006208")]
        [FieldOffset(Offset = "0x4")]
        public int Offset;

        [Token(Token = "0x4006209")]
        [FieldOffset(Offset = "0x8")]
        [ReadOnly]
        public NativeArray<RaycastHit> SemiResults;

        [Token(Token = "0x400620A")]
        [FieldOffset(Offset = "0x18")]
        [WriteOnly]
        public NativeArray<RaycastHit> Results;

        [Token(Token = "0x6006A19")]
        [Address(RVA = "0x212F780", Offset = "0x212E180", VA = "0x18212F780", Slot = "4")]
        public void Execute()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A19 token=0x6006A19 RVA=0x212F780");
        }
    }

    [Token(Token = "0x2000FB2")]
    private struct RestoreDistancesJob : IJob
    {
        [Token(Token = "0x400620B")]
        [FieldOffset(Offset = "0x0")]
        public int MAXHits;

        [Token(Token = "0x400620C")]
        [FieldOffset(Offset = "0x8")]
        public NativeArray<RaycastCommand> RaycastCommands;

        [Token(Token = "0x400620D")]
        [FieldOffset(Offset = "0x18")]
        public NativeArray<RaycastHit> RaycastHits;

        [Token(Token = "0x6006A1A")]
        [Address(RVA = "0x212F7E0", Offset = "0x212E1E0", VA = "0x18212F7E0", Slot = "4")]
        public void Execute()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A1A token=0x6006A1A RVA=0x212F7E0");
        }
    }

    [Token(Token = "0x40061FE")]
    [FieldOffset(Offset = "0x0")]
    private readonly NativeArray<RaycastHit> _results;

    [Token(Token = "0x40061FF")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private int MaxHits__BackingField;

    [Token(Token = "0x4006200")]
    [FieldOffset(Offset = "0x14")]
    public readonly float MINStep;

    [Token(Token = "0x4006201")]
    [FieldOffset(Offset = "0x18")]
    private readonly NativeArray<RaycastHit>[] _semiResults;

    [Token(Token = "0x4006202")]
    [FieldOffset(Offset = "0x20")]
    private readonly NativeArray<RaycastCommand>[] _semiCommands;

    [Token(Token = "0x1700104E")]
    public int MaxHits
    {
        [Token(Token = "0x6006A13")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A13 token=0x6006A13 RVA=0x804E20"); }
        [Token(Token = "0x6006A14")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A14 token=0x6006A14 RVA=0x6C2010"); }
    }

    [Token(Token = "0x6006A15")]
    [Address(RVA = "0x212E7D0", Offset = "0x212D1D0", VA = "0x18212E7D0")]
    public RaycastAllCommand(NativeArray<RaycastCommand> commands, NativeArray<RaycastHit> results, int maxHits, float minStep = 0.0001f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A15 token=0x6006A15 RVA=0x212E7D0");
    }

    [Token(Token = "0x6006A16")]
    [Address(RVA = "0x212ED10", Offset = "0x212D710", VA = "0x18212ED10")]
    public JobHandle Schedule(JobHandle dependency)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A16 token=0x6006A16 RVA=0x212ED10");
    }

    [Token(Token = "0x6006A17")]
    [Address(RVA = "0x212F110", Offset = "0x212DB10", VA = "0x18212F110")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A17 token=0x6006A17 RVA=0x212F110");
    }
}
