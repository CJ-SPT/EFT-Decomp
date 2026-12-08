// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.ArtilleryShelling.Client.Audio;

[Serializable]
[Token(Token = "0x2001635")]
[CreateAssetMenu(menuName = "Scriptable objects/Audio/ArtilleryShellingSounds", fileName = "ArtilleryShellingSounds")]
public class ArtilleryShellingSoundsSO : ScriptableObject
{
    [Token(Token = "0x400855D")]
    [FieldOffset(Offset = "0x18")]
    [Header("Shell Whistle")]
    public AudioMultipleClipContainer shellWhistleLoop;

    [Token(Token = "0x400855E")]
    [FieldOffset(Offset = "0x20")]
    public Vector2 whistleVolumeRange;

    [Token(Token = "0x400855F")]
    [FieldOffset(Offset = "0x28")]
    public Vector2 whistlePitchRange;

    [Token(Token = "0x4008560")]
    [FieldOffset(Offset = "0x30")]
    [Range(0f, 1f)]
    public float shellWhistleDopplerLevel;

    [Token(Token = "0x4008561")]
    [FieldOffset(Offset = "0x38")]
    public AnimationCurve whistleRolloffCurve;

    [Token(Token = "0x4008562")]
    [FieldOffset(Offset = "0x40")]
    [Header("MortarShot")]
    [Space]
    public AudioMultipleClipContainer mortarShots;

    [Token(Token = "0x4008563")]
    [FieldOffset(Offset = "0x48")]
    public Vector2 mortarShotPitchRange;

    [Token(Token = "0x6008EB0")]
    [Address(RVA = "0x2487910", Offset = "0x2486310", VA = "0x182487910")]
    public ArtilleryShellingSoundsSO()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EB0 token=0x6008EB0 RVA=0x2487910");
    }
}
