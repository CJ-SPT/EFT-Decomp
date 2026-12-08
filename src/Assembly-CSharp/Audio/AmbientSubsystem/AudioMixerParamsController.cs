// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001257")]
public class AudioMixerParamsController : IDisposable
{
    [Token(Token = "0x4006FBC")]
    [FieldOffset(Offset = "0x10")]
    private readonly IEnvironmentMixerParamsHandler[] _mixerParamsHandlers;

    [Token(Token = "0x4006FBD")]
    [FieldOffset(Offset = "0x18")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x4006FBE")]
    [FieldOffset(Offset = "0x20")]
    private EAudioRoomTypeMask _prevRoomType;

    [Token(Token = "0x6007837")]
    [Address(RVA = "0x2243340", Offset = "0x2241D40", VA = "0x182243340")]
    public AudioMixerParamsController(params IEnvironmentMixerParamsHandler[] paramsHandlers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007837 token=0x6007837 RVA=0x2243340");
    }

    [Token(Token = "0x6007838")]
    [Address(RVA = "0x2243570", Offset = "0x2241F70", VA = "0x182243570")]
    private void PlayerChangedRoomEventHandler(MyPlayerRoomChangedEvent changedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007838 token=0x6007838 RVA=0x2243570");
    }

    [Token(Token = "0x6007839")]
    [Address(RVA = "0x2243590", Offset = "0x2241F90", VA = "0x182243590")]
    private void ApplyMixerParams(EAudioRoomTypeMask roomTypeMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007839 token=0x6007839 RVA=0x2243590");
    }

    [Token(Token = "0x600783A")]
    [Address(RVA = "0x2243720", Offset = "0x2242120", VA = "0x182243720")]
    private void ApplyInitialRoom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600783A token=0x600783A RVA=0x2243720");
    }

    [Token(Token = "0x600783B")]
    [Address(RVA = "0x22437F0", Offset = "0x22421F0", VA = "0x1822437F0", Slot = "1")]
    ~AudioMixerParamsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600783B token=0x600783B RVA=0x22437F0");
    }

    [Token(Token = "0x600783C")]
    [Address(RVA = "0x17737B0", Offset = "0x17721B0", VA = "0x1817737B0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600783C token=0x600783C RVA=0x17737B0");
    }
}
