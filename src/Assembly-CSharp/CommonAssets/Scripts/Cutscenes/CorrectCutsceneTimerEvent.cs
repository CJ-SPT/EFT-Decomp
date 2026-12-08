// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace CommonAssets.Scripts.Cutscenes;

[Token(Token = "0x20015D2")]
[Obfuscation(Exclude = true)]
public class CorrectCutsceneTimerEvent : SyncEventFromServer
{
    [Token(Token = "0x400833C")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float elapsedTime__BackingField;

    [Token(Token = "0x400833D")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private string cutsceneId__BackingField;

    [Token(Token = "0x400833E")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private int processId__BackingField;

    [Token(Token = "0x1700147B")]
    public float elapsedTime
    {
        [Token(Token = "0x6008C99")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008C99 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.elapsedTime__BackingField;
        }
        [Token(Token = "0x6008C9A")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008C9A nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.elapsedTime__BackingField = value;
        }
    }

    [Token(Token = "0x1700147C")]
    public string cutsceneId
    {
        [Token(Token = "0x6008C9B")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008C9B nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.cutsceneId__BackingField;
        }
        [Token(Token = "0x6008C9C")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C9C token=0x6008C9C RVA=0x710A20"); }
    }

    [Token(Token = "0x1700147D")]
    public int processId
    {
        [Token(Token = "0x6008C9D")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008C9D nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.processId__BackingField;
        }
        [Token(Token = "0x6008C9E")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008C9E nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.processId__BackingField = value;
        }
    }

    [Token(Token = "0x6008C9F")]
    [Address(RVA = "0x24639D0", Offset = "0x24623D0", VA = "0x1824639D0")]
    public void Invoke(float timeElapsed, string idCutscene, int idProcess)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C9F token=0x6008C9F RVA=0x24639D0");
    }

    [Token(Token = "0x6008CA0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CA0 token=0x6008CA0 RVA=0x6C2000");
    }

    [Token(Token = "0x6008CA1")]
    [Address(RVA = "0x2463A40", Offset = "0x2462440", VA = "0x182463A40", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CA1 token=0x6008CA1 RVA=0x2463A40");
    }

    [Token(Token = "0x6008CA2")]
    [Address(RVA = "0x2463AE0", Offset = "0x24624E0", VA = "0x182463AE0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CA2 token=0x6008CA2 RVA=0x2463AE0");
    }

    [Token(Token = "0x6008CA3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CorrectCutsceneTimerEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CA3 token=0x6008CA3 RVA=0x6C2000");
    }
}
