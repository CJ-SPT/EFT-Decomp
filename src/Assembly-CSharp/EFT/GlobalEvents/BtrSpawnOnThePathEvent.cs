// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GlobalEvents;

[Token(Token = "0x200328B")]
[Obfuscation(Exclude = true)]
public class BtrSpawnOnThePathEvent : SyncEventFromServer
{
    [Token(Token = "0x4010579")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Vector3 Position__BackingField;

    [Token(Token = "0x401057A")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private Quaternion Rotation__BackingField;

    [Token(Token = "0x401057B")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private int PlayerRaidId__BackingField;

    [Token(Token = "0x17003140")]
    public Vector3 Position
    {
        [Token(Token = "0x60132D0")]
        [Address(RVA = "0xE833D0", Offset = "0xE81DD0", VA = "0x180E833D0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132D0 token=0x60132D0 RVA=0xE833D0"); }
        [Token(Token = "0x60132D1")]
        [Address(RVA = "0xE833F0", Offset = "0xE81DF0", VA = "0x180E833F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132D1 token=0x60132D1 RVA=0xE833F0"); }
    }

    [Token(Token = "0x17003141")]
    public Quaternion Rotation
    {
        [Token(Token = "0x60132D2")]
        [Address(RVA = "0x121F870", Offset = "0x121E270", VA = "0x18121F870")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132D2 token=0x60132D2 RVA=0x121F870"); }
        [Token(Token = "0x60132D3")]
        [Address(RVA = "0x121F880", Offset = "0x121E280", VA = "0x18121F880")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132D3 token=0x60132D3 RVA=0x121F880"); }
    }

    [Token(Token = "0x17003142")]
    public int PlayerRaidId
    {
        [Token(Token = "0x60132D4")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060132D4 nativeRVA=0x70EAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidId__BackingField;
        }
        [Token(Token = "0x60132D5")]
        [Address(RVA = "0x75CC70", Offset = "0x75B670", VA = "0x18075CC70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060132D5 nativeRVA=0x75CC70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x60132D6")]
    [Address(RVA = "0x121F890", Offset = "0x121E290", VA = "0x18121F890")]
    public void Invoke(Vector3 position, Quaternion rotation, int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132D6 token=0x60132D6 RVA=0x121F890");
    }

    [Token(Token = "0x60132D7")]
    [Address(RVA = "0x121F8B0", Offset = "0x121E2B0", VA = "0x18121F8B0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132D7 token=0x60132D7 RVA=0x121F8B0");
    }

    [Token(Token = "0x60132D8")]
    [Address(RVA = "0x121FA70", Offset = "0x121E470", VA = "0x18121FA70", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132D8 token=0x60132D8 RVA=0x121FA70");
    }

    [Token(Token = "0x60132D9")]
    [Address(RVA = "0x121FB20", Offset = "0x121E520", VA = "0x18121FB20", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132D9 token=0x60132D9 RVA=0x121FB20");
    }

    [Token(Token = "0x60132DA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BtrSpawnOnThePathEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132DA token=0x60132DA RVA=0x6C2000");
    }
}
