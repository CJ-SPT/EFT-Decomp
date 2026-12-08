// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029EB")]
public class SpectatorBlindnessCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x20029EC")]
    public struct BurnEyesEntry
    {
        [Token(Token = "0x400E7DF")]
        [FieldOffset(Offset = "0x0")]
        public Vector3 Position;

        [Token(Token = "0x400E7E0")]
        [FieldOffset(Offset = "0xC")]
        public float DistanceStrength;

        [Token(Token = "0x400E7E1")]
        [FieldOffset(Offset = "0x10")]
        public float ElapsedTime;

        [Token(Token = "0x400E7E2")]
        [FieldOffset(Offset = "0x14")]
        public bool HasScreenUv;

        [Token(Token = "0x400E7E3")]
        [FieldOffset(Offset = "0x18")]
        public Vector2 ScreenUv;
    }

    [Token(Token = "0x20029ED")]
    public struct StunEntry
    {
        [Token(Token = "0x400E7E4")]
        [FieldOffset(Offset = "0x0")]
        public int EffectId;

        [Token(Token = "0x400E7E5")]
        [FieldOffset(Offset = "0x4")]
        public float Strength;

        [Token(Token = "0x400E7E6")]
        [FieldOffset(Offset = "0x8")]
        public float BuildUpTime;

        [Token(Token = "0x400E7E7")]
        [FieldOffset(Offset = "0xC")]
        public float WorkTime;

        [Token(Token = "0x400E7E8")]
        [FieldOffset(Offset = "0x10")]
        public float WholeTime;
    }

    [Token(Token = "0x400E7DD")]
    [FieldOffset(Offset = "0x10")]
    public BurnEyesEntry[] Burns;

    [Token(Token = "0x400E7DE")]
    [FieldOffset(Offset = "0x18")]
    public StunEntry[] Stuns;

    [Token(Token = "0x170027A8")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010590")]
        [Address(RVA = "0xF14630", Offset = "0xF13030", VA = "0x180F14630", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010590 token=0x6010590 RVA=0xF14630"); }
    }

    [Token(Token = "0x6010591")]
    [Address(RVA = "0xF14640", Offset = "0xF13040", VA = "0x180F14640")]
    public static SpectatorBlindnessCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010591 token=0x6010591 RVA=0xF14640");
    }

    [Token(Token = "0x6010592")]
    [Address(RVA = "0xF14790", Offset = "0xF13190", VA = "0x180F14790", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010592 token=0x6010592 RVA=0xF14790");
    }

    [Token(Token = "0x6010593")]
    [Address(RVA = "0xF149B0", Offset = "0xF133B0", VA = "0x180F149B0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010593 token=0x6010593 RVA=0xF149B0");
    }

    [Token(Token = "0x6010594")]
    [Address(RVA = "0xF14F20", Offset = "0xF13920", VA = "0x180F14F20", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010594 token=0x6010594 RVA=0xF14F20");
    }

    [Token(Token = "0x6010595")]
    [Address(RVA = "0xF15470", Offset = "0xF13E70", VA = "0x180F15470", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010595 token=0x6010595 RVA=0xF15470");
    }

    [Token(Token = "0x6010596")]
    [Address(RVA = "0xF15590", Offset = "0xF13F90", VA = "0x180F15590")]
    public SpectatorBlindnessCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010596 token=0x6010596 RVA=0xF15590");
    }
}
