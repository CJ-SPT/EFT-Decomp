// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.DecalsStructure;

[Token(Token = "0x2000326")]
internal sealed class DecalData
{
    [Token(Token = "0x2000327")]
    private enum ShaderType
    {
        [Token(Token = "0x4001518")]
        Unsupported,

        [Token(Token = "0x4001519")]
        Diffuse,

        [Token(Token = "0x400151A")]
        Ultra,

        [Token(Token = "0x400151B")]
        Caustic,
    }

    [Token(Token = "0x2000328")]
    public struct InstanceData
    {
        [Token(Token = "0x400151C")]
        [FieldOffset(Offset = "0x0")]
        public Matrix4x4 LocalToWorld;

        [Token(Token = "0x400151D")]
        [FieldOffset(Offset = "0x40")]
        public Matrix4x4 WorldToLocal;

        [Token(Token = "0x400151E")]
        [FieldOffset(Offset = "0x80")]
        public Vector4 UvStartEnd;

        [Token(Token = "0x400151F")]
        [FieldOffset(Offset = "0x90")]
        public Vector4 NormalEdgeClipFade;

        [Token(Token = "0x4001520")]
        [FieldOffset(Offset = "0xA0")]
        public Vector4 ColorTint;

        [Token(Token = "0x4001521")]
        [FieldOffset(Offset = "0xB0")]
        public uint MaterialIndex;

        [Token(Token = "0x4001522")]
        [FieldOffset(Offset = "0xB4")]
        public float StaticVisibility;

        [Token(Token = "0x4001523")]
        [FieldOffset(Offset = "0xB8")]
        public float TintAlpha;

        [Token(Token = "0x4001524")]
        [FieldOffset(Offset = "0xBC")]
        public float Padding;
    }

    [Token(Token = "0x2000329")]
    public struct MaterialData : IEquatable<MaterialData>
    {
        [Token(Token = "0x4001525")]
        [FieldOffset(Offset = "0x0")]
        public Vector4 MainScaleOffset;

        [Token(Token = "0x4001526")]
        [FieldOffset(Offset = "0x10")]
        public Vector4 BumpScaleOffset;

        [Token(Token = "0x4001527")]
        [FieldOffset(Offset = "0x20")]
        public Vector4 AlphaTexture;

        [Token(Token = "0x4001528")]
        [FieldOffset(Offset = "0x30")]
        public Vector4 Temperature;

        [Token(Token = "0x4001529")]
        [FieldOffset(Offset = "0x40")]
        public Vector4 Specular;

        [Token(Token = "0x400152A")]
        [FieldOffset(Offset = "0x50")]
        public Vector4 Surface;

        [Token(Token = "0x400152B")]
        [FieldOffset(Offset = "0x60")]
        public Vector4 Emission;

        [Token(Token = "0x400152C")]
        [FieldOffset(Offset = "0x70")]
        public Vector4 Caustic;

        [Token(Token = "0x400152D")]
        [FieldOffset(Offset = "0x80")]
        public Vector4 CausticSplit;

        [Token(Token = "0x400152E")]
        [FieldOffset(Offset = "0x90")]
        public Vector4 Caustic1St;

        [Token(Token = "0x400152F")]
        [FieldOffset(Offset = "0xA0")]
        public Vector4 Caustic2St;

        [Token(Token = "0x4001530")]
        [FieldOffset(Offset = "0xB0")]
        public Vector4 Caustic3St;

        [Token(Token = "0x4001531")]
        [FieldOffset(Offset = "0xC0")]
        public Vector4 Caustic12Speed;

        [Token(Token = "0x4001532")]
        [FieldOffset(Offset = "0xD0")]
        public Vector4 Caustic3Speed;

        [Token(Token = "0x6001520")]
        [Address(RVA = "0x4A37930", Offset = "0x4A36330", VA = "0x184A37930", Slot = "4")]
        public bool Equals(MaterialData other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001520 token=0x6001520 RVA=0x4A37930");
        }

        [Token(Token = "0x6001521")]
        [Address(RVA = "0x4A37A50", Offset = "0x4A36450", VA = "0x184A37A50", Slot = "0")]
        public override bool Equals(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001521 token=0x6001521 RVA=0x4A37A50");
        }

