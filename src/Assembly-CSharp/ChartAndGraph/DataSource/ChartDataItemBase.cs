// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace ChartAndGraph.DataSource;

[Token(Token = "0x20016A2")]
internal abstract class ChartDataItemBase : IDataItem
{
    [Token(Token = "0x4008767")]
    [FieldOffset(Offset = "0x10")]
    private string mName;

    [Token(Token = "0x4008768")]
    [FieldOffset(Offset = "0x18")]
    private string mPrevName;

    [Token(Token = "0x4008769")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private object UserData__BackingField;

    [Token(Token = "0x400876A")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private ChartDynamicMaterial Material__BackingField;

    [Token(Token = "0x400876B")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<string, IDataItem> m_NameChanged;

    [Token(Token = "0x170015A0")]
    public string Name
    {
        [Token(Token = "0x60092D5")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        get
        {
            // Reimplemented token=0x060092D5 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.mName;
        }
        [Token(Token = "0x60092D6")]
        [Address(RVA = "0x24D0840", Offset = "0x24CF240", VA = "0x1824D0840", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092D6 token=0x60092D6 RVA=0x24D0840"); }
    }

    [Token(Token = "0x170015A1")]
    public object UserData
    {
        [Token(Token = "0x60092D7")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060092D7 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UserData__BackingField;
        }
        [Token(Token = "0x60092D8")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092D8 token=0x60092D8 RVA=0x710A20"); }
    }

    [Token(Token = "0x170015A2")]
    public ChartDynamicMaterial Material
    {
        [Token(Token = "0x60092D9")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060092D9 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Material__BackingField;
        }
        [Token(Token = "0x60092DA")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092DA token=0x60092DA RVA=0x7246B0"); }
    }

    [Token(Token = "0x14000188")]
    public event Action<string, IDataItem> NameChanged
    {
        [Token(Token = "0x60092DC")]
        [Address(RVA = "0x24D0920", Offset = "0x24CF320", VA = "0x1824D0920", Slot = "7")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092DC token=0x60092DC RVA=0x24D0920"); }
        [Token(Token = "0x60092DD")]
        [Address(RVA = "0x24D0A30", Offset = "0x24CF430", VA = "0x1824D0A30", Slot = "8")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092DD token=0x60092DD RVA=0x24D0A30"); }
    }

    [Token(Token = "0x60092DB")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public ChartDataItemBase(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092DB token=0x60092DB RVA=0x700780");
    }

    [Token(Token = "0x60092DE")]
    [Address(RVA = "0x24D0B40", Offset = "0x24CF540", VA = "0x1824D0B40", Slot = "6")]
    public void CancelNameChange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060092DE token=0x60092DE RVA=0x24D0B40");
    }
}
