// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D5F")]
public class DigitalGlitch : MonoBehaviour
{
    [Token(Token = "0x4004FC6")]
    [FieldOffset(Offset = "0x20")]
    private Material _material;

    [Token(Token = "0x4004FC7")]
    [FieldOffset(Offset = "0x28")]
    private float _startTime;

    [Token(Token = "0x4004FC8")]
    [FieldOffset(Offset = "0x2C")]
    private bool _isPlaying;

    [Token(Token = "0x4004FC9")]
    [FieldOffset(Offset = "0x2D")]
    private bool _completionSent;

    [Token(Token = "0x4004FCA")]
    [FieldOffset(Offset = "0x30")]
    private int _appliedBlurQuality;

    [Token(Token = "0x4004FCB")]
    [FieldOffset(Offset = "0x38")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x4004FCC")]
    [FieldOffset(Offset = "0x40")]
    private DigitalGlitchProfile _runtimeProfile;

    [Token(Token = "0x4004FCD")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private DigitalGlitchProfile _profile;

    [Token(Token = "0x4004FCE")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private bool _useSourceProfile;

    [Token(Token = "0x4004FCF")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action m_Started;

    [Token(Token = "0x4004FD0")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action m_Completed;

    [Token(Token = "0x4004FD1")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action m_Stopped;

    [Token(Token = "0x17000DC0")]
    public DigitalGlitchProfile Profile
    {
        [Token(Token = "0x6005B85")]
        [Address(RVA = "0x1F7A9D0", Offset = "0x1F793D0", VA = "0x181F7A9D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B85 token=0x6005B85 RVA=0x1F7A9D0"); }
    }

    [Token(Token = "0x17000DC1")]
    public bool IsPlaying
    {
        [Token(Token = "0x6005B86")]
        [Address(RVA = "0xDACED0", Offset = "0xDAB8D0", VA = "0x180DACED0")]
        get
        {
            // Reimplemented token=0x06005B86 nativeRVA=0xDACED0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isPlaying;
        }
    }

    [Token(Token = "0x17000DC2")]
    public float PlaybackTime
    {
        [Token(Token = "0x6005B87")]
        [Address(RVA = "0x1F7AA70", Offset = "0x1F79470", VA = "0x181F7AA70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B87 token=0x6005B87 RVA=0x1F7AA70"); }
    }

    [Token(Token = "0x17000DC3")]
    public float PlaybackDuration
    {
        [Token(Token = "0x6005B88")]
        [Address(RVA = "0x1F7AAE0", Offset = "0x1F794E0", VA = "0x181F7AAE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B88 token=0x6005B88 RVA=0x1F7AAE0"); }
    }

    [Token(Token = "0x14000111")]
    public event Action Started
    {
        [Token(Token = "0x6005B89")]
        [Address(RVA = "0x1F7AAF0", Offset = "0x1F794F0", VA = "0x181F7AAF0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B89 token=0x6005B89 RVA=0x1F7AAF0"); }
        [Token(Token = "0x6005B8A")]
        [Address(RVA = "0x1F7ABE0", Offset = "0x1F795E0", VA = "0x181F7ABE0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B8A token=0x6005B8A RVA=0x1F7ABE0"); }
    }

    [Token(Token = "0x14000112")]
    public event Action Completed
    {
        [Token(Token = "0x6005B8B")]
        [Address(RVA = "0x1F7ACD0", Offset = "0x1F796D0", VA = "0x181F7ACD0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B8B token=0x6005B8B RVA=0x1F7ACD0"); }
        [Token(Token = "0x6005B8C")]
        [Address(RVA = "0x1F7ADC0", Offset = "0x1F797C0", VA = "0x181F7ADC0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B8C token=0x6005B8C RVA=0x1F7ADC0"); }
    }

    [Token(Token = "0x14000113")]
    public event Action Stopped
    {
        [Token(Token = "0x6005B8D")]
        [Address(RVA = "0x1F7AEB0", Offset = "0x1F798B0", VA = "0x181F7AEB0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B8D token=0x6005B8D RVA=0x1F7AEB0"); }
        [Token(Token = "0x6005B8E")]
        [Address(RVA = "0x1F7AFA0", Offset = "0x1F799A0", VA = "0x181F7AFA0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B8E token=0x6005B8E RVA=0x1F7AFA0"); }
    }

    [Token(Token = "0x6005B8F")]
    [Address(RVA = "0x1F7B090", Offset = "0x1F79A90", VA = "0x181F7B090")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B8F token=0x6005B8F RVA=0x1F7B090");
    }

    [Token(Token = "0x6005B90")]
    [Address(RVA = "0x1F7B200", Offset = "0x1F79C00", VA = "0x181F7B200")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B90 token=0x6005B90 RVA=0x1F7B200");
    }

    [Token(Token = "0x6005B91")]
    [Address(RVA = "0x1F7B210", Offset = "0x1F79C10", VA = "0x181F7B210")]
    public void Play()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B91 token=0x6005B91 RVA=0x1F7B210");
    }

    [Token(Token = "0x6005B92")]
    [Address(RVA = "0x1F7B360", Offset = "0x1F79D60", VA = "0x181F7B360")]
    public void Stop(bool invokeStoppedEvent = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B92 token=0x6005B92 RVA=0x1F7B360");
    }

    [Token(Token = "0x6005B93")]
    [Address(RVA = "0x1F7B480", Offset = "0x1F79E80", VA = "0x181F7B480")]
    public void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B93 token=0x6005B93 RVA=0x1F7B480");
    }

    [Token(Token = "0x6005B94")]
    [Address(RVA = "0x1F7C5E0", Offset = "0x1F7AFE0", VA = "0x181F7C5E0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B94 token=0x6005B94 RVA=0x1F7C5E0");
    }

    [Token(Token = "0x6005B95")]
    [Address(RVA = "0x1F7C610", Offset = "0x1F7B010", VA = "0x181F7C610")]
    private bool EnsureMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B95 token=0x6005B95 RVA=0x1F7C610");
    }

    [Token(Token = "0x6005B96")]
    [Address(RVA = "0x1F7C840", Offset = "0x1F7B240", VA = "0x181F7C840")]
    private void StartPlayback(bool invokeStartedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B96 token=0x6005B96 RVA=0x1F7C840");
    }

    [Token(Token = "0x6005B97")]
    [Address(RVA = "0x1F7C9A0", Offset = "0x1F7B3A0", VA = "0x181F7C9A0")]
    private void CompletePlayback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B97 token=0x6005B97 RVA=0x1F7C9A0");
    }

    [Token(Token = "0x6005B98")]
    [Address(RVA = "0x1F7C9F0", Offset = "0x1F7B3F0", VA = "0x181F7C9F0")]
    private void ApplySettings(
        DigitalGlitchProfile profile,
        float elapsed,
        bool hasBlur,
        bool hasPixelation,
        float blurProgress,
        float pixelationProgress,
        float overlayProgress
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B98 token=0x6005B98 RVA=0x1F7C9F0");
    }

    [Token(Token = "0x6005B99")]
    [Address(RVA = "0x1F7CE40", Offset = "0x1F7B840", VA = "0x181F7CE40")]
    private void ApplyBlurQualityKeyword(int blurQuality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B99 token=0x6005B99 RVA=0x1F7CE40");
    }

    [Token(Token = "0x6005B9A")]
    [Address(RVA = "0x1F7CED0", Offset = "0x1F7B8D0", VA = "0x181F7CED0")]
    private void GetActiveStages(out bool hasBlur, out bool hasPixelation, out bool hasOverlay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B9A token=0x6005B9A RVA=0x1F7CED0");
    }

    [Token(Token = "0x6005B9B")]
    [Address(RVA = "0x1F7D0E0", Offset = "0x1F7BAE0", VA = "0x181F7D0E0")]
    private void EvaluateSequentialStageProgress(
        float elapsed,
        bool hasBlur,
        bool hasPixelation,
        bool hasOverlay,
        out float blurProgress,
        out float pixelationProgress,
        out float overlayProgress
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B9B token=0x6005B9B RVA=0x1F7D0E0");
    }

    [Token(Token = "0x6005B9C")]
    [Address(RVA = "0x1F7D400", Offset = "0x1F7BE00", VA = "0x181F7D400")]
    private float CalculateSequentialPlaybackDuration(bool hasBlur, bool hasPixelation, bool hasOverlay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B9C token=0x6005B9C RVA=0x1F7D400");
    }

    [Token(Token = "0x6005B9D")]
    [Address(RVA = "0x1F7D600", Offset = "0x1F7C000", VA = "0x181F7D600")]
    private void ApplyOverlayAtlasSettings(DigitalGlitchProfile profile, float elapsed, bool hasBlur, bool hasPixelation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B9D token=0x6005B9D RVA=0x1F7D600");
    }

    [Token(Token = "0x6005B9E")]
    [Address(RVA = "0x1F7D970", Offset = "0x1F7C370", VA = "0x181F7D970")]
    private float CalculateOverlayAbsoluteStartTime(bool hasBlur, bool hasPixelation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B9E token=0x6005B9E RVA=0x1F7D970");
    }

    [Token(Token = "0x6005B9F")]
    [Address(RVA = "0x1F7DB00", Offset = "0x1F7C500", VA = "0x181F7DB00")]
    private float CalculatePlaybackDuration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005B9F token=0x6005B9F RVA=0x1F7DB00");
    }

    [Token(Token = "0x6005BA0")]
    [Address(RVA = "0x1F7DD20", Offset = "0x1F7C720", VA = "0x181F7DD20")]
    private static string GetBlurQualityKeyword(int blurQuality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BA0 token=0x6005BA0 RVA=0x1F7DD20");
    }

    [Token(Token = "0x6005BA1")]
    [Address(RVA = "0x1F7DDD0", Offset = "0x1F7C7D0", VA = "0x181F7DDD0")]
    private static int HashToAtlasCell(int frame, int seed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BA1 token=0x6005BA1 RVA=0x1F7DDD0");
    }

    [Token(Token = "0x6005BA2")]
    [Address(RVA = "0x1F7DE10", Offset = "0x1F7C810", VA = "0x181F7DE10")]
    private static int PositiveModulo(int value, int modulo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BA2 token=0x6005BA2 RVA=0x1F7DE10");
    }

    [Token(Token = "0x6005BA3")]
    [Address(RVA = "0x1F7DE30", Offset = "0x1F7C830", VA = "0x181F7DE30")]
    private static float EvaluateStageProgress(float elapsed, float startTime, float duration, float fadeInTime, float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BA3 token=0x6005BA3 RVA=0x1F7DE30");
    }

    [Token(Token = "0x6005BA4")]
    [Address(RVA = "0x1F7DF20", Offset = "0x1F7C920", VA = "0x181F7DF20")]
    private static float CalculateStageEndTime(float startTime, float duration, float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BA4 token=0x6005BA4 RVA=0x1F7DF20");
    }

    [Token(Token = "0x6005BA5")]
    [Address(RVA = "0x1F7DF60", Offset = "0x1F7C960", VA = "0x181F7DF60")]
    private static float Smooth01(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BA5 token=0x6005BA5 RVA=0x1F7DF60");
    }

    [Token(Token = "0x6005BA6")]
    [Address(RVA = "0x1F7DF90", Offset = "0x1F7C990", VA = "0x181F7DF90")]
    public DigitalGlitch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005BA6 token=0x6005BA6 RVA=0x1F7DF90");
    }
}
