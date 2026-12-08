// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000314")]
public class BotAttackManager
{
    [Token(Token = "0x4000FE1")]
    private const float UPDATE_TIME = 1f;

    [Token(Token = "0x4000FE2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly BotOwner _owner;

    [Token(Token = "0x4000FE3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private float _updatePointTimer;

    [Token(Token = "0x4000FE4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly CoverSearchDefenceData _coverSearchDefenceData;

    [Token(Token = "0x4000FE5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float LastFailSearch__BackingField;

    [Token(Token = "0x1700048E")]
    public float LastFailSearch
    {
        [Token(Token = "0x60013AF")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060013AF nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastFailSearch__BackingField;
        }
        [Token(Token = "0x60013B0")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060013B0 nativeRVA=0x8BCB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastFailSearch__BackingField = value;
        }
    }

    [Token(Token = "0x60013B1")]
    [Address(RVA = "0x8BCB70", Offset = "0x8BB570", VA = "0x1808BCB70")]
    public BotAttackManager(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B1 token=0x60013B1 RVA=0x8BCB70");
    }

    [Token(Token = "0x60013B2")]
    [Address(RVA = "0x8BCCD0", Offset = "0x8BB6D0", VA = "0x1808BCCD0")]
    public void TryPointGetting(
        bool withShoot,
        CoverSearchType searchType,
        ShootToPoint shoot2point,
        float deistStartSearchSqr,
        Action<CustomNavigationPoint> OnFind,
        [Optional] Action OnFail,
        bool checkCurrent = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B2 token=0x60013B2 RVA=0x8BCCD0");
    }

    [Token(Token = "0x60013B3")]
    [Address(RVA = "0x8BCDE0", Offset = "0x8BB7E0", VA = "0x1808BCDE0")]
    public void TryPointGetting(
        CoverShootType coverShootType,
        CoverSearchType searchType,
        ShootToPoint shoot2point,
        float deistStartSearchSqr,
        Action<CustomNavigationPoint> OnFind,
        [Optional] Action OnFail,
        bool checkCurrent = true,
        bool canChange = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B3 token=0x60013B3 RVA=0x8BCDE0");
    }

    [Token(Token = "0x60013B4")]
    [Address(RVA = "0x8BCEF0", Offset = "0x8BB8F0", VA = "0x1808BCEF0")]
    public void TryPointGetting(
        Vector3 centerPos,
        bool withShoot,
        float distStart2SerachSqr,
        CoverSearchType searchType,
        ShootToPoint shoot2point,
        Action<CustomNavigationPoint> OnFind,
        [Optional] Action OnFail,
        bool checkCurrent = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B4 token=0x60013B4 RVA=0x8BCEF0");
    }

    [Token(Token = "0x60013B5")]
    [Address(RVA = "0x8BCF80", Offset = "0x8BB980", VA = "0x1808BCF80")]
    public void TryPointGetting(CoverSearchData searchData, Action<CustomNavigationPoint> OnFind, Action OnFail)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B5 token=0x60013B5 RVA=0x8BCF80");
    }

    [Token(Token = "0x60013B6")]
    [Address(RVA = "0x8BD0F0", Offset = "0x8BBAF0", VA = "0x1808BD0F0")]
    public void TryPointGetting(
        Vector3 centerPos,
        CoverShootType coverShootType,
        float distStart2SerachSqr,
        CoverSearchType searchType,
        ShootToPoint shoot2point,
        Action<CustomNavigationPoint> OnFind,
        Action OnFail,
        [Optional] [DefaultParameterValue(true)] bool checkCurrent,
        [Optional] [DefaultParameterValue(false)] bool recalcNoTimer,
        [Optional] [DefaultParameterValue(true)] bool useFightLogic,
        [Optional] int? placeInfo
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B6 token=0x60013B6 RVA=0x8BD0F0");
    }

    [Token(Token = "0x60013B7")]
    [Address(RVA = "0x8BD4F0", Offset = "0x8BBEF0", VA = "0x1808BD4F0")]
    public void PointAndPathDetecting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B7 token=0x60013B7 RVA=0x8BD4F0");
    }

    [Token(Token = "0x60013B8")]
    [Address(RVA = "0x8BD550", Offset = "0x8BBF50", VA = "0x1808BD550")]
    public void UpdateNextTick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B8 token=0x60013B8 RVA=0x8BD550");
    }

    [Token(Token = "0x60013B9")]
    [Address(RVA = "0x8BD5B0", Offset = "0x8BBFB0", VA = "0x1808BD5B0")]
    [CanBeNull]
    public CustomNavigationPoint PointToGo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013B9 token=0x60013B9 RVA=0x8BD5B0");
    }

    [Token(Token = "0x60013BA")]
    [Address(RVA = "0x8BDC90", Offset = "0x8BC690", VA = "0x1808BDC90")]
    [CanBeNull]
    public CustomNavigationPoint CheckDestinations()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013BA token=0x60013BA RVA=0x8BDC90");
    }
}
