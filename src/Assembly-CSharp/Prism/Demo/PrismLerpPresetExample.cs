// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Prism.Utils;
using UnityEngine;

namespace Prism.Demo;

[Token(Token = "0x20012E5")]
public class PrismLerpPresetExample : MonoBehaviour
{
    [Token(Token = "0x4007247")]
    [FieldOffset(Offset = "0x20")]
    private PrismEffects prism;

    [Token(Token = "0x4007248")]
    [FieldOffset(Offset = "0x28")]
    [Header("NOTE: This is an example script, you should only have one per scene")]
    [Header("This script lerps a PRISM preset based on distance to the camera")]
    public float maxDistance;

    [Token(Token = "0x4007249")]
    [FieldOffset(Offset = "0x2C")]
    public float t;

    [Token(Token = "0x400724A")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("The Prism-Preset to lerp TO")]
    public PrismPreset target;

    [Token(Token = "0x400724B")]
    [FieldOffset(Offset = "0x38")]
    public AnimationCurve cameraDistanceCurve;

    [Token(Token = "0x6007ADD")]
    [Address(RVA = "0x226DFF0", Offset = "0x226C9F0", VA = "0x18226DFF0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ADD token=0x6007ADD RVA=0x226DFF0");
    }

    [Token(Token = "0x6007ADE")]
    [Address(RVA = "0x226E1A0", Offset = "0x226CBA0", VA = "0x18226E1A0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ADE token=0x6007ADE RVA=0x226E1A0");
    }

    [Token(Token = "0x6007ADF")]
    [Address(RVA = "0x226E440", Offset = "0x226CE40", VA = "0x18226E440")]
    public PrismLerpPresetExample()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ADF token=0x6007ADF RVA=0x226E440");
    }
}
