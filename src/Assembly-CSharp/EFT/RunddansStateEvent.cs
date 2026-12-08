// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001D2C")]
[Obfuscation(Exclude = true)]
public sealed class RunddansStateEvent : SyncEventFromServer
{
    [Token(Token = "0x400AB36")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int PlayerRaidId__BackingField;

    [Token(Token = "0x400AB37")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Dictionary<int, EventObject.EState> Objects__BackingField;

    [Token(Token = "0x17001CB8")]
    public int PlayerRaidId
    {
        [Token(Token = "0x600C03A")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C03A nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidId__BackingField;
        }
        [Token(Token = "0x600C03B")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600C03B nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x17001CB9")]
    public Dictionary<int, EventObject.EState> Objects
    {
        [Token(Token = "0x600C03C")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C03C nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Objects__BackingField;
        }
        [Token(Token = "0x600C03D")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C03D token=0x600C03D RVA=0x710A20"); }
    }

    [Token(Token = "0x600C03E")]
    [Address(RVA = "0x9599F0", Offset = "0x9583F0", VA = "0x1809599F0")]
    public void Invoke(int playerId, Dictionary<int, EventObject> objects)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C03E token=0x600C03E RVA=0x9599F0");
    }

    [Token(Token = "0x600C03F")]
    [Address(RVA = "0x959CE0", Offset = "0x9586E0", VA = "0x180959CE0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C03F token=0x600C03F RVA=0x959CE0");
    }

    [Token(Token = "0x600C040")]
    [Address(RVA = "0x95A0A0", Offset = "0x958AA0", VA = "0x18095A0A0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C040 token=0x600C040 RVA=0x95A0A0");
    }

    [Token(Token = "0x600C041")]
    [Address(RVA = "0x95A340", Offset = "0x958D40", VA = "0x18095A340", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C041 token=0x600C041 RVA=0x95A340");
    }

    [Token(Token = "0x600C042")]
    [Address(RVA = "0x95A3A0", Offset = "0x958DA0", VA = "0x18095A3A0")]
    public RunddansStateEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C042 token=0x600C042 RVA=0x95A3A0");
    }
}
