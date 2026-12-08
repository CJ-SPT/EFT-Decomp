// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x2000309")]
public class BotBossFollowers : BotData
{
    [Token(Token = "0x4000FBD")]
    protected const float DELTA_FOLLOWERS_CHECK = 15f;

    [Token(Token = "0x4000FBE")]
    protected const float DELTA_FOLLOWERS_CLOSE = 0.97f;

    [Token(Token = "0x4000FBF")]
    [FieldOffset(Offset = "0x18")]
    protected float _nextTimeCheckFollowers;

    [Token(Token = "0x4000FC0")]
    [FieldOffset(Offset = "0x1C")]
    protected float _nextTimeCheckClose;

    [Token(Token = "0x4000FC1")]
    [FieldOffset(Offset = "0x20")]
    protected List<IBotOwner> _followers;

    [Token(Token = "0x4000FC2")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private int TargetFollowersCount__BackingField;

    [Token(Token = "0x17000482")]
    public virtual int TargetFollowersCount
    {
        [Token(Token = "0x600135D")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600135D nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TargetFollowersCount__BackingField;
        }
        [Token(Token = "0x600135E")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0", Slot = "5")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x0600135E nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TargetFollowersCount__BackingField = value;
        }
    }

    [Token(Token = "0x17000483")]
    public virtual List<IBotOwner> Followers
    {
        [Token(Token = "0x600135F")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600135F nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._followers;
        }
    }

    [Token(Token = "0x6001360")]
    [Address(RVA = "0x75EBB0", Offset = "0x75D5B0", VA = "0x18075EBB0")]
    public BotBossFollowers([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001360 token=0x6001360 RVA=0x75EBB0");
    }

    [Token(Token = "0x6001361")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public virtual void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001361 token=0x6001361 RVA=0x6C2000");
    }

    [Token(Token = "0x6001362")]
    [Address(RVA = "0x75ECD0", Offset = "0x75D6D0", VA = "0x18075ECD0", Slot = "8")]
    public virtual void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001362 token=0x6001362 RVA=0x75ECD0");
    }

    [Token(Token = "0x6001363")]
    [Address(RVA = "0x75ED40", Offset = "0x75D740", VA = "0x18075ED40", Slot = "9")]
    public virtual void AddFollower(IBotOwner botFollower)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001363 token=0x6001363 RVA=0x75ED40");
    }

    [Token(Token = "0x6001364")]
    [Address(RVA = "0x75F1F0", Offset = "0x75DBF0", VA = "0x18075F1F0", Slot = "10")]
    public virtual void Remove(BotOwner botFollower)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001364 token=0x6001364 RVA=0x75F1F0");
    }

    [Token(Token = "0x6001365")]
    [Address(RVA = "0x75F250", Offset = "0x75DC50", VA = "0x18075F250", Slot = "11")]
    public virtual List<string> DebugInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001365 token=0x6001365 RVA=0x75F250");
    }

    [Token(Token = "0x6001366")]
    [Address(RVA = "0x75F4A0", Offset = "0x75DEA0", VA = "0x18075F4A0")]
    public void SetTargetFollowersCount(int followersCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001366 token=0x6001366 RVA=0x75F4A0");
    }

    [Token(Token = "0x6001367")]
    [Address(RVA = "0x75F4C0", Offset = "0x75DEC0", VA = "0x18075F4C0", Slot = "12")]
    public virtual void CheckFollowers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001367 token=0x6001367 RVA=0x75F4C0");
    }

    [Token(Token = "0x6001368")]
    [Address(RVA = "0x75F6C0", Offset = "0x75E0C0", VA = "0x18075F6C0")]
    public void UpdateFollowers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001368 token=0x6001368 RVA=0x75F6C0");
    }

    [Token(Token = "0x6001369")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001369 token=0x6001369 RVA=0x6C2000");
    }
}
