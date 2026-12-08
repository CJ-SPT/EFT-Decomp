// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Jobs;
using UnityEngine;

[Token(Token = "0x2000D12")]
public sealed class WaitForJobCompleted : CustomYieldInstruction
{
    [Token(Token = "0x4004D08")]
    [FieldOffset(Offset = "0x10")]
    private readonly bool _isUsingTempJobAllocator;

    [Token(Token = "0x4004D09")]
    [FieldOffset(Offset = "0x14")]
    private readonly int _forceJobCompletionFrameCount;

    [Token(Token = "0x4004D0A")]
    [FieldOffset(Offset = "0x18")]
    private JobHandle _jobHandle;

    [Token(Token = "0x17000D7C")]
    public override bool keepWaiting
    {
        [Token(Token = "0x6005989")]
        [Address(RVA = "0x1F41C10", Offset = "0x1F40610", VA = "0x181F41C10", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005989 token=0x6005989 RVA=0x1F41C10"); }
    }

    [Token(Token = "0x600598A")]
    [Address(RVA = "0x1F41CC0", Offset = "0x1F406C0", VA = "0x181F41CC0")]
    public WaitForJobCompleted(JobHandle jobHandle, bool isUsingTempJobAllocator = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600598A token=0x600598A RVA=0x1F41CC0");
    }
}
