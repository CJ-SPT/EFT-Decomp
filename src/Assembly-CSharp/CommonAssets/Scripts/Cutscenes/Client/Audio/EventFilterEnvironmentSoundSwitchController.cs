// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Cutscenes.Client.Audio;

[Token(Token = "0x20015F9")]
public class EventFilterEnvironmentSoundSwitchController : EnvironmentSoundSwitchControllerBase
{
    [Serializable]
    [Token(Token = "0x20015FA")]
    private struct EnvironmentConfig
    {
        [Token(Token = "0x40083EB")]
        [FieldOffset(Offset = "0x0")]
        public BaseEventFilter eventFilter;

        [Token(Token = "0x40083EC")]
        [FieldOffset(Offset = "0x8")]
        public EEnvironmentAction targetAction;

        [Token(Token = "0x40083ED")]
        [FieldOffset(Offset = "0xC")]
        public bool enabledHeadphones;
    }

    [Token(Token = "0x40083E9")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private EnvironmentConfig[] _ambientConfigs;

    [Token(Token = "0x40083EA")]
    [FieldOffset(Offset = "0x58")]
    private readonly Dictionary<Type, EnvironmentConfig> _configsByEventFilterType;

    [Token(Token = "0x6008D99")]
    [Address(RVA = "0x2473900", Offset = "0x2472300", VA = "0x182473900", Slot = "7")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D99 token=0x6008D99 RVA=0x2473900");
    }

    [Token(Token = "0x6008D9A")]
    [Address(RVA = "0x2473B10", Offset = "0x2472510", VA = "0x182473B10")]
    private void ValidateConfigs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D9A token=0x6008D9A RVA=0x2473B10");
    }

    [Token(Token = "0x6008D9B")]
    [Address(RVA = "0x2473E10", Offset = "0x2472810", VA = "0x182473E10")]
    private void EventFilterOnOnFilterPassed(BaseEventFilter eventFilter, BaseEvent eventToReact)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D9B token=0x6008D9B RVA=0x2473E10");
    }

    [Token(Token = "0x6008D9C")]
    [Address(RVA = "0x2473F80", Offset = "0x2472980", VA = "0x182473F80")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D9C token=0x6008D9C RVA=0x2473F80");
    }

    [Token(Token = "0x6008D9D")]
    [Address(RVA = "0x24742E0", Offset = "0x2472CE0", VA = "0x1824742E0")]
    public EventFilterEnvironmentSoundSwitchController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D9D token=0x6008D9D RVA=0x24742E0");
    }
}
