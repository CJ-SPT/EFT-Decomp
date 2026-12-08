// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace FastAnimatorSystem;

[Token(Token = "0x20013EE")]
public sealed class AnimatedState : AbstractAnimatorControllerState
{
    [Token(Token = "0x4007939")]
    [FieldOffset(Offset = "0x70")]
    public readonly AbstractMotion ClipInfo;

    [Token(Token = "0x400793A")]
    [FieldOffset(Offset = "0x78")]
    private readonly bool _cachedLooped;

    [Token(Token = "0x17001301")]
    protected override float RealMotionDuration
    {
        [Token(Token = "0x6008134")]
        [Address(RVA = "0x2333700", Offset = "0x2332100", VA = "0x182333700", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008134 token=0x6008134 RVA=0x2333700"); }
    }

    [Token(Token = "0x17001302")]
    public override bool Loop
    {
        [Token(Token = "0x6008136")]
        [Address(RVA = "0xA8CCC0", Offset = "0xA8B6C0", VA = "0x180A8CCC0", Slot = "8")]
        get
        {
            // Reimplemented token=0x06008136 nativeRVA=0xA8CCC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cachedLooped;
        }
    }

    [Token(Token = "0x6008132")]
    [Address(RVA = "0x23335B0", Offset = "0x2331FB0", VA = "0x1823335B0")]
    public AnimatedState(
        string name,
        int hash,
        List<AnimatorControllerTransition> outTransitions,
        float speedMultiplier,
        AnimatorParameter speedAnimParam,
        AbstractMotion clipInfo
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008132 token=0x6008132 RVA=0x23335B0");
    }

    [Token(Token = "0x6008133")]
    [Address(RVA = "0x2333660", Offset = "0x2332060", VA = "0x182333660")]
    public AnimatedState(string name, int hash, float speedMultiplier, AnimatorParameter speedAnimParam, AbstractMotion clipInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008133 token=0x6008133 RVA=0x2333660");
    }

    [Token(Token = "0x6008135")]
    [Address(RVA = "0x2333720", Offset = "0x2332120", VA = "0x182333720", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008135 token=0x6008135 RVA=0x2333720");
    }
}
