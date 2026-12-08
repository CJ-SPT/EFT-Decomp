// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

[Serializable]
[Token(Token = "0x200000D")]
public class LoggingRule
{
    [Token(Token = "0x4000030")]
    [FieldOffset(Offset = "0x10")]
    public string fileName;

    [Token(Token = "0x4000031")]
    [FieldOffset(Offset = "0x18")]
    public LogConfigurationScriptableObject.ELogLevel minLevel;

    [Token(Token = "0x17000008")]
    [JsonIgnore]
    public LogLevel LogLevel
    {
        [Token(Token = "0x600004B")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004B token=0x600004B RVA=0x78F5F0"); }
    }

    [Token(Token = "0x600004C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LoggingRule()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004C token=0x600004C RVA=0x6C2000");
    }
}
