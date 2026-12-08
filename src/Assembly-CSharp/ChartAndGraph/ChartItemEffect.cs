// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Token(Token = "0x2001661")]
public abstract class ChartItemEffect : MonoBehaviour
{
    [Token(Token = "0x4008637")]
    [FieldOffset(Offset = "0x20")]
    internal int LineTag;

    [Token(Token = "0x4008638")]
    [FieldOffset(Offset = "0x28")]
    private CharItemEffectController mController;

    [Token(Token = "0x4008639")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<ChartItemEffect> m_Deactivate;

    [Token(Token = "0x17001523")]
    protected CharItemEffectController Controller
    {
        [Token(Token = "0x6009036")]
        [Address(RVA = "0x249FB80", Offset = "0x249E580", VA = "0x18249FB80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009036 token=0x6009036 RVA=0x249FB80"); }
    }

    [Token(Token = "0x17001524")]
    internal abstract Vector3 ScaleMultiplier
    {
        [Token(Token = "0x6009042")]
        get;
    }

    [Token(Token = "0x17001525")]
    internal abstract Quaternion Rotation
    {
        [Token(Token = "0x6009043")]
        get;
    }

    [Token(Token = "0x17001526")]
    internal abstract Vector3 Translation
    {
        [Token(Token = "0x6009044")]
        get;
    }

    [Token(Token = "0x14000173")]
    public event Action<ChartItemEffect> Deactivate
    {
        [Token(Token = "0x6009037")]
        [Address(RVA = "0x249FDF0", Offset = "0x249E7F0", VA = "0x18249FDF0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009037 token=0x6009037 RVA=0x249FDF0"); }
        [Token(Token = "0x6009038")]
        [Address(RVA = "0x249FF00", Offset = "0x249E900", VA = "0x18249FF00")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009038 token=0x6009038 RVA=0x249FF00"); }
    }

    [Token(Token = "0x6009039")]
    [Address(RVA = "0x24A0010", Offset = "0x249EA10", VA = "0x1824A0010")]
    protected void RaiseDeactivated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009039 token=0x6009039 RVA=0x24A0010");
    }

    [Token(Token = "0x600903A")]
    [Address(RVA = "0x24A0030", Offset = "0x249EA30", VA = "0x1824A0030")]
    private void Register()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600903A token=0x600903A RVA=0x24A0030");
    }

    [Token(Token = "0x600903B")]
    [Address(RVA = "0x24A01D0", Offset = "0x249EBD0", VA = "0x1824A01D0")]
    private void Unregister()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600903B token=0x600903B RVA=0x24A01D0");
    }

    [Token(Token = "0x600903C")]
    [Address(RVA = "0x24A0320", Offset = "0x249ED20", VA = "0x1824A0320", Slot = "4")]
    protected virtual void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600903C token=0x600903C RVA=0x24A0320");
    }

    [Token(Token = "0x600903D")]
    [Address(RVA = "0x24A0330", Offset = "0x249ED30", VA = "0x1824A0330", Slot = "5")]
    protected virtual void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600903D token=0x600903D RVA=0x24A0330");
    }

    [Token(Token = "0x600903E")]
    [Address(RVA = "0x24A0330", Offset = "0x249ED30", VA = "0x1824A0330", Slot = "6")]
    protected virtual void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600903E token=0x600903E RVA=0x24A0330");
    }

    [Token(Token = "0x600903F")]
    [Address(RVA = "0x24A0320", Offset = "0x249ED20", VA = "0x1824A0320", Slot = "7")]
    protected virtual void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600903F token=0x600903F RVA=0x24A0320");
    }

    [Token(Token = "0x6009040")]
    public abstract void TriggerIn(bool deactivateOnEnd);

    [Token(Token = "0x6009041")]
    public abstract void TriggerOut(bool deactivateOnEnd);

    [Token(Token = "0x6009045")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected ChartItemEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009045 token=0x6009045 RVA=0x6C3700");
    }
}
