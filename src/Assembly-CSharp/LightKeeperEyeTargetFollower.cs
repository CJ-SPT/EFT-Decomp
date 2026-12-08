// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000BB5")]
public class LightKeeperEyeTargetFollower : MonoBehaviour
{
    [Token(Token = "0x2000BB6")]
    public enum EEditorToggleEye
    {
        [Token(Token = "0x4004627")]
        Left,

        [Token(Token = "0x4004628")]
        Right,
    }

    [Token(Token = "0x2000BB7")]
    [CompilerGenerated]
    private sealed class _003CLookAtRotation_003Ed__52 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4004629")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400462A")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400462B")]
        [FieldOffset(Offset = "0x20")]
        public LightKeeperEyeTargetFollower _003C_003E4__this;

        [Token(Token = "0x400462C")]
        [FieldOffset(Offset = "0x28")]
        private bool _003CrotationStartedForLeftEye_003E5__2;

        [Token(Token = "0x400462D")]
        [FieldOffset(Offset = "0x29")]
        private bool _003CrotationStartedForRightEye_003E5__3;

        [Token(Token = "0x17000CD0")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60052FE")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052FE token=0x60052FE RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000CD1")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6005300")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005300 token=0x6005300 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60052FB")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CLookAtRotation_003Ed__52(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052FB token=0x60052FB RVA=0x6C2010");
        }

        [Token(Token = "0x60052FC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052FC token=0x60052FC RVA=0x6C2000");
        }

        [Token(Token = "0x60052FD")]
        [Address(RVA = "0x1EB1D90", Offset = "0x1EB0790", VA = "0x181EB1D90", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052FD token=0x60052FD RVA=0x1EB1D90");
        }

        [Token(Token = "0x60052FF")]
        [Address(RVA = "0x1EB3420", Offset = "0x1EB1E20", VA = "0x181EB3420", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052FF token=0x60052FF RVA=0x1EB3420");
        }
    }

    [Token(Token = "0x4004601")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Transform _transformToLookAt;

    [Token(Token = "0x4004602")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private SkinnedMeshRenderer _headMesh;

    [Token(Token = "0x4004603")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _lerpToTargetRotationSpeed;

    [Token(Token = "0x4004604")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _angleDifForStartRotation;

    [Token(Token = "0x4004605")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _angleDifForStopRotation;

    [Token(Token = "0x4004606")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private bool _returnStartRotationOnEnd;

    [Token(Token = "0x4004607")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private int angleToBlendShapeMultiplier;

    [Token(Token = "0x4004608")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private EEditorToggleEye _eyeToShow;

    [Token(Token = "0x4004609")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Transform _leftEye;

    [Token(Token = "0x400460A")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private string _leBlendOnRight;

    [Token(Token = "0x400460B")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private string _leBlendOnLeft;

    [Token(Token = "0x400460C")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private string _leBlendOnUp;

    [Token(Token = "0x400460D")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private string _leBlendOnDown;

    [Token(Token = "0x400460E")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Vector3 _leAdditionalRotation;

    [Token(Token = "0x400460F")]
    [FieldOffset(Offset = "0x7C")]
    [SerializeField]
    private Space _leAdditionalRotSpace;

    [Token(Token = "0x4004610")]
    [FieldOffset(Offset = "0x80")]
    private Vector3 _leftEyeForwardOnStart;

    [Token(Token = "0x4004611")]
    [FieldOffset(Offset = "0x8C")]
    private Quaternion _leftEyeRotationOnStart;

    [Token(Token = "0x4004612")]
    [FieldOffset(Offset = "0x9C")]
    private Vector3 _realLookTargetDirForLeftEye;

    [Token(Token = "0x4004613")]
    [FieldOffset(Offset = "0xA8")]
    private Vector3 _lerpedLookTargetDirForLeftEye;

    [Token(Token = "0x4004614")]
    [FieldOffset(Offset = "0xB4")]
    private float _leUpBlendLastValue;

    [Token(Token = "0x4004615")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Transform _rightEye;

    [Token(Token = "0x4004616")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private string _reBlendOnRight;

    [Token(Token = "0x4004617")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private string _reBlendOnLeft;

    [Token(Token = "0x4004618")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private string _reBlendOnUp;

    [Token(Token = "0x4004619")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private string _reBlendOnDown;

    [Token(Token = "0x400461A")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Vector3 _reAdditionalRotation;

    [Token(Token = "0x400461B")]
    [FieldOffset(Offset = "0xEC")]
    [SerializeField]
    private Space _reAdditionalRotSpace;

    [Token(Token = "0x400461C")]
    [FieldOffset(Offset = "0xF0")]
    private Vector3 _rightEyeForwardOnStart;

    [Token(Token = "0x400461D")]
    [FieldOffset(Offset = "0xFC")]
    private Quaternion _rightEyeRotationOnStart;

    [Token(Token = "0x400461E")]
    [FieldOffset(Offset = "0x10C")]
    private Vector3 _realLookTargetDirForRightEye;

    [Token(Token = "0x400461F")]
    [FieldOffset(Offset = "0x118")]
    private Vector3 _lerpedLookTargetDirForRightEye;

    [Token(Token = "0x4004620")]
    [FieldOffset(Offset = "0x124")]
    private float _reUpBlendLastValue;

    [Token(Token = "0x4004621")]
    [FieldOffset(Offset = "0x128")]
    private Dictionary<string, int> blendShapeNamesWithIDs;

    [Token(Token = "0x4004622")]
    [FieldOffset(Offset = "0x130")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x4004623")]
    [FieldOffset(Offset = "0x138")]
    private Coroutine _lookAtRotationCoroutine;

    [Token(Token = "0x4004624")]
    [FieldOffset(Offset = "0x140")]
    private bool _blockUpBlendShapes;

    [Token(Token = "0x4004625")]
    [FieldOffset(Offset = "0x148")]
    private Transform testT;

    [Token(Token = "0x17000CCA")]
    public float LeftEyeUpBlendLastValue
    {
        [Token(Token = "0x60052EB")]
        [Address(RVA = "0x8B3470", Offset = "0x8B1E70", VA = "0x1808B3470")]
        get
        {
            // Reimplemented token=0x060052EB nativeRVA=0x8B3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._leUpBlendLastValue;
        }
    }

    [Token(Token = "0x17000CCB")]
    public string LefttEyeBlendOnUp
    {
        [Token(Token = "0x60052EC")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x060052EC nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._leBlendOnUp;
        }
    }

    [Token(Token = "0x17000CCC")]
    public string RightEyeBlendOnUp
    {
        [Token(Token = "0x60052ED")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        get
        {
            // Reimplemented token=0x060052ED nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._reBlendOnUp;
        }
    }

    [Token(Token = "0x17000CCD")]
    public float RightEyeUpBlendLastValue
    {
        [Token(Token = "0x60052EE")]
        [Address(RVA = "0x1EB0930", Offset = "0x1EAF330", VA = "0x181EB0930")]
        get
        {
            // Reimplemented token=0x060052EE nativeRVA=0x1EB0930.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._reUpBlendLastValue;
        }
    }

    [Token(Token = "0x17000CCE")]
    private Vector3 LeftEyeCurrentForward
    {
        [Token(Token = "0x60052EF")]
        [Address(RVA = "0x1EB0940", Offset = "0x1EAF340", VA = "0x181EB0940")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052EF token=0x60052EF RVA=0x1EB0940"); }
    }

    [Token(Token = "0x17000CCF")]
    private Vector3 RightEyeCurrentForward
    {
        [Token(Token = "0x60052F0")]
        [Address(RVA = "0x1EB09A0", Offset = "0x1EAF3A0", VA = "0x181EB09A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052F0 token=0x60052F0 RVA=0x1EB09A0"); }
    }

    [Token(Token = "0x60052F1")]
    [Address(RVA = "0x1EB0A00", Offset = "0x1EAF400", VA = "0x181EB0A00")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052F1 token=0x60052F1 RVA=0x1EB0A00");
    }

    [Token(Token = "0x60052F2")]
    [Address(RVA = "0x1EB1040", Offset = "0x1EAFA40", VA = "0x181EB1040")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052F2 token=0x60052F2 RVA=0x1EB1040");
    }

    [Token(Token = "0x60052F3")]
    [Address(RVA = "0x1EB10E0", Offset = "0x1EAFAE0", VA = "0x181EB10E0")]
    private void OnInteractWithKeeperZoneEvent(InteractWithKeeperZoneEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052F3 token=0x60052F3 RVA=0x1EB10E0");
    }

    [Token(Token = "0x60052F4")]
    [Address(RVA = "0x1EB11B0", Offset = "0x1EAFBB0", VA = "0x181EB11B0")]
    public void ToggleWorking(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052F4 token=0x60052F4 RVA=0x1EB11B0");
    }

    [Token(Token = "0x60052F5")]
    [Address(RVA = "0x1EB1940", Offset = "0x1EB0340", VA = "0x181EB1940")]
    [IteratorStateMachine(typeof(_003CLookAtRotation_003Ed__52))]
    private IEnumerator LookAtRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052F5 token=0x60052F5 RVA=0x1EB1940");
    }

    [Token(Token = "0x60052F6")]
    [Address(RVA = "0x15EADF0", Offset = "0x15E97F0", VA = "0x1815EADF0")]
    public void ToggleBlockBlendShapes(bool blockIt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052F6 token=0x60052F6 RVA=0x15EADF0");
    }

    [Token(Token = "0x60052F7")]
    [Address(RVA = "0x1EB19E0", Offset = "0x1EB03E0", VA = "0x181EB19E0")]
    public float GetSignedAngle(float angle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052F7 token=0x60052F7 RVA=0x1EB19E0");
    }

    [Token(Token = "0x60052F8")]
    [Address(RVA = "0x1EB1A00", Offset = "0x1EB0400", VA = "0x181EB1A00")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052F8 token=0x60052F8 RVA=0x1EB1A00");
    }

    [Token(Token = "0x60052F9")]
    [Address(RVA = "0x1EB1C40", Offset = "0x1EB0640", VA = "0x181EB1C40")]
    public LightKeeperEyeTargetFollower()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052F9 token=0x60052F9 RVA=0x1EB1C40");
    }

    [Token(Token = "0x60052FA")]
    [Address(RVA = "0x1EB10E0", Offset = "0x1EAFAE0", VA = "0x181EB10E0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__48_0(InteractWithKeeperZoneEvent interactEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060052FA token=0x60052FA RVA=0x1EB10E0");
    }
}
