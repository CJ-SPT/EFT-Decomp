// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000EBC")]
public class WinterScript : MonoBehaviour
{
    [Token(Token = "0x2000EBD")]
    public class AudioLerper
    {
        [Token(Token = "0x4005B74")]
        [FieldOffset(Offset = "0x10")]
        private AudioClip _sourceClip;

        [Token(Token = "0x4005B75")]
        [FieldOffset(Offset = "0x18")]
        private float[] _data;

        [Token(Token = "0x4005B76")]
        [FieldOffset(Offset = "0x20")]
        private float[] _sourceData;

        [Token(Token = "0x4005B77")]
        [FieldOffset(Offset = "0x28")]
        private float[] _addData;

        [Token(Token = "0x4005B78")]
        [FieldOffset(Offset = "0x30")]
        private int _length;

        [Token(Token = "0x600642E")]
        [Address(RVA = "0x207A800", Offset = "0x2079200", VA = "0x18207A800")]
        public AudioLerper(AudioClip sourceClip, float[] addData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600642E token=0x600642E RVA=0x207A800");
        }

        [Token(Token = "0x600642F")]
        [Address(RVA = "0x207ACE0", Offset = "0x20796E0", VA = "0x18207ACE0")]
        public void Add(float f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600642F token=0x600642F RVA=0x207ACE0");
        }
    }

    [Token(Token = "0x2000EBE")]
    public class TerrainDetailsRepaint
    {
        [Token(Token = "0x2000EBF")]
        private class DetailColorLerper
        {
            [Token(Token = "0x4005B81")]
            [FieldOffset(Offset = "0x0")]
            private static readonly Color White;

            [Token(Token = "0x4005B82")]
            [FieldOffset(Offset = "0x10")]
            private DetailPrototype _prototype;

            [Token(Token = "0x4005B83")]
            [FieldOffset(Offset = "0x18")]
            private Color _dryColor;

            [Token(Token = "0x4005B84")]
            [FieldOffset(Offset = "0x28")]
            private Color _healthyColor;

            [Token(Token = "0x6006434")]
            [Address(RVA = "0x207BD90", Offset = "0x207A790", VA = "0x18207BD90")]
            public DetailColorLerper(DetailPrototype prototype)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006434 token=0x6006434 RVA=0x207BD90");
            }

            [Token(Token = "0x6006435")]
            [Address(RVA = "0x207BE10", Offset = "0x207A810", VA = "0x18207BE10")]
            public void Lerp(float t)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006435 token=0x6006435 RVA=0x207BE10");
            }

