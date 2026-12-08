// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects;

[Token(Token = "0x200138E")]
[RequireComponent(typeof(ParticleSystem))]
public class ParticleFlocking : MonoBehaviour
{
    [Token(Token = "0x200138F")]
    public struct Voxel
    {
        [Token(Token = "0x4007804")]
        [FieldOffset(Offset = "0x0")]
        public Bounds bounds;

        [Token(Token = "0x4007805")]
        [FieldOffset(Offset = "0x18")]
        public int[] particles;

        [Token(Token = "0x4007806")]
        [FieldOffset(Offset = "0x20")]
        public int particleCount;
    }

    [Token(Token = "0x40077F3")]
    [FieldOffset(Offset = "0x20")]
    [Header("N^2 Mode Settings")]
    public float maxDistance;

    [Token(Token = "0x40077F4")]
    [FieldOffset(Offset = "0x24")]
    [Header("Forces")]
    public float cohesion;

    [Token(Token = "0x40077F5")]
    [FieldOffset(Offset = "0x28")]
    public float separation;

    [Token(Token = "0x40077F6")]
    [FieldOffset(Offset = "0x2C")]
    [Header("Voxel Mode Settings")]
    public bool useVoxels;

    [Token(Token = "0x40077F7")]
    [FieldOffset(Offset = "0x2D")]
    public bool voxelLocalCenterFromBounds;

    [Token(Token = "0x40077F8")]
    [FieldOffset(Offset = "0x30")]
    public float voxelVolume;

    [Token(Token = "0x40077F9")]
    [FieldOffset(Offset = "0x34")]
    public int voxelsPerAxis;

    [Token(Token = "0x40077FA")]
    [FieldOffset(Offset = "0x38")]
    private int previousVoxelsPerAxisValue;

    [Token(Token = "0x40077FB")]
    [FieldOffset(Offset = "0x40")]
    private Voxel[] voxels;

    [Token(Token = "0x40077FC")]
    [FieldOffset(Offset = "0x48")]
    private ParticleSystem particleSystem;

    [Token(Token = "0x40077FD")]
    [FieldOffset(Offset = "0x50")]
    private ParticleSystem.Particle[] particles;

    [Token(Token = "0x40077FE")]
    [FieldOffset(Offset = "0x58")]
    private Vector3[] particlePositions;

    [Token(Token = "0x40077FF")]
    [FieldOffset(Offset = "0x60")]
    private ParticleSystem.MainModule particleSystemMainModule;

    [Token(Token = "0x4007800")]
    [FieldOffset(Offset = "0x68")]
    [Header("General Performance Settings")]
    [Range(0f, 1f)]
    public float delay;

    [Token(Token = "0x4007801")]
    [FieldOffset(Offset = "0x6C")]
    private float timer;

    [Token(Token = "0x4007802")]
    [FieldOffset(Offset = "0x70")]
    public bool alwaysUpdate;

    [Token(Token = "0x4007803")]
    [FieldOffset(Offset = "0x71")]
    private bool visible;

    [Token(Token = "0x6007EBA")]
    [Address(RVA = "0x2310730", Offset = "0x230F130", VA = "0x182310730")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EBA token=0x6007EBA RVA=0x2310730");
    }

    [Token(Token = "0x6007EBB")]
    [Address(RVA = "0x2310890", Offset = "0x230F290", VA = "0x182310890")]
    private void OnBecameVisible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EBB token=0x6007EBB RVA=0x2310890");
    }

    [Token(Token = "0x6007EBC")]
    [Address(RVA = "0x23108A0", Offset = "0x230F2A0", VA = "0x1823108A0")]
    private void OnBecameInvisible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EBC token=0x6007EBC RVA=0x23108A0");
    }

    [Token(Token = "0x6007EBD")]
    [Address(RVA = "0x23108B0", Offset = "0x230F2B0", VA = "0x1823108B0")]
    private void buildVoxelGrid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EBD token=0x6007EBD RVA=0x23108B0");
    }

    [Token(Token = "0x6007EBE")]
    [Address(RVA = "0x2310C90", Offset = "0x230F690", VA = "0x182310C90")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EBE token=0x6007EBE RVA=0x2310C90");
    }

    [Token(Token = "0x6007EBF")]
    [Address(RVA = "0x2311AF0", Offset = "0x23104F0", VA = "0x182311AF0")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EBF token=0x6007EBF RVA=0x2311AF0");
    }

    [Token(Token = "0x6007EC0")]
    [Address(RVA = "0x2311F20", Offset = "0x2310920", VA = "0x182311F20")]
    public ParticleFlocking()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EC0 token=0x6007EC0 RVA=0x2311F20");
    }
}
