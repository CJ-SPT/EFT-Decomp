// RECONSTRUCTED GAME SOURCE. Original declarations and native-backed camera resource methods.
// Evidence: evidence/renderstack-camera-resources-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003C8")]
internal struct CameraConstant
{
    [Token(Token = "0x40018D8")]
    public const string Name = "RsCameraCB";

    [Token(Token = "0x40018D9")]
    [FieldOffset(Offset = "0x0")]
    public Matrix4x4 View;

    [Token(Token = "0x40018DA")]
    [FieldOffset(Offset = "0x40")]
    public Matrix4x4 Projection;

    [Token(Token = "0x40018DB")]
    [FieldOffset(Offset = "0x80")]
    public Matrix4x4 ViewProjection;

    [Token(Token = "0x40018DC")]
    [FieldOffset(Offset = "0xC0")]
    public Matrix4x4 NonJitteredViewProjection;

    [Token(Token = "0x40018DD")]
    [FieldOffset(Offset = "0x100")]
    public Matrix4x4 PreviousNonJitteredViewProjection;

    [Token(Token = "0x40018DE")]
    [FieldOffset(Offset = "0x140")]
    public Vector4 Position;

    [Token(Token = "0x40018DF")]
    [FieldOffset(Offset = "0x150")]
    public Vector4 Params;

    [Token(Token = "0x40018E0")]
    [FieldOffset(Offset = "0x160")]
    public Vector4 InputSize;

    [Token(Token = "0x40018E1")]
    [FieldOffset(Offset = "0x170")]
    public Vector4 FrustumPlane0;

    [Token(Token = "0x40018E2")]
    [FieldOffset(Offset = "0x180")]
    public Vector4 FrustumPlane1;

    [Token(Token = "0x40018E3")]
    [FieldOffset(Offset = "0x190")]
    public Vector4 FrustumPlane2;

    [Token(Token = "0x40018E4")]
    [FieldOffset(Offset = "0x1A0")]
    public Vector4 FrustumPlane3;

    [Token(Token = "0x40018E5")]
    [FieldOffset(Offset = "0x1B0")]
    public Vector4 FrustumPlane4;

    [Token(Token = "0x40018E6")]
    [FieldOffset(Offset = "0x1C0")]
    public Vector4 FrustumPlane5;

    [Token(Token = "0x40018E7")]
    [FieldOffset(Offset = "0x1D0")]
    public Vector4 LodParams;

    [Token(Token = "0x6001975")]
    [Address(RVA = "0x4A82C80", Offset = "0x4A81680", VA = "0x184A82C80")]
    public static void CalculateFrustumPlanes(Camera camera, Plane[] planes)
    {
        // Reimplemented token=0x06001975 nativeRVA=0x4A82C80.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        Matrix4x4 matrix = camera.nonJitteredProjectionMatrix * camera.worldToCameraMatrix;
        GeometryUtility.CalculateFrustumPlanes(in matrix, planes.AsSpan());
    }

    [Token(Token = "0x6001976")]
    [Address(RVA = "0x4A82EE0", Offset = "0x4A818E0", VA = "0x184A82EE0")]
    public static CameraConstant Create(Camera camera, Vector2Int inputSize, Plane[] planes)
    {
        // Reimplemented token=0x06001976 nativeRVA=0x4A82EE0.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        Matrix4x4 view = camera.worldToCameraMatrix;
        Matrix4x4 projection = GL.GetGPUProjectionMatrix(camera.projectionMatrix, true);
        Matrix4x4 nonJittered = GL.GetGPUProjectionMatrix(camera.nonJitteredProjectionMatrix, true) * view;
        Vector3 position = camera.transform.position;
        CameraConstant result = default;
        result.View = view;
        result.Projection = projection;
        result.ViewProjection = projection * view;
        result.NonJitteredViewProjection = nonJittered;
        result.PreviousNonJitteredViewProjection = nonJittered;
        result.Position = new Vector4(position.x, position.y, position.z, MathF.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad));
        result.Params = new Vector4(
            camera.nearClipPlane,
            camera.farClipPlane,
            camera.orthographic ? 1f : 0f,
            camera.orthographic ? 0.5f / Mathf.Max(camera.orthographicSize, 0.0001f) : 0f
        );
        result.InputSize = Size(inputSize);
        result.FrustumPlane0 = Plane(planes[0]);
        result.FrustumPlane1 = Plane(planes[1]);
        result.FrustumPlane2 = Plane(planes[2]);
        result.FrustumPlane3 = Plane(planes[3]);
        result.FrustumPlane4 = Plane(planes[4]);
        result.FrustumPlane5 = Plane(planes[5]);
        result.LodParams = new Vector4(QualitySettings.lodBias, 0f, 0f, 0f);
        return result;
    }

    [Token(Token = "0x6001977")]
    [Address(RVA = "0x4A83A40", Offset = "0x4A82440", VA = "0x184A83A40")]
    private static Vector4 Size(Vector2Int size)
    {
        // Reimplemented token=0x06001977 nativeRVA=0x4A83A40.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        int width = Mathf.Max(size.x, 1);
        int height = Mathf.Max(size.y, 1);
        return new Vector4(width, height, 1f / width, 1f / height);
    }

    [Token(Token = "0x6001978")]
    [Address(RVA = "0x4A83AA0", Offset = "0x4A824A0", VA = "0x184A83AA0")]
    private static Vector4 Plane(Plane plane)
    {
        // Reimplemented token=0x06001978 nativeRVA=0x4A83AA0.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        return new Vector4(plane.normal.x, plane.normal.y, plane.normal.z, plane.distance);
    }
}
