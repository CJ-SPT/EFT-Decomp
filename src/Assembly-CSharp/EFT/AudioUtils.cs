// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Audio.Data;
using CommonAssets.Scripts.Audio;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001EFD")]
public static class AudioUtils
{
    [Token(Token = "0x2001EFE")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400B571")]
        [FieldOffset(Offset = "0x0")]
        public static Func<float, float> _003C0_003E__LinearInterpolation;

        [Token(Token = "0x400B572")]
        [FieldOffset(Offset = "0x8")]
        public static Func<float, float> _003C1_003E__EaseInInterpolation;

        [Token(Token = "0x400B573")]
        [FieldOffset(Offset = "0x10")]
        public static Func<float, float> _003C2_003E__EaseOutInterpolation;

        [Token(Token = "0x400B574")]
        [FieldOffset(Offset = "0x18")]
        public static Func<float, float> _003C3_003E__EaseInOutInterpolation;

        [Token(Token = "0x400B575")]
        [FieldOffset(Offset = "0x20")]
        public static Func<float, float> _003C4_003E__ExponentialInterpolation;

        [Token(Token = "0x400B576")]
        [FieldOffset(Offset = "0x28")]
        public static Func<float, float> _003C5_003E__InverseExponentialInterpolation;

        [Token(Token = "0x400B577")]
        [FieldOffset(Offset = "0x30")]
        public static Func<float, float> _003C6_003E__LogarithmicInterpolation;

        [Token(Token = "0x400B578")]
        [FieldOffset(Offset = "0x38")]
        public static Func<float, float> _003C7_003E__SmoothStepInterpolation;

        [Token(Token = "0x400B579")]
        [FieldOffset(Offset = "0x40")]
        public static Func<float, float> _003C8_003E__LogisticInterpolation;
    }

    [Token(Token = "0x400B561")]
    public const float SOUND_SPEED_MS = 343.2f;

    [Token(Token = "0x400B562")]
    public const float MIN_DB = -80f;

    [Token(Token = "0x400B563")]
    public const float MAX_DB = 0f;

    [Token(Token = "0x400B564")]
    public const float DECIBEL_SCALE_FACTOR = 20f;

    [Token(Token = "0x400B565")]
    public const float DEFAULT_LOW_PASS_FREQ = 22000f;

    [Token(Token = "0x400B566")]
    public const float DEFAULT_HIGH_PASS_FREQ = 20f;

    [Token(Token = "0x400B567")]
    public const float DEFAULT_REVERB_LEVEL_DB = 0f;

    [Token(Token = "0x400B568")]
    public const float OUTDOOR_REVERB_LEVEL_DB = -6f;

    [Token(Token = "0x400B569")]
    public const float DEFAULT_Q = 1f;

    [Token(Token = "0x400B56A")]
    public const float MAX_AUDIO_POSITION = 100000f;

    [Token(Token = "0x400B56B")]
    private const float SPATIALIZER_MIN_SCALE = 0.001f;

    [Token(Token = "0x400B56C")]
    private const float SPATIALIZER_MAX_SCALE = 1000f;

    [Token(Token = "0x400B56D")]
    private const double DSP_SCHEDULE_LOOKAHEAD_FALLBACK_SEC = 0.05;

    [Token(Token = "0x400B56E")]
    [FieldOffset(Offset = "0x0")]
    private static double? _cachedDspScheduleLookaheadSec;

    [Token(Token = "0x400B56F")]
    private const string PREWARM_SOUND_PATH = "Audio/prewarm_sound";

    [Token(Token = "0x400B570")]
    [FieldOffset(Offset = "0x10")]
    private static AudioClip _prewarmClip;

