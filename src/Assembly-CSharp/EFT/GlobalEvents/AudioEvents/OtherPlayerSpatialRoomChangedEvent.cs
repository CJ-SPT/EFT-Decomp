// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Audio.SpatialSystem.Data;
using Il2CppDummyDll;

namespace EFT.GlobalEvents.AudioEvents;

[Token(Token = "0x20032DD")]
public class OtherPlayerSpatialRoomChangedEvent : BaseEvent
{
    [Token(Token = "0x401062D")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int PlayerId__BackingField;

    [Token(Token = "0x401062E")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private ISpatialAudioRoom Room__BackingField;

    [Token(Token = "0x401062F")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private EPlayerRoomInteractionState InteractionState__BackingField;

    [Token(Token = "0x170031A8")]
    public int PlayerId
    {
        [Token(Token = "0x6013491")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013491 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerId__BackingField;
        }
        [Token(Token = "0x6013492")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013492 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerId__BackingField = value;
        }
    }

    [Token(Token = "0x170031A9")]
    public ISpatialAudioRoom Room
    {
        [Token(Token = "0x6013493")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013493 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Room__BackingField;
        }
        [Token(Token = "0x6013494")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013494 token=0x6013494 RVA=0x710A20"); }
    }

    [Token(Token = "0x170031AA")]
    public EPlayerRoomInteractionState InteractionState
    {
        [Token(Token = "0x6013495")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013495 nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InteractionState__BackingField;
        }
        [Token(Token = "0x6013496")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013496 nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.InteractionState__BackingField = value;
        }
    }

    [Token(Token = "0x6013497")]
    [Address(RVA = "0x1227060", Offset = "0x1225A60", VA = "0x181227060")]
    public void Invoke(int playerId, ISpatialAudioRoom room, EPlayerRoomInteractionState interactionState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013497 token=0x6013497 RVA=0x1227060");
    }

    [Token(Token = "0x6013498")]
    [Address(RVA = "0x12270C0", Offset = "0x1225AC0", VA = "0x1812270C0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013498 token=0x6013498 RVA=0x12270C0");
    }

    [Token(Token = "0x6013499")]
    [Address(RVA = "0xC6DE70", Offset = "0xC6C870", VA = "0x180C6DE70")]
    public OtherPlayerSpatialRoomChangedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013499 token=0x6013499 RVA=0xC6DE70");
    }
}
