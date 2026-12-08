// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A30")]
public abstract class BaseObservedPlayerListMessage<T> : SortedList<byte, T>, ISerializableMessage
    where T : ISerializableMessage
{
    [Token(Token = "0x601074F")]
    protected BaseObservedPlayerListMessage(int capacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601074F token=0x601074F RVA=unavailable");
    }

    [Token(Token = "0x6010750")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010750 token=0x6010750 RVA=unavailable");
    }

    [Token(Token = "0x6010751")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010751 token=0x6010751 RVA=unavailable");
    }

    [Token(Token = "0x6010752")]
    public virtual void WriteFields(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010752 token=0x6010752 RVA=unavailable");
    }

    [Token(Token = "0x6010753")]
    public void WriteCount(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010753 token=0x6010753 RVA=unavailable");
    }

    [Token(Token = "0x6010754")]
    public void WriteCount(NetworkWriter writer, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010754 token=0x6010754 RVA=unavailable");
    }

    [Token(Token = "0x6010755")]
    public void WriterIndex(NetworkWriter writer, byte value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010755 token=0x6010755 RVA=unavailable");
    }

    [Token(Token = "0x6010756")]
    public virtual void WriterValue(NetworkWriter writer, T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010756 token=0x6010756 RVA=unavailable");
    }

    [Token(Token = "0x6010757")]
    public virtual void ReadFields(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010757 token=0x6010757 RVA=unavailable");
    }

    [Token(Token = "0x6010758")]
    public int ReadCount(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010758 token=0x6010758 RVA=unavailable");
    }

    [Token(Token = "0x6010759")]
    public byte ReadIndex(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010759 token=0x6010759 RVA=unavailable");
    }

    [Token(Token = "0x601075A")]
    public virtual T ReadValue(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601075A token=0x601075A RVA=unavailable");
    }

    [Token(Token = "0x601075B")]
    public abstract T CreateInstanceValue();
}
