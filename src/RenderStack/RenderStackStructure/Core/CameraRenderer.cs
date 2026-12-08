// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using Unity.Profiling;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003CA")]
public class CameraRenderer
{
    [Token(Token = "0x20003CB")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40018F8")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<float>.Normalizer _003C0_003E__NormalizeFov;
    }

    [Token(Token = "0x40018EE")]
    [FieldOffset(Offset = "0x0")]
    private static readonly ProfilerMarker CullMarker;

    [Token(Token = "0x40018EF")]
    [FieldOffset(Offset = "0x10")]
    private readonly FeatureContext _context;

    [Token(Token = "0x40018F0")]
    [FieldOffset(Offset = "0x18")]
    private readonly ImageEffects _imageEffects;

    [Token(Token = "0x40018F1")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<IFeatureRenderer> _renderers;

    [Token(Token = "0x40018F2")]
    [FieldOffset(Offset = "0x28")]
    private readonly IPresenter _presenter;

    [Token(Token = "0x40018F3")]
    [FieldOffset(Offset = "0x30")]
    private readonly CameraScope _scope;

    [Token(Token = "0x40018F4")]
    [FieldOffset(Offset = "0x38")]
    private IAntialiasing _antialiasing;

    [Token(Token = "0x40018F5")]
    [FieldOffset(Offset = "0x40")]
    private IUpscaler _upscaler;

    [Token(Token = "0x40018F6")]
    [FieldOffset(Offset = "0x48")]
    private Vector2Int _outputSize;

    [Token(Token = "0x40018F7")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly VolumeValue<float> Fov__BackingField;

    [Token(Token = "0x1700093B")]
    public Camera Camera
    {
        [Token(Token = "0x6001981")]
        [Address(RVA = "0x19FEF00", Offset = "0x19FD900", VA = "0x1819FEF00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001981 token=0x6001981 RVA=0x19FEF00"); }
    }

    [Token(Token = "0x1700093C")]
    public RenderStackStructure.Data.CameraType CameraType
    {
        [Token(Token = "0x6001982")]
        [Address(RVA = "0x1B0CEC0", Offset = "0x1B0B8C0", VA = "0x181B0CEC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001982 token=0x6001982 RVA=0x1B0CEC0"); }
    }

    [Token(Token = "0x1700093D")]
    public CameraConstantBuffer CameraData
    {
        [Token(Token = "0x6001983")]
        [Address(RVA = "0xD5D320", Offset = "0xD5BD20", VA = "0x180D5D320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001983 token=0x6001983 RVA=0xD5D320"); }
    }

    [Token(Token = "0x1700093E")]
    public VolumeValue<float> Fov
    {
        [Token(Token = "0x6001984")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001984 nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Fov__BackingField;
        }
    }

    [Token(Token = "0x1700093F")]
    public static string FeatureRenderersName
    {
        [Token(Token = "0x6001985")]
        [Address(RVA = "0x4A84150", Offset = "0x4A82B50", VA = "0x184A84150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001985 token=0x6001985 RVA=0x4A84150"); }
    }

    [Token(Token = "0x17000940")]
    public static string ImageEffectsName
    {
        [Token(Token = "0x6001986")]
        [Address(RVA = "0x4A84190", Offset = "0x4A82B90", VA = "0x184A84190")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001986 token=0x6001986 RVA=0x4A84190"); }
    }

    [Token(Token = "0x6001987")]
    [Address(RVA = "0x4A841D0", Offset = "0x4A82BD0", VA = "0x184A841D0")]
    public CameraRenderer(FeatureContext context, ImageEffects imageEffects, IPresenter presenter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001987 token=0x6001987 RVA=0x4A841D0");
    }

    [Token(Token = "0x6001988")]
    [Address(RVA = "0x4A847D0", Offset = "0x4A831D0", VA = "0x184A847D0")]
    public void ApplySettings(CameraOutputSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001988 token=0x6001988 RVA=0x4A847D0");
    }

    [Token(Token = "0x6001989")]
    [Address(RVA = "0x4A84950", Offset = "0x4A83350", VA = "0x184A84950")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001989 token=0x6001989 RVA=0x4A84950");
    }

    [Token(Token = "0x600198A")]
    [Address(RVA = "0x4A84FC0", Offset = "0x4A839C0", VA = "0x184A84FC0")]
    public void SetAntialiasing(AntialiasingSettings antialiasingSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600198A token=0x600198A RVA=0x4A84FC0");
    }

    [Token(Token = "0x600198B")]
    [Address(RVA = "0x4A851F0", Offset = "0x4A83BF0", VA = "0x184A851F0")]
    public void SetTemporalShaderKeywords(bool taaEnabled, bool dlssEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600198B token=0x600198B RVA=0x4A851F0");
    }

    [Token(Token = "0x600198C")]
    [Address(RVA = "0x4A85240", Offset = "0x4A83C40", VA = "0x184A85240")]
    public void SetUpscaler(UpscalerSettings upscalerSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600198C token=0x600198C RVA=0x4A85240");
    }

    [Token(Token = "0x600198D")]
    [Address(RVA = "0x4A856D0", Offset = "0x4A840D0", VA = "0x184A856D0")]
    public void AddFeatureRenderer(IFeatureRenderer featureRenderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600198D token=0x600198D RVA=0x4A856D0");
    }

    [Token(Token = "0x600198E")]
    [Address(RVA = "0x4A85770", Offset = "0x4A84170", VA = "0x184A85770")]
    public void AddImageEffect(IImageEffect imageEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600198E token=0x600198E RVA=0x4A85770");
    }

    [Token(Token = "0x600198F")]
    public T GetImageEffect<T>()
        where T : class, IImageEffect
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600198F token=0x600198F RVA=unavailable");
    }

    [Token(Token = "0x6001990")]
    [Address(RVA = "0x4A85840", Offset = "0x4A84240", VA = "0x184A85840")]
    public IImageEffect GetImageEffect(Type imageEffectType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001990 token=0x6001990 RVA=0x4A85840");
    }

    [Token(Token = "0x6001991")]
    public T GetFeatureRenderer<T>()
        where T : class, IFeatureRenderer
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001991 token=0x6001991 RVA=unavailable");
    }

    [Token(Token = "0x6001992")]
    [Address(RVA = "0x4A85860", Offset = "0x4A84260", VA = "0x184A85860")]
    public void Cull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001992 token=0x6001992 RVA=0x4A85860");
    }

