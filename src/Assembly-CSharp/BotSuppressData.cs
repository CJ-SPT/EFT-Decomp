// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000592")]
public abstract class BotSuppressData : BotData
{
    [Token(Token = "0x4001E96")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    protected bool _inProcess;

    [Token(Token = "0x4001E97")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    protected CustomNavigationPoint _pointToSuppressFrom;

    [Token(Token = "0x4001E98")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    protected EnemyInfo _enemyToSupress;

    [Token(Token = "0x4001E99")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private float _supressedTime;

    [Token(Token = "0x4001E9A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    private Vector3? _posToShoot;

    [Token(Token = "0x4001E9B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    protected float _anyWayEndTime;

    [Token(Token = "0x4001E9C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool Complete__BackingField;

    [Token(Token = "0x1700067B")]
    public bool Complete
    {
        [Token(Token = "0x6002977")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002977 nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Complete__BackingField;
        }
        [Token(Token = "0x6002978")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002978 nativeRVA=0x751BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Complete__BackingField = value;
        }
    }

    [Token(Token = "0x1700067C")]
    public CustomNavigationPoint PointToSuppressFrom
    {
        [Token(Token = "0x6002979")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06002979 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._pointToSuppressFrom;
        }
    }

    [Token(Token = "0x600297A")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    protected BotSuppressData([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600297A token=0x600297A RVA=0x700780");
    }

    [Token(Token = "0x600297B")]
    [Address(RVA = "0x1B20DC0", Offset = "0x1B1F7C0", VA = "0x181B20DC0")]
    public float DeltaLastSupperss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600297B token=0x600297B RVA=0x1B20DC0");
    }

    [Token(Token = "0x600297C")]
    public abstract void Activate();

    [Token(Token = "0x600297D")]
    [Address(RVA = "0x1B20E20", Offset = "0x1B1F820", VA = "0x181B20E20")]
    protected bool InitEnemy(EnemyInfo enemyToSupress, [Optional] CustomNavigationPoint pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600297D token=0x600297D RVA=0x1B20E20");
    }

    [Token(Token = "0x600297E")]
    [Address(RVA = "0x1B20F50", Offset = "0x1B1F950", VA = "0x181B20F50")]
    protected bool InitEnemy(Vector3 posToShoot, [Optional] CustomNavigationPoint pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600297E token=0x600297E RVA=0x1B20F50");
    }

    [Token(Token = "0x600297F")]
    [Address(RVA = "0x1B210C0", Offset = "0x1B1FAC0", VA = "0x181B210C0", Slot = "5")]
    public virtual Vector3? GetPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600297F token=0x600297F RVA=0x1B210C0");
    }

    [Token(Token = "0x6002980")]
    [Address(RVA = "0x1B21360", Offset = "0x1B1FD60", VA = "0x181B21360")]
    protected void CompleteTo(float delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002980 token=0x6002980 RVA=0x1B21360");
    }

    [Token(Token = "0x6002981")]
    public abstract void Dispose();
}
