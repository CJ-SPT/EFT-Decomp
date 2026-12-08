// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.PrecipitationOcclusionStructure;

[Token(Token = "0x2000182")]
[ExecuteAlways]
[DisallowMultipleComponent]
public class PrecipitationObstacleGroup : MonoBehaviour
{
    [Token(Token = "0x4000BB8")]
    private const string MeshName = "Precipitation Occlusion Mesh";

    [Token(Token = "0x4000BB9")]
    private const string ColliderName = "Precipitation Occlusion Collider";

    [Token(Token = "0x4000BBA")]
    private const string ColliderLayer = "Ignore Raycast";

    [Token(Token = "0x4000BBB")]
    [FieldOffset(Offset = "0x20")]
    private PrecipitationObstacle[] _obstacles;

    [Token(Token = "0x4000BBC")]
    [FieldOffset(Offset = "0x28")]
    private Mesh _mesh;

    [Token(Token = "0x4000BBD")]
    [FieldOffset(Offset = "0x30")]
    private MeshCollider _collider;

    [Token(Token = "0x17000458")]
    public Mesh Mesh
    {
        [Token(Token = "0x6000A84")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000A84 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._mesh;
        }
    }

    [Token(Token = "0x17000459")]
    public MeshCollider Collider
    {
        [Token(Token = "0x6000A85")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000A85 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._collider;
        }
    }

    [Token(Token = "0x1700045A")]
    public PrecipitationObstacle[] Obstacles
    {
        [Token(Token = "0x6000A86")]
        [Address(RVA = "0x4B01290", Offset = "0x4AFFC90", VA = "0x184B01290")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A86 token=0x6000A86 RVA=0x4B01290"); }
    }

    [Token(Token = "0x6000A87")]
    [Address(RVA = "0x4B01460", Offset = "0x4AFFE60", VA = "0x184B01460")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A87 token=0x6000A87 RVA=0x4B01460");
    }

    [Token(Token = "0x6000A88")]
    [Address(RVA = "0x4B01470", Offset = "0x4AFFE70", VA = "0x184B01470")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A88 token=0x6000A88 RVA=0x4B01470");
    }

    [Token(Token = "0x6000A89")]
    [Address(RVA = "0x4B01730", Offset = "0x4B00130", VA = "0x184B01730")]
    public void Release()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A89 token=0x6000A89 RVA=0x4B01730");
    }

    [Token(Token = "0x6000A8A")]
    [Address(RVA = "0x4B01930", Offset = "0x4B00330", VA = "0x184B01930")]
    private bool IsEnabledInGroup(PrecipitationObstacle obstacle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A8A token=0x6000A8A RVA=0x4B01930");
    }

    [Token(Token = "0x6000A8B")]
    [Address(RVA = "0x4B01B90", Offset = "0x4B00590", VA = "0x184B01B90")]
    private static Mesh CreateMesh(PrecipitationObstacle[] obstacles)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A8B token=0x6000A8B RVA=0x4B01B90");
    }

    [Token(Token = "0x6000A8C")]
    [Address(RVA = "0x4B021A0", Offset = "0x4B00BA0", VA = "0x184B021A0")]
    private MeshCollider CreateCollider(Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A8C token=0x6000A8C RVA=0x4B021A0");
    }

    [Token(Token = "0x6000A8D")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PrecipitationObstacleGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A8D token=0x6000A8D RVA=0x6C3700");
    }
}
