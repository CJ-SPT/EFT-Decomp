// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000AD5")]
[CreateAssetMenu(fileName = "BetterAudioSettings", menuName = "Audio/BetterAudio")]
public class BetterAudioSettings : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x2000AD6")]
    public class PoolSettings
    {
        [Token(Token = "0x4004197")]
        [FieldOffset(Offset = "0x10")]
        public int MaxDeactivationsPerFrame;

        [Token(Token = "0x4004198")]
        [FieldOffset(Offset = "0x14")]
        public int MaxDeactivationsPerGroupPerFrame;

        [Token(Token = "0x4004199")]
        [FieldOffset(Offset = "0x18")]
        public int MaxStopsPerFrame;

        [Token(Token = "0x400419A")]
        [FieldOffset(Offset = "0x1C")]
        public float StopFadeSeconds;

        [Token(Token = "0x6004C52")]
        [Address(RVA = "0x1E2DA60", Offset = "0x1E2C460", VA = "0x181E2DA60")]
        public PoolSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C52 token=0x6004C52 RVA=0x1E2DA60");
        }
    }

    [Token(Token = "0x4004195")]
    [FieldOffset(Offset = "0x0")]
    private static BetterAudioSettings _instance;

    [Token(Token = "0x4004196")]
    [FieldOffset(Offset = "0x18")]
    public PoolSettings poolSettings;

    [Token(Token = "0x17000BE6")]
    public static BetterAudioSettings Instance
    {
        [Token(Token = "0x6004C50")]
        [Address(RVA = "0x1E2D6E0", Offset = "0x1E2C0E0", VA = "0x181E2D6E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C50 token=0x6004C50 RVA=0x1E2D6E0"); }
    }

    [Token(Token = "0x6004C51")]
    [Address(RVA = "0x1E2D9B0", Offset = "0x1E2C3B0", VA = "0x181E2D9B0")]
    public BetterAudioSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C51 token=0x6004C51 RVA=0x1E2D9B0");
    }
}
