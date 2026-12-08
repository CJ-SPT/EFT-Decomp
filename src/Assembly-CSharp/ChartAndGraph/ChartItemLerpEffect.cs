// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Token(Token = "0x2001665")]
public abstract class ChartItemLerpEffect : ChartItemEffect
{
    [Token(Token = "0x400864D")]
    private const int NoOp = 0;

    [Token(Token = "0x400864E")]
    private const int GrowOp = 1;

    [Token(Token = "0x400864F")]
    private const int ShrinkOp = 2;

    [Token(Token = "0x4008650")]
    private const int GrowShrinkOp = 3;

    [Token(Token = "0x4008651")]
    [FieldOffset(Offset = "0x38")]
    public float TimeScale;

    [Token(Token = "0x4008652")]
    [FieldOffset(Offset = "0x40")]
    public AnimationCurve GrowEaseFunction;

    [Token(Token = "0x4008653")]
    [FieldOffset(Offset = "0x48")]
    public AnimationCurve ShrinkEaseFunction;

    [Token(Token = "0x4008654")]
    [FieldOffset(Offset = "0x50")]
    private float mStartTime;

    [Token(Token = "0x4008655")]
    [FieldOffset(Offset = "0x54")]
    private float mStartValue;

    [Token(Token = "0x4008656")]
    [FieldOffset(Offset = "0x58")]
    private int Operation;

    [Token(Token = "0x4008657")]
    [FieldOffset(Offset = "0x5C")]
    private bool mDeactivateOnEnd;

    [Token(Token = "0x6009060")]
    [Address(RVA = "0x24A0E90", Offset = "0x249F890", VA = "0x1824A0E90", Slot = "6")]
    protected override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009060 token=0x6009060 RVA=0x24A0E90");
    }

    [Token(Token = "0x6009061")]
    [Address(RVA = "0x24A0EC0", Offset = "0x249F8C0", VA = "0x1824A0EC0")]
    public void GrowAndShrink()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009061 token=0x6009061 RVA=0x24A0EC0");
    }

    [Token(Token = "0x6009062")]
    [Address(RVA = "0x24A0F60", Offset = "0x249F960", VA = "0x1824A0F60")]
    public bool CheckAnimationEnded(float time, AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009062 token=0x6009062 RVA=0x24A0F60");
    }

    [Token(Token = "0x6009063")]
    [Address(RVA = "0x24A0730", Offset = "0x249F130", VA = "0x1824A0730")]
    private void FixEaseFunction(AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009063 token=0x6009063 RVA=0x24A0730");
    }

    [Token(Token = "0x6009064")]
    protected abstract void ApplyLerp(float value);

    [Token(Token = "0x6009065")]
    protected abstract float GetStartValue();

    [Token(Token = "0x6009066")]
    [Address(RVA = "0x24A10F0", Offset = "0x249FAF0", VA = "0x1824A10F0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009066 token=0x6009066 RVA=0x24A10F0");
    }

    [Token(Token = "0x6009067")]
    [Address(RVA = "0x24A1470", Offset = "0x249FE70", VA = "0x1824A1470", Slot = "9")]
    public override void TriggerOut(bool deactivateOnEnd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009067 token=0x6009067 RVA=0x24A1470");
    }

    [Token(Token = "0x6009068")]
    [Address(RVA = "0x24A1480", Offset = "0x249FE80", VA = "0x1824A1480", Slot = "8")]
    public override void TriggerIn(bool deactivateOnEnd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009068 token=0x6009068 RVA=0x24A1480");
    }

    [Token(Token = "0x6009069")]
    [Address(RVA = "0x24A1490", Offset = "0x249FE90", VA = "0x1824A1490")]
    public void Grow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009069 token=0x6009069 RVA=0x24A1490");
    }

    [Token(Token = "0x600906A")]
    [Address(RVA = "0x24A1530", Offset = "0x249FF30", VA = "0x1824A1530")]
    public void Shrink()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600906A token=0x600906A RVA=0x24A1530");
    }

    [Token(Token = "0x600906B")]
    [Address(RVA = "0x24A15D0", Offset = "0x249FFD0", VA = "0x1824A15D0")]
    protected ChartItemLerpEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600906B token=0x600906B RVA=0x24A15D0");
    }
}
