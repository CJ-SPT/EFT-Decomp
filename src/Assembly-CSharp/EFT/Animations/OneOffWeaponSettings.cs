// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Animations;

[Token(Token = "0x2002988")]
public class OneOffWeaponSettings : MonoBehaviour
{
    [Token(Token = "0x400E4A9")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private GameObject _ammo;

    [Token(Token = "0x400E4AA")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private bool _canAim;

    [Token(Token = "0x17002718")]
    public GameObject SpawneAmmo
    {
        [Token(Token = "0x601025B")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0601025B nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._ammo;
        }
    }

    [Token(Token = "0x17002719")]
    public bool CanAim
    {
        [Token(Token = "0x601025C")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        get
        {
            // Reimplemented token=0x0601025C nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._canAim;
        }
    }

    [Token(Token = "0x601025D")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public OneOffWeaponSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601025D token=0x601025D RVA=0x6C3700");
    }
}
