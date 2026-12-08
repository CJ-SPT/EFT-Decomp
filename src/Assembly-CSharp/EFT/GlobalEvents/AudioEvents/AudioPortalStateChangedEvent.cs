// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Il2CppDummyDll;

namespace EFT.GlobalEvents.AudioEvents;

[Token(Token = "0x20032D5")]
public class AudioPortalStateChangedEvent : BaseEvent
{
    [Token(Token = "0x4010618")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private BaseSpatialAudioPortal.PortalState PortalState__BackingField;

    [Token(Token = "0x4010619")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private float ClosureLevel__BackingField;

    [Token(Token = "0x401061A")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float Depth__BackingField;

    [Token(Token = "0x401061B")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float TraversalCost__BackingField;

    [Token(Token = "0x401061C")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private short PortalID__BackingField;

    [Token(Token = "0x17003193")]
    public BaseSpatialAudioPortal.PortalState PortalState
    {
        [Token(Token = "0x601344E")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601344E nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PortalState__BackingField;
        }
        [Token(Token = "0x601344F")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601344F nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PortalState__BackingField = value;
        }
    }

    [Token(Token = "0x17003194")]
    public float ClosureLevel
    {
        [Token(Token = "0x6013450")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013450 nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ClosureLevel__BackingField;
        }
        [Token(Token = "0x6013451")]
        [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013451 nativeRVA=0xE16D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ClosureLevel__BackingField = value;
        }
    }

    [Token(Token = "0x17003195")]
    public float Depth
    {
        [Token(Token = "0x6013452")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013452 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Depth__BackingField;
        }
        [Token(Token = "0x6013453")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013453 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Depth__BackingField = value;
        }
    }

    [Token(Token = "0x17003196")]
    public float TraversalCost
    {
        [Token(Token = "0x6013454")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013454 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TraversalCost__BackingField;
        }
        [Token(Token = "0x6013455")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013455 nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TraversalCost__BackingField = value;
        }
    }

    [Token(Token = "0x17003197")]
    public short PortalID
    {
        [Token(Token = "0x6013456")]
        [Address(RVA = "0x1226BC0", Offset = "0x12255C0", VA = "0x181226BC0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013456 token=0x6013456 RVA=0x1226BC0"); }
        [Token(Token = "0x6013457")]
        [Address(RVA = "0x1226BD0", Offset = "0x12255D0", VA = "0x181226BD0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013457 token=0x6013457 RVA=0x1226BD0"); }
    }

    [Token(Token = "0x6013458")]
    [Address(RVA = "0x1226BE0", Offset = "0x12255E0", VA = "0x181226BE0")]
    public void Invoke(short id, BaseSpatialAudioPortal.PortalState newState, float closureLevel, float depth, float traversalCost)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013458 token=0x6013458 RVA=0x1226BE0");
    }

    [Token(Token = "0x6013459")]
    [Address(RVA = "0x1226C10", Offset = "0x1225610", VA = "0x181226C10", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013459 token=0x6013459 RVA=0x1226C10");
    }

    [Token(Token = "0x601345A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AudioPortalStateChangedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601345A token=0x601345A RVA=0x6C2000");
    }
}
