// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using Newtonsoft.Json.Linq;

[Token(Token = "0x20006E9")]
public static class AppEnvironment
{
    [Token(Token = "0x400296F")]
    public const string DEFAULT_BACKEND_URL = "https://prod.escapefromtarkov.com";

    [Token(Token = "0x4002970")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly GitVersion GitVersion;

    [Token(Token = "0x4002971")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static string _cachedBackendUrl;

    [Token(Token = "0x4002972")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private static ApplicationConfig Config__BackingField;

    [Token(Token = "0x1700088A")]
    public static string BackendUrl
    {
        [Token(Token = "0x6003356")]
        [Address(RVA = "0x1C04760", Offset = "0x1C03160", VA = "0x181C04760")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003356 token=0x6003356 RVA=0x1C04760"); }
    }

    [Token(Token = "0x1700088B")]
    public static string BackendCacheDir
    {
        [Token(Token = "0x6003357")]
        [Address(RVA = "0x1C04B60", Offset = "0x1C03560", VA = "0x181C04B60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003357 token=0x6003357 RVA=0x1C04B60"); }
    }

    [Token(Token = "0x1700088C")]
    public static string ConfigFilePath
    {
        [Token(Token = "0x6003358")]
        [Address(RVA = "0x1C04BD0", Offset = "0x1C035D0", VA = "0x181C04BD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003358 token=0x6003358 RVA=0x1C04BD0"); }
    }

    [Token(Token = "0x1700088D")]
    public static ApplicationConfig Config
    {
        [Token(Token = "0x600335A")]
        [Address(RVA = "0x1C04D00", Offset = "0x1C03700", VA = "0x181C04D00")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600335A token=0x600335A RVA=0x1C04D00"); }
        [Token(Token = "0x6003359")]
        [Address(RVA = "0x1C04C40", Offset = "0x1C03640", VA = "0x181C04C40")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003359 token=0x6003359 RVA=0x1C04C40"); }
    }

    [Token(Token = "0x6003355")]
    [Address(RVA = "0x1C046A0", Offset = "0x1C030A0", VA = "0x181C046A0")]
    static AppEnvironment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003355 token=0x6003355 RVA=0x1C046A0");
    }

    [Token(Token = "0x600335B")]
    [Address(RVA = "0x1C04D60", Offset = "0x1C03760", VA = "0x181C04D60")]
    public static bool LoadApplicationConfig([Optional] ApplicationConfig @default)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600335B token=0x600335B RVA=0x1C04D60");
    }

    [Token(Token = "0x600335C")]
    [Address(RVA = "0x1C04F20", Offset = "0x1C03920", VA = "0x181C04F20")]
    private static string GetOrCreateConfigJson()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600335C token=0x600335C RVA=0x1C04F20");
    }

    [Token(Token = "0x600335D")]
    [Address(RVA = "0x1C05050", Offset = "0x1C03A50", VA = "0x181C05050")]
    private static void TrySetConfigValue(JObject jObject, string commandKey, string commandValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600335D token=0x600335D RVA=0x1C05050");
    }

    [Token(Token = "0x600335E")]
    [Address(RVA = "0x1C05400", Offset = "0x1C03E00", VA = "0x181C05400")]
    public static ApplicationConfig MergeConfigWith(CommandLine commandLine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600335E token=0x600335E RVA=0x1C05400");
    }
}