        [Token(Token = "0x6001522")]
        [Address(RVA = "0x4A37B80", Offset = "0x4A36580", VA = "0x184A37B80", Slot = "2")]
        public override int GetHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001522 token=0x6001522 RVA=0x4A37B80");
        }
    }

    [Token(Token = "0x400150F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly ShaderTagId TypeTag;

    [Token(Token = "0x4001510")]
    [FieldOffset(Offset = "0x10")]
    public readonly Material Material;

    [Token(Token = "0x4001511")]
    [FieldOffset(Offset = "0x18")]
    public readonly DecalRenderState RenderState;

    [Token(Token = "0x4001512")]
    [FieldOffset(Offset = "0x38")]
    public readonly int Queue;

    [Token(Token = "0x4001513")]
    [FieldOffset(Offset = "0x40")]
    public readonly Texture2D MainTexture;

    [Token(Token = "0x4001514")]
    [FieldOffset(Offset = "0x48")]
    public readonly Texture2D BumpTexture;

    [Token(Token = "0x4001515")]
    [FieldOffset(Offset = "0x50")]
    public readonly InstanceData Instance;

    [Token(Token = "0x4001516")]
    [FieldOffset(Offset = "0x110")]
    public readonly MaterialData Parameters;

    [Token(Token = "0x6001514")]
    [Address(RVA = "0x4A35750", Offset = "0x4A34150", VA = "0x184A35750")]
    private DecalData(
        StaticDeferredDecal.Access access,
        ShaderType type,
        DecalRenderState state,
        Texture2D main,
        Texture2D bump,
        MaterialData parameters
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001514 token=0x6001514 RVA=0x4A35750");
    }

    [Token(Token = "0x6001515")]
    [Address(RVA = "0x4A35E30", Offset = "0x4A34830", VA = "0x184A35E30")]
    private static ShaderType GetShaderType(Shader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001515 token=0x6001515 RVA=0x4A35E30");
    }

    [Token(Token = "0x6001516")]
    [Address(RVA = "0x4A36060", Offset = "0x4A34A60", VA = "0x184A36060")]
    public static bool TryGetTextures(Material material, out Texture2D main, out Texture2D bump)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001516 token=0x6001516 RVA=0x4A36060");
    }

    [Token(Token = "0x6001517")]
    [Address(RVA = "0x4A361A0", Offset = "0x4A34BA0", VA = "0x184A361A0")]
    private static bool TryGetTextures(Material material, ShaderType type, out Texture2D main, out Texture2D bump)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001517 token=0x6001517 RVA=0x4A361A0");
    }

    [Token(Token = "0x6001518")]
    [Address(RVA = "0x4A36550", Offset = "0x4A34F50", VA = "0x184A36550")]
    public static bool TryCreate(StaticDeferredDecal.Access access, out DecalData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001518 token=0x6001518 RVA=0x4A36550");
    }

    [Token(Token = "0x6001519")]
    [Address(RVA = "0x4A36FB0", Offset = "0x4A359B0", VA = "0x184A36FB0")]
    private static void ReadCaustic(Material material, ref MaterialData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001519 token=0x6001519 RVA=0x4A36FB0");
    }

    [Token(Token = "0x600151A")]
    [Address(RVA = "0x4A37300", Offset = "0x4A35D00", VA = "0x184A37300")]
    private static bool CannotCopy(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600151A token=0x600151A RVA=0x4A37300");
    }

    [Token(Token = "0x600151B")]
    [Address(RVA = "0x4A373B0", Offset = "0x4A35DB0", VA = "0x184A373B0")]
    private static bool Fail(Material material, string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600151B token=0x600151B RVA=0x4A373B0");
    }

    [Token(Token = "0x600151C")]
    [Address(RVA = "0x4A375C0", Offset = "0x4A35FC0", VA = "0x184A375C0")]
    private static Vector4 GetScaleOffset(Material material, string property)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600151C token=0x600151C RVA=0x4A375C0");
    }

    [Token(Token = "0x600151D")]
    [Address(RVA = "0x4A37660", Offset = "0x4A36060", VA = "0x184A37660")]
    private static Vector4 GetUvStartEnd(Texture2D texture, StaticDeferredDecal.Access access)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600151D token=0x600151D RVA=0x4A37660");
    }

    [Token(Token = "0x600151E")]
    [Address(RVA = "0x4A37850", Offset = "0x4A36250", VA = "0x184A37850")]
    private static Vector4 GetNormalEdgeClipFade(StaticDeferredDecal.Access access)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600151E token=0x600151E RVA=0x4A37850");
    }

    [Token(Token = "0x600151F")]
    [Address(RVA = "0x4A378D0", Offset = "0x4A362D0", VA = "0x184A378D0")]
    static DecalData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600151F token=0x600151F RVA=0x4A378D0");
    }
}
