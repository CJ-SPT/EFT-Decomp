// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.AmbientSubsystem;
using Audio.AmbientSubsystem.AmbientSplineEmitter;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Cutscenes.Client.Audio;

[Token(Token = "0x20015F1")]
public class BackgroundSoundBetweenCutscenesController : MonoBehaviour
{
    [Token(Token = "0x40083CC")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private BaseEventFilter _playSoundFilter;

    [Token(Token = "0x40083CD")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private BaseEventFilter _stopSoundFilter;

    [Token(Token = "0x40083CE")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AmbientSoundPlayerGroup[] _ambientGroups;

    [Token(Token = "0x40083CF")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AmbientSplineEmitterController[] _splineEmittersControllers;

    [Token(Token = "0x40083D0")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private bool _disableAfterPlay;

    [Token(Token = "0x6008D7C")]
    [Address(RVA = "0x24701C0", Offset = "0x246EBC0", VA = "0x1824701C0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D7C token=0x6008D7C RVA=0x24701C0");
    }

    [Token(Token = "0x6008D7D")]
    [Address(RVA = "0x24703F0", Offset = "0x246EDF0", VA = "0x1824703F0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D7D token=0x6008D7D RVA=0x24703F0");
    }

    [Token(Token = "0x6008D7E")]
    [Address(RVA = "0x2470560", Offset = "0x246EF60", VA = "0x182470560")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D7E token=0x6008D7E RVA=0x2470560");
    }

    [Token(Token = "0x6008D7F")]
    [Address(RVA = "0x2470720", Offset = "0x246F120", VA = "0x182470720")]
    private void EventFilterPlaySoundHandler(BaseEventFilter baseEventFilter, BaseEvent baseEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D7F token=0x6008D7F RVA=0x2470720");
    }

    [Token(Token = "0x6008D80")]
    [Address(RVA = "0x2470970", Offset = "0x246F370", VA = "0x182470970")]
    private void EventFilterStopSoundHandler(BaseEventFilter baseEventFilter, BaseEvent baseEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D80 token=0x6008D80 RVA=0x2470970");
    }

    [Token(Token = "0x6008D81")]
    [Address(RVA = "0x2470B60", Offset = "0x246F560", VA = "0x182470B60")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D81 token=0x6008D81 RVA=0x2470B60");
    }

    [Token(Token = "0x6008D82")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public BackgroundSoundBetweenCutscenesController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D82 token=0x6008D82 RVA=0x6C3700");
    }
}
