// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x2000581")]
public class BotEatDrinkData : BotData
{
    [Token(Token = "0x2000582")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x4001E45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Action callback;

        [Token(Token = "0x4001E46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BotEatDrinkData _003C_003E4__this;

        [Token(Token = "0x4001E47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Callback<IQuickUseItem> _003C_003E9__1;

        [Token(Token = "0x6002915")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002915 token=0x6002915 RVA=0x6C2000");
        }

        [Token(Token = "0x6002916")]
        [Address(RVA = "0x1B19020", Offset = "0x1B17A20", VA = "0x181B19020")]
        internal void _003CApply_003Eb__0(Result<IMedsController> hands)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002916 token=0x6002916 RVA=0x1B19020");
        }

        [Token(Token = "0x6002917")]
        [Address(RVA = "0x1B19150", Offset = "0x1B17B50", VA = "0x181B19150")]
        internal void _003CApply_003Eb__1(Result<IQuickUseItem> applyResult)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002917 token=0x6002917 RVA=0x1B19150");
        }
    }

    [Token(Token = "0x4001E39")]
    private const float SAFE_PERIOD = 30f;

    [Token(Token = "0x4001E3A")]
    private const float START_TIME_OFFSET = 90f;

    [Token(Token = "0x4001E3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private Action<bool> _callback;

    [Token(Token = "0x4001E3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly List<FoodDrink> _itemsToUse;

    [Token(Token = "0x4001E3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private float _nextPossibleUseTime;

    [Token(Token = "0x4001E3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    private float _safeTime;

    [Token(Token = "0x4001E3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private bool _errorPrint;

    [Token(Token = "0x4001E40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x31")]
    private bool _using;

    [Token(Token = "0x4001E41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x32")]
    private bool _haveItems;

    [Token(Token = "0x4001E42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private FoodDrink _foodToUse;

    [Token(Token = "0x4001E43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private IPlayer _lookTo;

    [Token(Token = "0x4001E44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private bool _shallStart;

    [Token(Token = "0x17000672")]
    public bool Using
    {
        [Token(Token = "0x6002909")]
        [Address(RVA = "0xC814D0", Offset = "0xC7FED0", VA = "0x180C814D0")]
        get
        {
            // Reimplemented token=0x06002909 nativeRVA=0xC814D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._using;
        }
        [Token(Token = "0x600290A")]
        [Address(RVA = "0x1B182D0", Offset = "0x1B16CD0", VA = "0x181B182D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600290A token=0x600290A RVA=0x1B182D0"); }
    }

    [Token(Token = "0x600290B")]
    [Address(RVA = "0x1B182F0", Offset = "0x1B16CF0", VA = "0x181B182F0")]
    public BotEatDrinkData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600290B token=0x600290B RVA=0x1B182F0");
    }

    [Token(Token = "0x600290C")]
    [Address(RVA = "0x1B18410", Offset = "0x1B16E10", VA = "0x181B18410")]
    public void StartDo(BotsPairData closest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600290C token=0x600290C RVA=0x1B18410");
    }

    [Token(Token = "0x600290D")]
    [Address(RVA = "0x1B184A0", Offset = "0x1B16EA0", VA = "0x181B184A0")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600290D token=0x600290D RVA=0x1B184A0");
    }

    [Token(Token = "0x600290E")]
    [Address(RVA = "0x1B185A0", Offset = "0x1B16FA0", VA = "0x181B185A0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600290E token=0x600290E RVA=0x1B185A0");
    }

    [Token(Token = "0x600290F")]
    [Address(RVA = "0xD5CA20", Offset = "0xD5B420", VA = "0x180D5CA20")]
    public bool HaveEat()
    {
        // Reimplemented token=0x0600290F nativeRVA=0xD5CA20.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._haveItems;
    }

    [Token(Token = "0x6002910")]
    [Address(RVA = "0x1B18970", Offset = "0x1B17370", VA = "0x181B18970")]
    public void Apply([Optional] int? varianAnim, [Optional] Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002910 token=0x6002910 RVA=0x1B18970");
    }

    [Token(Token = "0x6002911")]
    [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
    public bool HaveActions()
    {
        // Reimplemented token=0x06002911 nativeRVA=0x751BB0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._shallStart;
    }

    [Token(Token = "0x6002912")]
    [Address(RVA = "0x1B18BD0", Offset = "0x1B175D0", VA = "0x181B18BD0")]
    private void UpdatePeriod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002912 token=0x6002912 RVA=0x1B18BD0");
    }

    [Token(Token = "0x6002913")]
    [Address(RVA = "0x1B18CC0", Offset = "0x1B176C0", VA = "0x181B18CC0")]
    private void RefreshItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002913 token=0x6002913 RVA=0x1B18CC0");
    }

    [Token(Token = "0x6002914")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002914 token=0x6002914 RVA=0x6C2000");
    }
}
