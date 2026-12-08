// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200053A")]
public class BotObserveData : BotData
{
    [Token(Token = "0x4001CCF")]
    private const float DEG_OFFSET = 33f;

    [Token(Token = "0x4001CD0")]
    private const float LARGE_ANGLE_CHANCE = 15f;

    [Token(Token = "0x4001CD1")]
    private const float LARGE_ANGLE_COEFFICIENT = 4f;

    [Token(Token = "0x4001CD2")]
    private const float SPEED = 15f;

    [Token(Token = "0x4001CD3")]
    [FieldOffset(Offset = "0x18")]
    public Vector3 CoreDirection;

    [Token(Token = "0x4001CD4")]
    [FieldOffset(Offset = "0x24")]
    private bool isEven;

    [Token(Token = "0x4001CD5")]
    [FieldOffset(Offset = "0x28")]
    private Vector3 curLookDir;

    [Token(Token = "0x4001CD6")]
    [FieldOffset(Offset = "0x34")]
    private Vector3 _prevLookDir;

    [Token(Token = "0x4001CD7")]
    [FieldOffset(Offset = "0x40")]
    private float time;

    [Token(Token = "0x4001CD8")]
    [FieldOffset(Offset = "0x44")]
    private float totalTimeToTurn;

    [Token(Token = "0x4001CD9")]
    [FieldOffset(Offset = "0x48")]
    private float targetAngleHorizontal;

    [Token(Token = "0x4001CDA")]
    [FieldOffset(Offset = "0x4C")]
    private float _nextPossibleUpdate;

    [Token(Token = "0x4001CDB")]
    [FieldOffset(Offset = "0x50")]
    private BotObserverVertical _vetical;

    [Token(Token = "0x4001CDC")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private bool IsActive__BackingField;

    [Token(Token = "0x17000640")]
    public bool IsActive
    {
        [Token(Token = "0x6002721")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002721 nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive__BackingField;
        }
        [Token(Token = "0x6002722")]
        [Address(RVA = "0xC20920", Offset = "0xC1F320", VA = "0x180C20920")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002722 nativeRVA=0xC20920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsActive__BackingField = value;
        }
    }

    [Token(Token = "0x6002723")]
    [Address(RVA = "0x1AE67B0", Offset = "0x1AE51B0", VA = "0x181AE67B0")]
    public BotObserveData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002723 token=0x6002723 RVA=0x1AE67B0");
    }

    [Token(Token = "0x6002724")]
    [Address(RVA = "0x19D8100", Offset = "0x19D6B00", VA = "0x1819D8100")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002724 token=0x6002724 RVA=0x19D8100");
    }

    [Token(Token = "0x6002725")]
    [Address(RVA = "0xD4D0D0", Offset = "0xD4BAD0", VA = "0x180D4D0D0")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002725 token=0x6002725 RVA=0xD4D0D0");
    }

    [Token(Token = "0x6002726")]
    [Address(RVA = "0x1AE6950", Offset = "0x1AE5350", VA = "0x181AE6950")]
    public void SetVector(bool noTimeCheck = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002726 token=0x6002726 RVA=0x1AE6950");
    }

    [Token(Token = "0x6002727")]
    [Address(RVA = "0x1AE6BA0", Offset = "0x1AE55A0", VA = "0x181AE6BA0")]
    public void SetVectorToLook(Vector3 dir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002727 token=0x6002727 RVA=0x1AE6BA0");
    }

    [Token(Token = "0x6002728")]
    [Address(RVA = "0x1AE6DA0", Offset = "0x1AE57A0", VA = "0x181AE6DA0")]
    public void SetVector(Vector3 direction, float speed = 15f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002728 token=0x6002728 RVA=0x1AE6DA0");
    }

    [Token(Token = "0x6002729")]
    [Address(RVA = "0x1AE7150", Offset = "0x1AE5B50", VA = "0x181AE7150")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002729 token=0x6002729 RVA=0x1AE7150");
    }
}
