// REVIEWED GAME SOURCE. Native-backed texture list storage, descriptors and sampling.
// Evidence: evidence/renderstack-texture-lists-recovery.json and renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003F4")]
internal readonly struct Texture2DDescriptor : IEquatable<Texture2DDescriptor>
{
    [Token(Token = "0x40019B6")]
    [FieldOffset(Offset = "0x0")]
    public readonly int Width;

    [Token(Token = "0x40019B7")]
    [FieldOffset(Offset = "0x4")]
    public readonly int Height;

    [Token(Token = "0x40019B8")]
    [FieldOffset(Offset = "0x8")]
    public readonly GraphicsFormat Format;

    [Token(Token = "0x40019B9")]
    [FieldOffset(Offset = "0xC")]
    public readonly int MipCount;

    [Token(Token = "0x40019BA")]
    [FieldOffset(Offset = "0x10")]
    public readonly bool IsDataSRGB;

    [Token(Token = "0x40019BB")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    // Reimplemented token=0x06001ACB nativeRVA=0x4A92830.
    // Evidence: evidence/renderstack-texture-lists-native.json.
    // The compiler emits the original .cctor from this initializer, preserving BeforeFieldInit.
    private static readonly Texture2DDescriptor None__BackingField = default;

    [Token(Token = "0x17000970")]
    public static Texture2DDescriptor None
    {
        [Token(Token = "0x6001AC5")]
        [Address(RVA = "0x4A92580", Offset = "0x4A90F80", VA = "0x184A92580")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001AC5 nativeRVA=0x4A92580.
            // Evidence: evidence/renderstack-texture-lists-native.json.
            return None__BackingField;
        }
    }

    [Token(Token = "0x17000971")]
    public bool IsValid
    {
        [Token(Token = "0x6001AC6")]
        [Address(RVA = "0x4A925F0", Offset = "0x4A90FF0", VA = "0x184A925F0")]
        get
        {
            // Reimplemented token=0x06001AC6 nativeRVA=0x4A925F0.
            // Evidence: evidence/renderstack-texture-lists-native.json.
            return Width > 0 && Height > 0 && MipCount > 0;
        }
    }

    [Token(Token = "0x6001AC4")]
    [Address(RVA = "0x4A92560", Offset = "0x4A90F60", VA = "0x184A92560")]
    private Texture2DDescriptor(int width, int height, GraphicsFormat format, int mipCount, bool isDataSRGB)
    {
        // Reimplemented token=0x06001AC4 nativeRVA=0x4A92560.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        Width = width;
        Height = height;
        Format = format;
        MipCount = mipCount;
        IsDataSRGB = isDataSRGB;
    }

    [Token(Token = "0x6001AC7")]
    [Address(RVA = "0x4A92610", Offset = "0x4A91010", VA = "0x184A92610")]
    public static Texture2DDescriptor From(Texture2D texture)
    {
        // Reimplemented token=0x06001AC7 nativeRVA=0x4A92610.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        return new Texture2DDescriptor(texture.width, texture.height, texture.graphicsFormat, texture.mipmapCount, texture.isDataSRGB);
    }

    [Token(Token = "0x6001AC8")]
    [Address(RVA = "0x4A926E0", Offset = "0x4A910E0", VA = "0x184A926E0", Slot = "4")]
    public bool Equals(Texture2DDescriptor other)
    {
        // Reimplemented token=0x06001AC8 nativeRVA=0x4A926E0.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        return Width == other.Width
            && Height == other.Height
            && Format == other.Format
            && MipCount == other.MipCount
            && IsDataSRGB == other.IsDataSRGB;
    }

    [Token(Token = "0x6001AC9")]
    [Address(RVA = "0x4A92720", Offset = "0x4A91120", VA = "0x184A92720", Slot = "0")]
    public override bool Equals(object obj)
    {
        // Reimplemented token=0x06001AC9 nativeRVA=0x4A92720.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        return obj is Texture2DDescriptor other && Equals(other);
    }

    [Token(Token = "0x6001ACA")]
    [Address(RVA = "0x4A92800", Offset = "0x4A91200", VA = "0x184A92800", Slot = "2")]
    public override int GetHashCode()
    {
        // Reimplemented token=0x06001ACA nativeRVA=0x4A92800.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        return unchecked(((((Width * 397) ^ Height) * 397 ^ (int)Format) * 397 ^ MipCount) * 397 ^ (IsDataSRGB ? 1 : 0));
    }
}
