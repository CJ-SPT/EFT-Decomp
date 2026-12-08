// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005FD")]
public abstract class ThrowGrenadeRequest : BotRequest
{
    [Token(Token = "0x40020A0")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Vector3? ThrowFromPos__BackingField;

    [Token(Token = "0x40020A1")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private AIGreanageThrowData ThrowData__BackingField;

    [Token(Token = "0x1700077B")]
    public Vector3? ThrowFromPos
    {
        [Token(Token = "0x6002D82")]
        [Address(RVA = "0xE75C60", Offset = "0xE74660", VA = "0x180E75C60")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D82 token=0x6002D82 RVA=0xE75C60"); }
        [Token(Token = "0x6002D83")]
        [Address(RVA = "0x1B84910", Offset = "0x1B83310", VA = "0x181B84910")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D83 token=0x6002D83 RVA=0x1B84910"); }
    }

    [Token(Token = "0x1700077C")]
    public AIGreanageThrowData ThrowData
    {
        [Token(Token = "0x6002D84")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002D84 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ThrowData__BackingField;
        }
        [Token(Token = "0x6002D85")]
        [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D85 token=0x6002D85 RVA=0x722970"); }
    }

    [Token(Token = "0x1700077D")]
    public abstract Vector3 PlaceToThrow
    {
        [Token(Token = "0x6002D86")]
        get;
    }

    [Token(Token = "0x1700077E")]
    public override EBotRequestMode RequestMode
    {
        [Token(Token = "0x6002D87")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D87 token=0x6002D87 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x6002D88")]
    [Address(RVA = "0x1B84920", Offset = "0x1B83320", VA = "0x181B84920")]
    protected ThrowGrenadeRequest(IPlayer requester)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D88 token=0x6002D88 RVA=0x1B84920");
    }

    [Token(Token = "0x6002D89")]
    [Address(RVA = "0x1B84950", Offset = "0x1B83350", VA = "0x181B84950", Slot = "6")]
    public override bool CanStartExecute(BotOwner executer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D89 token=0x6002D89 RVA=0x1B84950");
    }

    [Token(Token = "0x6002D8A")]
    [Address(RVA = "0x1B84990", Offset = "0x1B83390", VA = "0x181B84990", Slot = "8")]
    public override bool CanProceed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D8A token=0x6002D8A RVA=0x1B84990");
    }

    [Token(Token = "0x6002D8B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public override void PlayerDestroy(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D8B token=0x6002D8B RVA=0x6C2000");
    }

    [Token(Token = "0x6002D8C")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "18")]
    public virtual bool CanThrow()
    {
        // Reimplemented token=0x06002D8C nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6002D8D")]
    [Address(RVA = "0x1B84C50", Offset = "0x1B83650", VA = "0x181B84C50", Slot = "19")]
    public virtual bool IsComeToPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D8D token=0x6002D8D RVA=0x1B84C50");
    }

    [Token(Token = "0x6002D8E")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool CanRequest(BotOwner requester)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D8E token=0x6002D8E RVA=0x746A10");
    }

    [Token(Token = "0x6002D8F")]
    [Address(RVA = "0x147E9F0", Offset = "0x147D3F0", VA = "0x18147E9F0")]
    protected void OnGrenadeThrowComplete(ThrowWeap throwWeap)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D8F token=0x6002D8F RVA=0x147E9F0");
    }

    [Token(Token = "0x6002D90")]
    [Address(RVA = "0x1B84D20", Offset = "0x1B83720", VA = "0x181B84D20", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D90 token=0x6002D90 RVA=0x1B84D20");
    }
}
