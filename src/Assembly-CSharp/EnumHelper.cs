// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x2000A13")]
public static class EnumHelper<T>
    where T : struct, Enum
{
    [Token(Token = "0x2000A14")]
    private sealed class EnumComparer : IComparer<T>
    {
        [Token(Token = "0x6004815")]
        public int Compare(T x, T y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004815 token=0x6004815 RVA=unavailable");
        }

        [Token(Token = "0x6004816")]
        public EnumComparer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004816 token=0x6004816 RVA=unavailable");
        }
    }

    [Token(Token = "0x2000A15")]
    private sealed class EnumEqualityComparer : IEqualityComparer<T>
    {
        [Token(Token = "0x6004817")]
        public bool Equals(T x, T y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004817 token=0x6004817 RVA=unavailable");
        }

        [Token(Token = "0x6004818")]
        public int GetHashCode(T obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004818 token=0x6004818 RVA=unavailable");
        }

        [Token(Token = "0x6004819")]
        public EnumEqualityComparer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004819 token=0x6004819 RVA=unavailable");
        }
    }

    [Token(Token = "0x4003C5F")]
    [FieldOffset(Offset = "0x0")]
    public static readonly Type Type;

    [Token(Token = "0x4003C60")]
    [FieldOffset(Offset = "0x0")]
    public static readonly ReadOnlyCollection<T> Values;

    [Token(Token = "0x4003C61")]
    [FieldOffset(Offset = "0x0")]
    public static readonly ReadOnlyCollection<string> Names;

    [Token(Token = "0x4003C62")]
    [FieldOffset(Offset = "0x0")]
    public static readonly int Count;

    [Token(Token = "0x4003C63")]
    [FieldOffset(Offset = "0x0")]
    public static readonly TypeCode TypeCode;

    [Token(Token = "0x4003C64")]
    [FieldOffset(Offset = "0x0")]
    public static readonly IComparer<T> Comparer;

    [Token(Token = "0x4003C65")]
    [FieldOffset(Offset = "0x0")]
    public static readonly IEqualityComparer<T> EqualityComparer;

    [Token(Token = "0x4003C66")]
    [FieldOffset(Offset = "0x0")]
    private static string[] _localizationKeys;

    [Token(Token = "0x4003C67")]
    [FieldOffset(Offset = "0x0")]
    private static string[] _serializationNames;

    [Token(Token = "0x4003C68")]
    [FieldOffset(Offset = "0x0")]
    private static Dictionary<string, T> _nameValueMap;

    [Token(Token = "0x4003C69")]
    [FieldOffset(Offset = "0x0")]
    private static Dictionary<T, string> _valueNameMap;

    [Token(Token = "0x4003C6A")]
    [FieldOffset(Offset = "0x0")]
    public static readonly int ByteLength;

    [Token(Token = "0x4003C6B")]
    [FieldOffset(Offset = "0x0")]
    private static readonly long _minValue;

    [Token(Token = "0x17000B32")]
    private static string[] SerializationNames
    {
        [Token(Token = "0x60047FC")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047FC token=0x60047FC RVA=unavailable"); }
    }

    [Token(Token = "0x17000B33")]
    private static IReadOnlyDictionary<string, T> NameToValueMap
    {
        [Token(Token = "0x60047FD")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047FD token=0x60047FD RVA=unavailable"); }
    }

    [Token(Token = "0x17000B34")]
    private static IReadOnlyDictionary<T, string> ValueToNameMap
    {
        [Token(Token = "0x60047FE")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047FE token=0x60047FE RVA=unavailable"); }
    }

    [Token(Token = "0x60047F9")]
    static EnumHelper()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047F9 token=0x60047F9 RVA=unavailable");
    }

    [Token(Token = "0x60047FA")]
    public static long ToSerializationValue(T enumValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047FA token=0x60047FA RVA=unavailable");
    }

    [Token(Token = "0x60047FB")]
    public static T FromSerializationValue(long encryptedValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047FB token=0x60047FB RVA=unavailable");
    }

    [Token(Token = "0x60047FF")]
    public static int IndexOf(T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047FF token=0x60047FF RVA=unavailable");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6004800")]
    public static byte GetByteFromValue(T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004800 token=0x6004800 RVA=unavailable");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6004801")]
    public static short GetShortFromValue(T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004801 token=0x6004801 RVA=unavailable");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6004802")]
    public static int GetIntFromValue(T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004802 token=0x6004802 RVA=unavailable");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6004803")]
    public static long GetLongFromValue(T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004803 token=0x6004803 RVA=unavailable");
    }

    [Token(Token = "0x6004804")]
    public static T GetValue(int integer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004804 token=0x6004804 RVA=unavailable");
    }

    [Token(Token = "0x6004805")]
    public static Dictionary<T, TValue> GetDictWith<TValue>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004805 token=0x6004805 RVA=unavailable");
    }

    [Token(Token = "0x6004806")]
    public static bool TryDeserializeValue(string name, out T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004806 token=0x6004806 RVA=unavailable");
    }

    [Token(Token = "0x6004807")]
    public static string GetName(T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004807 token=0x6004807 RVA=unavailable");
    }

    [Token(Token = "0x6004808")]
    public static string GetJsonName(T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004808 token=0x6004808 RVA=unavailable");
    }

    [Token(Token = "0x6004809")]
    public static string GetLocalizationKey(T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004809 token=0x6004809 RVA=unavailable");
    }

    [Token(Token = "0x600480A")]
    public static IReadOnlyList<string> GetLocalizedNames()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600480A token=0x600480A RVA=unavailable");
    }

    [Token(Token = "0x600480B")]
    public static string SerializeValue(T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600480B token=0x600480B RVA=unavailable");
    }

    [Token(Token = "0x600480C")]
    public static bool HasFlag(T value, T flag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600480C token=0x600480C RVA=unavailable");
    }

    [Token(Token = "0x600480D")]
    public static void AddFlag(ref T currentFlags, T flagToAdd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600480D token=0x600480D RVA=unavailable");
    }

    [Token(Token = "0x600480E")]
    public static void RemoveFlag(ref T currentFlags, T flagToRemove)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600480E token=0x600480E RVA=unavailable");
    }

    [Token(Token = "0x600480F")]
    public static bool IsDefined(T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600480F token=0x600480F RVA=unavailable");
    }

    [Token(Token = "0x6004810")]
    [CanBeNull]
    private static TAttribute GetAttributeOfValue<TAttribute>([NotNull] string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004810 token=0x6004810 RVA=unavailable");
    }

    [Token(Token = "0x6004811")]
    private static void InitNameToValueMap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004811 token=0x6004811 RVA=unavailable");
    }

    [Token(Token = "0x6004812")]
    private static void InitValueToNameMap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004812 token=0x6004812 RVA=unavailable");
    }

    [Token(Token = "0x6004813")]
    private static ArgumentException IncorrectTypeCodeException()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004813 token=0x6004813 RVA=unavailable");
    }

    [Token(Token = "0x6004814")]
    public static bool TryGetValueByName(string name, out T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004814 token=0x6004814 RVA=unavailable");
    }
}
