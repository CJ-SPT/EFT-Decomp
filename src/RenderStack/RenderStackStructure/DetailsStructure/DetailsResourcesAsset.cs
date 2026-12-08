// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x2000307")]
[CreateAssetMenu(menuName = "RenderStack/Details/Resources")]
public sealed class DetailsResourcesAsset : ScriptableObject
{
    [Token(Token = "0x4001455")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private Texture2D _healthyDryNoiseTexture;

    [Token(Token = "0x4001456")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private ComputeShader _cullingCompute;

    [Token(Token = "0x4001457")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private ComputeShader _gpuCopyCompute;

    [Token(Token = "0x4001458")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private ComputeShader _unpackCompute;

    [Token(Token = "0x4001459")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Shader _motionCompositeShader;

    [Token(Token = "0x170007D7")]
    public Texture2D HealthyDryNoiseTexture
    {
        [Token(Token = "0x6001495")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06001495 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._healthyDryNoiseTexture;
        }
    }

    [Token(Token = "0x170007D8")]
    public ComputeShader CullingCompute
    {
        [Token(Token = "0x6001496")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06001496 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cullingCompute;
        }
    }

    [Token(Token = "0x170007D9")]
    public ComputeShader GpuCopyCompute
    {
        [Token(Token = "0x6001497")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06001497 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._gpuCopyCompute;
        }
    }

    [Token(Token = "0x170007DA")]
    public ComputeShader UnpackCompute
    {
        [Token(Token = "0x6001498")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06001498 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._unpackCompute;
        }
    }

    [Token(Token = "0x170007DB")]
    public Shader MotionCompositeShader
    {
        [Token(Token = "0x6001499")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06001499 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._motionCompositeShader;
        }
    }

    [Token(Token = "0x600149A")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public DetailsResourcesAsset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600149A token=0x600149A RVA=0x9624C0");
    }
}
