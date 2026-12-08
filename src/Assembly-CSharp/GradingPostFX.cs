// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D7C")]
[ExecuteInEditMode]
public class GradingPostFX : MonoBehaviour, IGradingPostFx
{
    [Token(Token = "0x2000D7D")]
    public enum ColorBlindMode
    {
        [Token(Token = "0x40051B4")]
        None,

        [Token(Token = "0x40051B5")]
        Deuteranopia,

        [Token(Token = "0x40051B6")]
        Tritanopia,

        [Token(Token = "0x40051B7")]
        Protanopia,
    }

    [Serializable]
    [Token(Token = "0x2000D7E")]
    public class ColorBlindConnector
    {
        [Token(Token = "0x40051B8")]
        [FieldOffset(Offset = "0x10")]
        public ColorBlindMode ColorBlindMode;

        [Token(Token = "0x40051B9")]
        [FieldOffset(Offset = "0x18")]
        public Texture2D Texture;

        [Token(Token = "0x6005CAB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ColorBlindConnector()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CAB token=0x6005CAB RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000D7F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass80_0
    {
        [Token(Token = "0x40051BA")]
        [FieldOffset(Offset = "0x10")]
        public ColorBlindMode colorBlindMode;

        [Token(Token = "0x6005CAC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass80_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CAC token=0x6005CAC RVA=0x6C2000");
        }

        [Token(Token = "0x6005CAD")]
        [Address(RVA = "0xCFC900", Offset = "0xCFB300", VA = "0x180CFC900")]
        internal bool _003CGetCurrentColorBlindTexture_003Eb__0(ColorBlindConnector colorBlindTexture)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CAD token=0x6005CAD RVA=0xCFC900");
        }
    }

    [Token(Token = "0x4005183")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4005184")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private List<ColorBlindConnector> _colorBlindTextures;

    [Token(Token = "0x4005185")]
    [FieldOffset(Offset = "0x30")]
    private Camera _camera;

    [Token(Token = "0x4005186")]
    [FieldOffset(Offset = "0x38")]
    private SSAA _ssaa;

    [Token(Token = "0x4005187")]
    [FieldOffset(Offset = "0x40")]
    private Material _material;

    [Token(Token = "0x4005188")]
    [FieldOffset(Offset = "0x48")]
    private RenderTexture _tmpTex;

    [Token(Token = "0x4005189")]
    [FieldOffset(Offset = "0x50")]
    private RenderTexture _finalTex;

    [Token(Token = "0x400518A")]
    [FieldOffset(Offset = "0x58")]
    private RenderTexture _clarityTex;

    [Token(Token = "0x400518B")]
    [FieldOffset(Offset = "0x60")]
    private RenderTexture _clarityTex2;

    [Token(Token = "0x400518C")]
    [FieldOffset(Offset = "0x68")]
    private RenderTexture _clarityTex3;

    [Token(Token = "0x400518D")]
    [FieldOffset(Offset = "0x70")]
    private RenderTexture _adaptiveSharpen;

    [Token(Token = "0x400518E")]
    [FieldOffset(Offset = "0x78")]
    private Texture3D _lut3d;

    [Token(Token = "0x400518F")]
    [FieldOffset(Offset = "0x80")]
    private float _clarityStrength;

    [Token(Token = "0x4005190")]
    [FieldOffset(Offset = "0x84")]
    private float _brightness;

    [Token(Token = "0x4005191")]
    [FieldOffset(Offset = "0x88")]
    private float _saturation;

    [Token(Token = "0x4005192")]
    [FieldOffset(Offset = "0x8C")]
    private float _colourfulness;

    [Token(Token = "0x4005193")]
    [FieldOffset(Offset = "0x90")]
    private float _lumaSharpenStrength;

    [Token(Token = "0x4005194")]
    [FieldOffset(Offset = "0x94")]
    private float _adaptiveSharpenStrength;

    [Token(Token = "0x4005195")]
    [FieldOffset(Offset = "0x98")]
    private ColorBlindMode _colorBlindMode;

    [Token(Token = "0x4005196")]
    [FieldOffset(Offset = "0x9C")]
    private float _colorBlindAmount;

    [Token(Token = "0x4005197")]
    [FieldOffset(Offset = "0xA0")]
    private CC_Vintage.Filter _currentFilter;

    [Token(Token = "0x4005198")]
    [FieldOffset(Offset = "0xA4")]
    private float _currentFilterAmount;

    [Token(Token = "0x4005199")]
    [FieldOffset(Offset = "0xA8")]
    private CC_Sharpen _desaturateEffect;

    [Token(Token = "0x400519A")]
    [FieldOffset(Offset = "0xB0")]
    private Texture2D _lutTexture;

    [Token(Token = "0x400519B")]
    [FieldOffset(Offset = "0xB8")]
    private readonly Vector2 _clarityStrengthMinMax;

    [Token(Token = "0x400519C")]
    [FieldOffset(Offset = "0xC0")]
    private readonly Vector2 _technicolorBrightnessMinMax;

    [Token(Token = "0x400519D")]
    [FieldOffset(Offset = "0xC8")]
    private readonly Vector2 _technicolorSaturationMinMax;

    [Token(Token = "0x400519E")]
    [FieldOffset(Offset = "0xD0")]
    private readonly Vector2 _desaturateMultiplyMinMax;

    [Token(Token = "0x400519F")]
    [FieldOffset(Offset = "0xD8")]
    private readonly Vector2 _colourfulnessMinMax;

    [Token(Token = "0x40051A0")]
    [FieldOffset(Offset = "0xE0")]
    private readonly Vector2 _lumaSharpenStrengthMinMax;

    [Token(Token = "0x40051A1")]
    [FieldOffset(Offset = "0xE8")]
    private readonly Vector2 _adaptiveSharpenStrengthMinMax;

    [Token(Token = "0x40051A2")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _tex3Id;

    [Token(Token = "0x40051A3")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _adaptiveSharpenId;

    [Token(Token = "0x40051A4")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _clarityStrengthId;

    [Token(Token = "0x40051A5")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _brightnessId;

    [Token(Token = "0x40051A6")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _saturationId;

    [Token(Token = "0x40051A7")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _colourfulnessId;

    [Token(Token = "0x40051A8")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _lumaSharpenStrengthId;

    [Token(Token = "0x40051A9")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _adaptiveSharpenStrengthId;

    [Token(Token = "0x40051AA")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _desaturateId;

    [Token(Token = "0x40051AB")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _colorBlindTexId;

    [Token(Token = "0x40051AC")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _colorBlindScaleId;

    [Token(Token = "0x40051AD")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int _colorBlindOffsetId;

    [Token(Token = "0x40051AE")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int _blindAmountId;

    [Token(Token = "0x40051AF")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int _lutTextId;

    [Token(Token = "0x40051B0")]
    [FieldOffset(Offset = "0x38")]
    private static readonly int _lutAmountId;

    [Token(Token = "0x40051B1")]
    [FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private Action m_OnAfterDestroy;

    [Token(Token = "0x40051B2")]
    [FieldOffset(Offset = "0xF8")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x17000DF1")]
    public bool Enabled
    {
        [Token(Token = "0x6005C8C")]
        [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C8C token=0x6005C8C RVA=0x8209B0"); }
        [Token(Token = "0x6005C8D")]
        [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C8D token=0x6005C8D RVA=0x820A50"); }
    }

    [Token(Token = "0x14000114")]
    public event Action OnAfterDestroy
    {
        [Token(Token = "0x6005C8A")]
        [Address(RVA = "0x1F9A2B0", Offset = "0x1F98CB0", VA = "0x181F9A2B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C8A token=0x6005C8A RVA=0x1F9A2B0"); }
        [Token(Token = "0x6005C8B")]
        [Address(RVA = "0x1F9A3B0", Offset = "0x1F98DB0", VA = "0x181F9A3B0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C8B token=0x6005C8B RVA=0x1F9A3B0"); }
    }

    [Token(Token = "0x6005C8E")]
    [Address(RVA = "0x1F9A4B0", Offset = "0x1F98EB0", VA = "0x181F9A4B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C8E token=0x6005C8E RVA=0x1F9A4B0");
    }

    [Token(Token = "0x6005C8F")]
    [Address(RVA = "0x1F9A7B0", Offset = "0x1F991B0", VA = "0x181F9A7B0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C8F token=0x6005C8F RVA=0x1F9A7B0");
    }

    [Token(Token = "0x6005C90")]
    [Address(RVA = "0x1F9A7F0", Offset = "0x1F991F0", VA = "0x181F9A7F0")]
    private int GetPixelWidth()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C90 token=0x6005C90 RVA=0x1F9A7F0");
    }

    [Token(Token = "0x6005C91")]
    [Address(RVA = "0x1F9AA50", Offset = "0x1F99450", VA = "0x181F9AA50")]
    private int GetPixelHeight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C91 token=0x6005C91 RVA=0x1F9AA50");
    }

    [Token(Token = "0x6005C92")]
    [Address(RVA = "0x1F9ACB0", Offset = "0x1F996B0", VA = "0x181F9ACB0", Slot = "16")]
    public virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C92 token=0x6005C92 RVA=0x1F9ACB0");
    }

    [Token(Token = "0x6005C93")]
    [Address(RVA = "0x1F9AF30", Offset = "0x1F99930", VA = "0x181F9AF30")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C93 token=0x6005C93 RVA=0x1F9AF30");
    }

    [Token(Token = "0x6005C94")]
    [Address(RVA = "0x1F9B630", Offset = "0x1F9A030", VA = "0x181F9B630", Slot = "8")]
    public void UpdateClarityStrength(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C94 token=0x6005C94 RVA=0x1F9B630");
    }

    [Token(Token = "0x6005C95")]
    [Address(RVA = "0x1F9B700", Offset = "0x1F9A100", VA = "0x181F9B700", Slot = "6")]
    public void UpdateTechnicolorBrightness(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C95 token=0x6005C95 RVA=0x1F9B700");
    }

    [Token(Token = "0x6005C96")]
    [Address(RVA = "0x1F9B7D0", Offset = "0x1F9A1D0", VA = "0x181F9B7D0", Slot = "7")]
    public void UpdateTechnicolorSaturation(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C96 token=0x6005C96 RVA=0x1F9B7D0");
    }

    [Token(Token = "0x6005C97")]
    [Address(RVA = "0x1F9B880", Offset = "0x1F9A280", VA = "0x181F9B880", Slot = "9")]
    public void UpdateColourfullness(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C97 token=0x6005C97 RVA=0x1F9B880");
    }

    [Token(Token = "0x6005C98")]
    [Address(RVA = "0x1F9B930", Offset = "0x1F9A330", VA = "0x181F9B930", Slot = "10")]
    public void UpdateLumaSharpenStrength(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C98 token=0x6005C98 RVA=0x1F9B930");
    }

    [Token(Token = "0x6005C99")]
    [Address(RVA = "0x1F9BA00", Offset = "0x1F9A400", VA = "0x181F9BA00", Slot = "11")]
    public void UpdateAdaptiveSharpenStrength(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C99 token=0x6005C99 RVA=0x1F9BA00");
    }

    [Token(Token = "0x6005C9A")]
    [Address(RVA = "0x1F9BAD0", Offset = "0x1F9A4D0", VA = "0x181F9BAD0", Slot = "12")]
    public void SetColorBlindMode(ColorBlindMode colorBlindMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C9A token=0x6005C9A RVA=0x1F9BAD0");
    }

    [Token(Token = "0x6005C9B")]
    [Address(RVA = "0x1F9BD90", Offset = "0x1F9A790", VA = "0x181F9BD90", Slot = "13")]
    public void UpdateColorBlindAmount(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C9B token=0x6005C9B RVA=0x1F9BD90");
    }

    [Token(Token = "0x6005C9C")]
    [Address(RVA = "0x1F9BE30", Offset = "0x1F9A830", VA = "0x181F9BE30", Slot = "14")]
    public void SetFilter(CC_Vintage.Filter filter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C9C token=0x6005C9C RVA=0x1F9BE30");
    }

    [Token(Token = "0x6005C9D")]
    [Address(RVA = "0x1F9C000", Offset = "0x1F9AA00", VA = "0x181F9C000", Slot = "15")]
    public void UpdateFilterAmount(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C9D token=0x6005C9D RVA=0x1F9C000");
    }

    [Token(Token = "0x6005C9E")]
    [Address(RVA = "0x1F9C0A0", Offset = "0x1F9AAA0", VA = "0x181F9C0A0")]
    private void UpdateDynamicValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C9E token=0x6005C9E RVA=0x1F9C0A0");
    }

    [Token(Token = "0x6005C9F")]
    [Address(RVA = "0x1F9C230", Offset = "0x1F9AC30", VA = "0x181F9C230")]
    private void RenderColorBlindness()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C9F token=0x6005C9F RVA=0x1F9C230");
    }

    [Token(Token = "0x6005CA0")]
    [Address(RVA = "0x1F9C2C0", Offset = "0x1F9ACC0", VA = "0x181F9C2C0")]
    private void RenderClarity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CA0 token=0x6005CA0 RVA=0x1F9C2C0");
    }

    [Token(Token = "0x6005CA1")]
    [Address(RVA = "0x1F9C400", Offset = "0x1F9AE00", VA = "0x181F9C400")]
    private void RenderColorGrading()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CA1 token=0x6005CA1 RVA=0x1F9C400");
    }

    [Token(Token = "0x6005CA2")]
    [Address(RVA = "0x1F9C480", Offset = "0x1F9AE80", VA = "0x181F9C480")]
    private void RenderAdaptiveSharpness()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CA2 token=0x6005CA2 RVA=0x1F9C480");
    }

    [Token(Token = "0x6005CA3")]
    [Address(RVA = "0x1F9C580", Offset = "0x1F9AF80", VA = "0x181F9C580")]
    private void RenderLUTColoring()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CA3 token=0x6005CA3 RVA=0x1F9C580");
    }

    [Token(Token = "0x6005CA4")]
    [Address(RVA = "0x1F9C610", Offset = "0x1F9B010", VA = "0x181F9C610")]
    private void СreateMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CA4 token=0x6005CA4 RVA=0x1F9C610");
    }

    [Token(Token = "0x6005CA5")]
    [Address(RVA = "0x1F9C6D0", Offset = "0x1F9B0D0", VA = "0x181F9C6D0")]
    private void CreateRenderTextures(int cameraWidth, int cameraHeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CA5 token=0x6005CA5 RVA=0x1F9C6D0");
    }

    [Token(Token = "0x6005CA6")]
    [Address(RVA = "0x1F9CB30", Offset = "0x1F9B530", VA = "0x181F9CB30")]
    private void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CA6 token=0x6005CA6 RVA=0x1F9CB30");
    }

    [Token(Token = "0x6005CA7")]
    [Address(RVA = "0x1F9D2E0", Offset = "0x1F9BCE0", VA = "0x181F9D2E0")]
    private void CreateLut3d(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CA7 token=0x6005CA7 RVA=0x1F9D2E0");
    }

    [Token(Token = "0x6005CA8")]
    [Address(RVA = "0x1F9D740", Offset = "0x1F9C140", VA = "0x181F9D740")]
    private Texture2D GetCurrentColorBlindTexture(ColorBlindMode colorBlindMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CA8 token=0x6005CA8 RVA=0x1F9D740");
    }

    [Token(Token = "0x6005CA9")]
    [Address(RVA = "0x1F9D820", Offset = "0x1F9C220", VA = "0x181F9D820")]
    public GradingPostFX()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CA9 token=0x6005CA9 RVA=0x1F9D820");
    }

    [Token(Token = "0x6005CAA")]
    [Address(RVA = "0x1F9D980", Offset = "0x1F9C380", VA = "0x181F9D980")]
    static GradingPostFX()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005CAA token=0x6005CAA RVA=0x1F9D980");
    }
}