    [Token(Token = "0x17001D29")]
    public static double DspScheduleLookaheadSec
    {
        [Token(Token = "0x600C7D9")]
        [Address(RVA = "0xA7D900", Offset = "0xA7C300", VA = "0x180A7D900")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7D9 token=0x600C7D9 RVA=0xA7D900"); }
    }

    [Token(Token = "0x17001D2A")]
    public static AudioClip PrewarmClip
    {
        [Token(Token = "0x600C7E0")]
        [Address(RVA = "0xA7DCD0", Offset = "0xA7C6D0", VA = "0x180A7DCD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7E0 token=0x600C7E0 RVA=0xA7DCD0"); }
    }

    [Token(Token = "0x17001D2B")]
    public static double DspBufferDuration
    {
        [Token(Token = "0x600C7E4")]
        [Address(RVA = "0xA7DF80", Offset = "0xA7C980", VA = "0x180A7DF80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7E4 token=0x600C7E4 RVA=0xA7DF80"); }
    }

    [Token(Token = "0x17001D2C")]
    public static double SafeScheduleLookahead
    {
        [Token(Token = "0x600C7E5")]
        [Address(RVA = "0xA7E050", Offset = "0xA7CA50", VA = "0x180A7E050")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7E5 token=0x600C7E5 RVA=0xA7E050"); }
    }

    [Token(Token = "0x600C7DA")]
    [Address(RVA = "0xA7DB20", Offset = "0xA7C520", VA = "0x180A7DB20")]
    public static void ResetDspScheduleLookaheadCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7DA token=0x600C7DA RVA=0xA7DB20");
    }

    [Token(Token = "0x600C7DB")]
    [Address(RVA = "0xA7DB60", Offset = "0xA7C560", VA = "0x180A7DB60")]
    public static bool IsValidAudioPosition(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7DB token=0x600C7DB RVA=0xA7DB60");
    }

    [Token(Token = "0x600C7DC")]
    [Address(RVA = "0xA7DBD0", Offset = "0xA7C5D0", VA = "0x180A7DBD0")]
    public static bool IsValidAudioRotation(Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7DC token=0x600C7DC RVA=0xA7DBD0");
    }

    [Token(Token = "0x600C7DD")]
    [Address(RVA = "0xA7DC10", Offset = "0xA7C610", VA = "0x180A7DC10")]
    public static bool IsValidSpatializerScale(Vector3 scale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7DD token=0x600C7DD RVA=0xA7DC10");
    }

    [Token(Token = "0x600C7DE")]
    [Address(RVA = "0xA7DC70", Offset = "0xA7C670", VA = "0x180A7DC70")]
    private static bool IsValidPositionComponent(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7DE token=0x600C7DE RVA=0xA7DC70");
    }

    [Token(Token = "0x600C7DF")]
    [Address(RVA = "0xA7DCA0", Offset = "0xA7C6A0", VA = "0x180A7DCA0")]
    private static bool IsValidScaleComponent(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7DF token=0x600C7DF RVA=0xA7DCA0");
    }

    [Token(Token = "0x600C7E1")]
    [Address(RVA = "0xA7DE90", Offset = "0xA7C890", VA = "0x180A7DE90")]
    public static float ConvertNormalizedVolumeToDB(float volumeNormalized)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7E1 token=0x600C7E1 RVA=0xA7DE90");
    }

