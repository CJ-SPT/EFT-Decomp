// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001D5A")]
public static class PrefsUtils
{
    [Token(Token = "0x400ABFF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static bool _resetRequired;

    [Token(Token = "0x400AC00")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static string _profileId;

    [Token(Token = "0x400AC01")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static readonly List<string> _resettableKeys;

    [Token(Token = "0x400AC02")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static readonly HashSet<string> _legacyGlobalKeysToPreserveOnReset;

    [Token(Token = "0x600C106")]
    [Address(RVA = "0x96ABE0", Offset = "0x9695E0", VA = "0x18096ABE0")]
    public static void Init(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C106 token=0x600C106 RVA=0x96ABE0");
    }

    [Token(Token = "0x600C107")]
    [Address(RVA = "0x96AF00", Offset = "0x969900", VA = "0x18096AF00")]
    public static void RegisterKeyToReset(string key, bool preserveLegacyGlobalKey = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C107 token=0x600C107 RVA=0x96AF00");
    }

    [Token(Token = "0x600C108")]
    [Address(RVA = "0x96B090", Offset = "0x969A90", VA = "0x18096B090")]
    public static void ResetPrefs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C108 token=0x600C108 RVA=0x96B090");
    }

    [Token(Token = "0x600C109")]
    [Address(RVA = "0x96B0F0", Offset = "0x969AF0", VA = "0x18096B0F0")]
    public static int GetInt(string variable, int defaultValue = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C109 token=0x600C109 RVA=0x96B0F0");
    }

    [Token(Token = "0x600C10A")]
    [Address(RVA = "0x96B100", Offset = "0x969B00", VA = "0x18096B100")]
    public static int GetIntForProfile(string variable, int defaultValue = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C10A token=0x600C10A RVA=0x96B100");
    }

    [Token(Token = "0x600C10B")]
    [Address(RVA = "0x96B170", Offset = "0x969B70", VA = "0x18096B170")]
    public static bool GetBool(string variable, bool defaultValue = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C10B token=0x600C10B RVA=0x96B170");
    }

    [Token(Token = "0x600C10C")]
    [Address(RVA = "0x96B190", Offset = "0x969B90", VA = "0x18096B190")]
    public static void SetInt(string variable, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C10C token=0x600C10C RVA=0x96B190");
    }

    [Token(Token = "0x600C10D")]
    [Address(RVA = "0x96B1E0", Offset = "0x969BE0", VA = "0x18096B1E0")]
    public static string GetString(string variable, [Optional] string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C10D token=0x600C10D RVA=0x96B1E0");
    }

    [Token(Token = "0x600C10E")]
    [Address(RVA = "0x96B1F0", Offset = "0x969BF0", VA = "0x18096B1F0")]
    public static void SetString(string variable, string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C10E token=0x600C10E RVA=0x96B1F0");
    }

    [Token(Token = "0x600C10F")]
    [Address(RVA = "0x96B240", Offset = "0x969C40", VA = "0x18096B240")]
    public static void SetIntForProfile(string variable, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C10F token=0x600C10F RVA=0x96B240");
    }

    [Token(Token = "0x600C110")]
    [Address(RVA = "0x96B2F0", Offset = "0x969CF0", VA = "0x18096B2F0")]
    public static void SetBoolForProfile(string variable, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C110 token=0x600C110 RVA=0x96B2F0");
    }

    [Token(Token = "0x600C111")]
    [Address(RVA = "0x96B360", Offset = "0x969D60", VA = "0x18096B360")]
    public static bool GetBoolForProfile(string variable, bool defaultValue = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C111 token=0x600C111 RVA=0x96B360");
    }

    [Token(Token = "0x600C112")]
    [Address(RVA = "0x96B3D0", Offset = "0x969DD0", VA = "0x18096B3D0")]
    public static void SetStringForProfile(string variable, string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C112 token=0x600C112 RVA=0x96B3D0");
    }

    [Token(Token = "0x600C113")]
    [Address(RVA = "0x96B480", Offset = "0x969E80", VA = "0x18096B480")]
    public static string GetStringForProfile(string variable, [Optional] string defaultValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C113 token=0x600C113 RVA=0x96B480");
    }

    [Token(Token = "0x600C114")]
    [Address(RVA = "0x96B4F0", Offset = "0x969EF0", VA = "0x18096B4F0")]
    public static bool HasKeyForProfile(string variable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C114 token=0x600C114 RVA=0x96B4F0");
    }

    [Token(Token = "0x600C115")]
    [Address(RVA = "0x96B550", Offset = "0x969F50", VA = "0x18096B550")]
    public static void SetBool(string variable, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C115 token=0x600C115 RVA=0x96B550");
    }

    [Token(Token = "0x600C116")]
    [Address(RVA = "0x96B5F0", Offset = "0x969FF0", VA = "0x18096B5F0")]
    private static string GetKeyForProfile(string variable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C116 token=0x600C116 RVA=0x96B5F0");
    }

    [Token(Token = "0x600C117")]
    [Address(RVA = "0x96B6F0", Offset = "0x96A0F0", VA = "0x18096B6F0")]
    static PrefsUtils()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C117 token=0x600C117 RVA=0x96B6F0");
    }
}
