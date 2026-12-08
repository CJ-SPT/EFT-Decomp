// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Interactive.Commands;

[Token(Token = "0x2003621")]
public sealed class ProcessTurnOnFlickeringCommand : Command<ProcessTurnOnFlickeringCommand.Data>
{
    [Token(Token = "0x2003622")]
    public struct Data
    {
        [Token(Token = "0x4011538")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private readonly float Intensity__BackingField;

        [Token(Token = "0x17003665")]
        public readonly float Intensity
        {
            [Token(Token = "0x6014C1A")]
            [Address(RVA = "0xEAEAF0", Offset = "0xEAD4F0", VA = "0x180EAEAF0")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C1A token=0x6014C1A RVA=0xEAEAF0"); }
        }

        [Token(Token = "0x6014C1B")]
        [Address(RVA = "0xEAEB00", Offset = "0xEAD500", VA = "0x180EAEB00")]
        public Data(float intensity)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C1B token=0x6014C1B RVA=0xEAEB00");
        }
    }

    [Token(Token = "0x4011537")]
    [FieldOffset(Offset = "0x20")]
    private readonly LampSound _lampSound;

    [Token(Token = "0x6014C18")]
    [Address(RVA = "0x14006A0", Offset = "0x13FF0A0", VA = "0x1814006A0")]
    public ProcessTurnOnFlickeringCommand(LampSound lampSound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C18 token=0x6014C18 RVA=0x14006A0");
    }

    [Token(Token = "0x6014C19")]
    [Address(RVA = "0x1400730", Offset = "0x13FF130", VA = "0x181400730")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C19 token=0x6014C19 RVA=0x1400730");
    }
}
