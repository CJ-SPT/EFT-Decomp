// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Token(Token = "0x2001664")]
internal class ChartItemGrowEffect : ChartItemEffect
{
    [Token(Token = "0x400863F")]
    private const int NoOp = 0;

    [Token(Token = "0x4008640")]
    private const int GrowOp = 1;

    [Token(Token = "0x4008641")]
    private const int ShrinkOp = 2;

    [Token(Token = "0x4008642")]
    private const int GrowShrinkOp = 3;

    [Token(Token = "0x4008643")]
    [FieldOffset(Offset = "0x38")]
    public float GrowMultiplier;

    [Token(Token = "0x4008644")]
    [FieldOffset(Offset = "0x3C")]
    public bool VerticalOnly;

    [Token(Token = "0x4008645")]
    [FieldOffset(Offset = "0x40")]
    public float TimeScale;

    [Token(Token = "0x4008646")]
    [FieldOffset(Offset = "0x48")]
    public AnimationCurve GrowEaseFunction;

    [Token(Token = "0x4008647")]
    [FieldOffset(Offset = "0x50")]
    public AnimationCurve ShrinkEaseFunction;

    [Token(Token = "0x4008648")]
    [FieldOffset(Offset = "0x58")]
    private float mScaleMultiplier;

    [Token(Token = "0x4008649")]
    [FieldOffset(Offset = "0x5C")]
    private float mStartTime;

    [Token(Token = "0x400864A")]
    [FieldOffset(Offset = "0x60")]
    private float mStartValue;

    [Token(Token = "0x400864B")]
    [FieldOffset(Offset = "0x64")]
    private int Operation;

    [Token(Token = "0x400864C")]
    [FieldOffset(Offset = "0x68")]
    private bool mDeactivateOnEnd;

    [Token(Token = "0x17001529")]
    internal override Vector3 ScaleMultiplier
    {
        [Token(Token = "0x6009054")]
        [Address(RVA = "0x24A0500", Offset = "0x249EF00", VA = "0x1824A0500", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009054 token=0x6009054 RVA=0x24A0500"); }
    }

    [Token(Token = "0x1700152A")]
    internal override Quaternion Rotation
    {
        [Token(Token = "0x6009055")]
        [Address(RVA = "0x6E3CF0", Offset = "0x6E26F0", VA = "0x1806E3CF0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009055 token=0x6009055 RVA=0x6E3CF0"); }
    }

    [Token(Token = "0x1700152B")]
    internal override Vector3 Translation
    {
        [Token(Token = "0x6009056")]
        [Address(RVA = "0x6E30E0", Offset = "0x6E1AE0", VA = "0x1806E30E0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009056 token=0x6009056 RVA=0x6E30E0"); }
    }

    [Token(Token = "0x6009057")]
    [Address(RVA = "0x24A0540", Offset = "0x249EF40", VA = "0x1824A0540")]
    public void GrowAndShrink()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009057 token=0x6009057 RVA=0x24A0540");
    }

    [Token(Token = "0x6009058")]
    [Address(RVA = "0x24A05A0", Offset = "0x249EFA0", VA = "0x1824A05A0")]
    public bool CheckAnimationEnded(float time, AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009058 token=0x6009058 RVA=0x24A05A0");
    }

    [Token(Token = "0x6009059")]
    [Address(RVA = "0x24A0730", Offset = "0x249F130", VA = "0x1824A0730")]
    private void FixEaseFunction(AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009059 token=0x6009059 RVA=0x24A0730");
    }

    [Token(Token = "0x600905A")]
    [Address(RVA = "0x24A0810", Offset = "0x249F210", VA = "0x1824A0810")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600905A token=0x600905A RVA=0x24A0810");
    }

    [Token(Token = "0x600905B")]
    [Address(RVA = "0x24A0B90", Offset = "0x249F590", VA = "0x1824A0B90", Slot = "9")]
    public override void TriggerOut(bool deactivateOnEnd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600905B token=0x600905B RVA=0x24A0B90");
    }

    [Token(Token = "0x600905C")]
    [Address(RVA = "0x24A0C00", Offset = "0x249F600", VA = "0x1824A0C00", Slot = "8")]
    public override void TriggerIn(bool deactivateOnEnd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600905C token=0x600905C RVA=0x24A0C00");
    }

    [Token(Token = "0x600905D")]
    [Address(RVA = "0x24A0C70", Offset = "0x249F670", VA = "0x1824A0C70")]
    public void Grow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600905D token=0x600905D RVA=0x24A0C70");
    }

    [Token(Token = "0x600905E")]
    [Address(RVA = "0x24A0CD0", Offset = "0x249F6D0", VA = "0x1824A0CD0")]
    public void Shrink()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600905E token=0x600905E RVA=0x24A0CD0");
    }

    [Token(Token = "0x600905F")]
    [Address(RVA = "0x24A0D30", Offset = "0x249F730", VA = "0x1824A0D30")]
    public ChartItemGrowEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600905F token=0x600905F RVA=0x24A0D30");
    }
}
