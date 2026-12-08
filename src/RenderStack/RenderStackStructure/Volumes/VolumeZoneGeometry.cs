// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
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
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001075 token=0x6001075 RVA=0x4B56B50");
        }
    }

    [Token(Token = "0x600106F")]
    [Address(RVA = "0x4B55F50", Offset = "0x4B54950", VA = "0x184B55F50")]
    public static Error GetError(Matrix4x4 localToWorld, float blendDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600106F token=0x600106F RVA=0x4B55F50");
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001070 token=0x6001070 RVA=0x4B56230");
    }

    [Token(Token = "0x6001071")]
    [Address(RVA = "0x4B56830", Offset = "0x4B55230", VA = "0x184B56830")]
    public static string Message(Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001071 token=0x6001071 RVA=0x4B56830");
    }

    [Token(Token = "0x6001072")]
    [Address(RVA = "0x4B568B0", Offset = "0x4B552B0", VA = "0x184B568B0")]
    private static Error GetError(float4x4 localToWorld, float blendDistance, float determinant, float3 scale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001072 token=0x6001072 RVA=0x4B568B0");
    }

    [Token(Token = "0x6001073")]
    [Address(RVA = "0x4B56930", Offset = "0x4B55330", VA = "0x184B56930")]
    private static bool IsOrthogonal(float4x4 matrix, float3 scale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001073 token=0x6001073 RVA=0x4B56930");
    }

    [Token(Token = "0x6001074")]
    [Address(RVA = "0x4B56A90", Offset = "0x4B55490", VA = "0x184B56A90")]
    private static float3 GetScale(float4x4 matrix)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001074 token=0x6001074 RVA=0x4B56A90");
    }
}
