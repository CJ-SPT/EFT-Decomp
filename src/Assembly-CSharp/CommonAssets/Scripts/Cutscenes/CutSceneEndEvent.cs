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

[Token(Token = "0x20015D4")]
[Obfuscation(Exclude = true)]
public class CutSceneEndEvent : SyncEventFromServer
{
    [Token(Token = "0x4008340")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string cutsceneId__BackingField;

    [Token(Token = "0x1700147F")]
    public string cutsceneId
    {
        [Token(Token = "0x6008CAB")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008CAB nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.cutsceneId__BackingField;
        }
        [Token(Token = "0x6008CAC")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CAC token=0x6008CAC RVA=0x759C30"); }
    }

    [Token(Token = "0x6008CAD")]
    [Address(RVA = "0x121D1C0", Offset = "0x121BBC0", VA = "0x18121D1C0")]
    public void Invoke(string idCutscene)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CAD token=0x6008CAD RVA=0x121D1C0");
    }

    [Token(Token = "0x6008CAE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CAE token=0x6008CAE RVA=0x6C2000");
    }

    [Token(Token = "0x6008CAF")]
    [Address(RVA = "0x2463CA0", Offset = "0x24626A0", VA = "0x182463CA0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CAF token=0x6008CAF RVA=0x2463CA0");
    }

    [Token(Token = "0x6008CB0")]
    [Address(RVA = "0x2463D00", Offset = "0x2462700", VA = "0x182463D00", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CB0 token=0x6008CB0 RVA=0x2463D00");
    }

    [Token(Token = "0x6008CB1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CutSceneEndEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CB1 token=0x6008CB1 RVA=0x6C2000");
    }
}
