// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.AssetsManager;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x200353C")]
public class CorpseRagdoll
{
    [Token(Token = "0x200353D")]
    [CompilerGenerated]
    private sealed class _003CCleanup_003Ed__30 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x401107B")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401107C")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x401107D")]
        [FieldOffset(Offset = "0x20")]
        public CorpseRagdoll _003C_003E4__this;

        [Token(Token = "0x401107E")]
        [FieldOffset(Offset = "0x28")]
        private CharacterJointSpawner[] _003C_003E7__wrap1;

        [Token(Token = "0x401107F")]
        [FieldOffset(Offset = "0x30")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x4011080")]
        [FieldOffset(Offset = "0x38")]
        private CharacterJointSpawner _003CjointSpawner_003E5__4;

        [Token(Token = "0x4011081")]
        [FieldOffset(Offset = "0x40")]
        private RigidbodySpawner[] _003C_003E7__wrap4;

        [Token(Token = "0x4011082")]
        [FieldOffset(Offset = "0x48")]
        private RigidbodySpawner _003CrigidbodySpawner_003E5__6;

        [Token(Token = "0x1700353B")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x601465E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601465E token=0x601465E RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700353C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014660")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014660 token=0x6014660 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601465B")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCleanup_003Ed__30(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601465B token=0x601465B RVA=0x6C2010");
        }

        [Token(Token = "0x601465C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601465C token=0x601465C RVA=0x6C2000");
        }

        [Token(Token = "0x601465D")]
        [Address(RVA = "0x1375E50", Offset = "0x1374850", VA = "0x181375E50", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601465D token=0x601465D RVA=0x1375E50");
        }

        [Token(Token = "0x601465F")]
        [Address(RVA = "0x1376540", Offset = "0x1374F40", VA = "0x181376540", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601465F token=0x601465F RVA=0x1376540");
        }
    }

    [Token(Token = "0x200353E")]
    [CompilerGenerated]
    private sealed class _003CWorkingCycle_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011083")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011084")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011085")]
        [FieldOffset(Offset = "0x20")]
        public CorpseRagdoll _003C_003E4__this;

        [Token(Token = "0x4011086")]
        [FieldOffset(Offset = "0x28")]
        private bool _003Csleeping_003E5__2;

        [Token(Token = "0x4011087")]
        [FieldOffset(Offset = "0x2C")]
        private float _003CtimePass_003E5__3;

        [Token(Token = "0x1700353D")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6014664")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014664 token=0x6014664 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700353E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014666")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014666 token=0x6014666 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6014661")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CWorkingCycle_003Ed__29(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014661 token=0x6014661 RVA=0x6C2010");
        }

        [Token(Token = "0x6014662")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014662 token=0x6014662 RVA=0x6C2000");
        }

        [Token(Token = "0x6014663")]
        [Address(RVA = "0x1376580", Offset = "0x1374F80", VA = "0x181376580", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014663 token=0x6014663 RVA=0x1376580");
        }

        [Token(Token = "0x6014665")]
        [Address(RVA = "0x13769F0", Offset = "0x13753F0", VA = "0x1813769F0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014665 token=0x6014665 RVA=0x13769F0");
        }
    }

    [Token(Token = "0x4011063")]
    [FieldOffset(Offset = "0x10")]
    private RigidbodySpawner[] _rigidbodySpawners;

    [Token(Token = "0x4011064")]
    [FieldOffset(Offset = "0x18")]
    private CharacterJointSpawner[] _jointSpawners;

    [Token(Token = "0x4011065")]
    [FieldOffset(Offset = "0x20")]
    private List<PlayerRigidbodySleepHierarchy> _rigidbodySleepHierarchy;

    [Token(Token = "0x4011066")]
    [FieldOffset(Offset = "0x28")]
    private Vector3 _velocity;

    [Token(Token = "0x4011067")]
    [FieldOffset(Offset = "0x34")]
    private CollisionDetectionMode _collisionDetectionMode;

    [Token(Token = "0x4011068")]
    [FieldOffset(Offset = "0x38")]
    private MonoBehaviour _owner;

    [Token(Token = "0x4011069")]
    [FieldOffset(Offset = "0x40")]
    private Func<bool, float, bool> _checkCorpseIsStill;

    [Token(Token = "0x401106A")]
    [FieldOffset(Offset = "0x48")]
    private Action _onRigidbodyStopped;

    [Token(Token = "0x401106B")]
    [FieldOffset(Offset = "0x50")]
    private bool _keepRigidbody;

    [Token(Token = "0x401106C")]
    [FieldOffset(Offset = "0x51")]
    private bool _putToSleep;

    [Token(Token = "0x401106D")]
    [FieldOffset(Offset = "0x54")]
    private float _maxDepenetrationVelocity;

    [Token(Token = "0x401106E")]
    [FieldOffset(Offset = "0x58")]
    private bool _isPhysicsDone;

    [Token(Token = "0x401106F")]
    [FieldOffset(Offset = "0x60")]
    private Coroutine _workingCycleCoroutine;

    [Token(Token = "0x4011070")]
    [FieldOffset(Offset = "0x68")]
    [CanBeNull]
    private Func<bool> _isVisibleTest;

    [Token(Token = "0x4011071")]
    [FieldOffset(Offset = "0x70")]
    private Rigidbody _weaponRigidbody;

    [Token(Token = "0x4011072")]
    [FieldOffset(Offset = "0x78")]
    private Joint _weaponJoint;

    [Token(Token = "0x4011073")]
    [FieldOffset(Offset = "0x80")]
    private bool _hasImpulse;

    [Token(Token = "0x4011074")]
    [FieldOffset(Offset = "0x88")]
    private RigidbodySpawner _impulseRigidbodySpawner;

    [Token(Token = "0x4011075")]
    [FieldOffset(Offset = "0x90")]
    private Vector3 _impulseDirection;

    [Token(Token = "0x4011076")]
    [FieldOffset(Offset = "0x9C")]
    private Vector3 _impulsePoint;

    [Token(Token = "0x4011077")]
    [FieldOffset(Offset = "0xA8")]
    private float _impulseThrust;

    [Token(Token = "0x4011078")]
    [FieldOffset(Offset = "0xB0")]
    private readonly List<Collider> _weaponCollidersBuffer;

    [Token(Token = "0x4011079")]
    [FieldOffset(Offset = "0xB8")]
    private readonly List<Collider> _corpseCollidersBuffer;

    [Token(Token = "0x401107A")]
    [FieldOffset(Offset = "0xC0")]
    private PlayerBody _playerBody;

    [Token(Token = "0x1700353A")]
    public Rigidbody WeaponRigidbody
    {
        [Token(Token = "0x6014643")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x06014643 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._weaponRigidbody;
        }
    }

    [Token(Token = "0x6014644")]
    [Address(RVA = "0x13724F0", Offset = "0x1370EF0", VA = "0x1813724F0")]
    public CorpseRagdoll(
        RigidbodySpawner[] rigidbodySpawners,
        CharacterJointSpawner[] jointSpawners,
        List<PlayerRigidbodySleepHierarchy> rigidbodySleepHierarchy,
        Vector3 velocity,
        float maxDepenetrationVelocity,
        CollisionDetectionMode collisionDetectionMode,
        MonoBehaviour owner,
        Func<bool, float, bool> checkCorpseIsStill,
        PlayerBody playerBody,
        Func<bool> isVisibleTest,
        Action onRigidbodyStopped,
        bool keepRigidbody,
        bool putToSleep
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014644 token=0x6014644 RVA=0x13724F0");
    }

    [Token(Token = "0x6014645")]
    [Address(RVA = "0x1372A30", Offset = "0x1371430", VA = "0x181372A30")]
    public void BreakBodyJointToItemInHands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014645 token=0x6014645 RVA=0x1372A30");
    }

    [Token(Token = "0x6014646")]
    [Address(RVA = "0x1372B20", Offset = "0x1371520", VA = "0x181372B20")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014646 token=0x6014646 RVA=0x1372B20");
    }

    [Token(Token = "0x6014647")]
    [Address(RVA = "0x13732D0", Offset = "0x1371CD0", VA = "0x1813732D0")]
    [IteratorStateMachine(typeof(_003CWorkingCycle_003Ed__29))]
    private IEnumerator WorkingCycle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014647 token=0x6014647 RVA=0x13732D0");
    }

    [Token(Token = "0x6014648")]
    [Address(RVA = "0x1373370", Offset = "0x1371D70", VA = "0x181373370")]
    [IteratorStateMachine(typeof(_003CCleanup_003Ed__30))]
    private IEnumerator Cleanup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014648 token=0x6014648 RVA=0x1373370");
    }

    [Token(Token = "0x6014649")]
    [Address(RVA = "0x1373410", Offset = "0x1371E10", VA = "0x181373410")]
    public void ForceStopRigidBody()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014649 token=0x6014649 RVA=0x1373410");
    }

    [Token(Token = "0x601464A")]
    [Address(RVA = "0x1373430", Offset = "0x1371E30", VA = "0x181373430")]
    public void TakeNetworkAuthority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601464A token=0x601464A RVA=0x1373430");
    }

    [Token(Token = "0x601464B")]
    [Address(RVA = "0x1373440", Offset = "0x1371E40", VA = "0x181373440")]
    public void CompleteNetworkSync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601464B token=0x601464B RVA=0x1373440");
    }

    [Token(Token = "0x601464C")]
    [Address(RVA = "0x1373450", Offset = "0x1371E50", VA = "0x181373450")]
    private void StopSimulation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601464C token=0x601464C RVA=0x1373450");
    }

    [Token(Token = "0x601464D")]
    [Address(RVA = "0x1373570", Offset = "0x1371F70", VA = "0x181373570")]
    private void StartCleanup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601464D token=0x601464D RVA=0x1373570");
    }

    [Token(Token = "0x601464E")]
    [Address(RVA = "0x1373610", Offset = "0x1372010", VA = "0x181373610")]
    public void WakeUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601464E token=0x601464E RVA=0x1373610");
    }

    [Token(Token = "0x601464F")]
    [Address(RVA = "0x1373830", Offset = "0x1372230", VA = "0x181373830")]
    private void StopRigidbody(Rigidbody rigidbody)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601464F token=0x601464F RVA=0x1373830");
    }

    [Token(Token = "0x6014650")]
    [Address(RVA = "0x1373920", Offset = "0x1372320", VA = "0x181373920")]
    private void GetPartsTogether()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014650 token=0x6014650 RVA=0x1373920");
    }

    [Token(Token = "0x6014651")]
    [Address(RVA = "0x1373C00", Offset = "0x1372600", VA = "0x181373C00")]
    public void AttachWeapon(
        Rigidbody weaponRigidbody,
        GameObject playerGameObject,
        PlayerBones playerBones,
        TransformLinks links,
        bool fixedHinge,
        Vector3 velocity
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014651 token=0x6014651 RVA=0x1373C00");
    }

    [Token(Token = "0x6014652")]
    [Address(RVA = "0x1374B80", Offset = "0x1373580", VA = "0x181374B80")]
    private void IgnoreWeaponToCorpseCollisions(Rigidbody weaponRigidbody)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014652 token=0x6014652 RVA=0x1374B80");
    }

    [Token(Token = "0x6014653")]
    [Address(RVA = "0x1374F80", Offset = "0x1373980", VA = "0x181374F80")]
    private Joint HandAttach(GameObject body, Rigidbody connectedBody)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014653 token=0x6014653 RVA=0x1374F80");
    }

    [Token(Token = "0x6014654")]
    [Address(RVA = "0x1375180", Offset = "0x1373B80", VA = "0x181375180")]
    private Joint StrapAttach(GameObject body, Rigidbody connectedBody, Vector3 p1, Vector3 p2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014654 token=0x6014654 RVA=0x1375180");
    }

    [Token(Token = "0x6014655")]
    [Address(RVA = "0x13755B0", Offset = "0x1373FB0", VA = "0x1813755B0")]
    private void StopWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014655 token=0x6014655 RVA=0x13755B0");
    }

    [Token(Token = "0x6014656")]
    [Address(RVA = "0x1375690", Offset = "0x1374090", VA = "0x181375690")]
    public void ClearWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014656 token=0x6014656 RVA=0x1375690");
    }

    [Token(Token = "0x6014657")]
    [Address(RVA = "0x13758B0", Offset = "0x13742B0", VA = "0x1813758B0")]
    private bool FindRigidbodySpawner(Collider collider, out RigidbodySpawner rigidbodySpawner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014657 token=0x6014657 RVA=0x13758B0");
    }

    [Token(Token = "0x6014658")]
    [Address(RVA = "0x1375B30", Offset = "0x1374530", VA = "0x181375B30")]
    public void ApplyImpulse(Collider collider, Vector3 direction, Vector3 point, float thrust)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014658 token=0x6014658 RVA=0x1375B30");
    }

    [Token(Token = "0x6014659")]
    [Address(RVA = "0x1375C10", Offset = "0x1374610", VA = "0x181375C10")]
    private void TryToApplyImpulse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014659 token=0x6014659 RVA=0x1375C10");
    }

    [Token(Token = "0x601465A")]
    [Address(RVA = "0x1375D50", Offset = "0x1374750", VA = "0x181375D50")]
    private void ApplyImpulse(Rigidbody rigidbody, Vector3 direction, Vector3 point, float thrust)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601465A token=0x601465A RVA=0x1375D50");
    }
}
