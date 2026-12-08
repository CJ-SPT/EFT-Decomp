// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.GameRandoms;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Ballistics;

[Token(Token = "0x200363F")]
public class BallisticsCalculator : MonoBehaviour, IBallisticsCalculator
{
    [Token(Token = "0x2003640")]
    private struct Task
    {
        [Token(Token = "0x4011581")]
        [FieldOffset(Offset = "0x0")]
        public readonly float SimulationTime;

        [Token(Token = "0x4011582")]
        [FieldOffset(Offset = "0x8")]
        public readonly Shot Shot;

        [Token(Token = "0x6014CB2")]
        [Address(RVA = "0x14091D0", Offset = "0x1407BD0", VA = "0x1814091D0")]
        public Task(float simulationTime, Shot shot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CB2 token=0x6014CB2 RVA=0x14091D0");
        }
    }

    [Token(Token = "0x4011576")]
    public const int RND_COUNT = 512;

    [Token(Token = "0x4011577")]
    [FieldOffset(Offset = "0x20")]
    private int _fireIndex;

    [Token(Token = "0x4011578")]
    [FieldOffset(Offset = "0x28")]
    public List<Shot> Shots;

    [Token(Token = "0x4011579")]
    [FieldOffset(Offset = "0x30")]
    private List<Shot> _shotsToRelease;

    [Token(Token = "0x401157A")]
    [FieldOffset(Offset = "0x38")]
    private readonly Queue<Task> _schedule;

    [Token(Token = "0x401157B")]
    [FieldOffset(Offset = "0x40")]
    private ShotDelegate _shotDelegate;

    [Token(Token = "0x401157C")]
    [FieldOffset(Offset = "0x48")]
    private readonly List<VisualAmmoInfo> _visualAmmoInfos;

