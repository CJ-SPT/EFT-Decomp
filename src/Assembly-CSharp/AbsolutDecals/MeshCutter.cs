// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace AbsolutDecals;

[Token(Token = "0x2000F6F")]
public static class MeshCutter
{
    [Token(Token = "0x6006868")]
    [Address(RVA = "0x20F6CB0", Offset = "0x20F56B0", VA = "0x1820F6CB0")]
    public static TemporaryMesh GetDecalMesh(
        DecalProjector projector,
        bool inProjectorSpace,
        TemporaryMesh terrainMesh,
        List<Renderer> renderers,
        List<Transform> transforms,
        List<Mesh> meshes,
        List<TemporaryMesh> tmpMeshes,
        float offset,
        Vector2[] decalUv,
        bool includeTerrain
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006868 token=0x6006868 RVA=0x20F6CB0");
    }

    [Token(Token = "0x6006869")]
    [Address(RVA = "0x20F9100", Offset = "0x20F7B00", VA = "0x1820F9100")]
    private static Vector3[] GetProjectorIntersectionWithTerrain(Ray[] projectorEdgesWorld, float[] magnitudes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006869 token=0x6006869 RVA=0x20F9100");
    }

    [Token(Token = "0x600686A")]
    [Address(RVA = "0x20F93F0", Offset = "0x20F7DF0", VA = "0x1820F93F0")]
    private static TemporaryMesh GetProjectorIntersectionMesh(
        Transform intersectedObjectTransform,
        Ray[] projectorPlanesRaysLocal,
        TemporaryMesh mesh,
        Segment[] projectorEdgesSegmentsLocal,
        DecalProjector projector,
        Vector2[] decalUv,
        bool isInProjectorSpace,
        Vector3 projectorMax,
        Vector3 projectorMin,
        float offset
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600686A token=0x600686A RVA=0x20F93F0");
    }

    [Token(Token = "0x600686B")]
    [Address(RVA = "0x20FADE0", Offset = "0x20F97E0", VA = "0x1820FADE0")]
    private static bool CheckFarPointsInObjectSpace(Vector3 v1, Vector3 v2, Vector3 v3, Vector3 min, Vector3 max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600686B token=0x600686B RVA=0x20FADE0");
    }

    [Token(Token = "0x600686C")]
    [Address(RVA = "0x20FAEA0", Offset = "0x20F98A0", VA = "0x1820FAEA0")]
    private static bool CheckFarPointsInProjectorSpace(Vector3 v1, Vector3 v2, Vector3 v3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600686C token=0x600686C RVA=0x20FAEA0");
    }

    [Token(Token = "0x600686D")]
    [Address(RVA = "0x20FAF50", Offset = "0x20F9950", VA = "0x1820FAF50")]
    private static TemporaryMesh CheckIfAllVertsInsideProjector(
        Vector3[] triangleProjectorSpace,
        Vector3[] triangleWorldSpace,
        int[] triangleIndices,
        Vector3[] normals,
        Vector2[] decalUv,
        DecalProjector projector,
        Vector3 projectionDirectionVector,
        bool isInProjectorSpace,
        float offset
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600686D token=0x600686D RVA=0x20FAF50");
    }

    [Token(Token = "0x600686E")]
    [Address(RVA = "0x20FB5A0", Offset = "0x20F9FA0", VA = "0x1820FB5A0")]
    private static TemporaryMesh CropTriangle(
        Vector3[] triangleProjectorSpace,
        Vector3[] triangleWorldSpace,
        Ray[] projectorPlanesRays,
        Segment[] projectorEdgesSegmentsLocal,
        DecalProjector projector,
        Vector3 projectionDirectionVector,
        Vector2[] decalUv,
        bool isInProjectorSpace,
        float offset
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600686E token=0x600686E RVA=0x20FB5A0");
    }

    [Token(Token = "0x600686F")]
    [Address(RVA = "0x20FC5D0", Offset = "0x20FAFD0", VA = "0x1820FC5D0")]
    private static bool CheckTriangleSAT(Vector3[] currentTriangleProjectorSpace, Vector3[] triangleEdges)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600686F token=0x600686F RVA=0x20FC5D0");
    }

    [Token(Token = "0x6006870")]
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006870 token=0x6006870 RVA=0x20FCB50");
    }

    [Token(Token = "0x6006871")]
    [Address(RVA = "0x20FCCC0", Offset = "0x20FB6C0", VA = "0x1820FCCC0")]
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
        List<Vector3> projectorSpaceVerts
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006871 token=0x6006871 RVA=0x20FCCC0");
    }
}
