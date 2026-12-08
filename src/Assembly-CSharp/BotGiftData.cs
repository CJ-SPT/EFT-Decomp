// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000334")]
public class BotGiftData : BotData
{
    [Token(Token = "0x40010AA")]
    public const float DROP_GIFT_CLOSE = 3f;

    [Token(Token = "0x40010AB")]
    public const float DROP_GIFT_DISTANCE = 5f;

    [Token(Token = "0x40010AC")]
    private const float GIFT_PLAYER_DISTANCE = 25f;

    [Token(Token = "0x40010AD")]
    private const float GIFT_PLAYER_LOSE_TARGET_DISTANCE = 35f;

    [Token(Token = "0x40010AE")]
    private const float REPEAT_TRY_GIFT_PLAYER_TIME = 60f;

    [Token(Token = "0x40010AF")]
    [FieldOffset(Offset = "0x18")]
    private Vector3 pointToDrop;

    [Token(Token = "0x40010B0")]
    [FieldOffset(Offset = "0x24")]
    private float _nextCheckTime;

    [Token(Token = "0x40010B1")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private GiftTarget GiftTarget__BackingField;

    [Token(Token = "0x40010B2")]
    [FieldOffset(Offset = "0x30")]
    private Dictionary<IPlayer, GiftTarget> _gifterPlayers;

    [Token(Token = "0x40010B3")]
    [FieldOffset(Offset = "0x38")]
    private HashSet<int> _betterGiftsIdPlayer;

    [Token(Token = "0x40010B4")]
    [FieldOffset(Offset = "0x40")]
    private EquipmentSlot[] slots;

    [Token(Token = "0x40010B5")]
    [FieldOffset(Offset = "0x48")]
    private readonly int _additionalGiftsLimit;

    [Token(Token = "0x40010B6")]
    [FieldOffset(Offset = "0x50")]
    private List<Item> _takenItems;

    [Token(Token = "0x170004BF")]
    public GiftTarget GiftTarget
    {
        [Token(Token = "0x60014A1")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060014A1 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GiftTarget__BackingField;
        }
        [Token(Token = "0x60014A2")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014A2 token=0x60014A2 RVA=0x7246B0"); }
    }

    [Token(Token = "0x60014A3")]
    [Address(RVA = "0x8D1B70", Offset = "0x8D0570", VA = "0x1808D1B70")]
    public BotGiftData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014A3 token=0x60014A3 RVA=0x8D1B70");
    }

    [Token(Token = "0x60014A4")]
    [Address(RVA = "0x8D1EF0", Offset = "0x8D08F0", VA = "0x1808D1EF0")]
    private void OnItemTaken(Item itm, IPlayer pl)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014A4 token=0x60014A4 RVA=0x8D1EF0");
    }

    [Token(Token = "0x60014A5")]
    [Address(RVA = "0x8D1F50", Offset = "0x8D0950", VA = "0x1808D1F50")]
    public void AddPlayerForBetterGift(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014A5 token=0x60014A5 RVA=0x8D1F50");
    }

    [Token(Token = "0x60014A6")]
    [Address(RVA = "0x8D20F0", Offset = "0x8D0AF0", VA = "0x1808D20F0")]
    public bool IsItemTaken(Item itm)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014A6 token=0x60014A6 RVA=0x8D20F0");
    }

    [Token(Token = "0x60014A7")]
    [Address(RVA = "0x8D2150", Offset = "0x8D0B50", VA = "0x1808D2150")]
    public bool HaveUngiftedPlayerNear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014A7 token=0x60014A7 RVA=0x8D2150");
    }

    [Token(Token = "0x60014A8")]
    [Address(RVA = "0x8D2180", Offset = "0x8D0B80", VA = "0x1808D2180")]
    public void UpdateGiftTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014A8 token=0x60014A8 RVA=0x8D2180");
    }

    [Token(Token = "0x60014A9")]
    [Address(RVA = "0x8D2AC0", Offset = "0x8D14C0", VA = "0x1808D2AC0")]
    public void SetGiftTarget(GiftTarget giftTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014A9 token=0x60014A9 RVA=0x8D2AC0");
    }

    [Token(Token = "0x60014AA")]
    [Address(RVA = "0x8D2DC0", Offset = "0x8D17C0", VA = "0x1808D2DC0")]
    public GiftTarget GetGiftTarget(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014AA token=0x60014AA RVA=0x8D2DC0");
    }

    [Token(Token = "0x60014AB")]
    [Address(RVA = "0x8D2F30", Offset = "0x8D1930", VA = "0x1808D2F30")]
    public bool IsPlayerOnDistance(IPlayer player, float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014AB token=0x60014AB RVA=0x8D2F30");
    }

    [Token(Token = "0x60014AC")]
    [Address(RVA = "0x8D3180", Offset = "0x8D1B80", VA = "0x1808D3180")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014AC token=0x60014AC RVA=0x8D3180");
    }

    [Token(Token = "0x60014AD")]
    [Address(RVA = "0x8D32D0", Offset = "0x8D1CD0", VA = "0x1808D32D0")]
    public void CalcGiftsOnStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014AD token=0x60014AD RVA=0x8D32D0");
    }

    [Token(Token = "0x60014AE")]
    [Address(RVA = "0x8D35E0", Offset = "0x8D1FE0", VA = "0x1808D35E0")]
    public bool IsGood(IPlayer giftTargetPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014AE token=0x60014AE RVA=0x8D35E0");
    }
}
