// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Audio.SpatialSystem.Data;
using Il2CppDummyDll;

namespace EFT.GlobalEvents.AudioEvents;

[Token(Token = "0x20032DC")]
public class MyPlayerRoomChangedEvent : BaseEvent
{
    [Token(Token = "0x4010628")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private ISpatialAudioRoom Room__BackingField;

    [Token(Token = "0x4010629")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int CurrentRoomID__BackingField;

    [Token(Token = "0x401062A")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private EAudioRoomTypeMask CurrentRoomType__BackingField;

    [Token(Token = "0x401062B")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private int CurrentOutdoorRoomID__BackingField;

    [Token(Token = "0x401062C")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private EPlayerRoomInteractionState InteractionState__BackingField;

    [Token(Token = "0x170031A3")]
    public ISpatialAudioRoom Room
    {
        [Token(Token = "0x6013484")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013484 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Room__BackingField;
        }
        [Token(Token = "0x6013485")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013485 token=0x6013485 RVA=0x759C30"); }
    }

    [Token(Token = "0x170031A4")]
    public int CurrentRoomID
    {
        [Token(Token = "0x6013486")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013486 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentRoomID__BackingField;
        }
        [Token(Token = "0x6013487")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013487 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentRoomID__BackingField = value;
        }
    }

    [Token(Token = "0x170031A5")]
    public EAudioRoomTypeMask CurrentRoomType
    {
        [Token(Token = "0x6013488")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013488 nativeRVA=0x70EAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentRoomType__BackingField;
        }
        [Token(Token = "0x6013489")]
        [Address(RVA = "0x871A40", Offset = "0x870440", VA = "0x180871A40")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013489 nativeRVA=0x871A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentRoomType__BackingField = value;
        }
    }

    [Token(Token = "0x170031A6")]
    public int CurrentOutdoorRoomID
    {
        [Token(Token = "0x601348A")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601348A nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentOutdoorRoomID__BackingField;
        }
        [Token(Token = "0x601348B")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601348B nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentOutdoorRoomID__BackingField = value;
        }
    }

    [Token(Token = "0x170031A7")]
    public EPlayerRoomInteractionState InteractionState
    {
        [Token(Token = "0x601348C")]
        [Address(RVA = "0xDACED0", Offset = "0xDAB8D0", VA = "0x180DACED0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601348C nativeRVA=0xDACED0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InteractionState__BackingField;
        }
        [Token(Token = "0x601348D")]
        [Address(RVA = "0xE2FEF0", Offset = "0xE2E8F0", VA = "0x180E2FEF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601348D nativeRVA=0xE2FEF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.InteractionState__BackingField = value;
        }
    }

    [Token(Token = "0x601348E")]
    [Address(RVA = "0x1226F50", Offset = "0x1225950", VA = "0x181226F50")]
    public void Invoke(
        ISpatialAudioRoom room,
        int roomID,
        EAudioRoomTypeMask roomTypeMask,
        int currentOutdoorRoomID,
        EPlayerRoomInteractionState roomInteractionState
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601348E token=0x601348E RVA=0x1226F50");
    }

    [Token(Token = "0x601348F")]
    [Address(RVA = "0x1226FD0", Offset = "0x12259D0", VA = "0x181226FD0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601348F token=0x601348F RVA=0x1226FD0");
    }

    [Token(Token = "0x6013490")]
    [Address(RVA = "0x1227040", Offset = "0x1225A40", VA = "0x181227040")]
    public MyPlayerRoomChangedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013490 token=0x6013490 RVA=0x1227040");
    }
}
