// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.RainScreenDropsStructure;

[Token(Token = "0x2000058")]
public class RainScreenDrops : IImageEffect
{
    [Token(Token = "0x400026B")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int InputMinId;

    [Token(Token = "0x400026C")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int InputMaxId;

    [Token(Token = "0x400026D")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int InputGammaId;

    [Token(Token = "0x400026E")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int OutputMinId;

    [Token(Token = "0x400026F")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int OutputMaxId;

    [Token(Token = "0x4000270")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int BluredId;

    [Token(Token = "0x4000271")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int DudvMapId;

    [Token(Token = "0x4000272")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int RefractionId;

    [Token(Token = "0x4000273")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int IntensityId;

    [Token(Token = "0x4000274")]
    [FieldOffset(Offset = "0x10")]
    private readonly RainScreenDropsProfile _profile;

    [Token(Token = "0x4000275")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x4000276")]
    [FieldOffset(Offset = "0x20")]
    private Material _blitMaterial;

    [Token(Token = "0x4000277")]
    [FieldOffset(Offset = "0x28")]
    private RenderTexture _dropsTexture;

    [Token(Token = "0x4000278")]
    [FieldOffset(Offset = "0x30")]
    private GameObject _rainCameraObject;

    [Token(Token = "0x4000279")]
    [FieldOffset(Offset = "0x38")]
    private RainScreenDropsPlacer _dropsPlacer;

    [Token(Token = "0x400027A")]
    [FieldOffset(Offset = "0x40")]
    private float _intensity;

    [Token(Token = "0x400027B")]
    [FieldOffset(Offset = "0x44")]
    private float _lastDropFadeTime;

    [Token(Token = "0x400027C")]
    [FieldOffset(Offset = "0x48")]
    private float _zeroIntensityTimer;

    [Token(Token = "0x400027D")]
    [FieldOffset(Offset = "0x4C")]
    private bool _hasGlasses;

    [Token(Token = "0x400027E")]
    [FieldOffset(Offset = "0x50")]
    private Camera _camera;

    [Token(Token = "0x170000CC")]
    public bool IsEnabled
    {
        [Token(Token = "0x60001F2")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060001F2 nativeRVA=0x8BBC40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60001F3")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060001F3 nativeRVA=0x9624D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x170000CD")]
    public float Intensity
    {
        [Token(Token = "0x60001F4")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x060001F4 nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._intensity;
        }
        [Token(Token = "0x60001F5")]
        [Address(RVA = "0x4A0E580", Offset = "0x4A0CF80", VA = "0x184A0E580")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001F5 token=0x60001F5 RVA=0x4A0E580"); }
    }

    [Token(Token = "0x170000CE")]
    public bool IsCameraUnderRain
    {
        [Token(Token = "0x60001F6")]
        [Address(RVA = "0x4A0E5C0", Offset = "0x4A0CFC0", VA = "0x184A0E5C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001F6 token=0x60001F6 RVA=0x4A0E5C0"); }
        [Token(Token = "0x60001F7")]
        [Address(RVA = "0x4A0E5E0", Offset = "0x4A0CFE0", VA = "0x184A0E5E0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001F7 token=0x60001F7 RVA=0x4A0E5E0"); }
    }

    [Token(Token = "0x60001F8")]
    [Address(RVA = "0x4A0E600", Offset = "0x4A0D000", VA = "0x184A0E600")]
    public RainScreenDrops(ImageEffectContext context, RainScreenDropsProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001F8 token=0x60001F8 RVA=0x4A0E600");
    }

    [Token(Token = "0x60001F9")]
    [Address(RVA = "0x4A0E830", Offset = "0x4A0D230", VA = "0x184A0E830")]
    private void Initialize(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001F9 token=0x60001F9 RVA=0x4A0E830");
    }

    [Token(Token = "0x60001FA")]
    [Address(RVA = "0x4A0EB30", Offset = "0x4A0D530", VA = "0x184A0EB30", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001FA token=0x60001FA RVA=0x4A0EB30");
    }

    [Token(Token = "0x60001FB")]
    [Address(RVA = "0x4A0EB90", Offset = "0x4A0D590", VA = "0x184A0EB90", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001FB token=0x60001FB RVA=0x4A0EB90");
    }

    [Token(Token = "0x60001FC")]
    [Address(RVA = "0x4A0FA40", Offset = "0x4A0E440", VA = "0x184A0FA40")]
    public void SetIntensity(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001FC token=0x60001FC RVA=0x4A0FA40");
    }

    [Token(Token = "0x60001FD")]
    [Address(RVA = "0x4A0FA90", Offset = "0x4A0E490", VA = "0x184A0FA90")]
    public void ChangeGlassesState(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001FD token=0x60001FD RVA=0x4A0FA90");
    }

    [Token(Token = "0x60001FE")]
    [Address(RVA = "0x4A0FAE0", Offset = "0x4A0E4E0", VA = "0x184A0FAE0")]
    private void UpdateDropsPlacer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001FE token=0x60001FE RVA=0x4A0FAE0");
    }

    [Token(Token = "0x60001FF")]
    [Address(RVA = "0x4A0FBC0", Offset = "0x4A0E5C0", VA = "0x184A0FBC0")]
    static RainScreenDrops()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001FF token=0x60001FF RVA=0x4A0FBC0");
    }
}
