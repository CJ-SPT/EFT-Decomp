// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x2002651")]
public sealed class RelatedProduction : RelatedData
{
    [Token(Token = "0x400D6F7")]
    [FieldOffset(Offset = "0x10")]
    public BaseHideoutScheme[] Data;

    [Token(Token = "0x400D6F8")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly EPanelType Type__BackingField;

    [Token(Token = "0x170022C6")]
    public override bool IsActive
    {
        [Token(Token = "0x600F054")]
        [Address(RVA = "0xA81770", Offset = "0xA80170", VA = "0x180A81770", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F054 token=0x600F054 RVA=0xA81770"); }
    }

    [Token(Token = "0x170022C7")]
    public override EPanelType Type
    {
        [Token(Token = "0x600F055")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F055 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Type__BackingField;
        }
    }

    [Token(Token = "0x170022C8")]
    public override object Value
    {
        [Token(Token = "0x600F056")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F056 token=0x600F056 RVA=0x747140"); }
    }

    [Token(Token = "0x600F052")]
    [Address(RVA = "0xDBA140", Offset = "0xDB8B40", VA = "0x180DBA140")]
    public RelatedProduction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F052 token=0x600F052 RVA=0xDBA140");
    }

    [Token(Token = "0x600F053")]
    [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
    public RelatedProduction(EPanelType panelType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F053 token=0x600F053 RVA=0x7D6760");
    }
}
