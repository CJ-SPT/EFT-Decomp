// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

[Token(Token = "0x2000327")]
public class BotDogFight : BotData
{
    [Token(Token = "0x4001041")]
    private const float DIST_TO_BACK = 2f;

    [Token(Token = "0x4001042")]
    [FieldOffset(Offset = "0x18")]
    private float _nextRecalc;

    [Token(Token = "0x4001043")]
    [FieldOffset(Offset = "0x1C")]
    private float _posibleCheckCanGo;

    [Token(Token = "0x4001044")]
    [FieldOffset(Offset = "0x20")]
    private bool _pursuitInProgress;

    [Token(Token = "0x4001045")]
    [FieldOffset(Offset = "0x28")]
    private readonly NavMeshPath _pathCached;

    [Token(Token = "0x4001046")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private BotDogFightStatus DogFightState__BackingField;

    [Token(Token = "0x170004AD")]
    public BotDogFightStatus DogFightState
    {
        [Token(Token = "0x6001437")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001437 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DogFightState__BackingField;
        }
        [Token(Token = "0x6001438")]
        [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001438 nativeRVA=0x7C6400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DogFightState__BackingField = value;
        }
    }

    [Token(Token = "0x6001439")]
    [Address(RVA = "0x8C6DF0", Offset = "0x8C57F0", VA = "0x1808C6DF0")]
    public BotDogFight([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001439 token=0x6001439 RVA=0x8C6DF0");
    }

    [Token(Token = "0x600143A")]
    [Address(RVA = "0x8C6F40", Offset = "0x8C5940", VA = "0x1808C6F40")]
    private void StartShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600143A token=0x600143A RVA=0x8C6F40");
    }

    [Token(Token = "0x600143B")]
    [Address(RVA = "0x8C6F50", Offset = "0x8C5950", VA = "0x1808C6F50")]
    private bool CheckSpaceForRetreat(out Vector3 trgPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600143B token=0x600143B RVA=0x8C6F50");
    }

    [Token(Token = "0x600143C")]
    [Address(RVA = "0x8C7700", Offset = "0x8C6100", VA = "0x1808C7700")]
    public bool ShallStartCauseHavePlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600143C token=0x600143C RVA=0x8C7700");
    }

    [Token(Token = "0x600143D")]
    [Address(RVA = "0x8C77E0", Offset = "0x8C61E0", VA = "0x1808C77E0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600143D token=0x600143D RVA=0x8C77E0");
    }

    [Token(Token = "0x600143E")]
    [Address(RVA = "0x8C79D0", Offset = "0x8C63D0", VA = "0x1808C79D0")]
    public void Fight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600143E token=0x600143E RVA=0x8C79D0");
    }

    [Token(Token = "0x600143F")]
    [Address(RVA = "0x8C7C10", Offset = "0x8C6610", VA = "0x1808C7C10")]
    private bool IsPathGood(NavMeshPath path, float straighDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600143F token=0x600143F RVA=0x8C7C10");
    }
}
