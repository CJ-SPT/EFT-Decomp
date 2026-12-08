// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.PrecipitationOcclusionStructure;
using RenderStackStructure.RainfallDropsStructure;
using RenderStackStructure.WettingStructure;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x20034B5")]
public class PrecipitationController : IPrecipitation, IRainController, IDisposable
{
    [Serializable]
    [Token(Token = "0x20034B6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010D88")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010D89")]
        [FieldOffset(Offset = "0x8")]
        public static Func<RenderStack, VolumeValue<RainfallSettings>> _003C_003E9__40_0;

        [Token(Token = "0x4010D8A")]
        [FieldOffset(Offset = "0x10")]
        public static Func<RenderStack, VolumeValue<WettingSettings>> _003C_003E9__40_1;

        [Token(Token = "0x6014035")]
        [Address(RVA = "0x12DB480", Offset = "0x12D9E80", VA = "0x1812DB480")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014035 token=0x6014035 RVA=0x12DB480");
        }

        [Token(Token = "0x6014036")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014036 token=0x6014036 RVA=0x6C2000");
        }

        [Token(Token = "0x6014037")]
        [Address(RVA = "0x12DB520", Offset = "0x12D9F20", VA = "0x1812DB520")]
        internal VolumeValue<RainfallSettings> _003CInitialize_003Eb__40_0(RenderStack stack)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014037 token=0x6014037 RVA=0x12DB520");
        }

