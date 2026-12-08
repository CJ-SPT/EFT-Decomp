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

[Token(Token = "0x20015D7")]
[Obfuscation(Exclude = true)]
public class CutsceneSkipEventFromServer : SyncEventFromServer
{
    [Token(Token = "0x400834B")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int processId__BackingField;

    [Token(Token = "0x1700148A")]
    public int processId
    {
        [Token(Token = "0x6008CD0")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008CD0 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.processId__BackingField;
        }
        [Token(Token = "0x6008CD1")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008CD1 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.processId__BackingField = value;
        }
    }

    [Token(Token = "0x6008CD2")]
    [Address(RVA = "0x121E840", Offset = "0x121D240", VA = "0x18121E840")]
    public void Invoke(int processId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CD2 token=0x6008CD2 RVA=0x121E840");
    }

    [Token(Token = "0x6008CD3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CD3 token=0x6008CD3 RVA=0x6C2000");
    }

    [Token(Token = "0x6008CD4")]
    [Address(RVA = "0x2464650", Offset = "0x2463050", VA = "0x182464650", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CD4 token=0x6008CD4 RVA=0x2464650");
    }

    [Token(Token = "0x6008CD5")]
    [Address(RVA = "0x24646B0", Offset = "0x24630B0", VA = "0x1824646B0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CD5 token=0x6008CD5 RVA=0x24646B0");
    }

    [Token(Token = "0x6008CD6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CutsceneSkipEventFromServer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CD6 token=0x6008CD6 RVA=0x6C2000");
    }
}