    [Token(Token = "0x401157D")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private PrecalculatedRandoms Randoms__BackingField;

    [Token(Token = "0x401157E")]
    [FieldOffset(Offset = "0x58")]
    private bool _showDebug;

    [Token(Token = "0x401157F")]
    [FieldOffset(Offset = "0x60")]
    private Predicate<Shot> _removePredicate;

    [Token(Token = "0x4011580")]
    [FieldOffset(Offset = "0x0")]
    private static BallisticCollider _defaultHitBody;

    [Token(Token = "0x17003677")]
    public PrecalculatedRandoms Randoms
    {
        [Token(Token = "0x6014C98")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014C98 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Randoms__BackingField;
        }
        [Token(Token = "0x6014C99")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C99 token=0x6014C99 RVA=0x7226F0"); }
    }

    [Token(Token = "0x17003678")]
    public static BallisticCollider DefaultHitBody
    {
        [Token(Token = "0x6014C9A")]
        [Address(RVA = "0x14061B0", Offset = "0x1404BB0", VA = "0x1814061B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C9A token=0x6014C9A RVA=0x14061B0"); }
    }

    [Token(Token = "0x17003679")]
    private int EFT_002EBallistics_002EIBallisticsCalculator_002EActiveShotsCount
    {
        [Token(Token = "0x6014C9F")]
        [Address(RVA = "0x1406A30", Offset = "0x1405430", VA = "0x181406A30", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C9F token=0x6014C9F RVA=0x1406A30"); }
    }

    [Token(Token = "0x1700367A")]
    private BallisticCollider EFT_002EBallistics_002EIBallisticsCalculator_002EDefaultHitBody
    {
        [Token(Token = "0x6014CA1")]
        [Address(RVA = "0x1406B00", Offset = "0x1405500", VA = "0x181406B00", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CA1 token=0x6014CA1 RVA=0x1406B00"); }
    }

    [Token(Token = "0x6014C97")]
    [Address(RVA = "0x1405F90", Offset = "0x1404990", VA = "0x181405F90")]
    public static BallisticsCalculator Create(GameObject gameObject, int seed, ShotDelegate shotCallback, bool showDebug = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C97 token=0x6014C97 RVA=0x1405F90");
    }

    [Token(Token = "0x6014C9B")]
    [Address(RVA = "0x1406470", Offset = "0x1404E70", VA = "0x181406470", Slot = "4")]
    private Shot EFT_002EBallistics_002EIBallisticsCalculator_002EShoot(
        Ammo ammo,
        Vector3 shotPosition,
        Vector3 shotDirection,
        Vector3 abc,
        int playerRaidId,
        Item item,
        float speedFactor,
        int fragmentIndex
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C9B token=0x6014C9B RVA=0x1406470");
    }

    [Token(Token = "0x6014C9C")]
    [Address(RVA = "0x1406550", Offset = "0x1404F50", VA = "0x181406550", Slot = "6")]
    private Shot EFT_002EBallistics_002EIBallisticsCalculator_002EShoot(
        Ammo ammo,
        Vector3 shotPosition,
        Vector3 shotDirection,
        int fireIndex,
        int playerRaidId,
        Item item,
        float speedFactor,
        int fragmentIndex
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C9C token=0x6014C9C RVA=0x1406550");
    }

    [Token(Token = "0x6014C9D")]
    [Address(RVA = "0x1406670", Offset = "0x1405070", VA = "0x181406670", Slot = "7")]
    private Shot EFT_002EBallistics_002EIBallisticsCalculator_002EShoot(
        Ammo ammo,
        Vector3 shotPosition,
        Vector3 shotDirection,
        int playerRaidId,
        Item item,
        float speedFactor,
        int fragmentIndex,
        Transform ammoPrefab,
        bool needReturnToPool
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C9D token=0x6014C9D RVA=0x1406670");
    }

    [Token(Token = "0x6014C9E")]
    [Address(RVA = "0x1406890", Offset = "0x1405290", VA = "0x181406890", Slot = "5")]
    private void EFT_002EBallistics_002EIBallisticsCalculator_002EShotMultiProjectileShot(
        Ammo ammo,
        Vector3 shotPosition,
        Vector3 shotDirection,
        float speedFactor,
        List<Shot> preAllocatedShots,
        Vector3 abc,
        int playerRaidId,
        Item item
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C9E token=0x6014C9E RVA=0x1406890");
    }

    [Token(Token = "0x6014CA0")]
    [Address(RVA = "0x1406A80", Offset = "0x1405480", VA = "0x181406A80", Slot = "10")]
    private Shot EFT_002EBallistics_002EIBallisticsCalculator_002EGetActiveShot(int shotsIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CA0 token=0x6014CA0 RVA=0x1406A80");
    }

    [Token(Token = "0x6014CA2")]
    [Address(RVA = "0x1406B10", Offset = "0x1405510", VA = "0x181406B10")]
    public Shot CreateShot(
        Ammo ammo,
        Vector3 origin,
        Vector3 direction,
        int fireIndex,
        Vector3 abc,
        int playerRaidId,
        Item weapon,
        float speedFactor = 1f,
        int fragmentIndex = 0
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CA2 token=0x6014CA2 RVA=0x1406B10");
    }

    [Token(Token = "0x6014CA3")]
    [Address(RVA = "0x14071E0", Offset = "0x1405BE0", VA = "0x1814071E0")]
    public void CreateMultiProjectileShot(
        Ammo ammo,
        Vector3 origin,
        Vector3 direction,
        float speedFactor,
        List<Shot> preallocatedShots,
        Vector3 abc,
        int playerRaidId,
        Item weapon
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CA3 token=0x6014CA3 RVA=0x14071E0");
    }

    [Token(Token = "0x6014CA4")]
    [Address(RVA = "0x1407620", Offset = "0x1406020", VA = "0x181407620", Slot = "8")]
    public void ManualUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CA4 token=0x6014CA4 RVA=0x1407620");
    }

    [Token(Token = "0x6014CA5")]
    [Address(RVA = "0x1407640", Offset = "0x1406040", VA = "0x181407640")]
    [Conditional("CLIENT")]
    private void UpdateVisualBullets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CA5 token=0x6014CA5 RVA=0x1407640");
    }

    [Token(Token = "0x6014CA6")]
    [Address(RVA = "0x1407A80", Offset = "0x1406480", VA = "0x181407A80")]
    private bool RemovePredicate(Shot shot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CA6 token=0x6014CA6 RVA=0x1407A80");
    }

    [Token(Token = "0x6014CA7")]
    [Address(RVA = "0x1407B30", Offset = "0x1406530", VA = "0x181407B30")]
    private void UpdateShots(float simulationTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CA7 token=0x6014CA7 RVA=0x1407B30");
    }

    [Token(Token = "0x6014CA8")]
    [Address(RVA = "0x1408140", Offset = "0x1406B40", VA = "0x181408140")]
    public void Shoot(Shot shot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CA8 token=0x6014CA8 RVA=0x1408140");
    }

    [Token(Token = "0x6014CA9")]
    [Address(RVA = "0x1408380", Offset = "0x1406D80", VA = "0x181408380")]
    public void Shoot(Shot shot, Transform ammoPrefab, bool needReturnToPool)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CA9 token=0x6014CA9 RVA=0x1408380");
    }

    [Token(Token = "0x6014CAA")]
    [Address(RVA = "0x1408490", Offset = "0x1406E90", VA = "0x181408490")]
    [Conditional("CLIENT")]
    private void CreateVisualBulletInstance(Shot shot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CAA token=0x6014CAA RVA=0x1408490");
    }

    [Token(Token = "0x6014CAB")]
    [Address(RVA = "0x1408610", Offset = "0x1407010", VA = "0x181408610")]
    [Conditional("CLIENT")]
    private void CreateVisualRocketInstance(Shot shot, Transform ammoPrefab, bool needReturnToPool)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CAB token=0x6014CAB RVA=0x1408610");
    }

    [Token(Token = "0x6014CAC")]
    [Address(RVA = "0x14086F0", Offset = "0x14070F0", VA = "0x1814086F0")]
    public void SimulateShot(Shot shot, float simulationTime, float simulationStep)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CAC token=0x6014CAC RVA=0x14086F0");
    }

    [Token(Token = "0x6014CAD")]
    [Address(RVA = "0x14087C0", Offset = "0x14071C0", VA = "0x1814087C0")]
    public void PreWarmerSimulateShotNoPool(Shot shot, float simulationTime, float simulationStep)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CAD token=0x6014CAD RVA=0x14087C0");
    }

    [Token(Token = "0x6014CAE")]
    [Address(RVA = "0x14087D0", Offset = "0x14071D0", VA = "0x1814087D0")]
    private void SimulateShotInternal(Shot shot, float simulationTime, float simulationStep)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CAE token=0x6014CAE RVA=0x14087D0");
    }

    [Token(Token = "0x6014CAF")]
    [Address(RVA = "0x14088A0", Offset = "0x14072A0", VA = "0x1814088A0")]
    public static float GetAmmoPenetrationPower(Ammo ammo, int randomInt, IRandom randoms)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CAF token=0x6014CAF RVA=0x14088A0");
    }

    [Token(Token = "0x6014CB0")]
    [Address(RVA = "0x1408A20", Offset = "0x1407420", VA = "0x181408A20", Slot = "11")]
    public void ClearShots()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CB0 token=0x6014CB0 RVA=0x1408A20");
    }

    [Token(Token = "0x6014CB1")]
    [Address(RVA = "0x1408DC0", Offset = "0x14077C0", VA = "0x181408DC0")]
    public BallisticsCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CB1 token=0x6014CB1 RVA=0x1408DC0");
    }
}
