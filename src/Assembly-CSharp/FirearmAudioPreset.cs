// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B04")]
[CreateAssetMenu(fileName = "FirearmAudioPreset", menuName = "Audio/Firefight/FirearmAudioPreset", order = 0)]
public class FirearmAudioPreset : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x2000B05")]
    public class LoopTailSet
    {
        [Token(Token = "0x400427E")]
        private const int LOOP_BEATS_COUNT = 16;

        [Token(Token = "0x400427F")]
        private const float MIN_LOOP_DURATION = 0.01f;

        [Token(Token = "0x4004280")]
        [FieldOffset(Offset = "0x10")]
        public SoundBank Loop;

        [Token(Token = "0x4004281")]
        [FieldOffset(Offset = "0x18")]
        public SoundBank Tail;

        [Token(Token = "0x4004282")]
        [FieldOffset(Offset = "0x20")]
        public float RPM;

        [Token(Token = "0x6004DFD")]
        [Address(RVA = "0x1E42AC0", Offset = "0x1E414C0", VA = "0x181E42AC0")]
        public float ComputeBeatDurationSec(float baseLoopDurationSec)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DFD token=0x6004DFD RVA=0x1E42AC0");
        }

        [Token(Token = "0x6004DFE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LoopTailSet()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DFE token=0x6004DFE RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400427B")]
    [FieldOffset(Offset = "0x18")]
    public SoundBank[] SingleShots;

    [Token(Token = "0x400427C")]
    [FieldOffset(Offset = "0x20")]
    public LoopTailSet[] LoopTailSets;

    [Token(Token = "0x400427D")]
    [FieldOffset(Offset = "0x28")]
    public SoundBank[] GrenadeBanks;

    [Token(Token = "0x17000C1B")]
    public bool HasSingleShots
    {
        [Token(Token = "0x6004DF4")]
        [Address(RVA = "0x1E41FC0", Offset = "0x1E409C0", VA = "0x181E41FC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DF4 token=0x6004DF4 RVA=0x1E41FC0"); }
    }

    [Token(Token = "0x17000C1C")]
    public bool HasLoopTail
    {
        [Token(Token = "0x6004DF5")]
        [Address(RVA = "0x1E41FE0", Offset = "0x1E409E0", VA = "0x181E41FE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DF5 token=0x6004DF5 RVA=0x1E41FE0"); }
    }

    [Token(Token = "0x17000C1D")]
    public bool HasGrenades
    {
        [Token(Token = "0x6004DF6")]
        [Address(RVA = "0x1E42000", Offset = "0x1E40A00", VA = "0x181E42000")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DF6 token=0x6004DF6 RVA=0x1E42000"); }
    }

    [Token(Token = "0x6004DF7")]
    [Address(RVA = "0x1E42020", Offset = "0x1E40A20", VA = "0x181E42020")]
    public bool TryGetRandomSingle(out SoundBank bank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DF7 token=0x6004DF7 RVA=0x1E42020");
    }

    [Token(Token = "0x6004DF8")]
    [Address(RVA = "0x1E42180", Offset = "0x1E40B80", VA = "0x181E42180")]
    public bool TryGetLoopTailSet(out LoopTailSet set)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DF8 token=0x6004DF8 RVA=0x1E42180");
    }

    [Token(Token = "0x6004DF9")]
    [Address(RVA = "0x1E42450", Offset = "0x1E40E50", VA = "0x181E42450")]
    public bool TryGetRandomGrenade(out SoundBank bank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DF9 token=0x6004DF9 RVA=0x1E42450");
    }

    [Token(Token = "0x6004DFA")]
    [Address(RVA = "0x1E42680", Offset = "0x1E41080", VA = "0x181E42680")]
    public void LoadBanks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DFA token=0x6004DFA RVA=0x1E42680");
    }

    [Token(Token = "0x6004DFB")]
    [Address(RVA = "0x1E42790", Offset = "0x1E41190", VA = "0x181E42790")]
    public void UnloadBanks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DFB token=0x6004DFB RVA=0x1E42790");
    }

    [Token(Token = "0x6004DFC")]
    [Address(RVA = "0x1E428A0", Offset = "0x1E412A0", VA = "0x181E428A0")]
    public FirearmAudioPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DFC token=0x6004DFC RVA=0x1E428A0");
    }
}
