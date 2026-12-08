// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine.Audio;

namespace Audio.Weapons;

[Token(Token = "0x20010D6")]
public sealed class CompositeGunshotEmitter : IAudioGunshotEmitter, IDisposable
{
    [Token(Token = "0x40067AC")]
    [FieldOffset(Offset = "0x10")]
    private readonly IAudioGunshotEmitter _autoStrategy;

    [Token(Token = "0x40067AD")]
    [FieldOffset(Offset = "0x18")]
    private readonly IAudioGunshotEmitter _singleStrategy;

    [Token(Token = "0x40067AE")]
    [FieldOffset(Offset = "0x20")]
    private readonly IAudioFireModeSelector _fireModeSelector;

    [Token(Token = "0x40067AF")]
    [FieldOffset(Offset = "0x28")]
    private IAudioGunshotEmitter _currentStrategy;

    [Token(Token = "0x40067B0")]
    [FieldOffset(Offset = "0x30")]
    private EEmitterFireMode _currentFireMode;

    [Token(Token = "0x170010E6")]
    public double LastScheduledDspTime
    {
        [Token(Token = "0x6006F0A")]
        [Address(RVA = "0x21B0170", Offset = "0x21AEB70", VA = "0x1821B0170", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F0A token=0x6006F0A RVA=0x21B0170"); }
    }

    [Token(Token = "0x170010E7")]
    public bool HasPendingFades
    {
        [Token(Token = "0x6006F12")]
        [Address(RVA = "0x21B0480", Offset = "0x21AEE80", VA = "0x1821B0480", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F12 token=0x6006F12 RVA=0x21B0480"); }
    }

    [Token(Token = "0x6006F09")]
    [Address(RVA = "0x21AFF50", Offset = "0x21AE950", VA = "0x1821AFF50")]
    public CompositeGunshotEmitter(
        IAudioGunshotEmitter autoStrategy,
        IAudioGunshotEmitter singleStrategy,
        IAudioFireModeSelector fireModeSelector
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F09 token=0x6006F09 RVA=0x21AFF50");
    }

    [Token(Token = "0x6006F0B")]
    [Address(RVA = "0x21B01C0", Offset = "0x21AEBC0", VA = "0x1821B01C0", Slot = "5")]
    public void SetMixerGroup(AudioMixerGroup mixerGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F0B token=0x6006F0B RVA=0x21B01C0");
    }

    [Token(Token = "0x6006F0C")]
    [Address(RVA = "0x21B0220", Offset = "0x21AEC20", VA = "0x1821B0220", Slot = "6")]
    public void EnabledOcclusion(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F0C token=0x6006F0C RVA=0x21B0220");
    }

    [Token(Token = "0x6006F0D")]
    [Address(RVA = "0x21B0280", Offset = "0x21AEC80", VA = "0x1821B0280", Slot = "7")]
    public void EnabledReverb(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F0D token=0x6006F0D RVA=0x21B0280");
    }

    [Token(Token = "0x6006F0E")]
    [Address(RVA = "0x21B02E0", Offset = "0x21AECE0", VA = "0x1821B02E0", Slot = "8")]
    public void ScheduleShotSound(ShotPlaybackContext playbackContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F0E token=0x6006F0E RVA=0x21B02E0");
    }

    [Token(Token = "0x6006F0F")]
    [Address(RVA = "0x21B0350", Offset = "0x21AED50", VA = "0x1821B0350", Slot = "9")]
    public void RegisterInOcclusionProcess(BaseSoundPlayer.IObserverToPlayerBridge player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F0F token=0x6006F0F RVA=0x21B0350");
    }

    [Token(Token = "0x6006F10")]
    [Address(RVA = "0x21B03D0", Offset = "0x21AEDD0", VA = "0x1821B03D0", Slot = "10")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F10 token=0x6006F10 RVA=0x21B03D0");
    }

    [Token(Token = "0x6006F11")]
    [Address(RVA = "0x21B0420", Offset = "0x21AEE20", VA = "0x1821B0420", Slot = "11")]
    public void Tick(double dspNow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F11 token=0x6006F11 RVA=0x21B0420");
    }

    [Token(Token = "0x6006F13")]
    [Address(RVA = "0x21B04E0", Offset = "0x21AEEE0", VA = "0x1821B04E0", Slot = "13")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F13 token=0x6006F13 RVA=0x21B04E0");
    }

    [Token(Token = "0x6006F14")]
    [Address(RVA = "0x21B05D0", Offset = "0x21AEFD0", VA = "0x1821B05D0")]
    private void FireModeChangedHandler(EEmitterFireMode fireMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F14 token=0x6006F14 RVA=0x21B05D0");
    }
}
