// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000DBD")]
[ExecuteInEditMode]
public class AdvancedLight : MonoBehaviour, IRenderer
{
    [Token(Token = "0x2000DBE")]
    public enum LightTypeEnum
    {
        [Token(Token = "0x40053FC")]
        Point,

        [Token(Token = "0x40053FD")]
        Directional,
    }

    [Token(Token = "0x2000DBF")]
    public enum ShadingTypeEnum
    {
        [Token(Token = "0x40053FF")]
        Diffuse,

        [Token(Token = "0x4005400")]
        Specular,

        [Token(Token = "0x4005401")]
        DiffuseAndSpecular,
    }

    [Token(Token = "0x40053DD")]
    [FieldOffset(Offset = "0x20")]
    public Shader Shader;

    [Token(Token = "0x40053DE")]
    [FieldOffset(Offset = "0x28")]
    public LightTypeEnum LightType;

    [Token(Token = "0x40053DF")]
    [FieldOffset(Offset = "0x30")]
    public Mesh Mesh;

    [Token(Token = "0x40053E0")]
    [FieldOffset(Offset = "0x38")]
    public int SubMesh;

    [Token(Token = "0x40053E1")]
    [FieldOffset(Offset = "0x40")]
    public Transform LightPosition;

    [Token(Token = "0x40053E2")]
    [FieldOffset(Offset = "0x48")]
    [ColorUsage(false, true)]
    public Color Color;

    [Token(Token = "0x40053E3")]
    [FieldOffset(Offset = "0x58")]
    public float Radius;

    [Token(Token = "0x40053E4")]
    [FieldOffset(Offset = "0x5C")]
    public ShadingTypeEnum ShadingType;

    [Token(Token = "0x40053E5")]
    [FieldOffset(Offset = "0x60")]
    public bool ShowDebugShapes;

    [Token(Token = "0x40053E6")]
    [FieldOffset(Offset = "0x68")]
    public Transform CubeControlHelper;

    [Token(Token = "0x40053E7")]
    [FieldOffset(Offset = "0x70")]
    public bool FullScreen;

    [Token(Token = "0x40053E8")]
    [FieldOffset(Offset = "0x74")]
    [HideInInspector]
    public Vector3 CubeScale;

    [Token(Token = "0x40053E9")]
    [FieldOffset(Offset = "0x80")]
    [HideInInspector]
    public Vector3 CubeShift;

    [Token(Token = "0x40053EA")]
    [FieldOffset(Offset = "0x90")]
    private Material _material;

    [Token(Token = "0x40053EB")]
    [FieldOffset(Offset = "0x98")]
    private Transform _transform;

    [Token(Token = "0x40053EC")]
    [FieldOffset(Offset = "0xA0")]
    private Transform _targetTransform;

    [Token(Token = "0x40053ED")]
    [FieldOffset(Offset = "0xA8")]
    private int _lightPositionPropertyID;

    [Token(Token = "0x40053EE")]
    [FieldOffset(Offset = "0xAC")]
    private int _lightDirectionPropertyID;

    [Token(Token = "0x40053EF")]
    [FieldOffset(Offset = "0xB0")]
    private int _srcBlendID;

    [Token(Token = "0x40053F0")]
    [FieldOffset(Offset = "0xB4")]
    private int _dstBlendID;

    [Token(Token = "0x40053F1")]
    [FieldOffset(Offset = "0xB8")]
    private int _colorID;

    [Token(Token = "0x40053F2")]
    [FieldOffset(Offset = "0xBC")]
    private int _invSqRadiusID;

    [Token(Token = "0x40053F3")]
    [FieldOffset(Offset = "0xC0")]
    private float _lastRadius;

