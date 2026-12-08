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

[Token(Token = "0x2000851")]
public class WheelDrive : MonoBehaviour
{
    [Token(Token = "0x2000852")]
    public enum EGear
    {
        [Token(Token = "0x4003030")]
        Back,

        [Token(Token = "0x4003031")]
        Fwd,
    }

    [Token(Token = "0x2000853")]
    [CompilerGenerated]
    private sealed class _003CSleep_003Ed__30 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4003032")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4003033")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4003034")]
        [FieldOffset(Offset = "0x20")]
        public WheelDrive _003C_003E4__this;

        [Token(Token = "0x1700097D")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6003B0B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B0B token=0x6003B0B RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700097E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6003B0D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B0D token=0x6003B0D RVA=0x765DD0"); }
        }

        [Token(Token = "0x6003B08")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSleep_003Ed__30(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B08 token=0x6003B08 RVA=0x6C2010");
        }

        [Token(Token = "0x6003B09")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B09 token=0x6003B09 RVA=0x6C2000");
        }

        [Token(Token = "0x6003B0A")]
        [Address(RVA = "0x1CB20C0", Offset = "0x1CB0AC0", VA = "0x181CB20C0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B0A token=0x6003B0A RVA=0x1CB20C0");
        }

        [Token(Token = "0x6003B0C")]
        [Address(RVA = "0x1CB21C0", Offset = "0x1CB0BC0", VA = "0x181CB21C0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B0C token=0x6003B0C RVA=0x1CB21C0");
        }
    }

    [Token(Token = "0x4003013")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private RigidbodySpawner _rigidSpawner;

    [Token(Token = "0x4003014")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Transform Ballistics;

    [Token(Token = "0x4003015")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private RigidbodySpawner _bumperSpawner;

    [Token(Token = "0x4003016")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Collider _chassisCollider;

    [Token(Token = "0x4003017")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Collider _bumperCollider;

    [Token(Token = "0x4003018")]
    [FieldOffset(Offset = "0x48")]
    public EGear Gear;

    [Token(Token = "0x4003019")]
    [FieldOffset(Offset = "0x4C")]
    public Vector3 SteerTarget;

    [Token(Token = "0x400301A")]
    [FieldOffset(Offset = "0x58")]
    public Transform SteerTargetTransform;

    [Token(Token = "0x400301B")]
    [FieldOffset(Offset = "0x60")]
    public float Torque;

    [Token(Token = "0x400301C")]
    [FieldOffset(Offset = "0x64")]
    public Vector2 MinSpeedAtDistance;

    [Token(Token = "0x400301D")]
    [FieldOffset(Offset = "0x6C")]
    public Vector2 MaxpeedAtDistance;

    [Token(Token = "0x400301E")]
    [FieldOffset(Offset = "0x74")]
    public float BrakeTorque;

    [Token(Token = "0x400301F")]
    [FieldOffset(Offset = "0x78")]
    public float SteerSpeed;

    [Token(Token = "0x4003020")]
    [FieldOffset(Offset = "0x7C")]
    public Vector2 SpeedByTurnAngel;

    [Token(Token = "0x4003021")]
    [FieldOffset(Offset = "0x84")]
    private float _steerAngle;

    [Token(Token = "0x4003022")]
    [FieldOffset(Offset = "0x88")]
    private bool _brake;

    [Token(Token = "0x4003023")]
    [FieldOffset(Offset = "0x90")]
    public EasySuspension ES;

    [Token(Token = "0x4003024")]
    [FieldOffset(Offset = "0x98")]
    private Rigidbody _rigid;

    [Token(Token = "0x4003025")]
    [FieldOffset(Offset = "0xA0")]
    private Rigidbody _bumper;

    [Token(Token = "0x4003026")]
    [FieldOffset(Offset = "0xA8")]
    [Tooltip("The vehicle's speed when the physics engine can use different amount of sub-steps (in m/s).")]
    public float criticalSpeed;

    [Token(Token = "0x4003027")]
    [FieldOffset(Offset = "0xAC")]
    [Tooltip("Simulation sub-steps when the speed is above critical.")]
    public int stepsBelow;

    [Token(Token = "0x4003028")]
    [FieldOffset(Offset = "0xB0")]
    [Tooltip("Simulation sub-steps when the speed is below critical.")]
    public int stepsAbove;

    [Token(Token = "0x4003029")]
    [FieldOffset(Offset = "0xB8")]
    private WheelCollider[] wheels;

    [Token(Token = "0x400302A")]
    [FieldOffset(Offset = "0xC0")]
    private Vector3 _steerCenter;

    [Token(Token = "0x400302B")]
    [FieldOffset(Offset = "0xD0")]
    public WheelCollider[] frontWheels;

    [Token(Token = "0x400302C")]
    [FieldOffset(Offset = "0xD8")]
    public AudioSource AudioSource;

    [Token(Token = "0x400302D")]
    [FieldOffset(Offset = "0xE0")]
    public AudioClip OnStartSound;

    [Token(Token = "0x400302E")]
    [FieldOffset(Offset = "0xE8")]
    public Transform[] wheelGraphics;

    [Token(Token = "0x6003AFD")]
    [Address(RVA = "0x1CAF630", Offset = "0x1CAE030", VA = "0x181CAF630")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AFD token=0x6003AFD RVA=0x1CAF630");
    }

    [Token(Token = "0x6003AFE")]
    [Address(RVA = "0x1CAFE70", Offset = "0x1CAE870", VA = "0x181CAFE70")]
    [IteratorStateMachine(typeof(_003CSleep_003Ed__30))]
    public IEnumerator Sleep()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AFE token=0x6003AFE RVA=0x1CAFE70");
    }

    [Token(Token = "0x6003AFF")]
    [Address(RVA = "0x1CAFF10", Offset = "0x1CAE910", VA = "0x181CAFF10")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AFF token=0x6003AFF RVA=0x1CAFF10");
    }

    [Token(Token = "0x6003B00")]
    [Address(RVA = "0x1CB05F0", Offset = "0x1CAEFF0", VA = "0x181CB05F0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B00 token=0x6003B00 RVA=0x1CB05F0");
    }

    [Token(Token = "0x6003B01")]
    [Address(RVA = "0x1CB0A50", Offset = "0x1CAF450", VA = "0x181CB0A50")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B01 token=0x6003B01 RVA=0x1CB0A50");
    }

    [Token(Token = "0x6003B02")]
    [Address(RVA = "0x1CB0AC0", Offset = "0x1CAF4C0", VA = "0x181CB0AC0")]
    public void Steer(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B02 token=0x6003B02 RVA=0x1CB0AC0");
    }

    [Token(Token = "0x6003B03")]
    [Address(RVA = "0x1CB15D0", Offset = "0x1CAFFD0", VA = "0x181CB15D0")]
    private float SignedAngle(Vector3 a, Vector3 b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B03 token=0x6003B03 RVA=0x1CB15D0");
    }

    [Token(Token = "0x6003B04")]
    [Address(RVA = "0x1CB1670", Offset = "0x1CB0070", VA = "0x181CB1670")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B04 token=0x6003B04 RVA=0x1CB1670");
    }

    [Token(Token = "0x6003B05")]
    [Address(RVA = "0x1CB1CE0", Offset = "0x1CB06E0", VA = "0x181CB1CE0")]
    public void ManualBrake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B05 token=0x6003B05 RVA=0x1CB1CE0");
    }

    [Token(Token = "0x6003B06")]
    [Address(RVA = "0x1CB1E70", Offset = "0x1CB0870", VA = "0x181CB1E70")]
    private void SetupAudioSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B06 token=0x6003B06 RVA=0x1CB1E70");
    }

    [Token(Token = "0x6003B07")]
    [Address(RVA = "0x1CB1FB0", Offset = "0x1CB09B0", VA = "0x181CB1FB0")]
    public WheelDrive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B07 token=0x6003B07 RVA=0x1CB1FB0");
    }
}
