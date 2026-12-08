// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x20007F7")]
public class ShallBeGroupParams
{
    [Token(Token = "0x4002EBA")]
    [FieldOffset(Offset = "0x10")]
    public bool Group;

    [Token(Token = "0x4002EBB")]
    [FieldOffset(Offset = "0x14")]
    public int RemainCount;

    [Token(Token = "0x4002EBC")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int StartCount__BackingField;

    [Token(Token = "0x4002EBD")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private bool IsBossSetted__BackingField;

    [Token(Token = "0x17000949")]
    public int StartCount
    {
        [Token(Token = "0x6003866")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003866 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StartCount__BackingField;
        }
        [Token(Token = "0x6003867")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06003867 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.StartCount__BackingField = value;
        }
    }

    [Token(Token = "0x1700094A")]
    public bool IsBossSetted
    {
        [Token(Token = "0x6003868")]
        [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003868 nativeRVA=0x804E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsBossSetted__BackingField;
        }
        [Token(Token = "0x6003869")]
        [Address(RVA = "0x804E90", Offset = "0x803890", VA = "0x180804E90")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06003869 nativeRVA=0x804E90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsBossSetted__BackingField = value;
        }
    }

    [Token(Token = "0x600386A")]
    [Address(RVA = "0x1C82D40", Offset = "0x1C81740", VA = "0x181C82D40")]
    public ShallBeGroupParams(bool group, bool bossGroup, int groupCount = 4)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600386A token=0x600386A RVA=0x1C82D40");
    }

    [Token(Token = "0x600386B")]
    [Address(RVA = "0x1C82D50", Offset = "0x1C81750", VA = "0x181C82D50")]
    public void DescreaseCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600386B token=0x600386B RVA=0x1C82D50");
    }
}
