// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Audio.BackendSettings;

[Token(Token = "0x2001210")]
public class ClientAudioWeaponSettings
{
    [Serializable]
    [Token(Token = "0x2001211")]
    public class WeaponPlaybackSettings
    {
        [Token(Token = "0x4006EC6")]
        [FieldOffset(Offset = "0x10")]
        public float FireLoopBreakMultiplier;

        [Token(Token = "0x4006EC7")]
        [FieldOffset(Offset = "0x14")]
        public float BurstFireFadeMultiplier;

        [Token(Token = "0x4006EC8")]
        [FieldOffset(Offset = "0x18")]
        public float MinRandomPitch;

        [Token(Token = "0x4006EC9")]
        [FieldOffset(Offset = "0x1C")]
        public float MaxRandomPitch;

        [Token(Token = "0x4006ECA")]
        [FieldOffset(Offset = "0x20")]
        public float MinClampPitch;

        [Token(Token = "0x4006ECB")]
        [FieldOffset(Offset = "0x24")]
        public float MaxClampPitch;

        [Token(Token = "0x4006ECC")]
        [FieldOffset(Offset = "0x28")]
        public float OcclusionThreshold;

        [Token(Token = "0x4006ECD")]
        [FieldOffset(Offset = "0x2C")]
        public bool AdaptiveFadeEnabled;

        [Token(Token = "0x4006ECE")]
        [FieldOffset(Offset = "0x30")]
        public float AdaptiveFadeLeadBeatsThreshold;

        [Token(Token = "0x4006ECF")]
        [FieldOffset(Offset = "0x34")]
        public float AdaptiveFadeMaxMultiplier;

        [Token(Token = "0x4006ED0")]
        [FieldOffset(Offset = "0x38")]
        public float AdaptiveFadeMaxSeconds;

        [Token(Token = "0x600765B")]
        [Address(RVA = "0x222E760", Offset = "0x222D160", VA = "0x18222E760")]
        public WeaponPlaybackSettings Copy()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600765B token=0x600765B RVA=0x222E760");
        }

        [Token(Token = "0x600765C")]
        [Address(RVA = "0x222E830", Offset = "0x222D230", VA = "0x18222E830")]
        public WeaponPlaybackSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600765C token=0x600765C RVA=0x222E830");
        }
    }

    [Serializable]
    [Token(Token = "0x2001212")]
    public class WeaponPoolSettings
    {
        [Token(Token = "0x4006ED1")]
        [FieldOffset(Offset = "0x10")]
        public int DefaultPoolSize;

        [Token(Token = "0x4006ED2")]
        [FieldOffset(Offset = "0x14")]
        public int MinPoolSize;

        [Token(Token = "0x4006ED3")]
        [FieldOffset(Offset = "0x18")]
        public int MaxPoolSize;

        [Token(Token = "0x600765D")]
        [Address(RVA = "0x222E880", Offset = "0x222D280", VA = "0x18222E880")]
        public WeaponPoolSettings Copy()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600765D token=0x600765D RVA=0x222E880");
        }

        [Token(Token = "0x600765E")]
        [Address(RVA = "0x222E8F0", Offset = "0x222D2F0", VA = "0x18222E8F0")]
        public WeaponPoolSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600765E token=0x600765E RVA=0x222E8F0");
        }
    }

    [Token(Token = "0x4006EC4")]
    [FieldOffset(Offset = "0x10")]
    public WeaponPlaybackSettings PlaybackSettings;

    [Token(Token = "0x4006EC5")]
    [FieldOffset(Offset = "0x18")]
    public WeaponPoolSettings PoolSettings;

    [Token(Token = "0x600765A")]
    [Address(RVA = "0x222E5F0", Offset = "0x222CFF0", VA = "0x18222E5F0")]
    public ClientAudioWeaponSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600765A token=0x600765A RVA=0x222E5F0");
    }
}
