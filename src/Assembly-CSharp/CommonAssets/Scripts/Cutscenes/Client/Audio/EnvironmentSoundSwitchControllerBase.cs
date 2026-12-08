// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using CommonAssets.Scripts.Game.GameTriggers.Handlers;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Cutscenes.Client.Audio;

[Token(Token = "0x20015F8")]
public abstract class EnvironmentSoundSwitchControllerBase : HandlerStateBase
{
    [Token(Token = "0x40083E1")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    protected SpatialAudioRoom _fakeOutdoorRoom;

    [Token(Token = "0x40083E2")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    protected SpatialAudioRoom _fakeIndoorRoom;

    [Token(Token = "0x40083E3")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    protected float _transitionTime;

    [Token(Token = "0x40083E4")]
    [FieldOffset(Offset = "0x38")]
    private SoundSwitcher _soundSwitcher;

    [Token(Token = "0x40083E5")]
    [FieldOffset(Offset = "0x40")]
    private EEnvironmentAction _lastAction;

    [Token(Token = "0x40083E6")]
    [FieldOffset(Offset = "0x44")]
    private bool _lastEnabledHeadphones;

    [Token(Token = "0x40083E7")]
    [FieldOffset(Offset = "0x45")]
    private bool _hasSavedState;

    [Token(Token = "0x40083E8")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private new Action<bool> m_StateChanged;

    [Token(Token = "0x14000167")]
    public override event Action<bool> StateChanged
    {
        [Token(Token = "0x6008D92")]
        [Address(RVA = "0x2473480", Offset = "0x2471E80", VA = "0x182473480", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D92 token=0x6008D92 RVA=0x2473480"); }
        [Token(Token = "0x6008D93")]
        [Address(RVA = "0x2473590", Offset = "0x2471F90", VA = "0x182473590", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D93 token=0x6008D93 RVA=0x2473590"); }
    }

    [Token(Token = "0x6008D94")]
    [Address(RVA = "0x24736A0", Offset = "0x24720A0", VA = "0x1824736A0", Slot = "7")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D94 token=0x6008D94 RVA=0x24736A0");
    }

    [Token(Token = "0x6008D95")]
    [Address(RVA = "0x24733B0", Offset = "0x2471DB0", VA = "0x1824733B0")]
    protected void ResetEnvironment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D95 token=0x6008D95 RVA=0x24733B0");
    }

    [Token(Token = "0x6008D96")]
    [Address(RVA = "0x2473800", Offset = "0x2472200", VA = "0x182473800")]
    protected void SetEnvironment(EEnvironmentAction targetAction, bool enabledHeadphones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D96 token=0x6008D96 RVA=0x2473800");
    }

    [Token(Token = "0x6008D97")]
    [Address(RVA = "0x2473870", Offset = "0x2472270", VA = "0x182473870", Slot = "6")]
    public override void ApplyState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D97 token=0x6008D97 RVA=0x2473870");
    }

    [Token(Token = "0x6008D98")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected EnvironmentSoundSwitchControllerBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D98 token=0x6008D98 RVA=0x6C3700");
    }
}
