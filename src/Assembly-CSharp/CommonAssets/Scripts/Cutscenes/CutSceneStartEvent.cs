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

[Token(Token = "0x20015D6")]
[Obfuscation(Exclude = true)]
public class CutSceneStartEvent : SyncEventFromServer
{
    [Token(Token = "0x4008345")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int[] playersIDs__BackingField;

    [Token(Token = "0x4008346")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private string cutsceneId__BackingField;

    [Token(Token = "0x4008347")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private int processId__BackingField;

    [Token(Token = "0x4008348")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float initTime__BackingField;

    [Token(Token = "0x4008349")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool skipCurrent__BackingField;

    [Token(Token = "0x400834A")]
    [FieldOffset(Offset = "0x31")]
    [CompilerGenerated]
    private bool clientOnly__BackingField;

    [Token(Token = "0x17001484")]
    public int[] playersIDs
    {
        [Token(Token = "0x6008CBF")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008CBF nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.playersIDs__BackingField;
        }
        [Token(Token = "0x6008CC0")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CC0 token=0x6008CC0 RVA=0x759C30"); }
    }

    [Token(Token = "0x17001485")]
    public string cutsceneId
    {
        [Token(Token = "0x6008CC1")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008CC1 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.cutsceneId__BackingField;
        }
        [Token(Token = "0x6008CC2")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CC2 token=0x6008CC2 RVA=0x710A20"); }
    }

    [Token(Token = "0x17001486")]
    public int processId
    {
        [Token(Token = "0x6008CC3")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008CC3 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.processId__BackingField;
        }
        [Token(Token = "0x6008CC4")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008CC4 nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.processId__BackingField = value;
        }
    }

    [Token(Token = "0x17001487")]
    public float initTime
    {
        [Token(Token = "0x6008CC5")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008CC5 nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.initTime__BackingField;
        }
        [Token(Token = "0x6008CC6")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008CC6 nativeRVA=0x8E9210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.initTime__BackingField = value;
        }
    }

    [Token(Token = "0x17001488")]
    public bool skipCurrent
    {
        [Token(Token = "0x6008CC7")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008CC7 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.skipCurrent__BackingField;
        }
        [Token(Token = "0x6008CC8")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008CC8 nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.skipCurrent__BackingField = value;
        }
    }

    [Token(Token = "0x17001489")]
    public bool clientOnly
    {
        [Token(Token = "0x6008CC9")]
        [Address(RVA = "0xC814D0", Offset = "0xC7FED0", VA = "0x180C814D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008CC9 nativeRVA=0xC814D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.clientOnly__BackingField;
        }
        [Token(Token = "0x6008CCA")]
        [Address(RVA = "0xC814E0", Offset = "0xC7FEE0", VA = "0x180C814E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008CCA nativeRVA=0xC814E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.clientOnly__BackingField = value;
        }
    }

    [Token(Token = "0x6008CCB")]
    [Address(RVA = "0x2464020", Offset = "0x2462A20", VA = "0x182464020")]
    public void Invoke(
        string cutsceneId,
        int processId,
        int[] playerIds,
        float timelineInitTime,
        bool currentSkip = false,
        bool clientOnly = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CCB token=0x6008CCB RVA=0x2464020");
    }

    [Token(Token = "0x6008CCC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CCC token=0x6008CCC RVA=0x6C2000");
    }

    [Token(Token = "0x6008CCD")]
    [Address(RVA = "0x2464100", Offset = "0x2462B00", VA = "0x182464100", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CCD token=0x6008CCD RVA=0x2464100");
    }

    [Token(Token = "0x6008CCE")]
    [Address(RVA = "0x2464330", Offset = "0x2462D30", VA = "0x182464330", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CCE token=0x6008CCE RVA=0x2464330");
    }

    [Token(Token = "0x6008CCF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CutSceneStartEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CCF token=0x6008CCF RVA=0x6C2000");
    }
}
