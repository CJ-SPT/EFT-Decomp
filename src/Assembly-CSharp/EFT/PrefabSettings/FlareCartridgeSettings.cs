// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.PrefabSettings;

[Token(Token = "0x20029AD")]
public sealed class FlareCartridgeSettings : ThrowableSettings
{
    [Token(Token = "0x400E696")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private GameObject _projectileAmmo;

    [Token(Token = "0x400E697")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private List<MeshRenderer> _meshRenderers;

    [Token(Token = "0x400E698")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _succesfullHeight;

    [Token(Token = "0x400E699")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private FlareColorType _flareColorType;

    [Token(Token = "0x400E69A")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private string _airDropTemplateId;

    [Token(Token = "0x400E69B")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private float _initialSpeed;

    [Token(Token = "0x400E69C")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private float _flareTimeAfterStart;

    [Token(Token = "0x400E69D")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private float _flareLifetime;

    [Token(Token = "0x400E69E")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    private float _weight;

    [Token(Token = "0x400E69F")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private float _rigidbodyDrag;

    [Token(Token = "0x400E6A0")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    private float _collisionDrag;

    [Token(Token = "0x400E6A1")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private GameObject _flareEffectPrefab;

    [Token(Token = "0x17002768")]
    public GameObject ProjectileAmmo
    {
        [Token(Token = "0x6010411")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06010411 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._projectileAmmo;
        }
    }

    [Token(Token = "0x17002769")]
    public float SuccesfullHeight
    {
        [Token(Token = "0x6010412")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x06010412 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._succesfullHeight;
        }
    }

    [Token(Token = "0x1700276A")]
    public FlareColorType FlareColorType
    {
        [Token(Token = "0x6010413")]
        [Address(RVA = "0x954BF0", Offset = "0x9535F0", VA = "0x180954BF0")]
        get
        {
            // Reimplemented token=0x06010413 nativeRVA=0x954BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._flareColorType;
        }
    }

    [Token(Token = "0x1700276B")]
    public string AirDropTemplateId
    {
        [Token(Token = "0x6010414")]
        [Address(RVA = "0xF063D0", Offset = "0xF04DD0", VA = "0x180F063D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010414 token=0x6010414 RVA=0xF063D0"); }
    }

    [Token(Token = "0x1700276C")]
    public float InitialSpeed
    {
        [Token(Token = "0x6010415")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x06010415 nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._initialSpeed;
        }
    }

    [Token(Token = "0x1700276D")]
    public float FlareTimeAfterStart
    {
        [Token(Token = "0x6010416")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30")]
        get
        {
            // Reimplemented token=0x06010416 nativeRVA=0x927B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._flareTimeAfterStart;
        }
    }

    [Token(Token = "0x1700276E")]
    public float FlareLifetime
    {
        [Token(Token = "0x6010417")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        get
        {
            // Reimplemented token=0x06010417 nativeRVA=0x927B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._flareLifetime;
        }
    }

    [Token(Token = "0x1700276F")]
    public float Weight
    {
        [Token(Token = "0x6010418")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get
        {
            // Reimplemented token=0x06010418 nativeRVA=0xBE6B20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._weight;
        }
    }

    [Token(Token = "0x17002770")]
    public float RigidbodyDrag
    {
        [Token(Token = "0x6010419")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get
        {
            // Reimplemented token=0x06010419 nativeRVA=0xBE6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rigidbodyDrag;
        }
    }

    [Token(Token = "0x17002771")]
    public float CollisionDrag
    {
        [Token(Token = "0x601041A")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420")]
        get
        {
            // Reimplemented token=0x0601041A nativeRVA=0x78D420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._collisionDrag;
        }
    }

    [Token(Token = "0x17002772")]
    public GameObject FlareEffectPrefab
    {
        [Token(Token = "0x601041B")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x0601041B nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._flareEffectPrefab;
        }
    }

    [Token(Token = "0x601041C")]
    [Address(RVA = "0xF063F0", Offset = "0xF04DF0", VA = "0x180F063F0")]
    public void SwitchMeshRenderersActive(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601041C token=0x601041C RVA=0xF063F0");
    }

    [Token(Token = "0x601041D")]
    [Address(RVA = "0xF065E0", Offset = "0xF04FE0", VA = "0x180F065E0")]
    public FlareCartridgeSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601041D token=0x601041D RVA=0xF065E0");
    }
}
