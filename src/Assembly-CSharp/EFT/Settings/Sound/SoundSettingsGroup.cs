// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Bsg.GameSettings;
using Dissonance.Audio.Capture;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Settings.Sound;

[Token(Token = "0x200226E")]
public sealed class SoundSettingsGroup : SettingsGroup<SoundSettingsGroup>
{
    [Token(Token = "0x200226F")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400C636")]
        [FieldOffset(Offset = "0x0")]
        public static Func<int, int> _003C0_003E__ClampIndex;

        [Token(Token = "0x400C637")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string, string> _003C1_003E__ValidateMicrophone;
    }

    [Serializable]
    [Token(Token = "0x2002270")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400C638")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400C639")]
        [FieldOffset(Offset = "0x8")]
        public static Func<int, int> _003C_003E9__33_0;

        [Token(Token = "0x400C63A")]
        [FieldOffset(Offset = "0x10")]
        public static Func<int, int> _003C_003E9__33_1;

        [Token(Token = "0x600DD51")]
        [Address(RVA = "0xC31F50", Offset = "0xC30950", VA = "0x180C31F50")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD51 token=0x600DD51 RVA=0xC31F50");
        }

        [Token(Token = "0x600DD52")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD52 token=0x600DD52 RVA=0x6C2000");
        }

        [Token(Token = "0x600DD53")]
        [Address(RVA = "0xC31FF0", Offset = "0xC309F0", VA = "0x180C31FF0")]
        internal int _003C_002Ector_003Eb__33_0(int x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD53 token=0x600DD53 RVA=0xC31FF0");
        }

