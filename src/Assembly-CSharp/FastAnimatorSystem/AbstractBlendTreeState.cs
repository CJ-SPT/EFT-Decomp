// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AnimationSystem.RootMotionTable;
using Il2CppDummyDll;

namespace FastAnimatorSystem;

[Token(Token = "0x20013ED")]
public abstract class AbstractBlendTreeState : AbstractAnimatorControllerState
{
    [Token(Token = "0x4007936")]
    [FieldOffset(Offset = "0x70")]
    protected bool _hasComputedNode;

    [Token(Token = "0x4007937")]
    [FieldOffset(Offset = "0x78")]
    private FastAnimatorProcessor.FastAnimatorCache _parametersCache;

    [Token(Token = "0x4007938")]
    [FieldOffset(Offset = "0x80")]
    private ComputedNode _computedNode;

    [Token(Token = "0x170012FF")]
    protected override float RealMotionDuration
    {
        [Token(Token = "0x600812A")]
        [Address(RVA = "0x2333220", Offset = "0x2331C20", VA = "0x182333220", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600812A token=0x600812A RVA=0x2333220"); }
    }

    [Token(Token = "0x17001300")]
    public override bool Loop
    {
        [Token(Token = "0x600812B")]
        [Address(RVA = "0x2333250", Offset = "0x2331C50", VA = "0x182333250", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600812B token=0x600812B RVA=0x2333250"); }
    }

    [Token(Token = "0x600812C")]
    [Address(RVA = "0x2333270", Offset = "0x2331C70", VA = "0x182333270")]
    protected AbstractBlendTreeState(
        string name,
        int hash,
        float speedMultiplier,
        AnimatorParameter speedAnimParam,
        List<AnimatorControllerTransition> outTransitions
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600812C token=0x600812C RVA=0x2333270");
    }

    [Token(Token = "0x600812D")]
    [Address(RVA = "0x23332A0", Offset = "0x2331CA0", VA = "0x1823332A0")]
    protected AbstractBlendTreeState(string name, int hash, float speedMultiplier, AnimatorParameter speedAnimParam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600812D token=0x600812D RVA=0x23332A0");
    }

    [Token(Token = "0x600812E")]
    [Address(RVA = "0x23332B0", Offset = "0x2331CB0", VA = "0x1823332B0")]
    public void InitParametersCacheAndRootMotionTable(IParametersCache parametersCache, ComputedNode computedNode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600812E token=0x600812E RVA=0x23332B0");
    }

    [Token(Token = "0x600812F")]
    [Address(RVA = "0x2333440", Offset = "0x2331E40", VA = "0x182333440", Slot = "5")]
    protected override void Dispose(bool disposing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600812F token=0x600812F RVA=0x2333440");
    }

    [Token(Token = "0x6008130")]
    [Address(RVA = "0x2333500", Offset = "0x2331F00", VA = "0x182333500")]
    [CompilerGenerated]
    private void _003CInitParametersCacheAndRootMotionTable_003Eb__9_0(int parameterHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008130 token=0x6008130 RVA=0x2333500");
    }

    [Token(Token = "0x6008131")]
    [Address(RVA = "0x2333540", Offset = "0x2331F40", VA = "0x182333540")]
    [CompilerGenerated]
    private void _003CDispose_003Eb__10_0(int parameterHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008131 token=0x6008131 RVA=0x2333540");
    }
}
