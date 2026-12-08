// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Effects;

[Token(Token = "0x200111D")]
public abstract class AudioEQFilterBase : MonoBehaviour, IAudioEQFilter, IManualUpdated
{
    [Token(Token = "0x40068D0")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    protected float lerpSpeed;

    [Token(Token = "0x40068D1")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    protected float shelfFilterQ;

    [Token(Token = "0x40068D2")]
    [FieldOffset(Offset = "0x28")]
    protected float _targetHpf;

    [Token(Token = "0x40068D3")]
    [FieldOffset(Offset = "0x2C")]
    protected float _targetLpf;

    [Token(Token = "0x40068D4")]
    [FieldOffset(Offset = "0x30")]
    protected float _targetHpfQ;

    [Token(Token = "0x40068D5")]
    [FieldOffset(Offset = "0x34")]
    protected float _targetLpfQ;

    [Token(Token = "0x40068D6")]
    [FieldOffset(Offset = "0x38")]
    protected float _currentHpf;

    [Token(Token = "0x40068D7")]
    [FieldOffset(Offset = "0x3C")]
    protected float _currentLpf;

    [Token(Token = "0x40068D8")]
    [FieldOffset(Offset = "0x40")]
    protected float _currentHpfQ;

    [Token(Token = "0x40068D9")]
    [FieldOffset(Offset = "0x44")]
    protected float _currentLpfQ;

    [Token(Token = "0x40068DA")]
    [FieldOffset(Offset = "0x48")]
    protected bool _isInitialized;

    [Token(Token = "0x40068DB")]
    [FieldOffset(Offset = "0x49")]
    protected bool _highPassEnabled;

    [Token(Token = "0x40068DC")]
    [FieldOffset(Offset = "0x4A")]
    protected bool _lowPassEnabled;

    [Token(Token = "0x60070BA")]
    [Address(RVA = "0x21C8BE0", Offset = "0x21C75E0", VA = "0x1821C8BE0", Slot = "4")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070BA token=0x60070BA RVA=0x21C8BE0");
    }

    [Token(Token = "0x60070BB")]
    [Address(RVA = "0x21C8C90", Offset = "0x21C7690", VA = "0x1821C8C90", Slot = "5")]
    public void SetTargetLowPassSettings(float targetFrequency, float targetQ, bool applyImmediately = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070BB token=0x60070BB RVA=0x21C8C90");
    }

    [Token(Token = "0x60070BC")]
    [Address(RVA = "0x21C8DA0", Offset = "0x21C77A0", VA = "0x1821C8DA0", Slot = "6")]
    public void SetTargetHighPassSettings(float targetFrequency, float targetQ, bool applyImmediately = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070BC token=0x60070BC RVA=0x21C8DA0");
    }

    [Token(Token = "0x60070BD")]
    [Address(RVA = "0x21C8EB0", Offset = "0x21C78B0", VA = "0x1821C8EB0")]
    private void ApplyCurrentValues(bool forced = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070BD token=0x60070BD RVA=0x21C8EB0");
    }

    [Token(Token = "0x60070BE")]
    [Address(RVA = "0x21C8F20", Offset = "0x21C7920", VA = "0x1821C8F20", Slot = "7")]
    public void ResetValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070BE token=0x60070BE RVA=0x21C8F20");
    }

    [Token(Token = "0x60070BF")]
    [Address(RVA = "0x21C8FA0", Offset = "0x21C79A0", VA = "0x1821C8FA0", Slot = "8")]
    public void SetActiveHighPass(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070BF token=0x60070BF RVA=0x21C8FA0");
    }

    [Token(Token = "0x60070C0")]
    [Address(RVA = "0x21C8FC0", Offset = "0x21C79C0", VA = "0x1821C8FC0", Slot = "9")]
    public void SetActiveLowPass(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070C0 token=0x60070C0 RVA=0x21C8FC0");
    }

    [Token(Token = "0x60070C1")]
    [Address(RVA = "0x1E38E20", Offset = "0x1E37820", VA = "0x181E38E20", Slot = "11")]
    public void SetActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070C1 token=0x60070C1 RVA=0x1E38E20");
    }

    [Token(Token = "0x60070C2")]
    [Address(RVA = "0x21C8FE0", Offset = "0x21C79E0", VA = "0x1821C8FE0", Slot = "10")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070C2 token=0x60070C2 RVA=0x21C8FE0");
    }

    [Token(Token = "0x60070C3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected virtual void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070C3 token=0x60070C3 RVA=0x6C2000");
    }

    [Token(Token = "0x60070C4")]
    protected abstract void InitializeComponents();

    [Token(Token = "0x60070C5")]
    protected abstract void ApplyHighPass(float frequency, float q);

    [Token(Token = "0x60070C6")]
    protected abstract void ApplyLowPass(float frequency, float q);

    [Token(Token = "0x60070C7")]
    protected abstract void OnHighPassEnabled(bool targetState);

    [Token(Token = "0x60070C8")]
    protected abstract void OnLowPassEnabled(bool targetState);

    [Token(Token = "0x60070C9")]
    protected abstract void OnSetActive(bool active);

    [Token(Token = "0x60070CA")]
    [Address(RVA = "0x21C8B80", Offset = "0x21C7580", VA = "0x1821C8B80")]
    protected AudioEQFilterBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070CA token=0x60070CA RVA=0x21C8B80");
    }
}
