// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.WaterStructure;

[Token(Token = "0x20000FD")]
public class UnderwaterIds
{
    [Token(Token = "0x40007D4")]
    [FieldOffset(Offset = "0x0")]
    public static readonly int CameraColorBufferId;

    [Token(Token = "0x40007D5")]
    [FieldOffset(Offset = "0x4")]
    public static readonly int CameraColorBlurBufferId;

    [Token(Token = "0x40007D6")]
    [FieldOffset(Offset = "0x8")]
    public static readonly int UnderwaterMaskId;

    [Token(Token = "0x40007D7")]
    [FieldOffset(Offset = "0xC")]
    public static readonly int FrustumCornersWSId;

    [Token(Token = "0x40007D8")]
    [FieldOffset(Offset = "0x10")]
    public static readonly int CameraWSId;

    [Token(Token = "0x40007D9")]
    [FieldOffset(Offset = "0x14")]
    public static readonly int UnityMatrixInvViewProjId;

    [Token(Token = "0x40007DA")]
    [FieldOffset(Offset = "0x18")]
    public static readonly int WaterIORId;

    [Token(Token = "0x40007DB")]
    [FieldOffset(Offset = "0x1C")]
    public static readonly int NormalXZDepthDampingId;

    [Token(Token = "0x40007DC")]
    [FieldOffset(Offset = "0x20")]
    public static readonly int NormalYDampingId;

    [Token(Token = "0x40007DD")]
    [FieldOffset(Offset = "0x24")]
    public static readonly int FogColorId;

    [Token(Token = "0x40007DE")]
    [FieldOffset(Offset = "0x28")]
    public static readonly int SpecularId;

    [Token(Token = "0x40007DF")]
    [FieldOffset(Offset = "0x2C")]
    public static readonly int SmoothnessId;

    [Token(Token = "0x40007E0")]
    [FieldOffset(Offset = "0x30")]
    public static readonly int FresnelPowerId;

    [Token(Token = "0x40007E1")]
    [FieldOffset(Offset = "0x34")]
    public static readonly int ReflectionPowerId;

    [Token(Token = "0x40007E2")]
    [FieldOffset(Offset = "0x38")]
    public static readonly int AdditionalLightDampingId;

    [Token(Token = "0x40007E3")]
    [FieldOffset(Offset = "0x3C")]
    public static readonly int UnderwaterSurfaceTranslucencyId;

    [Token(Token = "0x40007E4")]
    [FieldOffset(Offset = "0x40")]
    public static readonly int DepthAttenId;

    [Token(Token = "0x40007E5")]
    [FieldOffset(Offset = "0x44")]
    public static readonly int DensityId;

    [Token(Token = "0x40007E6")]
    [FieldOffset(Offset = "0x48")]
    public static readonly int FogDistanceId;

    [Token(Token = "0x40007E7")]
    [FieldOffset(Offset = "0x4C")]
    public static readonly int InvFadeId;

    [Token(Token = "0x40007E8")]
    [FieldOffset(Offset = "0x50")]
    public static readonly int MaxFogLightDepthId;

    [Token(Token = "0x40007E9")]
    [FieldOffset(Offset = "0x54")]
    public static readonly int MaxDirLightDepthId;

    [Token(Token = "0x40007EA")]
    [FieldOffset(Offset = "0x58")]
    public static readonly int AbsorptionMaxHeightId;

    [Token(Token = "0x40007EB")]
    [FieldOffset(Offset = "0x5C")]
    public static readonly int AbsorptionHeightId;

    [Token(Token = "0x40007EC")]
    [FieldOffset(Offset = "0x60")]
    public static readonly int AbsorptionStrengthId;

    [Token(Token = "0x40007ED")]
    [FieldOffset(Offset = "0x64")]
    public static readonly int AbsorptionDepthId;

    [Token(Token = "0x40007EE")]
    [FieldOffset(Offset = "0x68")]
    public static readonly int AbsorptionCancellationId;

    [Token(Token = "0x40007EF")]
    [FieldOffset(Offset = "0x6C")]
    public static readonly int AbsorptionColorStrengthId;

    [Token(Token = "0x40007F0")]
    [FieldOffset(Offset = "0x70")]
    public static readonly int ScatteringColorId;

    [Token(Token = "0x40007F1")]
    [FieldOffset(Offset = "0x74")]
    public static readonly int ScatteringPowerId;

    [Token(Token = "0x40007F2")]
    [FieldOffset(Offset = "0x78")]
    public static readonly int ScatteringNormalInfluenceId;

    [Token(Token = "0x40007F3")]
    [FieldOffset(Offset = "0x7C")]
    public static readonly int ScatteringOcclusionId;

    [Token(Token = "0x40007F4")]
    [FieldOffset(Offset = "0x80")]
    public static readonly int ScatteringIntensityId;

    [Token(Token = "0x40007F5")]
    [FieldOffset(Offset = "0x84")]
    public static readonly int RefractionIntensityId;

    [Token(Token = "0x40007F6")]
    [FieldOffset(Offset = "0x88")]
    public static readonly int RefractionScaleId;

    [Token(Token = "0x40007F7")]
    [FieldOffset(Offset = "0x8C")]
    public static readonly int RefractionSpeedId;

    [Token(Token = "0x40007F8")]
    public const string WATER_MASK_SAMPLE = "WATER MASK";

    [Token(Token = "0x40007F9")]
    public const string UNDERWATER_SAMPLE = "UNDERWATER";

    [Token(Token = "0x40007FA")]
    public const string WATER_CONFIGURE_TARGET_SAMPLE = "WATER CONFIGURE TARGET";

    [Token(Token = "0x40007FB")]
    public const string WATER_BLUR_TARGET_SAMPLE = "WATER BLUR TARGET";

    [Token(Token = "0x40007FC")]
    public const string WATER_DOWNSAMPLE_BLUR_TARGET_SAMPLE = "WATER DOWNSAMPLE BLUR TARGET";

    [Token(Token = "0x40007FD")]
    public const string WATER_UPSAMPLE_BLUR_TARGET_SAMPLE = "WATER UPSAMPLE BLUR TARGET";

    [Token(Token = "0x40007FE")]
    public const string UNDERWATER_DOWNSAMPLE_TEMP = "_Underwater_Downsample";

    [Token(Token = "0x40007FF")]
    public const string UNDERWATER_UPSAMPLE_TEMP = "_Underwater_Upsample";

    [Token(Token = "0x60006FD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public UnderwaterIds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006FD token=0x60006FD RVA=0x6C2000");
    }

    [Token(Token = "0x60006FE")]
    [Address(RVA = "0x4AC6440", Offset = "0x4AC4E40", VA = "0x184AC6440")]
    static UnderwaterIds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006FE token=0x60006FE RVA=0x4AC6440");
    }
}
