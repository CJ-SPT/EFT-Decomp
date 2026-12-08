// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Interactive.Commands;

[Token(Token = "0x2003625")]
public sealed class TurnLightsCommand : Command<TurnLightsCommand.Data>
{
    [Token(Token = "0x2003626")]
    public struct Data
    {
        [Token(Token = "0x401153C")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private readonly bool IsOn__BackingField;

        [Token(Token = "0x17003666")]
        public readonly bool IsOn
        {
            [Token(Token = "0x6014C22")]
            [Address(RVA = "0xC80F80", Offset = "0xC7F980", VA = "0x180C80F80")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C22 token=0x6014C22 RVA=0xC80F80"); }
        }

        [Token(Token = "0x6014C23")]
        [Address(RVA = "0xF45640", Offset = "0xF44040", VA = "0x180F45640")]
        public Data(bool isOn)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C23 token=0x6014C23 RVA=0xF45640");
        }
    }

    [Token(Token = "0x401153B")]
    [FieldOffset(Offset = "0x18")]
    private readonly LampLights _lampLights;

    [Token(Token = "0x6014C20")]
    [Address(RVA = "0x14009D0", Offset = "0x13FF3D0", VA = "0x1814009D0")]
    public TurnLightsCommand(LampLights lampLights)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C20 token=0x6014C20 RVA=0x14009D0");
    }

    [Token(Token = "0x6014C21")]
    [Address(RVA = "0x1400A60", Offset = "0x13FF460", VA = "0x181400A60")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C21 token=0x6014C21 RVA=0x1400A60");
    }
}
