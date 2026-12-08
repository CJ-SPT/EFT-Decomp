// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Profiling;

[Token(Token = "0x2000EA2")]
public class DepthPhotograper : MonoBehaviour, IPrecipitation
{
    [Token(Token = "0x4005ABC")]
    [FieldOffset(Offset = "0x0")]
    private static DepthPhotograper _instance;

    [Token(Token = "0x4005ABD")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private PowOfTwoDimensions _depthTextureDimension;

    [Token(Token = "0x4005ABE")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private float _yBias;

    [Token(Token = "0x4005ABF")]
    [FieldOffset(Offset = "0x28")]
    private float _radius;

    [Token(Token = "0x4005AC0")]
    [FieldOffset(Offset = "0x2C")]
    private float _diameter;

    [Token(Token = "0x4005AC1")]
    [FieldOffset(Offset = "0x30")]
    private Vector3 _mapStart;

    [Token(Token = "0x4005AC2")]
    [FieldOffset(Offset = "0x40")]
    private Camera _depthCamera;

    [Token(Token = "0x4005AC3")]
    [FieldOffset(Offset = "0x48")]
    private Material _blackMaterial;

    [Token(Token = "0x4005AC4")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private RenderTexture _depthRT;

    [Token(Token = "0x4005AC5")]
    [FieldOffset(Offset = "0x58")]
    private RenderTexture _cameraRT;

    [Token(Token = "0x4005AC6")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _start;

    [Token(Token = "0x4005AC7")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _mapScale;

    [Token(Token = "0x4005AC8")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _weatherDepthMap;

    [Token(Token = "0x4005AC9")]
    private const float MaxRaycastDistance = 100f;

    [Token(Token = "0x4005ACA")]
    [FieldOffset(Offset = "0x60")]
    private int _terrainLayer;

    [Token(Token = "0x4005ACB")]
    [FieldOffset(Offset = "0x68")]
    private CustomSampler _debug;

    [Token(Token = "0x4005ACC")]
    [FieldOffset(Offset = "0x70")]
    private Bounds _rainBounds;

    [Token(Token = "0x17000F5F")]
    public static DepthPhotograper Instance
    {
        [Token(Token = "0x600638B")]
        [Address(RVA = "0x2069250", Offset = "0x2067C50", VA = "0x182069250")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600638B token=0x600638B RVA=0x2069250"); }
    }

    [Token(Token = "0x17000F60")]
    private float MaxBoundSize
    {
        [Token(Token = "0x600638C")]
        [Address(RVA = "0x20692B0", Offset = "0x2067CB0", VA = "0x1820692B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600638C token=0x600638C RVA=0x20692B0"); }
    }

    [Token(Token = "0x600638D")]
    [Address(RVA = "0x2069350", Offset = "0x2067D50", VA = "0x182069350")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600638D token=0x600638D RVA=0x2069350");
    }

    [Token(Token = "0x600638E")]
    [Address(RVA = "0x2069400", Offset = "0x2067E00", VA = "0x182069400")]
    [ContextMenu("Render")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600638E token=0x600638E RVA=0x2069400");
    }

    [Token(Token = "0x600638F")]
    [Address(RVA = "0x20698D0", Offset = "0x20682D0", VA = "0x1820698D0")]
    private void CreateDepthRT()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600638F token=0x600638F RVA=0x20698D0");
    }

    [Token(Token = "0x6006390")]
    [Address(RVA = "0x2069B60", Offset = "0x2068560", VA = "0x182069B60", Slot = "4")]
    public bool CheckIfCameraUnderRain(Transform cameraTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006390 token=0x6006390 RVA=0x2069B60");
    }

    [Token(Token = "0x6006391")]
    [Address(RVA = "0x2069F60", Offset = "0x2068960", VA = "0x182069F60")]
    private void SetupDepthCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006391 token=0x6006391 RVA=0x2069F60");
    }

    [Token(Token = "0x6006392")]
    [Address(RVA = "0x206A570", Offset = "0x2068F70", VA = "0x18206A570")]
    private void RenderObstacles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006392 token=0x6006392 RVA=0x206A570");
    }

    [Token(Token = "0x6006393")]
    [Address(RVA = "0x206B280", Offset = "0x2069C80", VA = "0x18206B280")]
    private void SetShaderValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006393 token=0x6006393 RVA=0x206B280");
    }

    [Token(Token = "0x6006394")]
    [Address(RVA = "0x206B550", Offset = "0x2069F50", VA = "0x18206B550")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006394 token=0x6006394 RVA=0x206B550");
    }

    [Token(Token = "0x6006395")]
    [Address(RVA = "0x206B670", Offset = "0x206A070", VA = "0x18206B670")]
    public DepthPhotograper()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006395 token=0x6006395 RVA=0x206B670");
    }

    [Token(Token = "0x6006396")]
    [Address(RVA = "0x206B780", Offset = "0x206A180", VA = "0x18206B780")]
    static DepthPhotograper()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006396 token=0x6006396 RVA=0x206B780");
    }
}
