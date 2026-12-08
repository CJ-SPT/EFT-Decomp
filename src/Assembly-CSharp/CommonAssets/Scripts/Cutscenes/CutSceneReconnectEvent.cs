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

[Token(Token = "0x20015D5")]
[Obfuscation(Exclude = true)]
public class CutSceneReconnectEvent : SyncEventFromServer
{
    [Token(Token = "0x4008341")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int playersID__BackingField;

    [Token(Token = "0x4008342")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private string cutsceneId__BackingField;

    [Token(Token = "0x4008343")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float initTime__BackingField;

    [Token(Token = "0x4008344")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private int processId__BackingField;

    [Token(Token = "0x17001480")]
    public int playersID
    {
        [Token(Token = "0x6008CB2")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008CB2 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.playersID__BackingField;
        }
        [Token(Token = "0x6008CB3")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008CB3 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.playersID__BackingField = value;
        }
    }

    [Token(Token = "0x17001481")]
    public string cutsceneId
    {
        [Token(Token = "0x6008CB4")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008CB4 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.cutsceneId__BackingField;
        }
        [Token(Token = "0x6008CB5")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CB5 token=0x6008CB5 RVA=0x710A20"); }
    }

    [Token(Token = "0x17001482")]
    public float initTime
    {
        [Token(Token = "0x6008CB6")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008CB6 nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.initTime__BackingField;
        }
        [Token(Token = "0x6008CB7")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008CB7 nativeRVA=0x8BCB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.initTime__BackingField = value;
        }
    }

    [Token(Token = "0x17001483")]
    public int processId
    {
        [Token(Token = "0x6008CB8")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008CB8 nativeRVA=0x871A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.processId__BackingField;
        }
        [Token(Token = "0x6008CB9")]
        [Address(RVA = "0x871A60", Offset = "0x870460", VA = "0x180871A60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008CB9 nativeRVA=0x871A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.processId__BackingField = value;
        }
    }

    [Token(Token = "0x6008CBA")]
    [Address(RVA = "0x2463DD0", Offset = "0x24627D0", VA = "0x182463DD0")]
    public void Invoke(string idCutscene, int playerId, float timelineInitTime, int idProcess)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CBA token=0x6008CBA RVA=0x2463DD0");
    }

    [Token(Token = "0x6008CBB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CBB token=0x6008CBB RVA=0x6C2000");
    }

    [Token(Token = "0x6008CBC")]
    [Address(RVA = "0x2463E40", Offset = "0x2462840", VA = "0x182463E40", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CBC token=0x6008CBC RVA=0x2463E40");
    }

    [Token(Token = "0x6008CBD")]
    [Address(RVA = "0x2463F00", Offset = "0x2462900", VA = "0x182463F00", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CBD token=0x6008CBD RVA=0x2463F00");
    }

    [Token(Token = "0x6008CBE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CutSceneReconnectEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CBE token=0x6008CBE RVA=0x6C2000");
    }
}
