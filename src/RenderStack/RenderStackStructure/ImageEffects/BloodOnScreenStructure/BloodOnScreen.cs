// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ImageEffects.BloodOnScreenStructure;

[Token(Token = "0x20000CB")]
public class BloodOnScreen : IImageEffect
{
    [Token(Token = "0x400062E")]
    [FieldOffset(Offset = "0x10")]
    private readonly BloodOnScreenProfile _profile;

    [Token(Token = "0x400062F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int DudvPropertyName;

    [Token(Token = "0x4000630")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int BloodAmountPropertyName;

    [Token(Token = "0x4000631")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int RefractionPropertyName;

    [Token(Token = "0x4000632")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int FadeTimeProperty;

    [Token(Token = "0x4000633")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int BloodColorPropertyName;

    [Token(Token = "0x4000634")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _inputMin;

    [Token(Token = "0x4000635")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _inputMax;

    [Token(Token = "0x4000636")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _inputGamma;

    [Token(Token = "0x4000637")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _outputMin;

    [Token(Token = "0x4000638")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _outputMax;

    [Token(Token = "0x4000639")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _blured;

    [Token(Token = "0x400063A")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int _addTex;

    [Token(Token = "0x400063B")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int _dataId;

    [Token(Token = "0x400063C")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int _ColorId;

    [Token(Token = "0x400063D")]
    [FieldOffset(Offset = "0x18")]
    private readonly BlurHelper _blurHelper;

    [Token(Token = "0x400063E")]
    [FieldOffset(Offset = "0x20")]
    private readonly Material _vignetteMaterial;

    [Token(Token = "0x400063F")]
    [FieldOffset(Offset = "0x28")]
    private Vector2 _dropLifetimeDistribution;

    [Token(Token = "0x4000640")]
    [FieldOffset(Offset = "0x30")]
    private Vector2 _startScaleDimension;

    [Token(Token = "0x4000641")]
    [FieldOffset(Offset = "0x38")]
    private Vector2 _endScaleDimension;

    [Token(Token = "0x4000642")]
    [FieldOffset(Offset = "0x40")]
    private float _offGlassScaleMultiplier;

    [Token(Token = "0x4000643")]
    [FieldOffset(Offset = "0x44")]
    private float _darkness;

    [Token(Token = "0x4000644")]
    [FieldOffset(Offset = "0x48")]
    private BloodDropPlacer _bloodDropPlacer;

    [Token(Token = "0x4000645")]
    [FieldOffset(Offset = "0x50")]
    private BloodDropsController _bloodDropsController;

    [Token(Token = "0x4000646")]
    [FieldOffset(Offset = "0x58")]
    private RenderTexture _duDvMap;

    [Token(Token = "0x4000647")]
    [FieldOffset(Offset = "0x60")]
    private Material _bloodMaterial;

    [Token(Token = "0x4000648")]
    [FieldOffset(Offset = "0x68")]
    private float _lastHeavyBleedingHitTime;

    [Token(Token = "0x4000649")]
    [FieldOffset(Offset = "0x6C")]
    private float _lastHitTime;

    [Token(Token = "0x400064A")]
    [FieldOffset(Offset = "0x70")]
    private RenderTexture _tempRt;

    [Token(Token = "0x400064B")]
    [FieldOffset(Offset = "0x78")]
    private RenderTexture _onBloodImageRenderedTmpRT;

    [Token(Token = "0x400064C")]
    [FieldOffset(Offset = "0x80")]
    private RenderTexture _tmpHalfRT;

    [Token(Token = "0x400064D")]
    [FieldOffset(Offset = "0x88")]
    private RenderTexture _tmpQuarterRT;

    [Token(Token = "0x400064E")]
    [FieldOffset(Offset = "0x90")]
    private bool _locked;

    [Token(Token = "0x400064F")]
    [FieldOffset(Offset = "0x91")]
    private bool _hasGlasses;

    [Token(Token = "0x4000650")]
    [FieldOffset(Offset = "0x92")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x17000254")]
    public bool IsEnabled
    {
        [Token(Token = "0x600056B")]
        [Address(RVA = "0x26AEDE0", Offset = "0x26AD7E0", VA = "0x1826AEDE0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600056B nativeRVA=0x26AEDE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x600056C")]
        [Address(RVA = "0x26AEDF0", Offset = "0x26AD7F0", VA = "0x1826AEDF0", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600056C nativeRVA=0x26AEDF0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x600056D")]
    [Address(RVA = "0x4AAB940", Offset = "0x4AAA340", VA = "0x184AAB940")]
    public BloodOnScreen(ImageEffectContext context, BloodOnScreenProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600056D token=0x600056D RVA=0x4AAB940");
    }

    [Token(Token = "0x600056E")]
    [Address(RVA = "0x4AABBB0", Offset = "0x4AAA5B0", VA = "0x184AABBB0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600056E token=0x600056E RVA=0x4AABBB0");
    }

    [Token(Token = "0x600056F")]
    [Address(RVA = "0x4AABE50", Offset = "0x4AAA850", VA = "0x184AABE50")]
    public void Hit(Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600056F token=0x600056F RVA=0x4AABE50");
    }

    [Token(Token = "0x6000570")]
    [Address(RVA = "0x4AABF10", Offset = "0x4AAA910", VA = "0x184AABF10")]
    public void HitBleeding(Vector3 direction, bool isArterial = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000570 token=0x6000570 RVA=0x4AABF10");
    }

    [Token(Token = "0x6000571")]
    [Address(RVA = "0x4AABFE0", Offset = "0x4AAA9E0", VA = "0x184AABFE0")]
    public void ChangeGlassesState(bool hasGlasses)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000571 token=0x6000571 RVA=0x4AABFE0");
    }

    [Token(Token = "0x6000572")]
    [Address(RVA = "0x4AAC030", Offset = "0x4AAAA30", VA = "0x184AAC030")]
    private void Initialize(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000572 token=0x6000572 RVA=0x4AAC030");
    }

    [Token(Token = "0x6000573")]
    [Address(RVA = "0x4AAC870", Offset = "0x4AAB270", VA = "0x184AAC870", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000573 token=0x6000573 RVA=0x4AAC870");
    }

    [Token(Token = "0x6000574")]
    [Address(RVA = "0x4AAC8A0", Offset = "0x4AAB2A0", VA = "0x184AAC8A0")]
    private RenderResult RenderInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000574 token=0x6000574 RVA=0x4AAC8A0");
    }

    [Token(Token = "0x6000575")]
    [Address(RVA = "0x4AACBD0", Offset = "0x4AAB5D0", VA = "0x184AACBD0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000575 token=0x6000575 RVA=0x4AACBD0");
    }

    [Token(Token = "0x6000576")]
    [Address(RVA = "0x4AACD90", Offset = "0x4AAB790", VA = "0x184AACD90")]
    private void FadeDrops()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000576 token=0x6000576 RVA=0x4AACD90");
    }

    [Token(Token = "0x6000577")]
    [Address(RVA = "0x4AACEE0", Offset = "0x4AAB8E0", VA = "0x184AACEE0")]
    private void ApplyVignette(RenderTexture source, RenderTexture destination, CommandBuffer commandBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000577 token=0x6000577 RVA=0x4AACEE0");
    }

    [Token(Token = "0x6000578")]
    [Address(RVA = "0x4AAD160", Offset = "0x4AABB60", VA = "0x184AAD160")]
    private void DestroyAssets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000578 token=0x6000578 RVA=0x4AAD160");
    }

    [Token(Token = "0x6000579")]
    [Address(RVA = "0x4AAD200", Offset = "0x4AABC00", VA = "0x184AAD200")]
    private void CreateRenderTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000579 token=0x6000579 RVA=0x4AAD200");
    }

    [Token(Token = "0x600057A")]
    [Address(RVA = "0x4AAD630", Offset = "0x4AAC030", VA = "0x184AAD630")]
    private void SetValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600057A token=0x600057A RVA=0x4AAD630");
    }

    [Token(Token = "0x600057B")]
    [Address(RVA = "0x4AADD50", Offset = "0x4AAC750", VA = "0x184AADD50")]
    private void PreWarm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600057B token=0x600057B RVA=0x4AADD50");
    }

    [Token(Token = "0x600057C")]
    [Address(RVA = "0x4AADE20", Offset = "0x4AAC820", VA = "0x184AADE20")]
    private void OnBloodImageRendered(RenderTexture texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600057C token=0x600057C RVA=0x4AADE20");
    }

    [Token(Token = "0x600057D")]
    [Address(RVA = "0x4AADF80", Offset = "0x4AAC980", VA = "0x184AADF80")]
    static BloodOnScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600057D token=0x600057D RVA=0x4AADF80");
    }
}
