// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Bsg.GameSettings;
using Dissonance.Audio.Capture;
using Il2CppDummyDll;
using UnityEngine.Audio;

namespace EFT.Settings.Sound;

[Token(Token = "0x200226D")]
public sealed class SoundSettingsController : BaseSettingsController<SoundSettingsGroup>
{
    [Token(Token = "0x400C61C")]
    public const string VOIP_INIT_FAILED = "Voip/InitializationFailed";

    [Token(Token = "0x400C61D")]
    [FieldOffset(Offset = "0x0")]
    private static AudioMixer _masterMixer;

    [Token(Token = "0x400C61E")]
    [FieldOffset(Offset = "0x28")]
    private string _voipDisabledReason;

    [Token(Token = "0x17001FB4")]
    private static AudioMixer MasterMixer
    {
        [Token(Token = "0x600DD25")]
        [Address(RVA = "0xC2E440", Offset = "0xC2CE40", VA = "0x180C2E440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD25 token=0x600DD25 RVA=0xC2E440"); }
    }

    [Token(Token = "0x17001FB5")]
    public string VoipDisabledReason
    {
        [Token(Token = "0x600DD26")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600DD26 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._voipDisabledReason;
        }
        [Token(Token = "0x600DD27")]
        [Address(RVA = "0xC2E5D0", Offset = "0xC2CFD0", VA = "0x180C2E5D0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD27 token=0x600DD27 RVA=0xC2E5D0"); }
    }

    [Token(Token = "0x17001FB6")]
    public static bool IsVoipFirstMessageShown
    {
        [Token(Token = "0x600DD2C")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD2C token=0x600DD2C RVA=0x746A10"); }
        [Token(Token = "0x600DD2D")]
        [Address(RVA = "0xC2E860", Offset = "0xC2D260", VA = "0x180C2E860")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD2D token=0x600DD2D RVA=0xC2E860"); }
    }

    [Token(Token = "0x600DD28")]
    [Address(RVA = "0xC2E760", Offset = "0xC2D160", VA = "0x180C2E760")]
    public void ResetVoipDisabledReason()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD28 token=0x600DD28 RVA=0xC2E760");
    }

    [Token(Token = "0x600DD29")]
    [Address(RVA = "0xC2E770", Offset = "0xC2D170", VA = "0x180C2E770")]
    public void VoipDisabledByServer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD29 token=0x600DD29 RVA=0xC2E770");
    }

    [Token(Token = "0x600DD2A")]
    [Address(RVA = "0xC2E7C0", Offset = "0xC2D1C0", VA = "0x180C2E7C0")]
    public void VoipDisabledInLocalGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD2A token=0x600DD2A RVA=0xC2E7C0");
    }

    [Token(Token = "0x600DD2B")]
    [Address(RVA = "0xC2E810", Offset = "0xC2D210", VA = "0x180C2E810")]
    public void VoipDisabledByInitializationFail()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD2B token=0x600DD2B RVA=0xC2E810");
    }

    [Token(Token = "0x600DD2E")]
    [Address(RVA = "0xC2E8D0", Offset = "0xC2D2D0", VA = "0x180C2E8D0")]
    public void CheckVoipInitialization()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD2E token=0x600DD2E RVA=0xC2E8D0");
    }

    [Token(Token = "0x600DD2F")]
    [Address(RVA = "0xC2E9E0", Offset = "0xC2D3E0", VA = "0x180C2E9E0", Slot = "7")]
    public override SoundSettingsGroup SettingsGroupFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD2F token=0x600DD2F RVA=0xC2E9E0");
    }

    [Token(Token = "0x600DD30")]
    [Address(RVA = "0xC2EA30", Offset = "0xC2D430", VA = "0x180C2EA30", Slot = "6")]
    protected override void CreateBindings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD30 token=0x600DD30 RVA=0xC2EA30");
    }

    [Token(Token = "0x600DD31")]
    [Address(RVA = "0xC2F070", Offset = "0xC2DA70", VA = "0x180C2F070")]
    private void AdjustSoundValue(string mixerChannel, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD31 token=0x600DD31 RVA=0xC2F070");
    }

    [Token(Token = "0x600DD32")]
    [Address(RVA = "0xC2F2A0", Offset = "0xC2DCA0", VA = "0x180C2F2A0")]
    private void ShowVoipEnabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD32 token=0x600DD32 RVA=0xC2F2A0");
    }

    [Token(Token = "0x600DD33")]
    [Address(RVA = "0xC2F3F0", Offset = "0xC2DDF0", VA = "0x180C2F3F0")]
    private void ChangeMicrophoneSensitivity(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD33 token=0x600DD33 RVA=0xC2F3F0");
    }

    [Token(Token = "0x600DD34")]
    [Address(RVA = "0xC2F5C0", Offset = "0xC2DFC0", VA = "0x180C2F5C0")]
    private void ChangeDenoiseAmount(NoiseSuppressionLevels value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD34 token=0x600DD34 RVA=0xC2F5C0");
    }

    [Token(Token = "0x600DD35")]
    [Address(RVA = "0xC2F790", Offset = "0xC2E190", VA = "0x180C2F790")]
    public SoundSettingsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD35 token=0x600DD35 RVA=0xC2F790");
    }

    [Token(Token = "0x600DD36")]
    [Address(RVA = "0xC2F7D0", Offset = "0xC2E1D0", VA = "0x180C2F7D0")]
    [CompilerGenerated]
    private void _003CCreateBindings_003Eb__17_0(int x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD36 token=0x600DD36 RVA=0xC2F7D0");
    }

    [Token(Token = "0x600DD37")]
    [Address(RVA = "0xC2F820", Offset = "0xC2E220", VA = "0x180C2F820")]
    [CompilerGenerated]
    private void _003CCreateBindings_003Eb__17_1(int x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD37 token=0x600DD37 RVA=0xC2F820");
    }

    [Token(Token = "0x600DD38")]
    [Address(RVA = "0xC2F870", Offset = "0xC2E270", VA = "0x180C2F870")]
    [CompilerGenerated]
    private void _003CCreateBindings_003Eb__17_2(int x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD38 token=0x600DD38 RVA=0xC2F870");
    }

    [Token(Token = "0x600DD39")]
    [Address(RVA = "0xC2F8C0", Offset = "0xC2E2C0", VA = "0x180C2F8C0")]
    [CompilerGenerated]
    private void _003CCreateBindings_003Eb__17_3(int x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD39 token=0x600DD39 RVA=0xC2F8C0");
    }

    [Token(Token = "0x600DD3A")]
    [Address(RVA = "0xC2F910", Offset = "0xC2E310", VA = "0x180C2F910")]
    [CompilerGenerated]
    private void _003CCreateBindings_003Eb__17_4(int x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD3A token=0x600DD3A RVA=0xC2F910");
    }

    [Token(Token = "0x600DD3B")]
    [Address(RVA = "0xC2F960", Offset = "0xC2E360", VA = "0x180C2F960")]
    [CompilerGenerated]
    private void _003CCreateBindings_003Eb__17_5(int x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD3B token=0x600DD3B RVA=0xC2F960");
    }
}
