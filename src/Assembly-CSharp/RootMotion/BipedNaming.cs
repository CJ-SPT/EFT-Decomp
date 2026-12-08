// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion;

[Token(Token = "0x20014AC")]
public static class BipedNaming
{
    [Serializable]
    [Token(Token = "0x20014AD")]
    public enum BoneType
    {
        [Token(Token = "0x4007D93")]
        Unassigned,

        [Token(Token = "0x4007D94")]
        Spine,

        [Token(Token = "0x4007D95")]
        Head,

        [Token(Token = "0x4007D96")]
        Arm,

        [Token(Token = "0x4007D97")]
        Leg,

        [Token(Token = "0x4007D98")]
        Tail,

        [Token(Token = "0x4007D99")]
        Eye,
    }

    [Serializable]
    [Token(Token = "0x20014AE")]
    public enum BoneSide
    {
        [Token(Token = "0x4007D9B")]
        Center,

        [Token(Token = "0x4007D9C")]
        Left,

        [Token(Token = "0x4007D9D")]
        Right,
    }

    [Token(Token = "0x4007D80")]
    [FieldOffset(Offset = "0x0")]
    public static string[] typeLeft;

    [Token(Token = "0x4007D81")]
    [FieldOffset(Offset = "0x8")]
    public static string[] typeRight;

    [Token(Token = "0x4007D82")]
    [FieldOffset(Offset = "0x10")]
    public static string[] typeSpine;

    [Token(Token = "0x4007D83")]
    [FieldOffset(Offset = "0x18")]
    public static string[] typeHead;

    [Token(Token = "0x4007D84")]
    [FieldOffset(Offset = "0x20")]
    public static string[] typeArm;

    [Token(Token = "0x4007D85")]
    [FieldOffset(Offset = "0x28")]
    public static string[] typeLeg;

    [Token(Token = "0x4007D86")]
    [FieldOffset(Offset = "0x30")]
    public static string[] typeTail;

    [Token(Token = "0x4007D87")]
    [FieldOffset(Offset = "0x38")]
    public static string[] typeEye;

    [Token(Token = "0x4007D88")]
    [FieldOffset(Offset = "0x40")]
    public static string[] typeExclude;

    [Token(Token = "0x4007D89")]
    [FieldOffset(Offset = "0x48")]
    public static string[] typeExcludeSpine;

    [Token(Token = "0x4007D8A")]
    [FieldOffset(Offset = "0x50")]
    public static string[] typeExcludeHead;

    [Token(Token = "0x4007D8B")]
    [FieldOffset(Offset = "0x58")]
    public static string[] typeExcludeArm;

    [Token(Token = "0x4007D8C")]
    [FieldOffset(Offset = "0x60")]
    public static string[] typeExcludeLeg;

    [Token(Token = "0x4007D8D")]
    [FieldOffset(Offset = "0x68")]
    public static string[] typeExcludeTail;

    [Token(Token = "0x4007D8E")]
    [FieldOffset(Offset = "0x70")]
    public static string[] typeExcludeEye;

    [Token(Token = "0x4007D8F")]
    [FieldOffset(Offset = "0x78")]
    public static string[] pelvis;

    [Token(Token = "0x4007D90")]
    [FieldOffset(Offset = "0x80")]
    public static string[] hand;

    [Token(Token = "0x4007D91")]
    [FieldOffset(Offset = "0x88")]
    public static string[] foot;

    [Token(Token = "0x6008516")]
    [Address(RVA = "0x2378470", Offset = "0x2376E70", VA = "0x182378470")]
    public static Transform[] GetBonesOfType(BoneType boneType, Transform[] bones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008516 token=0x6008516 RVA=0x2378470");
    }

    [Token(Token = "0x6008517")]
    [Address(RVA = "0x2378690", Offset = "0x2377090", VA = "0x182378690")]
    public static Transform[] GetBonesOfSide(BoneSide boneSide, Transform[] bones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008517 token=0x6008517 RVA=0x2378690");
    }

    [Token(Token = "0x6008518")]
    [Address(RVA = "0x23788B0", Offset = "0x23772B0", VA = "0x1823788B0")]
    public static Transform[] GetBonesOfTypeAndSide(BoneType boneType, BoneSide boneSide, Transform[] bones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008518 token=0x6008518 RVA=0x23788B0");
    }

    [Token(Token = "0x6008519")]
    [Address(RVA = "0x2378930", Offset = "0x2377330", VA = "0x182378930")]
    public static Transform GetFirstBoneOfTypeAndSide(BoneType boneType, BoneSide boneSide, Transform[] bones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008519 token=0x6008519 RVA=0x2378930");
    }

    [Token(Token = "0x600851A")]
    [Address(RVA = "0x23789D0", Offset = "0x23773D0", VA = "0x1823789D0")]
    public static Transform GetNamingMatch(Transform[] transforms, params string[][] namings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600851A token=0x600851A RVA=0x23789D0");
    }

