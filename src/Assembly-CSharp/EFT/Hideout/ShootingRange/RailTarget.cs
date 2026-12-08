// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout.ShootingRange;

[Token(Token = "0x2002724")]
[RequireComponent(typeof(FoldingTarget))]
public class RailTarget : MonoBehaviour, IFoldingTarget
{
    [Token(Token = "0x2002725")]
    public enum MovementSpeed
    {
        [Token(Token = "0x400DB07")]
        Low,

        [Token(Token = "0x400DB08")]
        Medium,

        [Token(Token = "0x400DB09")]
        High,
    }

    [Token(Token = "0x2002726")]
    private enum HorizontalDirection
    {
        [Token(Token = "0x400DB0B")]
        Right,

        [Token(Token = "0x400DB0C")]
        Left,
    }

    [Token(Token = "0x2002727")]
    private enum VerticalDirection
    {
        [Token(Token = "0x400DB0E")]
        Forward,

        [Token(Token = "0x400DB0F")]
        Backward,
    }

    [Token(Token = "0x2002728")]
    private enum MovementType
    {
        [Token(Token = "0x400DB11")]
        Default,

        [Token(Token = "0x400DB12")]
        Horizontal,

        [Token(Token = "0x400DB13")]
        Vertical,
    }

    [Token(Token = "0x400DAEB")]
    [FieldOffset(Offset = "0x20")]
    [Space]
    [SerializeField]
    private int _row;

    [Token(Token = "0x400DAEC")]
    [FieldOffset(Offset = "0x28")]
    [Space]
    [SerializeField]
    private Transform _leftPoint;

