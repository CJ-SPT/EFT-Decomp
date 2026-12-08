// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Microsoft.Extensions.Logging;

namespace EFT;

[Token(Token = "0x2001D80")]
public sealed class ClientLogConfiguration : LogConfiguration
{
    [Token(Token = "0x400ACCA")]
    [FieldOffset(Offset = "0x0")]
    private static readonly string aiDataName;

    [Token(Token = "0x400ACCB")]
    [FieldOffset(Offset = "0x38")]
    private readonly GlobalLogger _errors;

    [Token(Token = "0x400ACCC")]
    [FieldOffset(Offset = "0x40")]
    private readonly GlobalLogger _output;

    [Token(Token = "0x400ACCD")]
    [FieldOffset(Offset = "0x48")]
    private readonly GlobalLogger _aiErrors;

    [Token(Token = "0x600C202")]
    [Address(RVA = "0x97EFE0", Offset = "0x97D9E0", VA = "0x18097EFE0")]
    public ClientLogConfiguration(bool ignoreErrors = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C202 token=0x600C202 RVA=0x97EFE0");
    }

    [Token(Token = "0x600C203")]
    [Address(RVA = "0x97F730", Offset = "0x97E130", VA = "0x18097F730", Slot = "5")]
    public override void GlobalLog(string sourceLogger, LogLevel logLevel, string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C203 token=0x600C203 RVA=0x97F730");
    }

    [Token(Token = "0x600C204")]
    [Address(RVA = "0x97F800", Offset = "0x97E200", VA = "0x18097F800")]
    static ClientLogConfiguration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C204 token=0x600C204 RVA=0x97F800");
    }
}
