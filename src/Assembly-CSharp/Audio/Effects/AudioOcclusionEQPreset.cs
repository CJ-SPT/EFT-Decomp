// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Effects;

[Serializable]
[Token(Token = "0x200111E")]
public class AudioOcclusionEQPreset
{
    [Serializable]
    [Token(Token = "0x200111F")]
    public class EnvironmentAudioThresholds
    {
        [Token(Token = "0x40068E4")]
        [FieldOffset(Offset = "0x10")]
        public float indoorIsolated;

        [Token(Token = "0x40068E5")]
        [FieldOffset(Offset = "0x14")]
        public float diffRoomsTypeIsolated;

        [Token(Token = "0x40068E6")]
        [FieldOffset(Offset = "0x18")]
        public float diffEnvironmentIsolated;

        [Token(Token = "0x40068E7")]
        [FieldOffset(Offset = "0x1C")]
        public float indoorToOutdoor;

        [Token(Token = "0x40068E8")]
        [FieldOffset(Offset = "0x20")]
        public float outdoorToIndoor;

        [Token(Token = "0x40068E9")]
        [FieldOffset(Offset = "0x24")]
        public float baseValue;

        [Token(Token = "0x60070CC")]
        [Address(RVA = "0x21C9680", Offset = "0x21C8080", VA = "0x1821C9680")]
        public EnvironmentAudioThresholds()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070CC token=0x60070CC RVA=0x21C9680");
        }
    }

    [Serializable]
    [Token(Token = "0x2001120")]
    public class PositionEQThresholds
    {
        [Token(Token = "0x40068EA")]
        [FieldOffset(Offset = "0x10")]
        [Range(20f, 20000f)]
        public float levelFreq;

        [Token(Token = "0x40068EB")]
        [FieldOffset(Offset = "0x14")]
        [Range(20f, 20000f)]
        public float aboveFreq;

        [Token(Token = "0x40068EC")]
        [FieldOffset(Offset = "0x18")]
        [Range(20f, 20000f)]
        public float belowFreq;

        [Token(Token = "0x40068ED")]
        [FieldOffset(Offset = "0x1C")]
        [Range(20f, 20000f)]
        public float behindFreq;

        [Token(Token = "0x60070CD")]
        [Address(RVA = "0x21C96B0", Offset = "0x21C80B0", VA = "0x1821C96B0")]
        public PositionEQThresholds()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070CD token=0x60070CD RVA=0x21C96B0");
        }
    }

    [Serializable]
    [Token(Token = "0x2001121")]
    public class AudioFilterSettings
    {
        [Token(Token = "0x40068EE")]
        [FieldOffset(Offset = "0x10")]
        public AnimationCurve frequencyCurve;

        [Token(Token = "0x40068EF")]
        [FieldOffset(Offset = "0x18")]
        public AnimationCurve resonanceCurve;

        [Token(Token = "0x40068F0")]
        [FieldOffset(Offset = "0x20")]
        public AnimationCurve distanceCurve;

        [Token(Token = "0x40068F1")]
        [FieldOffset(Offset = "0x28")]
        public AnimationCurve heightCurve;

        [Token(Token = "0x40068F2")]
        [FieldOffset(Offset = "0x30")]
        public PositionEQThresholds positionEqThresholds;

        [Token(Token = "0x40068F3")]
        [FieldOffset(Offset = "0x38")]
        public EnvironmentAudioThresholds environmentEqThresholds;

        [Token(Token = "0x60070CE")]
        [Address(RVA = "0x21C96D0", Offset = "0x21C80D0", VA = "0x1821C96D0")]
        public AudioFilterSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070CE token=0x60070CE RVA=0x21C96D0");
        }
    }

    [Token(Token = "0x40068DD")]
    [FieldOffset(Offset = "0x10")]
    public AnimationCurve volumeCurve;

    [Token(Token = "0x40068DE")]
    [FieldOffset(Offset = "0x18")]
    public EnvironmentAudioThresholds environmentVolumeThresholds;

    [Token(Token = "0x40068DF")]
    [FieldOffset(Offset = "0x20")]
    public AnimationCurve heightVolumeCurve;

    [Token(Token = "0x40068E0")]
    [FieldOffset(Offset = "0x28")]
    public AudioFilterSettings hpfSettings;

    [Token(Token = "0x40068E1")]
    [FieldOffset(Offset = "0x30")]
    public AudioFilterSettings lpfSettings;

    [Token(Token = "0x40068E2")]
    [FieldOffset(Offset = "0x38")]
    [Range(0f, 0.5f)]
    public float distanceCoefficient;

    [Token(Token = "0x40068E3")]
    [FieldOffset(Offset = "0x3C")]
    [Range(0f, 0.2f)]
    public float rotationCoefficient;

    [Token(Token = "0x60070CB")]
    [Address(RVA = "0x21C9260", Offset = "0x21C7C60", VA = "0x1821C9260")]
    public AudioOcclusionEQPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070CB token=0x60070CB RVA=0x21C9260");
    }
}
