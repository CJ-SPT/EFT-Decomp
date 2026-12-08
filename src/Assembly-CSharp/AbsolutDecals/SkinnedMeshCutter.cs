// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace AbsolutDecals;

[Token(Token = "0x2000F71")]
public class SkinnedMeshCutter
{
    [Token(Token = "0x6006873")]
    [Address(RVA = "0x20FCF70", Offset = "0x20FB970", VA = "0x1820FCF70")]
    public static TemporaryMesh GetDecalMesh(
        DecalProjector projector,
        List<SkinnedMeshRenderer> skinnedRenderers,
        List<BoneWeight[]> skinnedMeshBoneWeights,
        List<Transform> skinnedTransforms,
        Transform relativeTransrorm,
        List<Mesh> skinnedMeshes,
        Vector2[] decalUv,
        float offset
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006873 token=0x6006873 RVA=0x20FCF70");
    }

    [Token(Token = "0x6006874")]
    [Address(RVA = "0x20FEE60", Offset = "0x20FD860", VA = "0x1820FEE60")]
    private static TemporaryMesh GetProjectorIntersectionMesh(
        Transform intersectedObjectTransform,
        Ray[] projectorPlanesRaysLocal,
        TemporaryMesh mesh,
        Segment[] projectorEdgesSegmentsLocal,
        DecalProjector projector,
        Vector2[] decalUv,
        SkinnedMeshRenderer skinnedMesh,
        BoneWeight[] skinnedMeshBoneWeight,
        Transform relativeTransform,
        Vector3 projectorMax,
        Vector3 projectorMin,
        float offset
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006874 token=0x6006874 RVA=0x20FEE60");
    }

    [Token(Token = "0x6006875")]
    [Address(RVA = "0x2100E60", Offset = "0x20FF860", VA = "0x182100E60")]
    private static TemporaryMesh CheckIfAllVertsInsideProjector(
        Vector3[] triangleProjectorSpace,
        Vector3[] triangleWorldSpace,
        int[] triangleIndices,
        Vector3[] normals,
        Vector2[] decalUv,
        DecalProjector projector,
        Vector3 projectionDirectionVector,
        float offset,
        BoneWeight[] skinnedMeshBoneWeight,
        Transform relativeTransform
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006875 token=0x6006875 RVA=0x2100E60");
    }

    [Token(Token = "0x6006876")]
    [Address(RVA = "0x2101660", Offset = "0x2100060", VA = "0x182101660")]
    private static TemporaryMesh CropTriangle(
        Vector3[] triangleProjectorSpace,
        Vector3[] triangleWorldSpace,
        Ray[] projectorPlanesRays,
        Segment[] projectorEdgesSegmentsLocal,
        DecalProjector projector,
        Vector3 projectionDirectionVector,
        Vector2[] decalUv,
        float offset,
        int[] triangleIndices,
        SkinnedMeshRenderer skinnedMeshRenderer,
        BoneWeight[] skinnedMeshBoneWeight,
        Transform relativeTransform
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006876 token=0x6006876 RVA=0x2101660");
    }

    [Token(Token = "0x6006877")]
    [Address(RVA = "0x2102880", Offset = "0x2101280", VA = "0x182102880")]
    private static bool CheckTriangleSAT(Vector3[] currentTriangleProjectorSpace, Vector3[] triangleEdges)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006877 token=0x6006877 RVA=0x2102880");
    }

    [Token(Token = "0x6006878")]
    [Address(RVA = "0x20FADE0", Offset = "0x20F97E0", VA = "0x1820FADE0")]
    private static bool CheckFarPointsInObjectSpace(Vector3 v1, Vector3 v2, Vector3 v3, Vector3 min, Vector3 max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006878 token=0x6006878 RVA=0x20FADE0");
    }

    [Token(Token = "0x6006879")]
    [Address(RVA = "0x20FAEA0", Offset = "0x20F98A0", VA = "0x1820FAEA0")]
    private static bool CheckFarPointsInProjectorSpace(Vector3 v1, Vector3 v2, Vector3 v3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006879 token=0x6006879 RVA=0x20FAEA0");
    }

    [Token(Token = "0x600687A")]
    [Address(RVA = "0x20FCB50", Offset = "0x20FB550", VA = "0x1820FCB50")]
    private static void PrecalculateBarycentricValues(
        Vector3[] triangleProjSpace,
        out float dot00,
        out float dot01,
        out float dot11,
        out Vector3 v0,
        out Vector3 v1,
        out float invDenom
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600687A token=0x600687A RVA=0x20FCB50");
    }

    [Token(Token = "0x600687B")]
    [Address(RVA = "0x2102E00", Offset = "0x2101800", VA = "0x182102E00")]
    private static void BarycentricCheck(
        Vector3 point,
        Vector3[] triangleProjSpace,
        Transform proj,
        float dot00,
        float dot01,
        float dot11,
        Vector3 v0,
        Vector3 v1,
        float invDenom,
        List<Vector3> vertices,
        List<Vector3> projectorSpaceVerts,
        SkinnedMeshRenderer skm,
        int[] triangleIndices,
        List<BoneWeight> boneWeights,
        BoneWeight[] skinnedMeshBoneWeight,
        bool addToVerts
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600687B token=0x600687B RVA=0x2102E00");
    }

    [Token(Token = "0x600687C")]
    [Address(RVA = "0x2103280", Offset = "0x2101C80", VA = "0x182103280")]
    private static BoneWeight GetPointBoneWeight(int[] triangleIndices, BoneWeight[] skinnedMeshBoneWeight, float u, float w, float v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600687C token=0x600687C RVA=0x2103280");
    }

    [Token(Token = "0x600687D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SkinnedMeshCutter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600687D token=0x600687D RVA=0x6C2000");
    }
}
