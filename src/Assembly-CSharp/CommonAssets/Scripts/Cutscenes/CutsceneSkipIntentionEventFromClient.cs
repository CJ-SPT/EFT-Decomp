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

[Token(Token = "0x20015D8")]
[Obfuscation(Exclude = true)]
public sealed class CutsceneSkipIntentionEventFromClient : SyncEventFromClient
{
    [Token(Token = "0x400834C")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int ProcessId__BackingField;

    [Token(Token = "0x400834D")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private string CutsceneId__BackingField;

    [Token(Token = "0x400834E")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool WantsToSkip__BackingField;

    [Token(Token = "0x1700148B")]
    public int ProcessId
    {
        [Token(Token = "0x6008CD7")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008CD7 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProcessId__BackingField;
        }
        [Token(Token = "0x6008CD8")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008CD8 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ProcessId__BackingField = value;
        }
    }

    [Token(Token = "0x1700148C")]
    public string CutsceneId
    {
        [Token(Token = "0x6008CD9")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008CD9 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CutsceneId__BackingField;
        }
        [Token(Token = "0x6008CDA")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CDA token=0x6008CDA RVA=0x7246B0"); }
    }

    [Token(Token = "0x1700148D")]
    public bool WantsToSkip
    {
        [Token(Token = "0x6008CDB")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008CDB nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WantsToSkip__BackingField;
        }
        [Token(Token = "0x6008CDC")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008CDC nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WantsToSkip__BackingField = value;
        }
    }

    [Token(Token = "0x6008CDD")]
    [Address(RVA = "0x1402DF0", Offset = "0x14017F0", VA = "0x181402DF0")]
    public void Invoke(int processId, string cutsceneId, bool wantsToSkip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CDD token=0x6008CDD RVA=0x1402DF0");
    }

    [Token(Token = "0x6008CDE")]
    [Address(RVA = "0x1402BF0", Offset = "0x14015F0", VA = "0x181402BF0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CDE token=0x6008CDE RVA=0x1402BF0");
    }

    [Token(Token = "0x6008CDF")]
    [Address(RVA = "0x2464710", Offset = "0x2463110", VA = "0x182464710", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CDF token=0x6008CDF RVA=0x2464710");
    }

    [Token(Token = "0x6008CE0")]
    [Address(RVA = "0x24647B0", Offset = "0x24631B0", VA = "0x1824647B0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CE0 token=0x6008CE0 RVA=0x24647B0");
    }

    [Token(Token = "0x6008CE1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CutsceneSkipIntentionEventFromClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CE1 token=0x6008CE1 RVA=0x6C2000");
    }
}
