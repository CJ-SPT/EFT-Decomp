// REIMPLEMENTED GAME SOURCE. Original object/observer declarations and native-backed managed bodies.
// Evidence: evidence/renderstack-object-observer-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003CF")]
public struct ResolutionSettings
{
    [Token(Token = "0x4001909")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly int Width__BackingField;

    [Token(Token = "0x400190A")]
    [FieldOffset(Offset = "0x4")]
    [CompilerGenerated]
    private readonly int Heights__BackingField;

    [Token(Token = "0x400190B")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private readonly FullScreenMode Mode__BackingField;

    [Token(Token = "0x400190C")]
    [FieldOffset(Offset = "0xC")]
    [CompilerGenerated]
    private readonly RefreshRate RefreshRate__BackingField;

    [Token(Token = "0x17000949")]
    public readonly int Width
    {
        [Token(Token = "0x60019BF")]
        [Address(RVA = "0xC34760", Offset = "0xC33160", VA = "0x180C34760")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060019BF; native variants in evidence/renderstack-object-observer-native.json.
            // Evidence: evidence/renderstack-object-observer-recovery.json.
            return Width__BackingField;
        }
    }

    [Token(Token = "0x1700094A")]
    public readonly int Heights
    {
        [Token(Token = "0x60019C0")]
        [Address(RVA = "0x829D20", Offset = "0x828720", VA = "0x180829D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060019C0; native variants in evidence/renderstack-object-observer-native.json.
            // Evidence: evidence/renderstack-object-observer-recovery.json.
            return Heights__BackingField;
        }
    }

    [Token(Token = "0x1700094B")]
    public readonly FullScreenMode Mode
    {
        [Token(Token = "0x60019C1")]
        [Address(RVA = "0xAB46F0", Offset = "0xAB30F0", VA = "0x180AB46F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060019C1; native variants in evidence/renderstack-object-observer-native.json.
            // Evidence: evidence/renderstack-object-observer-recovery.json.
            return Mode__BackingField;
        }
    }

    [Token(Token = "0x1700094C")]
    public readonly RefreshRate RefreshRate
    {
        [Token(Token = "0x60019C2")]
        [Address(RVA = "0x4A88EB0", Offset = "0x4A878B0", VA = "0x184A88EB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060019C2; native variants in evidence/renderstack-object-observer-native.json.
            // Evidence: evidence/renderstack-object-observer-recovery.json.
            return RefreshRate__BackingField;
        }
    }

    [Token(Token = "0x60019C3")]
    [Address(RVA = "0x3BDCBC0", Offset = "0x3BDB5C0", VA = "0x183BDCBC0")]
    public ResolutionSettings(int width, int heights, FullScreenMode mode, RefreshRate refreshRate)
    {
        // Reimplemented token=0x060019C3; native variants in evidence/renderstack-object-observer-native.json.
        // Evidence: evidence/renderstack-object-observer-recovery.json.
        RefreshRate__BackingField = refreshRate;
        Width__BackingField = width;
        Heights__BackingField = heights;
        Mode__BackingField = mode;
    }
}
