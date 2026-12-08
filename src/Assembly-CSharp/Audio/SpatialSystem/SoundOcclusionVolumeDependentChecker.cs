// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.SpatialSystem;

[Token(Token = "0x200119F")]
public static class SoundOcclusionVolumeDependentChecker
{
    [Token(Token = "0x4006C26")]
    [FieldOffset(Offset = "0x0")]
    private static RaycastHit _lastHit;

    [Token(Token = "0x4006C27")]
    [FieldOffset(Offset = "0x30")]
    private static float _prevConnectionAudibility;

    [Token(Token = "0x4006C28")]
    [FieldOffset(Offset = "0x34")]
    private static float _cachedAudibility;

    [Token(Token = "0x170011DC")]
    private static Player ListenerPlayer
    {
        [Token(Token = "0x60074F1")]
        [Address(RVA = "0x2210540", Offset = "0x220EF40", VA = "0x182210540")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074F1 token=0x60074F1 RVA=0x2210540"); }
    }

    [Token(Token = "0x60074F2")]
    [Address(RVA = "0x2210590", Offset = "0x220EF90", VA = "0x182210590")]
    public static bool OcclusionTest(Vector3 origin, Vector3 destination, float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074F2 token=0x60074F2 RVA=0x2210590");
    }

    [Token(Token = "0x60074F3")]
    [Address(RVA = "0x22106A0", Offset = "0x220F0A0", VA = "0x1822106A0")]
    private static bool OcclusionTest(Vector3 origin, Vector3 destination, float distance, int mask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074F3 token=0x60074F3 RVA=0x22106A0");
    }

    [Token(Token = "0x60074F4")]
    [Address(RVA = "0x2210770", Offset = "0x220F170", VA = "0x182210770")]
    public static void CalculateGunshotsOcclusion(Vector3 gunPosition, out float volume, ref float lowerFrequency)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074F4 token=0x60074F4 RVA=0x2210770");
    }

    [Token(Token = "0x60074F5")]
    [Address(RVA = "0x2210B10", Offset = "0x220F510", VA = "0x182210B10")]
    public static void VolumeDependentOcclusion(
        Vector3 soundPosition,
        ref float propagationEffect,
        ref float lowerFrequency,
        ref float volume,
        float maxDistance = 50f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074F5 token=0x60074F5 RVA=0x2210B10");
    }

    [Token(Token = "0x60074F6")]
    [Address(RVA = "0x2211580", Offset = "0x220FF80", VA = "0x182211580")]
    private static void CheckVolumesByHorizontalPlane(
        RelationParameters connection,
        ref float lowerFrequency,
        ref float occlusionEffect,
        ref float volume,
        bool isSourcesInDifferentVolume,
        float originalDistance,
        float maxDistance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074F6 token=0x60074F6 RVA=0x2211580");
    }

    [Token(Token = "0x60074F7")]
    [Address(RVA = "0x22116E0", Offset = "0x22100E0", VA = "0x1822116E0")]
    private static void CheckVolumesByVerticalPlane(
        RelationParameters connection,
        ref float lowerFrequency,
        Vector3 listenerPosition,
        Vector3 soundPosition,
        ref float occlusionEffect,
        ref float volume,
        float distance,
        bool isSourcesInDifferentVolume
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074F7 token=0x60074F7 RVA=0x22116E0");
    }

    [Token(Token = "0x60074F8")]
    [Address(RVA = "0x2211B00", Offset = "0x2210500", VA = "0x182211B00")]
    public static AudioMixerGroup VolumeDependentOcclusion(Vector3 soundPosition, ref float volume, float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074F8 token=0x60074F8 RVA=0x2211B00");
    }

    [Token(Token = "0x60074F9")]
    [Address(RVA = "0x2211B80", Offset = "0x2210580", VA = "0x182211B80")]
    public static AudioMixerGroup VolumeDependentOcclusion(
        Vector3 soundPosition,
        ref float volume,
        float distance,
        Player sourcePlayer,
        EnvironmentType sourceEnvironment
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074F9 token=0x60074F9 RVA=0x2211B80");
    }

    [Token(Token = "0x60074FA")]
    [Address(RVA = "0x2211C10", Offset = "0x2210610", VA = "0x182211C10")]
    public static AudioMixerGroup VolumeDependentOcclusion(
        Vector3 soundPosition,
        ref float volume,
        float distance,
        IPlayer sourcePlayer,
        EnvironmentType sourceEnvironment,
        int mask
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074FA token=0x60074FA RVA=0x2211C10");
    }

    [Token(Token = "0x60074FB")]
    [Address(RVA = "0x2212550", Offset = "0x2210F50", VA = "0x182212550")]
    public static AudioMixerGroup GetGunshotsOcclusionGroup(Player player, out float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060074FB token=0x60074FB RVA=0x2212550");
    }
}