    [Token(Token = "0x600C7E2")]
    [Address(RVA = "0xA7DED0", Offset = "0xA7C8D0", VA = "0x180A7DED0")]
    public static float ConvertDBToNormalizedVolume(float volumeDB)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7E2 token=0x600C7E2 RVA=0xA7DED0");
    }

    [Token(Token = "0x600C7E3")]
    [Address(RVA = "0xA7DF10", Offset = "0xA7C910", VA = "0x180A7DF10")]
    public static float ConvertNormalizedValueToCutoffFrequency(float valueNormalized)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7E3 token=0x600C7E3 RVA=0xA7DF10");
    }

    [Token(Token = "0x600C7E6")]
    [Address(RVA = "0xA7E120", Offset = "0xA7CB20", VA = "0x180A7E120")]
    public static float ConvertPercentageToDB(int percentage, float maxVolumeDb = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7E6 token=0x600C7E6 RVA=0xA7E120");
    }

    [Token(Token = "0x600C7E7")]
    [Address(RVA = "0xA7E170", Offset = "0xA7CB70", VA = "0x180A7E170")]
    public static float CalculateHeightPercentageRelativeToBounds(Vector3 point, in Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7E7 token=0x600C7E7 RVA=0xA7E170");
    }

    [Token(Token = "0x600C7E8")]
    [Address(RVA = "0xA7E1B0", Offset = "0xA7CBB0", VA = "0x180A7E1B0")]
    public static float CalculateSoundDelay(float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7E8 token=0x600C7E8 RVA=0xA7E1B0");
    }

    [Token(Token = "0x600C7E9")]
    [Address(RVA = "0xA7E1C0", Offset = "0xA7CBC0", VA = "0x180A7E1C0")]
    public static bool IsInRange(Vector3 position, float maxDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7E9 token=0x600C7E9 RVA=0xA7E1C0");
    }

    [Token(Token = "0x600C7EA")]
    [Address(RVA = "0xA7E200", Offset = "0xA7CC00", VA = "0x180A7E200")]
    public static bool IsInRange(float sqrDistanceToListener, float maxDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7EA token=0x600C7EA RVA=0xA7E200");
    }

    [Token(Token = "0x600C7EB")]
    [Address(RVA = "0xA7E210", Offset = "0xA7CC10", VA = "0x180A7E210")]
    public static float GetSqrDistanceToListener(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7EB token=0x600C7EB RVA=0xA7E210");
    }

    [Token(Token = "0x600C7EC")]
    [Address(RVA = "0xA7E2C0", Offset = "0xA7CCC0", VA = "0x180A7E2C0")]
    public static float CalculatePhysicSoundDelay(Vector3 soundPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7EC token=0x600C7EC RVA=0xA7E2C0");
    }

    [Token(Token = "0x600C7ED")]
    [Address(RVA = "0xA7E380", Offset = "0xA7CD80", VA = "0x180A7E380")]
    public static float CalculatePhysicSoundDelay(Vector3 listenerPosition, Vector3 soundPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7ED token=0x600C7ED RVA=0xA7E380");
    }

    [Token(Token = "0x600C7EE")]
    [Address(RVA = "0xA7E450", Offset = "0xA7CE50", VA = "0x180A7E450")]
    public static float CalculateVolumeInDB(float baseDb, float multiplier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7EE token=0x600C7EE RVA=0xA7E450");
    }

    [Token(Token = "0x600C7EF")]
    [Address(RVA = "0xA7E4B0", Offset = "0xA7CEB0", VA = "0x180A7E4B0")]
    public static AudioClip CreateEmptyMonoClip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7EF token=0x600C7EF RVA=0xA7E4B0");
    }

    [Token(Token = "0x600C7F0")]
    [Address(RVA = "0xA7E550", Offset = "0xA7CF50", VA = "0x180A7E550")]
    public static void ResetAudioBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7F0 token=0x600C7F0 RVA=0xA7E550");
    }

    [Token(Token = "0x600C7F1")]
    [Address(RVA = "0xA7EBE0", Offset = "0xA7D5E0", VA = "0x180A7EBE0")]
    public static bool CheckClipping(float[] samples)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7F1 token=0x600C7F1 RVA=0xA7EBE0");
    }

    [Token(Token = "0x600C7F2")]
    [Address(RVA = "0xA7EC50", Offset = "0xA7D650", VA = "0x180A7EC50")]
    public static bool IsSilent(float[] samples, float maxAmplitude)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7F2 token=0x600C7F2 RVA=0xA7EC50");
    }

    [Token(Token = "0x600C7F3")]
    [Address(RVA = "0xA7ECB0", Offset = "0xA7D6B0", VA = "0x180A7ECB0")]
    public static int CountNonFinite(float[] samples)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7F3 token=0x600C7F3 RVA=0xA7ECB0");
    }

    [Token(Token = "0x600C7F4")]
    [Address(RVA = "0xA7ED20", Offset = "0xA7D720", VA = "0x180A7ED20")]
    public static float GetOutputVolume(float[] samples)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7F4 token=0x600C7F4 RVA=0xA7ED20");
    }

    [Token(Token = "0x600C7F5")]
    [Address(RVA = "0xA7EEB0", Offset = "0xA7D8B0", VA = "0x180A7EEB0")]
    public static float ConvertRmsToDecibels(float rms, float minDb, float refValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7F5 token=0x600C7F5 RVA=0xA7EEB0");
    }

    [Token(Token = "0x600C7F6")]
    [Address(RVA = "0xA7EF00", Offset = "0xA7D900", VA = "0x180A7EF00")]
    public static Func<float, float> GetEasingFunction(EAudioFadeType fadeType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7F6 token=0x600C7F6 RVA=0xA7EF00");
    }

    [Token(Token = "0x600C7F7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public static float LinearInterpolation(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7F7 token=0x600C7F7 RVA=0x6C2000");
    }

    [Token(Token = "0x600C7F8")]
    [Address(RVA = "0xA7F470", Offset = "0xA7DE70", VA = "0x180A7F470")]
    public static float EaseInInterpolation(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7F8 token=0x600C7F8 RVA=0xA7F470");
    }

    [Token(Token = "0x600C7F9")]
    [Address(RVA = "0xA7F480", Offset = "0xA7DE80", VA = "0x180A7F480")]
    public static float EaseOutInterpolation(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7F9 token=0x600C7F9 RVA=0xA7F480");
    }

    [Token(Token = "0x600C7FA")]
    [Address(RVA = "0xA7F4A0", Offset = "0xA7DEA0", VA = "0x180A7F4A0")]
    public static float EaseInOutInterpolation(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7FA token=0x600C7FA RVA=0xA7F4A0");
    }

    [Token(Token = "0x600C7FB")]
    [Address(RVA = "0xA7F510", Offset = "0xA7DF10", VA = "0x180A7F510")]
    public static float ExponentialInterpolation(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7FB token=0x600C7FB RVA=0xA7F510");
    }

    [Token(Token = "0x600C7FC")]
    [Address(RVA = "0xA7F530", Offset = "0xA7DF30", VA = "0x180A7F530")]
    public static float LogarithmicInterpolation(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7FC token=0x600C7FC RVA=0xA7F530");
    }

    [Token(Token = "0x600C7FD")]
    [Address(RVA = "0xA7F550", Offset = "0xA7DF50", VA = "0x180A7F550")]
    public static float InverseExponentialInterpolation(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7FD token=0x600C7FD RVA=0xA7F550");
    }

    [Token(Token = "0x600C7FE")]
    [Address(RVA = "0xA7F580", Offset = "0xA7DF80", VA = "0x180A7F580")]
    public static float SmoothStepInterpolation(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7FE token=0x600C7FE RVA=0xA7F580");
    }

    [Token(Token = "0x600C7FF")]
    [Address(RVA = "0xA7F5C0", Offset = "0xA7DFC0", VA = "0x180A7F5C0")]
    public static float LogisticInterpolation(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C7FF token=0x600C7FF RVA=0xA7F5C0");
    }

    [Token(Token = "0x600C800")]
    [Address(RVA = "0xA7F600", Offset = "0xA7E000", VA = "0x180A7F600")]
    public static float EvaluateFade(EAudioFadeType fadeType, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C800 token=0x600C800 RVA=0xA7F600");
    }

    [Token(Token = "0x600C801")]
    [Address(RVA = "0xA7F7A0", Offset = "0xA7E1A0", VA = "0x180A7F7A0")]
    public static EAudioQuality GetQualityByLogicCores()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C801 token=0x600C801 RVA=0xA7F7A0");
    }

    [Token(Token = "0x600C802")]
    [Address(RVA = "0xA7F800", Offset = "0xA7E200", VA = "0x180A7F800")]
    public static float ClampFreq(float f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C802 token=0x600C802 RVA=0xA7F800");
    }

    [Token(Token = "0x600C803")]
    [Address(RVA = "0xA7F820", Offset = "0xA7E220", VA = "0x180A7F820")]
    public static float ClampQ(float q)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C803 token=0x600C803 RVA=0xA7F820");
    }

    [Token(Token = "0x600C804")]
    [Address(RVA = "0xA7F840", Offset = "0xA7E240", VA = "0x180A7F840")]
    public static float GetNormalizedImpact(Rigidbody rb, float startHeightY, float maxImpact = 10f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C804 token=0x600C804 RVA=0xA7F840");
    }

    [Token(Token = "0x600C805")]
    [Address(RVA = "0xA7FC80", Offset = "0xA7E680", VA = "0x180A7FC80")]
    public static float ClampTimeForClip(float time, AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C805 token=0x600C805 RVA=0xA7FC80");
    }

    [Token(Token = "0x600C806")]
    [Address(RVA = "0xA7FD80", Offset = "0xA7E780", VA = "0x180A7FD80")]
    public static float ClampSpread(float spread)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C806 token=0x600C806 RVA=0xA7FD80");
    }

    [Token(Token = "0x600C807")]
    [Address(RVA = "0xA7FDA0", Offset = "0xA7E7A0", VA = "0x180A7FDA0")]
    public static float ClampDopplerLevel(float dopplerLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C807 token=0x600C807 RVA=0xA7FDA0");
    }
}