    [Token(Token = "0x6001993")]
    [Address(RVA = "0x4A85B00", Offset = "0x4A84500", VA = "0x184A85B00")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001993 token=0x6001993 RVA=0x4A85B00");
    }

    [Token(Token = "0x6001994")]
    [Address(RVA = "0x4A86390", Offset = "0x4A84D90", VA = "0x184A86390")]
    public void PostRender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001994 token=0x6001994 RVA=0x4A86390");
    }

    [Token(Token = "0x6001995")]
    [Address(RVA = "0x4A86480", Offset = "0x4A84E80", VA = "0x184A86480")]
    private static void NormalizeFov(ref float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001995 token=0x6001995 RVA=0x4A86480");
    }

    [Token(Token = "0x6001996")]
    [Address(RVA = "0x4A864B0", Offset = "0x4A84EB0", VA = "0x184A864B0")]
    private void ApplyFov()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001996 token=0x6001996 RVA=0x4A864B0");
    }

    [Token(Token = "0x6001997")]
    [Address(RVA = "0x4A865D0", Offset = "0x4A84FD0", VA = "0x184A865D0")]
    private IUpscaler CreateUpscaler(UpscalerSettings upscalerSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001997 token=0x6001997 RVA=0x4A865D0");
    }

    [Token(Token = "0x6001998")]
    [Address(RVA = "0x4A86720", Offset = "0x4A85120", VA = "0x184A86720")]
    private void SetCameraDepthTextureMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001998 token=0x6001998 RVA=0x4A86720");
    }

    [Token(Token = "0x6001999")]
    [Address(RVA = "0x4A86AE0", Offset = "0x4A854E0", VA = "0x184A86AE0")]
    private void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001999 token=0x6001999 RVA=0x4A86AE0");
    }

    [Token(Token = "0x600199A")]
    [Address(RVA = "0x4A86DB0", Offset = "0x4A857B0", VA = "0x184A86DB0")]
    private bool OutputSizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600199A token=0x600199A RVA=0x4A86DB0");
    }

    [Token(Token = "0x600199B")]
    [Address(RVA = "0x4A86EA0", Offset = "0x4A858A0", VA = "0x184A86EA0")]
    private void RestoreProjection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600199B token=0x600199B RVA=0x4A86EA0");
    }

    [Token(Token = "0x600199C")]
    [Address(RVA = "0x4A870F0", Offset = "0x4A85AF0", VA = "0x184A870F0")]
    private void CaptureNonJitteredProjection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600199C token=0x600199C RVA=0x4A870F0");
    }

    [Token(Token = "0x600199D")]
    [Address(RVA = "0x4A87290", Offset = "0x4A85C90", VA = "0x184A87290")]
    static CameraRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600199D token=0x600199D RVA=0x4A87290");
    }
}
