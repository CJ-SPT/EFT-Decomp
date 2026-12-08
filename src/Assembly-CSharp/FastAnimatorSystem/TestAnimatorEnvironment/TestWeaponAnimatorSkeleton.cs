// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace FastAnimatorSystem.TestAnimatorEnvironment;

[Token(Token = "0x2001401")]
public class TestWeaponAnimatorSkeleton : MonoBehaviour
{
    [Token(Token = "0x40079DD")]
    [FieldOffset(Offset = "0x20")]
    public TextAsset fastAnimatorJson;

    [Token(Token = "0x40079DE")]
    [FieldOffset(Offset = "0x28")]
    private IAnimator _animator;

    [Token(Token = "0x17001324")]
    public IAnimator Animator
    {
        [Token(Token = "0x600820A")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600820A nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._animator;
        }
    }

    [Token(Token = "0x600820B")]
    [Address(RVA = "0x2344A10", Offset = "0x2343410", VA = "0x182344A10")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600820B token=0x600820B RVA=0x2344A10");
    }

    [Token(Token = "0x600820C")]
    [Address(RVA = "0x2344CA0", Offset = "0x23436A0", VA = "0x182344CA0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600820C token=0x600820C RVA=0x2344CA0");
    }

    [Token(Token = "0x600820D")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public TestWeaponAnimatorSkeleton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600820D token=0x600820D RVA=0x6C3700");
    }
}
