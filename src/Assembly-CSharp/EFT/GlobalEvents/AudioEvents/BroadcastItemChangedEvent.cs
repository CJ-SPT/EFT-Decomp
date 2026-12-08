// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using CommonAssets.Scripts.Audio.RadioSystem;
using Il2CppDummyDll;

namespace EFT.GlobalEvents.AudioEvents;

[Token(Token = "0x20032D7")]
[Obfuscation(Exclude = true)]
public class BroadcastItemChangedEvent : SyncEventFromServer
{
    [Token(Token = "0x401061E")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private ERadioStation RadioStation__BackingField;

    [Token(Token = "0x401061F")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private int ClipIndex__BackingField;

    [Token(Token = "0x4010620")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private EBroadcastItemType ItemType__BackingField;

    [Token(Token = "0x4010621")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float CrossfadeDuration__BackingField;

    [Token(Token = "0x17003199")]
    public ERadioStation RadioStation
    {
        [Token(Token = "0x6013460")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013460 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RadioStation__BackingField;
        }
        [Token(Token = "0x6013461")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013461 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.RadioStation__BackingField = value;
        }
    }

    [Token(Token = "0x1700319A")]
    public int ClipIndex
    {
        [Token(Token = "0x6013462")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013462 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ClipIndex__BackingField;
        }
        [Token(Token = "0x6013463")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013463 nativeRVA=0x7DDD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ClipIndex__BackingField = value;
        }
    }

    [Token(Token = "0x1700319B")]
    public EBroadcastItemType ItemType
    {
        [Token(Token = "0x6013464")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013464 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemType__BackingField;
        }
        [Token(Token = "0x6013465")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013465 nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ItemType__BackingField = value;
        }
    }

    [Token(Token = "0x1700319C")]
    public float CrossfadeDuration
    {
        [Token(Token = "0x6013466")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013466 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CrossfadeDuration__BackingField;
        }
        [Token(Token = "0x6013467")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013467 nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CrossfadeDuration__BackingField = value;
        }
    }

    [Token(Token = "0x6013468")]
    [Address(RVA = "0x1226C30", Offset = "0x1225630", VA = "0x181226C30")]
    public void Invoke(ERadioStation station, BroadcastItemData broadcastItemData, float crossfadeTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013468 token=0x6013468 RVA=0x1226C30");
    }

    [Token(Token = "0x6013469")]
    [Address(RVA = "0x1226C70", Offset = "0x1225670", VA = "0x181226C70", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013469 token=0x6013469 RVA=0x1226C70");
    }

    [Token(Token = "0x601346A")]
    [Address(RVA = "0x1226D30", Offset = "0x1225730", VA = "0x181226D30", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601346A token=0x601346A RVA=0x1226D30");
    }

    [Token(Token = "0x601346B")]
    [Address(RVA = "0x1226DF0", Offset = "0x12257F0", VA = "0x181226DF0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601346B token=0x601346B RVA=0x1226DF0");
    }

    [Token(Token = "0x601346C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BroadcastItemChangedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601346C token=0x601346C RVA=0x6C2000");
    }
}
