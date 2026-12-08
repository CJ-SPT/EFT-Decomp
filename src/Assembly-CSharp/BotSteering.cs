// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000526")]
public class BotSteering : BotData
{
    [Token(Token = "0x4001C74")]
    [FieldOffset(Offset = "0x18")]
    public float FirstTurnSpeed;

    [Token(Token = "0x4001C75")]
    [FieldOffset(Offset = "0x1C")]
    public float FirstTurnBigSpeed;

    [Token(Token = "0x4001C76")]
    [FieldOffset(Offset = "0x20")]
    public float TurnSpeedSprint;

    [Token(Token = "0x4001C77")]
    [FieldOffset(Offset = "0x24")]
    protected Vector3 _lookDirection;

    [Token(Token = "0x4001C78")]
    [FieldOffset(Offset = "0x30")]
    protected readonly Player _player;

    [Token(Token = "0x4001C79")]
    [FieldOffset(Offset = "0x38")]
    private Vector3 _customPoint;

    [Token(Token = "0x4001C7A")]
    [FieldOffset(Offset = "0x44")]
    private Vector3 _customDirection;

    [Token(Token = "0x4001C7B")]
    [FieldOffset(Offset = "0x50")]
    private readonly BifacialTransform _ownerTransform;

    [Token(Token = "0x4001C7C")]
    [FieldOffset(Offset = "0x58")]
    protected readonly bool _blockSteering;

    [Token(Token = "0x4001C7D")]
    [FieldOffset(Offset = "0x59")]
    private bool _isErrorLogged;

    [Token(Token = "0x4001C7E")]
    [FieldOffset(Offset = "0x5A")]
    private bool _isErrorDirectionLog;

    [Token(Token = "0x4001C7F")]
    [FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private float Speed__BackingField;

    [Token(Token = "0x4001C80")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private EBotSteering SteeringMode__BackingField;

    [Token(Token = "0x17000627")]
    public float Speed
    {
        [Token(Token = "0x6002674")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002674 nativeRVA=0xBE6B20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Speed__BackingField;
        }
        [Token(Token = "0x6002675")]
        [Address(RVA = "0xD99320", Offset = "0xD97D20", VA = "0x180D99320")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002675 nativeRVA=0xD99320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Speed__BackingField = value;
        }
    }

    [Token(Token = "0x17000628")]
    public Vector3 LookDirection
    {
        [Token(Token = "0x6002676")]
        [Address(RVA = "0x75CC30", Offset = "0x75B630", VA = "0x18075CC30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002676 token=0x6002676 RVA=0x75CC30"); }
    }

    [Token(Token = "0x17000629")]
    public EBotSteering SteeringMode
    {
        [Token(Token = "0x6002677")]
        [Address(RVA = "0x73A000", Offset = "0x738A00", VA = "0x18073A000")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002677 nativeRVA=0x73A000.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SteeringMode__BackingField;
        }
        [Token(Token = "0x6002678")]
        [Address(RVA = "0x1648390", Offset = "0x1646D90", VA = "0x181648390")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002678 nativeRVA=0x1648390.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SteeringMode__BackingField = value;
        }
    }

    [Token(Token = "0x6002679")]
    [Address(RVA = "0x1AD3650", Offset = "0x1AD2050", VA = "0x181AD3650")]
    public static BotSteering Create(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002679 token=0x6002679 RVA=0x1AD3650");
    }

    [Token(Token = "0x600267A")]
    [Address(RVA = "0x1AD3700", Offset = "0x1AD2100", VA = "0x181AD3700")]
    protected BotSteering([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600267A token=0x600267A RVA=0x1AD3700");
    }

    [Token(Token = "0x600267B")]
    [Address(RVA = "0x1AD38E0", Offset = "0x1AD22E0", VA = "0x181AD38E0")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600267B token=0x600267B RVA=0x1AD38E0");
    }

    [Token(Token = "0x600267C")]
    [Address(RVA = "0xD30740", Offset = "0xD2F140", VA = "0x180D30740")]
    public void ManualFixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600267C token=0x600267C RVA=0xD30740");
    }

    [Token(Token = "0x600267D")]
    [Address(RVA = "0x1AD3980", Offset = "0x1AD2380", VA = "0x181AD3980")]
    public void SetYAngle(float angle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600267D token=0x600267D RVA=0x1AD3980");
    }

    [Token(Token = "0x600267E")]
    [Address(RVA = "0x1AD3AB0", Offset = "0x1AD24B0", VA = "0x181AD3AB0")]
    public void LookToPoint(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600267E token=0x600267E RVA=0x1AD3AB0");
    }

    [Token(Token = "0x600267F")]
    [Address(RVA = "0x1AD3B00", Offset = "0x1AD2500", VA = "0x181AD3B00")]
    public void LookToPathDestPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600267F token=0x600267F RVA=0x1AD3B00");
    }

    [Token(Token = "0x6002680")]
    [Address(RVA = "0x1AD3B40", Offset = "0x1AD2540", VA = "0x181AD3B40")]
    public void LookToMovingDirection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002680 token=0x6002680 RVA=0x1AD3B40");
    }