    [Token(Token = "0x400DAED")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Transform _rightPoint;

    [Token(Token = "0x400DAEE")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Transform _frontPoint;

    [Token(Token = "0x400DAEF")]
    [FieldOffset(Offset = "0x40")]
    [Space]
    [SerializeField]
    private float _lowMovementSpeed;

    [Token(Token = "0x400DAF0")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private float _mediumMovementSpeed;

    [Token(Token = "0x400DAF1")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _highMovementSpeed;

    [Token(Token = "0x400DAF2")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _inspectMovementSpeed;

    [Token(Token = "0x400DAF3")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private PaperTarget _paperTarget;

    [Token(Token = "0x400DAF4")]
    [FieldOffset(Offset = "0x58")]
    [Space]
    [SerializeField]
    private Transform _target;

    [Token(Token = "0x400DAF5")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Transform _rail;

    [Token(Token = "0x400DAF6")]
    [FieldOffset(Offset = "0x68")]
    [Space]
    [SerializeField]
    private AudioSource _shootingStartAudio;

    [Token(Token = "0x400DAF7")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private AudioSource _shootingStopAudio;

    [Token(Token = "0x400DAF8")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private AudioSource _shootingLoopAudio;

    [Token(Token = "0x400DAF9")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private AudioSource[] _inspectLoopAudios;

    [Token(Token = "0x400DAFA")]
    [FieldOffset(Offset = "0x88")]
    private Vector3 _defaultTargetPosition;

    [Token(Token = "0x400DAFB")]
    [FieldOffset(Offset = "0x94")]
    private Vector3 _defaultRailPosition;

    [Token(Token = "0x400DAFC")]
    [FieldOffset(Offset = "0xA0")]
    private HorizontalDirection _targetDirection;

    [Token(Token = "0x400DAFD")]
    [FieldOffset(Offset = "0xA4")]
    private VerticalDirection _railDirection;

    [Token(Token = "0x400DAFE")]
    [FieldOffset(Offset = "0xA8")]
    private int CurrentIndexMovementSpeed;

    [Token(Token = "0x400DAFF")]
    [FieldOffset(Offset = "0xB0")]
    private float[] _movementSpeeds;

    [Token(Token = "0x400DB00")]
    [FieldOffset(Offset = "0xB8")]
    private MovementType _currentMovement;

    [Token(Token = "0x400DB01")]
    [FieldOffset(Offset = "0xC0")]
    private Sequence _currentSequence;

    [Token(Token = "0x400DB02")]
    [FieldOffset(Offset = "0xC8")]
    private FoldingTarget _foldingTarget;

    [Token(Token = "0x400DB03")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private Action<RailTarget, TargetColliderType, int> m_OnHitTarget;

    [Token(Token = "0x400DB04")]
    [FieldOffset(Offset = "0xD8")]
    private readonly float _defaultShootingLoopPitch;

    [Token(Token = "0x400DB05")]
    [FieldOffset(Offset = "0xDC")]
    private readonly float _shootingLoopPitchIncrease;

    [Token(Token = "0x17002346")]
    public int Row
    {
        [Token(Token = "0x600F450")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x0600F450 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._row;
        }
    }

    [Token(Token = "0x17002347")]
    public bool Unfolded
    {
        [Token(Token = "0x600F451")]
        [Address(RVA = "0xE03420", Offset = "0xE01E20", VA = "0x180E03420")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F451 token=0x600F451 RVA=0xE03420"); }
    }

    [Token(Token = "0x17002348")]
    public bool Folded
    {
        [Token(Token = "0x600F452")]
        [Address(RVA = "0xE03450", Offset = "0xE01E50", VA = "0x180E03450")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F452 token=0x600F452 RVA=0xE03450"); }
    }

    [Token(Token = "0x17002349")]
    public bool Ready
    {
        [Token(Token = "0x600F453")]
        [Address(RVA = "0xE03420", Offset = "0xE01E20", VA = "0x180E03420")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F453 token=0x600F453 RVA=0xE03420"); }
    }

    [Token(Token = "0x140002DE")]
    public event Action<RailTarget, TargetColliderType, int> OnHitTarget
    {
        [Token(Token = "0x600F456")]
        [Address(RVA = "0xE03780", Offset = "0xE02180", VA = "0x180E03780")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F456 token=0x600F456 RVA=0xE03780"); }
        [Token(Token = "0x600F457")]
        [Address(RVA = "0xE038A0", Offset = "0xE022A0", VA = "0x180E038A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F457 token=0x600F457 RVA=0xE038A0"); }
    }

    [Token(Token = "0x600F454")]
    [Address(RVA = "0xE03480", Offset = "0xE01E80", VA = "0x180E03480")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F454 token=0x600F454 RVA=0xE03480");
    }

    [Token(Token = "0x600F455")]
    [Address(RVA = "0xE035F0", Offset = "0xE01FF0", VA = "0x180E035F0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F455 token=0x600F455 RVA=0xE035F0");
    }

    [Token(Token = "0x600F458")]
    [Address(RVA = "0xE039C0", Offset = "0xE023C0", VA = "0x180E039C0")]
    protected void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F458 token=0x600F458 RVA=0xE039C0");
    }

    [Token(Token = "0x600F459")]
    [Address(RVA = "0xE03B00", Offset = "0xE02500", VA = "0x180E03B00")]
    protected void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F459 token=0x600F459 RVA=0xE03B00");
    }

    [Token(Token = "0x600F45A")]
    [Address(RVA = "0xE03C40", Offset = "0xE02640", VA = "0x180E03C40")]
    private void HandleHitTarget(TargetColliderType targetColliderType, int segmentTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F45A token=0x600F45A RVA=0xE03C40");
    }

    [Token(Token = "0x600F45B")]
    [Address(RVA = "0x729900", Offset = "0x728300", VA = "0x180729900")]
    public void SetMovementSpeed(int currentMovementSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F45B token=0x600F45B RVA=0x729900");
    }

    [Token(Token = "0x600F45C")]
    [Address(RVA = "0xE03C80", Offset = "0xE02680", VA = "0x180E03C80", Slot = "4")]
    public Task Fold(bool mute, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F45C token=0x600F45C RVA=0xE03C80");
    }

    [Token(Token = "0x600F45D")]
    [Address(RVA = "0xE03CB0", Offset = "0xE026B0", VA = "0x180E03CB0", Slot = "5")]
    public Task Unfold(bool mute, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F45D token=0x600F45D RVA=0xE03CB0");
    }

    [Token(Token = "0x600F45E")]
    [Address(RVA = "0xE03CE0", Offset = "0xE026E0", VA = "0x180E03CE0", Slot = "6")]
    public Task Rocking(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F45E token=0x600F45E RVA=0xE03CE0");
    }

    [Token(Token = "0x600F45F")]
    [Address(RVA = "0xE03D80", Offset = "0xE02780", VA = "0x180E03D80")]
    private Task Shooting(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F45F token=0x600F45F RVA=0xE03D80");
    }

    [Token(Token = "0x600F460")]
    [Address(RVA = "0xE040D0", Offset = "0xE02AD0", VA = "0x180E040D0")]
    private void OnStartShooting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F460 token=0x600F460 RVA=0xE040D0");
    }

    [Token(Token = "0x600F461")]
    [Address(RVA = "0xE04140", Offset = "0xE02B40", VA = "0x180E04140")]
    private void OnKillShooting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F461 token=0x600F461 RVA=0xE04140");
    }

    [Token(Token = "0x600F462")]
    [Address(RVA = "0xE04150", Offset = "0xE02B50", VA = "0x180E04150")]
    public bool TryShooting(CancellationToken token, out Task task)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F462 token=0x600F462 RVA=0xE04150");
    }

    [Token(Token = "0x600F463")]
    [Address(RVA = "0xE04230", Offset = "0xE02C30", VA = "0x180E04230")]
    private Tween ShootingBegin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F463 token=0x600F463 RVA=0xE04230");
    }

    [Token(Token = "0x600F464")]
    [Address(RVA = "0xE04720", Offset = "0xE03120", VA = "0x180E04720")]
    private Tween ShootingLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F464 token=0x600F464 RVA=0xE04720");
    }

    [Token(Token = "0x600F465")]
    [Address(RVA = "0xE04CE0", Offset = "0xE036E0", VA = "0x180E04CE0")]
    private Tween ShootingRight(float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F465 token=0x600F465 RVA=0xE04CE0");
    }

    [Token(Token = "0x600F466")]
    [Address(RVA = "0xE04E80", Offset = "0xE03880", VA = "0x180E04E80")]
    private void OnStartShootingRight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F466 token=0x600F466 RVA=0xE04E80");
    }

    [Token(Token = "0x600F467")]
    [Address(RVA = "0xE04E90", Offset = "0xE03890", VA = "0x180E04E90")]
    private Tween ShootingLeft(float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F467 token=0x600F467 RVA=0xE04E90");
    }

    [Token(Token = "0x600F468")]
    [Address(RVA = "0xE05030", Offset = "0xE03A30", VA = "0x180E05030")]
    private void OnStartShootingLeft()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F468 token=0x600F468 RVA=0xE05030");
    }

    [Token(Token = "0x600F469")]
    [Address(RVA = "0xE05040", Offset = "0xE03A40", VA = "0x180E05040")]
    private Task ResetShooting(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F469 token=0x600F469 RVA=0xE05040");
    }

    [Token(Token = "0x600F46A")]
    [Address(RVA = "0xE05600", Offset = "0xE04000", VA = "0x180E05600")]
    private void OnStartResetShooting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F46A token=0x600F46A RVA=0xE05600");
    }

    [Token(Token = "0x600F46B")]
    [Address(RVA = "0xE05660", Offset = "0xE04060", VA = "0x180E05660")]
    private void OnCompleteResetShooting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F46B token=0x600F46B RVA=0xE05660");
    }

    [Token(Token = "0x600F46C")]
    [Address(RVA = "0xE04140", Offset = "0xE02B40", VA = "0x180E04140")]
    private void OnKillResetShooting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F46C token=0x600F46C RVA=0xE04140");
    }

    [Token(Token = "0x600F46D")]
    [Address(RVA = "0xE05680", Offset = "0xE04080", VA = "0x180E05680")]
    public bool TryResetShooting(CancellationToken token, out Task tween)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F46D token=0x600F46D RVA=0xE05680");
    }

    [Token(Token = "0x600F46E")]
    [Address(RVA = "0xE05760", Offset = "0xE04160", VA = "0x180E05760")]
    private Task Inspect(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F46E token=0x600F46E RVA=0xE05760");
    }

    [Token(Token = "0x600F46F")]
    [Address(RVA = "0xE05E00", Offset = "0xE04800", VA = "0x180E05E00")]
    private void OnStartInspect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F46F token=0x600F46F RVA=0xE05E00");
    }

    [Token(Token = "0x600F470")]
    [Address(RVA = "0xE05E20", Offset = "0xE04820", VA = "0x180E05E20")]
    private void OnCompleteInspect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F470 token=0x600F470 RVA=0xE05E20");
    }

