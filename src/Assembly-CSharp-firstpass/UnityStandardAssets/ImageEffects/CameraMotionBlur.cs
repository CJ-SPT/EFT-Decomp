// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x200002F")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Camera/Camera Motion Blur")]
public class CameraMotionBlur : PostEffectsBase
{
    [Token(Token = "0x2000030")]
    public enum MotionBlurFilter
    {
        [Token(Token = "0x4000143")]
        CameraMotion,

        [Token(Token = "0x4000144")]
        LocalBlur,

        [Token(Token = "0x4000145")]
        Reconstruction,

        [Token(Token = "0x4000146")]
        ReconstructionDX11,

        [Token(Token = "0x4000147")]
        ReconstructionDisc,
    }

    [Token(Token = "0x4000124")]
    [FieldOffset(Offset = "0x0")]
    private static float MAX_RADIUS;

    [Token(Token = "0x4000125")]
    [FieldOffset(Offset = "0x30")]
    public MotionBlurFilter filterType;

    [Token(Token = "0x4000126")]
    [FieldOffset(Offset = "0x34")]
    public bool preview;

    [Token(Token = "0x4000127")]
    [FieldOffset(Offset = "0x38")]
    public Vector3 previewScale;

    [Token(Token = "0x4000128")]
    [FieldOffset(Offset = "0x44")]
    public float movementScale;

    [Token(Token = "0x4000129")]
    [FieldOffset(Offset = "0x48")]
    public float rotationScale;

    [Token(Token = "0x400012A")]
    [FieldOffset(Offset = "0x4C")]
    public float maxVelocity;

    [Token(Token = "0x400012B")]
    [FieldOffset(Offset = "0x50")]
    public float minVelocity;

    [Token(Token = "0x400012C")]
    [FieldOffset(Offset = "0x54")]
    public float velocityScale;

    [Token(Token = "0x400012D")]
    [FieldOffset(Offset = "0x58")]
    public float softZDistance;

    [Token(Token = "0x400012E")]
    [FieldOffset(Offset = "0x5C")]
    public int velocityDownsample;

    [Token(Token = "0x400012F")]
    [FieldOffset(Offset = "0x60")]
    public LayerMask excludeLayers;

    [Token(Token = "0x4000130")]
    [FieldOffset(Offset = "0x68")]
    private GameObject tmpCam;

    [Token(Token = "0x4000131")]
    [FieldOffset(Offset = "0x70")]
    public Shader shader;

    [Token(Token = "0x4000132")]
    [FieldOffset(Offset = "0x78")]
    public Shader dx11MotionBlurShader;

    [Token(Token = "0x4000133")]
    [FieldOffset(Offset = "0x80")]
    public Shader replacementClear;

    [Token(Token = "0x4000134")]
    [FieldOffset(Offset = "0x88")]
    private Material motionBlurMaterial;

    [Token(Token = "0x4000135")]
    [FieldOffset(Offset = "0x90")]
    private Material dx11MotionBlurMaterial;

    [Token(Token = "0x4000136")]
    [FieldOffset(Offset = "0x98")]
    public Texture2D noiseTexture;

    [Token(Token = "0x4000137")]
    [FieldOffset(Offset = "0xA0")]
    public float jitter;

    [Token(Token = "0x4000138")]
    [FieldOffset(Offset = "0xA4")]
    public bool showVelocity;

    [Token(Token = "0x4000139")]
    [FieldOffset(Offset = "0xA8")]
    public float showVelocityScale;

    [Token(Token = "0x400013A")]
    [FieldOffset(Offset = "0xAC")]
    private Matrix4x4 currentViewProjMat;

    [Token(Token = "0x400013B")]
    [FieldOffset(Offset = "0xEC")]
    private Matrix4x4 prevViewProjMat;

    [Token(Token = "0x400013C")]
    [FieldOffset(Offset = "0x12C")]
    private int prevFrameCount;

    [Token(Token = "0x400013D")]
    [FieldOffset(Offset = "0x130")]
    private bool wasActive;

    [Token(Token = "0x400013E")]
    [FieldOffset(Offset = "0x134")]
    private Vector3 prevFrameForward;

    [Token(Token = "0x400013F")]
    [FieldOffset(Offset = "0x140")]
    private Vector3 prevFrameUp;

    [Token(Token = "0x4000140")]
    [FieldOffset(Offset = "0x14C")]
    private Vector3 prevFramePos;

    [Token(Token = "0x4000141")]
    [FieldOffset(Offset = "0x158")]
    private Camera _camera;

    [Token(Token = "0x60000AF")]
    [Address(RVA = "0x6D6010", Offset = "0x6D4A10", VA = "0x1806D6010")]
    private void CalculateViewProjection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AF token=0x60000AF RVA=0x6D6010");
    }

    [Token(Token = "0x60000B0")]
    [Address(RVA = "0x6D62B0", Offset = "0x6D4CB0", VA = "0x1806D62B0")]
    private new void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B0 token=0x60000B0 RVA=0x6D62B0");
    }

    [Token(Token = "0x60000B1")]
    [Address(RVA = "0x6D64D0", Offset = "0x6D4ED0", VA = "0x1806D64D0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B1 token=0x60000B1 RVA=0x6D64D0");
    }

    [Token(Token = "0x60000B2")]
    [Address(RVA = "0x6D66B0", Offset = "0x6D50B0", VA = "0x1806D66B0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B2 token=0x60000B2 RVA=0x6D66B0");
    }

    [Token(Token = "0x60000B3")]
    [Address(RVA = "0x6D6B10", Offset = "0x6D5510", VA = "0x1806D6B10", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B3 token=0x60000B3 RVA=0x6D6B10");
    }

    [Token(Token = "0x60000B4")]
    [Address(RVA = "0x6D6C60", Offset = "0x6D5660", VA = "0x1806D6C60")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B4 token=0x60000B4 RVA=0x6D6C60");
    }

    [Token(Token = "0x60000B5")]
    [Address(RVA = "0x6D8B80", Offset = "0x6D7580", VA = "0x1806D8B80")]
    private void Remember()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B5 token=0x60000B5 RVA=0x6D8B80");
    }

    [Token(Token = "0x60000B6")]
    [Address(RVA = "0x6D8D00", Offset = "0x6D7700", VA = "0x1806D8D00")]
    private Camera GetTmpCam()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B6 token=0x60000B6 RVA=0x6D8D00");
    }

    [Token(Token = "0x60000B7")]
    [Address(RVA = "0x6D96B0", Offset = "0x6D80B0", VA = "0x1806D96B0")]
    private void StartFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B7 token=0x60000B7 RVA=0x6D96B0");
    }

    [Token(Token = "0x60000B8")]
    [Address(RVA = "0x6D9840", Offset = "0x6D8240", VA = "0x1806D9840")]
    private static int divRoundUp(int x, int d)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B8 token=0x60000B8 RVA=0x6D9840");
    }

    [Token(Token = "0x60000B9")]
    [Address(RVA = "0x6D9850", Offset = "0x6D8250", VA = "0x1806D9850")]
    public CameraMotionBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B9 token=0x60000B9 RVA=0x6D9850");
    }

    [Token(Token = "0x60000BA")]
    [Address(RVA = "0x6D9A00", Offset = "0x6D8400", VA = "0x1806D9A00")]
    static CameraMotionBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BA token=0x60000BA RVA=0x6D9A00");
    }
}
