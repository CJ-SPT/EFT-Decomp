// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.CloudsStructure.CloudSystem;

[Token(Token = "0x2000355")]
public class CloudDataDefaultResources : ScriptableObject
{
    [Token(Token = "0x4001657")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private Texture2D _defaultCloudMap;

    [Token(Token = "0x4001658")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private ComputeShader _bakeCloudTextureCs;

    [Token(Token = "0x4001659")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private ComputeShader _bakeCloudShadowsCs;

    [Token(Token = "0x400165A")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Shader _cloudLayerPS;

    [Token(Token = "0x400165B")]
    [FieldOffset(Offset = "0x0")]
    private static CloudDataDefaultResources _instance;

    [Token(Token = "0x17000842")]
    public Texture2D DefaultCloudMap
    {
        [Token(Token = "0x600167F")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600167F nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._defaultCloudMap;
        }
    }

    [Token(Token = "0x17000843")]
    public ComputeShader BakeCloudTextureCs
    {
        [Token(Token = "0x6001680")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06001680 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bakeCloudTextureCs;
        }
    }

    [Token(Token = "0x17000844")]
    public ComputeShader BakeCloudShadowsCs
    {
        [Token(Token = "0x6001681")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06001681 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bakeCloudShadowsCs;
        }
    }

    [Token(Token = "0x17000845")]
    public Shader CloudLayerPS
    {
        [Token(Token = "0x6001682")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06001682 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cloudLayerPS;
        }
    }

    [Token(Token = "0x17000846")]
    public static CloudDataDefaultResources Instance
    {
        [Token(Token = "0x6001683")]
        [Address(RVA = "0x4A521B0", Offset = "0x4A50BB0", VA = "0x184A521B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001683 token=0x6001683 RVA=0x4A521B0"); }
    }

    [Token(Token = "0x6001684")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public CloudDataDefaultResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001684 token=0x6001684 RVA=0x9624C0");
    }
}
