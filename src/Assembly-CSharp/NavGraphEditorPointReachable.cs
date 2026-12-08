// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x20002A9")]
public class NavGraphEditorPointReachable
{
    [Token(Token = "0x4000D94")]
    [FieldOffset(Offset = "0x10")]
    public HashSet<NavGraphEditorPoint> Points;

    [Token(Token = "0x4000D95")]
    [FieldOffset(Offset = "0x18")]
    public int Id;

    [Token(Token = "0x4000D96")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private bool Deprecate__BackingField;

    [Token(Token = "0x170003F7")]
    public int Count
    {
        [Token(Token = "0x6000F9A")]
        [Address(RVA = "0x22D6B70", Offset = "0x22D5570", VA = "0x1822D6B70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F9A token=0x6000F9A RVA=0x22D6B70"); }
    }

    [Token(Token = "0x170003F8")]
    public bool Deprecate
    {
        [Token(Token = "0x6000F9B")]
        [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000F9B nativeRVA=0x804E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Deprecate__BackingField;
        }
        [Token(Token = "0x6000F9C")]
        [Address(RVA = "0x804E90", Offset = "0x803890", VA = "0x180804E90")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000F9C nativeRVA=0x804E90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Deprecate__BackingField = value;
        }
    }

    [Token(Token = "0x6000F9D")]
    [Address(RVA = "0x22D6BC0", Offset = "0x22D55C0", VA = "0x1822D6BC0")]
    public NavGraphEditorPointReachable(int id, BaseReachablEditor baseReachablEditor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F9D token=0x6000F9D RVA=0x22D6BC0");
    }

    [Token(Token = "0x6000F9E")]
    [Address(RVA = "0x22D6DD0", Offset = "0x22D57D0", VA = "0x1822D6DD0")]
    public void Add(NavGraphEditorPoint p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F9E token=0x6000F9E RVA=0x22D6DD0");
    }

    [Token(Token = "0x6000F9F")]
    [Address(RVA = "0x22D6F60", Offset = "0x22D5960", VA = "0x1822D6F60")]
    public void SetDeprecated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F9F token=0x6000F9F RVA=0x22D6F60");
    }

    [Token(Token = "0x6000FA0")]
    [Address(RVA = "0x22D7030", Offset = "0x22D5A30", VA = "0x1822D7030")]
    public bool IsReach(NavGraphEditorPoint finalPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FA0 token=0x6000FA0 RVA=0x22D7030");
    }
}
