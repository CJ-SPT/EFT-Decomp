// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B07")]
[CreateAssetMenu(fileName = "FirefightAreaAudioPreset", menuName = "Audio/Firefight/FirefightAreaAudioPreset", order = 0)]
public class FirefightAreaAudioPreset : ScriptableObject
{
    [Token(Token = "0x400428A")]
    [FieldOffset(Offset = "0x18")]
    [Header("Firefight weapon profiles pool")]
    public WeaponProfile[] WeaponProfiles;

    [Token(Token = "0x400428B")]
    [FieldOffset(Offset = "0x20")]
    [Header("Density envelope")]
    public AnimationCurve DensityCurve;

    [Token(Token = "0x400428C")]
    [FieldOffset(Offset = "0x28")]
    public float DensityPeriodSec;

    [Token(Token = "0x400428D")]
    [FieldOffset(Offset = "0x2C")]
    [Range(0f, 1f)]
    public float BaseDensity;

    [Token(Token = "0x400428E")]
    [FieldOffset(Offset = "0x30")]
    [Header("Generation parameters")]
    public float GrenadeEventsPerShooterPerMinuteAtMaxDensity;

    [Token(Token = "0x400428F")]
    [FieldOffset(Offset = "0x34")]
    [Header("Scheduling")]
    [Tooltip("Initial cooldown range at controller start, sec")]
    public Vector2 InitialCooldownRangeSec;

    [Token(Token = "0x4004290")]
    [FieldOffset(Offset = "0x3C")]
    [Tooltip("Base cooldown at zero density, sec")]
    public float BaseCooldownAtZeroDensitySec;

    [Token(Token = "0x4004291")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("Base cooldown at max density, sec")]
    public float BaseCooldownAtMaxDensitySec;

    [Token(Token = "0x4004292")]
    [FieldOffset(Offset = "0x44")]
    [Tooltip("Extra cooldown jitter range added to base cooldown, sec")]
    public Vector2 CooldownJitterRangeSec;

    [Token(Token = "0x4004293")]
    [FieldOffset(Offset = "0x4C")]
    [Tooltip("Cooldown when no weapon profile is available, sec")]
    public float NoProfileRetryCooldownSec;

    [Token(Token = "0x4004294")]
    [FieldOffset(Offset = "0x50")]
    [Tooltip("Backoff cooldown at zero density when area is saturated (active sequences reached limit), sec")]
    public float BackoffAtZeroDensitySec;

    [Token(Token = "0x4004295")]
    [FieldOffset(Offset = "0x54")]
    [Tooltip("Backoff cooldown at max density when area is saturated (active sequences reached limit), sec")]
    public float BackoffAtMaxDensitySec;

    [Token(Token = "0x4004296")]
    [FieldOffset(Offset = "0x58")]
    [Header("Call-and-Response (optional)")]
    public bool EnableCallAndResponse;

    [Token(Token = "0x4004297")]
    [FieldOffset(Offset = "0x5C")]
    [Tooltip("Probability to react with a response burst (0..1)")]
    [Range(0f, 1f)]
    public float ResponseProbability;

    [Token(Token = "0x4004298")]
    [FieldOffset(Offset = "0x60")]
    [Tooltip("Response delay range, sec")]
    public Vector2 ResponseDelayRange;

    [Token(Token = "0x4004299")]
    [FieldOffset(Offset = "0x68")]
    [Tooltip("Response burst length range (in shots)")]
    public Vector2Int ResponseShotsRange;

    [Token(Token = "0x400429A")]
    [FieldOffset(Offset = "0x70")]
    [Tooltip("Minimum interval between cluster responses (random within range), sec")]
    public Vector2 ResponseCooldownRange;

    [Token(Token = "0x6004E03")]
    [Address(RVA = "0x1E42CA0", Offset = "0x1E416A0", VA = "0x181E42CA0")]
    public void LoadPresetData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E03 token=0x6004E03 RVA=0x1E42CA0");
    }

    [Token(Token = "0x6004E04")]
    [Address(RVA = "0x1E42E10", Offset = "0x1E41810", VA = "0x181E42E10")]
    public void UnloadPresetData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E04 token=0x6004E04 RVA=0x1E42E10");
    }

    [Token(Token = "0x6004E05")]
    [Address(RVA = "0x1E42F80", Offset = "0x1E41980", VA = "0x181E42F80")]
    public float EvaluateDensity(double timeSec, float localMultiplier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E05 token=0x6004E05 RVA=0x1E42F80");
    }

    [Token(Token = "0x6004E06")]
    [Address(RVA = "0x1E430B0", Offset = "0x1E41AB0", VA = "0x181E430B0")]
    public bool TryGetRandomWeaponProfile(out WeaponProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E06 token=0x6004E06 RVA=0x1E430B0");
    }

    [Token(Token = "0x6004E07")]
    [Address(RVA = "0x1E43210", Offset = "0x1E41C10", VA = "0x181E43210")]
    public float EvaluateBaseCooldownSec(float density)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E07 token=0x6004E07 RVA=0x1E43210");
    }

    [Token(Token = "0x6004E08")]
    [Address(RVA = "0x1E43260", Offset = "0x1E41C60", VA = "0x181E43260")]
    public float EvaluateBackoffCooldownSec(float density)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E08 token=0x6004E08 RVA=0x1E43260");
    }

    [Token(Token = "0x6004E09")]
    [Address(RVA = "0x1E432B0", Offset = "0x1E41CB0", VA = "0x181E432B0")]
    public FirefightAreaAudioPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004E09 token=0x6004E09 RVA=0x1E432B0");
    }
}
