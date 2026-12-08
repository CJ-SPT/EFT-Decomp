// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001237")]
public class AmbientSoundPlayerGroup : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2001238")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4006F49")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4006F4A")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BaseAmbientSoundPlayer, bool> _003C_003E9__3_0;

        [Token(Token = "0x600774F")]
        [Address(RVA = "0x2239070", Offset = "0x2237A70", VA = "0x182239070")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600774F token=0x600774F RVA=0x2239070");
        }

        [Token(Token = "0x6007750")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007750 token=0x6007750 RVA=0x6C2000");
        }

        [Token(Token = "0x6007751")]
        [Address(RVA = "0x2239110", Offset = "0x2237B10", VA = "0x182239110")]
        internal bool _003Cget_IsPlaying_003Eb__3_0(BaseAmbientSoundPlayer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007751 token=0x6007751 RVA=0x2239110");
        }
    }

    [Token(Token = "0x4006F47")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AudioMixerGroup _outputMixerGroup;

    [Token(Token = "0x4006F48")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private List<BaseAmbientSoundPlayer> _soundPlayers;

    [Token(Token = "0x1700121B")]
    public bool IsPlaying
    {
        [Token(Token = "0x6007746")]
        [Address(RVA = "0x22380A0", Offset = "0x2236AA0", VA = "0x1822380A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007746 token=0x6007746 RVA=0x22380A0"); }
    }

    [Token(Token = "0x6007747")]
    [Address(RVA = "0x2238210", Offset = "0x2236C10", VA = "0x182238210")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007747 token=0x6007747 RVA=0x2238210");
    }

    [Token(Token = "0x6007748")]
    [Address(RVA = "0x22384D0", Offset = "0x2236ED0", VA = "0x1822384D0")]
    private void Validate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007748 token=0x6007748 RVA=0x22384D0");
    }

    [Token(Token = "0x6007749")]
    [Address(RVA = "0x2238670", Offset = "0x2237070", VA = "0x182238670")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007749 token=0x6007749 RVA=0x2238670");
    }

    [Token(Token = "0x600774A")]
    [Address(RVA = "0x2238680", Offset = "0x2237080", VA = "0x182238680")]
    private void SetMixerGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600774A token=0x600774A RVA=0x2238680");
    }

    [Token(Token = "0x600774B")]
    [Address(RVA = "0x22388B0", Offset = "0x22372B0", VA = "0x1822388B0")]
    public void Play()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600774B token=0x600774B RVA=0x22388B0");
    }

    [Token(Token = "0x600774C")]
    [Address(RVA = "0x2238B90", Offset = "0x2237590", VA = "0x182238B90")]
    public void Stop(bool force = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600774C token=0x600774C RVA=0x2238B90");
    }

    [Token(Token = "0x600774D")]
    [Address(RVA = "0x2238DD0", Offset = "0x22377D0", VA = "0x182238DD0")]
    public void Tick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600774D token=0x600774D RVA=0x2238DD0");
    }

    [Token(Token = "0x600774E")]
    [Address(RVA = "0x2238F70", Offset = "0x2237970", VA = "0x182238F70")]
    public AmbientSoundPlayerGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600774E token=0x600774E RVA=0x2238F70");
    }
}
