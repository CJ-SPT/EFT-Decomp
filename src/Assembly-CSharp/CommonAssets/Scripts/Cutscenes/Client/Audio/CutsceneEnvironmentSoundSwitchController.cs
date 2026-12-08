// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using CommonAssets.Scripts.GlobalEventsSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Cutscenes.Client.Audio;

[Token(Token = "0x20015F5")]
public class CutsceneEnvironmentSoundSwitchController : EnvironmentSoundSwitchControllerBase
{
    [Serializable]
    [Token(Token = "0x20015F6")]
    private struct EnvironmentConfig
    {
        [Token(Token = "0x40083DA")]
        [FieldOffset(Offset = "0x0")]
        public string signalID;

        [Token(Token = "0x40083DB")]
        [FieldOffset(Offset = "0x8")]
        public EEnvironmentAction targetAction;

        [Token(Token = "0x40083DC")]
        [FieldOffset(Offset = "0xC")]
        public bool enabledHeadphones;
    }

    [Token(Token = "0x40083D8")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private EnvironmentConfig[] _ambientConfigs;

    [Token(Token = "0x40083D9")]
    [FieldOffset(Offset = "0x58")]
    private Action _unsubOnDestroy;

    [Token(Token = "0x6008D8D")]
    [Address(RVA = "0x2472FE0", Offset = "0x24719E0", VA = "0x182472FE0", Slot = "7")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D8D token=0x6008D8D RVA=0x2472FE0");
    }

    [Token(Token = "0x6008D8E")]
    [Address(RVA = "0x24732A0", Offset = "0x2471CA0", VA = "0x1824732A0")]
    private void TimelineSignalEmitEventHandler(TimelineSignalEmitEvent emitEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D8E token=0x6008D8E RVA=0x24732A0");
    }

    [Token(Token = "0x6008D8F")]
    [Address(RVA = "0x24733B0", Offset = "0x2471DB0", VA = "0x1824733B0")]
    private void ResetFilterPassedHandler(CutSceneEndEvent cutSceneEndEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D8F token=0x6008D8F RVA=0x24733B0");
    }

    [Token(Token = "0x6008D90")]
    [Address(RVA = "0x2473400", Offset = "0x2471E00", VA = "0x182473400")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D90 token=0x6008D90 RVA=0x2473400");
    }

    [Token(Token = "0x6008D91")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public CutsceneEnvironmentSoundSwitchController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D91 token=0x6008D91 RVA=0x6C3700");
    }
}
