// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BF4")]
public class StationaryPlayerState : IdlePlayerState
{
    [Token(Token = "0x2001BF5")]
    public enum EStationaryStage
    {
        [Token(Token = "0x400A370")]
        In,

        [Token(Token = "0x400A371")]
        Main,

        [Token(Token = "0x400A372")]
        Out,
    }

    [Token(Token = "0x2001BF6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x400A373")]
        [FieldOffset(Offset = "0x10")]
        public Player.FirearmController firearm;

        [Token(Token = "0x400A374")]
        [FieldOffset(Offset = "0x18")]
        public StationaryPlayerState _003C_003E4__this;

        [Token(Token = "0x600B9A2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B9A2 token=0x600B9A2 RVA=0x6C2000");
        }

        [Token(Token = "0x600B9A3")]
        [Address(RVA = "0x8B2000", Offset = "0x8B0A00", VA = "0x1808B2000")]
        internal void _003CSpawned_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B9A3 token=0x600B9A3 RVA=0x8B2000");
        }

        [Token(Token = "0x600B9A4")]
        [Address(RVA = "0x8B21F0", Offset = "0x8B0BF0", VA = "0x1808B21F0")]
        internal void _003CSpawned_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B9A4 token=0x600B9A4 RVA=0x8B21F0");
        }
    }

    [Token(Token = "0x400A362")]
    private const float OUT_TRANSITION_LENGTH = 0.5f;

    [Token(Token = "0x400A363")]
    private const float DISTANCE_THRESHOLD = 0.1f;

    [Token(Token = "0x400A364")]
    [FieldOffset(Offset = "0xB0")]
    public EStationaryStage Stage;

    [Token(Token = "0x400A365")]
    [FieldOffset(Offset = "0xB8")]
    public StationaryWeapon StationaryWeapon;

    [Token(Token = "0x400A366")]
    [FieldOffset(Offset = "0xC0")]
    private Vector2 _exitRotation;

    [Token(Token = "0x400A367")]
    [FieldOffset(Offset = "0xC8")]
    private Vector2 _outVelocity;

    [Token(Token = "0x400A368")]
    [FieldOffset(Offset = "0xD0")]
    private float _outVelocityX;

    [Token(Token = "0x400A369")]
    [FieldOffset(Offset = "0xD4")]
    private float _outVelocityY;

    [Token(Token = "0x400A36A")]
    [FieldOffset(Offset = "0xD8")]
    private float _outTime;

    [Token(Token = "0x400A36B")]
    [FieldOffset(Offset = "0xE0")]
    private Transform _weaponTransform;

    [Token(Token = "0x400A36C")]
    [FieldOffset(Offset = "0xE8")]
    private bool _denied;

    [Token(Token = "0x400A36D")]
    [FieldOffset(Offset = "0xF0")]
    private Action _handsChangingEventUnsubscribe;

    [Token(Token = "0x400A36E")]
    [FieldOffset(Offset = "0xF8")]
    private Action _shotUnsubscribe;

    [Token(Token = "0x17001BEB")]
    public virtual bool OutOfOperationRange
    {
        [Token(Token = "0x600B991")]
        [Address(RVA = "0x8B0900", Offset = "0x8AF300", VA = "0x1808B0900", Slot = "48")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B991 token=0x600B991 RVA=0x8B0900"); }
    }

    [Token(Token = "0x600B990")]
    [Address(RVA = "0x89DA10", Offset = "0x89C410", VA = "0x18089DA10")]
    public StationaryPlayerState(MovementContext movementContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B990 token=0x600B990 RVA=0x89DA10");
    }

    [Token(Token = "0x600B992")]
    [Address(RVA = "0x8B0A20", Offset = "0x8AF420", VA = "0x1808B0A20", Slot = "10")]
    public override void Enter(bool isFromSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B992 token=0x600B992 RVA=0x8B0A20");
    }

    [Token(Token = "0x600B993")]
    [Address(RVA = "0x8B0CB0", Offset = "0x8AF6B0", VA = "0x1808B0CB0")]
    private void Spawned(Player.AbstractHandsController arg1, Player.AbstractHandsController newContoller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B993 token=0x600B993 RVA=0x8B0CB0");
    }

    [Token(Token = "0x600B994")]
    [Address(RVA = "0x8B1390", Offset = "0x8AFD90", VA = "0x1808B1390", Slot = "45")]
    public override void OnInteraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B994 token=0x600B994 RVA=0x8B1390");
    }

    [Token(Token = "0x600B995")]
    [Address(RVA = "0x8B13E0", Offset = "0x8AFDE0", VA = "0x1808B13E0")]
    private void MovementContextOnHandsChangedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B995 token=0x600B995 RVA=0x8B13E0");
    }

    [Token(Token = "0x600B996")]
    [Address(RVA = "0x8B1450", Offset = "0x8AFE50", VA = "0x1808B1450")]
    private void OnHandsControllerChanged(Player.AbstractHandsController arg1, Player.AbstractHandsController arg2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B996 token=0x600B996 RVA=0x8B1450");
    }

    [Token(Token = "0x600B997")]
    [Address(RVA = "0x8B1760", Offset = "0x8B0160", VA = "0x1808B1760", Slot = "47")]
    public override void DropStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B997 token=0x600B997 RVA=0x8B1760");
    }

    [Token(Token = "0x600B998")]
    [Address(RVA = "0x8B17B0", Offset = "0x8B01B0", VA = "0x1808B17B0", Slot = "24")]
    public override void Rotate(Vector2 deltaRotation, bool ignoreClamp = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B998 token=0x600B998 RVA=0x8B17B0");
    }

    [Token(Token = "0x600B999")]
    [Address(RVA = "0x8B1C30", Offset = "0x8B0630", VA = "0x1808B1C30", Slot = "14")]
    protected override void ManualAnimatorMoveUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B999 token=0x600B999 RVA=0x8B1C30");
    }

    [Token(Token = "0x600B99A")]
    [Address(RVA = "0x8B1CE0", Offset = "0x8B06E0", VA = "0x1808B1CE0", Slot = "11")]
    public override void Exit(bool toSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B99A token=0x600B99A RVA=0x8B1CE0");
    }

    [Token(Token = "0x600B99B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "36")]
    public override void Jump()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B99B token=0x600B99B RVA=0x6C2000");
    }

    [Token(Token = "0x600B99C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "41")]
    public override void EnableBreath(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B99C token=0x600B99C RVA=0x6C2000");
    }

    [Token(Token = "0x600B99D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "40")]
    public override void EnableSprint(bool enable, bool isToggle = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B99D token=0x600B99D RVA=0x6C2000");
    }

    [Token(Token = "0x600B99E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "38")]
    public override void Prone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B99E token=0x600B99E RVA=0x6C2000");
    }

    [Token(Token = "0x600B99F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "46")]
    public override void BlindFire(int b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B99F token=0x600B99F RVA=0x6C2000");
    }

    [Token(Token = "0x600B9A0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "32")]
    public override void ChangeSpeed(float speedDelta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B9A0 token=0x600B9A0 RVA=0x6C2000");
    }

    [Token(Token = "0x600B9A1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "31")]
    public override void ChangePose(float poseDelta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B9A1 token=0x600B9A1 RVA=0x6C2000");
    }
}
