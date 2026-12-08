// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032A7")]
[Obfuscation(Exclude = true)]
public sealed class HalloweenSyncExitsEvent : SyncEventFromServer
{
    [Token(Token = "0x40105A9")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string ExitName__BackingField;

    [Token(Token = "0x1700314F")]
    public string ExitName
    {
        [Token(Token = "0x6013331")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013331 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExitName__BackingField;
        }
        [Token(Token = "0x6013332")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013332 token=0x6013332 RVA=0x759C30"); }
    }

    [Token(Token = "0x6013333")]
    [Address(RVA = "0x121D1C0", Offset = "0x121BBC0", VA = "0x18121D1C0")]
    public void Invoke(string exitName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013333 token=0x6013333 RVA=0x121D1C0");
    }

    [Token(Token = "0x6013334")]
    [Address(RVA = "0x12219C0", Offset = "0x12203C0", VA = "0x1812219C0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013334 token=0x6013334 RVA=0x12219C0");
    }

    [Token(Token = "0x6013335")]
    [Address(RVA = "0x1221A20", Offset = "0x1220420", VA = "0x181221A20", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013335 token=0x6013335 RVA=0x1221A20");
    }

    [Token(Token = "0x6013336")]
    [Address(RVA = "0xA46840", Offset = "0xA45240", VA = "0x180A46840", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013336 token=0x6013336 RVA=0xA46840");
    }

    [Token(Token = "0x6013337")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public HalloweenSyncExitsEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013337 token=0x6013337 RVA=0x6C2000");
    }
}
