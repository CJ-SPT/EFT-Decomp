// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032C7")]
public class SyncSpectatingTargetInfoEvent : SyncEventFromServer
{
    [Token(Token = "0x40105F3")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int PlayerRaidID__BackingField;

    [Token(Token = "0x40105F4")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private int SpectateTargetRaidID__BackingField;

    [Token(Token = "0x40105F5")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private EBodyPart BodyPart__BackingField;

    [Token(Token = "0x40105F6")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float NormalizedHealthValue__BackingField;

    [Token(Token = "0x17003183")]
    public int PlayerRaidID
    {
        [Token(Token = "0x60133FE")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060133FE nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidID__BackingField;
        }
        [Token(Token = "0x60133FF")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060133FF nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidID__BackingField = value;
        }
    }

    [Token(Token = "0x17003184")]
    public int SpectateTargetRaidID
    {
        [Token(Token = "0x6013400")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013400 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpectateTargetRaidID__BackingField;
        }
        [Token(Token = "0x6013401")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013401 nativeRVA=0x7DDD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SpectateTargetRaidID__BackingField = value;
        }
    }

    [Token(Token = "0x17003185")]
    public EBodyPart BodyPart
    {
        [Token(Token = "0x6013402")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013402 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BodyPart__BackingField;
        }
        [Token(Token = "0x6013403")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013403 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BodyPart__BackingField = value;
        }
    }

    [Token(Token = "0x17003186")]
    public float NormalizedHealthValue
    {
        [Token(Token = "0x6013404")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013404 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NormalizedHealthValue__BackingField;
        }
        [Token(Token = "0x6013405")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013405 nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.NormalizedHealthValue__BackingField = value;
        }
    }

    [Token(Token = "0x6013406")]
    [Address(RVA = "0x1225250", Offset = "0x1223C50", VA = "0x181225250")]
    public void Invoke(int playerRaidId, int spectateTargetRaidID, EBodyPart bodyPart, float normalizedHealth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013406 token=0x6013406 RVA=0x1225250");
    }

    [Token(Token = "0x6013407")]
    [Address(RVA = "0x1225270", Offset = "0x1223C70", VA = "0x181225270", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013407 token=0x6013407 RVA=0x1225270");
    }

    [Token(Token = "0x6013408")]
    [Address(RVA = "0x1225340", Offset = "0x1223D40", VA = "0x181225340", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013408 token=0x6013408 RVA=0x1225340");
    }

    [Token(Token = "0x6013409")]
    [Address(RVA = "0x1225400", Offset = "0x1223E00", VA = "0x181225400", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013409 token=0x6013409 RVA=0x1225400");
    }

    [Token(Token = "0x601340A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SyncSpectatingTargetInfoEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601340A token=0x601340A RVA=0x6C2000");
    }
}
