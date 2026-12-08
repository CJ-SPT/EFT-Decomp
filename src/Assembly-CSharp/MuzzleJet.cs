// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000DCC")]
public class MuzzleJet : MuzzleEffect
{
    [Token(Token = "0x2000DCD")]
    public enum EditorType
    {
        [Token(Token = "0x4005438")]
        CurveDriven,

        [Token(Token = "0x4005439")]
        Manually,
    }

    [Serializable]
    [Token(Token = "0x2000DCE")]
    public class Particle
    {
        [Token(Token = "0x400543A")]
        [FieldOffset(Offset = "0x10")]
        public float Position;

        [Token(Token = "0x400543B")]
        [FieldOffset(Offset = "0x14")]
        public float Size;

        [Token(Token = "0x400543C")]
        [FieldOffset(Offset = "0x18")]
        public Vector2 RandomShift;

        [Token(Token = "0x400543D")]
        [FieldOffset(Offset = "0x20")]
        public float AxisShift;

        [Token(Token = "0x6005E1E")]
        [Address(RVA = "0xEDE9F0", Offset = "0xEDD3F0", VA = "0x180EDE9F0")]
        public Particle()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E1E token=0x6005E1E RVA=0xEDE9F0");
        }
    }

    [Token(Token = "0x4005426")]
    public const string MeshName = "MuzzleJetCombinedMesh";

    [Token(Token = "0x4005427")]
    [FieldOffset(Offset = "0x20")]
    public Particle[] Particles;

    [Token(Token = "0x4005428")]
    [FieldOffset(Offset = "0x28")]
    public EditorType Type;

    [Token(Token = "0x4005429")]
    [FieldOffset(Offset = "0x2C")]
    public int ParticlesCount;

    [Token(Token = "0x400542A")]
    [FieldOffset(Offset = "0x30")]
    public Vector3 JetBounds;

    [Token(Token = "0x400542B")]
    [FieldOffset(Offset = "0x40")]
    public AnimationCurve PositionDensity;

    [Token(Token = "0x400542C")]
    [FieldOffset(Offset = "0x48")]
    public AnimationCurve Sizes;

    [Token(Token = "0x400542D")]
    [FieldOffset(Offset = "0x50")]
    public AnimationCurve RandomShiftsX;

    [Token(Token = "0x400542E")]
    [FieldOffset(Offset = "0x58")]
    public AnimationCurve RandomShiftsY;

    [Token(Token = "0x400542F")]
    [FieldOffset(Offset = "0x60")]
    public AnimationCurve AxisShift;

    [Token(Token = "0x4005430")]
    [FieldOffset(Offset = "0x68")]
    public float SizesMult;

    [Token(Token = "0x4005431")]
    [FieldOffset(Offset = "0x6C")]
    public float AxisShiftMult;

    [Token(Token = "0x4005432")]
    [FieldOffset(Offset = "0x70")]
    public float Chance;

    [Token(Token = "0x4005433")]
    [FieldOffset(Offset = "0x74")]
    public Vector2 RandomShiftsMult;

    [Token(Token = "0x4005434")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _randomVals;

    [Token(Token = "0x4005435")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _rotMx;

    [Token(Token = "0x4005436")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _cellShift;

    [Token(Token = "0x6005E18")]
    [Address(RVA = "0x1FD2460", Offset = "0x1FD0E60", VA = "0x181FD2460")]
    public static void RandomizeMaterial(Material material, Vector2 cellSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E18 token=0x6005E18 RVA=0x1FD2460");
    }

    [Token(Token = "0x6005E19")]
    [Address(RVA = "0x1FD28D0", Offset = "0x1FD12D0", VA = "0x181FD28D0")]
    private void FillParticle(
        ref int quadNum,
        Particle particle,
        Vector3 axis,
        Vector3 position,
        Vector2 cellSize,
        Vector2 posNorm,
        byte commonRnd,
        float addLengthRnd,
        Vector3[] vertices,
        Vector3[] normals,
        Vector2[] uv0,
        Vector2[] uv1,
        Color32[] colors,
        Vector4[] tangents
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E19 token=0x6005E19 RVA=0x1FD28D0");
    }

    [Token(Token = "0x6005E1A")]
    [Address(RVA = "0x1FD2F50", Offset = "0x1FD1950", VA = "0x181FD2F50")]
    private void FillJet(
        ref int quadNum,
        Transform patent,
        Vector2 cellSize,
        Vector3[] vertices,
        Vector3[] normals,
        Vector2[] uv0,
        Vector2[] uv1,
        Color32[] colors,
        Vector4[] tangents
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E1A token=0x6005E1A RVA=0x1FD2F50");
    }

    [Token(Token = "0x6005E1B")]
    [Address(RVA = "0x1FD3520", Offset = "0x1FD1F20", VA = "0x181FD3520")]
    public static Transform UpdateOrCreateMesh(MuzzleJet[] muzzleJets, Transform patent, Material material, Vector2 cellSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E1B token=0x6005E1B RVA=0x1FD3520");
    }

    [Token(Token = "0x6005E1C")]
    [Address(RVA = "0x1FD4780", Offset = "0x1FD3180", VA = "0x181FD4780")]
    public MuzzleJet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E1C token=0x6005E1C RVA=0x1FD4780");
    }

    [Token(Token = "0x6005E1D")]
    [Address(RVA = "0x1FD4D30", Offset = "0x1FD3730", VA = "0x181FD4D30")]
    static MuzzleJet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005E1D token=0x6005E1D RVA=0x1FD4D30");
    }
}
