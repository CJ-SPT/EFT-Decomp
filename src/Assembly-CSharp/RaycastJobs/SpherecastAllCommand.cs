// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace RaycastJobs;

[Token(Token = "0x2000FB3")]
public struct SpherecastAllCommand
{
    [Token(Token = "0x2000FB4")]
    private struct CreateCommandsJob : IJobParallelFor
    {
        [Token(Token = "0x4006212")]
        [FieldOffset(Offset = "0x0")]
        [ReadOnly]
        public NativeArray<SpherecastCommand> previousCommands;

        [Token(Token = "0x4006213")]
        [FieldOffset(Offset = "0x10")]
        [ReadOnly]
        public NativeArray<RaycastHit> spherecastHits;

        [Token(Token = "0x4006214")]
        [FieldOffset(Offset = "0x20")]
        [WriteOnly]
        public NativeArray<SpherecastCommand> spherecastCommands;

        [Token(Token = "0x6006A1F")]
        [Address(RVA = "0x2130550", Offset = "0x212EF50", VA = "0x182130550", Slot = "4")]
        public void Execute(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A1F token=0x6006A1F RVA=0x2130550");
        }
    }

    [Token(Token = "0x2000FB5")]
    private struct CombineResultsJob : IJob
    {
        [Token(Token = "0x4006215")]
        [FieldOffset(Offset = "0x0")]
        public int maxHits;

        [Token(Token = "0x4006216")]
        [FieldOffset(Offset = "0x4")]
        public int offset;

        [Token(Token = "0x4006217")]
        [FieldOffset(Offset = "0x8")]
        [ReadOnly]
        public NativeArray<RaycastHit> semiResults;

        [Token(Token = "0x4006218")]
        [FieldOffset(Offset = "0x18")]
        [WriteOnly]
        public NativeArray<RaycastHit> results;

        [Token(Token = "0x6006A20")]
        [Address(RVA = "0x212F780", Offset = "0x212E180", VA = "0x18212F780", Slot = "4")]
        public void Execute()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A20 token=0x6006A20 RVA=0x212F780");
        }
    }

    [Token(Token = "0x2000FB6")]
    private struct RestoreDistancesJob : IJob
    {
        [Token(Token = "0x4006219")]
        [FieldOffset(Offset = "0x0")]
        public int maxHits;

        [Token(Token = "0x400621A")]
        [FieldOffset(Offset = "0x8")]
        public NativeArray<SpherecastCommand> spherecastCommands;

        [Token(Token = "0x400621B")]
        [FieldOffset(Offset = "0x18")]
        public NativeArray<RaycastHit> spherecastHits;

        [Token(Token = "0x6006A21")]
        [Address(RVA = "0x2130830", Offset = "0x212F230", VA = "0x182130830", Slot = "4")]
        public void Execute()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A21 token=0x6006A21 RVA=0x2130830");
        }
    }

    [Token(Token = "0x400620E")]
    [FieldOffset(Offset = "0x0")]
    private NativeArray<RaycastHit> results;

    [Token(Token = "0x400620F")]
    [FieldOffset(Offset = "0x10")]
    private int maxHits;

    [Token(Token = "0x4006210")]
    [FieldOffset(Offset = "0x18")]
    private NativeArray<RaycastHit>[] semiResults;

    [Token(Token = "0x4006211")]
    [FieldOffset(Offset = "0x20")]
    private NativeArray<SpherecastCommand>[] semiCommands;

    [Token(Token = "0x1700104F")]
    public int MaxHits
    {
        [Token(Token = "0x6006A1B")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A1B token=0x6006A1B RVA=0x804E20"); }
    }

    [Token(Token = "0x6006A1C")]
    [Address(RVA = "0x212F9B0", Offset = "0x212E3B0", VA = "0x18212F9B0")]
    public SpherecastAllCommand(NativeArray<SpherecastCommand> commands, NativeArray<RaycastHit> results, int maxHits)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A1C token=0x6006A1C RVA=0x212F9B0");
    }

    [Token(Token = "0x6006A1D")]
    [Address(RVA = "0x212FED0", Offset = "0x212E8D0", VA = "0x18212FED0")]
    public JobHandle Schedule(JobHandle dependency)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A1D token=0x6006A1D RVA=0x212FED0");
    }

    [Token(Token = "0x6006A1E")]
    [Address(RVA = "0x21302C0", Offset = "0x212ECC0", VA = "0x1821302C0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A1E token=0x6006A1E RVA=0x21302C0");
    }
}