    [Token(Token = "0x40053F4")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Vector3 VectorOne;

    [Token(Token = "0x40053F5")]
    [FieldOffset(Offset = "0xC")]
    private static readonly Vector3 VectorZero;

    [Token(Token = "0x40053F6")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _color;

    [Token(Token = "0x40053F7")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _invSqRadius;

    [Token(Token = "0x40053F8")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _fullScreen;

    [Token(Token = "0x40053F9")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _cubeHelperScale;

    [Token(Token = "0x40053FA")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _cubeHelperShift;

    [Token(Token = "0x6005DE5")]
    [Address(RVA = "0x1FCBD10", Offset = "0x1FCA710", VA = "0x181FCBD10")]
    private void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DE5 token=0x6005DE5 RVA=0x1FCBD10");
    }

    [Token(Token = "0x6005DE6")]
    [Address(RVA = "0x1FCC400", Offset = "0x1FCAE00", VA = "0x181FCC400")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DE6 token=0x6005DE6 RVA=0x1FCC400");
    }

    [Token(Token = "0x6005DE7")]
    [Address(RVA = "0x1FCC560", Offset = "0x1FCAF60", VA = "0x181FCC560")]
    private void SetHelperParamsToShader()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DE7 token=0x6005DE7 RVA=0x1FCC560");
    }

    [Token(Token = "0x6005DE8")]
    [Address(RVA = "0x1FCC9E0", Offset = "0x1FCB3E0", VA = "0x181FCC9E0")]
    public static void UpdateKeywords(Material material, Enum enumValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DE8 token=0x6005DE8 RVA=0x1FCC9E0");
    }

    [Token(Token = "0x6005DE9")]
    [Address(RVA = "0x1FCCBB0", Offset = "0x1FCB5B0", VA = "0x181FCCBB0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DE9 token=0x6005DE9 RVA=0x1FCCBB0");
    }

    [Token(Token = "0x6005DEA")]
    [Address(RVA = "0x1FCCBC0", Offset = "0x1FCB5C0", VA = "0x181FCCBC0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DEA token=0x6005DEA RVA=0x1FCCBC0");
    }

    [Token(Token = "0x6005DEB")]
    [Address(RVA = "0x1FCCC20", Offset = "0x1FCB620", VA = "0x181FCCC20")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DEB token=0x6005DEB RVA=0x1FCCC20");
    }

    [Token(Token = "0x6005DEC")]
    [Address(RVA = "0x1FCCC80", Offset = "0x1FCB680", VA = "0x181FCCC80")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DEC token=0x6005DEC RVA=0x1FCCC80");
    }

    [Token(Token = "0x6005DED")]
    [Address(RVA = "0x1FCCC80", Offset = "0x1FCB680", VA = "0x181FCCC80")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DED token=0x6005DED RVA=0x1FCCC80");
    }

    [Token(Token = "0x6005DEE")]
    [Address(RVA = "0x1FCCCD0", Offset = "0x1FCB6D0", VA = "0x181FCCCD0")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DEE token=0x6005DEE RVA=0x1FCCCD0");
    }

    [Token(Token = "0x6005DEF")]
    [Address(RVA = "0x1FCCE50", Offset = "0x1FCB850", VA = "0x181FCCE50")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DEF token=0x6005DEF RVA=0x1FCCE50");
    }

    [Token(Token = "0x6005DF0")]
    [Address(RVA = "0x1FCD750", Offset = "0x1FCC150", VA = "0x181FCD750", Slot = "4")]
    public void Draw(CommandBuffer buffer, Plane[] frustrumPlanes, Camera cam)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DF0 token=0x6005DF0 RVA=0x1FCD750");
    }

    [Token(Token = "0x6005DF1")]
    [Address(RVA = "0x1FCDFA0", Offset = "0x1FCC9A0", VA = "0x181FCDFA0")]
    public AdvancedLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DF1 token=0x6005DF1 RVA=0x1FCDFA0");
    }

    [Token(Token = "0x6005DF2")]
    [Address(RVA = "0x1FCE070", Offset = "0x1FCCA70", VA = "0x181FCE070")]
    static AdvancedLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DF2 token=0x6005DF2 RVA=0x1FCE070");
    }
}
