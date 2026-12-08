// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20007D6")]
public sealed class BotHalloweenEvent
{
    [Serializable]
    [Token(Token = "0x20007D7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4002E04")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4002E05")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BotOwner, bool> _003C_003E9__35_0;

        [Token(Token = "0x4002E06")]
        [FieldOffset(Offset = "0x10")]
        public static Func<BotOwner, bool> _003C_003E9__40_0;

        [Token(Token = "0x6003761")]
        [Address(RVA = "0x1C64E00", Offset = "0x1C63800", VA = "0x181C64E00")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003761 token=0x6003761 RVA=0x1C64E00");
        }

        [Token(Token = "0x6003762")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003762 token=0x6003762 RVA=0x6C2000");
        }

        [Token(Token = "0x6003763")]
        [Address(RVA = "0x1C64EA0", Offset = "0x1C638A0", VA = "0x181C64EA0")]
        internal bool _003CCheckOnFinalTime_003Eb__35_0(BotOwner x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003763 token=0x6003763 RVA=0x1C64EA0");
        }

        [Token(Token = "0x6003764")]
        [Address(RVA = "0x1C64EF0", Offset = "0x1C638F0", VA = "0x181C64EF0")]
        internal bool _003CCheckOnSectantsCount_003Eb__40_0(BotOwner x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003764 token=0x6003764 RVA=0x1C64EF0");
        }
    }

    [Token(Token = "0x4002DF0")]
    public const string ZRYACHIY_PEAACE_KILL = "ZryachiyPeaceKill";

    [Token(Token = "0x4002DF1")]
    public const string ZRYACHIY_SUMMON_COMPLETE = "SummonComplete";

    [Token(Token = "0x4002DF2")]
    public const string ZRYACHIY_SUMMON_FAIL = "SummonFail";

    [Token(Token = "0x4002DF3")]
    public const string FIRST_CONTACT = "HalloweenFirstContact";

    [Token(Token = "0x4002DF4")]
    public const string FIRST_KILL = "HalloweenFirstKill";

    [Token(Token = "0x4002DF5")]
    public const int CULTIST_ANIMATION_LAYER = 17;

    [Token(Token = "0x4002DF6")]
    [FieldOffset(Offset = "0x10")]
    public int ToCircle;

    [Token(Token = "0x4002DF7")]
    [FieldOffset(Offset = "0x14")]
    public bool IsEventRaised;

    [Token(Token = "0x4002DF8")]
    [FieldOffset(Offset = "0x18")]
    private readonly BotsEventsController _allEvents;

    [Token(Token = "0x4002DF9")]
    [FieldOffset(Offset = "0x20")]
    private readonly BotSpawner _spawner;

    [Token(Token = "0x4002DFA")]
    [FieldOffset(Offset = "0x28")]
    private readonly AIPlaceInfoHolder _placesInfo;

    [Token(Token = "0x4002DFB")]
    [FieldOffset(Offset = "0x30")]
    private readonly int _eventTime;

    [Token(Token = "0x4002DFC")]
    [FieldOffset(Offset = "0x38")]
    private AIPlaceInfoHalloweenCircle _targetCircle;

    [Token(Token = "0x4002DFD")]
    [FieldOffset(Offset = "0x40")]
    private bool _ritualStarted;

    [Token(Token = "0x4002DFE")]
    [FieldOffset(Offset = "0x44")]
    private float _endSummon;

    [Token(Token = "0x4002DFF")]
    [FieldOffset(Offset = "0x48")]
    private bool _firstContact;

    [Token(Token = "0x4002E00")]
    [FieldOffset(Offset = "0x49")]
    private bool _firstKill;

    [Token(Token = "0x4002E01")]
    [FieldOffset(Offset = "0x4C")]
    private int _ownerSectantGroup;

