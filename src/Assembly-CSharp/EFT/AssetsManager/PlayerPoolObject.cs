// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using RootMotion.FinalIK;
using UnityEngine;

namespace EFT.AssetsManager;

[Token(Token = "0x2004120")]
[DisallowMultipleComponent]
public class PlayerPoolObject : AssetPoolObject
{
    [Token(Token = "0x2004121")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x40152EA")]
        [FieldOffset(Offset = "0x10")]
        public EBodyPartColliderType parent;

        [Token(Token = "0x40152EB")]
        [FieldOffset(Offset = "0x14")]
        public EBodyPartColliderType child;

        [Token(Token = "0x6018D14")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D14 token=0x6018D14 RVA=0x6C2000");
        }

        [Token(Token = "0x6018D15")]
        [Address(RVA = "0xCFC900", Offset = "0xCFB300", VA = "0x180CFC900")]
        internal bool _003CConnectRigidbodySleepHierarchy_003Eb__0(PlayerRigidbodySleepHierarchy hierarchy)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D15 token=0x6018D15 RVA=0xCFC900");
        }

        [Token(Token = "0x6018D16")]
        [Address(RVA = "0x19B7020", Offset = "0x19B5A20", VA = "0x1819B7020")]
        internal bool _003CConnectRigidbodySleepHierarchy_003Eb__1(PlayerRigidbodySleepHierarchy hierarchy)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D16 token=0x6018D16 RVA=0x19B7020");
        }
    }

    [Token(Token = "0x40152DD")]
    [FieldOffset(Offset = "0x90")]
    public GrounderFBBIK GrounderFbbik;

    [Token(Token = "0x40152DE")]
    [FieldOffset(Offset = "0x98")]
    public FullBodyBipedIK FullBodyBipedIk;

    [Token(Token = "0x40152DF")]
    [FieldOffset(Offset = "0xA0")]
    public HitReaction HitReaction;

    [Token(Token = "0x40152E0")]
    [FieldOffset(Offset = "0xA8")]
    public LimbIK[] LimbIks;

    [Token(Token = "0x40152E1")]
    [FieldOffset(Offset = "0xB0")]
    public Animator Animator;

    [Token(Token = "0x40152E2")]
    [FieldOffset(Offset = "0xB8")]
    public CharacterControllerSpawner CharacterControllerSpawner;

    [Token(Token = "0x40152E3")]
    [FieldOffset(Offset = "0xC0")]
    public PlayerBones PlayerBones;

    [Token(Token = "0x40152E4")]
    [FieldOffset(Offset = "0xC8")]
    public BodyDetailTrauma DetailTrauma;

    [Token(Token = "0x40152E5")]
    [FieldOffset(Offset = "0xD0")]
    public PlayerOverlapManager PlayerOverlapManager;

    [Token(Token = "0x40152E6")]
    [FieldOffset(Offset = "0xD8")]
    public AnimatorDefaultStateCache AnimatorDefaultStateCache;

    [Token(Token = "0x40152E7")]
    [FieldOffset(Offset = "0xE0")]
    public RigidbodySpawner[] RigidbodySpawners;

    [Token(Token = "0x40152E8")]
    [FieldOffset(Offset = "0xE8")]
    public CharacterJointSpawner[] JointSpawners;

    [Token(Token = "0x40152E9")]
    [FieldOffset(Offset = "0xF0")]
    public List<PlayerRigidbodySleepHierarchy> PlayerRigidbodySleepHierarchy;

    [Token(Token = "0x6018D0A")]
    [Address(RVA = "0x19B5740", Offset = "0x19B4140", VA = "0x1819B5740", Slot = "7")]
    public override void OnCreatePoolRoleModel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D0A token=0x6018D0A RVA=0x19B5740");
    }

    [Token(Token = "0x6018D0B")]
    [Address(RVA = "0x19B5990", Offset = "0x19B4390", VA = "0x1819B5990")]
    public static List<PlayerRigidbodySleepHierarchy> CreatePlayerRigidbodySleepHierarchy(RigidbodySpawner[] rigidbodySpawners)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D0B token=0x6018D0B RVA=0x19B5990");
    }

    [Token(Token = "0x6018D0C")]
    [Address(RVA = "0x19B5C50", Offset = "0x19B4650", VA = "0x1819B5C50")]
    private static void ConnectRigidbodySleepHierarchy(
        List<PlayerRigidbodySleepHierarchy> playerRigidbodySleepHierarchy,
        EBodyPartColliderType parent,
        EBodyPartColliderType child
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D0C token=0x6018D0C RVA=0x19B5C50");
    }

    [Token(Token = "0x6018D0D")]
    public override void OnCreatePoolObject<TAssetPoolObject>([CanBeNull] AbstractAssetsPool<TAssetPoolObject> assetsPoolParent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D0D token=0x6018D0D RVA=unavailable");
    }

    [Token(Token = "0x6018D0E")]
    [Address(RVA = "0x19B5DD0", Offset = "0x19B47D0", VA = "0x1819B5DD0")]
    private void CacheData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D0E token=0x6018D0E RVA=0x19B5DD0");
    }

    [Token(Token = "0x6018D0F")]
    [Address(RVA = "0x19B6350", Offset = "0x19B4D50", VA = "0x1819B6350", Slot = "11")]
    protected virtual void SetupAnimator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D0F token=0x6018D0F RVA=0x19B6350");
    }

    [Token(Token = "0x6018D10")]
    [Address(RVA = "0x19B6560", Offset = "0x19B4F60", VA = "0x1819B6560", Slot = "4")]
    public override void OnGetFromPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D10 token=0x6018D10 RVA=0x19B6560");
    }

    [Token(Token = "0x6018D11")]
    [Address(RVA = "0x19B65A0", Offset = "0x19B4FA0", VA = "0x1819B65A0", Slot = "5")]
    protected override void ReturnToPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D11 token=0x6018D11 RVA=0x19B65A0");
    }

    [Token(Token = "0x6018D12")]
    [Address(RVA = "0x19B6EC0", Offset = "0x19B58C0", VA = "0x1819B6EC0")]
    private void CreateRigidbodiesForRagdoll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D12 token=0x6018D12 RVA=0x19B6EC0");
    }

    [Token(Token = "0x6018D13")]
    [Address(RVA = "0x19B5520", Offset = "0x19B3F20", VA = "0x1819B5520")]
    public PlayerPoolObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D13 token=0x6018D13 RVA=0x19B5520");
    }
}
