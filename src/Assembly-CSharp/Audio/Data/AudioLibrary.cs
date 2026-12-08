// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Data;

[Token(Token = "0x20011EB")]
public class AudioLibrary : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x20011EC")]
    public class AudioConfig
    {
        [Token(Token = "0x4006E22")]
        [FieldOffset(Offset = "0x10")]
        public string key;

        [Token(Token = "0x4006E23")]
        [FieldOffset(Offset = "0x18")]
        public AudioClip clip;

        [Token(Token = "0x4006E24")]
        [FieldOffset(Offset = "0x20")]
        public float volume;

        [Token(Token = "0x60075E7")]
        [Address(RVA = "0x2225720", Offset = "0x2224120", VA = "0x182225720")]
        public void LoadAudioData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075E7 token=0x60075E7 RVA=0x2225720");
        }

        [Token(Token = "0x60075E8")]
        [Address(RVA = "0x2225830", Offset = "0x2224230", VA = "0x182225830")]
        public void UnloadAudioData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075E8 token=0x60075E8 RVA=0x2225830");
        }

        [Token(Token = "0x60075E9")]
        [Address(RVA = "0x1A40DC0", Offset = "0x1A3F7C0", VA = "0x181A40DC0")]
        public AudioConfig()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075E9 token=0x60075E9 RVA=0x1A40DC0");
        }
    }

    [Serializable]
    [Token(Token = "0x20011ED")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4006E25")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4006E26")]
        [FieldOffset(Offset = "0x8")]
        public static Func<AudioConfig, string> _003C_003E9__7_0;

        [Token(Token = "0x4006E27")]
        [FieldOffset(Offset = "0x10")]
        public static Func<AudioConfig, AudioConfig> _003C_003E9__7_1;

        [Token(Token = "0x60075EA")]
        [Address(RVA = "0x2225940", Offset = "0x2224340", VA = "0x182225940")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075EA token=0x60075EA RVA=0x2225940");
        }

        [Token(Token = "0x60075EB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075EB token=0x60075EB RVA=0x6C2000");
        }

        [Token(Token = "0x60075EC")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal string _003CTryGetClip_003Eb__7_0(AudioConfig x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075EC token=0x60075EC RVA=0x9381A0");
        }

        [Token(Token = "0x60075ED")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal AudioConfig _003CTryGetClip_003Eb__7_1(AudioConfig x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075ED token=0x60075ED RVA=0x7BF0C0");
        }
    }

    [Token(Token = "0x4006E1E")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private AudioConfig[] _data;

    [Token(Token = "0x4006E1F")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private bool _preloadAudioData;

    [Token(Token = "0x4006E20")]
    [FieldOffset(Offset = "0x28")]
    private Dictionary<string, AudioConfig> _clipsByKey;

    [Token(Token = "0x4006E21")]
    [FieldOffset(Offset = "0x30")]
    private int _loadRefs;

    [Token(Token = "0x60075E1")]
    [Address(RVA = "0x2225070", Offset = "0x2223A70", VA = "0x182225070")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075E1 token=0x60075E1 RVA=0x2225070");
    }

    [Token(Token = "0x60075E2")]
    [Address(RVA = "0x2225080", Offset = "0x2223A80", VA = "0x182225080")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075E2 token=0x60075E2 RVA=0x2225080");
    }

    [Token(Token = "0x60075E3")]
    [Address(RVA = "0x2225100", Offset = "0x2223B00", VA = "0x182225100")]
    public bool TryGetClip(string key, out AudioConfig config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075E3 token=0x60075E3 RVA=0x2225100");
    }

    [Token(Token = "0x60075E4")]
    [Address(RVA = "0x2225490", Offset = "0x2223E90", VA = "0x182225490")]
    public void LoadAudioData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075E4 token=0x60075E4 RVA=0x2225490");
    }

    [Token(Token = "0x60075E5")]
    [Address(RVA = "0x2225520", Offset = "0x2223F20", VA = "0x182225520")]
    public void UnloadAudioData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075E5 token=0x60075E5 RVA=0x2225520");
    }

    [Token(Token = "0x60075E6")]
    [Address(RVA = "0x22255A0", Offset = "0x2223FA0", VA = "0x1822255A0")]
    public AudioLibrary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075E6 token=0x60075E6 RVA=0x22255A0");
    }
}
