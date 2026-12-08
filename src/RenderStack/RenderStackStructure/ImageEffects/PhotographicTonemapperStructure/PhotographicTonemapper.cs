// NATIVE-BACKED GAME SOURCE. Tone-mapping and curve behavior; original reviewed leaves retained.
// Evidence: evidence/renderstack-tone-mapping-recovery.json; evidence/renderstack-tone-mapping-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ImageEffects.PhotographicTonemapperStructure;

[Token(Token = "0x2000060")]
public class PhotographicTonemapper : IImageEffect
{
    [Token(Token = "0x40002E5")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int RangeScaleId = Shader.PropertyToID("_RangeScale");

    [Token(Token = "0x40002E6")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int CurveId = Shader.PropertyToID("_Curve");

    [Token(Token = "0x40002E7")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int ExposureAdjustmentId = Shader.PropertyToID("_ExposureAdjustment");

    [Token(Token = "0x40002E8")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int AdaptionSpeedId = Shader.PropertyToID("_AdaptionSpeed");

    [Token(Token = "0x40002E9")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int HDRParamsId = Shader.PropertyToID("_HdrParams");

    [Token(Token = "0x40002EA")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int SmallTexId = Shader.PropertyToID("_SmallTex");

    [Token(Token = "0x40002EB")]
    [FieldOffset(Offset = "0x10")]
    private readonly PhotographicTonemapperProfile _profile;

    [Token(Token = "0x40002EC")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x40002ED")]
    [FieldOffset(Offset = "0x20")]
    private readonly Texture2D _curveTex;

    [Token(Token = "0x40002EE")]
    [FieldOffset(Offset = "0x28")]
    private AnimationCurve _remapCurve;

    [Token(Token = "0x40002EF")]
    [FieldOffset(Offset = "0x30")]
    private RenderTexture _adaptationRt;

    [Token(Token = "0x40002F0")]
    [FieldOffset(Offset = "0x38")]
    private int[] _downsampleTargets = Array.Empty<int>();

    [Token(Token = "0x40002F1")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x40002F2")]
    [FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private float Exposure__BackingField;

    [Token(Token = "0x40002F3")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private float MiddleGrey__BackingField;

    [Token(Token = "0x40002F4")]
    [FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private float White__BackingField;

    [Token(Token = "0x40002F5")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private float AdaptionSpeed__BackingField;

    [Token(Token = "0x40002F6")]
    [FieldOffset(Offset = "0x54")]
    [CompilerGenerated]
    private AdaptiveTexSize AdaptiveTextureSize__BackingField;

    [Token(Token = "0x40002F7")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Mode Mode__BackingField;

    [Token(Token = "0x17000100")]
    public bool IsEnabled
    {
        [Token(Token = "0x600024D")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600024D nativeRVA=0x756830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x600024E")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600024E nativeRVA=0x756840.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x17000101")]
    public float Exposure
    {
        [Token(Token = "0x600024F")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600024F nativeRVA=0xE16DA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Exposure__BackingField;
        }
        [Token(Token = "0x6000250")]
        [Address(RVA = "0xE16DB0", Offset = "0xE157B0", VA = "0x180E16DB0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000250 nativeRVA=0xE16DB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Exposure__BackingField = value;
        }
    }

    [Token(Token = "0x17000102")]
    public float MiddleGrey
    {
        [Token(Token = "0x6000251")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000251 nativeRVA=0xCCD1F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.MiddleGrey__BackingField;
        }
        [Token(Token = "0x6000252")]
        [Address(RVA = "0xE16DC0", Offset = "0xE157C0", VA = "0x180E16DC0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000252 nativeRVA=0xE16DC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.MiddleGrey__BackingField = value;
        }
    }

    [Token(Token = "0x17000103")]
    public float White
    {
        [Token(Token = "0x6000253")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000253 nativeRVA=0xE486D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.White__BackingField;
        }
        [Token(Token = "0x6000254")]
        [Address(RVA = "0xE486E0", Offset = "0xE470E0", VA = "0x180E486E0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000254 nativeRVA=0xE486E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.White__BackingField = value;
        }
    }

    [Token(Token = "0x17000104")]
    public float AdaptionSpeed
    {
        [Token(Token = "0x6000255")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000255 nativeRVA=0x8613C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.AdaptionSpeed__BackingField;
        }
        [Token(Token = "0x6000256")]
        [Address(RVA = "0x8A9140", Offset = "0x8A7B40", VA = "0x1808A9140")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000256 nativeRVA=0x8A9140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.AdaptionSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x17000105")]
    public AdaptiveTexSize AdaptiveTextureSize
    {
        [Token(Token = "0x6000257")]
        [Address(RVA = "0xDBE320", Offset = "0xDBCD20", VA = "0x180DBE320")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000257 nativeRVA=0xDBE320.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.AdaptiveTextureSize__BackingField;
        }
        [Token(Token = "0x6000258")]
        [Address(RVA = "0xDBE330", Offset = "0xDBCD30", VA = "0x180DBE330")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000258 nativeRVA=0xDBE330.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.AdaptiveTextureSize__BackingField = value;
        }
    }

    [Token(Token = "0x17000106")]
    public Mode Mode
    {
        [Token(Token = "0x6000259")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000259 nativeRVA=0xCB3470.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Mode__BackingField;
        }
        [Token(Token = "0x600025A")]
        [Address(RVA = "0xCC40B0", Offset = "0xCC2AB0", VA = "0x180CC40B0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600025A nativeRVA=0xCC40B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Mode__BackingField = value;
        }
    }

    [Token(Token = "0x600025B")]
    [Address(RVA = "0x4A11B80", Offset = "0x4A10580", VA = "0x184A11B80")]
    public PhotographicTonemapper(PhotographicTonemapperProfile profile)
    {
        // Reimplemented token=0x0600025B; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        IsEnabled = profile.IsEnabled;
        Exposure = profile.Exposure;
        MiddleGrey = profile.MiddleGrey;
        White = profile.White;
        AdaptionSpeed = profile.AdaptionSpeed;
        AdaptiveTextureSize = profile.AdaptiveTextureSize;
        Mode = profile.Mode;
        _profile = profile;
        _remapCurve = new AnimationCurve(_profile.Curve.keys);
        _material = new Material(profile.Shader);
        _curveTex = CreateCurveTex();
    }

    [Token(Token = "0x600025C")]
    [Address(RVA = "0x4A11F90", Offset = "0x4A10990", VA = "0x184A11F90", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x0600025C; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        RenderStackUtils.SafeDestroy(_material);
        RenderStackUtils.SafeDestroy(_curveTex);
        RenderStackUtils.SafeDestroy(_adaptationRt);
        _adaptationRt = null;
    }

    [Token(Token = "0x600025D")]
    [Address(RVA = "0x4A12050", Offset = "0x4A10A50", VA = "0x184A12050", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x0600025D; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        switch (Mode)
        {
            case Mode.SimpleReinhard:
                RenderSimpleReinhard(context);
                break;
            case Mode.UserCurve:
                RenderUserCurve(context);
                break;
            case Mode.Hable:
                RenderHable(context);
                break;
            case Mode.Photographic:
                RenderPhotographic(context);
                break;
            case Mode.OptimizedHejiDawson:
                RenderOptimizedHejiDawson(context);
                break;
            case Mode.AdaptiveReinhard:
                RenderAdaptiveReinhard(context);
                break;
            case Mode.AdaptiveReinhardAutoWhite:
                RenderAdaptiveReinhardAutoWhite(context);
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
        return RenderResult.Execute;
    }

    [Token(Token = "0x600025E")]
    [Address(RVA = "0x4A12610", Offset = "0x4A11010", VA = "0x184A12610")]
    private void RenderSimpleReinhard(ImageEffectContext context)
    {
        // Reimplemented token=0x0600025E; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        Exposure = Mathf.Max(Exposure, 0.001f);
        context.CommandBuffer.SetGlobalFloat(ExposureAdjustmentId, Exposure);
        context.CommandBuffer.Blit(context.Source, context.Destination, _material, 6);
    }

    [Token(Token = "0x600025F")]
    [Address(RVA = "0x4A127D0", Offset = "0x4A111D0", VA = "0x184A127D0")]
    private void RenderUserCurve(ImageEffectContext context)
    {
        // Reimplemented token=0x0600025F; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        float scale = UpdateCurve();
        context.CommandBuffer.SetGlobalFloat(RangeScaleId, scale);
        context.CommandBuffer.SetGlobalTexture(CurveId, _curveTex, RenderTextureSubElement.Default);
        context.CommandBuffer.Blit(context.Source, context.Destination, _material, 4);
    }

    [Token(Token = "0x6000260")]
    [Address(RVA = "0x4A12A70", Offset = "0x4A11470", VA = "0x184A12A70")]
    private void RenderHable(ImageEffectContext context)
    {
        // Reimplemented token=0x06000260; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        Exposure = Mathf.Max(Exposure, 0.001f);
        context.CommandBuffer.SetGlobalFloat(ExposureAdjustmentId, Exposure);
        context.CommandBuffer.Blit(context.Source, context.Destination, _material, 5);
    }

    [Token(Token = "0x6000261")]
    [Address(RVA = "0x4A12C30", Offset = "0x4A11630", VA = "0x184A12C30")]
    private void RenderPhotographic(ImageEffectContext context)
    {
        // Reimplemented token=0x06000261; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        Exposure = Mathf.Max(Exposure, 0.001f);
        context.CommandBuffer.SetGlobalFloat(ExposureAdjustmentId, Exposure);
        context.CommandBuffer.Blit(context.Source, context.Destination, _material, 8);
    }

    [Token(Token = "0x6000262")]
    [Address(RVA = "0x4A12DF0", Offset = "0x4A117F0", VA = "0x184A12DF0")]
    private void RenderOptimizedHejiDawson(ImageEffectContext context)
    {
        // Reimplemented token=0x06000262; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        Exposure = Mathf.Max(Exposure, 0.001f);
        context.CommandBuffer.SetGlobalFloat(ExposureAdjustmentId, Exposure);
        context.CommandBuffer.Blit(context.Source, context.Destination, _material, 7);
    }

    [Token(Token = "0x6000263")]
    [Address(RVA = "0x4A12FB0", Offset = "0x4A119B0", VA = "0x184A12FB0")]
    private void RenderAdaptiveReinhard(ImageEffectContext context)
    {
        // Reimplemented token=0x06000263; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        RenderAdaptive(context, false);
    }

    [Token(Token = "0x6000264")]
    [Address(RVA = "0x4A12FC0", Offset = "0x4A119C0", VA = "0x184A12FC0")]
    private void RenderAdaptiveReinhardAutoWhite(ImageEffectContext context)
    {
        // Reimplemented token=0x06000264; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        RenderAdaptive(context, true);
    }

    [Token(Token = "0x6000265")]
    [Address(RVA = "0x4A12FD0", Offset = "0x4A119D0", VA = "0x184A12FD0")]
    private void RenderAdaptive(ImageEffectContext context, bool autoWhite)
    {
        // Reimplemented token=0x06000265; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        CommandBuffer command = context.CommandBuffer;
        RenderTextureFormat format = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RGHalf)
            ? RenderTextureFormat.RGHalf
            : RenderTextureFormat.DefaultHDR;
        bool created = EnsureAdaptationRenderTexture(format);
        int size = (int)AdaptiveTextureSize;
        int fullTarget = context.TargetPool.Get();
        command.GetTemporaryRT(fullTarget, size, size, 0, FilterMode.Bilinear, format, RenderTextureReadWrite.Default, 1, false);
        command.Blit(context.Source, fullTarget);
        float logarithm = Mathf.Log(size, 2f);
        int count = logarithm >= -2147483648f && logarithm < 2147483648f ? (int)logarithm : int.MinValue;
        if (_downsampleTargets.Length != count)
        {
            _downsampleTargets = new int[count];
        }
        int[] targets = _downsampleTargets;
        int targetSize = size / 2;
        for (int i = 0; i < count; i++)
        {
            targets[i] = context.TargetPool.Get();
            command.GetTemporaryRT(
                targets[i],
                targetSize,
                targetSize,
                0,
                FilterMode.Bilinear,
                format,
                RenderTextureReadWrite.Default,
                1,
                false
            );
            targetSize = Mathf.Max(1, targetSize / 2);
        }
        command.Blit(fullTarget, targets[0], _material, 1);
        for (int i = 0; i < count - 1; i++)
        {
            if (autoWhite)
            {
                command.Blit(targets[i], targets[i + 1], _material, 9);
            }
            else
            {
                command.Blit(targets[i], targets[i + 1]);
            }
        }
        int smallest = targets[count - 1];
        AdaptionSpeed = Mathf.Max(AdaptionSpeed, 0.001f);
        command.SetGlobalFloat(AdaptionSpeedId, AdaptionSpeed);
        command.Blit(smallest, _adaptationRt, _material, created ? 3 : 2);
        MiddleGrey = Mathf.Max(MiddleGrey, 0.001f);
        command.SetGlobalVector(HDRParamsId, new Vector4(MiddleGrey, MiddleGrey, MiddleGrey, White * White));
        command.SetGlobalTexture(SmallTexId, _adaptationRt, RenderTextureSubElement.Default);
        command.Blit(context.Source, context.Destination, _material, autoWhite ? 10 : 0);
        for (int i = 0; i < count; i++)
        {
            command.ReleaseTemporaryRT(targets[i]);
        }
        command.ReleaseTemporaryRT(fullTarget);
    }

    [Token(Token = "0x6000266")]
    [Address(RVA = "0x4A13CD0", Offset = "0x4A126D0", VA = "0x184A13CD0")]
    private bool EnsureAdaptationRenderTexture(RenderTextureFormat format)
    {
        // Reimplemented token=0x06000266; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        if (_adaptationRt)
        {
            return false;
        }
        RenderTexture texture = new RenderTexture(1, 1, 0, format)
        {
            name = "Tonemapping Adaptation RT",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.DontSave,
        };
        _adaptationRt = texture;
        _adaptationRt.Create();
        return true;
    }

    [Token(Token = "0x6000267")]
    [Address(RVA = "0x4A13EC0", Offset = "0x4A128C0", VA = "0x184A13EC0")]
    private float UpdateCurve()
    {
        // Reimplemented token=0x06000267; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        if (_remapCurve.length < 1)
        {
            _remapCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(2f, 1f));
        }
        float horizon = 1f;
        if (_remapCurve.length > 0)
        {
            AnimationCurve curve = _remapCurve;
            horizon = curve[curve.length - 1].time;
        }
        for (float position = 0f; position <= 1f; position += 1f / 255f)
        {
            float value = _remapCurve.Evaluate(position * horizon);
            _curveTex.SetPixel(Mathf.FloorToInt(position * 255f), 0, new Color(value, value, value, 1f));
        }
        _curveTex.Apply(true, false);
        return 1f / horizon;
    }

    [Token(Token = "0x6000268")]
    [Address(RVA = "0x4A14360", Offset = "0x4A12D60", VA = "0x184A14360")]
    private Texture2D CreateCurveTex()
    {
        // Reimplemented token=0x06000268; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        if (Mode != Mode.UserCurve)
        {
            return null;
        }
        return new Texture2D(256, 1, TextureFormat.ARGB32, 1, true)
        {
            name = "Tonemapping Curve",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.DontSave,
        };
    }

    // Original initializer token=0x06000269 nativeRVA=0x4A14480; field initializers preserve BeforeFieldInit.
}
