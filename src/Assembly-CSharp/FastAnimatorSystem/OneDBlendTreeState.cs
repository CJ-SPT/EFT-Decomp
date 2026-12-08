// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace FastAnimatorSystem;

[Token(Token = "0x20013EB")]
public sealed class OneDBlendTreeState : AbstractBlendTreeState
{
    [Serializable]
    [Token(Token = "0x20013EC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4007934")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4007935")]
        [FieldOffset(Offset = "0x8")]
        public static Func<AbstractMotion, string> _003C_003E9__14_0;

        [Token(Token = "0x6008127")]
        [Address(RVA = "0x23330A0", Offset = "0x2331AA0", VA = "0x1823330A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008127 token=0x6008127 RVA=0x23330A0");
        }

        [Token(Token = "0x6008128")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008128 token=0x6008128 RVA=0x6C2000");
        }

        [Token(Token = "0x6008129")]
        [Address(RVA = "0x2333140", Offset = "0x2331B40", VA = "0x182333140")]
        internal string _003CGetMotionsNames_003Eb__14_0(AbstractMotion x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008129 token=0x6008129 RVA=0x2333140");
        }
    }

    [Token(Token = "0x4007930")]
    [FieldOffset(Offset = "0x88")]
    private readonly List<AbstractMotion> _blendSettings;

    [Token(Token = "0x4007931")]
    [FieldOffset(Offset = "0x90")]
    private float _cachedMotionDuration;

    [Token(Token = "0x4007932")]
    [FieldOffset(Offset = "0x98")]
    private string _cachedMotionsToString;

    [Token(Token = "0x4007933")]
    [FieldOffset(Offset = "0xA0")]
    private bool _cachedLoop;

    [Token(Token = "0x170012FC")]
    public List<AbstractMotion> BlendSettings
    {
        [Token(Token = "0x6008122")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        get
        {
            // Reimplemented token=0x06008122 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._blendSettings;
        }
    }

    [Token(Token = "0x170012FD")]
    public override bool Loop
    {
        [Token(Token = "0x6008123")]
        [Address(RVA = "0x2332B90", Offset = "0x2331590", VA = "0x182332B90", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008123 token=0x6008123 RVA=0x2332B90"); }
    }

    [Token(Token = "0x170012FE")]
    protected override float RealMotionDuration
    {
        [Token(Token = "0x6008124")]
        [Address(RVA = "0x2332BB0", Offset = "0x23315B0", VA = "0x182332BB0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008124 token=0x6008124 RVA=0x2332BB0"); }
    }

    [Token(Token = "0x600811E")]
    [Address(RVA = "0x2332800", Offset = "0x2331200", VA = "0x182332800")]
    public OneDBlendTreeState(
        string name,
        int hash,
        float speedMultiplier,
        AnimatorParameter speedAnimParam,
        List<AnimatorControllerTransition> outTransitions,
        List<AbstractMotion> blendSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600811E token=0x600811E RVA=0x2332800");
    }

    [Token(Token = "0x600811F")]
    [Address(RVA = "0x23328A0", Offset = "0x23312A0", VA = "0x1823328A0")]
    public OneDBlendTreeState(
        string name,
        int hash,
        float speedMultiplier,
        AnimatorParameter speedAnimParam,
        List<AbstractMotion> blendSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600811F token=0x600811F RVA=0x23328A0");
    }

    [Token(Token = "0x6008120")]
    [Address(RVA = "0x2332930", Offset = "0x2331330", VA = "0x182332930")]
    private void UpdateCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008120 token=0x6008120 RVA=0x2332930");
    }

    [Token(Token = "0x6008121")]
    [Address(RVA = "0x2332AF0", Offset = "0x23314F0", VA = "0x182332AF0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008121 token=0x6008121 RVA=0x2332AF0");
    }

    [Token(Token = "0x6008125")]
    [Address(RVA = "0x2332BF0", Offset = "0x23315F0", VA = "0x182332BF0")]
    private string GetMotionsNames()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008125 token=0x6008125 RVA=0x2332BF0");
    }

    [Token(Token = "0x6008126")]
    [Address(RVA = "0x2332F40", Offset = "0x2331940", VA = "0x182332F40", Slot = "5")]
    protected override void Dispose(bool disposing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008126 token=0x6008126 RVA=0x2332F40");
    }
}
