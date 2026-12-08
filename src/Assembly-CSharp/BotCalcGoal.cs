// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004EA")]
public class BotCalcGoal : BotData
{
    [Token(Token = "0x20004EB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x4001B22")]
        [FieldOffset(Offset = "0x10")]
        public BotOwner bot;

        [Token(Token = "0x6002491")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002491 token=0x6002491 RVA=0x6C2000");
        }

        [Token(Token = "0x6002492")]
        [Address(RVA = "0x1AAA810", Offset = "0x1AA9210", VA = "0x181AAA810")]
        internal bool _003CCalcPosition2Search_003Eb__0(PlaceForCheck check)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002492 token=0x6002492 RVA=0x1AAA810");
        }

        [Token(Token = "0x6002493")]
        [Address(RVA = "0x1AAAA00", Offset = "0x1AA9400", VA = "0x181AAAA00")]
        internal bool _003CCalcPosition2Search_003Eb__1(PlaceForCheck check)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002493 token=0x6002493 RVA=0x1AAAA00");
        }

        [Token(Token = "0x6002494")]
        [Address(RVA = "0x1AAABE0", Offset = "0x1AA95E0", VA = "0x181AAABE0")]
        internal bool _003CCalcPosition2Search_003Eb__2(PlaceForCheck check)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002494 token=0x6002494 RVA=0x1AAABE0");
        }
    }

    [Token(Token = "0x4001B21")]
    [FieldOffset(Offset = "0x18")]
    private float _nextCheckGoalIfHaveEnemy;

    [Token(Token = "0x170005CA")]
    public List<PlaceForCheck> PlacesForCheck
    {
        [Token(Token = "0x6002486")]
        [Address(RVA = "0x1AA9120", Offset = "0x1AA7B20", VA = "0x181AA9120")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002486 token=0x6002486 RVA=0x1AA9120"); }
    }

    [Token(Token = "0x6002487")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotCalcGoal(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002487 token=0x6002487 RVA=0x700780");
    }

    [Token(Token = "0x6002488")]
    [Address(RVA = "0x1AA9150", Offset = "0x1AA7B50", VA = "0x181AA9150")]
    public void CalcGoalForBot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002488 token=0x6002488 RVA=0x1AA9150");
    }

    [Token(Token = "0x6002489")]
    [Address(RVA = "0x1AA92D0", Offset = "0x1AA7CD0", VA = "0x181AA92D0")]
    private void CalcGoalTarget(bool withDropEnemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002489 token=0x6002489 RVA=0x1AA92D0");
    }

    [Token(Token = "0x600248A")]
    [Address(RVA = "0x1AA94A0", Offset = "0x1AA7EA0", VA = "0x181AA94A0")]
    private PlaceForCheck CalcPosition2Search(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600248A token=0x600248A RVA=0x1AA94A0");
    }

    [Token(Token = "0x600248B")]
    [Address(RVA = "0x1AA9BB0", Offset = "0x1AA85B0", VA = "0x181AA9BB0")]
    private double CalculateCoef(BotOwner owner, double sec, float dist, float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600248B token=0x600248B RVA=0x1AA9BB0");
    }

    [Token(Token = "0x600248C")]
    [Address(RVA = "0x1AA9C00", Offset = "0x1AA8600", VA = "0x181AA9C00")]
    private PlaceForCheck SetPointAsGoalIfClose(BotOwner bot, Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600248C token=0x600248C RVA=0x1AA9C00");
    }

    [Token(Token = "0x600248D")]
    [Address(RVA = "0x1AA9D30", Offset = "0x1AA8730", VA = "0x181AA9D30")]
    private PlaceForCheck CreatePlaceForChecking(Vector3 suspectedPoint, PlaceForCheckType type, bool canUseCovrPoints = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600248D token=0x600248D RVA=0x1AA9D30");
    }

    [Token(Token = "0x600248E")]
    [Address(RVA = "0x1AAA000", Offset = "0x1AA8A00", VA = "0x181AAA000")]
    private PlaceForCheck CheckOnDestinations(BotOwner bot, Vector3 target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600248E token=0x600248E RVA=0x1AAA000");
    }

    [Token(Token = "0x600248F")]
    [Address(RVA = "0x1AAA270", Offset = "0x1AA8C70", VA = "0x181AAA270")]
    private void FindMinIndex(BotOwner bot, Func<PlaceForCheck, bool> condiction, out int minIndex, out double minPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600248F token=0x600248F RVA=0x1AAA270");
    }

    [Token(Token = "0x6002490")]
    [Address(RVA = "0x1AAA5B0", Offset = "0x1AA8FB0", VA = "0x181AAA5B0")]
    private bool CheckIsLastPositionOld(float newestPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002490 token=0x6002490 RVA=0x1AAA5B0");
    }
}
