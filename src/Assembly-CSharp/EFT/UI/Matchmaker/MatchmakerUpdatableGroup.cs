// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Il2CppDummyDll;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E57")]
public sealed class MatchmakerUpdatableGroup
{
    [Token(Token = "0x401420B")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string Id__BackingField;

    [Token(Token = "0x401420C")]
    [FieldOffset(Offset = "0x18")]
    public readonly BindableState<RaidPlayer> Owner;

    [Token(Token = "0x17003BE1")]
    public string Id
    {
        [Token(Token = "0x6017B3A")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017B3A nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
        [Token(Token = "0x6017B3B")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B3B token=0x6017B3B RVA=0x700780"); }
    }

    [Token(Token = "0x17003BE2")]
    public string OwnerAccountId
    {
        [Token(Token = "0x6017B3C")]
        [Address(RVA = "0x17FCEE0", Offset = "0x17FB8E0", VA = "0x1817FCEE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B3C token=0x6017B3C RVA=0x17FCEE0"); }
    }

    [Token(Token = "0x6017B3D")]
    [Address(RVA = "0x17FCF20", Offset = "0x17FB920", VA = "0x1817FCF20")]
    public MatchmakerUpdatableGroup(RaidPlayer owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B3D token=0x6017B3D RVA=0x17FCF20");
    }

    [Token(Token = "0x6017B3E")]
    [Address(RVA = "0x17FD080", Offset = "0x17FBA80", VA = "0x1817FD080")]
    public void UpdateOwner(RaidPlayer owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B3E token=0x6017B3E RVA=0x17FD080");
    }

    [Token(Token = "0x6017B3F")]
    [Address(RVA = "0x17FD120", Offset = "0x17FBB20", VA = "0x1817FD120")]
    public void RemoveOwner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017B3F token=0x6017B3F RVA=0x17FD120");
    }
}
