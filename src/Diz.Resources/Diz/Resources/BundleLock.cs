// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Diz.Resources;

[Token(Token = "0x2000007")]
public sealed class BundleLock : IBundleLock
{
    [Token(Token = "0x4000002")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private int MaxConcurrentOperations__BackingField;

    [Token(Token = "0x4000003")]
    [FieldOffset(Offset = "0x14")]
    private int _counter;

    [Token(Token = "0x17000005")]
    public int MaxConcurrentOperations
    {
        [Token(Token = "0x6000009")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x804E20"); }
        [Token(Token = "0x600000A")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=0x6C2010"); }
    }

    [Token(Token = "0x17000006")]
    public bool IsLocked
    {
        [Token(Token = "0x600000C")]
        [Address(RVA = "0x2811610", Offset = "0x2810010", VA = "0x182811610", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=0x2811610"); }
    }

    [Token(Token = "0x600000B")]
    [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
    public BundleLock(int maxConcurrentOperations)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x6C2010");
    }

    [Token(Token = "0x600000D")]
    [Address(RVA = "0x2811620", Offset = "0x2810020", VA = "0x182811620", Slot = "5")]
    public void Lock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=0x2811620");
    }

    [Token(Token = "0x600000E")]
    [Address(RVA = "0x2811630", Offset = "0x2810030", VA = "0x182811630", Slot = "6")]
    public void Unlock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=0x2811630");
    }
}
