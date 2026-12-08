// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using CommonAssets.Scripts.Audio.RadioSystem;
using Il2CppDummyDll;

namespace EFT.GlobalEvents.AudioEvents;

[Token(Token = "0x20032E0")]
[Obfuscation(Exclude = true)]
public class RadioStationsSyncEvent : SyncEventFromServer
{
    [Token(Token = "0x4010632")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int PlayerRaidId__BackingField;

    [Token(Token = "0x4010633")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private List<BroadcastDataPacket> BroadcastData__BackingField;

    [Token(Token = "0x170031AD")]
    public int PlayerRaidId
    {
        [Token(Token = "0x60134A3")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060134A3 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidId__BackingField;
        }
        [Token(Token = "0x60134A4")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060134A4 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x170031AE")]
    public List<BroadcastDataPacket> BroadcastData
    {
        [Token(Token = "0x60134A5")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060134A5 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BroadcastData__BackingField;
        }
        [Token(Token = "0x60134A6")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134A6 token=0x60134A6 RVA=0x710A20"); }
    }

    [Token(Token = "0x60134A7")]
    [Address(RVA = "0x1227130", Offset = "0x1225B30", VA = "0x181227130")]
    public void Invoke(int playerRaidId, List<BroadcastDataPacket> broadcastData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134A7 token=0x60134A7 RVA=0x1227130");
    }

    [Token(Token = "0x60134A8")]
    [Address(RVA = "0x1227380", Offset = "0x1225D80", VA = "0x181227380", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134A8 token=0x60134A8 RVA=0x1227380");
    }

    [Token(Token = "0x60134A9")]
    [Address(RVA = "0x1227800", Offset = "0x1226200", VA = "0x181227800", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134A9 token=0x60134A9 RVA=0x1227800");
    }

    [Token(Token = "0x60134AA")]
    [Address(RVA = "0x1227C40", Offset = "0x1226640", VA = "0x181227C40", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134AA token=0x60134AA RVA=0x1227C40");
    }

    [Token(Token = "0x60134AB")]
    [Address(RVA = "0x1227CA0", Offset = "0x12266A0", VA = "0x181227CA0")]
    public RadioStationsSyncEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134AB token=0x60134AB RVA=0x1227CA0");
    }
}
