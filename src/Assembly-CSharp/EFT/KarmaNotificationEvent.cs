// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001AC4")]
[Obfuscation(Exclude = true)]
public class KarmaNotificationEvent : SyncEventFromServer
{
    [Token(Token = "0x4009C55")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int PlayerRaidId__BackingField;

    [Token(Token = "0x4009C56")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private bool IsPositive__BackingField;

    [Token(Token = "0x170019E9")]
    public int PlayerRaidId
    {
        [Token(Token = "0x600AF65")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AF65 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidId__BackingField;
        }
        [Token(Token = "0x600AF66")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600AF66 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x170019EA")]
    public bool IsPositive
    {
        [Token(Token = "0x600AF67")]
        [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AF67 nativeRVA=0x804E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsPositive__BackingField;
        }
        [Token(Token = "0x600AF68")]
        [Address(RVA = "0x804E90", Offset = "0x803890", VA = "0x180804E90")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600AF68 nativeRVA=0x804E90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsPositive__BackingField = value;
        }
    }

    [Token(Token = "0x600AF69")]
    [Address(RVA = "0x804EA0", Offset = "0x8038A0", VA = "0x180804EA0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF69 token=0x600AF69 RVA=0x804EA0");
    }

    [Token(Token = "0x600AF6A")]
    [Address(RVA = "0x804EB0", Offset = "0x8038B0", VA = "0x180804EB0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF6A token=0x600AF6A RVA=0x804EB0");
    }

    [Token(Token = "0x600AF6B")]
    [Address(RVA = "0x804F30", Offset = "0x803930", VA = "0x180804F30", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF6B token=0x600AF6B RVA=0x804F30");
    }

    [Token(Token = "0x600AF6C")]
    [Address(RVA = "0x804FB0", Offset = "0x8039B0", VA = "0x180804FB0")]
    public static void Invoke(int playerId, bool isPositive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF6C token=0x600AF6C RVA=0x804FB0");
    }

    [Token(Token = "0x600AF6D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public KarmaNotificationEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF6D token=0x600AF6D RVA=0x6C2000");
    }
}
