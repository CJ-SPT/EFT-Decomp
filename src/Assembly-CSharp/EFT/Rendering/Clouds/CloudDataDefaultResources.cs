// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Rendering.Clouds;

[Token(Token = "0x2002244")]
public class CloudDataDefaultResources : ScriptableObject
{
    [Token(Token = "0x400C553")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private Texture2D _defaultCloudMap;

    [Token(Token = "0x400C554")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private ComputeShader _bakeCloudTextureCs;

    [Token(Token = "0x400C555")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private ComputeShader _bakeCloudShadowsCs;

    [Token(Token = "0x400C556")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Shader _cloudLayerPS;

    [Token(Token = "0x400C557")]
    [FieldOffset(Offset = "0x0")]
    private static CloudDataDefaultResources _instance;

    [Token(Token = "0x17001FA6")]
    public Texture2D DefaultCloudMap
    {
        [Token(Token = "0x600DC91")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600DC91 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._defaultCloudMap;
        }
    }

    [Token(Token = "0x17001FA7")]
    public ComputeShader BakeCloudTextureCs
    {
        [Token(Token = "0x600DC92")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600DC92 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._bakeCloudTextureCs;
        }
    }

    [Token(Token = "0x17001FA8")]
    public ComputeShader BakeCloudShadowsCs
    {
        [Token(Token = "0x600DC93")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600DC93 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._bakeCloudShadowsCs;
        }
    }

    [Token(Token = "0x17001FA9")]
    public Shader CloudLayerPS
    {
        [Token(Token = "0x600DC94")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600DC94 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cloudLayerPS;
        }
    }

    [Token(Token = "0x17001FAA")]
    public static CloudDataDefaultResources Instance
    {
        [Token(Token = "0x600DC95")]
        [Address(RVA = "0xC02720", Offset = "0xC01120", VA = "0x180C02720")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC95 token=0x600DC95 RVA=0xC02720"); }
    }

    [Token(Token = "0x600DC96")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public CloudDataDefaultResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC96 token=0x600DC96 RVA=0x9624C0");
    }
}