            [Token(Token = "0x6006436")]
            [Address(RVA = "0x207C020", Offset = "0x207AA20", VA = "0x18207C020")]
            private static Color Lerp(Color a, Color b, float t)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006436 token=0x6006436 RVA=0x207C020");
            }

            [Token(Token = "0x6006437")]
            [Address(RVA = "0x207C090", Offset = "0x207AA90", VA = "0x18207C090")]
            static DetailColorLerper()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006437 token=0x6006437 RVA=0x207C090");
            }
        }

        [Token(Token = "0x4005B79")]
        [FieldOffset(Offset = "0x10")]
        private TerrainData _terrainData;

        [Token(Token = "0x4005B7A")]
        [FieldOffset(Offset = "0x18")]
        private DetailPrototype[] _prototypes;

        [Token(Token = "0x4005B7B")]
        [FieldOffset(Offset = "0x20")]
        private DetailColorLerper[] _lerpers;

        [Token(Token = "0x4005B7C")]
        [FieldOffset(Offset = "0x28")]
        private int[] _green;

        [Token(Token = "0x4005B7D")]
        [FieldOffset(Offset = "0x30")]
        private Color32[] _source;

        [Token(Token = "0x4005B7E")]
        [FieldOffset(Offset = "0x38")]
        private Color32[] _current;

        [Token(Token = "0x4005B7F")]
        [FieldOffset(Offset = "0x40")]
        private Texture2D _texture;

        [Token(Token = "0x4005B80")]
        [FieldOffset(Offset = "0x48")]
        private float _lastT;

        [Token(Token = "0x6006430")]
        [Address(RVA = "0x207AD70", Offset = "0x2079770", VA = "0x18207AD70")]
        public TerrainDetailsRepaint(Terrain terrain, Texture2D detailTex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006430 token=0x6006430 RVA=0x207AD70");
        }

        [Token(Token = "0x6006431")]
        [Address(RVA = "0x207B760", Offset = "0x207A160", VA = "0x18207B760")]
        public void Update(float t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006431 token=0x6006431 RVA=0x207B760");
        }

        [Token(Token = "0x6006432")]
        [Address(RVA = "0x207BC50", Offset = "0x207A650", VA = "0x18207BC50")]
        private static void CalcWithoutShader(Color32[] source, Color32[] current, int[] green)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006432 token=0x6006432 RVA=0x207BC50");
        }

        [Token(Token = "0x6006433")]
        [Address(RVA = "0x207BD70", Offset = "0x207A770", VA = "0x18207BD70")]
        private static byte Add(byte a, int b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006433 token=0x6006433 RVA=0x207BD70");
        }
    }

    [Token(Token = "0x4005B4F")]
    [FieldOffset(Offset = "0x20")]
    public float debugValue;

    [Token(Token = "0x4005B50")]
    [FieldOffset(Offset = "0x24")]
    public bool debugWrite;

    [Token(Token = "0x4005B51")]
    [FieldOffset(Offset = "0x28")]
    public Texture SnowTex;

    [Token(Token = "0x4005B52")]
    [FieldOffset(Offset = "0x30")]
    public float StartTime;

    [Token(Token = "0x4005B53")]
    [FieldOffset(Offset = "0x38")]
    public AnimationCurve SnowLevelCurve;

    [Token(Token = "0x4005B54")]
    [FieldOffset(Offset = "0x40")]
    public AnimationCurve SnowFallingCurve;

    [Token(Token = "0x4005B55")]
    [FieldOffset(Offset = "0x48")]
    public AnimationCurve DesaturateSunCurve;

    [Token(Token = "0x4005B56")]
    [FieldOffset(Offset = "0x50")]
    public AnimationCurve SunIntensityCurve;

    [Token(Token = "0x4005B57")]
    [FieldOffset(Offset = "0x58")]
    public AnimationCurve SoundsLerpCurve;

    [Token(Token = "0x4005B58")]
    [FieldOffset(Offset = "0x60")]
    public AudioClip[] SnowStepClip;

    [Token(Token = "0x4005B59")]
    [FieldOffset(Offset = "0x68")]
    public AudioClip SnowyWind;

    [Token(Token = "0x4005B5A")]
    [FieldOffset(Offset = "0x70")]
    public AnimationCurve MusicFadeOut;

    [Token(Token = "0x4005B5B")]
    [FieldOffset(Offset = "0x78")]
    public AnimationCurve MusicFadeIn;

    [Token(Token = "0x4005B5C")]
    [FieldOffset(Offset = "0x80")]
    public AnimationCurve BreathCurve;

    [Token(Token = "0x4005B5D")]
    [FieldOffset(Offset = "0x88")]
    public float FadeShadow;

    [Token(Token = "0x4005B5E")]
    [FieldOffset(Offset = "0x8C")]
    public float FadeScratches;

    [Token(Token = "0x4005B5F")]
    [FieldOffset(Offset = "0x90")]
    public float FadeFog;

    [Token(Token = "0x4005B60")]
    [FieldOffset(Offset = "0x98")]
    private Light _sun;

    [Token(Token = "0x4005B61")]
    [FieldOffset(Offset = "0xA0")]
    private Color _sourceSunColor;

    [Token(Token = "0x4005B62")]
    [FieldOffset(Offset = "0xB0")]
    private Color _desaturatedSunColor;

    [Token(Token = "0x4005B63")]
    [FieldOffset(Offset = "0xC0")]
    private float _sunIntensity;

    [Token(Token = "0x4005B64")]
    [FieldOffset(Offset = "0xC4")]
    private float _shadowStrength;

    [Token(Token = "0x4005B65")]
    [FieldOffset(Offset = "0xC8")]
    private float _lastStepLerpVal;

    [Token(Token = "0x4005B66")]
    [FieldOffset(Offset = "0xD0")]
    private AudioSource _oldMusic;

    [Token(Token = "0x4005B67")]
    [FieldOffset(Offset = "0xD8")]
    private AudioSource _newMusic;

    [Token(Token = "0x4005B68")]
    [FieldOffset(Offset = "0xE0")]
    private LinkedList<AudioLerper> _lerpers;

    [Token(Token = "0x4005B69")]
    [FieldOffset(Offset = "0xE8")]
    public Transform BreathSystem;

    [Token(Token = "0x4005B6A")]
    [FieldOffset(Offset = "0xF0")]
    private Transform _breathTr;

    [Token(Token = "0x4005B6B")]
    [FieldOffset(Offset = "0xF8")]
    private ParticleSystem _breathPs;

    [Token(Token = "0x4005B6C")]
    [FieldOffset(Offset = "0x100")]
    private Transform _cameraParent;

    [Token(Token = "0x4005B6D")]
    [FieldOffset(Offset = "0x108")]
    public LayerMask DepthRendererMask;

    [Token(Token = "0x4005B6E")]
    [FieldOffset(Offset = "0x110")]
    public Material DepthMaterial;

    [Token(Token = "0x4005B6F")]
    [FieldOffset(Offset = "0x118")]
    public Material TerrainMaterial;

    [Token(Token = "0x4005B70")]
    [FieldOffset(Offset = "0x120")]
    private TerrainDetailsRepaint _terrainDetailsRepaint;

    [Token(Token = "0x4005B71")]
    [FieldOffset(Offset = "0x128")]
    public AnimationCurve TerrainDetailCurve;

    [Token(Token = "0x4005B72")]
    [FieldOffset(Offset = "0x130")]
    public Texture2D[] TerrainDetails;

    [Token(Token = "0x4005B73")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _specColor;

    [Token(Token = "0x6006423")]
    [Address(RVA = "0x20763B0", Offset = "0x2074DB0", VA = "0x1820763B0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006423 token=0x6006423 RVA=0x20763B0");
    }

    [Token(Token = "0x6006424")]
    [Address(RVA = "0x2076AE0", Offset = "0x20754E0", VA = "0x182076AE0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006424 token=0x6006424 RVA=0x2076AE0");
    }

    [Token(Token = "0x6006425")]
    [Address(RVA = "0x20783F0", Offset = "0x2076DF0", VA = "0x1820783F0")]
    private void StartLevel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006425 token=0x6006425 RVA=0x20783F0");
    }

    [Token(Token = "0x6006426")]
    [Address(RVA = "0x2078D70", Offset = "0x2077770", VA = "0x182078D70")]
    private void FixTerrainSpecular()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006426 token=0x6006426 RVA=0x2078D70");
    }

    [Token(Token = "0x6006427")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void SoundInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006427 token=0x6006427 RVA=0x6C2000");
    }

    [Token(Token = "0x6006428")]
    [Address(RVA = "0x2078EB0", Offset = "0x20778B0", VA = "0x182078EB0")]
    private static Color Desaturate(Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006428 token=0x6006428 RVA=0x2078EB0");
    }

    [Token(Token = "0x6006429")]
    [Address(RVA = "0x2078EE0", Offset = "0x20778E0", VA = "0x182078EE0")]
    private void RenderSnowDepth()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006429 token=0x6006429 RVA=0x2078EE0");
    }

    [Token(Token = "0x600642A")]
    [Address(RVA = "0x2079FD0", Offset = "0x20789D0", VA = "0x182079FD0")]
    private static LinkedList<Renderer> FindTrees()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600642A token=0x600642A RVA=0x2079FD0");
    }

    [Token(Token = "0x600642B")]
    [Address(RVA = "0x207A540", Offset = "0x2078F40", VA = "0x18207A540")]
    private static Vector2 GetMinMaxY()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600642B token=0x600642B RVA=0x207A540");
    }

    [Token(Token = "0x600642C")]
    [Address(RVA = "0x207A560", Offset = "0x2078F60", VA = "0x18207A560")]
    public WinterScript()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600642C token=0x600642C RVA=0x207A560");
    }

    [Token(Token = "0x600642D")]
    [Address(RVA = "0x207A6E0", Offset = "0x20790E0", VA = "0x18207A6E0")]
    static WinterScript()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600642D token=0x600642D RVA=0x207A6E0");
    }
}
