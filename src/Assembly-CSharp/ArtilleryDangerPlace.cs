// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005CF")]
public class ArtilleryDangerPlace : BotData
{
    [Serializable]
    [Token(Token = "0x20005D0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001FAF")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001FB0")]
        [FieldOffset(Offset = "0x8")]
        public static Func<CustomNavigationPoint, bool> _003C_003E9__20_0;

        [Token(Token = "0x6002B75")]
        [Address(RVA = "0x1B4BCF0", Offset = "0x1B4A6F0", VA = "0x181B4BCF0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B75 token=0x6002B75 RVA=0x1B4BCF0");
        }

        [Token(Token = "0x6002B76")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B76 token=0x6002B76 RVA=0x6C2000");
        }

        [Token(Token = "0x6002B77")]
        [Address(RVA = "0x1B4BD90", Offset = "0x1B4A790", VA = "0x181B4BD90")]
        internal bool _003CActivateDangerPlace_003Eb__20_0(CustomNavigationPoint coverPoint)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B77 token=0x6002B77 RVA=0x1B4BD90");
        }
    }

    [Token(Token = "0x4001FA7")]
    [FieldOffset(Offset = "0x18")]
    public bool WasInGoodCover;

    [Token(Token = "0x4001FA8")]
    [FieldOffset(Offset = "0x19")]
    public bool NeedLay;

    [Token(Token = "0x4001FA9")]
    [FieldOffset(Offset = "0x20")]
    public Dictionary<string, List<CustomNavigationPoint>> ActiveZonesSpottedCovers;

    [Token(Token = "0x4001FAA")]
    [FieldOffset(Offset = "0x28")]
    private float _nextActivationTime;

    [Token(Token = "0x4001FAB")]
    [FieldOffset(Offset = "0x2C")]
    private float _lastCheckTime;

    [Token(Token = "0x4001FAC")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<string> _zonesToRemove;

    [Token(Token = "0x4001FAD")]
    [FieldOffset(Offset = "0x38")]
    private float _maxActiveZoneRadius;

    [Token(Token = "0x4001FAE")]
    [FieldOffset(Offset = "0x3C")]
    public bool _NoReactionToArtillery;

    [Token(Token = "0x170006C6")]
    public bool IsActive
    {
        [Token(Token = "0x6002B66")]
        [Address(RVA = "0x1B487C0", Offset = "0x1B471C0", VA = "0x181B487C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B66 token=0x6002B66 RVA=0x1B487C0"); }
    }

    [Token(Token = "0x170006C7")]
    public float MaxDangerRadius
    {
        [Token(Token = "0x6002B67")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x06002B67 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxActiveZoneRadius;
        }
    }

    [Token(Token = "0x6002B68")]
    [Address(RVA = "0x1B48810", Offset = "0x1B47210", VA = "0x181B48810")]
    public ArtilleryDangerPlace(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B68 token=0x6002B68 RVA=0x1B48810");
    }

    [Token(Token = "0x6002B69")]
    [Address(RVA = "0x1B489E0", Offset = "0x1B473E0", VA = "0x181B489E0")]
    public bool ShallEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B69 token=0x6002B69 RVA=0x1B489E0");
    }

    [Token(Token = "0x6002B6A")]
    [Address(RVA = "0x1B490F0", Offset = "0x1B47AF0", VA = "0x181B490F0")]
    public bool ShallRunAway()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B6A token=0x6002B6A RVA=0x1B490F0");
    }

    [Token(Token = "0x6002B6B")]
    [Address(RVA = "0x1B49960", Offset = "0x1B48360", VA = "0x181B49960")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B6B token=0x6002B6B RVA=0x1B49960");
    }

    [Token(Token = "0x6002B6C")]
    [Address(RVA = "0x1B49AE0", Offset = "0x1B484E0", VA = "0x181B49AE0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B6C token=0x6002B6C RVA=0x1B49AE0");
    }

    [Token(Token = "0x6002B6D")]
    [Address(RVA = "0x1B49B70", Offset = "0x1B48570", VA = "0x181B49B70")]
    public void OnArtilleryEnd(string zoneId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B6D token=0x6002B6D RVA=0x1B49B70");
    }

    [Token(Token = "0x6002B6E")]
    [Address(RVA = "0x1B49C30", Offset = "0x1B48630", VA = "0x181B49C30")]
    public (string, ShellingZoneBotData) GetClosestZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B6E token=0x6002B6E RVA=0x1B49C30");
    }

    [Token(Token = "0x6002B6F")]
    [Address(RVA = "0x1B4A230", Offset = "0x1B48C30", VA = "0x181B4A230")]
    private void TryActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B6F token=0x6002B6F RVA=0x1B4A230");
    }

    [Token(Token = "0x6002B70")]
    [Address(RVA = "0x1B4A580", Offset = "0x1B48F80", VA = "0x181B4A580")]
    private void ActivateDangerPlace(string zoneId, ShellingZoneBotData zoneData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B70 token=0x6002B70 RVA=0x1B4A580");
    }

    [Token(Token = "0x6002B71")]
    [Address(RVA = "0x1B4AEF0", Offset = "0x1B498F0", VA = "0x181B4AEF0")]
    private void UpdateSpottedCovers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B71 token=0x6002B71 RVA=0x1B4AEF0");
    }

    [Token(Token = "0x6002B72")]
    [Address(RVA = "0x1B4B220", Offset = "0x1B49C20", VA = "0x181B4B220")]
    private void RemoveActiveZonesIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B72 token=0x6002B72 RVA=0x1B4B220");
    }

    [Token(Token = "0x6002B73")]
    [Address(RVA = "0x1B4B6F0", Offset = "0x1B4A0F0", VA = "0x181B4B6F0")]
    private void UpdateMaxDangerRadius()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B73 token=0x6002B73 RVA=0x1B4B6F0");
    }

    [Token(Token = "0x6002B74")]
    [Address(RVA = "0x1B4B970", Offset = "0x1B4A370", VA = "0x181B4B970")]
    public Vector3 GetAveragePositionOfAllZonesCenters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B74 token=0x6002B74 RVA=0x1B4B970");
    }
}
