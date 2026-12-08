// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x200327A")]
[Obfuscation(Exclude = true)]
public sealed class TransitInteractionEvent : SyncEventFromServer
{
    [Token(Token = "0x200327B")]
    public enum EType
    {
        [Token(Token = "0x401055A")]
        Show,

        [Token(Token = "0x401055B")]
        Hide,

        [Token(Token = "0x401055C")]
        CheckAccess,

        [Token(Token = "0x401055D")]
        InactivePoint,

        [Token(Token = "0x401055E")]
        Confirm,

        [Token(Token = "0x401055F")]
        TransitInitialRequirementsFailed,

        [Token(Token = "0x4010560")]
        OverGroupSize,
    }

    [Token(Token = "0x4010556")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int PlayerRaidId__BackingField;

    [Token(Token = "0x4010557")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private int PointId__BackingField;

    [Token(Token = "0x4010558")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private EType Type__BackingField;

    [Token(Token = "0x17003131")]
    public int PlayerRaidId
    {
        [Token(Token = "0x6013273")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013273 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidId__BackingField;
        }
        [Token(Token = "0x6013274")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013274 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x17003132")]
    public int PointId
    {
        [Token(Token = "0x6013275")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013275 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PointId__BackingField;
        }
        [Token(Token = "0x6013276")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013276 nativeRVA=0x7DDD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PointId__BackingField = value;
        }
    }

    [Token(Token = "0x17003133")]
    public EType Type
    {
        [Token(Token = "0x6013277")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013277 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Type__BackingField;
        }
        [Token(Token = "0x6013278")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013278 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Type__BackingField = value;
        }
    }

    [Token(Token = "0x6013279")]
    [Address(RVA = "0x121D030", Offset = "0x121BA30", VA = "0x18121D030")]
    public void Invoke(int playerId, int pointId, EType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013279 token=0x6013279 RVA=0x121D030");
    }

    [Token(Token = "0x601327A")]
    [Address(RVA = "0x121D050", Offset = "0x121BA50", VA = "0x18121D050", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601327A token=0x601327A RVA=0x121D050");
    }

    [Token(Token = "0x601327B")]
    [Address(RVA = "0x121D100", Offset = "0x121BB00", VA = "0x18121D100", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601327B token=0x601327B RVA=0x121D100");
    }

    [Token(Token = "0x601327C")]
    [Address(RVA = "0x121D1B0", Offset = "0x121BBB0", VA = "0x18121D1B0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601327C token=0x601327C RVA=0x121D1B0");
    }

    [Token(Token = "0x601327D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TransitInteractionEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601327D token=0x601327D RVA=0x6C2000");
    }
}
