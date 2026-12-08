// MIXED SOURCE: marked bodies are reimplemented; remaining concrete bodies explicitly throw.
// Original Token/Address/FieldOffset metadata and unrecovered declarations are retained.
// Per-member evidence: .source-status.json and .unrecovered-methods.json.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x200088A")]
public struct IntVec2
{
    [Token(Token = "0x4003187")]
    [FieldOffset(Offset = "0x0")]
    public int X;

    [Token(Token = "0x4003188")]
    [FieldOffset(Offset = "0x4")]
    public int Y;

    [Token(Token = "0x170009C5")]
    public float Length
    {
        [Token(Token = "0x6003C82")]
        [Address(RVA = "0x1CCB5D0", Offset = "0x1CC9FD0", VA = "0x181CCB5D0")]
        get
        {
            // Reimplemented token=0x06003C82 nativeRVA=0x1CCB5D0.
            // Evidence: evidence/intvec2-native.json.
            return (float)Math.Sqrt(unchecked(X * X + Y * Y));
        }
    }

    [Token(Token = "0x6003C75")]
    [Address(RVA = "0x1CCB380", Offset = "0x1CC9D80", VA = "0x181CCB380")]
    public static float Distance(IntVec2 a, IntVec2 b)
    {
        // Reimplemented token=0x06003C75 nativeRVA=0x1CCB380.
        // Evidence: evidence/intvec2-native.json.
        int x = unchecked(a.X - b.X);
        int y = unchecked(a.Y - b.Y);
        return (float)Math.Sqrt(unchecked(x * x + y * y));
    }

    [Token(Token = "0x6003C76")]
    [Address(RVA = "0x1CCB430", Offset = "0x1CC9E30", VA = "0x181CCB430")]
    public static IntVec2 operator +(IntVec2 a, IntVec2 b)
    {
        // Reimplemented token=0x06003C76 nativeRVA=0x1CCB430.
        // Evidence: evidence/intvec2-native.json.
        return new IntVec2(unchecked(a.X + b.X), unchecked(a.Y + b.Y));
    }

    [Token(Token = "0x6003C77")]
    [Address(RVA = "0x1CCB450", Offset = "0x1CC9E50", VA = "0x181CCB450")]
    public static IntVec2 operator -(IntVec2 a, IntVec2 b)
    {
        // Reimplemented token=0x06003C77 nativeRVA=0x1CCB450.
        // Evidence: evidence/intvec2-native.json.
        return new IntVec2(unchecked(a.X - b.X), unchecked(a.Y - b.Y));
    }

    [Token(Token = "0x6003C78")]
    [Address(RVA = "0x1CCB470", Offset = "0x1CC9E70", VA = "0x181CCB470")]
    public static IntVec2 operator -(IntVec2 a)
    {
        // Reimplemented token=0x06003C78 nativeRVA=0x1CCB470.
        // Evidence: evidence/intvec2-native.json.
        return new IntVec2(unchecked(-a.X), unchecked(-a.Y));
    }

