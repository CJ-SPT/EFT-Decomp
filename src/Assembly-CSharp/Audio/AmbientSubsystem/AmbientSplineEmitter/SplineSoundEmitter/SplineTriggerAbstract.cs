// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter.SplineSoundEmitter;

[Token(Token = "0x20012CB")]
public abstract class SplineTriggerAbstract : MonoBehaviour
{
    [Token(Token = "0x40071E3")]
    [FieldOffset(Offset = "0x20")]
    [Range(0f, 100f)]
    [SerializeField]
    protected int _triggerChance;

    [Token(Token = "0x40071E4")]
    [FieldOffset(Offset = "0x24")]
    [Range(0f, 600f)]
    [SerializeField]
    protected float _cooldown;

    [Token(Token = "0x40071E5")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private bool _triggerOnce;

    [Token(Token = "0x40071E6")]
    [FieldOffset(Offset = "0x2C")]
    private float _nextTime;

    [Token(Token = "0x40071E7")]
    [FieldOffset(Offset = "0x30")]
    private bool _isTriggered;

    [Token(Token = "0x6007A68")]
    [Address(RVA = "0xB5A720", Offset = "0xB59120", VA = "0x180B5A720")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A68 token=0x6007A68 RVA=0xB5A720");
    }

    [Token(Token = "0x6007A69")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    protected virtual void OnAwake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A69 token=0x6007A69 RVA=0x6C2000");
    }

    [Token(Token = "0x6007A6A")]
    [Address(RVA = "0x2268E10", Offset = "0x2267810", VA = "0x182268E10")]
    public void PushTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A6A token=0x6007A6A RVA=0x2268E10");
    }

    [Token(Token = "0x6007A6B")]
    public abstract void OnTriggered();

    [Token(Token = "0x6007A6C")]
    [Address(RVA = "0x2268DB0", Offset = "0x22677B0", VA = "0x182268DB0")]
    protected SplineTriggerAbstract()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A6C token=0x6007A6C RVA=0x2268DB0");
    }
}
