// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT.Interactive;
using Il2CppDummyDll;
using JsonType;

namespace EFT.GlobalEvents;

[Token(Token = "0x2003279")]
[Obfuscation(Exclude = true)]
public sealed class TransitInitEvent : SyncEventFromServer
{
    [Token(Token = "0x4010551")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int PlayerRaidId__BackingField;

    [Token(Token = "0x4010552")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Dictionary<int, LocationSettings.Location.TransitParameters> Points__BackingField;

    [Token(Token = "0x4010553")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Dictionary<int, bool> CompletedQuestRequirementMetByPointId__BackingField;

    [Token(Token = "0x4010554")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private ushort TransitionCount__BackingField;

    [Token(Token = "0x4010555")]
    [FieldOffset(Offset = "0x32")]
    [CompilerGenerated]
    private bool EventPlayer__BackingField;

    [Token(Token = "0x1700312C")]
    public int PlayerRaidId
    {
        [Token(Token = "0x6013263")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013263 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidId__BackingField;
        }
        [Token(Token = "0x6013264")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013264 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x1700312D")]
    public Dictionary<int, LocationSettings.Location.TransitParameters> Points
    {
        [Token(Token = "0x6013265")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013265 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Points__BackingField;
        }
        [Token(Token = "0x6013266")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013266 token=0x6013266 RVA=0x710A20"); }
    }

    [Token(Token = "0x1700312E")]
    public Dictionary<int, bool> CompletedQuestRequirementMetByPointId
    {
        [Token(Token = "0x6013267")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013267 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CompletedQuestRequirementMetByPointId__BackingField;
        }
        [Token(Token = "0x6013268")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013268 token=0x6013268 RVA=0x7246B0"); }
    }

    [Token(Token = "0x1700312F")]
    public ushort TransitionCount
    {
        [Token(Token = "0x6013269")]
        [Address(RVA = "0xCC8780", Offset = "0xCC7180", VA = "0x180CC8780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013269 nativeRVA=0xCC8780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TransitionCount__BackingField;
        }
        [Token(Token = "0x601326A")]
        [Address(RVA = "0xCC8790", Offset = "0xCC7190", VA = "0x180CC8790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601326A token=0x601326A RVA=0xCC8790"); }
    }

    [Token(Token = "0x17003130")]
    public bool EventPlayer
    {
        [Token(Token = "0x601326B")]
        [Address(RVA = "0xD5CA20", Offset = "0xD5B420", VA = "0x180D5CA20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601326B nativeRVA=0xD5CA20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EventPlayer__BackingField;
        }
        [Token(Token = "0x601326C")]
        [Address(RVA = "0xD5CA30", Offset = "0xD5B430", VA = "0x180D5CA30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601326C nativeRVA=0xD5CA30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EventPlayer__BackingField = value;
        }
    }

    [Token(Token = "0x601326D")]
    [Address(RVA = "0x121BDF0", Offset = "0x121A7F0", VA = "0x18121BDF0")]
    public void Invoke(int playerId, Dictionary<int, TransitPoint> pointsById, Transit transit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601326D token=0x601326D RVA=0x121BDF0");
    }

    [Token(Token = "0x601326E")]
    [Address(RVA = "0x121BE10", Offset = "0x121A810", VA = "0x18121BE10")]
    public void Invoke(
        int playerId,
        Dictionary<int, TransitPoint> pointsById,
        Transit transit,
        IReadOnlyDictionary<int, bool> completedQuestRequirementMetByPointId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601326E token=0x601326E RVA=0x121BE10");
    }

    [Token(Token = "0x601326F")]
    [Address(RVA = "0x121C280", Offset = "0x121AC80", VA = "0x18121C280", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601326F token=0x601326F RVA=0x121C280");
    }

    [Token(Token = "0x6013270")]
    [Address(RVA = "0x121C950", Offset = "0x121B350", VA = "0x18121C950", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013270 token=0x6013270 RVA=0x121C950");
    }

    [Token(Token = "0x6013271")]
    [Address(RVA = "0x121CE60", Offset = "0x121B860", VA = "0x18121CE60", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013271 token=0x6013271 RVA=0x121CE60");
    }

    [Token(Token = "0x6013272")]
    [Address(RVA = "0x121CEE0", Offset = "0x121B8E0", VA = "0x18121CEE0")]
    public TransitInitEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013272 token=0x6013272 RVA=0x121CEE0");
    }
}
