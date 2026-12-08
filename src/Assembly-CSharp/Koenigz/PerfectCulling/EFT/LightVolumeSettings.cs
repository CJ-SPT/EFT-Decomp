// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT;

[Token(Token = "0x20012D9")]
[RequireComponent(typeof(PerfectCullingLightGroupPreProcess))]
public sealed class LightVolumeSettings : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x20012DA")]
    public sealed class LightSettings
    {
        [Token(Token = "0x4007232")]
        [FieldOffset(Offset = "0x10")]
        public CullingObject LightObject;

        [Token(Token = "0x4007233")]
        [FieldOffset(Offset = "0x18")]
        public Vector3 Offset;

        [Token(Token = "0x4007234")]
        [FieldOffset(Offset = "0x24")]
        public Quaternion Rotation;

        [Token(Token = "0x4007235")]
        [FieldOffset(Offset = "0x34")]
        public LightMeshQuality MeshQuality;

        [Token(Token = "0x4007236")]
        [FieldOffset(Offset = "0x38")]
        public float RangeModifier;

        [Token(Token = "0x4007237")]
        [FieldOffset(Offset = "0x3C")]
        public float CollisionMargin;

        [Token(Token = "0x4007238")]
        [FieldOffset(Offset = "0x40")]
        public float SpotAngleModifier;

        [Token(Token = "0x4007239")]
        [FieldOffset(Offset = "0x44")]
        public LayerMask RaycastMask;

        [Token(Token = "0x400723A")]
        [FieldOffset(Offset = "0x48")]
        public SerializedMesh SerializedLightVolumeMesh;

        [Token(Token = "0x6007AB4")]
        [Address(RVA = "0x226B7E0", Offset = "0x226A1E0", VA = "0x18226B7E0")]
        public LightSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AB4 token=0x6007AB4 RVA=0x226B7E0");
        }
    }

    [Serializable]
    [Token(Token = "0x20012DB")]
    public sealed class SerializedMesh
    {
        [Token(Token = "0x400723B")]
        [FieldOffset(Offset = "0x10")]
        public Vector3[] Vertices;

        [Token(Token = "0x400723C")]
        [FieldOffset(Offset = "0x18")]
        public int[] Triangles;

        [Token(Token = "0x6007AB5")]
        [Address(RVA = "0x226B7F0", Offset = "0x226A1F0", VA = "0x18226B7F0")]
        public Mesh CreateMesh()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AB5 token=0x6007AB5 RVA=0x226B7F0");
        }

        [Token(Token = "0x6007AB6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SerializedMesh()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AB6 token=0x6007AB6 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20012DC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x400723D")]
        [FieldOffset(Offset = "0x10")]
        public CullingObject light;

        [Token(Token = "0x6007AB7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AB7 token=0x6007AB7 RVA=0x6C2000");
        }

        [Token(Token = "0x6007AB8")]
        [Address(RVA = "0x226B8C0", Offset = "0x226A2C0", VA = "0x18226B8C0")]
        internal bool _003CGetLightSettings_003Eb__0(LightSettings x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AB8 token=0x6007AB8 RVA=0x226B8C0");
        }
    }

    [Token(Token = "0x400722F")]
    public const int DEFAULT_VOLUME_MESH_RAYCAST_MASK = 264192;

    [Token(Token = "0x4007230")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private LayerMask _raycastMask;

    [Token(Token = "0x4007231")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private List<LightSettings> _lightParameters;

    [Token(Token = "0x17001277")]
    public IReadOnlyCollection<LightSettings> LightBakeParameters
    {
        [Token(Token = "0x6007AB1")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AB1 token=0x6007AB1 RVA=0x7246A0"); }
    }

    [Token(Token = "0x6007AB0")]
    [Address(RVA = "0x226B3E0", Offset = "0x2269DE0", VA = "0x18226B3E0")]
    public static LightVolumeSettings Get(CullingObject cullingObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AB0 token=0x6007AB0 RVA=0x226B3E0");
    }

    [Token(Token = "0x6007AB2")]
    [Address(RVA = "0x226B450", Offset = "0x2269E50", VA = "0x18226B450")]
    public LightSettings GetLightSettings(CullingObject light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AB2 token=0x6007AB2 RVA=0x226B450");
    }

    [Token(Token = "0x6007AB3")]
    [Address(RVA = "0x226B6E0", Offset = "0x226A0E0", VA = "0x18226B6E0")]
    public LightVolumeSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AB3 token=0x6007AB3 RVA=0x226B6E0");
    }
}
