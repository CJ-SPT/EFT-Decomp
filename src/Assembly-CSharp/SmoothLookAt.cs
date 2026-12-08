// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000C4F")]
public class SmoothLookAt : MonoBehaviour
{
    [Token(Token = "0x2000C50")]
    [CompilerGenerated]
    private sealed class _003CLookAtRotation_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40049B2")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40049B3")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40049B4")]
        [FieldOffset(Offset = "0x20")]
        public SmoothLookAt _003C_003E4__this;

        [Token(Token = "0x40049B5")]
        [FieldOffset(Offset = "0x28")]
        private bool _003CrotationStarted_003E5__2;

        [Token(Token = "0x17000D39")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6005649")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005649 token=0x6005649 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000D3A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600564B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600564B token=0x600564B RVA=0x765DD0"); }
        }

        [Token(Token = "0x6005646")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CLookAtRotation_003Ed__19(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005646 token=0x6005646 RVA=0x6C2010");
        }

        [Token(Token = "0x6005647")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005647 token=0x6005647 RVA=0x6C2000");
        }

        [Token(Token = "0x6005648")]
        [Address(RVA = "0x1EFE030", Offset = "0x1EFCA30", VA = "0x181EFE030", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005648 token=0x6005648 RVA=0x1EFE030");
        }

        [Token(Token = "0x600564A")]
        [Address(RVA = "0x1EFE850", Offset = "0x1EFD250", VA = "0x181EFE850", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600564A token=0x600564A RVA=0x1EFE850");
        }
    }

    [Token(Token = "0x2000C51")]
    [CompilerGenerated]
    private sealed class _003CReturnToStartRotation_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40049B6")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40049B7")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40049B8")]
        [FieldOffset(Offset = "0x20")]
        public SmoothLookAt _003C_003E4__this;

        [Token(Token = "0x40049B9")]
        [FieldOffset(Offset = "0x28")]
        private Quaternion _003CstartRotation_003E5__2;

        [Token(Token = "0x40049BA")]
        [FieldOffset(Offset = "0x38")]
        private float _003CnormalizedTime_003E5__3;

        [Token(Token = "0x17000D3B")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600564F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600564F token=0x600564F RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000D3C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6005651")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005651 token=0x6005651 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600564C")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CReturnToStartRotation_003Ed__17(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600564C token=0x600564C RVA=0x6C2010");
        }

        [Token(Token = "0x600564D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600564D token=0x600564D RVA=0x6C2000");
        }

        [Token(Token = "0x600564E")]
        [Address(RVA = "0x1EFE890", Offset = "0x1EFD290", VA = "0x181EFE890", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600564E token=0x600564E RVA=0x1EFE890");
        }

        [Token(Token = "0x6005650")]
        [Address(RVA = "0x1EFEBF0", Offset = "0x1EFD5F0", VA = "0x181EFEBF0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005650 token=0x6005650 RVA=0x1EFEBF0");
        }
    }

    [Token(Token = "0x40049A6")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private float _lerpToTargetRotationSpeed;

    [Token(Token = "0x40049A7")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private float _angleDifForStartRotation;

    [Token(Token = "0x40049A8")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _angleDifForStopRotation;

    [Token(Token = "0x40049A9")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private bool _returnStartRotationOnEnd;

    [Token(Token = "0x40049AA")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _returnToStartRotationTime;

    [Token(Token = "0x40049AB")]
    [FieldOffset(Offset = "0x38")]
    private Transform _transformForRotation;

    [Token(Token = "0x40049AC")]
    [FieldOffset(Offset = "0x40")]
    private Transform _transformToLookAt;

    [Token(Token = "0x40049AD")]
    [FieldOffset(Offset = "0x48")]
    private Vector3 _realLookTargetDir;

    [Token(Token = "0x40049AE")]
    [FieldOffset(Offset = "0x54")]
    private Vector3 _lerpedLookTargetDir;

    [Token(Token = "0x40049AF")]
    [FieldOffset(Offset = "0x60")]
    private Coroutine _lookAtRotationCoroutine;

    [Token(Token = "0x40049B0")]
    [FieldOffset(Offset = "0x68")]
    private Coroutine _returnRotationCoroutine;

    [Token(Token = "0x40049B1")]
    [FieldOffset(Offset = "0x70")]
    private Quaternion _localRotationOnStart;

    [Token(Token = "0x600563D")]
    [Address(RVA = "0x1EFD740", Offset = "0x1EFC140", VA = "0x181EFD740")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600563D token=0x600563D RVA=0x1EFD740");
    }

    [Token(Token = "0x600563E")]
    [Address(RVA = "0x1EFD750", Offset = "0x1EFC150", VA = "0x181EFD750")]
    private void HardStopAllRotations()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600563E token=0x600563E RVA=0x1EFD750");
    }

    [Token(Token = "0x600563F")]
    [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
    public void SetTransformForRotation(Transform forRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600563F token=0x600563F RVA=0x72C160");
    }

    [Token(Token = "0x6005640")]
    [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
    public void SetTransformToLookAt(Transform toLookAt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005640 token=0x6005640 RVA=0x7397B0");
    }

    [Token(Token = "0x6005641")]
    [Address(RVA = "0x1EFD7D0", Offset = "0x1EFC1D0", VA = "0x181EFD7D0")]
    public void ToggleWorking(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005641 token=0x6005641 RVA=0x1EFD7D0");
    }

    [Token(Token = "0x6005642")]
    [Address(RVA = "0x1EFDCD0", Offset = "0x1EFC6D0", VA = "0x181EFDCD0")]
    [IteratorStateMachine(typeof(_003CReturnToStartRotation_003Ed__17))]
    private IEnumerator ReturnToStartRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005642 token=0x6005642 RVA=0x1EFDCD0");
    }

    [Token(Token = "0x6005643")]
    [Address(RVA = "0x1EFDD70", Offset = "0x1EFC770", VA = "0x181EFDD70")]
    public float GetTimeToLookAt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005643 token=0x6005643 RVA=0x1EFDD70");
    }

    [Token(Token = "0x6005644")]
    [Address(RVA = "0x1EFDF30", Offset = "0x1EFC930", VA = "0x181EFDF30")]
    [IteratorStateMachine(typeof(_003CLookAtRotation_003Ed__19))]
    private IEnumerator LookAtRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005644 token=0x6005644 RVA=0x1EFDF30");
    }

    [Token(Token = "0x6005645")]
    [Address(RVA = "0x1EFDFD0", Offset = "0x1EFC9D0", VA = "0x181EFDFD0")]
    public SmoothLookAt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005645 token=0x6005645 RVA=0x1EFDFD0");
    }
}
