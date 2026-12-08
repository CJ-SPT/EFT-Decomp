// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20016CC")]
public class RocketSettings : ThrowableSettings, IRocketSettings
{
    [Token(Token = "0x400884A")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private GameObject _ammoObject;

    [Token(Token = "0x400884B")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private List<MeshRenderer> _meshRenderers;

    [Token(Token = "0x400884C")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _weight;

    [Token(Token = "0x400884D")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private float _startVelocity;

    [Token(Token = "0x400884E")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _rigidbodyDrag;

    [Token(Token = "0x400884F")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _collisionDrag;

    [Token(Token = "0x4008850")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Collider _selfCollider;

    [Token(Token = "0x4008851")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Rigidbody _rigidbody;

    [Token(Token = "0x4008852")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Material _explosionParticleMaterial;

    [Token(Token = "0x4008853")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private Gradient _thermalGradient;

    [Token(Token = "0x4008854")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Material _explosionDebugMaterial;

    [Token(Token = "0x4008855")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _debugObject;

    [Token(Token = "0x4008856")]
    [FieldOffset(Offset = "0x80")]
    [Header("Sound")]
    [Space]
    [SerializeField]
    private SoundBank _explosionSoundBank;

    [Token(Token = "0x17001616")]
    public float StartSpeed
    {
        [Token(Token = "0x60094A5")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0", Slot = "4")]
        get
        {
            // Reimplemented token=0x060094A5 nativeRVA=0xE16DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._startVelocity;
        }
        [Token(Token = "0x60094A6")]
        [Address(RVA = "0xE16DB0", Offset = "0xE157B0", VA = "0x180E16DB0")]
        set
        {
            // Reimplemented token=0x060094A6 nativeRVA=0xE16DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._startVelocity = value;
        }
    }

    [Token(Token = "0x17001617")]
    public float Weight
    {
        [Token(Token = "0x60094A7")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40", Slot = "5")]
        get
        {
            // Reimplemented token=0x060094A7 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._weight;
        }
        [Token(Token = "0x60094A8")]
        [Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50")]
        set
        {
            // Reimplemented token=0x060094A8 nativeRVA=0x715F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._weight = value;
        }
    }

    [Token(Token = "0x17001618")]
    public float Drag
    {
        [Token(Token = "0x60094A9")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0", Slot = "6")]
        get
        {
            // Reimplemented token=0x060094A9 nativeRVA=0xCCD1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rigidbodyDrag;
        }
        [Token(Token = "0x60094AA")]
        [Address(RVA = "0xE16DC0", Offset = "0xE157C0", VA = "0x180E16DC0")]
        set
        {
            // Reimplemented token=0x060094AA nativeRVA=0xE16DC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._rigidbodyDrag = value;
        }
    }

    [Token(Token = "0x17001619")]
    public GameObject Ammo
    {
        [Token(Token = "0x60094AB")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060094AB nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._ammoObject;
        }
    }

    [Token(Token = "0x1700161A")]
    public ICollection<MeshRenderer> MeshRenderers
    {
        [Token(Token = "0x60094AC")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094AC token=0x60094AC RVA=0x72C150"); }
    }

    [Token(Token = "0x1700161B")]
    public Collider SelfCollider
    {
        [Token(Token = "0x60094AD")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "8")]
        get
        {
            // Reimplemented token=0x060094AD nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selfCollider;
        }
    }

    [Token(Token = "0x1700161C")]
    public Rigidbody Rigidbody
    {
        [Token(Token = "0x60094AE")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "9")]
        get
        {
            // Reimplemented token=0x060094AE nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rigidbody;
        }
    }

    [Token(Token = "0x1700161D")]
    public Material ExplosionParticleMaterial
    {
        [Token(Token = "0x60094AF")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "10")]
        get
        {
            // Reimplemented token=0x060094AF nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._explosionParticleMaterial;
        }
    }

    [Token(Token = "0x1700161E")]
    public Gradient ThermalGradient
    {
        [Token(Token = "0x60094B0")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x060094B0 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._thermalGradient;
        }
    }

    [Token(Token = "0x1700161F")]
    public Material ExplosionDebugMaterial
    {
        [Token(Token = "0x60094B1")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x060094B1 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._explosionDebugMaterial;
        }
    }

    [Token(Token = "0x17001620")]
    public GameObject DebugObject
    {
        [Token(Token = "0x60094B2")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x060094B2 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._debugObject;
        }
    }

    [Token(Token = "0x17001621")]
    public SoundBank ExplosionSoundBank
    {
        [Token(Token = "0x60094B3")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        get
        {
            // Reimplemented token=0x060094B3 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._explosionSoundBank;
        }
    }

    [Token(Token = "0x60094B4")]
    [Address(RVA = "0x24F0460", Offset = "0x24EEE60", VA = "0x1824F0460")]
    public RocketSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094B4 token=0x60094B4 RVA=0x24F0460");
    }
}
