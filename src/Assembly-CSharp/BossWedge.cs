// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.AI;

[Token(Token = "0x20002F8")]
public class BossWedge : ABossLogic
{
    [Serializable]
    [Token(Token = "0x20002F9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000F88")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000F89")]
        [FieldOffset(Offset = "0x8")]
        public static Func<AIPlaceInfo, bool> _003C_003E9__17_1;

        [Token(Token = "0x4000F8A")]
        [FieldOffset(Offset = "0x10")]
        public static Func<AIPlaceInfoWedgeStopAmbush, string> _003C_003E9__30_0;

        [Token(Token = "0x600129C")]
        [Address(RVA = "0x750BC0", Offset = "0x74F5C0", VA = "0x180750BC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600129C token=0x600129C RVA=0x750BC0");
        }

        [Token(Token = "0x600129D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600129D token=0x600129D RVA=0x6C2000");
        }

        [Token(Token = "0x600129E")]
        [Address(RVA = "0x750C60", Offset = "0x74F660", VA = "0x180750C60")]
        internal bool _003C_002Ector_003Eb__17_1(AIPlaceInfo x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600129E token=0x600129E RVA=0x750C60");
        }

        [Token(Token = "0x600129F")]
        [Address(RVA = "0x750CE0", Offset = "0x74F6E0", VA = "0x180750CE0")]
        internal string _003CInitStopAmbushSubscriptions_003Eb__30_0(AIPlaceInfoWedgeStopAmbush z)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600129F token=0x600129F RVA=0x750CE0");
        }
    }

    [Token(Token = "0x4000F7C")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool PeriodHold__BackingField;

    [Token(Token = "0x4000F7D")]
    [FieldOffset(Offset = "0x21")]
    [CompilerGenerated]
    private bool AmbushPossible__BackingField;

    [Token(Token = "0x4000F7E")]
    [FieldOffset(Offset = "0x28")]
    private AIPeriodAction _periodCheckVision;

    [Token(Token = "0x4000F7F")]
    private const float CHEAT_VISION_DIST = 30f;

    [Token(Token = "0x4000F80")]
    private const int DEAD_NEED_TO_CHEAT_VISION = -1;

    [Token(Token = "0x4000F81")]
    [FieldOffset(Offset = "0x30")]
    private List<AIPlaceInfo> _allWedgeZones;

    [Token(Token = "0x4000F82")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<AIPlaceInfoWedgeStopAmbush> _stopAmbushPlaces;

    [Token(Token = "0x4000F83")]
    private const float STOP_AMBUSH_RADIUS = 50f;

    [Token(Token = "0x4000F84")]
    [FieldOffset(Offset = "0x40")]
    private int _myPartyDead;

    [Token(Token = "0x4000F85")]
    [FieldOffset(Offset = "0x44")]
    private bool _useCheatVision;

    [Token(Token = "0x4000F86")]
    [FieldOffset(Offset = "0x48")]
    private readonly BossWedgeFlankNavMetrics _flankNavMetrics;

    [Token(Token = "0x4000F87")]
    [FieldOffset(Offset = "0x50")]
    private float _nextChangeLook;

    [Token(Token = "0x17000457")]
    public bool PeriodHold
    {
        [Token(Token = "0x6001276")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001276 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PeriodHold__BackingField;
        }
        [Token(Token = "0x6001277")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06001277 nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PeriodHold__BackingField = value;
        }
    }

    [Token(Token = "0x17000458")]
    public bool AmbushPossible
    {
        [Token(Token = "0x6001278")]
        [Address(RVA = "0x6C3770", Offset = "0x6C2170", VA = "0x1806C3770")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001278 nativeRVA=0x6C3770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AmbushPossible__BackingField;
        }
        [Token(Token = "0x6001279")]
        [Address(RVA = "0x6C3780", Offset = "0x6C2180", VA = "0x1806C3780")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06001279 nativeRVA=0x6C3780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AmbushPossible__BackingField = value;
        }
    }

    [Token(Token = "0x600127A")]
    [Address(RVA = "0x74AF10", Offset = "0x749910", VA = "0x18074AF10")]
    public BossWedge(BotOwner owner, BotBoss bossLogic, bool useCheatVision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600127A token=0x600127A RVA=0x74AF10");
    }

    [Token(Token = "0x600127B")]
    [Address(RVA = "0x74B820", Offset = "0x74A220", VA = "0x18074B820")]
    private void OnMemberRemove(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600127B token=0x600127B RVA=0x74B820");
    }

    [Token(Token = "0x600127C")]
    [Address(RVA = "0x74B910", Offset = "0x74A310", VA = "0x18074B910")]
    private void AddDelays()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600127C token=0x600127C RVA=0x74B910");
    }

    [Token(Token = "0x600127D")]
    [Address(RVA = "0x74B920", Offset = "0x74A320", VA = "0x18074B920")]
    private void PeriodSetInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600127D token=0x600127D RVA=0x74B920");
    }

    [Token(Token = "0x600127E")]
    [Address(RVA = "0x74BDB0", Offset = "0x74A7B0", VA = "0x18074BDB0")]
    private WedgesController GetWedgesController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600127E token=0x600127E RVA=0x74BDB0");
    }

    [Token(Token = "0x600127F")]
    [Address(RVA = "0x74BE30", Offset = "0x74A830", VA = "0x18074BE30")]
    private void PlantOneRandomRewarmMine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600127F token=0x600127F RVA=0x74BE30");
    }

    [Token(Token = "0x6001280")]
    [Address(RVA = "0x74CD10", Offset = "0x74B710", VA = "0x18074CD10", Slot = "4")]
    public override void SetPatrolMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001280 token=0x6001280 RVA=0x74CD10");
    }

    [Token(Token = "0x6001281")]
    [Address(RVA = "0x74CEA0", Offset = "0x74B8A0", VA = "0x18074CEA0", Slot = "9")]
    public override void CopyData(ABossLogic bossBossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001281 token=0x6001281 RVA=0x74CEA0");
    }

    [Token(Token = "0x6001282")]
    [Address(RVA = "0x74D020", Offset = "0x74BA20", VA = "0x18074D020")]
    public void RegisterAttackMovingFlankToPointStarted(BotOwner starter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001282 token=0x6001282 RVA=0x74D020");
    }

    [Token(Token = "0x6001283")]
    [Address(RVA = "0x74D0D0", Offset = "0x74BAD0", VA = "0x18074D0D0")]
    public bool ShallDeferFlankBecauseRecentGroupFlank(BotOwner requestingBot, out BotLogicDecision substituteDecision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001283 token=0x6001283 RVA=0x74D0D0");
    }

    [Token(Token = "0x6001284")]
    [Address(RVA = "0x74D280", Offset = "0x74BC80", VA = "0x18074D280")]
    public bool ShallHoldBecauseRecentGroupGoToEnemy(BotOwner requestingBot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001284 token=0x6001284 RVA=0x74D280");
    }

    [Token(Token = "0x6001285")]
    [Address(RVA = "0x74D2A0", Offset = "0x74BCA0", VA = "0x18074D2A0")]
    public void RegisterGoToEnemyStarted(BotOwner starter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001285 token=0x6001285 RVA=0x74D2A0");
    }

    [Token(Token = "0x6001286")]
    [Address(RVA = "0x74D350", Offset = "0x74BD50", VA = "0x18074D350", Slot = "5")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001286 token=0x6001286 RVA=0x74D350");
    }

    [Token(Token = "0x6001287")]
    [Address(RVA = "0x74D4D0", Offset = "0x74BED0", VA = "0x18074D4D0")]
    private void InitStopAmbushSubscriptions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001287 token=0x6001287 RVA=0x74D4D0");
    }

    [Token(Token = "0x6001288")]
    [Address(RVA = "0x74DF10", Offset = "0x74C910", VA = "0x18074DF10")]
    private static Vector3 GetStopAmbushPlaceCenter(AIPlaceInfoWedgeStopAmbush place)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001288 token=0x6001288 RVA=0x74DF10");
    }

    [Token(Token = "0x6001289")]
    [Address(RVA = "0x74E180", Offset = "0x74CB80", VA = "0x18074E180")]
    private void OnStopAmbushZonePlayerEnter(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001289 token=0x6001289 RVA=0x74E180");
    }

    [Token(Token = "0x600128A")]
    [Address(RVA = "0x74E620", Offset = "0x74D020", VA = "0x18074E620")]
    private void UnsubscribeStopAmbushPlaces()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600128A token=0x600128A RVA=0x74E620");
    }

    [Token(Token = "0x600128B")]
    [Address(RVA = "0x74E9A0", Offset = "0x74D3A0", VA = "0x18074E9A0")]
    public bool WannaHelp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600128B token=0x600128B RVA=0x74E9A0");
    }

    [Token(Token = "0x600128C")]
    [Address(RVA = "0x74EA30", Offset = "0x74D430", VA = "0x18074EA30")]
    public bool IsEnemyAtMyZone(IPlayer enemy, out AIPlaceInfo place)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600128C token=0x600128C RVA=0x74EA30");
    }

    [Token(Token = "0x600128D")]
    [Address(RVA = "0x74ECA0", Offset = "0x74D6A0", VA = "0x18074ECA0", Slot = "6")]
    public override void BossLogicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600128D token=0x600128D RVA=0x74ECA0");
    }

    [Token(Token = "0x600128E")]
    [Address(RVA = "0x74ECD0", Offset = "0x74D6D0", VA = "0x18074ECD0", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600128E token=0x600128E RVA=0x74ECD0");
    }

    [Token(Token = "0x600128F")]
    [Address(RVA = "0x74EE30", Offset = "0x74D830", VA = "0x18074EE30")]
    public AIPlaceInfo FindClosesPlaceExecpt(AIPlaceInfo enemyZone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600128F token=0x600128F RVA=0x74EE30");
    }

    [Token(Token = "0x6001290")]
    [Address(RVA = "0x74FD60", Offset = "0x74E760", VA = "0x18074FD60")]
    private static Vector3 GetZoneCenter(AIPlaceInfo zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001290 token=0x6001290 RVA=0x74FD60");
    }

    [Token(Token = "0x6001291")]
    [Address(RVA = "0x7500A0", Offset = "0x74EAA0", VA = "0x1807500A0")]
    private static bool TryCalcNavMeshPath(Vector3 from, Vector3 to, NavMeshPath path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001291 token=0x6001291 RVA=0x7500A0");
    }

    [Token(Token = "0x6001292")]
    [Address(RVA = "0x7501A0", Offset = "0x74EBA0", VA = "0x1807501A0")]
    private static float ComputePassRisk01(float minDistToEnemySqr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001292 token=0x6001292 RVA=0x7501A0");
    }

    [Token(Token = "0x6001293")]
    [Address(RVA = "0x7501E0", Offset = "0x74EBE0", VA = "0x1807501E0")]
    private static float ComputeEnemyProximityRisk01(float distToEnemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001293 token=0x6001293 RVA=0x7501E0");
    }

    [Token(Token = "0x6001294")]
    [Address(RVA = "0x750220", Offset = "0x74EC20", VA = "0x180750220")]
    private static float ComputeTowardEnemyRisk01(Vector3 ownerPos, Vector3 zonePos, Vector3 enemyPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001294 token=0x6001294 RVA=0x750220");
    }

    [Token(Token = "0x6001295")]
    [Address(RVA = "0x750470", Offset = "0x74EE70", VA = "0x180750470")]
    private static float MinDistanceSqrToPolylineXZ(Vector3 point, Vector3[] corners)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001295 token=0x6001295 RVA=0x750470");
    }

    [Token(Token = "0x6001296")]
    [Address(RVA = "0x750650", Offset = "0x74F050", VA = "0x180750650")]
    private static float DistancePointToSegmentSqrXZ(Vector3 p, Vector3 a, Vector3 b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001296 token=0x6001296 RVA=0x750650");
    }

    [Token(Token = "0x6001297")]
    [Address(RVA = "0x750720", Offset = "0x74F120", VA = "0x180750720")]
    private static bool PolylineIntersectsBoundsXZ(Vector3[] corners, Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001297 token=0x6001297 RVA=0x750720");
    }

    [Token(Token = "0x6001298")]
    [Address(RVA = "0x7507F0", Offset = "0x74F1F0", VA = "0x1807507F0")]
    private static bool SegmentIntersectsBoundsXZ(Vector3 a, Vector3 b, Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001298 token=0x6001298 RVA=0x7507F0");
    }

    [Token(Token = "0x6001299")]
    [Address(RVA = "0x7509B0", Offset = "0x74F3B0", VA = "0x1807509B0")]
    public bool WannaChangeLook(bool isShootFromCover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001299 token=0x6001299 RVA=0x7509B0");
    }

    [Token(Token = "0x600129A")]
    [Address(RVA = "0x750AC0", Offset = "0x74F4C0", VA = "0x180750AC0")]
    public void ChangeHold(float nextHold, float nextLook)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600129A token=0x600129A RVA=0x750AC0");
    }

    [Token(Token = "0x600129B")]
    [Address(RVA = "0x750B80", Offset = "0x74F580", VA = "0x180750B80")]
    [CompilerGenerated]
    private bool _003C_002Ector_003Eb__17_0(AIPlaceInfo x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600129B token=0x600129B RVA=0x750B80");
    }
}
