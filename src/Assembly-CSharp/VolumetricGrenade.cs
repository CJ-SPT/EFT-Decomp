// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using EFT.MovingPlatforms;
using EFT.VolumePropagation;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200090C")]
public class VolumetricGrenade : Grenade, MovingPlatform.IPlatformTransportee
{
    [Token(Token = "0x40034D8")]
    private const float _maxRigidbodyLifeTime = 30f;

    [Token(Token = "0x40034D9")]
    [FieldOffset(Offset = "0xF0")]
    private VolumetricThrowWeap _volumetricWeapon;

    [Token(Token = "0x40034DA")]
    [FieldOffset(Offset = "0xF8")]
    private float _emissionStart;

    [Token(Token = "0x40034DB")]
    [FieldOffset(Offset = "0xFC")]
    private bool _exploded;

    [Token(Token = "0x40034DC")]
    [FieldOffset(Offset = "0xFD")]
    private bool _stopped;

    [Token(Token = "0x40034DD")]
    [FieldOffset(Offset = "0xFE")]
    private bool _isAuthoritative;

    [Token(Token = "0x40034DE")]
    [FieldOffset(Offset = "0xFF")]
    private bool _propagationStarted;

    [Token(Token = "0x40034DF")]
    [FieldOffset(Offset = "0x100")]
    private int _sourceId;

    [Token(Token = "0x40034E0")]
    [FieldOffset(Offset = "0x104")]
    private Vector3 _propagationStartPosition;

    [Token(Token = "0x40034E1")]
    [FieldOffset(Offset = "0x110")]
    private bool _platformWasMoving;

    [Token(Token = "0x40034E2")]
    [FieldOffset(Offset = "0x114")]
    private float _emitTime;

    [Token(Token = "0x40034E3")]
    [FieldOffset(Offset = "0x118")]
    private readonly HashSet<int> _prevTickRaidIds;

    [Token(Token = "0x40034E4")]
    [FieldOffset(Offset = "0x120")]
    private readonly HashSet<int> _currentTickRaidIds;

    [Token(Token = "0x40034E5")]
    [FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private MovingPlatform Platform__BackingField;

    [Token(Token = "0x40034E6")]
    [FieldOffset(Offset = "0x130")]
    public Action<Grenade> EmissionEnd;

    [Token(Token = "0x17000A32")]
    private VolumetricGrenadeSettings VolumetricGrenadeSettings
    {
        [Token(Token = "0x6004112")]
        [Address(RVA = "0x1D48220", Offset = "0x1D46C20", VA = "0x181D48220")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004112 token=0x6004112 RVA=0x1D48220"); }
    }

    [Token(Token = "0x17000A33")]
    public MovingPlatform Platform
    {
        [Token(Token = "0x6004113")]
        [Address(RVA = "0x723220", Offset = "0x721C20", VA = "0x180723220")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004113 nativeRVA=0x723220.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Platform__BackingField;
        }
        [Token(Token = "0x6004114")]
        [Address(RVA = "0x723230", Offset = "0x721C30", VA = "0x180723230")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004114 token=0x6004114 RVA=0x723230"); }
    }

    [Token(Token = "0x17000A34")]
    public VolumetricGrenadeNetworkData NetworkData
    {
        [Token(Token = "0x6004115")]
        [Address(RVA = "0x1D482A0", Offset = "0x1D46CA0", VA = "0x181D482A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004115 token=0x6004115 RVA=0x1D482A0"); }
    }

    [Token(Token = "0x6004116")]
    [Address(RVA = "0x1D48A30", Offset = "0x1D47430", VA = "0x181D48A30", Slot = "17")]
    public override void Init(
        GrenadeSettings settings,
        int playerRaidId,
        ThrowWeap throwWeap,
        float timeSpent,
        IBallisticsCalculator calculator,
        bool isBeingPlanted
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004116 token=0x6004116 RVA=0x1D48A30");
    }

    [Token(Token = "0x6004117")]
    [Address(RVA = "0x1D48D20", Offset = "0x1D47720", VA = "0x181D48D20", Slot = "19")]
    public override void OnExplosion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004117 token=0x6004117 RVA=0x1D48D20");
    }

    [Token(Token = "0x6004118")]
    [Address(RVA = "0x1D48E30", Offset = "0x1D47830", VA = "0x181D48E30")]
    private void OnStopped(Throwable throwable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004118 token=0x6004118 RVA=0x1D48E30");
    }

    [Token(Token = "0x6004119")]
    [Address(RVA = "0x1D48E60", Offset = "0x1D47860", VA = "0x181D48E60")]
    private void TryStartPropagation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004119 token=0x6004119 RVA=0x1D48E60");
    }

    [Token(Token = "0x600411A")]
    [Address(RVA = "0x860160", Offset = "0x85EB60", VA = "0x180860160")]
    public void OnLifetimeEnded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600411A token=0x600411A RVA=0x860160");
    }

