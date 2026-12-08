// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.AmbientSubsystem.Data;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001239")]
public class AmbientSoundPlayerGroupController : MonoBehaviour
{
    [Token(Token = "0x4006F4B")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<AmbientSoundPlayerGroup> _dayGroup;

    [Token(Token = "0x4006F4C")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private List<AmbientSoundPlayerGroup> _nightGroup;

    [Token(Token = "0x4006F4D")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<EDayTime, List<AmbientSoundPlayerGroup>> _groupsByDayTime;

    [Token(Token = "0x4006F4E")]
    [FieldOffset(Offset = "0x38")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x6007752")]
    [Address(RVA = "0x2239130", Offset = "0x2237B30", VA = "0x182239130")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007752 token=0x6007752 RVA=0x2239130");
    }

    [Token(Token = "0x6007753")]
    [Address(RVA = "0x2239330", Offset = "0x2237D30", VA = "0x182239330")]
    private void OnDayTimeBlendChange(DayTimeSoundBlendEvent blendEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007753 token=0x6007753 RVA=0x2239330");
    }

    [Token(Token = "0x6007754")]
    [Address(RVA = "0x2239380", Offset = "0x2237D80", VA = "0x182239380")]
    private void ActivateGroups(EDayTime dayTime, EDayTimeBlendState blendState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007754 token=0x6007754 RVA=0x2239380");
    }

    [Token(Token = "0x6007755")]
    [Address(RVA = "0x2239720", Offset = "0x2238120", VA = "0x182239720")]
    private bool GetGroupNewActiveStatus(EDayTime targetDayTime, EDayTimeBlendState blendState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007755 token=0x6007755 RVA=0x2239720");
    }

    [Token(Token = "0x6007756")]
    [Address(RVA = "0x14884B0", Offset = "0x1486EB0", VA = "0x1814884B0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007756 token=0x6007756 RVA=0x14884B0");
    }

    [Token(Token = "0x6007757")]
    [Address(RVA = "0x2239820", Offset = "0x2238220", VA = "0x182239820")]
    public AmbientSoundPlayerGroupController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007757 token=0x6007757 RVA=0x2239820");
    }
}
