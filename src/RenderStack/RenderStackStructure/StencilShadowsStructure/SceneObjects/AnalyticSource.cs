// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.StencilShadowsStructure.Other;
using UnityEngine;

namespace RenderStackStructure.StencilShadowsStructure.SceneObjects;

[Token(Token = "0x200014E")]
public class AnalyticSource : RenderStackObject<AnalyticSource, IStencilShadows>
{
    [Token(Token = "0x4000A41")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _cubeScale;

    [Token(Token = "0x4000A42")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _cubeShift;

    [Token(Token = "0x4000A43")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _doorSize;

    [Token(Token = "0x4000A44")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _fadeOut;

    [Token(Token = "0x4000A45")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _fadeNormals;

    [Token(Token = "0x4000A46")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _lightIntensity;

    [Token(Token = "0x4000A47")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _lightIntensityMultiplicator;

    [Token(Token = "0x4000A48")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _addAmbient;

    [Token(Token = "0x4000A49")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _cubeLightMinZ;

    [Token(Token = "0x4000A4A")]
    [FieldOffset(Offset = "0x20")]
    public float LightIntensity;

    [Token(Token = "0x4000A4B")]
    [FieldOffset(Offset = "0x24")]
    [Range(0f, 8f)]
    public float LightIntensityMultiplicator;

    [Token(Token = "0x4000A4C")]
    [FieldOffset(Offset = "0x28")]
    public float FadeNormals;

    [Token(Token = "0x4000A4D")]
    [FieldOffset(Offset = "0x2C")]
    public float AddAmbient;

    [Token(Token = "0x4000A4E")]
    [FieldOffset(Offset = "0x30")]
    public Vector2 DoorSize;

    [Token(Token = "0x4000A4F")]
    [FieldOffset(Offset = "0x38")]
    public Vector3 CubeScale;

    [Token(Token = "0x4000A50")]
    [FieldOffset(Offset = "0x44")]
    public Vector3 CubeShift;

    [Token(Token = "0x4000A51")]
    [FieldOffset(Offset = "0x50")]
    public Vector3 FadeOut;

    [Token(Token = "0x4000A52")]
    [FieldOffset(Offset = "0x60")]
    public Transform CubeControlHelper;

    [Token(Token = "0x4000A53")]
    [FieldOffset(Offset = "0x68")]
    public CullingSettings Culling;

    [Token(Token = "0x4000A54")]
    [FieldOffset(Offset = "0x70")]
    public StencilShadow LinkedStencilShadow;

    [Token(Token = "0x4000A55")]
    [FieldOffset(Offset = "0x78")]
    [HideInInspector]
    public Bounds Bounds;

    [Token(Token = "0x4000A56")]
    [FieldOffset(Offset = "0x90")]
    public MaterialPropertyBlock MaterialPropertyBlock;

    [Token(Token = "0x4000A57")]
    [FieldOffset(Offset = "0x98")]
    [HideInInspector]
    public Matrix4x4 LocalToWorldMatrix;

    [Token(Token = "0x4000A58")]
    [FieldOffset(Offset = "0xD8")]
    [HideInInspector]
    public int ShaderPath;

    [Token(Token = "0x4000A59")]
    [FieldOffset(Offset = "0xDC")]
    public int DesiredDrawPriority;

    [Token(Token = "0x4000A5A")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    [HideInInspector]
    private int _drawPriority;

    [NonSerialized]
    [Token(Token = "0x4000A5B")]
    [FieldOffset(Offset = "0xE4")]
    public bool IsAutocullVisible;

    [Token(Token = "0x4000A5C")]
    [FieldOffset(Offset = "0x24")]
    public static bool EnableAutoculling;

    [Token(Token = "0x170003C5")]
    public int ActualDrawPriority
    {
        [Token(Token = "0x6000901")]
        [Address(RVA = "0x729AB0", Offset = "0x7284B0", VA = "0x180729AB0")]
        get
        {
            // Reimplemented token=0x06000901 nativeRVA=0x729AB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._drawPriority;
        }
    }

    [Token(Token = "0x6000902")]
    [Address(RVA = "0x4AE99A0", Offset = "0x4AE83A0", VA = "0x184AE99A0", Slot = "4")]
    public override void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000902 token=0x6000902 RVA=0x4AE99A0");
    }

    [Token(Token = "0x6000903")]
    [Address(RVA = "0x4AE9AD0", Offset = "0x4AE84D0", VA = "0x184AE9AD0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000903 token=0x6000903 RVA=0x4AE9AD0");
    }

    [Token(Token = "0x6000904")]
    [Address(RVA = "0x4AE9C70", Offset = "0x4AE8670", VA = "0x184AE9C70")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000904 token=0x6000904 RVA=0x4AE9C70");
    }

    [Token(Token = "0x6000905")]
    [Address(RVA = "0x4AE9F30", Offset = "0x4AE8930", VA = "0x184AE9F30")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000905 token=0x6000905 RVA=0x4AE9F30");
    }

    [Token(Token = "0x6000906")]
    [Address(RVA = "0x4AEA060", Offset = "0x4AE8A60", VA = "0x184AEA060")]
    internal void Prepare()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000906 token=0x6000906 RVA=0x4AEA060");
    }

    [Token(Token = "0x6000907")]
    [Address(RVA = "0x4AEACC0", Offset = "0x4AE96C0", VA = "0x184AEACC0")]
    public AnalyticSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000907 token=0x6000907 RVA=0x4AEACC0");
    }

    [Token(Token = "0x6000908")]
    [Address(RVA = "0x4AEADA0", Offset = "0x4AE97A0", VA = "0x184AEADA0")]
    static AnalyticSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000908 token=0x6000908 RVA=0x4AEADA0");
    }
}
