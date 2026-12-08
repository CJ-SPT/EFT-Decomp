// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E44")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/SunOnGlass")]
public class SunOnGlass : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000E45")]
    public class SunBack
    {
        [Token(Token = "0x4005742")]
        [FieldOffset(Offset = "0x10")]
        public Transform Light;

        [Token(Token = "0x4005743")]
        [FieldOffset(Offset = "0x18")]
        public Texture SunTexture;

        [Token(Token = "0x4005744")]
        [FieldOffset(Offset = "0x20")]
        public Color SunColor;

        [Token(Token = "0x4005745")]
        [FieldOffset(Offset = "0x30")]
        public float size;

        [Token(Token = "0x4005746")]
        [FieldOffset(Offset = "0x38")]
        public Transform _trans;

        [Token(Token = "0x4005747")]
        [FieldOffset(Offset = "0x40")]
        private Vector3 _position;

        [Token(Token = "0x6006109")]
        [Address(RVA = "0x20280B0", Offset = "0x2026AB0", VA = "0x1820280B0")]
        public void Initialize(bool formEditor = false)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006109 token=0x6006109 RVA=0x20280B0");
        }

        [Token(Token = "0x600610A")]
        [Address(RVA = "0x20288A0", Offset = "0x20272A0", VA = "0x1820288A0")]
        public void UpdatePos(Vector3 camPos)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600610A token=0x600610A RVA=0x20288A0");
        }

        [Token(Token = "0x600610B")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        public Transform GetSun()
        {
            // Reimplemented token=0x0600610B nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._trans;
        }

        [Token(Token = "0x600610C")]
        [Address(RVA = "0x2028B90", Offset = "0x2027590", VA = "0x182028B90")]
        public Transform CreatePolygon()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600610C token=0x600610C RVA=0x2028B90");
        }

        [Token(Token = "0x600610D")]
        [Address(RVA = "0x2029000", Offset = "0x2027A00", VA = "0x182029000")]
        public SunBack()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600610D token=0x600610D RVA=0x2029000");
        }
    }

    [Token(Token = "0x4005728")]
    [FieldOffset(Offset = "0x20")]
    public float Size;

    [Token(Token = "0x4005729")]
    [FieldOffset(Offset = "0x28")]
    public Transform Sun;

    [Token(Token = "0x400572A")]
    [FieldOffset(Offset = "0x30")]
    public Texture ScreenTexture;

    [Token(Token = "0x400572B")]
    [FieldOffset(Offset = "0x38")]
    public Shader ScreenShader;

    [Token(Token = "0x400572C")]
    [FieldOffset(Offset = "0x40")]
    public Shader VisibilityCheckerShader;

    [Token(Token = "0x400572D")]
    [FieldOffset(Offset = "0x48")]
    public CustomLensFlare LensFlares;

    [Token(Token = "0x400572E")]
    [FieldOffset(Offset = "0x50")]
    public SunBack SunBackGround;

    [Token(Token = "0x400572F")]
    [FieldOffset(Offset = "0x58")]
    public Color SunColor;

    [Token(Token = "0x4005730")]
    [FieldOffset(Offset = "0x68")]
    public AnimationCurve SunCurve;

    [Token(Token = "0x4005731")]
    [FieldOffset(Offset = "0x70")]
    private bool _sunScratchesEnabled;

    [Token(Token = "0x4005732")]
    [FieldOffset(Offset = "0x71")]
    private bool _lensFlaresEnabled;

    [Token(Token = "0x4005733")]
    [FieldOffset(Offset = "0x72")]
    private bool _sunBackEnabled;

    [Token(Token = "0x4005734")]
    [FieldOffset(Offset = "0x78")]
    private Texture _fallofTex;

    [Token(Token = "0x4005735")]
    [FieldOffset(Offset = "0x80")]
    private Material _material;

    [Token(Token = "0x4005736")]
    [FieldOffset(Offset = "0x88")]
    private Material _materialvc;

    [Token(Token = "0x4005737")]
    [FieldOffset(Offset = "0x90")]
    private Camera _camera;

    [Token(Token = "0x4005738")]
    [FieldOffset(Offset = "0x98")]
    private Transform _cameraTransform;

    [Token(Token = "0x4005739")]
    [FieldOffset(Offset = "0xA0")]
    private Texture2D _visibilityTexture;

    [Token(Token = "0x400573A")]
    [FieldOffset(Offset = "0xA8")]
    private RenderTexture _vc1;

    [Token(Token = "0x400573B")]
    [FieldOffset(Offset = "0xB0")]
    private RenderTexture _vc2;

    [Token(Token = "0x400573C")]
    [FieldOffset(Offset = "0xB8")]
    private Rect _oneRect;

    [Token(Token = "0x400573D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _screenTex;

    [Token(Token = "0x400573E")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _tex;

    [Token(Token = "0x400573F")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _sunColor;

    [Token(Token = "0x4005740")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _sunPos;

    [Token(Token = "0x4005741")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _sunVisible;

    [Token(Token = "0x17000EF6")]
    public int Settings
    {
        [Token(Token = "0x60060FA")]
        [Address(RVA = "0x20265B0", Offset = "0x2024FB0", VA = "0x1820265B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060FA token=0x60060FA RVA=0x20265B0"); }
    }

    [Token(Token = "0x60060FB")]
    [Address(RVA = "0x20265E0", Offset = "0x2024FE0", VA = "0x1820265E0")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060FB token=0x60060FB RVA=0x20265E0");
    }

    [Token(Token = "0x60060FC")]
    [Address(RVA = "0x2026970", Offset = "0x2025370", VA = "0x182026970")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060FC token=0x60060FC RVA=0x2026970");
    }

    [Token(Token = "0x60060FD")]
    [Address(RVA = "0x2026A70", Offset = "0x2025470", VA = "0x182026A70")]
    private Material GetVisibilityCheckerMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060FD token=0x60060FD RVA=0x2026A70");
    }

    [Token(Token = "0x60060FE")]
    [Address(RVA = "0x2026C00", Offset = "0x2025600", VA = "0x182026C00")]
    private Material GetMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060FE token=0x60060FE RVA=0x2026C00");
    }

    [Token(Token = "0x60060FF")]
    [Address(RVA = "0x2026E10", Offset = "0x2025810", VA = "0x182026E10")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060060FF token=0x60060FF RVA=0x2026E10");
    }

    [Token(Token = "0x6006100")]
    [Address(RVA = "0x2027220", Offset = "0x2025C20", VA = "0x182027220")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006100 token=0x6006100 RVA=0x2027220");
    }

    [Token(Token = "0x6006101")]
    [Address(RVA = "0x2027380", Offset = "0x2025D80", VA = "0x182027380")]
    private void OnApplicationQuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006101 token=0x6006101 RVA=0x2027380");
    }

    [Token(Token = "0x6006102")]
    [Address(RVA = "0x20274E0", Offset = "0x2025EE0", VA = "0x1820274E0")]
    private void VisibilityChecker(RenderTexture source, RenderTexture destination, Vector4 sunPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006102 token=0x6006102 RVA=0x20274E0");
    }

    [Token(Token = "0x6006103")]
    [Address(RVA = "0x2027A40", Offset = "0x2026440", VA = "0x182027A40")]
    private static Color ColorCorrector(Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006103 token=0x6006103 RVA=0x2027A40");
    }

    [Token(Token = "0x6006104")]
    [Address(RVA = "0x2027A80", Offset = "0x2026480", VA = "0x182027A80")]
    private bool LightVisible(Vector3 lightDirection, out Vector2 onScreen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006104 token=0x6006104 RVA=0x2027A80");
    }

    [Token(Token = "0x6006105")]
    [Address(RVA = "0x2027CA0", Offset = "0x20266A0", VA = "0x182027CA0")]
    private bool LightVisibleOnScreen(Vector2 lightPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006105 token=0x6006105 RVA=0x2027CA0");
    }

    [Token(Token = "0x6006106")]
    [Address(RVA = "0x2027CE0", Offset = "0x20266E0", VA = "0x182027CE0")]
    public static Texture2D GetTexFromCurve(AnimationCurve curve, int width = 255)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006106 token=0x6006106 RVA=0x2027CE0");
    }

    [Token(Token = "0x6006107")]
    [Address(RVA = "0x2027F30", Offset = "0x2026930", VA = "0x182027F30")]
    public SunOnGlass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006107 token=0x6006107 RVA=0x2027F30");
    }

    [Token(Token = "0x6006108")]
    [Address(RVA = "0x2027F90", Offset = "0x2026990", VA = "0x182027F90")]
    static SunOnGlass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006108 token=0x6006108 RVA=0x2027F90");
    }
}
