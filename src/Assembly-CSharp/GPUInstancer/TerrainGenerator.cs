// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace GPUInstancer;

[Token(Token = "0x20012F8")]
public class TerrainGenerator : MonoBehaviour
{
    [Token(Token = "0x400731F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public Texture2D groundTexture;

    [Token(Token = "0x4007320")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public Texture2D detailTexture;

    [Token(Token = "0x4007321")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public GameObject FpsController;

    [Token(Token = "0x4007322")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public GameObject FixedCamera;

    [Token(Token = "0x4007323")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private int terrainSize;

    [Token(Token = "0x4007324")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    private int terrainCounter;

    [Token(Token = "0x4007325")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private Vector3 terrainShiftX;

    [Token(Token = "0x4007326")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    private Vector3 terrainShiftZ;

    [Token(Token = "0x4007327")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private Terrain[] terrainArray;

    [Token(Token = "0x4007328")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private bool isCurrentCameraFixed;

    [Token(Token = "0x4007329")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
    private Color _healthyColor;

    [Token(Token = "0x400732A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    private Color _dryColor;

    [Token(Token = "0x400732B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
    private float _noiseSpread;

    [Token(Token = "0x400732C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private float _ambientOcclusion;

    [Token(Token = "0x400732D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    private float _gradientPower;

    [Token(Token = "0x400732E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private float _windIdleSway;

    [Token(Token = "0x400732F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
    private bool _windWavesOn;

    [Token(Token = "0x4007330")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private float _windWaveTint;

    [Token(Token = "0x4007331")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    private float _windWaveSize;

    [Token(Token = "0x4007332")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private float _windWaveSway;

    [Token(Token = "0x4007333")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    private Color _windWaveTintColor;

    [Token(Token = "0x4007334")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xBC")]
    private bool _isBillboard;

    [Token(Token = "0x4007335")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xBD")]
    private bool _useCrossQuads;

    [Token(Token = "0x4007336")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private int _crossQuadCount;

    [Token(Token = "0x4007337")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    private float _crossQuadBillboardDistance;

    [Token(Token = "0x4007338")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private Vector4 _scale;

    [Token(Token = "0x4007339")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private bool _isShadowCasting;

    [Token(Token = "0x400733A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD9")]
    private bool _isFrustumCulling;

    [Token(Token = "0x400733B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xDC")]
    private float _frustumOffset;

    [Token(Token = "0x400733C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private float _maxDistance;

    [Token(Token = "0x400733D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private Image _healthyColorImage;

    [Token(Token = "0x400733E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private Image _dryColorImage;

    [Token(Token = "0x400733F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private Slider _noiseSpreadSlider;

    [Token(Token = "0x4007340")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private Slider _ambientOcclusionSlider;

    [Token(Token = "0x4007341")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private Slider _gradientPowerSlider;

    [Token(Token = "0x4007342")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private Slider _windIdleSwaySlider;

    [Token(Token = "0x4007343")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private Toggle _windWavesOnToggle;

    [Token(Token = "0x4007344")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private Slider _windWavesTintSlider;

    [Token(Token = "0x4007345")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private Slider _windWavesSizeSlider;

    [Token(Token = "0x4007346")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private Slider _windWavesSwaySlider;

    [Token(Token = "0x4007347")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private Image _windWavesTintColorImage;

    [Token(Token = "0x4007348")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private Toggle _billboardToggle;

    [Token(Token = "0x4007349")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private Toggle _crossQuadsToggle;

    [Token(Token = "0x400734A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private Slider _crossQuadsCountSlider;

    [Token(Token = "0x400734B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private Slider _crossQuadsBillboardDistanceSlider;

    [Token(Token = "0x400734C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private InputField _scaleMinWidthInput;

    [Token(Token = "0x400734D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private InputField _scaleMaxWidthInput;

    [Token(Token = "0x400734E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private InputField _scaleMinHeightInput;

    [Token(Token = "0x400734F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private InputField _scaleMaxHeightInput;

    [Token(Token = "0x4007350")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private Toggle _isShadowCastingToggle;

    [Token(Token = "0x4007351")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private Toggle _isFrustumCullingToggle;

    [Token(Token = "0x4007352")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private Slider _frustumOffsetSlider;

    [Token(Token = "0x4007353")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private Slider _maxDistanceSlider;

    [Token(Token = "0x4007354")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    private Text _helpDescriptionText;

    [Token(Token = "0x4007355")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    private Text _helpDescriptionTitleText;

    [Token(Token = "0x4007356")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    private Selectable _addTerrainButton;

    [Token(Token = "0x4007357")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    private Selectable _removeTerrainButton;

    [Token(Token = "0x4007358")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    private Canvas _uiCanvas;

    [Token(Token = "0x4007359")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly string HELPTEXT_detailHealthyColor;

    [Token(Token = "0x400735A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    public static readonly string HELPTEXT_detailDryColor;

    [Token(Token = "0x400735B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public static readonly string HELPTEXT_noiseSpread;

    [Token(Token = "0x400735C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public static readonly string HELPTEXT_ambientOcclusion;

    [Token(Token = "0x400735D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public static readonly string HELPTEXT_gradientPower;

    [Token(Token = "0x400735E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public static readonly string HELPTEXT_windIdleSway;

    [Token(Token = "0x400735F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public static readonly string HELPTEXT_windWavesOn;

    [Token(Token = "0x4007360")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public static readonly string HELPTEXT_windWaveTintColor;

    [Token(Token = "0x4007361")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public static readonly string HELPTEXT_windWaveSize;

    [Token(Token = "0x4007362")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public static readonly string HELPTEXT_windWaveSway;

    [Token(Token = "0x4007363")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public static readonly string HELPTEXT_windWaveTint;

    [Token(Token = "0x4007364")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public static readonly string HELPTEXT_isBillboard;

    [Token(Token = "0x4007365")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public static readonly string HELPTEXT_crossQuads;

    [Token(Token = "0x4007366")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public static readonly string HELPTEXT_quadCount;

    [Token(Token = "0x4007367")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public static readonly string HELPTEXT_billboardDistance;

    [Token(Token = "0x4007368")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public static readonly string HELPTEXT_detailScale;

    [Token(Token = "0x4007369")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public static readonly string HELPTEXT_isShadowCasting;

    [Token(Token = "0x400736A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public static readonly string HELPTEXT_isFrustumCulling;

    [Token(Token = "0x400736B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public static readonly string HELPTEXT_frustumOffset;

    [Token(Token = "0x400736C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public static readonly string HELPTEXT_maxDetailDistance;

    [Token(Token = "0x400736D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public static readonly string HELPTEXT_windVector;

    [Token(Token = "0x6007B1E")]
    [Address(RVA = "0x2272A40", Offset = "0x2271440", VA = "0x182272A40")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B1E token=0x6007B1E RVA=0x2272A40");
    }

    [Token(Token = "0x6007B1F")]
    [Address(RVA = "0x2272D00", Offset = "0x2271700", VA = "0x182272D00")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B1F token=0x6007B1F RVA=0x2272D00");
    }

    [Token(Token = "0x6007B20")]
    [Address(RVA = "0x2272FC0", Offset = "0x22719C0", VA = "0x182272FC0")]
    public void AddTerrain()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B20 token=0x6007B20 RVA=0x2272FC0");
    }

    [Token(Token = "0x6007B21")]
    [Address(RVA = "0x2273050", Offset = "0x2271A50", VA = "0x182273050")]
    public void RemoveTerrain()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B21 token=0x6007B21 RVA=0x2273050");
    }

    [Token(Token = "0x6007B22")]
    [Address(RVA = "0x2273170", Offset = "0x2271B70", VA = "0x182273170")]
    private void AddInstancer(Terrain terrain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B22 token=0x6007B22 RVA=0x2273170");
    }

    [Token(Token = "0x6007B23")]
    [Address(RVA = "0x22733D0", Offset = "0x2271DD0", VA = "0x1822733D0")]
    private void UpdateManagers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B23 token=0x6007B23 RVA=0x22733D0");
    }

    [Token(Token = "0x6007B24")]
    [Address(RVA = "0x2273640", Offset = "0x2272040", VA = "0x182273640")]
    public void ReInitializeManagers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B24 token=0x6007B24 RVA=0x2273640");
    }

    [Token(Token = "0x6007B25")]
    [Address(RVA = "0x22736F0", Offset = "0x22720F0", VA = "0x1822736F0")]
    private void SetupUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B25 token=0x6007B25 RVA=0x22736F0");
    }

    [Token(Token = "0x6007B26")]
    [Address(RVA = "0x2274B40", Offset = "0x2273540", VA = "0x182274B40")]
    public void UpdateDetailSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B26 token=0x6007B26 RVA=0x2274B40");
    }

    [Token(Token = "0x6007B27")]
    [Address(RVA = "0x2275190", Offset = "0x2273B90", VA = "0x182275190")]
    public void ShowHelpDescription(Text itemTitle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B27 token=0x6007B27 RVA=0x2275190");
    }

    [Token(Token = "0x6007B28")]
    [Address(RVA = "0x2276020", Offset = "0x2274A20", VA = "0x182276020")]
    public void HideHelpDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B28 token=0x6007B28 RVA=0x2276020");
    }

    [Token(Token = "0x6007B29")]
    [Address(RVA = "0x22760C0", Offset = "0x2274AC0", VA = "0x1822760C0")]
    private void ManageButtons()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B29 token=0x6007B29 RVA=0x22760C0");
    }

    [Token(Token = "0x6007B2A")]
    [Address(RVA = "0x2276110", Offset = "0x2274B10", VA = "0x182276110")]
    private void SwitchCameras()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B2A token=0x6007B2A RVA=0x2276110");
    }

    [Token(Token = "0x6007B2B")]
    [Address(RVA = "0x22763E0", Offset = "0x2274DE0", VA = "0x1822763E0")]
    private void GenerateTerrain()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B2B token=0x6007B2B RVA=0x22763E0");
    }

    [Token(Token = "0x6007B2C")]
    [Address(RVA = "0x22769D0", Offset = "0x22753D0", VA = "0x1822769D0")]
    private Terrain InitializeTerrainObject(
        Vector3 position,
        int terrainSize,
        float terrainHeight,
        [Optional] [DefaultParameterValue(16)] int baseTextureResolution,
        [Optional] [DefaultParameterValue(16)] int detailResolutionPerPatch,
        [Optional] SplatPrototype[] splatPrototypes,
        [Optional] DetailPrototype[] detailPrototypes
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B2C token=0x6007B2C RVA=0x22769D0");
    }

    [Token(Token = "0x6007B2D")]
    [Address(RVA = "0x2276D60", Offset = "0x2275760", VA = "0x182276D60")]
    private TerrainData CreateTerrainData(
        int terrainSize,
        float terrainHeight,
        [Optional] [DefaultParameterValue(16)] int baseTextureResolution,
        [Optional] [DefaultParameterValue(16)] int detailResolutionPerPatch,
        [Optional] SplatPrototype[] splatPrototypes,
        [Optional] DetailPrototype[] detailPrototypes
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B2D token=0x6007B2D RVA=0x2276D60");
    }

    [Token(Token = "0x6007B2E")]
    [Address(RVA = "0x2277040", Offset = "0x2275A40", VA = "0x182277040")]
    private TerrainLayer[] SplatPrototypesToTerrainLayers(SplatPrototype[] splatPrototypes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B2E token=0x6007B2E RVA=0x2277040");
    }

    [Token(Token = "0x6007B2F")]
    [Address(RVA = "0x22773A0", Offset = "0x2275DA0", VA = "0x1822773A0")]
    private void SetDetailMap(Terrain terrain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B2F token=0x6007B2F RVA=0x22773A0");
    }

    [Token(Token = "0x6007B30")]
    [Address(RVA = "0x22775D0", Offset = "0x2275FD0", VA = "0x1822775D0")]
    public TerrainGenerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B30 token=0x6007B30 RVA=0x22775D0");
    }

    [Token(Token = "0x6007B31")]
    [Address(RVA = "0x22776D0", Offset = "0x22760D0", VA = "0x1822776D0")]
    static TerrainGenerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B31 token=0x6007B31 RVA=0x22776D0");
    }
}
