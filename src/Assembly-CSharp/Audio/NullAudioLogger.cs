// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Audio;

[Token(Token = "0x20010C2")]
public class NullAudioLogger : IAudioLogger
{
    [Token(Token = "0x4006764")]
    [FieldOffset(Offset = "0x0")]
    private static IAudioLogger _instance;

    [Token(Token = "0x170010D3")]
    public static IAudioLogger Instance
    {
        [Token(Token = "0x6006EA3")]
        [Address(RVA = "0x21AB530", Offset = "0x21A9F30", VA = "0x1821AB530")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EA3 token=0x6006EA3 RVA=0x21AB530"); }
    }

    [Token(Token = "0x6006EA4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private NullAudioLogger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EA4 token=0x6006EA4 RVA=0x6C2000");
    }

    [Token(Token = "0x6006EA5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public void Log(EAudioLogLevel level, string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EA5 token=0x6006EA5 RVA=0x6C2000");
    }

    [Token(Token = "0x6006EA6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void SetLogLevel(EAudioLogLevel levelMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EA6 token=0x6006EA6 RVA=0x6C2000");
    }

    [Token(Token = "0x6006EA7")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "6")]
    public EAudioLogLevel GetCurrentLogLevelMask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EA7 token=0x6006EA7 RVA=0x6C36F0");
    }
}
