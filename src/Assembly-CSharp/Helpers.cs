// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000CE3")]
public class Helpers
{
    [Token(Token = "0x2000CE4")]
    public enum HintAlignment
    {
        [Token(Token = "0x4004C8A")]
        Left,

        [Token(Token = "0x4004C8B")]
        Rigth,
    }

    [Token(Token = "0x2000CE5")]
    private enum Languages
    {
        [Token(Token = "0x4004C8D")]
        Any,

        [Token(Token = "0x4004C8E")]
        En,

        [Token(Token = "0x4004C8F")]
        Ru,
    }

    [Token(Token = "0x60058D6")]
    [Address(RVA = "0x1F310C0", Offset = "0x1F2FAC0", VA = "0x181F310C0")]
    public static string SeparateNumericString(string str)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058D6 token=0x60058D6 RVA=0x1F310C0");
    }

    [Token(Token = "0x60058D7")]
    [Address(RVA = "0x1F31230", Offset = "0x1F2FC30", VA = "0x181F31230")]
    public static string KFormat(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058D7 token=0x60058D7 RVA=0x1F31230");
    }

    [Token(Token = "0x60058D8")]
    [Address(RVA = "0x1F31330", Offset = "0x1F2FD30", VA = "0x181F31330")]
    public static string GetTag(string tag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058D8 token=0x60058D8 RVA=0x1F31330");
    }

    [Token(Token = "0x60058D9")]
    [Address(RVA = "0x1F31390", Offset = "0x1F2FD90", VA = "0x181F31390")]
    public static Color GetTagColor(string tag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058D9 token=0x60058D9 RVA=0x1F31390");
    }

    [Token(Token = "0x60058DA")]
    [Address(RVA = "0x1F31880", Offset = "0x1F30280", VA = "0x181F31880")]
    public static string GetTagHexColor(string tag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058DA token=0x60058DA RVA=0x1F31880");
    }

    [Token(Token = "0x60058DB")]
    [Address(RVA = "0x1F31A30", Offset = "0x1F30430", VA = "0x181F31A30")]
    public static Color HexToColor(string hexColor, float alpha = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058DB token=0x60058DB RVA=0x1F31A30");
    }

    [Token(Token = "0x60058DC")]
    [Address(RVA = "0x1F31DF0", Offset = "0x1F307F0", VA = "0x181F31DF0")]
    public static string ColoredTag(string tag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058DC token=0x60058DC RVA=0x1F31DF0");
    }

    [Token(Token = "0x60058DD")]
    [Address(RVA = "0x1F32050", Offset = "0x1F30A50", VA = "0x181F32050")]
    public static string ColoredLog(object obj, string color = "#00FF00")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058DD token=0x60058DD RVA=0x1F32050");
    }

    [Token(Token = "0x60058DE")]
    [Address(RVA = "0x1F32170", Offset = "0x1F30B70", VA = "0x181F32170")]
    public static void Hint(
        Rect onHoverRect,
        string hint,
        GUIStyle style,
        HintAlignment alignment = HintAlignment.Left,
        float xOffset = 0f,
        float yOffset = 0f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058DE token=0x60058DE RVA=0x1F32170");
    }

    [Token(Token = "0x60058DF")]
    [Address(RVA = "0x1F32310", Offset = "0x1F30D10", VA = "0x181F32310")]
    public static void HintList(
        Rect onHoverRect,
        List<string> list,
        GUIStyle style,
        bool left = false,
        float xOffset = 0f,
        float yOffset = 0f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058DF token=0x60058DF RVA=0x1F32310");
    }

    [Token(Token = "0x60058E0")]
    [Address(RVA = "0x1F32410", Offset = "0x1F30E10", VA = "0x181F32410")]
    public static string ColoredText(object text, string color = "#FFFFFF")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058E0 token=0x60058E0 RVA=0x1F32410");
    }

    [Token(Token = "0x60058E1")]
    [Address(RVA = "0x1F32530", Offset = "0x1F30F30", VA = "0x181F32530")]
    public static string HexOnly(string str)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058E1 token=0x60058E1 RVA=0x1F32530");
    }

    [Token(Token = "0x60058E2")]
    [Address(RVA = "0x1F32650", Offset = "0x1F31050", VA = "0x181F32650")]
    public static string FixedNickname(string editableName, string currentName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058E2 token=0x60058E2 RVA=0x1F32650");
    }

    [Token(Token = "0x60058E3")]
    [Address(RVA = "0x1F32870", Offset = "0x1F31270", VA = "0x181F32870")]
    private static Languages WordLanguage(string s)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058E3 token=0x60058E3 RVA=0x1F32870");
    }

    [Token(Token = "0x60058E4")]
    [Address(RVA = "0x1F32900", Offset = "0x1F31300", VA = "0x181F32900")]
    public static bool IsPositionInsideCollider(Collider collider, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058E4 token=0x60058E4 RVA=0x1F32900");
    }

    [Token(Token = "0x60058E5")]
    [Address(RVA = "0x1F32A60", Offset = "0x1F31460", VA = "0x181F32A60")]
    public static bool IsPositionIdentical(Vector3 posA, Vector3 posB, float epsilon = 1.1754944E-38f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058E5 token=0x60058E5 RVA=0x1F32A60");
    }

    [Token(Token = "0x60058E6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public Helpers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058E6 token=0x60058E6 RVA=0x6C2000");
    }
}
