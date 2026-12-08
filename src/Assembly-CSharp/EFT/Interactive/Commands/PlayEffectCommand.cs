// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive.Commands;

[Token(Token = "0x200361B")]
public sealed class PlayEffectCommand : Command<PlayEffectCommand.Data>
{
    [Token(Token = "0x200361C")]
    public readonly struct Data
    {
        [Token(Token = "0x4011530")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private readonly string Key__BackingField;

        [Token(Token = "0x4011531")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private readonly Vector3 Direction__BackingField;

        [Token(Token = "0x17003661")]
        public string Key
        {
            [Token(Token = "0x6014C0D")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C0D token=0x6014C0D RVA=0x9B4CF0"); }
        }

        [Token(Token = "0x17003662")]
        public Vector3 Direction
        {
            [Token(Token = "0x6014C0E")]
            [Address(RVA = "0x14001B0", Offset = "0x13FEBB0", VA = "0x1814001B0")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C0E token=0x6014C0E RVA=0x14001B0"); }
        }

        [Token(Token = "0x6014C0C")]
        [Address(RVA = "0x1400140", Offset = "0x13FEB40", VA = "0x181400140")]
        public Data(string key, Vector3 direction)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C0C token=0x6014C0C RVA=0x1400140");
        }
    }

    [Token(Token = "0x401152F")]
    [FieldOffset(Offset = "0x38")]
    private readonly LampController _lampController;

    [Token(Token = "0x6014C0A")]
    [Address(RVA = "0x13FFF10", Offset = "0x13FE910", VA = "0x1813FFF10")]
    public PlayEffectCommand(LampController lampController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C0A token=0x6014C0A RVA=0x13FFF10");
    }

    [Token(Token = "0x6014C0B")]
    [Address(RVA = "0x13FFFA0", Offset = "0x13FE9A0", VA = "0x1813FFFA0")]
    public void Execute(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C0B token=0x6014C0B RVA=0x13FFFA0");
    }
}
