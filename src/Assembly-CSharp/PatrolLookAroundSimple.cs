// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200056B")]
public class PatrolLookAroundSimple : BotData, IPatrolLook
{
    [Serializable]
    [Token(Token = "0x200056C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001DC4")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001DC5")]
        [FieldOffset(Offset = "0x8")]
        public static Func<int, float> _003C_003E9__8_0;

        [Token(Token = "0x600286E")]
        [Address(RVA = "0x1B09400", Offset = "0x1B07E00", VA = "0x181B09400")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600286E token=0x600286E RVA=0x1B09400");
        }

        [Token(Token = "0x600286F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600286F token=0x600286F RVA=0x6C2000");
        }

        [Token(Token = "0x6002870")]
        [Address(RVA = "0x1B094A0", Offset = "0x1B07EA0", VA = "0x181B094A0")]
        internal float _003C_002Ector_003Eb__8_0(int x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002870 token=0x6002870 RVA=0x1B094A0");
        }
    }

    [Token(Token = "0x4001DBC")]
    protected const int angCount = 8;

    [Token(Token = "0x4001DBD")]
    [FieldOffset(Offset = "0x18")]
    public int[] shuffledDirections;

    [Token(Token = "0x4001DBE")]
    [FieldOffset(Offset = "0x20")]
    protected BotObserveData botObserveData;

    [Token(Token = "0x4001DBF")]
    [FieldOffset(Offset = "0x28")]
    protected Vector3 _baseLook;

    [Token(Token = "0x4001DC0")]
    [FieldOffset(Offset = "0x34")]
    protected float _nextLookPoint;

    [Token(Token = "0x4001DC1")]
    [FieldOffset(Offset = "0x38")]
    protected float _poseCoef;

    [Token(Token = "0x4001DC2")]
    [FieldOffset(Offset = "0x40")]
    protected PatrollingData data;

    [Token(Token = "0x4001DC3")]
    [FieldOffset(Offset = "0x48")]
    protected int _countPointsToLookRemain;

    [Token(Token = "0x6002868")]
    [Address(RVA = "0x1B08230", Offset = "0x1B06C30", VA = "0x181B08230")]
    public PatrolLookAroundSimple(BotOwner owner, PatrollingData data, BotObserveData botObserveData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002868 token=0x6002868 RVA=0x1B08230");
    }

    [Token(Token = "0x6002869")]
    [Address(RVA = "0x1B086B0", Offset = "0x1B070B0", VA = "0x181B086B0", Slot = "7")]
    public virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002869 token=0x6002869 RVA=0x1B086B0");
    }

    [Token(Token = "0x600286A")]
    [Address(RVA = "0x1B08F00", Offset = "0x1B07900", VA = "0x181B08F00", Slot = "5")]
    public void SetDefault(bool max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600286A token=0x600286A RVA=0x1B08F00");
    }

    [Token(Token = "0x600286B")]
    [Address(RVA = "0x1B08F90", Offset = "0x1B07990", VA = "0x181B08F90", Slot = "6")]
    public void SetComeToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600286B token=0x600286B RVA=0x1B08F90");
    }

    [Token(Token = "0x600286C")]
    [Address(RVA = "0x1B09050", Offset = "0x1B07A50", VA = "0x181B09050")]
    protected float GetLookTime(PatrolPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600286C token=0x600286C RVA=0x1B09050");
    }

    [Token(Token = "0x600286D")]
    [Address(RVA = "0x1B09120", Offset = "0x1B07B20", VA = "0x181B09120")]
    protected Vector3 Test4Sides(Vector3 dir, Vector3 headPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600286D token=0x600286D RVA=0x1B09120");
    }
}