    [Token(Token = "0x600851B")]
    [Address(RVA = "0x2378BF0", Offset = "0x23775F0", VA = "0x182378BF0")]
    public static BoneType GetBoneType(string boneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600851B token=0x600851B RVA=0x2378BF0");
    }

    [Token(Token = "0x600851C")]
    [Address(RVA = "0x2378D40", Offset = "0x2377740", VA = "0x182378D40")]
    public static BoneSide GetBoneSide(string boneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600851C token=0x600851C RVA=0x2378D40");
    }

    [Token(Token = "0x600851D")]
    [Address(RVA = "0x2378DD0", Offset = "0x23777D0", VA = "0x182378DD0")]
    public static Transform GetBone(
        Transform[] transforms,
        BoneType boneType,
        BoneSide boneSide = BoneSide.Center,
        params string[][] namings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600851D token=0x600851D RVA=0x2378DD0");
    }

    [Token(Token = "0x600851E")]
    [Address(RVA = "0x2378E60", Offset = "0x2377860", VA = "0x182378E60")]
    private static bool isLeft(string boneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600851E token=0x600851E RVA=0x2378E60");
    }

    [Token(Token = "0x600851F")]
    [Address(RVA = "0x23790D0", Offset = "0x2377AD0", VA = "0x1823790D0")]
    private static bool isRight(string boneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600851F token=0x600851F RVA=0x23790D0");
    }

    [Token(Token = "0x6008520")]
    [Address(RVA = "0x2379340", Offset = "0x2377D40", VA = "0x182379340")]
    private static bool isSpine(string boneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008520 token=0x6008520 RVA=0x2379340");
    }

    [Token(Token = "0x6008521")]
    [Address(RVA = "0x2379510", Offset = "0x2377F10", VA = "0x182379510")]
    private static bool isHead(string boneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008521 token=0x6008521 RVA=0x2379510");
    }

    [Token(Token = "0x6008522")]
    [Address(RVA = "0x23796E0", Offset = "0x23780E0", VA = "0x1823796E0")]
    private static bool isArm(string boneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008522 token=0x6008522 RVA=0x23796E0");
    }

    [Token(Token = "0x6008523")]
    [Address(RVA = "0x23798B0", Offset = "0x23782B0", VA = "0x1823798B0")]
    private static bool isLeg(string boneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008523 token=0x6008523 RVA=0x23798B0");
    }

    [Token(Token = "0x6008524")]
    [Address(RVA = "0x2379A80", Offset = "0x2378480", VA = "0x182379A80")]
    private static bool isTail(string boneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008524 token=0x6008524 RVA=0x2379A80");
    }

    [Token(Token = "0x6008525")]
    [Address(RVA = "0x2379C50", Offset = "0x2378650", VA = "0x182379C50")]
    private static bool isEye(string boneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008525 token=0x6008525 RVA=0x2379C50");
    }

    [Token(Token = "0x6008526")]
    [Address(RVA = "0x2379E20", Offset = "0x2378820", VA = "0x182379E20")]
    private static bool isTypeExclude(string boneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008526 token=0x6008526 RVA=0x2379E20");
    }

    [Token(Token = "0x6008527")]
    [Address(RVA = "0x2379F70", Offset = "0x2378970", VA = "0x182379F70")]
    private static bool matchesNaming(string boneName, string[] namingConvention)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008527 token=0x6008527 RVA=0x2379F70");
    }

    [Token(Token = "0x6008528")]
    [Address(RVA = "0x237A080", Offset = "0x2378A80", VA = "0x18237A080")]
    private static bool excludesNaming(string boneName, string[] namingConvention)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008528 token=0x6008528 RVA=0x237A080");
    }

    [Token(Token = "0x6008529")]
    [Address(RVA = "0x237A100", Offset = "0x2378B00", VA = "0x18237A100")]
    private static bool matchesLastLetter(string boneName, string[] namingConvention)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008529 token=0x6008529 RVA=0x237A100");
    }

    [Token(Token = "0x600852A")]
    [Address(RVA = "0x237A210", Offset = "0x2378C10", VA = "0x18237A210")]
    private static bool LastLetterIs(string boneName, string letter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600852A token=0x600852A RVA=0x237A210");
    }

    [Token(Token = "0x600852B")]
    [Address(RVA = "0x237A280", Offset = "0x2378C80", VA = "0x18237A280")]
    private static string firstLetter(string boneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600852B token=0x600852B RVA=0x237A280");
    }

    [Token(Token = "0x600852C")]
    [Address(RVA = "0x237A360", Offset = "0x2378D60", VA = "0x18237A360")]
    private static string lastLetter(string boneName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600852C token=0x600852C RVA=0x237A360");
    }

    [Token(Token = "0x600852D")]
    [Address(RVA = "0x237A3D0", Offset = "0x2378DD0", VA = "0x18237A3D0")]
    static BipedNaming()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600852D token=0x600852D RVA=0x237A3D0");
    }
}
