// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x200124D")]
public class SeasonAmbientSoundPlayer : BaseRandomAmbientSoundPlayer, ISeasonDependent
{
    [Serializable]
    [Token(Token = "0x200124E")]
    public class SeasonSoundBanks : SerializableEnumDictionary<ESeasonStatus, SoundBank>
    {
        [Token(Token = "0x600780F")]
        [Address(RVA = "0x22421B0", Offset = "0x2240BB0", VA = "0x1822421B0")]
        public SeasonSoundBanks()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600780F token=0x600780F RVA=0x22421B0");
        }
    }

    [Serializable]
    [Token(Token = "0x200124F")]
    public class SeasonRandomTimeRange : SerializableEnumDictionary<ESeasonStatus, Vector2>
    {
        [Token(Token = "0x6007810")]
        [Address(RVA = "0x22421F0", Offset = "0x2240BF0", VA = "0x1822421F0")]
        public SeasonRandomTimeRange()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007810 token=0x6007810 RVA=0x22421F0");
        }
    }

    [Token(Token = "0x4006FA3")]
    [FieldOffset(Offset = "0x120")]
    [HideInInspector]
    [SerializeField]
    private SeasonSoundBanks _seasonAmbientBanks;

    [Token(Token = "0x4006FA4")]
    [FieldOffset(Offset = "0x128")]
    [HideInInspector]
    [SerializeField]
    private SeasonRandomTimeRange _seasonRandomTimeRange;

    [Token(Token = "0x4006FA5")]
    [FieldOffset(Offset = "0x130")]
    private SoundBank _currentBank;

    [Token(Token = "0x4006FA6")]
    [FieldOffset(Offset = "0x138")]
    private bool _seasonInitialized;

    [Token(Token = "0x4006FA7")]
    [FieldOffset(Offset = "0x139")]
    private ESeasonStatus _currentSeason;

    [Token(Token = "0x17001235")]
    protected override SoundBank CurrentBank
    {
        [Token(Token = "0x6007808")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290", Slot = "35")]
        get
        {
            // Reimplemented token=0x06007808 nativeRVA=0x723290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentBank;
        }
        [Token(Token = "0x6007809")]
        [Address(RVA = "0x7232A0", Offset = "0x721CA0", VA = "0x1807232A0", Slot = "36")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007809 token=0x6007809 RVA=0x7232A0"); }
    }

    [Token(Token = "0x600780A")]
    [Address(RVA = "0x2241D70", Offset = "0x2240770", VA = "0x182241D70", Slot = "38")]
    protected override float GetRandomDelay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600780A token=0x600780A RVA=0x2241D70");
    }

    [Token(Token = "0x600780B")]
    [Address(RVA = "0x2241E40", Offset = "0x2240840", VA = "0x182241E40")]
    private bool TryGetSoundBankBySeason(ESeasonStatus seasonStatus, out SoundBank bank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600780B token=0x600780B RVA=0x2241E40");
    }

    [Token(Token = "0x600780C")]
    [Address(RVA = "0x2241F90", Offset = "0x2240990", VA = "0x182241F90", Slot = "39")]
    public void SetSeasonStatus(ESeasonStatus targetSeasonStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600780C token=0x600780C RVA=0x2241F90");
    }

    [Token(Token = "0x600780D")]
    [Address(RVA = "0x2242150", Offset = "0x2240B50", VA = "0x182242150", Slot = "29")]
    protected override bool CanPlay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600780D token=0x600780D RVA=0x2242150");
    }

    [Token(Token = "0x600780E")]
    [Address(RVA = "0x2238080", Offset = "0x2236A80", VA = "0x182238080")]
    public SeasonAmbientSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600780E token=0x600780E RVA=0x2238080");
    }
}
