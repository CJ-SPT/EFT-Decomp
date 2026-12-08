// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032C3")]
public class StartSpectatingForTeammateEvent : SyncEventFromServer
{
    [Token(Token = "0x20032C4")]
    public struct SpectatingTeammateInfo
    {
        [Token(Token = "0x40105EC")]
        [FieldOffset(Offset = "0x0")]
        public int RaidID;

        [Token(Token = "0x40105ED")]
        [FieldOffset(Offset = "0x8")]
        public string NickName;

        [Token(Token = "0x40105EE")]
        [FieldOffset(Offset = "0x10")]
        public EMemberCategory SelectedMemberCategory;

        [Token(Token = "0x40105EF")]
        [FieldOffset(Offset = "0x14")]
        public int PrestigeLevel;

        [Token(Token = "0x40105F0")]
        [FieldOffset(Offset = "0x18")]
        public Dictionary<EBodyPart, float> NormalizedHealthDict;

        [Token(Token = "0x60133EF")]
        [Address(RVA = "0x1225000", Offset = "0x1223A00", VA = "0x181225000")]
        public SpectatingTeammateInfo(
            int raidID,
            string nickName,
            EMemberCategory selectedMemberCategory,
            int prestigeLevel,
            Dictionary<EBodyPart, float> normalizedHealthDict
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133EF token=0x60133EF RVA=0x1225000");
        }
    }

    [Token(Token = "0x40105E9")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int PlayerRaidID__BackingField;

    [Token(Token = "0x40105EA")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private int CurrentSpectatingTeammateRaidID__BackingField;

    [Token(Token = "0x40105EB")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private SpectatingTeammateInfo[] PlayerTeammatesInfo__BackingField;

    [Token(Token = "0x1700317E")]
    public int PlayerRaidID
    {
        [Token(Token = "0x60133E4")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060133E4 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidID__BackingField;
        }
        [Token(Token = "0x60133E5")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060133E5 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidID__BackingField = value;
        }
    }

    [Token(Token = "0x1700317F")]
    public int CurrentSpectatingTeammateRaidID
    {
        [Token(Token = "0x60133E6")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060133E6 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentSpectatingTeammateRaidID__BackingField;
        }
        [Token(Token = "0x60133E7")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060133E7 nativeRVA=0x7DDD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentSpectatingTeammateRaidID__BackingField = value;
        }
    }

    [Token(Token = "0x17003180")]
    public SpectatingTeammateInfo[] PlayerTeammatesInfo
    {
        [Token(Token = "0x60133E8")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060133E8 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerTeammatesInfo__BackingField;
        }
        [Token(Token = "0x60133E9")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133E9 token=0x60133E9 RVA=0x710A20"); }
    }

    [Token(Token = "0x60133EA")]
    [Address(RVA = "0x1223B20", Offset = "0x1222520", VA = "0x181223B20")]
    public void Invoke(int playerRaidId, int currentSpectatingIndex, SpectatingTeammateInfo[] playerTeammatesInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133EA token=0x60133EA RVA=0x1223B20");
    }

    [Token(Token = "0x60133EB")]
    [Address(RVA = "0x1224750", Offset = "0x1223150", VA = "0x181224750", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133EB token=0x60133EB RVA=0x1224750");
    }

    [Token(Token = "0x60133EC")]
    [Address(RVA = "0x1224B50", Offset = "0x1223550", VA = "0x181224B50", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133EC token=0x60133EC RVA=0x1224B50");
    }

    [Token(Token = "0x60133ED")]
    [Address(RVA = "0x1224F30", Offset = "0x1223930", VA = "0x181224F30", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133ED token=0x60133ED RVA=0x1224F30");
    }

    [Token(Token = "0x60133EE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public StartSpectatingForTeammateEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133EE token=0x60133EE RVA=0x6C2000");
    }
}