        [Token(Token = "0x600DD54")]
        [Address(RVA = "0xC32010", Offset = "0xC30A10", VA = "0x180C32010")]
        internal int _003C_002Ector_003Eb__33_1(int x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD54 token=0x600DD54 RVA=0xC32010");
        }
    }

    [Token(Token = "0x400C61F")]
    public const string NOTHING_DEVICE = "Settings/UnavailablePressType";

    [Token(Token = "0x400C620")]
    public const string DEFAULT_DEVICE = "Default";

    [Token(Token = "0x400C621")]
    public const string MASTER_VOLUME_KEY = "MasterVolume";

    [Token(Token = "0x400C622")]
    public const string MUSIC_VOLUME_KEY = "MusicVolume";

    [Token(Token = "0x400C623")]
    public const string MENU_AMBIENT_VOLUME_KEY = "MenuAmbientVolume";

    [Token(Token = "0x400C624")]
    public const string INTERFACE_VOLUME_VOLUME_KEY = "UIVolume";

    [Token(Token = "0x400C625")]
    public const string CHAT_VOLUME_KEY = "ChatVolume";

    [Token(Token = "0x400C626")]
    public const string HIDEOUT_VOLUME_KEY = "HideoutVolume";

    [Token(Token = "0x400C627")]
    [FieldOffset(Offset = "0x0")]
    private static bool? _checkMicrophone;

    [Token(Token = "0x400C628")]
    [FieldOffset(Offset = "0x18")]
    public readonly GameSetting<int> OverallVolume;

    [Token(Token = "0x400C629")]
    [FieldOffset(Offset = "0x20")]
    public readonly GameSetting<int> InterfaceVolume;

    [Token(Token = "0x400C62A")]
    [FieldOffset(Offset = "0x28")]
    public readonly GameSetting<int> ChatVolume;

    [Token(Token = "0x400C62B")]
    [FieldOffset(Offset = "0x30")]
    public readonly GameSetting<int> MusicVolume;

    [Token(Token = "0x400C62C")]
    [FieldOffset(Offset = "0x38")]
    public readonly GameSetting<int> MenuAmbientVolume;

    [Token(Token = "0x400C62D")]
    [FieldOffset(Offset = "0x40")]
    public readonly GameSetting<int> HideoutVolume;

    [Token(Token = "0x400C62E")]
    [FieldOffset(Offset = "0x48")]
    public readonly GameSetting<bool> MusicOnRaidEnd;

    [Token(Token = "0x400C62F")]
    [FieldOffset(Offset = "0x50")]
    public readonly GameSetting<bool> VoipEnabled;

    [Token(Token = "0x400C630")]
    [FieldOffset(Offset = "0x58")]
    public readonly GameSetting<string> VoipDevice;

    [Token(Token = "0x400C631")]
    [FieldOffset(Offset = "0x60")]
    public readonly GameSetting<int> VoiceChatVolume;

    [Token(Token = "0x400C632")]
    [FieldOffset(Offset = "0x68")]
    public readonly GameSetting<int> MicrophoneSensitivity;

    [Token(Token = "0x400C633")]
    [FieldOffset(Offset = "0x70")]
    public readonly GameSetting<NoiseSuppressionLevels> DenoiseAmount;

    [Token(Token = "0x400C634")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int[] _realSoundValues;

    [Token(Token = "0x400C635")]
    [FieldOffset(Offset = "0x10")]
    private static readonly string[] _noDevicesArray;

    [Token(Token = "0x17001FB7")]
    [JsonIgnore]
    public float InterfaceVolumeValue
    {
        [Token(Token = "0x600DD3C")]
        [Address(RVA = "0xC2F9B0", Offset = "0xC2E3B0", VA = "0x180C2F9B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD3C token=0x600DD3C RVA=0xC2F9B0"); }
    }

    [Token(Token = "0x17001FB8")]
    [JsonIgnore]
    public float MusicVolumeValue
    {
        [Token(Token = "0x600DD3D")]
        [Address(RVA = "0xC2FA80", Offset = "0xC2E480", VA = "0x180C2FA80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD3D token=0x600DD3D RVA=0xC2FA80"); }
    }

    [Token(Token = "0x17001FB9")]
    [JsonIgnore]
    public float MenuAmbientVolumeValue
    {
        [Token(Token = "0x600DD3E")]
        [Address(RVA = "0xC2FB50", Offset = "0xC2E550", VA = "0x180C2FB50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD3E token=0x600DD3E RVA=0xC2FB50"); }
    }

    [Token(Token = "0x17001FBA")]
    [JsonIgnore]
    public float HideoutVolumeValue
    {
        [Token(Token = "0x600DD3F")]
        [Address(RVA = "0xC2FC20", Offset = "0xC2E620", VA = "0x180C2FC20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD3F token=0x600DD3F RVA=0xC2FC20"); }
    }

    [Token(Token = "0x17001FBB")]
    [JsonIgnore]
    public bool IsMicrophoneValid
    {
        [Token(Token = "0x600DD40")]
        [Address(RVA = "0xC2FCF0", Offset = "0xC2E6F0", VA = "0x180C2FCF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD40 token=0x600DD40 RVA=0xC2FCF0"); }
    }

    [Token(Token = "0x17001FBC")]
    public static string DefaultMicrophone
    {
        [Token(Token = "0x600DD4A")]
        [Address(RVA = "0xC312F0", Offset = "0xC2FCF0", VA = "0x180C312F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD4A token=0x600DD4A RVA=0xC312F0"); }
    }

    [Token(Token = "0x600DD41")]
    [Address(RVA = "0xC2FDA0", Offset = "0xC2E7A0", VA = "0x180C2FDA0")]
    public SoundSettingsGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD41 token=0x600DD41 RVA=0xC2FDA0");
    }

    [Token(Token = "0x600DD42")]
    [Address(RVA = "0xC30BB0", Offset = "0xC2F5B0", VA = "0x180C30BB0")]
    private static int ClampIndex(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD42 token=0x600DD42 RVA=0xC30BB0");
    }

    [Token(Token = "0x600DD43")]
    [Address(RVA = "0xC30C30", Offset = "0xC2F630", VA = "0x180C30C30")]
    public int GetRealSoundValue(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD43 token=0x600DD43 RVA=0xC30C30");
    }

    [Token(Token = "0x600DD44")]
    [Address(RVA = "0xC30CB0", Offset = "0xC2F6B0", VA = "0x180C30CB0")]
    public float GetRealSoundValue(int index, string mixerChannel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD44 token=0x600DD44 RVA=0xC30CB0");
    }

    [Token(Token = "0x600DD45")]
    [Address(RVA = "0xC30D40", Offset = "0xC2F740", VA = "0x180C30D40")]
    private float GetBackendVolumeMultiplier(string mixerChannel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD45 token=0x600DD45 RVA=0xC30D40");
    }

    [Token(Token = "0x600DD46")]
    [Address(RVA = "0xC30E40", Offset = "0xC2F840", VA = "0x180C30E40")]
    public static string ValidateMicrophone(string device)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD46 token=0x600DD46 RVA=0xC30E40");
    }

    [Token(Token = "0x600DD47")]
    [Address(RVA = "0xC30F50", Offset = "0xC2F950", VA = "0x180C30F50")]
    public static ReadOnlyCollection<string> GetMicrophones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD47 token=0x600DD47 RVA=0xC30F50");
    }

    [Token(Token = "0x600DD48")]
    [Address(RVA = "0xC311D0", Offset = "0xC2FBD0", VA = "0x180C311D0")]
    public static bool IsValidMicrophone(string device)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD48 token=0x600DD48 RVA=0xC311D0");
    }

    [Token(Token = "0x600DD49")]
    [Address(RVA = "0xC312A0", Offset = "0xC2FCA0", VA = "0x180C312A0")]
    public static bool IsCurrentMicrophoneValid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD49 token=0x600DD49 RVA=0xC312A0");
    }

    [Token(Token = "0x600DD4B")]
    [Address(RVA = "0xC31370", Offset = "0xC2FD70", VA = "0x180C31370")]
    private static bool CheckVoipEnable(bool voipEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD4B token=0x600DD4B RVA=0xC31370");
    }

    [Token(Token = "0x600DD4C")]
    [Address(RVA = "0xC313D0", Offset = "0xC2FDD0", VA = "0x180C313D0")]
    public static bool CheckMicrophone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD4C token=0x600DD4C RVA=0xC313D0");
    }

    [Token(Token = "0x600DD4D")]
    [Address(RVA = "0xC31940", Offset = "0xC30340", VA = "0x180C31940")]
    public void ForceApplyVolumeSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD4D token=0x600DD4D RVA=0xC31940");
    }

    [Token(Token = "0x600DD4E")]
    [Address(RVA = "0xC31A70", Offset = "0xC30470", VA = "0x180C31A70")]
    public void UpdateMicrophoneDevice()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD4E token=0x600DD4E RVA=0xC31A70");
    }

    [Token(Token = "0x600DD4F")]
    [Address(RVA = "0xC31CF0", Offset = "0xC306F0", VA = "0x180C31CF0", Slot = "4")]
    public override SoundSettingsGroup Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD4F token=0x600DD4F RVA=0xC31CF0");
    }

    [Token(Token = "0x600DD50")]
    [Address(RVA = "0xC31D80", Offset = "0xC30780", VA = "0x180C31D80")]
    static SoundSettingsGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD50 token=0x600DD50 RVA=0xC31D80");
    }
}
