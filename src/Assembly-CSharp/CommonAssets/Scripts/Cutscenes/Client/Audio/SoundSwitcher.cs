// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem;
using Il2CppDummyDll;

namespace CommonAssets.Scripts.Cutscenes.Client.Audio;

[Token(Token = "0x20015FB")]
public class SoundSwitcher
{
    [Token(Token = "0x40083EE")]
    [FieldOffset(Offset = "0x10")]
    private readonly ISpatialAudioRoom _indoorRoom;

    [Token(Token = "0x40083EF")]
    [FieldOffset(Offset = "0x18")]
    private readonly ISpatialAudioRoom _outdoorRoom;

    [Token(Token = "0x40083F0")]
    [FieldOffset(Offset = "0x20")]
    private ISpatialAudioRoom _currentRoom;

    [Token(Token = "0x40083F1")]
    [FieldOffset(Offset = "0x28")]
    private EEnvironmentAction _prevEnvAction;

    [Token(Token = "0x6008D9E")]
    [Address(RVA = "0x2474450", Offset = "0x2472E50", VA = "0x182474450")]
    public SoundSwitcher(ISpatialAudioRoom indoorRoom, ISpatialAudioRoom outdoorRoom)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D9E token=0x6008D9E RVA=0x2474450");
    }

    [Token(Token = "0x6008D9F")]
    [Address(RVA = "0x2474510", Offset = "0x2472F10", VA = "0x182474510")]
    public void SetEnvironment(EEnvironmentAction targetAction, bool enabledHeadphones, float transitionTime = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D9F token=0x6008D9F RVA=0x2474510");
    }

    [Token(Token = "0x6008DA0")]
    [Address(RVA = "0x24746A0", Offset = "0x24730A0", VA = "0x1824746A0")]
    public void ResetEnvironment(float transitionTime = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DA0 token=0x6008DA0 RVA=0x24746A0");
    }

    [Token(Token = "0x6008DA1")]
    [Address(RVA = "0x225DB30", Offset = "0x225C530", VA = "0x18225DB30")]
    private ISpatialAudioRoom GetRoomByEnv(EnvironmentType envType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DA1 token=0x6008DA1 RVA=0x225DB30");
    }

    [Token(Token = "0x6008DA2")]
    [Address(RVA = "0x2474870", Offset = "0x2473270", VA = "0x182474870")]
    private EnvironmentType GetEnvironmentByAction(EEnvironmentAction action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DA2 token=0x6008DA2 RVA=0x2474870");
    }
}
