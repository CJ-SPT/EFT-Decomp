// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem;
using Il2CppDummyDll;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem.Data;

[Serializable]
[Token(Token = "0x20012AA")]
public class MixerEnvironmentParameter : IEnvironmentMixerParamsHandler
{
    [Token(Token = "0x4007151")]
    [FieldOffset(Offset = "0x10")]
    public string paramName;

    [Token(Token = "0x4007152")]
    [FieldOffset(Offset = "0x18")]
    public MixerEnvironmentParametersByRoom parametersByRoom;

    [Token(Token = "0x60079BF")]
    [Address(RVA = "0x225DD60", Offset = "0x225C760", VA = "0x18225DD60", Slot = "4")]
    public void Apply(AudioMixer mixer, EAudioRoomTypeMask roomType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079BF token=0x60079BF RVA=0x225DD60");
    }

    [Token(Token = "0x60079C0")]
    [Address(RVA = "0x225DE60", Offset = "0x225C860", VA = "0x18225DE60")]
    public MixerEnvironmentParameter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079C0 token=0x60079C0 RVA=0x225DE60");
    }
}
