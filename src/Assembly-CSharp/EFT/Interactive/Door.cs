// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.AI;

namespace EFT.Interactive;

[Token(Token = "0x2003540")]
public class Door : WorldInteractiveObject
{
    [Token(Token = "0x2003541")]
    [CompilerGenerated]
    private sealed class _003CAnimateSealingHandleCoroutine_003Ed__78 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40110AB")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40110AC")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40110AD")]
        [FieldOffset(Offset = "0x20")]
        public Door _003C_003E4__this;

        [Token(Token = "0x40110AE")]
        [FieldOffset(Offset = "0x28")]
        public Quaternion targetRotation;

        [Token(Token = "0x40110AF")]
        [FieldOffset(Offset = "0x38")]
        private float _003CanimationDuration_003E5__2;

        [Token(Token = "0x40110B0")]
        [FieldOffset(Offset = "0x3C")]
        private Quaternion _003CstartRotation_003E5__3;

        [Token(Token = "0x40110B1")]
        [FieldOffset(Offset = "0x4C")]
        private float _003CelapsedTime_003E5__4;

        [Token(Token = "0x17003549")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60146B0")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146B0 token=0x60146B0 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700354A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60146B2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146B2 token=0x60146B2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60146AD")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CAnimateSealingHandleCoroutine_003Ed__78(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146AD token=0x60146AD RVA=0x6C2010");
        }

        [Token(Token = "0x60146AE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146AE token=0x60146AE RVA=0x6C2000");
        }

        [Token(Token = "0x60146AF")]
        [Address(RVA = "0x137CD70", Offset = "0x137B770", VA = "0x18137CD70", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146AF token=0x60146AF RVA=0x137CD70");
        }

        [Token(Token = "0x60146B1")]
        [Address(RVA = "0x137D400", Offset = "0x137BE00", VA = "0x18137D400", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146B1 token=0x60146B1 RVA=0x137D400");
        }
    }

    [Token(Token = "0x2003542")]
    [CompilerGenerated]
    private sealed class _003CFailBreachRoutine_003Ed__56 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40110B2")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40110B3")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40110B4")]
        [FieldOffset(Offset = "0x20")]
        public Door _003C_003E4__this;

        [Token(Token = "0x1700354B")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60146B6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146B6 token=0x60146B6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700354C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60146B8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146B8 token=0x60146B8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60146B3")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFailBreachRoutine_003Ed__56(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146B3 token=0x60146B3 RVA=0x6C2010");
        }

        [Token(Token = "0x60146B4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146B4 token=0x60146B4 RVA=0x6C2000");
        }

        [Token(Token = "0x60146B5")]
        [Address(RVA = "0x137D440", Offset = "0x137BE40", VA = "0x18137D440", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146B5 token=0x60146B5 RVA=0x137D440");
        }

        [Token(Token = "0x60146B7")]
        [Address(RVA = "0x137D540", Offset = "0x137BF40", VA = "0x18137D540", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146B7 token=0x60146B7 RVA=0x137D540");
        }
    }

    [Token(Token = "0x2003543")]
    [CompilerGenerated]
    private sealed class _003CSmoothDoorOpenCoroutine_003Ed__76 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40110B5")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40110B6")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40110B7")]
        [FieldOffset(Offset = "0x20")]
        public Door _003C_003E4__this;

        [Token(Token = "0x40110B8")]
        [FieldOffset(Offset = "0x28")]
        public EDoorState state;

        [Token(Token = "0x40110B9")]
        [FieldOffset(Offset = "0x29")]
        public bool isLocalInteraction;

        [Token(Token = "0x1700354D")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60146BC")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146BC token=0x60146BC RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700354E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60146BE")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146BE token=0x60146BE RVA=0x765DD0"); }
        }

        [Token(Token = "0x60146B9")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSmoothDoorOpenCoroutine_003Ed__76(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146B9 token=0x60146B9 RVA=0x6C2010");
        }

        [Token(Token = "0x60146BA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146BA token=0x60146BA RVA=0x6C2000");
        }

        [Token(Token = "0x60146BB")]
        [Address(RVA = "0x137D580", Offset = "0x137BF80", VA = "0x18137D580", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146BB token=0x60146BB RVA=0x137D580");
        }

        [Token(Token = "0x60146BD")]
        [Address(RVA = "0x137D6C0", Offset = "0x137C0C0", VA = "0x18137D6C0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146BD token=0x60146BD RVA=0x137D6C0");
        }
    }

    [Token(Token = "0x401108D")]
    [FieldOffset(Offset = "0x198")]
    [Header("---Anti cheat trigger---")]
    [SerializeField]
    private PhysicsTriggerHandler _relatedTrigger;

    [Token(Token = "0x401108E")]
    [FieldOffset(Offset = "0x1A0")]
    private BrokenDoor _broken;

    [Token(Token = "0x401108F")]
    [FieldOffset(Offset = "0x1A8")]
    public AudioClip HitClip;

    [Token(Token = "0x4011090")]
    [FieldOffset(Offset = "0x1B0")]
    public AudioClip BreachSound;

    [Token(Token = "0x4011091")]
    [FieldOffset(Offset = "0x1B8")]
    [SerializeField]
    private int _hitSoundRolloff;

    [Token(Token = "0x4011092")]
    [FieldOffset(Offset = "0x1BC")]
    [SerializeField]
    private int _breachSoundRolloff;

    [Token(Token = "0x4011093")]
    [FieldOffset(Offset = "0x1C0")]
    [Space]
    public bool IsBroken;

    [Token(Token = "0x4011094")]
    [FieldOffset(Offset = "0x1C1")]
    public bool CanBeBreached;

    [Token(Token = "0x4011095")]
    [FieldOffset(Offset = "0x1C2")]
    public bool CanInteractWithBreach;

    [Token(Token = "0x4011096")]
    [FieldOffset(Offset = "0x1C3")]
    public bool CanBeSealed;

    [Token(Token = "0x4011097")]
    [FieldOffset(Offset = "0x1C4")]
    [SerializeField]
    private float _sealDuration;

    [Token(Token = "0x4011098")]
    [FieldOffset(Offset = "0x1C8")]
    [SerializeField]
    private Transform _sealingHandle;

    [Token(Token = "0x4011099")]
    [FieldOffset(Offset = "0x1D0")]
    [SerializeField]
    private Vector3 _unsealedRotation;

    [Token(Token = "0x401109A")]
    [FieldOffset(Offset = "0x1DC")]
    [SerializeField]
    private Vector3 _sealedRotation;

    [Token(Token = "0x401109B")]
    [FieldOffset(Offset = "0x1E8")]
    [SerializeField]
    private AnimationCurve _sealingHandleAnimationCurve;

    [Token(Token = "0x401109C")]
    [FieldOffset(Offset = "0x1F0")]
    [Space]
    [Header("Seal Sounds")]
    [SerializeField]
    private AudioMultipleClipContainer _startSealSounds;

    [Token(Token = "0x401109D")]
    [FieldOffset(Offset = "0x1F8")]
    [SerializeField]
    private AudioMultipleClipContainer _loopSealSounds;

    [Token(Token = "0x401109E")]
    [FieldOffset(Offset = "0x200")]
    [SerializeField]
    private AudioMultipleClipContainer _loopUnsealSounds;

    [Token(Token = "0x401109F")]
    [FieldOffset(Offset = "0x208")]
    [SerializeField]
    private AudioMultipleClipContainer _endSealSounds;

    [Token(Token = "0x40110A0")]
    [FieldOffset(Offset = "0x210")]
    [SerializeField]
    private AudioMultipleClipContainer _dropSealSounds;

    [Token(Token = "0x40110A1")]
    [FieldOffset(Offset = "0x218")]
    [Space]
    private AudioHandle _sealSoundLoopHandle;

    [Token(Token = "0x40110A2")]
    [FieldOffset(Offset = "0x228")]
    [SerializeField]
    private bool _disableOperationsAfterOpen;

    [Token(Token = "0x40110A3")]
    [FieldOffset(Offset = "0x230")]
    private Coroutine _sealingHandleAnimationCoroutine;

    [Token(Token = "0x40110A4")]
    [FieldOffset(Offset = "0x238")]
    private bool _breachEffectsPlayed;

    [Token(Token = "0x40110A5")]
    [FieldOffset(Offset = "0x239")]
    private bool _hasPendingBreachPosition;

    [Token(Token = "0x40110A6")]
    [FieldOffset(Offset = "0x23C")]
    private Vector3 _pendingBreachPosition;

    [Token(Token = "0x40110A7")]
    [FieldOffset(Offset = "0x248")]
    [Space(10f)]
    [ClassStateStorageIgnore]
    public AnimationCurve KickCurve;

    [Token(Token = "0x40110A8")]
    [FieldOffset(Offset = "0x250")]
    public ParticleSystem HitEffect;

    [Token(Token = "0x40110A9")]
    [FieldOffset(Offset = "0x258")]
    [SerializeField]
    private OcclusionPortal _occlusionPortal;

    [Token(Token = "0x40110AA")]
    [FieldOffset(Offset = "0x260")]
    private List<Collider> _collisionColliders;

    [Token(Token = "0x17003542")]
    public float SealDuration
    {
        [Token(Token = "0x6014677")]
        [Address(RVA = "0x10DD6A0", Offset = "0x10DC0A0", VA = "0x1810DD6A0")]
        get
        {
            // Reimplemented token=0x06014677 nativeRVA=0x10DD6A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sealDuration;
        }
    }

    [Token(Token = "0x17003543")]
    public override EDoorState DoorState
    {
        [Token(Token = "0x6014678")]
        [Address(RVA = "0xA991A0", Offset = "0xA97BA0", VA = "0x180A991A0", Slot = "31")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014678 token=0x6014678 RVA=0xA991A0"); }
        [Token(Token = "0x6014679")]
        [Address(RVA = "0x1377490", Offset = "0x1375E90", VA = "0x181377490", Slot = "32")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014679 token=0x6014679 RVA=0x1377490"); }
    }

    [Token(Token = "0x17003544")]
    public override float CurrentAngle
    {
        [Token(Token = "0x601467A")]
        [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0", Slot = "29")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601467A token=0x601467A RVA=0x8094C0"); }
        [Token(Token = "0x601467B")]
        [Address(RVA = "0x1377570", Offset = "0x1375F70", VA = "0x181377570", Slot = "30")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601467B token=0x601467B RVA=0x1377570"); }
    }

    [Token(Token = "0x17003545")]
    public override string TypeKey
    {
        [Token(Token = "0x601467C")]
        [Address(RVA = "0x1377580", Offset = "0x1375F80", VA = "0x181377580", Slot = "36")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601467C token=0x601467C RVA=0x1377580"); }
    }

    [Token(Token = "0x17003546")]
    public override float AngleSyncForSync
    {
        [Token(Token = "0x601467D")]
        [Address(RVA = "0x13775C0", Offset = "0x1375FC0", VA = "0x1813775C0", Slot = "33")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601467D token=0x601467D RVA=0x13775C0"); }
    }

    [Token(Token = "0x17003547")]
    protected override bool RequiresServerMotionStart
    {
        [Token(Token = "0x601467E")]
        [Address(RVA = "0x13775D0", Offset = "0x1375FD0", VA = "0x1813775D0", Slot = "35")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601467E token=0x601467E RVA=0x13775D0"); }
    }

    [Token(Token = "0x17003548")]
    public List<Collider> CollisionColliders
    {
        [Token(Token = "0x60146A5")]
        [Address(RVA = "0x137BE60", Offset = "0x137A860", VA = "0x18137BE60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146A5 token=0x60146A5 RVA=0x137BE60"); }
    }

    [Token(Token = "0x601467F")]
    [Address(RVA = "0x1377600", Offset = "0x1376000", VA = "0x181377600", Slot = "41")]
    protected override void OnAwake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601467F token=0x601467F RVA=0x1377600");
    }

    [Token(Token = "0x6014680")]
    [Address(RVA = "0x13777C0", Offset = "0x13761C0", VA = "0x1813777C0", Slot = "55")]
    public override void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014680 token=0x6014680 RVA=0x13777C0");
    }

    [Token(Token = "0x6014681")]
    [Address(RVA = "0x1377890", Offset = "0x1376290", VA = "0x181377890", Slot = "42")]
    public override void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014681 token=0x6014681 RVA=0x1377890");
    }

    [Token(Token = "0x6014682")]
    [Address(RVA = "0x13778D0", Offset = "0x13762D0", VA = "0x1813778D0")]
    private void CheckOcclusionPortal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014682 token=0x6014682 RVA=0x13778D0");
    }

    [Token(Token = "0x6014683")]
    [Address(RVA = "0x1377AC0", Offset = "0x13764C0", VA = "0x181377AC0")]
    public bool IsBreachAngle(Vector3 yourPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014683 token=0x6014683 RVA=0x1377AC0");
    }

    [Token(Token = "0x6014684")]
    [Address(RVA = "0x1377EA0", Offset = "0x13768A0", VA = "0x181377EA0")]
    public bool BreachSuccessRoll(Vector3 yourPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014684 token=0x6014684 RVA=0x1377EA0");
    }

    [Token(Token = "0x6014685")]
    [Address(RVA = "0x1377EE0", Offset = "0x13768E0", VA = "0x181377EE0")]
    public bool IsOnBreachSide(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014685 token=0x6014685 RVA=0x1377EE0");
    }

    [Token(Token = "0x6014686")]
    [Address(RVA = "0x13784E0", Offset = "0x1376EE0", VA = "0x1813784E0")]
    public bool IsOnBreachSideFromPosition(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014686 token=0x6014686 RVA=0x13784E0");
    }

    [Token(Token = "0x6014687")]
    [Address(RVA = "0x1378540", Offset = "0x1376F40", VA = "0x181378540")]
    public static Option<InteractionResult> Interact(Player player, EInteractionType interactionType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014687 token=0x6014687 RVA=0x1378540");
    }

    [Token(Token = "0x6014688")]
    [Address(RVA = "0x13786B0", Offset = "0x13770B0", VA = "0x1813786B0", Slot = "60")]
    public override void Interact(InteractionResult interactionResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014688 token=0x6014688 RVA=0x13786B0");
    }

    [Token(Token = "0x6014689")]
    [Address(RVA = "0x1378840", Offset = "0x1377240", VA = "0x181378840", Slot = "58")]
    public override InteractionParameters GetInteractionParameters(Vector3 playerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014689 token=0x6014689 RVA=0x1378840");
    }

    [Token(Token = "0x601468A")]
    [Address(RVA = "0x1378A40", Offset = "0x1377440", VA = "0x181378A40", Slot = "44")]
    protected override int CalculateInteractionIndex(Vector3 playerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601468A token=0x601468A RVA=0x1378A40");
    }

    [Token(Token = "0x601468B")]
    [Address(RVA = "0x1379610", Offset = "0x1378010", VA = "0x181379610")]
    public void FailBreach(Vector3 yourPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601468B token=0x601468B RVA=0x1379610");
    }

    [Token(Token = "0x601468C")]
    [Address(RVA = "0x13798B0", Offset = "0x13782B0", VA = "0x1813798B0")]
    [IteratorStateMachine(typeof(_003CFailBreachRoutine_003Ed__56))]
    private IEnumerator FailBreachRoutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601468C token=0x601468C RVA=0x13798B0");
    }

    [Token(Token = "0x601468D")]
    [Address(RVA = "0x1379950", Offset = "0x1378350", VA = "0x181379950", Slot = "48")]
    public override void ResetToInitialState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601468D token=0x601468D RVA=0x1379950");
    }

    [Token(Token = "0x601468E")]
    [Address(RVA = "0x13799C0", Offset = "0x13783C0", VA = "0x1813799C0", Slot = "49")]
    public override void SetInitialSyncState(InteractiveObjectStatusInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601468E token=0x601468E RVA=0x13799C0");
    }

    [Token(Token = "0x601468F")]
    [Address(RVA = "0x1379C60", Offset = "0x1378660", VA = "0x181379C60", Slot = "51")]
    protected override float GetSyncResultAngle(EDoorState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601468F token=0x601468F RVA=0x1379C60");
    }

    [Token(Token = "0x6014690")]
    [Address(RVA = "0x1379CA0", Offset = "0x13786A0", VA = "0x181379CA0", Slot = "50")]
    public override void SyncInteractState(InteractiveObjectStatusInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014690 token=0x6014690 RVA=0x1379CA0");
    }

    [Token(Token = "0x6014691")]
    [Address(RVA = "0x1379F70", Offset = "0x1378970", VA = "0x181379F70")]
    public void StartSealing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014691 token=0x6014691 RVA=0x1379F70");
    }

    [Token(Token = "0x6014692")]
    [Address(RVA = "0x1379FE0", Offset = "0x13789E0", VA = "0x181379FE0")]
    public void StartUnsealing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014692 token=0x6014692 RVA=0x1379FE0");
    }

    [Token(Token = "0x6014693")]
    [Address(RVA = "0x137A050", Offset = "0x1378A50", VA = "0x18137A050")]
    public void DropSealing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014693 token=0x6014693 RVA=0x137A050");
    }

    [Token(Token = "0x6014694")]
    [Address(RVA = "0x137A100", Offset = "0x1378B00", VA = "0x18137A100", Slot = "61")]
    protected override void Seal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014694 token=0x6014694 RVA=0x137A100");
    }

    [Token(Token = "0x6014695")]
    [Address(RVA = "0x137A1D0", Offset = "0x1378BD0", VA = "0x18137A1D0", Slot = "62")]
    protected override void Unseal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014695 token=0x6014695 RVA=0x137A1D0");
    }

    [Token(Token = "0x6014696")]
    [Address(RVA = "0x137A2A0", Offset = "0x1378CA0", VA = "0x18137A2A0", Slot = "47")]
    public override void CancelInteraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014696 token=0x6014696 RVA=0x137A2A0");
    }

    [Token(Token = "0x6014697")]
    [Address(RVA = "0x137A350", Offset = "0x1378D50", VA = "0x18137A350")]
    public void KickOpen(bool confirmed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014697 token=0x6014697 RVA=0x137A350");
    }

    [Token(Token = "0x6014698")]
    [Address(RVA = "0x137A450", Offset = "0x1378E50", VA = "0x18137A450")]
    public void KickOpen(Vector3 yourPosition, bool confirmed = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014698 token=0x6014698 RVA=0x137A450");
    }

    [Token(Token = "0x6014699")]
    [Address(RVA = "0x137A5E0", Offset = "0x1378FE0", VA = "0x18137A5E0", Slot = "52")]
    protected override void OnServerMotionStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014699 token=0x6014699 RVA=0x137A5E0");
    }

    [Token(Token = "0x601469A")]
    [Address(RVA = "0x137A700", Offset = "0x1379100", VA = "0x18137A700")]
    private void PlayBreachEffects(Vector3 yourPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601469A token=0x601469A RVA=0x137A700");
    }

    [Token(Token = "0x601469B")]
    [Address(RVA = "0x137A980", Offset = "0x1379380", VA = "0x18137A980", Slot = "57")]
    public override float GetAngle(EDoorState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601469B token=0x601469B RVA=0x137A980");
    }

    [Token(Token = "0x601469C")]
    [Address(RVA = "0x137AB00", Offset = "0x1379500", VA = "0x18137AB00")]
    protected void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601469C token=0x601469C RVA=0x137AB00");
    }

    [Token(Token = "0x601469D")]
    [Address(RVA = "0x137ADC0", Offset = "0x13797C0", VA = "0x18137ADC0", Slot = "71")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601469D token=0x601469D RVA=0x137ADC0");
    }

    [Token(Token = "0x601469E")]
    [Address(RVA = "0x137ADF0", Offset = "0x13797F0", VA = "0x18137ADF0")]
    public bool AIEditorPosibleState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601469E token=0x601469E RVA=0x137ADF0");
    }

    [Token(Token = "0x601469F")]
    [Address(RVA = "0x137AE40", Offset = "0x1379840", VA = "0x18137AE40")]
    public InteractionParameters GetBreakInParameters(Vector3 yourPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601469F token=0x601469F RVA=0x137AE40");
    }

    [Token(Token = "0x60146A0")]
    [Address(RVA = "0x137B0F0", Offset = "0x1379AF0", VA = "0x18137B0F0", Slot = "56")]
    [IteratorStateMachine(typeof(_003CSmoothDoorOpenCoroutine_003Ed__76))]
    protected override IEnumerator SmoothDoorOpenCoroutine(EDoorState state, bool isLocalInteraction, float speed = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146A0 token=0x60146A0 RVA=0x137B0F0");
    }

    [Token(Token = "0x60146A1")]
    [Address(RVA = "0x137B1B0", Offset = "0x1379BB0", VA = "0x18137B1B0")]
    private void ApplySealingHandleState(EDoorState state, bool instant)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146A1 token=0x60146A1 RVA=0x137B1B0");
    }

    [Token(Token = "0x60146A2")]
    [Address(RVA = "0x137B6B0", Offset = "0x137A0B0", VA = "0x18137B6B0")]
    [IteratorStateMachine(typeof(_003CAnimateSealingHandleCoroutine_003Ed__78))]
    private IEnumerator AnimateSealingHandleCoroutine(Quaternion targetRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146A2 token=0x60146A2 RVA=0x137B6B0");
    }

    [Token(Token = "0x60146A3")]
    [Address(RVA = "0x137B760", Offset = "0x137A160", VA = "0x18137B760")]
    private Vector3 GetBreakInPosition(Vector3 yourPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146A3 token=0x60146A3 RVA=0x137B760");
    }

    [Token(Token = "0x60146A4")]
    [Address(RVA = "0x137BC50", Offset = "0x137A650", VA = "0x18137BC50")]
    public NavMeshObstacle FindSelfObstalce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146A4 token=0x60146A4 RVA=0x137BC50");
    }

    [Token(Token = "0x60146A6")]
    [Address(RVA = "0x137C1A0", Offset = "0x137ABA0", VA = "0x18137C1A0", Slot = "67")]
    public override InteractiveObjectStatusInfo GetStatusInfo(bool solidState = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146A6 token=0x60146A6 RVA=0x137C1A0");
    }

    [Token(Token = "0x60146A7")]
    [Address(RVA = "0x137C200", Offset = "0x137AC00", VA = "0x18137C200", Slot = "70")]
    protected override Vector3 GetSoundPos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146A7 token=0x60146A7 RVA=0x137C200");
    }

    [Token(Token = "0x60146A8")]
    [Address(RVA = "0x137C6E0", Offset = "0x137B0E0", VA = "0x18137C6E0")]
    public void PlayOneShotSealSound(IAudioClipContainer audioContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146A8 token=0x60146A8 RVA=0x137C6E0");
    }

    [Token(Token = "0x60146A9")]
    [Address(RVA = "0x137C830", Offset = "0x137B230", VA = "0x18137C830")]
    public void PlayLoopSealSound(IAudioClipContainer audioContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146A9 token=0x60146A9 RVA=0x137C830");
    }

    [Token(Token = "0x60146AA")]
    [Address(RVA = "0x137C9D0", Offset = "0x137B3D0", VA = "0x18137C9D0")]
    private void StopSealLoopSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146AA token=0x60146AA RVA=0x137C9D0");
    }

    [Token(Token = "0x60146AB")]
    [Address(RVA = "0x137CA60", Offset = "0x137B460", VA = "0x18137CA60")]
    public Door()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146AB token=0x60146AB RVA=0x137CA60");
    }

    [Token(Token = "0x60146AC")]
    [Address(RVA = "0x137CD60", Offset = "0x137B760", VA = "0x18137CD60")]
    [CompilerGenerated]
    [DebuggerHidden]
    private IEnumerator _003C_003En__0(EDoorState state, bool isLocalInteraction, float speed = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060146AC token=0x60146AC RVA=0x137CD60");
    }
}
