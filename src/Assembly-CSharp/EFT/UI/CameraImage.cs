// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003CE9")]
[ExecuteInEditMode]
[RequireComponent(typeof(RawImage))]
public sealed class CameraImage : MonoBehaviour
{
    [Token(Token = "0x2003CEA")]
    private struct LevelRenderSettings
    {
        [Token(Token = "0x4013ACB")]
        [FieldOffset(Offset = "0x0")]
        public Color AmbientEquatorColor;

        [Token(Token = "0x4013ACC")]
        [FieldOffset(Offset = "0x10")]
        public Color AmbientGroundColor;

        [Token(Token = "0x4013ACD")]
        [FieldOffset(Offset = "0x20")]
        public float AmbientIntensity;

        [Token(Token = "0x4013ACE")]
        [FieldOffset(Offset = "0x24")]
        public Color AmbientLight;

        [Token(Token = "0x4013ACF")]
        [FieldOffset(Offset = "0x34")]
        public AmbientMode AmbientMode;

        [Token(Token = "0x4013AD0")]
        [FieldOffset(Offset = "0x38")]
        public Color AmbientSkyColor;

        [Token(Token = "0x4013AD1")]
        [FieldOffset(Offset = "0x48")]
        public bool Fog;

        [Token(Token = "0x60172AA")]
        [Address(RVA = "0x1779CE0", Offset = "0x17786E0", VA = "0x181779CE0")]
        public static LevelRenderSettings Store()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172AA token=0x60172AA RVA=0x1779CE0");
        }

        [Token(Token = "0x60172AB")]
        [Address(RVA = "0x1779F40", Offset = "0x1778940", VA = "0x181779F40")]
        public static void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172AB token=0x60172AB RVA=0x1779F40");
        }

        [Token(Token = "0x60172AC")]
        [Address(RVA = "0x177A170", Offset = "0x1778B70", VA = "0x18177A170")]
        public void Restore()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172AC token=0x60172AC RVA=0x177A170");
        }
    }

    [Token(Token = "0x4013AC1")]
    [FieldOffset(Offset = "0x20")]
    public Camera targetCamera;

    [Token(Token = "0x4013AC2")]
    [FieldOffset(Offset = "0x28")]
    private RenderTexture _renderTexture;

    [Token(Token = "0x4013AC3")]
    [FieldOffset(Offset = "0x30")]
    public int TextureDepth;

    [Token(Token = "0x4013AC4")]
    [FieldOffset(Offset = "0x34")]
    public RenderTextureFormat TextureFormat;

    [Token(Token = "0x4013AC5")]
    [FieldOffset(Offset = "0x38")]
    public RenderTextureReadWrite RenderTextureReadWrite;

    [Token(Token = "0x4013AC6")]
    [FieldOffset(Offset = "0x3C")]
    public int Antialiasing;

    [Token(Token = "0x4013AC7")]
    [FieldOffset(Offset = "0x40")]
    private int _width;

    [Token(Token = "0x4013AC8")]
    [FieldOffset(Offset = "0x44")]
    private int _height;

    [Token(Token = "0x4013AC9")]
    [FieldOffset(Offset = "0x48")]
    private RawImage _rawImage;

    [Token(Token = "0x4013ACA")]
    [FieldOffset(Offset = "0x50")]
    private LevelRenderSettings _prevSettings;

    [Token(Token = "0x601729C")]
    [Address(RVA = "0x17783F0", Offset = "0x1776DF0", VA = "0x1817783F0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601729C token=0x601729C RVA=0x17783F0");
    }

    [Token(Token = "0x601729D")]
    [Address(RVA = "0x1778480", Offset = "0x1776E80", VA = "0x181778480")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601729D token=0x601729D RVA=0x1778480");
    }

    [Token(Token = "0x601729E")]
    [Address(RVA = "0x1778490", Offset = "0x1776E90", VA = "0x181778490")]
    public void InitCamera([CanBeNull] Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601729E token=0x601729E RVA=0x1778490");
    }

    [Token(Token = "0x601729F")]
    [Address(RVA = "0x1778510", Offset = "0x1776F10", VA = "0x181778510")]
    private void RecreateTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601729F token=0x601729F RVA=0x1778510");
    }

    [Token(Token = "0x60172A0")]
    [Address(RVA = "0x1778D50", Offset = "0x1777750", VA = "0x181778D50")]
    public void SetRawImageColor(Color32 color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172A0 token=0x60172A0 RVA=0x1778D50");
    }

    [Token(Token = "0x60172A1")]
    [Address(RVA = "0x1778E40", Offset = "0x1777840", VA = "0x181778E40")]
    public void CleanUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172A1 token=0x60172A1 RVA=0x1778E40");
    }

    [Token(Token = "0x60172A2")]
    [Address(RVA = "0x17794C0", Offset = "0x1777EC0", VA = "0x1817794C0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172A2 token=0x60172A2 RVA=0x17794C0");
    }

    [Token(Token = "0x60172A3")]
    [Address(RVA = "0x17795F0", Offset = "0x1777FF0", VA = "0x1817795F0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172A3 token=0x60172A3 RVA=0x17795F0");
    }

    [Token(Token = "0x60172A4")]
    [Address(RVA = "0x17795F0", Offset = "0x1777FF0", VA = "0x1817795F0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172A4 token=0x60172A4 RVA=0x17795F0");
    }

    [Token(Token = "0x60172A5")]
    [Address(RVA = "0x1779600", Offset = "0x1778000", VA = "0x181779600")]
    private void SetupRenderSettings(Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172A5 token=0x60172A5 RVA=0x1779600");
    }

    [Token(Token = "0x60172A6")]
    [Address(RVA = "0x17798B0", Offset = "0x17782B0", VA = "0x1817798B0")]
    private void SetupPreCull(Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172A6 token=0x60172A6 RVA=0x17798B0");
    }

    [Token(Token = "0x60172A7")]
    [Address(RVA = "0x17799F0", Offset = "0x17783F0", VA = "0x1817799F0")]
    private void ForceInterfaceRenderSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172A7 token=0x60172A7 RVA=0x17799F0");
    }

    [Token(Token = "0x60172A8")]
    [Address(RVA = "0x1779B30", Offset = "0x1778530", VA = "0x181779B30")]
    private void RestoreRenderSettings(Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172A8 token=0x60172A8 RVA=0x1779B30");
    }

    [Token(Token = "0x60172A9")]
    [Address(RVA = "0x1779C80", Offset = "0x1778680", VA = "0x181779C80")]
    public CameraImage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060172A9 token=0x60172A9 RVA=0x1779C80");
    }
}
