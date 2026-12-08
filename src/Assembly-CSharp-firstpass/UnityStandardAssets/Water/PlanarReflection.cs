// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.Water;

[Token(Token = "0x2000017")]
[ExecuteInEditMode]
[RequireComponent(typeof(WaterBase))]
public class PlanarReflection : MonoBehaviour
{
    [Token(Token = "0x4000063")]
    [FieldOffset(Offset = "0x20")]
    public LayerMask reflectionMask;

    [Token(Token = "0x4000064")]
    [FieldOffset(Offset = "0x24")]
    public bool reflectSkybox;

    [Token(Token = "0x4000065")]
    [FieldOffset(Offset = "0x28")]
    public Color clearColor;

    [Token(Token = "0x4000066")]
    [FieldOffset(Offset = "0x38")]
    public string reflectionSampler;

    [Token(Token = "0x4000067")]
    [FieldOffset(Offset = "0x40")]
    public float clipPlaneOffset;

    [Token(Token = "0x4000068")]
    [FieldOffset(Offset = "0x44")]
    private Vector3 m_Oldpos;

    [Token(Token = "0x4000069")]
    [FieldOffset(Offset = "0x50")]
    private Camera m_ReflectionCamera;

    [Token(Token = "0x400006A")]
    [FieldOffset(Offset = "0x58")]
    private Material m_SharedMaterial;

    [Token(Token = "0x400006B")]
    [FieldOffset(Offset = "0x60")]
    private Dictionary<Camera, bool> m_HelperCameras;

    [Token(Token = "0x600006A")]
    [Address(RVA = "0x6C9880", Offset = "0x6C8280", VA = "0x1806C9880")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006A token=0x600006A RVA=0x6C9880");
    }

    [Token(Token = "0x600006B")]
    [Address(RVA = "0x6C99E0", Offset = "0x6C83E0", VA = "0x1806C99E0")]
    private Camera CreateReflectionCameraFor(Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006B token=0x600006B RVA=0x6C99E0");
    }

    [Token(Token = "0x600006C")]
    [Address(RVA = "0x6CA000", Offset = "0x6C8A00", VA = "0x1806CA000")]
    private void SetStandardCameraParameter(Camera cam, LayerMask mask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006C token=0x600006C RVA=0x6CA000");
    }

    [Token(Token = "0x600006D")]
    [Address(RVA = "0x6CA110", Offset = "0x6C8B10", VA = "0x1806CA110")]
    private RenderTexture CreateTextureFor(Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006D token=0x600006D RVA=0x6CA110");
    }

    [Token(Token = "0x600006E")]
    [Address(RVA = "0x6CA2F0", Offset = "0x6C8CF0", VA = "0x1806CA2F0")]
    public void RenderHelpCameras(Camera currentCam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006E token=0x600006E RVA=0x6CA2F0");
    }

    [Token(Token = "0x600006F")]
    [Address(RVA = "0x6CA600", Offset = "0x6C9000", VA = "0x1806CA600")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006F token=0x600006F RVA=0x6CA600");
    }

    [Token(Token = "0x6000070")]
    [Address(RVA = "0x6CA650", Offset = "0x6C9050", VA = "0x1806CA650")]
    public void WaterTileBeingRendered(Transform tr, Camera currentCam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000070 token=0x6000070 RVA=0x6CA650");
    }

    [Token(Token = "0x6000071")]
    [Address(RVA = "0x6CA810", Offset = "0x6C9210", VA = "0x1806CA810")]
    public void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000071 token=0x6000071 RVA=0x6CA810");
    }

    [Token(Token = "0x6000072")]
    [Address(RVA = "0x6CA870", Offset = "0x6C9270", VA = "0x1806CA870")]
    public void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000072 token=0x6000072 RVA=0x6CA870");
    }

    [Token(Token = "0x6000073")]
    [Address(RVA = "0x6CA8D0", Offset = "0x6C92D0", VA = "0x1806CA8D0")]
    private void RenderReflectionFor(Camera cam, Camera reflectCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000073 token=0x6000073 RVA=0x6CA8D0");
    }

    [Token(Token = "0x6000074")]
    [Address(RVA = "0x6CBA50", Offset = "0x6CA450", VA = "0x1806CBA50")]
    private void SaneCameraSettings(Camera helperCam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000074 token=0x6000074 RVA=0x6CBA50");
    }

    [Token(Token = "0x6000075")]
    [Address(RVA = "0x6CBC80", Offset = "0x6CA680", VA = "0x1806CBC80")]
    private static Matrix4x4 CalculateObliqueMatrix(Matrix4x4 projection, Vector4 clipPlane)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000075 token=0x6000075 RVA=0x6CBC80");
    }

    [Token(Token = "0x6000076")]
    [Address(RVA = "0x6CBEC0", Offset = "0x6CA8C0", VA = "0x1806CBEC0")]
    private static Matrix4x4 CalculateReflectionMatrix(Matrix4x4 reflectionMat, Vector4 plane)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000076 token=0x6000076 RVA=0x6CBEC0");
    }

    [Token(Token = "0x6000077")]
    [Address(RVA = "0x6CC030", Offset = "0x6CAA30", VA = "0x1806CC030")]
    private static float Sgn(float a)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000077 token=0x6000077 RVA=0x6CC030");
    }

    [Token(Token = "0x6000078")]
    [Address(RVA = "0x6CC060", Offset = "0x6CAA60", VA = "0x1806CC060")]
    private Vector4 CameraSpacePlane(Camera cam, Vector3 pos, Vector3 normal, float sideSign)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000078 token=0x6000078 RVA=0x6CC060");
    }

    [Token(Token = "0x6000079")]
    [Address(RVA = "0x6CC490", Offset = "0x6CAE90", VA = "0x1806CC490")]
    public PlanarReflection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000079 token=0x6000079 RVA=0x6CC490");
    }
}
