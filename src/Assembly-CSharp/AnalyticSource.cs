// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000DB2")]
[ExecuteInEditMode]
public class AnalyticSource : MonoBehaviour
{
    [Token(Token = "0x400537E")]
    [FieldOffset(Offset = "0x20")]
    [Help("If you want to update settings or transform wile plaing, you should call UpdateSettins manually")]
    public bool IsAdditional;

    [Token(Token = "0x400537F")]
    [FieldOffset(Offset = "0x24")]
    public float LightIntensity;

    [Token(Token = "0x4005380")]
    [FieldOffset(Offset = "0x28")]
    [Range(0f, 8f)]
    public float LightIntensityMultiplicator;

    [Token(Token = "0x4005381")]
    [FieldOffset(Offset = "0x2C")]
    public float FadeNormals;

    [Token(Token = "0x4005382")]
    [FieldOffset(Offset = "0x30")]
    public float AddAmbient;

    [Token(Token = "0x4005383")]
    [FieldOffset(Offset = "0x34")]
    public Vector2 DoorSize;

    [Token(Token = "0x4005384")]
    [FieldOffset(Offset = "0x3C")]
    public Vector3 CubeScale;

    [Token(Token = "0x4005385")]
    [FieldOffset(Offset = "0x48")]
    public Vector3 CubeShift;

    [Token(Token = "0x4005386")]
    [FieldOffset(Offset = "0x54")]
    public Vector3 FadeOut;

    [Token(Token = "0x4005387")]
    [FieldOffset(Offset = "0x60")]
    public Transform CubeControlHelper;

    [Token(Token = "0x4005388")]
    [FieldOffset(Offset = "0x68")]
    public AmbientLight.CullingSettings Culling;

    [Token(Token = "0x4005389")]
    [FieldOffset(Offset = "0x70")]
    public StencilShadow LinkedStencilShadow;

    [Token(Token = "0x400538A")]
    [FieldOffset(Offset = "0x78")]
    [HideInInspector]
    public Bounds Bounds;

    [Token(Token = "0x400538B")]
    [FieldOffset(Offset = "0x90")]
    [HideInInspector]
    public MaterialPropertyBlock MaterialPropertyBlock;

    [Token(Token = "0x400538C")]
    [FieldOffset(Offset = "0x98")]
    [HideInInspector]
    public Matrix4x4 LocalToWorldMatrix;

    [Token(Token = "0x400538D")]
    [FieldOffset(Offset = "0xD8")]
    [HideInInspector]
    public int ShaderPath;

    [Token(Token = "0x400538E")]
    [FieldOffset(Offset = "0xDC")]
    public int DesiredDrawPriority;

    [Token(Token = "0x400538F")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    [HideInInspector]
    private int _drawPriority;

    [Token(Token = "0x4005390")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _cubeScale;

    [Token(Token = "0x4005391")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _cubeShift;

    [Token(Token = "0x4005392")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _doorSize;

    [Token(Token = "0x4005393")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _fadeOut;

    [Token(Token = "0x4005394")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _fadeNormals;

    [Token(Token = "0x4005395")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _lightIntensity;

    [Token(Token = "0x4005396")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _lightIntensityMultiplicator;

    [Token(Token = "0x4005397")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _addAmbient;

    [Token(Token = "0x4005398")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _cubeLightMinZ;

    [NonSerialized]
    [Token(Token = "0x4005399")]
    [FieldOffset(Offset = "0xE4")]
    public bool IsAutocullVisible;

    [Token(Token = "0x400539A")]
    [FieldOffset(Offset = "0x24")]
    public static bool EnableAutoculling;

    [Token(Token = "0x400539B")]
    [FieldOffset(Offset = "0x25")]
    public static bool EnableDraw;

    [Token(Token = "0x17000E0F")]
    public int ActualDrawPriority
    {
        [Token(Token = "0x6005D9B")]
        [Address(RVA = "0x729AB0", Offset = "0x7284B0", VA = "0x180729AB0")]
        get
        {
            // Reimplemented token=0x06005D9B nativeRVA=0x729AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._drawPriority;
        }
    }

    [Token(Token = "0x6005D9C")]
    [Address(RVA = "0x1FC2BE0", Offset = "0x1FC15E0", VA = "0x181FC2BE0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D9C token=0x6005D9C RVA=0x1FC2BE0");
    }

    [Token(Token = "0x6005D9D")]
    [Address(RVA = "0x1FC2C40", Offset = "0x1FC1640", VA = "0x181FC2C40", Slot = "4")]
    protected virtual void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D9D token=0x6005D9D RVA=0x1FC2C40");
    }

    [Token(Token = "0x6005D9E")]
    [Address(RVA = "0x1FC2C50", Offset = "0x1FC1650", VA = "0x181FC2C50", Slot = "5")]
    protected virtual void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D9E token=0x6005D9E RVA=0x1FC2C50");
    }

    [Token(Token = "0x6005D9F")]
    [Address(RVA = "0x1FC2CB0", Offset = "0x1FC16B0", VA = "0x181FC2CB0", Slot = "6")]
    protected virtual void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D9F token=0x6005D9F RVA=0x1FC2CB0");
    }

    [Token(Token = "0x6005DA0")]
    [Address(RVA = "0x1FC2DB0", Offset = "0x1FC17B0", VA = "0x181FC2DB0")]
    public void UpdateSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DA0 token=0x6005DA0 RVA=0x1FC2DB0");
    }

    [Token(Token = "0x6005DA1")]
    [Address(RVA = "0x1FC3A10", Offset = "0x1FC2410", VA = "0x181FC3A10")]
    public AnalyticSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DA1 token=0x6005DA1 RVA=0x1FC3A10");
    }

    [Token(Token = "0x6005DA2")]
    [Address(RVA = "0x1FC3AC0", Offset = "0x1FC24C0", VA = "0x181FC3AC0")]
    static AnalyticSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DA2 token=0x6005DA2 RVA=0x1FC3AC0");
    }
}
