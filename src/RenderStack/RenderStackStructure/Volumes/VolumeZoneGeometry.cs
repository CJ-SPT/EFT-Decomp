// Reviewed zone geometry reconstructed from matching native artifacts.
// See evidence/renderstack-zone-geometry-recovery.json for provenance and verification limits.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Mathematics;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Token(Token = "0x200025F")]
internal static class VolumeZoneGeometry
{
    [Token(Token = "0x2000260")]
    public enum Error : byte
    {
        [Token(Token = "0x4001017")]
        None,

        [Token(Token = "0x4001018")]
        DegenerateTransform,

        [Token(Token = "0x4001019")]
        ShearedTransform,
    }

    [Token(Token = "0x2000261")]
    public readonly struct Data
    {
        [Token(Token = "0x400101A")]
        [FieldOffset(Offset = "0x0")]
        public readonly float4x4 WorldToLocal;

        [Token(Token = "0x400101B")]
        [FieldOffset(Offset = "0x40")]
        public readonly float3 Min;

        [Token(Token = "0x400101C")]
        [FieldOffset(Offset = "0x4C")]
        public readonly float3 Max;

        [Token(Token = "0x400101D")]
        [FieldOffset(Offset = "0x58")]
        public readonly float3 Scale;

        [Token(Token = "0x400101E")]
        [FieldOffset(Offset = "0x64")]
        public readonly float WorldVolume;

        [Token(Token = "0x400101F")]
        [FieldOffset(Offset = "0x68")]
        public readonly float InvBlendDistanceSq;

        [Token(Token = "0x4001020")]
        [FieldOffset(Offset = "0x6C")]
        public readonly float4 BottomOpacity;

        [Token(Token = "0x4001021")]
        [FieldOffset(Offset = "0x7C")]
        public readonly float4 TopOpacity;

        [Token(Token = "0x4001022")]
        [FieldOffset(Offset = "0x8C")]
        public readonly byte AllOpaque;

        [Token(Token = "0x6001075")]
        [Address(RVA = "0x4B56B50", Offset = "0x4B55550", VA = "0x184B56B50")]
        public Data(
            float4x4 worldToLocal,
            float3 min,
            float3 max,
            float3 scale,
            float worldVolume,
            float invBlendDistanceSq,
            float4 bottomOpacity,
            float4 topOpacity
        )
        {
            // Reimplemented token=0x06001075 nativeRVA=0x4B56B50.
            // Evidence: evidence/renderstack-zone-geometry-native.json.
            WorldToLocal = worldToLocal;
            Min = min;
            Max = max;
            Scale = scale;
            WorldVolume = worldVolume;
            InvBlendDistanceSq = invBlendDistanceSq;
            BottomOpacity = bottomOpacity;
            TopOpacity = topOpacity;
            AllOpaque = math.all(bottomOpacity == 1f) && math.all(topOpacity == 1f) ? (byte)1 : (byte)0;
        }
    }

    [Token(Token = "0x600106F")]
    [Address(RVA = "0x4B55F50", Offset = "0x4B54950", VA = "0x184B55F50")]
    public static Error GetError(Matrix4x4 localToWorld, float blendDistance)
    {
        // Reimplemented token=0x0600106F nativeRVA=0x4B55F50.
        // Evidence: evidence/renderstack-zone-geometry-native.json.
        float4x4 matrix = localToWorld;
        float determinant = math.determinant(matrix);
        float3 scale = GetScale(matrix);
        return GetError(matrix, blendDistance, determinant, scale);
    }

    [Token(Token = "0x6001070")]
    [Address(RVA = "0x4B56230", Offset = "0x4B54C30", VA = "0x184B56230")]
    public static bool TryCreate(
        float4x4 localToWorld,
        float4x4 worldToLocal,
        float blendDistance,
        float4 bottomOpacity,
        float4 topOpacity,
        out Data data,
        out Error error
    )
    {
        // Reimplemented token=0x06001070 nativeRVA=0x4B56230.
        // Evidence: evidence/renderstack-zone-geometry-native.json.
        data = default;
        float determinant = math.determinant(localToWorld);
        float3 scale = GetScale(localToWorld);
        Error validation = GetError(localToWorld, blendDistance, determinant, scale);
        if (validation != Error.None)
        {
            error = validation;
            return false;
        }
        float3 extents = (math.abs(localToWorld.c0.xyz) + math.abs(localToWorld.c1.xyz) + math.abs(localToWorld.c2.xyz)) * 0.5f;
        float3 min = localToWorld.c3.xyz - extents - blendDistance;
        float3 max = localToWorld.c3.xyz + extents + blendDistance;
        float invBlendDistanceSq = blendDistance > 0f ? 1f / (blendDistance * blendDistance) : 0f;
        data = new Data(worldToLocal, min, max, scale, math.abs(determinant), invBlendDistanceSq, bottomOpacity, topOpacity);
        error = Error.None;
        return true;
    }

    [Token(Token = "0x6001071")]
    [Address(RVA = "0x4B56830", Offset = "0x4B55230", VA = "0x184B56830")]
    public static string Message(Error error)
    {
        // Reimplemented token=0x06001071 nativeRVA=0x4B56830.
        // Evidence: evidence/renderstack-zone-geometry-native.json.
        return error switch
        {
            Error.DegenerateTransform => "a degenerate transform",
            Error.ShearedTransform => "a sheared transform",
            _ => "invalid data",
        };
    }

    [Token(Token = "0x6001072")]
    [Address(RVA = "0x4B568B0", Offset = "0x4B552B0", VA = "0x184B568B0")]
    private static Error GetError(float4x4 localToWorld, float blendDistance, float determinant, float3 scale)
    {
        // Reimplemented token=0x06001072 nativeRVA=0x4B568B0.
        // Evidence: evidence/renderstack-zone-geometry-native.json.
        if (determinant == 0f)
        {
            return Error.DegenerateTransform;
        }
        if (blendDistance > 0f && !IsOrthogonal(localToWorld, scale))
        {
            return Error.ShearedTransform;
        }
        return Error.None;
    }

    [Token(Token = "0x6001073")]
    [Address(RVA = "0x4B56930", Offset = "0x4B55330", VA = "0x184B56930")]
    private static bool IsOrthogonal(float4x4 matrix, float3 scale)
    {
        // Reimplemented token=0x06001073 nativeRVA=0x4B56930.
        // Evidence: evidence/renderstack-zone-geometry-native.json.
        float3 x = matrix.c0.xyz / scale.x;
        float3 y = matrix.c1.xyz / scale.y;
        float3 z = matrix.c2.xyz / scale.z;
        return math.abs(math.dot(x, y)) <= 0.001f && math.abs(math.dot(x, z)) <= 0.001f && math.abs(math.dot(y, z)) <= 0.001f;
    }

    [Token(Token = "0x6001074")]
    [Address(RVA = "0x4B56A90", Offset = "0x4B55490", VA = "0x184B56A90")]
    private static float3 GetScale(float4x4 matrix)
    {
        // Reimplemented token=0x06001074 nativeRVA=0x4B56A90.
        // Evidence: evidence/renderstack-zone-geometry-native.json.
        return new float3(math.length(matrix.c0.xyz), math.length(matrix.c1.xyz), math.length(matrix.c2.xyz));
    }
}
