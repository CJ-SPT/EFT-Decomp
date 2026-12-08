// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000179")]
public class AttackMoving : MoveNode<CoreActionResultParams>
{
    [Serializable]
    [Token(Token = "0x200017A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000857")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000858")]
        [FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__12_1;

        [Token(Token = "0x6000950")]
        [Address(RVA = "0x1CDBC00", Offset = "0x1CDA600", VA = "0x181CDBC00")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000950 token=0x6000950 RVA=0x1CDBC00");
        }

        [Token(Token = "0x6000951")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000951 token=0x6000951 RVA=0x6C2000");
        }

        [Token(Token = "0x6000952")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CUpdateNodeByBrain_003Eb__12_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000952 token=0x6000952 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200017B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x4000859")]
        [FieldOffset(Offset = "0x10")]
        public AttackMoving _003C_003E4__this;

        [Token(Token = "0x400085A")]
        [FieldOffset(Offset = "0x18")]
        public float recalcTime;

        [Token(Token = "0x400085B")]
        [FieldOffset(Offset = "0x1C")]
        public bool withShoot;

        [Token(Token = "0x6000953")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000953 token=0x6000953 RVA=0x6C2000");
        }

        [Token(Token = "0x6000954")]
        [Address(RVA = "0x1CDBCA0", Offset = "0x1CDA6A0", VA = "0x181CDBCA0")]
        internal void _003CUpdateNodeByBrain_003Eb__0(CustomNavigationPoint navigationPoint)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000954 token=0x6000954 RVA=0x1CDBCA0");
        }
    }

    [Token(Token = "0x400084E")]
    [FieldOffset(Offset = "0x28")]
    public float DangerTime;

    [Token(Token = "0x400084F")]
    [FieldOffset(Offset = "0x30")]
    protected readonly Aiming _aiming;

    [Token(Token = "0x4000850")]
    [FieldOffset(Offset = "0x38")]
    private readonly BifacialTransform _ownerTransform;

    [Token(Token = "0x4000851")]
    [FieldOffset(Offset = "0x40")]
    private readonly BifacialTransform _ownerWeaponRoot;

    [Token(Token = "0x4000852")]
    [FieldOffset(Offset = "0x48")]
    private float _lastRecalcTime;

    [Token(Token = "0x4000853")]
    [FieldOffset(Offset = "0x4C")]
    private int _cantAttackTimes;

    [Token(Token = "0x4000854")]
    [FieldOffset(Offset = "0x50")]
    private Vector3 _goDirection;

    [Token(Token = "0x4000855")]
    [FieldOffset(Offset = "0x5C")]
    private float _updatePointTimer;

    [Token(Token = "0x4000856")]
    [FieldOffset(Offset = "0x60")]
    private float _nextCoverCheck;

    [Token(Token = "0x17000272")]
    public float LOOK_TO_ENEMY_IF_SEEN
    {
        [Token(Token = "0x6000949")]
        [Address(RVA = "0x1CDA9D0", Offset = "0x1CD93D0", VA = "0x181CDA9D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000949 token=0x6000949 RVA=0x1CDA9D0"); }
    }

    [Token(Token = "0x600094A")]
    [Address(RVA = "0x1CDAA10", Offset = "0x1CD9410", VA = "0x181CDAA10")]
    public AttackMoving(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600094A token=0x600094A RVA=0x1CDAA10");
    }

    [Token(Token = "0x600094B")]
    [Address(RVA = "0x1CDABF0", Offset = "0x1CD95F0", VA = "0x181CDABF0", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600094B token=0x600094B RVA=0x1CDABF0");
    }

    [Token(Token = "0x600094C")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "8")]
    protected virtual bool UseSenseEnemyPositionOnCoverSearch()
    {
        // Reimplemented token=0x0600094C nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x600094D")]
    [Address(RVA = "0x1CDB740", Offset = "0x1CDA140", VA = "0x181CDB740", Slot = "9")]
    protected virtual Aiming GetAiming(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600094D token=0x600094D RVA=0x1CDB740");
    }

    [Token(Token = "0x600094E")]
    [Address(RVA = "0x1CDB7A0", Offset = "0x1CDA1A0", VA = "0x181CDB7A0", Slot = "10")]
    protected virtual void AimingAndShoot(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600094E token=0x600094E RVA=0x1CDB7A0");
    }

    [Token(Token = "0x600094F")]
    [Address(RVA = "0x1CDBB20", Offset = "0x1CDA520", VA = "0x181CDBB20")]
    protected void RestartFindTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600094F token=0x600094F RVA=0x1CDBB20");
    }
}
