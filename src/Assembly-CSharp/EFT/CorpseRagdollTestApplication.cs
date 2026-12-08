// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001712")]
public class CorpseRagdollTestApplication : AbstractApplication
{
    [Token(Token = "0x40089AA")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private GameObject _corpsePrefab;

    [Token(Token = "0x40089AB")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private GameObject _weaponPrefab;

    [Token(Token = "0x40089AC")]
    [FieldOffset(Offset = "0x40")]
    private List<CorpseRagdollTest> _corpses;

    [Token(Token = "0x40089AD")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Vector3 _velocity;

    [Token(Token = "0x40089AE")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private float _maxDepenetrationVelocity;

    [Token(Token = "0x40089AF")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private CollisionDetectionMode _collisionDetectionMode;

    [Token(Token = "0x40089B0")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    private bool _keepRigidbody;

    [Token(Token = "0x40089B1")]
    [FieldOffset(Offset = "0x5D")]
    [SerializeField]
    private bool _putToSleep;

    [Token(Token = "0x40089B2")]
    [FieldOffset(Offset = "0x5E")]
    [SerializeField]
    private bool _dropWeapon;

    [Token(Token = "0x40089B3")]
    [FieldOffset(Offset = "0x5F")]
    [SerializeField]
    private bool _weaponFixedHinge;

    [Token(Token = "0x17001692")]
    protected override EUpdateQueue PlayerUpdateQueue
    {
        [Token(Token = "0x6009668")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009668 token=0x6009668 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x6009669")]
    [Address(RVA = "0x24FAF20", Offset = "0x24F9920", VA = "0x1824FAF20", Slot = "6")]
    protected override LogConfiguration CreateLogConfiguration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009669 token=0x6009669 RVA=0x24FAF20");
    }

    [Token(Token = "0x600966A")]
    [Address(RVA = "0x24FAF70", Offset = "0x24F9970", VA = "0x1824FAF70")]
    public void SpawnCorpse(int count = 1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600966A token=0x600966A RVA=0x24FAF70");
    }

    [Token(Token = "0x600966B")]
    [Address(RVA = "0x24FB3F0", Offset = "0x24F9DF0", VA = "0x1824FB3F0")]
    public void DropAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600966B token=0x600966B RVA=0x24FB3F0");
    }

    [Token(Token = "0x600966C")]
    [Address(RVA = "0x24FB980", Offset = "0x24FA380", VA = "0x1824FB980")]
    public void ResetAVGSimulationDeltaTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600966C token=0x600966C RVA=0x24FB980");
    }

    [Token(Token = "0x600966D")]
    [Address(RVA = "0x24FBAE0", Offset = "0x24FA4E0", VA = "0x1824FBAE0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600966D token=0x600966D RVA=0x24FBAE0");
    }

    [Token(Token = "0x600966E")]
    [Address(RVA = "0x24FBB60", Offset = "0x24FA560", VA = "0x1824FBB60")]
    public CorpseRagdollTestApplication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600966E token=0x600966E RVA=0x24FBB60");
    }
}
