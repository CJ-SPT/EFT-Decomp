// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x20005A9")]
public class BotPlanDropItem : BotData
{
    [Serializable]
    [Token(Token = "0x20005AA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001EEF")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001EF0")]
        [FieldOffset(Offset = "0x8")]
        public static Func<AIPlaceInfo, bool> _003C_003E9__10_0;

        [Token(Token = "0x6002A25")]
        [Address(RVA = "0x1B2CBC0", Offset = "0x1B2B5C0", VA = "0x181B2CBC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A25 token=0x6002A25 RVA=0x1B2CBC0");
        }

        [Token(Token = "0x6002A26")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A26 token=0x6002A26 RVA=0x6C2000");
        }

        [Token(Token = "0x6002A27")]
        [Address(RVA = "0x1B2CC60", Offset = "0x1B2B660", VA = "0x181B2CC60")]
        internal bool _003CActivate_003Eb__10_0(AIPlaceInfo x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A27 token=0x6002A27 RVA=0x1B2CC60");
        }
    }

    [Token(Token = "0x4001EE6")]
    private const float DROP_ITEM_PERIOD = 30f;

    [Token(Token = "0x4001EE7")]
    private const float FIND_ITEM_PERIOD = 30f;

    [Token(Token = "0x4001EE8")]
    [FieldOffset(Offset = "0x18")]
    private float _period;

    [Token(Token = "0x4001EE9")]
    [FieldOffset(Offset = "0x1C")]
    private float _periodGo;

    [Token(Token = "0x4001EEA")]
    [FieldOffset(Offset = "0x20")]
    private Vector3 _pointToDrop;

    [Token(Token = "0x4001EEB")]
    [FieldOffset(Offset = "0x30")]
    [CanBeNull]
    private string _itemToDrop;

    [Token(Token = "0x4001EEC")]
    [FieldOffset(Offset = "0x38")]
    private float _nextPossibleDropTime;

    [Token(Token = "0x4001EED")]
    [FieldOffset(Offset = "0x3C")]
    private bool _havePlace;

    [Token(Token = "0x4001EEE")]
    [FieldOffset(Offset = "0x40")]
    private float _comeTime;

    [Token(Token = "0x6002A1F")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotPlanDropItem(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A1F token=0x6002A1F RVA=0x700780");
    }

    [Token(Token = "0x6002A20")]
    [Address(RVA = "0x1B2C080", Offset = "0x1B2AA80", VA = "0x181B2C080")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A20 token=0x6002A20 RVA=0x1B2C080");
    }

    [Token(Token = "0x6002A21")]
    [Address(RVA = "0x1B2C490", Offset = "0x1B2AE90", VA = "0x181B2C490")]
    public bool WantDropItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A21 token=0x6002A21 RVA=0x1B2C490");
    }

    [Token(Token = "0x6002A22")]
    [Address(RVA = "0x1B2C520", Offset = "0x1B2AF20", VA = "0x181B2C520")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A22 token=0x6002A22 RVA=0x1B2C520");
    }

    [Token(Token = "0x6002A23")]
    [Address(RVA = "0x1B2C7D0", Offset = "0x1B2B1D0", VA = "0x181B2C7D0")]
    private void FindToDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A23 token=0x6002A23 RVA=0x1B2C7D0");
    }

    [Token(Token = "0x6002A24")]
    [Address(RVA = "0x1B2C9B0", Offset = "0x1B2B3B0", VA = "0x181B2C9B0")]
    private void TryDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A24 token=0x6002A24 RVA=0x1B2C9B0");
    }
}
