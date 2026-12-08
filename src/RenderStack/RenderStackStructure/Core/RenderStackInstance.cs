// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using RenderStackStructure.Volumes;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003C4")]
public static class RenderStackInstance
{
    [Token(Token = "0x40018D5")]
    [FieldOffset(Offset = "0x0")]
    private static RenderStack _instance;

    [Token(Token = "0x40018D6")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private static Action m_Changed;

    [Token(Token = "0x17000932")]
    public static RenderStack Instance
    {
        [Token(Token = "0x6001951")]
        [Address(RVA = "0x4A81C60", Offset = "0x4A80660", VA = "0x184A81C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001951 token=0x6001951 RVA=0x4A81C60"); }
    }

    [Token(Token = "0x17000933")]
    public static bool IsInitialized
    {
        [Token(Token = "0x6001954")]
        [Address(RVA = "0x4A81EC0", Offset = "0x4A808C0", VA = "0x184A81EC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001954 token=0x6001954 RVA=0x4A81EC0"); }
    }

    [Token(Token = "0x17000934")]
    public static RenderStackVolumeSystem VolumeSystem
    {
        [Token(Token = "0x6001955")]
        [Address(RVA = "0x4A81F00", Offset = "0x4A80900", VA = "0x184A81F00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001955 token=0x6001955 RVA=0x4A81F00"); }
    }

    [Token(Token = "0x1400001F")]
    public static event Action Changed
    {
        [Token(Token = "0x6001952")]
        [Address(RVA = "0x4A81CA0", Offset = "0x4A806A0", VA = "0x184A81CA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001952 token=0x6001952 RVA=0x4A81CA0"); }
        [Token(Token = "0x6001953")]
        [Address(RVA = "0x4A81DB0", Offset = "0x4A807B0", VA = "0x184A81DB0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001953 token=0x6001953 RVA=0x4A81DB0"); }
    }

    [Token(Token = "0x6001956")]
    [Address(RVA = "0x4A81F50", Offset = "0x4A80950", VA = "0x184A81F50")]
    public static CameraRenderer FindRenderer(CameraType cameraType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001956 token=0x6001956 RVA=0x4A81F50");
    }

    [Token(Token = "0x6001957")]
    [Address(RVA = "0x4A81FB0", Offset = "0x4A809B0", VA = "0x184A81FB0")]
    public static void Initialize(Profile profile, RenderStackVolumeSystem volumeSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001957 token=0x6001957 RVA=0x4A81FB0");
    }

    [Token(Token = "0x6001958")]
    [Address(RVA = "0x4A82310", Offset = "0x4A80D10", VA = "0x184A82310")]
    public static void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001958 token=0x6001958 RVA=0x4A82310");
    }

    [Token(Token = "0x6001959")]
    [Address(RVA = "0x4A82480", Offset = "0x4A80E80", VA = "0x184A82480")]
    public static RenderStack RecordState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001959 token=0x6001959 RVA=0x4A82480");
    }

    [Token(Token = "0x600195A")]
    [Address(RVA = "0x4A82530", Offset = "0x4A80F30", VA = "0x184A82530")]
    public static void RestoreState(RenderStack renderStack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600195A token=0x600195A RVA=0x4A82530");
    }

    [Token(Token = "0x600195B")]
    [Address(RVA = "0x4A825E0", Offset = "0x4A80FE0", VA = "0x184A825E0")]
    public static void SetAntialiasing(AntialiasingSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600195B token=0x600195B RVA=0x4A825E0");
    }

    [Token(Token = "0x600195C")]
    [Address(RVA = "0x4A82660", Offset = "0x4A81060", VA = "0x184A82660")]
    public static void SetAntialiasingForTargetCamera(CameraType cameraType, AntialiasingSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600195C token=0x600195C RVA=0x4A82660");
    }

    [Token(Token = "0x600195D")]
    [Address(RVA = "0x4A82700", Offset = "0x4A81100", VA = "0x184A82700")]
    public static void SetUpscaler(UpscalerSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600195D token=0x600195D RVA=0x4A82700");
    }

    [Token(Token = "0x600195E")]
    [Address(RVA = "0x4A82780", Offset = "0x4A81180", VA = "0x184A82780")]
    public static void SetUpscalerForTargetCamera(CameraType cameraType, UpscalerSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600195E token=0x600195E RVA=0x4A82780");
    }

    [Token(Token = "0x600195F")]
    [Address(RVA = "0x4A82820", Offset = "0x4A81220", VA = "0x184A82820")]
    public static void SetTemporalShaderKeywordsForTargetCamera(CameraType cameraType, bool taaEnabled, bool dlssEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600195F token=0x600195F RVA=0x4A82820");
    }

    [Token(Token = "0x6001960")]
    [Address(RVA = "0x1DDBB40", Offset = "0x1DDA540", VA = "0x181DDBB40")]
    public static void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001960 token=0x6001960 RVA=0x1DDBB40");
    }

    [Token(Token = "0x6001961")]
    [Address(RVA = "0x4A82900", Offset = "0x4A81300", VA = "0x184A82900")]
    public static void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001961 token=0x6001961 RVA=0x4A82900");
    }

    [Token(Token = "0x6001962")]
    public static T GetFeature<T>()
        where T : class, IFeature
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001962 token=0x6001962 RVA=unavailable");
    }

    [Token(Token = "0x6001963")]
    [Address(RVA = "0x4A82970", Offset = "0x4A81370", VA = "0x184A82970")]
    public static void RegisterCamera(CameraInfo cameraInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001963 token=0x6001963 RVA=0x4A82970");
    }

    [Token(Token = "0x6001964")]
    [Address(RVA = "0x4A829F0", Offset = "0x4A813F0", VA = "0x184A829F0")]
    public static void UnregisterCamera(CameraType cameraType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001964 token=0x6001964 RVA=0x4A829F0");
    }

    [Token(Token = "0x6001965")]
    public static TImageEffect GetImageEffect<TImageEffect>(CameraType cameraType)
        where TImageEffect : class, IImageEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001965 token=0x6001965 RVA=unavailable");
    }

    [Token(Token = "0x6001966")]
    [Address(RVA = "0x4A82A80", Offset = "0x4A81480", VA = "0x184A82A80")]
    public static IImageEffect GetImageEffect(CameraType cameraType, Type imageEffectType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001966 token=0x6001966 RVA=0x4A82A80");
    }

    [Token(Token = "0x6001967")]
    [Address(RVA = "0x4A82B30", Offset = "0x4A81530", VA = "0x184A82B30")]
    private static void NotifyChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001967 token=0x6001967 RVA=0x4A82B30");
    }
}
