// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200087E")]
public class SmallPhysicsObject : MonoBehaviour
{
    [Token(Token = "0x200087F")]
    public enum EPhysicsObjectType
    {
        [Token(Token = "0x400315F")]
        Books,

        [Token(Token = "0x4003160")]
        CardBoard,

        [Token(Token = "0x4003161")]
        CoolerBottle,

        [Token(Token = "0x4003162")]
        Cup,

        [Token(Token = "0x4003163")]
        GlassBottle,

        [Token(Token = "0x4003164")]
        HardPlastic,

        [Token(Token = "0x4003165")]
        MediumGeneric,

        [Token(Token = "0x4003166")]
        MetalCandlestick,

        [Token(Token = "0x4003167")]
        Monitor,

        [Token(Token = "0x4003168")]
        SmallBox,

        [Token(Token = "0x4003169")]
        SmallPaper,

        [Token(Token = "0x400316A")]
        SmallPlastic,

        [Token(Token = "0x400316B")]
        TincanEmpty,
    }

    [Serializable]
    [Token(Token = "0x2000880")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400316C")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400316D")]
        [FieldOffset(Offset = "0x8")]
        public static Action<Rigidbody> _003C_003E9__28_0;

        [Token(Token = "0x6003C50")]
        [Address(RVA = "0x1CC8B70", Offset = "0x1CC7570", VA = "0x181CC8B70")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C50 token=0x6003C50 RVA=0x1CC8B70");
        }

        [Token(Token = "0x6003C51")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C51 token=0x6003C51 RVA=0x6C2000");
        }

        [Token(Token = "0x6003C52")]
        [Address(RVA = "0x1CC8C10", Offset = "0x1CC7610", VA = "0x181CC8C10")]
        internal void _003CAwake_003Eb__28_0(Rigidbody x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C52 token=0x6003C52 RVA=0x1CC8C10");
        }
    }

    [Token(Token = "0x2000881")]
    [CompilerGenerated]
    private sealed class _003CTimeOfLifeCountDown_003Ed__34 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400316E")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400316F")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4003170")]
        [FieldOffset(Offset = "0x20")]
        public SmallPhysicsObject _003C_003E4__this;

        [Token(Token = "0x170009C2")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6003C56")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C56 token=0x6003C56 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170009C3")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6003C58")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C58 token=0x6003C58 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6003C53")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CTimeOfLifeCountDown_003Ed__34(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C53 token=0x6003C53 RVA=0x6C2010");
        }

        [Token(Token = "0x6003C54")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C54 token=0x6003C54 RVA=0x6C2000");
        }

        [Token(Token = "0x6003C55")]
        [Address(RVA = "0x1CC8CB0", Offset = "0x1CC76B0", VA = "0x181CC8CB0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C55 token=0x6003C55 RVA=0x1CC8CB0");
        }

        [Token(Token = "0x6003C57")]
        [Address(RVA = "0x1CC9020", Offset = "0x1CC7A20", VA = "0x181CC9020", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C57 token=0x6003C57 RVA=0x1CC9020");
        }
    }

    [Token(Token = "0x4003143")]
    private const float COLLISION_TRACK_TIMEOUT = 0.5f;

    [Token(Token = "0x4003144")]
    private const float HIT_TRACK_TIMEOUT = 0.3f;

    [Token(Token = "0x4003145")]
    private const float MIN_COLLISION_THRESHOLD = 0.2f;

    [Token(Token = "0x4003146")]
    private const float TRAVEL_THROUGH_GLASS_THRESHOLD = 0.5f;

    [Token(Token = "0x4003147")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Collider[] PlayerColliders;

    [Token(Token = "0x4003148")]
    [FieldOffset(Offset = "0x20")]
    public EPhysicsObjectType SoundType;

    [Token(Token = "0x4003149")]
    [FieldOffset(Offset = "0x28")]
    public List<BallisticCollider> BallisticColliders;

    [Token(Token = "0x400314A")]
    [FieldOffset(Offset = "0x30")]
    public List<Rigidbody> Rigidbodies;

    [Token(Token = "0x400314B")]
    [FieldOffset(Offset = "0x38")]
    public Collider Collider;

    [Token(Token = "0x400314C")]
    [FieldOffset(Offset = "0x40")]
    public GameObject SolidObject;

    [Token(Token = "0x400314D")]
    [FieldOffset(Offset = "0x48")]
    public GameObject FragmentedObject;

    [Token(Token = "0x400314E")]
    [FieldOffset(Offset = "0x50")]
    public float TimeOfLife;

    [Token(Token = "0x400314F")]
    [FieldOffset(Offset = "0x54")]
    public float OnHitForceMultiplier;

    [Token(Token = "0x4003150")]
    [FieldOffset(Offset = "0x58")]
    public float OnTouchForceMultiplier;

    [Token(Token = "0x4003151")]
    [FieldOffset(Offset = "0x5C")]
    public float OnBlowUpForceMultiplier;

    [Token(Token = "0x4003152")]
    [FieldOffset(Offset = "0x60")]
    public float BlowUpThreshold;

    [Token(Token = "0x4003153")]
    [FieldOffset(Offset = "0x68")]
    public string ParticlesEffectName;

    [Token(Token = "0x4003154")]
    [FieldOffset(Offset = "0x70")]
    public List<InitialPosition> InitialPositions;

    [Token(Token = "0x4003155")]
    [FieldOffset(Offset = "0x78")]
    private byte _collisionNumber;

    [Token(Token = "0x4003156")]
    [FieldOffset(Offset = "0x7C")]
    private float _dontCheckUntil;

    [Token(Token = "0x4003157")]
    [FieldOffset(Offset = "0x80")]
    protected float IgnoreCollisionTrackingTimer;

    [Token(Token = "0x4003158")]
    [FieldOffset(Offset = "0x84")]
    private float _lastHitTime;

    [Token(Token = "0x4003159")]
    [FieldOffset(Offset = "0x88")]
    public Vector3 TestBlowPosition;

    [Token(Token = "0x400315A")]
    [FieldOffset(Offset = "0x94")]
    private Vector3 _lastCollidedPlayerPosition;

    [Token(Token = "0x400315B")]
    [FieldOffset(Offset = "0xA0")]
    private Coroutine _destroyCoroutine;

    [Token(Token = "0x400315C")]
    [FieldOffset(Offset = "0xA8")]
    private SoundBank _collisionSoundBank;

    [Token(Token = "0x400315D")]
    [FieldOffset(Offset = "0xB0")]
    private readonly Vector3 _sourceShift;

    [Token(Token = "0x170009C1")]
    public byte CollisionNumber
    {
        [Token(Token = "0x6003C3C")]
        [Address(RVA = "0xA8CCC0", Offset = "0xA8B6C0", VA = "0x180A8CCC0")]
        get
        {
            // Reimplemented token=0x06003C3C nativeRVA=0xA8CCC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._collisionNumber;
        }
        [Token(Token = "0x6003C3D")]
        [Address(RVA = "0x1CC5670", Offset = "0x1CC4070", VA = "0x181CC5670")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C3D token=0x6003C3D RVA=0x1CC5670"); }
    }

    [Token(Token = "0x6003C3B")]
    [Address(RVA = "0x1CC5510", Offset = "0x1CC3F10", VA = "0x181CC5510")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C3B token=0x6003C3B RVA=0x1CC5510");
    }

    [Token(Token = "0x6003C3E")]
    [Address(RVA = "0x1CC56E0", Offset = "0x1CC40E0", VA = "0x181CC56E0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C3E token=0x6003C3E RVA=0x1CC56E0");
    }

    [Token(Token = "0x6003C3F")]
    [Address(RVA = "0x1CC5E70", Offset = "0x1CC4870", VA = "0x181CC5E70")]
    public void UpdatePhysics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C3F token=0x6003C3F RVA=0x1CC5E70");
    }

    [Token(Token = "0x6003C40")]
    [Address(RVA = "0x1CC5E80", Offset = "0x1CC4880", VA = "0x181CC5E80")]
    private void CheckPlayerCollision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C40 token=0x6003C40 RVA=0x1CC5E80");
    }

    [Token(Token = "0x6003C41")]
    [Address(RVA = "0x1CC65D0", Offset = "0x1CC4FD0", VA = "0x181CC65D0")]
    private void PlayCollision(Vector3 force, Vector3 position, float forceMultiplier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C41 token=0x6003C41 RVA=0x1CC65D0");
    }

    [Token(Token = "0x6003C42")]
    [Address(RVA = "0x1CC6DD0", Offset = "0x1CC57D0", VA = "0x181CC6DD0")]
    private void StartPartciles(Vector3 force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C42 token=0x6003C42 RVA=0x1CC6DD0");
    }

    [Token(Token = "0x6003C43")]
    [Address(RVA = "0x1CC6F80", Offset = "0x1CC5980", VA = "0x181CC6F80")]
    [IteratorStateMachine(typeof(_003CTimeOfLifeCountDown_003Ed__34))]
    private IEnumerator TimeOfLifeCountDown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C43 token=0x6003C43 RVA=0x1CC6F80");
    }

    [Token(Token = "0x6003C44")]
    [Address(RVA = "0x1CC7020", Offset = "0x1CC5A20", VA = "0x181CC7020")]
    private void OnCollisionEnter(Collision collision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C44 token=0x6003C44 RVA=0x1CC7020");
    }

    [Token(Token = "0x6003C45")]
    [Address(RVA = "0x1CC70F0", Offset = "0x1CC5AF0", VA = "0x181CC70F0")]
    public void OnCollisionHandler(bool resetSound = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C45 token=0x6003C45 RVA=0x1CC70F0");
    }

    [Token(Token = "0x6003C46")]
    [Address(RVA = "0x1CC74A0", Offset = "0x1CC5EA0", VA = "0x181CC74A0")]
    private void SetupSoundBank()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C46 token=0x6003C46 RVA=0x1CC74A0");
    }

    [Token(Token = "0x6003C47")]
    [Address(RVA = "0x1CC76D0", Offset = "0x1CC60D0", VA = "0x181CC76D0")]
    private void SetupDefaultPositions(Transform t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C47 token=0x6003C47 RVA=0x1CC76D0");
    }

    [Token(Token = "0x6003C48")]
    [Address(RVA = "0x1CC7910", Offset = "0x1CC6310", VA = "0x181CC7910")]
    private void OnHit(DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C48 token=0x6003C48 RVA=0x1CC7910");
    }

    [Token(Token = "0x6003C49")]
    [Address(RVA = "0x1CC7B50", Offset = "0x1CC6550", VA = "0x181CC7B50")]
    public void OnBlowUp(Vector3 grenadePosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C49 token=0x6003C49 RVA=0x1CC7B50");
    }

    [Token(Token = "0x6003C4A")]
    [Address(RVA = "0x1CC7EC0", Offset = "0x1CC68C0", VA = "0x181CC7EC0")]
    public void ResetToDefaultPositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C4A token=0x6003C4A RVA=0x1CC7EC0");
    }

    [Token(Token = "0x6003C4B")]
    [Address(RVA = "0x1CC8560", Offset = "0x1CC6F60", VA = "0x181CC8560")]
    private void PlaySound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C4B token=0x6003C4B RVA=0x1CC8560");
    }

    [Token(Token = "0x6003C4C")]
    [Address(RVA = "0x1CC8570", Offset = "0x1CC6F70", VA = "0x181CC8570")]
    private void PlayParticles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C4C token=0x6003C4C RVA=0x1CC8570");
    }

    [Token(Token = "0x6003C4D")]
    [Address(RVA = "0x1CC8720", Offset = "0x1CC7120", VA = "0x181CC8720")]
    private void PlayGrenadeBlowup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C4D token=0x6003C4D RVA=0x1CC8720");
    }

    [Token(Token = "0x6003C4E")]
    [Address(RVA = "0x1CC8840", Offset = "0x1CC7240", VA = "0x181CC8840")]
    public SmallPhysicsObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C4E token=0x6003C4E RVA=0x1CC8840");
    }

    [Token(Token = "0x6003C4F")]
    [Address(RVA = "0x1CC8AB0", Offset = "0x1CC74B0", VA = "0x181CC8AB0")]
    static SmallPhysicsObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C4F token=0x6003C4F RVA=0x1CC8AB0");
    }
}