    [Token(Token = "0x600F471")]
    [Address(RVA = "0xE05E20", Offset = "0xE04820", VA = "0x180E05E20")]
    private void OnKillInspect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F471 token=0x600F471 RVA=0xE05E20");
    }

    [Token(Token = "0x600F472")]
    [Address(RVA = "0xE05E30", Offset = "0xE04830", VA = "0x180E05E30")]
    public bool TryInspect(CancellationToken token, out Task task)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F472 token=0x600F472 RVA=0xE05E30");
    }

    [Token(Token = "0x600F473")]
    [Address(RVA = "0xE05F10", Offset = "0xE04910", VA = "0x180E05F10")]
    private Task ResetInspect(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F473 token=0x600F473 RVA=0xE05F10");
    }

    [Token(Token = "0x600F474")]
    [Address(RVA = "0xE06490", Offset = "0xE04E90", VA = "0x180E06490")]
    private void OnStartResetInspect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F474 token=0x600F474 RVA=0xE06490");
    }

    [Token(Token = "0x600F475")]
    [Address(RVA = "0xE064B0", Offset = "0xE04EB0", VA = "0x180E064B0")]
    private void OnCompleteResetInspect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F475 token=0x600F475 RVA=0xE064B0");
    }

    [Token(Token = "0x600F476")]
    [Address(RVA = "0xE05E20", Offset = "0xE04820", VA = "0x180E05E20")]
    private void OnKillResetInspect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F476 token=0x600F476 RVA=0xE05E20");
    }

    [Token(Token = "0x600F477")]
    [Address(RVA = "0xE064D0", Offset = "0xE04ED0", VA = "0x180E064D0")]
    public bool TryResetInspect(CancellationToken token, out Task tween)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F477 token=0x600F477 RVA=0xE064D0");
    }

    [Token(Token = "0x600F478")]
    [Address(RVA = "0xE065B0", Offset = "0xE04FB0", VA = "0x180E065B0")]
    public Task RestoreInspect(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F478 token=0x600F478 RVA=0xE065B0");
    }

    [Token(Token = "0x600F479")]
    [Address(RVA = "0xE065D0", Offset = "0xE04FD0", VA = "0x180E065D0")]
    public bool TryRestoreInspect(CancellationToken token, out Task tween)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F479 token=0x600F479 RVA=0xE065D0");
    }

    [Token(Token = "0x600F47A")]
    [Address(RVA = "0xE066C0", Offset = "0xE050C0", VA = "0x180E066C0")]
    public void ShootingStart(int speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F47A token=0x600F47A RVA=0xE066C0");
    }

    [Token(Token = "0x600F47B")]
    [Address(RVA = "0xE06720", Offset = "0xE05120", VA = "0x180E06720")]
    public void ShootingStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F47B token=0x600F47B RVA=0xE06720");
    }

    [Token(Token = "0x600F47C")]
    [Address(RVA = "0xE067E0", Offset = "0xE051E0", VA = "0x180E067E0")]
    public void InspectStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F47C token=0x600F47C RVA=0xE067E0");
    }

    [Token(Token = "0x600F47D")]
    [Address(RVA = "0xE06920", Offset = "0xE05320", VA = "0x180E06920")]
    public void InspectStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F47D token=0x600F47D RVA=0xE06920");
    }

    [Token(Token = "0x600F47E")]
    [Address(RVA = "0xE06AC0", Offset = "0xE054C0", VA = "0x180E06AC0")]
    public RailTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F47E token=0x600F47E RVA=0xE06AC0");
    }
}
