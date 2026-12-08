// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x200071C")]
public struct SendRequest
{
    [Token(Token = "0x4002A79")]
    [FieldOffset(Offset = "0x0")]
    public string Url;

    [Token(Token = "0x4002A7A")]
    [FieldOffset(Offset = "0x8")]
    public bool UseCache;

    [Token(Token = "0x4002A7B")]
    [FieldOffset(Offset = "0x10")]
    public object DefaultObjectInCaseOfCache;

    [Token(Token = "0x4002A7C")]
    [FieldOffset(Offset = "0x18")]
    public string CacheId;

    [Token(Token = "0x4002A7D")]
    [FieldOffset(Offset = "0x20")]
    public bool RunInMainThread;

    [Token(Token = "0x4002A7E")]
    [FieldOffset(Offset = "0x21")]
    public bool ParseInBackground;

    [Token(Token = "0x4002A7F")]
    [FieldOffset(Offset = "0x24")]
    public int TimeoutSeconds;

    [Token(Token = "0x4002A80")]
    [FieldOffset(Offset = "0x28")]
    public byte? Retries;

    [Token(Token = "0x4002A81")]
    [FieldOffset(Offset = "0x2C")]
    public ERequestHandlingMode HandlingMode;

    [Token(Token = "0x4002A82")]
    [FieldOffset(Offset = "0x30")]
    public string Method;

    [Token(Token = "0x4002A83")]
    [FieldOffset(Offset = "0x38")]
    public bool RequireResponse;

    [Token(Token = "0x4002A84")]
    [FieldOffset(Offset = "0x39")]
    public bool IgnoreResponseBody;

    [Token(Token = "0x4002A85")]
    [FieldOffset(Offset = "0x3A")]
    public bool CompleteOnConfirm;

    [Token(Token = "0x4002A86")]
    [FieldOffset(Offset = "0x40")]
    public Dictionary<string, string> Headers;

    [Token(Token = "0x4002A87")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private object Params__BackingField;

    [Token(Token = "0x4002A88")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static readonly int DefaultTimeoutSeconds__BackingField;

    [Token(Token = "0x4002A89")]
    [FieldOffset(Offset = "0x4")]
    [CompilerGenerated]
    private static int FirstCycleDelaySeconds__BackingField;

    [Token(Token = "0x4002A8A")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private static int SecondCycleDelaySeconds__BackingField;

    [Token(Token = "0x4002A8B")]
    [FieldOffset(Offset = "0xC")]
    [CompilerGenerated]
    private static int NextCycleDelaySeconds__BackingField;

    [Token(Token = "0x4002A8C")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private static int AdditionalRandomDelaySeconds__BackingField;

    [Token(Token = "0x4002A8D")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private static byte DefaultRetries__BackingField;

    [Token(Token = "0x4002A8E")]
    [FieldOffset(Offset = "0x15")]
    [CompilerGenerated]
    private static byte MaximumRetries__BackingField;

    [Token(Token = "0x170008B8")]
    public object Params
    {
        [Token(Token = "0x6003459")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003459 token=0x6003459 RVA=0x718780"); }
        [Token(Token = "0x600345A")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600345A token=0x600345A RVA=0x718790"); }
    }

    [Token(Token = "0x170008B9")]
    public static int DefaultTimeoutSeconds
    {
        [Token(Token = "0x600345B")]
        [Address(RVA = "0x1C1DD70", Offset = "0x1C1C770", VA = "0x181C1DD70")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600345B token=0x600345B RVA=0x1C1DD70"); }
    }

    [Token(Token = "0x170008BA")]
    public static byte? NoRetries
    {
        [Token(Token = "0x600345C")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600345C token=0x600345C RVA=0x6C36F0"); }
    }

    [Token(Token = "0x170008BB")]
    public static int FirstCycleDelaySeconds
    {
        [Token(Token = "0x600345D")]
        [Address(RVA = "0x1C1DDD0", Offset = "0x1C1C7D0", VA = "0x181C1DDD0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600345D token=0x600345D RVA=0x1C1DDD0"); }
        [Token(Token = "0x600345E")]
        [Address(RVA = "0x1C1DE30", Offset = "0x1C1C830", VA = "0x181C1DE30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600345E token=0x600345E RVA=0x1C1DE30"); }
    }

    [Token(Token = "0x170008BC")]
    public static int SecondCycleDelaySeconds
    {
        [Token(Token = "0x600345F")]
        [Address(RVA = "0x1C1DE90", Offset = "0x1C1C890", VA = "0x181C1DE90")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600345F token=0x600345F RVA=0x1C1DE90"); }
        [Token(Token = "0x6003460")]
        [Address(RVA = "0x1C1DEF0", Offset = "0x1C1C8F0", VA = "0x181C1DEF0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003460 token=0x6003460 RVA=0x1C1DEF0"); }
    }

    [Token(Token = "0x170008BD")]
    public static int NextCycleDelaySeconds
    {
        [Token(Token = "0x6003461")]
        [Address(RVA = "0x1C1DF50", Offset = "0x1C1C950", VA = "0x181C1DF50")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003461 token=0x6003461 RVA=0x1C1DF50"); }
        [Token(Token = "0x6003462")]
        [Address(RVA = "0x1C1DFB0", Offset = "0x1C1C9B0", VA = "0x181C1DFB0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003462 token=0x6003462 RVA=0x1C1DFB0"); }
    }

    [Token(Token = "0x170008BE")]
    public static int AdditionalRandomDelaySeconds
    {
        [Token(Token = "0x6003463")]
        [Address(RVA = "0x1C1E010", Offset = "0x1C1CA10", VA = "0x181C1E010")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003463 token=0x6003463 RVA=0x1C1E010"); }
        [Token(Token = "0x6003464")]
        [Address(RVA = "0x1C1E070", Offset = "0x1C1CA70", VA = "0x181C1E070")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003464 token=0x6003464 RVA=0x1C1E070"); }
    }

    [Token(Token = "0x170008BF")]
    public static byte DefaultRetries
    {
        [Token(Token = "0x6003465")]
        [Address(RVA = "0x1C1E0D0", Offset = "0x1C1CAD0", VA = "0x181C1E0D0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003465 token=0x6003465 RVA=0x1C1E0D0"); }
        [Token(Token = "0x6003466")]
        [Address(RVA = "0x1C1E130", Offset = "0x1C1CB30", VA = "0x181C1E130")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003466 token=0x6003466 RVA=0x1C1E130"); }
    }

    [Token(Token = "0x170008C0")]
    public static byte MaximumRetries
    {
        [Token(Token = "0x6003467")]
        [Address(RVA = "0x1C1E190", Offset = "0x1C1CB90", VA = "0x181C1E190")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003467 token=0x6003467 RVA=0x1C1E190"); }
        [Token(Token = "0x6003468")]
        [Address(RVA = "0x1C1E1F0", Offset = "0x1C1CBF0", VA = "0x181C1E1F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003468 token=0x6003468 RVA=0x1C1E1F0"); }
    }

    [Token(Token = "0x6003469")]
    [Address(RVA = "0x1C1E250", Offset = "0x1C1CC50", VA = "0x181C1E250")]
    static SendRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003469 token=0x6003469 RVA=0x1C1E250");
    }
}