    [Token(Token = "0x4002E02")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly HashSet<int> PlayersIdsToKill__BackingField;

    [Token(Token = "0x4002E03")]
    [FieldOffset(Offset = "0x58")]
    public HashSet<int> PlayersRaidIdsToKill;

    [Token(Token = "0x1700091A")]
    public AIPlaceInfoHolder PlacesInfo
    {
        [Token(Token = "0x600374E")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600374E nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._placesInfo;
        }
    }

    [Token(Token = "0x1700091B")]
    public HashSet<int> PlayersIdsToKill
    {
        [Token(Token = "0x600374F")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600374F nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayersIdsToKill__BackingField;
        }
    }

    [Token(Token = "0x1700091C")]
    public AIPlaceInfoHalloweenCircle TargetCircle
    {
        [Token(Token = "0x6003750")]
        [Address(RVA = "0x1C62D00", Offset = "0x1C61700", VA = "0x181C62D00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003750 token=0x6003750 RVA=0x1C62D00"); }
    }

    [Token(Token = "0x6003751")]
    [Address(RVA = "0x1C63310", Offset = "0x1C61D10", VA = "0x181C63310")]
    public BotHalloweenEvent(BotsEventsController allEvents, BotSpawner spawner, AIPlaceInfoHolder placesInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003751 token=0x6003751 RVA=0x1C63310");
    }

    [Token(Token = "0x6003752")]
    [Address(RVA = "0x1C63760", Offset = "0x1C62160", VA = "0x181C63760")]
    private void OnBotRemove(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003752 token=0x6003752 RVA=0x1C63760");
    }

    [Token(Token = "0x6003753")]
    [Address(RVA = "0x1C637C0", Offset = "0x1C621C0", VA = "0x181C637C0")]
    public void StartRitual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003753 token=0x6003753 RVA=0x1C637C0");
    }

    [Token(Token = "0x6003754")]
    [Address(RVA = "0x1C63AF0", Offset = "0x1C624F0", VA = "0x181C63AF0")]
    public void AddToKill(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003754 token=0x6003754 RVA=0x1C63AF0");
    }

    [Token(Token = "0x6003755")]
    [Address(RVA = "0x1C63BE0", Offset = "0x1C625E0", VA = "0x181C63BE0")]
    public void PeaceZryachiyKilled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003755 token=0x6003755 RVA=0x1C63BE0");
    }

    [Token(Token = "0x6003756")]
    [Address(RVA = "0x1C63DD0", Offset = "0x1C627D0", VA = "0x181C63DD0")]
    private void RaiseSpawnEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003756 token=0x6003756 RVA=0x1C63DD0");
    }

    [Token(Token = "0x6003757")]
    [Address(RVA = "0x1C63EB0", Offset = "0x1C628B0", VA = "0x181C63EB0")]
    public void RitualCompleted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003757 token=0x6003757 RVA=0x1C63EB0");
    }

    [Token(Token = "0x6003758")]
    [Address(RVA = "0x1C641A0", Offset = "0x1C62BA0", VA = "0x181C641A0")]
    public void RitualFail()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003758 token=0x6003758 RVA=0x1C641A0");
    }

    [Token(Token = "0x6003759")]
    [Address(RVA = "0x1C64320", Offset = "0x1C62D20", VA = "0x181C64320")]
    public void UpdateFromBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003759 token=0x6003759 RVA=0x1C64320");
    }

    [Token(Token = "0x600375A")]
    [Address(RVA = "0x1C643A0", Offset = "0x1C62DA0", VA = "0x181C643A0")]
    private void CheckOnFinalTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600375A token=0x600375A RVA=0x1C643A0");
    }

    [Token(Token = "0x600375B")]
    [Address(RVA = "0x1C64630", Offset = "0x1C63030", VA = "0x181C64630")]
    public void FirstContact()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600375B token=0x600375B RVA=0x1C64630");
    }

    [Token(Token = "0x600375C")]
    [Address(RVA = "0x1C64780", Offset = "0x1C63180", VA = "0x181C64780")]
    public void KillFirstSectant()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600375C token=0x600375C RVA=0x1C64780");
    }

    [Token(Token = "0x600375D")]
    [Address(RVA = "0x1C649C0", Offset = "0x1C633C0", VA = "0x181C649C0")]
    public void SetupGroup(int ownerGroupId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600375D token=0x600375D RVA=0x1C649C0");
    }

    [Token(Token = "0x600375E")]
    [Address(RVA = "0x1C649D0", Offset = "0x1C633D0", VA = "0x181C649D0")]
    public bool IsMyGroup(int ownerGroupId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600375E token=0x600375E RVA=0x1C649D0");
    }

    [Token(Token = "0x600375F")]
    [Address(RVA = "0x1C649E0", Offset = "0x1C633E0", VA = "0x181C649E0")]
    public void CheckOnSectantsCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600375F token=0x600375F RVA=0x1C649E0");
    }

    [Token(Token = "0x6003760")]
    [Address(RVA = "0x1C64D30", Offset = "0x1C63730", VA = "0x181C64D30")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003760 token=0x6003760 RVA=0x1C64D30");
    }
}
