// REIMPLEMENTED GAME SOURCE. Native-backed color correction with retained reviewed leaves.
// Evidence: evidence/renderstack-color-correction-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.ColorCorrectionStructure;

[Serializable]
[Token(Token = "0x20000B9")]
public struct RgbCurves : IEquatable<RgbCurves>
{
    [Token(Token = "0x40005D1")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private AnimationCurve _red;

    [Token(Token = "0x40005D2")]
    [FieldOffset(Offset = "0x8")]
    [SerializeField]
    private AnimationCurve _green;

    [Token(Token = "0x40005D3")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private AnimationCurve _blue;

    [Token(Token = "0x1700022E")]
    public AnimationCurve Red
    {
        [Token(Token = "0x600050D")]
        [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0")]
        get
        {
            // Reimplemented token=0x0600050D; native variants in evidence/renderstack-color-correction-native.json.
            // Evidence: evidence/renderstack-color-correction-recovery.json.
            return _red;
        }
    }

    [Token(Token = "0x1700022F")]
    public AnimationCurve Green
    {
        [Token(Token = "0x600050E")]
        [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
        get
        {
            // Reimplemented token=0x0600050E; native variants in evidence/renderstack-color-correction-native.json.
            // Evidence: evidence/renderstack-color-correction-recovery.json.
            return _green;
        }
    }

    [Token(Token = "0x17000230")]
    public AnimationCurve Blue
    {
        [Token(Token = "0x600050F")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x0600050F; native variants in evidence/renderstack-color-correction-native.json.
            // Evidence: evidence/renderstack-color-correction-recovery.json.
            return _blue;
        }
    }

    [Token(Token = "0x17000231")]
    public static RgbCurves Linear
    {
        [Token(Token = "0x6000512")]
        [Address(RVA = "0x4AA6B70", Offset = "0x4AA5570", VA = "0x184AA6B70")]
        get
        {
            // Reimplemented token=0x06000512; native variants in evidence/renderstack-color-correction-native.json.
            // Evidence: evidence/renderstack-color-correction-recovery.json.
            return new RgbCurves(
                AnimationCurve.Linear(0f, 0f, 1f, 1f),
                AnimationCurve.Linear(0f, 0f, 1f, 1f),
                AnimationCurve.Linear(0f, 0f, 1f, 1f)
            );
        }
    }

    [Token(Token = "0x6000510")]
    [Address(RVA = "0x9B4D00", Offset = "0x9B3700", VA = "0x1809B4D00")]
    public RgbCurves(AnimationCurve red, AnimationCurve green, AnimationCurve blue)
    {
        // Reimplemented token=0x06000510; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        _red = red;
        _green = green;
        _blue = blue;
    }

    [Token(Token = "0x6000511")]
    [Address(RVA = "0x232BBC0", Offset = "0x232A5C0", VA = "0x18232BBC0", Slot = "4")]
    public bool Equals(RgbCurves other)
    {
        // Reimplemented token=0x06000511; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        return ReferenceEquals(_red, other._red) && ReferenceEquals(_green, other._green) && ReferenceEquals(_blue, other._blue);
    }
}