    [Token(Token = "0x600411B")]
    [Address(RVA = "0x1D49100", Offset = "0x1D47B00", VA = "0x181D49100", Slot = "20")]
    public override void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600411B token=0x600411B RVA=0x1D49100");
    }

    [Token(Token = "0x600411C")]
    [Address(RVA = "0x1D49400", Offset = "0x1D47E00", VA = "0x181D49400")]
    private void FreezeAndStop(IVolumePropagationSystem system)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600411C token=0x600411C RVA=0x1D49400");
    }

    [Token(Token = "0x600411D")]
    [Address(RVA = "0x1D49470", Offset = "0x1D47E70", VA = "0x181D49470")]
    private void HandleCollisionTick(int sourceId, IReadOnlyList<IPlayer> players)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600411D token=0x600411D RVA=0x1D49470");
    }

    [Token(Token = "0x600411E")]
    [Address(RVA = "0x1D49B20", Offset = "0x1D48520", VA = "0x181D49B20", Slot = "16")]
    public override void SetThrowForce(Vector3 force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600411E token=0x600411E RVA=0x1D49B20");
    }

    [Token(Token = "0x600411F")]
    [Address(RVA = "0x1D49CD0", Offset = "0x1D486D0", VA = "0x181D49CD0", Slot = "23")]
    protected virtual void RemoveRigidBodyOnVelocityDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600411F token=0x600411F RVA=0x1D49CD0");
    }

    [Token(Token = "0x6004120")]
    [Address(RVA = "0x1D49CE0", Offset = "0x1D486E0", VA = "0x181D49CE0")]
    public void RemoveRigidbody()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004120 token=0x6004120 RVA=0x1D49CE0");
    }

    [Token(Token = "0x6004121")]
    [Address(RVA = "0x1D4A020", Offset = "0x1D48A20", VA = "0x181D4A020")]
    public void StartEmissionBehaviour()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004121 token=0x6004121 RVA=0x1D4A020");
    }

    [Token(Token = "0x6004122")]
    [Address(RVA = "0x1D4A0B0", Offset = "0x1D48AB0", VA = "0x181D4A0B0")]
    public void InvokeEmissionEndEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004122 token=0x6004122 RVA=0x1D4A0B0");
    }

    [Token(Token = "0x6004123")]
    [Address(RVA = "0x1D4A0E0", Offset = "0x1D48AE0", VA = "0x181D4A0E0", Slot = "21")]
    public void Board(MovingPlatform platform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004123 token=0x6004123 RVA=0x1D4A0E0");
    }

    [Token(Token = "0x6004124")]
    [Address(RVA = "0x1D4A200", Offset = "0x1D48C00", VA = "0x181D4A200", Slot = "22")]
    public void GetOff(MovingPlatform platform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004124 token=0x6004124 RVA=0x1D4A200");
    }

    [Token(Token = "0x6004125")]
    [Address(RVA = "0x165B370", Offset = "0x1659D70", VA = "0x18165B370")]
    private void HandlePlatformMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004125 token=0x6004125 RVA=0x165B370");
    }

    [Token(Token = "0x6004126")]
    [Address(RVA = "0x1D4A410", Offset = "0x1D48E10", VA = "0x181D4A410", Slot = "8")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004126 token=0x6004126 RVA=0x1D4A410");
    }

    [Token(Token = "0x6004127")]
    [Address(RVA = "0x1D4A840", Offset = "0x1D49240", VA = "0x181D4A840")]
    public VolumetricGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004127 token=0x6004127 RVA=0x1D4A840");
    }
}