        [Token(Token = "0x6014038")]
        [Address(RVA = "0x12DB5C0", Offset = "0x12D9FC0", VA = "0x1812DB5C0")]
        internal VolumeValue<WettingSettings> _003CInitialize_003Eb__40_1(RenderStack stack)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014038 token=0x6014038 RVA=0x12DB5C0");
        }
    }

    [Token(Token = "0x4010D73")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _waterLevel;

    [Token(Token = "0x4010D74")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _rainIntensity;

    [Token(Token = "0x4010D75")]
    private const string RainKeyword = "Rain";

    [Token(Token = "0x4010D76")]
    private const string WinterSnowKeyword = "WINTER_SNOW";

    [Token(Token = "0x4010D77")]
    [FieldOffset(Offset = "0x8")]
    private static float _snowIntensity;

    [Token(Token = "0x4010D78")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private static Action<float> m_WettingChangedEvent;

    [Token(Token = "0x4010D79")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private static float Intensity__BackingField;

    [Token(Token = "0x4010D7A")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private static float Opaqueness__BackingField;

    [Token(Token = "0x4010D7B")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float Wetting__BackingField;

    [Token(Token = "0x4010D7C")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private static Vector3 FallingVectorV3__BackingField;

    [Token(Token = "0x4010D7D")]
    [FieldOffset(Offset = "0x18")]
    private readonly PrecipitationObstacleGroup _obstacles;

    [Token(Token = "0x4010D7E")]
    [FieldOffset(Offset = "0x20")]
    private readonly SnowFlakes _snowFlakes;

    [Token(Token = "0x4010D7F")]
    [FieldOffset(Offset = "0x28")]
    private readonly Bounds _bounds;

    [Token(Token = "0x4010D80")]
    [FieldOffset(Offset = "0x40")]
    private readonly Vector2 _puddleWaterLevel;

    [Token(Token = "0x4010D81")]
    [FieldOffset(Offset = "0x48")]
    private readonly RainSplashController _rainSplashController;

    [Token(Token = "0x4010D82")]
    [FieldOffset(Offset = "0x50")]
    private readonly RippleController _rippleController;

    [Token(Token = "0x4010D83")]
    [FieldOffset(Offset = "0x58")]
    private readonly SnowRippleController _snowRippleController;

    [Token(Token = "0x4010D84")]
    [FieldOffset(Offset = "0x60")]
    private IPrecipitationOcclusion _precipitationOcclusion;

    [Token(Token = "0x4010D85")]
    [FieldOffset(Offset = "0x68")]
    private VolumeValueObserver<RainfallSettings> _rainObserver;

    [Token(Token = "0x4010D86")]
    [FieldOffset(Offset = "0x70")]
    private VolumeValueObserver<WettingSettings> _wettingObserver;

    [Token(Token = "0x4010D87")]
    [FieldOffset(Offset = "0x78")]
    private bool _isInitialized;

    [Token(Token = "0x1700348C")]
    public static float Intensity
    {
        [Token(Token = "0x601401B")]
        [Address(RVA = "0x12D9080", Offset = "0x12D7A80", VA = "0x1812D9080")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601401B token=0x601401B RVA=0x12D9080"); }
        [Token(Token = "0x601401C")]
        [Address(RVA = "0x12D90E0", Offset = "0x12D7AE0", VA = "0x1812D90E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601401C token=0x601401C RVA=0x12D90E0"); }
    }

    [Token(Token = "0x1700348D")]
    public static float Opaqueness
    {
        [Token(Token = "0x601401D")]
        [Address(RVA = "0x12D9150", Offset = "0x12D7B50", VA = "0x1812D9150")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601401D token=0x601401D RVA=0x12D9150"); }
        [Token(Token = "0x601401E")]
        [Address(RVA = "0x12D91B0", Offset = "0x12D7BB0", VA = "0x1812D91B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601401E token=0x601401E RVA=0x12D91B0"); }
    }

    [Token(Token = "0x1700348E")]
    public float Wetting
    {
        [Token(Token = "0x601401F")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601401F nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Wetting__BackingField;
        }
        [Token(Token = "0x6014020")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06014020 nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Wetting__BackingField = value;
        }
    }

    [Token(Token = "0x1700348F")]
    public static float SnowIntensity
    {
        [Token(Token = "0x6014021")]
        [Address(RVA = "0x12D9220", Offset = "0x12D7C20", VA = "0x1812D9220")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014021 token=0x6014021 RVA=0x12D9220"); }
    }

    [Token(Token = "0x17003490")]
    public static ERainIntensity IntensityType
    {
        [Token(Token = "0x6014022")]
        [Address(RVA = "0x12D9280", Offset = "0x12D7C80", VA = "0x1812D9280")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014022 token=0x6014022 RVA=0x12D9280"); }
    }

    [Token(Token = "0x17003491")]
    public static Vector3 FallingVectorV3
    {
        [Token(Token = "0x6014023")]
        [Address(RVA = "0x12D9350", Offset = "0x12D7D50", VA = "0x1812D9350")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014023 token=0x6014023 RVA=0x12D9350"); }
        [Token(Token = "0x6014024")]
        [Address(RVA = "0x12D93C0", Offset = "0x12D7DC0", VA = "0x1812D93C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014024 token=0x6014024 RVA=0x12D93C0"); }
    }

    [Token(Token = "0x14000404")]
    public static event Action<float> WettingChangedEvent
    {
        [Token(Token = "0x6014019")]
        [Address(RVA = "0x12D8DA0", Offset = "0x12D77A0", VA = "0x1812D8DA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014019 token=0x6014019 RVA=0x12D8DA0"); }
        [Token(Token = "0x601401A")]
        [Address(RVA = "0x12D8F10", Offset = "0x12D7910", VA = "0x1812D8F10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601401A token=0x601401A RVA=0x12D8F10"); }
    }

    [Token(Token = "0x6014025")]
    [Address(RVA = "0x12D9430", Offset = "0x12D7E30", VA = "0x1812D9430")]
    public PrecipitationController(
        PrecipitationObstacleGroup obstacles,
        SnowFlakes snowFlakes,
        Bounds bounds,
        Vector2 puddleWaterLevel,
        RainSplashController rainSplashController,
        RippleController rippleController,
        SnowRippleController snowRippleController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014025 token=0x6014025 RVA=0x12D9430");
    }

    [Token(Token = "0x6014026")]
    [Address(RVA = "0x12D9610", Offset = "0x12D8010", VA = "0x1812D9610")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014026 token=0x6014026 RVA=0x12D9610");
    }

    [Token(Token = "0x6014027")]
    [Address(RVA = "0x12DA1C0", Offset = "0x12D8BC0", VA = "0x1812DA1C0", Slot = "10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014027 token=0x6014027 RVA=0x12DA1C0");
    }

    [Token(Token = "0x6014028")]
    [Address(RVA = "0x12DA340", Offset = "0x12D8D40", VA = "0x1812DA340", Slot = "4")]
    public bool CheckIfCameraUnderRain(Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014028 token=0x6014028 RVA=0x12DA340");
    }

    [Token(Token = "0x6014029")]
    [Address(RVA = "0x12DA430", Offset = "0x12D8E30", VA = "0x1812DA430")]
    public void ControlRain(in Vector3 rainDirection, float rain, float layingWater, float cloudiness, float hour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014029 token=0x6014029 RVA=0x12DA430");
    }

    [Token(Token = "0x601402A")]
    [Address(RVA = "0x12DA850", Offset = "0x12D9250", VA = "0x1812DA850", Slot = "7")]
    public void SetWetting(float wetting, float fogginess, Vector2 mainWind, float t01)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601402A token=0x601402A RVA=0x12DA850");
    }

    [Token(Token = "0x601402B")]
    [Address(RVA = "0x12DAA90", Offset = "0x12D9490", VA = "0x1812DAA90")]
    private void RefreshPrecipitationOcclusion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601402B token=0x601402B RVA=0x12DAA90");
    }

    [Token(Token = "0x601402C")]
    [Address(RVA = "0x12DAC40", Offset = "0x12D9640", VA = "0x1812DAC40")]
    private void ApplySurfaceSnow(bool winter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601402C token=0x601402C RVA=0x12DAC40");
    }

    [Token(Token = "0x601402D")]
    [Address(RVA = "0x12DAE50", Offset = "0x12D9850", VA = "0x1812DAE50")]
    private static void ApplySurfaceDrops(float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601402D token=0x601402D RVA=0x12DAE50");
    }

    [Token(Token = "0x601402E")]
    [Address(RVA = "0x12DAF60", Offset = "0x12D9960", VA = "0x1812DAF60")]
    private void ApplyRain(RainfallSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601402E token=0x601402E RVA=0x12DAF60");
    }

    [Token(Token = "0x601402F")]
    [Address(RVA = "0x12DB110", Offset = "0x12D9B10", VA = "0x1812DB110")]
    private void ApplyWetting(WettingSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601402F token=0x601402F RVA=0x12DB110");
    }

    [Token(Token = "0x6014030")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void SetDebugRain(bool b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014030 token=0x6014030 RVA=0x6C2000");
    }

    [Token(Token = "0x6014031")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public void DisableEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014031 token=0x6014031 RVA=0x6C2000");
    }

    [Token(Token = "0x6014032")]
    [Address(RVA = "0x12DB1D0", Offset = "0x12D9BD0", VA = "0x1812DB1D0")]
    private void ControlSnow(float precipitation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014032 token=0x6014032 RVA=0x12DB1D0");
    }

    [Token(Token = "0x6014033")]
    [Address(RVA = "0x12DB3E0", Offset = "0x12D9DE0", VA = "0x1812DB3E0")]
    static PrecipitationController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014033 token=0x6014033 RVA=0x12DB3E0");
    }

    [Token(Token = "0x6014034")]
    [Address(RVA = "0x12DB470", Offset = "0x12D9E70", VA = "0x1812DB470", Slot = "6")]
    private void IRainController_002EControlRain(in Vector3 rainDirection, float rain, float layingWater, float cloudiness, float hour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014034 token=0x6014034 RVA=0x12DB470");
    }
}
