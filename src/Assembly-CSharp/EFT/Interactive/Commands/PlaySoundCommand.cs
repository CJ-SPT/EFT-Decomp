// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive.Commands;

[Token(Token = "0x200361E")]
public sealed class PlaySoundCommand : Command<PlaySoundCommand.Data>
{
    [Token(Token = "0x200361F")]
    public readonly struct Data
    {
        [Token(Token = "0x4011534")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private readonly AudioClip Clip__BackingField;

        [Token(Token = "0x4011535")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private readonly bool IsLoop__BackingField;

        [Token(Token = "0x17003663")]
        public AudioClip Clip
        {
            [Token(Token = "0x6014C14")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C14 token=0x6014C14 RVA=0x9B4CF0"); }
        }

        [Token(Token = "0x17003664")]
        public bool IsLoop
        {
            [Token(Token = "0x6014C15")]
            [Address(RVA = "0x1044D00", Offset = "0x1043700", VA = "0x181044D00")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C15 token=0x6014C15 RVA=0x1044D00"); }
        }

        [Token(Token = "0x6014C13")]
        [Address(RVA = "0x819810", Offset = "0x818210", VA = "0x180819810")]
        public Data(AudioClip clip, bool isLoop)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C13 token=0x6014C13 RVA=0x819810");
        }
    }

    [Token(Token = "0x4011533")]
    [FieldOffset(Offset = "0x30")]
    private readonly LampSound _lampSound;

    [Token(Token = "0x6014C11")]
    [Address(RVA = "0x1400390", Offset = "0x13FED90", VA = "0x181400390")]
    public PlaySoundCommand(LampSound lampSound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C11 token=0x6014C11 RVA=0x1400390");
    }

    [Token(Token = "0x6014C12")]
    [Address(RVA = "0x1400420", Offset = "0x13FEE20", VA = "0x181400420")]
    public void Execute(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C12 token=0x6014C12 RVA=0x1400420");
    }
}
