// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using EFT.Vaulting;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A01")]
public class VaultingCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E81F")]
    [FieldOffset(Offset = "0x10")]
    public Vector3 VaultingPoint;

    [Token(Token = "0x400E820")]
    [FieldOffset(Offset = "0x1C")]
    public EVaultingStrategy VaultingStrategy;

    [Token(Token = "0x400E821")]
    [FieldOffset(Offset = "0x20")]
    public float VaultingSpeed;

    [Token(Token = "0x400E822")]
    [FieldOffset(Offset = "0x24")]
    public float VaultingHeight;

    [Token(Token = "0x400E823")]
    [FieldOffset(Offset = "0x28")]
    public float VaultingLength;

    [Token(Token = "0x400E824")]
    [FieldOffset(Offset = "0x2C")]
    public float BehindObstacleRatio;

    [Token(Token = "0x400E825")]
    [FieldOffset(Offset = "0x30")]
    public float AbsoluteForwardVelocity;

    [Token(Token = "0x170027BD")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010612")]
        [Address(RVA = "0xF18230", Offset = "0xF16C30", VA = "0x180F18230", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010612 token=0x6010612 RVA=0xF18230"); }
    }

    [Token(Token = "0x6010611")]
    [Address(RVA = "0xF181F0", Offset = "0xF16BF0", VA = "0x180F181F0")]
    public static VaultingCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010611 token=0x6010611 RVA=0xF181F0");
    }

    [Token(Token = "0x6010613")]
    [Address(RVA = "0xF18240", Offset = "0xF16C40", VA = "0x180F18240", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010613 token=0x6010613 RVA=0xF18240");
    }

    [Token(Token = "0x6010614")]
    [Address(RVA = "0xF184A0", Offset = "0xF16EA0", VA = "0x180F184A0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010614 token=0x6010614 RVA=0xF184A0");
    }

    [Token(Token = "0x6010615")]
    [Address(RVA = "0xF18650", Offset = "0xF17050", VA = "0x180F18650", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010615 token=0x6010615 RVA=0xF18650");
    }

    [Token(Token = "0x6010616")]
    [Address(RVA = "0xF186E0", Offset = "0xF170E0", VA = "0x180F186E0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010616 token=0x6010616 RVA=0xF186E0");
    }

    [Token(Token = "0x6010617")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public VaultingCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010617 token=0x6010617 RVA=0x6C2000");
    }
}
