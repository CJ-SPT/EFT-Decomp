// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Serializable]
[Token(Token = "0x2001331")]
public class GPUInstancerPrefabPrototype : GPUInstancerPrototype
{
    [Serializable]
    [Token(Token = "0x2001332")]
    public class RigidbodyData
    {
        [Token(Token = "0x40075D1")]
        [FieldOffset(Offset = "0x10")]
        public bool useGravity;

        [Token(Token = "0x40075D2")]
        [FieldOffset(Offset = "0x14")]
        public float angularDrag;

        [Token(Token = "0x40075D3")]
        [FieldOffset(Offset = "0x18")]
        public float mass;

        [Token(Token = "0x40075D4")]
        [FieldOffset(Offset = "0x1C")]
        public RigidbodyConstraints constraints;

        [Token(Token = "0x40075D5")]
        [FieldOffset(Offset = "0x20")]
        public float drag;

        [Token(Token = "0x40075D6")]
        [FieldOffset(Offset = "0x24")]
        public bool isKinematic;

        [Token(Token = "0x40075D7")]
        [FieldOffset(Offset = "0x28")]
        public RigidbodyInterpolation interpolation;

        [Token(Token = "0x6007C7E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public RigidbodyData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C7E token=0x6007C7E RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40075C6")]
    [FieldOffset(Offset = "0x88")]
    public bool enableRuntimeModifications;

    [Token(Token = "0x40075C7")]
    [FieldOffset(Offset = "0x89")]
    public bool startWithRigidBody;

    [Token(Token = "0x40075C8")]
    [FieldOffset(Offset = "0x8A")]
    public bool addRemoveInstancesAtRuntime;

    [Token(Token = "0x40075C9")]
    [FieldOffset(Offset = "0x8C")]
    public int extraBufferSize;

    [Token(Token = "0x40075CA")]
    [FieldOffset(Offset = "0x90")]
    public bool addRuntimeHandlerScript;

    [Token(Token = "0x40075CB")]
    [FieldOffset(Offset = "0x91")]
    public bool hasRigidBody;

    [Token(Token = "0x40075CC")]
    [FieldOffset(Offset = "0x98")]
    public RigidbodyData rigidbodyData;

    [Token(Token = "0x40075CD")]
    [FieldOffset(Offset = "0xA0")]
    public bool meshRenderersDisabled;

    [Token(Token = "0x40075CE")]
    [FieldOffset(Offset = "0xA1")]
    public bool isTransformsSerialized;

    [Token(Token = "0x40075CF")]
    [FieldOffset(Offset = "0xA8")]
    public TextAsset serializedTransformData;

    [Token(Token = "0x40075D0")]
    [FieldOffset(Offset = "0xB0")]
    public int serializedTransformDataCount;

    [Token(Token = "0x6007C7D")]
    [Address(RVA = "0x229ECD0", Offset = "0x229D6D0", VA = "0x18229ECD0")]
    public GPUInstancerPrefabPrototype()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C7D token=0x6007C7D RVA=0x229ECD0");
    }
}
