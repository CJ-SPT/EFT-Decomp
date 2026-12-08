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

[Token(Token = "0x20015D3")]
[Obfuscation(Exclude = true)]
public class CutSceneChangeBotState : SyncEventFromServer
{
    [Token(Token = "0x400833F")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool IsActive__BackingField;

    [Token(Token = "0x1700147E")]
    public bool IsActive
    {
        [Token(Token = "0x6008CA4")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008CA4 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive__BackingField;
        }
        [Token(Token = "0x6008CA5")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008CA5 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsActive__BackingField = value;
        }
    }

    [Token(Token = "0x6008CA6")]
    [Address(RVA = "0x121EF40", Offset = "0x121D940", VA = "0x18121EF40")]
    public void Invoke(bool activeState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CA6 token=0x6008CA6 RVA=0x121EF40");
    }

    [Token(Token = "0x6008CA7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CA7 token=0x6008CA7 RVA=0x6C2000");
    }

    [Token(Token = "0x6008CA8")]
    [Address(RVA = "0x2463BE0", Offset = "0x24625E0", VA = "0x182463BE0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CA8 token=0x6008CA8 RVA=0x2463BE0");
    }

    [Token(Token = "0x6008CA9")]
    [Address(RVA = "0x2463C40", Offset = "0x2462640", VA = "0x182463C40", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CA9 token=0x6008CA9 RVA=0x2463C40");
    }

    [Token(Token = "0x6008CAA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CutSceneChangeBotState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CAA token=0x6008CAA RVA=0x6C2000");
    }
}
