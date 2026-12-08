// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.SynchronizableObjects;

[Token(Token = "0x20027DF")]
public sealed class TripwireManager : IDisposable
{
    [Token(Token = "0x20027E0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [Token(Token = "0x400DEF9")]
        [FieldOffset(Offset = "0x10")]
        public int objectId;

        [Token(Token = "0x600F8DD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8DD token=0x600F8DD RVA=0x6C2000");
        }

        [Token(Token = "0x600F8DE")]
        [Address(RVA = "0xE53890", Offset = "0xE52290", VA = "0x180E53890")]
        internal bool _003CGetTripwireById_003Eb__0(TripwireSynchronizableObject tripwire)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8DE token=0x600F8DE RVA=0xE53890");
        }
    }

    [Token(Token = "0x20027E1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x400DEFA")]
        [FieldOffset(Offset = "0x10")]
        public int netId;

        [Token(Token = "0x600F8DF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8DF token=0x600F8DF RVA=0x6C2000");
        }

        [Token(Token = "0x600F8E0")]
        [Address(RVA = "0xE538B0", Offset = "0xE522B0", VA = "0x180E538B0")]
        internal bool _003CTriggerTripwireByHit_003Eb__0(TripwireSynchronizableObject foundTripwire)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8E0 token=0x600F8E0 RVA=0xE538B0");
        }
    }

    [Token(Token = "0x400DEF7")]
    [FieldOffset(Offset = "0x10")]
    private List<TripwireSynchronizableObject> _tripwires;

    [Token(Token = "0x400DEF8")]
    [FieldOffset(Offset = "0x18")]
    private ISyncEnvironment _gameWorld;

    [Token(Token = "0x600F8D7")]
    [Address(RVA = "0xE53140", Offset = "0xE51B40", VA = "0x180E53140")]
    public TripwireManager(ISyncEnvironment gameWorld)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8D7 token=0x600F8D7 RVA=0xE53140");
    }

    [Token(Token = "0x600F8D8")]
    [Address(RVA = "0xE53260", Offset = "0xE51C60", VA = "0x180E53260")]
    public void AddTripwire(TripwireSynchronizableObject tripwire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8D8 token=0x600F8D8 RVA=0xE53260");
    }

    [Token(Token = "0x600F8D9")]
    [Address(RVA = "0xE53300", Offset = "0xE51D00", VA = "0x180E53300")]
    public void RemoveTripwire(TripwireSynchronizableObject tripwire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8D9 token=0x600F8D9 RVA=0xE53300");
    }

    [Token(Token = "0x600F8DA")]
    [Address(RVA = "0xE53360", Offset = "0xE51D60", VA = "0x180E53360")]
    public TripwireSynchronizableObject GetTripwireById(int objectId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8DA token=0x600F8DA RVA=0xE53360");
    }

    [Token(Token = "0x600F8DB")]
    [Address(RVA = "0xE53430", Offset = "0xE51E30", VA = "0x180E53430")]
    public void TriggerTripwireByHit(int netId, IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8DB token=0x600F8DB RVA=0xE53430");
    }

    [Token(Token = "0x600F8DC")]
    [Address(RVA = "0xE53820", Offset = "0xE52220", VA = "0x180E53820", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8DC token=0x600F8DC RVA=0xE53820");
    }
}
