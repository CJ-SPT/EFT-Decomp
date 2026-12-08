// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ThermalVisionStructure;

[Token(Token = "0x200013A")]
public sealed class RampPaletteEntry
{
    [Token(Token = "0x40009C4")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly SelectablePalette SelectablePalette__BackingField;

    [Token(Token = "0x40009C5")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly Texture Texture__BackingField;

    [Token(Token = "0x170003B9")]
    public SelectablePalette SelectablePalette
    {
        [Token(Token = "0x60008AF")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060008AF nativeRVA=0x804E20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.SelectablePalette__BackingField;
        }
    }

    [Token(Token = "0x170003BA")]
    public Texture Texture
    {
        [Token(Token = "0x60008B0")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060008B0 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Texture__BackingField;
        }
    }

    [Token(Token = "0x60008B1")]
    [Address(RVA = "0x7604D0", Offset = "0x75EED0", VA = "0x1807604D0")]
    public RampPaletteEntry(SelectablePalette selectablePalette, Texture texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008B1 token=0x60008B1 RVA=0x7604D0");
    }
}