    [Token(Token = "0x6002681")]
    [Address(RVA = "0x1AD3B80", Offset = "0x1AD2580", VA = "0x181AD3B80")]
    public void LookToPoint(Vector3 point, float rotateSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002681 token=0x6002681 RVA=0x1AD3B80");
    }

    [Token(Token = "0x6002682")]
    [Address(RVA = "0x1AD3BA0", Offset = "0x1AD25A0", VA = "0x181AD3BA0")]
    public void LookToMovingDirection(float rotateSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002682 token=0x6002682 RVA=0x1AD3BA0");
    }

    [Token(Token = "0x6002683")]
    [Address(RVA = "0x1AD3BB0", Offset = "0x1AD25B0", VA = "0x181AD3BB0")]
    public void LookToDirection(Vector3 dir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002683 token=0x6002683 RVA=0x1AD3BB0");
    }

    [Token(Token = "0x6002684")]
    [Address(RVA = "0x1AD3C50", Offset = "0x1AD2650", VA = "0x181AD3C50")]
    public void LookToDirection(Vector3 dir, float rotateSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002684 token=0x6002684 RVA=0x1AD3C50");
    }

    [Token(Token = "0x6002685")]
    [Address(RVA = "0x1AD3CA0", Offset = "0x1AD26A0", VA = "0x181AD3CA0")]
    public void LookToPathDestPoint(float rotateSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002685 token=0x6002685 RVA=0x1AD3CA0");
    }

    [Token(Token = "0x6002686")]
    [Address(RVA = "0x1AD3CB0", Offset = "0x1AD26B0", VA = "0x181AD3CB0")]
    public void SetYByDir(Vector3 dir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002686 token=0x6002686 RVA=0x1AD3CB0");
    }

    [Token(Token = "0x6002687")]
    [Address(RVA = "0x1AD3DF0", Offset = "0x1AD27F0", VA = "0x181AD3DF0")]
    public float CalcYByDir(Vector3 dir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002687 token=0x6002687 RVA=0x1AD3DF0");
    }

    [Token(Token = "0x6002688")]
    [Address(RVA = "0xD99320", Offset = "0xD97D20", VA = "0x180D99320")]
    private void SetCurRotateSpeed(float rotateSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002688 token=0x6002688 RVA=0xD99320");
    }

    [Token(Token = "0x6002689")]
    [Address(RVA = "0x1AD3E90", Offset = "0x1AD2890", VA = "0x181AD3E90", Slot = "4")]
    protected virtual void SetXAngle(float degPerSec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002689 token=0x6002689 RVA=0x1AD3E90");
    }

    [Token(Token = "0x600268A")]
    [Address(RVA = "0x1AD4390", Offset = "0x1AD2D90", VA = "0x181AD4390", Slot = "5")]
    protected virtual void Steering()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600268A token=0x600268A RVA=0x1AD4390");
    }

    [Token(Token = "0x600268B")]
    [Address(RVA = "0x1AD49E0", Offset = "0x1AD33E0", VA = "0x181AD49E0", Slot = "6")]
    protected virtual bool CanSteerToMovingDirection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600268B token=0x600268B RVA=0x1AD49E0");
    }
}
