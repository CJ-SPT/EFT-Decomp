// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200016B")]
public class GiftNode : BaseNode<CoreActionResultParams>
{
    [Serializable]
    [Token(Token = "0x200016C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000833")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000834")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Item, bool> _003C_003E9__10_0;

        [Token(Token = "0x4000835")]
        [FieldOffset(Offset = "0x10")]
        public static Func<Item, bool> _003C_003E9__10_1;

        [Token(Token = "0x6000922")]
        [Address(RVA = "0x1CD7410", Offset = "0x1CD5E10", VA = "0x181CD7410")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000922 token=0x6000922 RVA=0x1CD7410");
        }

        [Token(Token = "0x6000923")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000923 token=0x6000923 RVA=0x6C2000");
        }

        [Token(Token = "0x6000924")]
        [Address(RVA = "0x1CD74B0", Offset = "0x1CD5EB0", VA = "0x181CD74B0")]
        internal bool _003CDropGift_003Eb__10_0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000924 token=0x6000924 RVA=0x1CD74B0");
        }

        [Token(Token = "0x6000925")]
        [Address(RVA = "0x1CD74F0", Offset = "0x1CD5EF0", VA = "0x181CD74F0")]
        internal bool _003CDropGift_003Eb__10_1(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000925 token=0x6000925 RVA=0x1CD74F0");
        }
    }

    [Token(Token = "0x400082C")]
    private const float DROP_ITEM_PERIOD = 5f;

    [Token(Token = "0x400082D")]
    private const float GESTURE_TO_DROPPED_ITEM_TIME = 2.4f;

    [Token(Token = "0x400082E")]
    [FieldOffset(Offset = "0x18")]
    private EquipmentSlot[] slots;

    [Token(Token = "0x400082F")]
    [FieldOffset(Offset = "0x20")]
    private float _nextPossibleDropTime;

    [Token(Token = "0x4000830")]
    [FieldOffset(Offset = "0x24")]
    private float _lastItemDropTime;

    [Token(Token = "0x4000831")]
    [FieldOffset(Offset = "0x28")]
    private float _nodeEndTime;

    [Token(Token = "0x4000832")]
    [FieldOffset(Offset = "0x2C")]
    private Vector3 _droppedItemPosition;

    [Token(Token = "0x600091D")]
    [Address(RVA = "0x1CD5EE0", Offset = "0x1CD48E0", VA = "0x181CD5EE0")]
    public GiftNode(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600091D token=0x600091D RVA=0x1CD5EE0");
    }

    [Token(Token = "0x600091E")]
    [Address(RVA = "0x1CD6030", Offset = "0x1CD4A30", VA = "0x181CD6030", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600091E token=0x600091E RVA=0x1CD6030");
    }

    [Token(Token = "0x600091F")]
    [Address(RVA = "0x1CD64D0", Offset = "0x1CD4ED0", VA = "0x181CD64D0")]
    private void EndGift()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600091F token=0x600091F RVA=0x1CD64D0");
    }

    [Token(Token = "0x6000920")]
    [Address(RVA = "0x1CD6530", Offset = "0x1CD4F30", VA = "0x181CD6530")]
    private void DropGift()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000920 token=0x6000920 RVA=0x1CD6530");
    }

    [Token(Token = "0x6000921")]
    [Address(RVA = "0x1CD7340", Offset = "0x1CD5D40", VA = "0x181CD7340")]
    private void OnItemDrop(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000921 token=0x6000921 RVA=0x1CD7340");
    }
}
