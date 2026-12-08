// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using GPUInstancer;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A34")]
public class BoidController : MonoBehaviour
{
    [Token(Token = "0x2000A35")]
    public static class BoidProperties
    {
        [Token(Token = "0x4003CF7")]
        [FieldOffset(Offset = "0x0")]
        public static readonly int BP_boidsData;

        [Token(Token = "0x4003CF8")]
        [FieldOffset(Offset = "0x4")]
        public static readonly int BP_bufferSize;

        [Token(Token = "0x4003CF9")]
        [FieldOffset(Offset = "0x8")]
        public static readonly int BP_controllerTransform;

        [Token(Token = "0x4003CFA")]
        [FieldOffset(Offset = "0xC")]
        public static readonly int BP_controllerVelocity;

        [Token(Token = "0x4003CFB")]
        [FieldOffset(Offset = "0x10")]
        public static readonly int BP_controllerVelocityVariation;

        [Token(Token = "0x4003CFC")]
        [FieldOffset(Offset = "0x14")]
        public static readonly int BP_controllerRotationCoeff;

        [Token(Token = "0x4003CFD")]
        [FieldOffset(Offset = "0x18")]
        public static readonly int BP_controllerNeighborDist;

        [Token(Token = "0x4003CFE")]
        [FieldOffset(Offset = "0x1C")]
        public static readonly int BP_time;

        [Token(Token = "0x4003CFF")]
        [FieldOffset(Offset = "0x20")]
        public static readonly int BP_deltaTime;

        [Token(Token = "0x4003D00")]
        [FieldOffset(Offset = "0x24")]
        public static readonly int BP_noiseTexture;

        [Token(Token = "0x6004892")]
        [Address(RVA = "0x1DD50B0", Offset = "0x1DD3AB0", VA = "0x181DD50B0")]
        static BoidProperties()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004892 token=0x6004892 RVA=0x1DD50B0");
        }
    }

    [Token(Token = "0x4003CE8")]
    [FieldOffset(Offset = "0x20")]
    public int spawnCount;

    [Token(Token = "0x4003CE9")]
    [FieldOffset(Offset = "0x24")]
    public float spawnRadius;

    [Token(Token = "0x4003CEA")]
    [FieldOffset(Offset = "0x28")]
    [Range(0.1f, 20f)]
    public float velocity;

    [Token(Token = "0x4003CEB")]
    [FieldOffset(Offset = "0x2C")]
    [Range(0f, 0.9f)]
    public float velocityVariation;

    [Token(Token = "0x4003CEC")]
    [FieldOffset(Offset = "0x30")]
    [Range(0.1f, 20f)]
    public float rotationCoeff;

    [Token(Token = "0x4003CED")]
    [FieldOffset(Offset = "0x34")]
    [Range(0.1f, 10f)]
    public float neighborDist;

    [Token(Token = "0x4003CEE")]
    [FieldOffset(Offset = "0x38")]
    private Matrix4x4[] _spawnArray;

    [Token(Token = "0x4003CEF")]
    [FieldOffset(Offset = "0x40")]
    private Vector4[] _variationArray;

    [Token(Token = "0x4003CF0")]
    [FieldOffset(Offset = "0x48")]
    public Transform centerTransform;

    [Token(Token = "0x4003CF1")]
    [FieldOffset(Offset = "0x50")]
    public Texture2D noiseTexture;

    [Token(Token = "0x4003CF2")]
    [FieldOffset(Offset = "0x58")]
    private GPUInstancerPrefabManager _prefabManager;

    [Token(Token = "0x4003CF3")]
    [FieldOffset(Offset = "0x60")]
    private ComputeShader _gpuiBoidsCS;

    [Token(Token = "0x4003CF4")]
    [FieldOffset(Offset = "0x68")]
    private string _variationBufferName;

    [Token(Token = "0x4003CF5")]
    [FieldOffset(Offset = "0x70")]
    private float[] _centerTransformArray;

    [Token(Token = "0x4003CF6")]
    [FieldOffset(Offset = "0x78")]
    private ComputeBuffer _transformDataBuffer;

    [Token(Token = "0x600488E")]
    [Address(RVA = "0x1DD4160", Offset = "0x1DD2B60", VA = "0x181DD4160")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600488E token=0x600488E RVA=0x1DD4160");
    }

    [Token(Token = "0x600488F")]
    [Address(RVA = "0x1DD45D0", Offset = "0x1DD2FD0", VA = "0x181DD45D0")]
    public void Spawn(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600488F token=0x600488F RVA=0x1DD45D0");
    }

    [Token(Token = "0x6004890")]
    [Address(RVA = "0x1DD4920", Offset = "0x1DD3320", VA = "0x181DD4920")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004890 token=0x6004890 RVA=0x1DD4920");
    }

    [Token(Token = "0x6004891")]
    [Address(RVA = "0x1DD4F40", Offset = "0x1DD3940", VA = "0x181DD4F40")]
    public BoidController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004891 token=0x6004891 RVA=0x1DD4F40");
    }
}