    [Token(Token = "0x6003C79")]
    [Address(RVA = "0x1CCB490", Offset = "0x1CC9E90", VA = "0x181CCB490")]
    public static IntVec2 operator *(IntVec2 a, float d)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C79 token=0x6003C79 RVA=0x1CCB490");
    }

    [Token(Token = "0x6003C7A")]
    [Address(RVA = "0x1CCB4C0", Offset = "0x1CC9EC0", VA = "0x181CCB4C0")]
    public static IntVec2 operator *(IntVec2 a, int d)
    {
        // Reimplemented token=0x06003C7A nativeRVA=0x1CCB4C0.
        // Evidence: evidence/intvec2-native.json.
        return new IntVec2(unchecked(a.X * d), unchecked(a.Y * d));
    }

    [Token(Token = "0x6003C7B")]
    [Address(RVA = "0x1CCB4E0", Offset = "0x1CC9EE0", VA = "0x181CCB4E0")]
    public static IntVec2 operator *(float d, IntVec2 a)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C7B token=0x6003C7B RVA=0x1CCB4E0");
    }

    [Token(Token = "0x6003C7C")]
    [Address(RVA = "0x1CCB510", Offset = "0x1CC9F10", VA = "0x181CCB510")]
    public static IntVec2 operator *(int d, IntVec2 a)
    {
        // Reimplemented token=0x06003C7C nativeRVA=0x1CCB510.
        // Evidence: evidence/intvec2-native.json.
        return new IntVec2(unchecked(d * a.X), unchecked(d * a.Y));
    }

    [Token(Token = "0x6003C7D")]
    [Address(RVA = "0x1CCB530", Offset = "0x1CC9F30", VA = "0x181CCB530")]
    public static IntVec2 operator *(IntVec2 a, IntVec2 b)
    {
        // Reimplemented token=0x06003C7D nativeRVA=0x1CCB530.
        // Evidence: evidence/intvec2-native.json.
        return new IntVec2(unchecked(a.X * b.X), unchecked(a.Y * b.Y));
    }

    [Token(Token = "0x6003C7E")]
    [Address(RVA = "0x1CCB550", Offset = "0x1CC9F50", VA = "0x181CCB550")]
    public static IntVec2 operator /(IntVec2 a, float d)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C7E token=0x6003C7E RVA=0x1CCB550");
    }

    [Token(Token = "0x6003C7F")]
    [Address(RVA = "0x1CCB580", Offset = "0x1CC9F80", VA = "0x181CCB580")]
    public static IntVec2 operator /(IntVec2 a, int d)
    {
        // Reimplemented token=0x06003C7F nativeRVA=0x1CCB580.
        // Evidence: evidence/intvec2-native.json.
        return new IntVec2(a.X / d, a.Y / d);
    }

    [Token(Token = "0x6003C80")]
    [Address(RVA = "0xC34850", Offset = "0xC33250", VA = "0x180C34850")]
    public static bool operator ==(IntVec2 lhs, IntVec2 rhs)
    {
        // Reimplemented token=0x06003C80 nativeRVA=0xC34850.
        // Evidence: evidence/intvec2-native.json.
        return lhs.X == rhs.X && lhs.Y == rhs.Y;
    }

    [Token(Token = "0x6003C81")]
    [Address(RVA = "0x1CCB5B0", Offset = "0x1CC9FB0", VA = "0x181CCB5B0")]
    public static bool operator !=(IntVec2 lhs, IntVec2 rhs)
    {
        // Reimplemented token=0x06003C81 nativeRVA=0x1CCB5B0.
        // Evidence: evidence/intvec2-native.json.
        return lhs.X != rhs.X || lhs.Y != rhs.Y;
    }

    [Token(Token = "0x6003C83")]
    [Address(RVA = "0x6C2020", Offset = "0x6C0A20", VA = "0x1806C2020")]
    public IntVec2(int x, int y)
    {
        // Reimplemented token=0x06003C83 nativeRVA=0x6C2020.
        // Evidence: evidence/inventory-methods-native.json.
        X = x;
        Y = y;
    }

    [Token(Token = "0x6003C84")]
    [Address(RVA = "0x1CCB660", Offset = "0x1CCA060", VA = "0x181CCB660", Slot = "0")]
    public override bool Equals([CanBeNull] object other)
    {
        // Reimplemented token=0x06003C84 nativeRVA=0x1CCB660.
        // Evidence: evidence/intvec2-native.json.
        return other is IntVec2 value && X == value.X && Y == value.Y;
    }

    [Token(Token = "0x6003C85")]
    [Address(RVA = "0x1CCB6F0", Offset = "0x1CCA0F0", VA = "0x181CCB6F0", Slot = "2")]
    public override int GetHashCode()
    {
        // Reimplemented token=0x06003C85 nativeRVA=0x1CCB6F0.
        // Evidence: evidence/intvec2-native.json.
        return X ^ (Y << 2);
    }

    [Token(Token = "0x6003C86")]
    [Address(RVA = "0x1CCB700", Offset = "0x1CCA100", VA = "0x181CCB700", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C86 token=0x6003C86 RVA=0x1CCB700");
    }

    [Token(Token = "0x6003C87")]
    [Address(RVA = "0x1CCB7C0", Offset = "0x1CCA1C0", VA = "0x181CCB7C0")]
    public string ToString(string format)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C87 token=0x6003C87 RVA=0x1CCB7C0");
    }

    [Token(Token = "0x6003C88")]
    [Address(RVA = "0x1CCB880", Offset = "0x1CCA280", VA = "0x181CCB880")]
    public static implicit operator Vector2(IntVec2 intVec2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C88 token=0x6003C88 RVA=0x1CCB880");
    }
}
