// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Airdrop;
using Il2CppDummyDll;

namespace EFT.SynchronizableObjects;

[Token(Token = "0x20027D5")]
public sealed class ClientSynchronizableObjectLogicProcessor : SynchronizableObjectLogicProcessor
{
    [Token(Token = "0x400DED8")]
    [FieldOffset(Offset = "0x48")]
    public ServerAirdropManager ServerAirdropManager;

    [Token(Token = "0x600F897")]
    [Address(RVA = "0xE4F690", Offset = "0xE4E090", VA = "0x180E4F690")]
    public void ProcessSyncObjectPackets(List<SynchronizableObjectPacket> synchronizableObjectPackets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F897 token=0x600F897 RVA=0xE4F690");
    }

    [Token(Token = "0x600F898")]
    [Address(RVA = "0xE4FC60", Offset = "0xE4E660", VA = "0x180E4FC60")]
    private void RemoveOutdatedObjects(List<SynchronizableObjectPacket> synchronizableObjectPackets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F898 token=0x600F898 RVA=0xE4FC60");
    }

    [Token(Token = "0x600F899")]
    [Address(RVA = "0xE4FDD0", Offset = "0xE4E7D0", VA = "0x180E4FDD0")]
    private SynchronizableObject TryTakeActiveObject(int objectID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F899 token=0x600F899 RVA=0xE4FDD0");
    }

    [Token(Token = "0x600F89A")]
    [Address(RVA = "0xE50060", Offset = "0xE4EA60", VA = "0x180E50060")]
    public ClientSynchronizableObjectLogicProcessor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F89A token=0x600F89A RVA=0xE50060");
    }
}
