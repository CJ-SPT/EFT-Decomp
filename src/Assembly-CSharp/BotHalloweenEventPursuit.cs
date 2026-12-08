// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

[Token(Token = "0x20007D8")]
public class BotHalloweenEventPursuit
{
    [Token(Token = "0x4002E07")]
    [FieldOffset(Offset = "0x10")]
    private readonly IPlayer _curTarget;

    [Token(Token = "0x4002E08")]
    [FieldOffset(Offset = "0x18")]
    private IPlayer _zombieCaller;

    [Token(Token = "0x4002E09")]
    [FieldOffset(Offset = "0x20")]
    private List<BotOwner> _connectedZombies;

    [Token(Token = "0x4002E0A")]
    [FieldOffset(Offset = "0x28")]
    private AIPeriodAction _checkTargetOnVisual;

    [Token(Token = "0x4002E0B")]
    [FieldOffset(Offset = "0x30")]
    private Action<BotHalloweenEventPursuit> _onStop;

    [Token(Token = "0x4002E0C")]
    [FieldOffset(Offset = "0x38")]
    private float callRadius;

    [Token(Token = "0x4002E0D")]
    [FieldOffset(Offset = "0x40")]
    private LocationSettings.Location.BotHalloween2024 _halloweenParams;

    [Token(Token = "0x4002E0E")]
    [FieldOffset(Offset = "0x48")]
    private bool _allowSpawnByTarget;

    [Token(Token = "0x4002E0F")]
    [FieldOffset(Offset = "0x49")]
    [CompilerGenerated]
    private bool Disposed__BackingField;

    [Token(Token = "0x1700091D")]
    public IPlayer Target
    {
        [Token(Token = "0x6003765")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06003765 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._curTarget;
        }
    }

    [Token(Token = "0x1700091E")]
    public Vector3 CallerPosition
    {
        [Token(Token = "0x6003766")]
        [Address(RVA = "0x1C64F90", Offset = "0x1C63990", VA = "0x181C64F90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003766 token=0x6003766 RVA=0x1C64F90"); }
    }

    [Token(Token = "0x1700091F")]
    public Vector3 CurPosition
    {
        [Token(Token = "0x6003767")]
        [Address(RVA = "0x1C65010", Offset = "0x1C63A10", VA = "0x181C65010")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003767 token=0x6003767 RVA=0x1C65010"); }
    }

    [Token(Token = "0x17000920")]
    public Vector3 TargetLastSeenPosition
    {
        [Token(Token = "0x6003768")]
        [Address(RVA = "0x1C65090", Offset = "0x1C63A90", VA = "0x181C65090")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003768 token=0x6003768 RVA=0x1C65090"); }
    }

    [Token(Token = "0x17000921")]
    private float MaxCallRadius
    {
        [Token(Token = "0x6003769")]
        [Address(RVA = "0x1C651E0", Offset = "0x1C63BE0", VA = "0x181C651E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003769 token=0x6003769 RVA=0x1C651E0"); }
    }

    [Token(Token = "0x17000922")]
    private float callDr
    {
        [Token(Token = "0x600376A")]
        [Address(RVA = "0x1C65200", Offset = "0x1C63C00", VA = "0x181C65200")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600376A token=0x600376A RVA=0x1C65200"); }
    }

    [Token(Token = "0x17000923")]
    public bool Disposed
    {
        [Token(Token = "0x600376B")]
        [Address(RVA = "0x181C230", Offset = "0x181AC30", VA = "0x18181C230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600376B nativeRVA=0x181C230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Disposed__BackingField;
        }
        [Token(Token = "0x600376C")]
        [Address(RVA = "0x181C240", Offset = "0x181AC40", VA = "0x18181C240")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600376C nativeRVA=0x181C240.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Disposed__BackingField = value;
        }
    }

    [Token(Token = "0x17000924")]
    public bool TargetAllowToSpawnCrowd
    {
        [Token(Token = "0x600376D")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        get
        {
            // Reimplemented token=0x0600376D nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._allowSpawnByTarget;
        }
    }

    [Token(Token = "0x600376E")]
    [Address(RVA = "0x1C65220", Offset = "0x1C63C20", VA = "0x181C65220")]
    public BotHalloweenEventPursuit(
        IPlayer curTarget,
        BotOwner zombieCaller,
        Action<BotHalloweenEventPursuit> OnStop,
        LocationSettings.Location.BotHalloween2024 halloweenParams
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600376E token=0x600376E RVA=0x1C65220");
    }

    [Token(Token = "0x600376F")]
    [Address(RVA = "0x1C65910", Offset = "0x1C64310", VA = "0x181C65910")]
    private bool AllowSpawnByTarget(IPlayer trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600376F token=0x600376F RVA=0x1C65910");
    }

    [Token(Token = "0x6003770")]
    [Address(RVA = "0x1C65A70", Offset = "0x1C64470", VA = "0x181C65A70")]
    public bool Contains(IPlayer bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003770 token=0x6003770 RVA=0x1C65A70");
    }

    [Token(Token = "0x6003771")]
    [Address(RVA = "0x1C65C90", Offset = "0x1C64690", VA = "0x181C65C90")]
    private void CheckOnVisual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003771 token=0x6003771 RVA=0x1C65C90");
    }

    [Token(Token = "0x6003772")]
    [Address(RVA = "0x1C66210", Offset = "0x1C64C10", VA = "0x181C66210")]
    public void FindNextCallerOrDisposePursuit(IPlayer obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003772 token=0x6003772 RVA=0x1C66210");
    }

    [Token(Token = "0x6003773")]
    [Address(RVA = "0x1C60960", Offset = "0x1C5F360", VA = "0x181C60960")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003773 token=0x6003773 RVA=0x1C60960");
    }

    [Token(Token = "0x6003774")]
    [Address(RVA = "0x1C664E0", Offset = "0x1C64EE0", VA = "0x181C664E0")]
    public void AddZombie(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003774 token=0x6003774 RVA=0x1C664E0");
    }

    [Token(Token = "0x6003775")]
    [Address(RVA = "0x1C66720", Offset = "0x1C65120", VA = "0x181C66720")]
    private void OnBotPlayerDeadOrUnspawn(IPlayer obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003775 token=0x6003775 RVA=0x1C66720");
    }

    [Token(Token = "0x6003776")]
    [Address(RVA = "0x1C66910", Offset = "0x1C65310", VA = "0x181C66910")]
    private void OnIPlayerDeadOrUnspawn(IPlayer obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003776 token=0x6003776 RVA=0x1C66910");
    }

    [Token(Token = "0x6003777")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
    private bool TryFindNext()
    {
        // Reimplemented token=0x06003777 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6003778")]
    [Address(RVA = "0x1C66920", Offset = "0x1C65320", VA = "0x181C66920")]
    private void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003778 token=0x6003778 RVA=0x1C66920");
    }

    [Token(Token = "0x6003779")]
    [Address(RVA = "0x1C66C10", Offset = "0x1C65610", VA = "0x181C66C10")]
    public bool ReadyToSpawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003779 token=0x6003779 RVA=0x1C66C10");
    }
}
