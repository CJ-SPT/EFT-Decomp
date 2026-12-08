// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x200327C")]
[Obfuscation(Exclude = true)]
public sealed class TransitMessagesEvent : SyncEventFromServer
{
    [Token(Token = "0x200327D")]
    public enum EType
    {
        [Token(Token = "0x4010563")]
        NonAllTeammates,

        [Token(Token = "0x4010564")]
        NonReady,
    }

    [Token(Token = "0x4010561")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Dictionary<int, EType> Messages__BackingField;

    [Token(Token = "0x17003134")]
    public Dictionary<int, EType> Messages
    {
        [Token(Token = "0x601327E")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601327E nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Messages__BackingField;
        }
        [Token(Token = "0x601327F")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601327F token=0x601327F RVA=0x759C30"); }
    }

    [Token(Token = "0x6013280")]
    [Address(RVA = "0x121D1C0", Offset = "0x121BBC0", VA = "0x18121D1C0")]
    public void Invoke(Dictionary<int, EType> messages)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013280 token=0x6013280 RVA=0x121D1C0");
    }

    [Token(Token = "0x6013281")]
    [Address(RVA = "0x121D220", Offset = "0x121BC20", VA = "0x18121D220", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013281 token=0x6013281 RVA=0x121D220");
    }

    [Token(Token = "0x6013282")]
    [Address(RVA = "0x121D5C0", Offset = "0x121BFC0", VA = "0x18121D5C0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013282 token=0x6013282 RVA=0x121D5C0");
    }

    [Token(Token = "0x6013283")]
    [Address(RVA = "0x121D840", Offset = "0x121C240", VA = "0x18121D840", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013283 token=0x6013283 RVA=0x121D840");
    }

    [Token(Token = "0x6013284")]
    [Address(RVA = "0x121D890", Offset = "0x121C290", VA = "0x18121D890")]
    public TransitMessagesEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013284 token=0x6013284 RVA=0x121D890");
    }
}
