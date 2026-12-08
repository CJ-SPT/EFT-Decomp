// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout.ShootingRange;

[Token(Token = "0x2002719")]
public class PaperTarget : MonoBehaviour
{
    [Token(Token = "0x400DAC1")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private DecalSystem _decal;

    [Token(Token = "0x400DAC2")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private HideoutTargetBallisticCollider[] _colliders;

    [Token(Token = "0x400DAC3")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<TargetColliderType, int> m_OnHitTarget;

    [Token(Token = "0x140002DB")]
    public event Action<TargetColliderType, int> OnHitTarget
    {
        [Token(Token = "0x600F413")]
        [Address(RVA = "0xE00060", Offset = "0xDFEA60", VA = "0x180E00060")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F413 token=0x600F413 RVA=0xE00060"); }
        [Token(Token = "0x600F414")]
        [Address(RVA = "0xE00170", Offset = "0xDFEB70", VA = "0x180E00170")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F414 token=0x600F414 RVA=0xE00170"); }
    }

    [Token(Token = "0x600F415")]
    [Address(RVA = "0xE00280", Offset = "0xDFEC80", VA = "0x180E00280")]
    protected void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F415 token=0x600F415 RVA=0xE00280");
    }

    [Token(Token = "0x600F416")]
    [Address(RVA = "0xE00460", Offset = "0xDFEE60", VA = "0x180E00460")]
    protected void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F416 token=0x600F416 RVA=0xE00460");
    }

    [Token(Token = "0x600F417")]
    [Address(RVA = "0xE00640", Offset = "0xDFF040", VA = "0x180E00640")]
    private void HandleHitTarget(TargetColliderType targetColliderType, int segmentTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F417 token=0x600F417 RVA=0xE00640");
    }

    [Token(Token = "0x600F418")]
    [Address(RVA = "0xE00660", Offset = "0xDFF060", VA = "0x180E00660")]
    public void Replace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F418 token=0x600F418 RVA=0xE00660");
    }

    [Token(Token = "0x600F419")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PaperTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F419 token=0x600F419 RVA=0x6C3700");
    }
}
