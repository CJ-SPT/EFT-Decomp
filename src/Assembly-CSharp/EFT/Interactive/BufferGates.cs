// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20034EE")]
public class BufferGates : Switch
{
    [Token(Token = "0x4010F21")]
    [FieldOffset(Offset = "0x230")]
    [SerializeField]
    private AnimationCurve _gatesMovementCurve;

    [Token(Token = "0x4010F22")]
    [FieldOffset(Offset = "0x238")]
    [SerializeField]
    private AnimationCurve _gatesCloseMovementCurve;

    [Token(Token = "0x4010F23")]
    [FieldOffset(Offset = "0x240")]
    [SerializeField]
    private GameObjectsToggleByDistance gatePartsDisabler;

    [Token(Token = "0x4010F24")]
    [FieldOffset(Offset = "0x248")]
    [SerializeField]
    private AudioClip _gatesOpenSound;

    [Token(Token = "0x4010F25")]
    [FieldOffset(Offset = "0x250")]
    [SerializeField]
    private AudioClip _gatesCloseSound;

    [Token(Token = "0x4010F26")]
    [FieldOffset(Offset = "0x258")]
    [SerializeField]
    private float _curveValueOnStartAutoClosing;

    [Token(Token = "0x4010F27")]
    [FieldOffset(Offset = "0x25C")]
    private float currentCurveProgress;

    [Token(Token = "0x4010F28")]
    [FieldOffset(Offset = "0x260")]
    private float _lastCurveProgress;

    [Token(Token = "0x4010F29")]
    [FieldOffset(Offset = "0x264")]
    private bool _gateOpenSoundPlayed;

    [Token(Token = "0x4010F2A")]
    [FieldOffset(Offset = "0x265")]
    private bool _gateCloseSoundPlayed;

    [Token(Token = "0x17003505")]
    internal bool CanForceClose
    {
        [Token(Token = "0x601449B")]
        [Address(RVA = "0x134F530", Offset = "0x134DF30", VA = "0x18134F530")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601449B token=0x601449B RVA=0x134F530"); }
    }

    [Token(Token = "0x601449C")]
    [Address(RVA = "0x134F550", Offset = "0x134DF50", VA = "0x18134F550", Slot = "74")]
    protected override void ProcessAngleAsShift(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601449C token=0x601449C RVA=0x134F550");
    }

    [Token(Token = "0x601449D")]
    [Address(RVA = "0x134F590", Offset = "0x134DF90", VA = "0x18134F590", Slot = "43")]
    protected override void DoorStateChanged(EDoorState newState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601449D token=0x601449D RVA=0x134F590");
    }

    [Token(Token = "0x601449E")]
    [Address(RVA = "0x134F6F0", Offset = "0x134E0F0", VA = "0x18134F6F0", Slot = "54")]
    protected override void InitializeSmoothOpenInteraction(EDoorState state, bool confirmed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601449E token=0x601449E RVA=0x134F6F0");
    }

    [Token(Token = "0x601449F")]
    [Address(RVA = "0x134E8E0", Offset = "0x134D2E0", VA = "0x18134E8E0", Slot = "53")]
    protected override bool CanStartInteraction(EDoorState state, bool logFalse = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601449F token=0x601449F RVA=0x134E8E0");
    }

    [Token(Token = "0x60144A0")]
    [Address(RVA = "0x134F7C0", Offset = "0x134E1C0", VA = "0x18134F7C0")]
    private void GatesMovementProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144A0 token=0x60144A0 RVA=0x134F7C0");
    }

    [Token(Token = "0x60144A1")]
    [Address(RVA = "0x134F9E0", Offset = "0x134E3E0", VA = "0x18134F9E0")]
    private void GatesCloseMovementProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144A1 token=0x60144A1 RVA=0x134F9E0");
    }

    [Token(Token = "0x60144A2")]
    [Address(RVA = "0x134FBC0", Offset = "0x134E5C0", VA = "0x18134FBC0")]
    private void TryPlayOpenSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144A2 token=0x60144A2 RVA=0x134FBC0");
    }

    [Token(Token = "0x60144A3")]
    [Address(RVA = "0x134FF10", Offset = "0x134E910", VA = "0x18134FF10")]
    private void TryPlayCloseSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144A3 token=0x60144A3 RVA=0x134FF10");
    }

    [Token(Token = "0x60144A4")]
    [Address(RVA = "0x1350260", Offset = "0x134EC60", VA = "0x181350260")]
    public BufferGates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144A4 token=0x60144A4 RVA=0x1350260");
    }
}
