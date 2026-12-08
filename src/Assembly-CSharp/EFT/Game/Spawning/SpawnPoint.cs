// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Game.Spawning;

[Serializable]
[Token(Token = "0x200323B")]
public class SpawnPoint : ISpawnPoint, IPositionPoint
{
    [Token(Token = "0x4010478")]
    [FieldOffset(Offset = "0x10")]
    public string Id;

    [Token(Token = "0x4010479")]
    [FieldOffset(Offset = "0x18")]
    public string Name;

    [Token(Token = "0x401047A")]
    [FieldOffset(Offset = "0x20")]
    public Vector3 Position;

    [Token(Token = "0x401047B")]
    [FieldOffset(Offset = "0x2C")]
    public Quaternion Rotation;

    [Token(Token = "0x401047C")]
    [FieldOffset(Offset = "0x3C")]
    public EPlayerSideMask Sides;

    [Token(Token = "0x401047D")]
    [FieldOffset(Offset = "0x40")]
    public ESpawnCategoryMask Categories;

    [Token(Token = "0x401047E")]
    [FieldOffset(Offset = "0x48")]
    public string Infiltration;

    [Token(Token = "0x401047F")]
    [FieldOffset(Offset = "0x50")]
    public BotZone BotZone;

    [Token(Token = "0x4010480")]
    [FieldOffset(Offset = "0x58")]
    public float DelayToCanSpawnSec;

    [Token(Token = "0x4010481")]
    [FieldOffset(Offset = "0x5C")]
    public int CorePointId;

    [Token(Token = "0x4010482")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private ISpawnPointCollider Collider__BackingField;

    [Token(Token = "0x4010483")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private bool SpawnBlocked__BackingField;

    [Token(Token = "0x4010484")]
    [FieldOffset(Offset = "0x6C")]
    [CompilerGenerated]
    private float NextBornTime__BackingField;

    [Token(Token = "0x4010485")]
    [FieldOffset(Offset = "0x70")]
    private int _lastNearestPlayerId;

    [Token(Token = "0x4010486")]
    [FieldOffset(Offset = "0x74")]
    private int _nearestPlayerSeries;

    [Token(Token = "0x4010487")]
    [FieldOffset(Offset = "0x78")]
    private float lockSpawnStartTime;

    [Token(Token = "0x4010488")]
    [FieldOffset(Offset = "0x7C")]
    private float lockSpawnStepTime;

    [Token(Token = "0x4010489")]
    [FieldOffset(Offset = "0x80")]
    private float lockSpawnCheckRadiusSqr;

    [Token(Token = "0x401048A")]
    [FieldOffset(Offset = "0x84")]
    private bool _runtimeConstantsInited;

    [Token(Token = "0x170030EE")]
    public string BotZoneName
    {
        [Token(Token = "0x60130EE")]
        [Address(RVA = "0x11F6460", Offset = "0x11F4E60", VA = "0x1811F6460")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130EE token=0x60130EE RVA=0x11F6460"); }
    }

    [Token(Token = "0x170030EF")]
    public ISpawnPointCollider Collider
    {
        [Token(Token = "0x60130EF")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060130EF nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Collider__BackingField;
        }
        [Token(Token = "0x60130F0")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130F0 token=0x60130F0 RVA=0x7227D0"); }
    }

    [Token(Token = "0x170030F0")]
    private string EFT_002EGame_002ESpawning_002EISpawnPoint_002EId
    {
        [Token(Token = "0x60130F1")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        get
        {
            // Reimplemented token=0x060130F1 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id;
        }
    }

    [Token(Token = "0x170030F1")]
    private string EFT_002EGame_002ESpawning_002EISpawnPoint_002EName
    {
        [Token(Token = "0x60130F2")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "5")]
        get
        {
            // Reimplemented token=0x060130F2 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Name;
        }
    }

    [Token(Token = "0x170030F2")]
    public bool SpawnBlocked
    {
        [Token(Token = "0x60130F3")]
        [Address(RVA = "0x714AA0", Offset = "0x7134A0", VA = "0x180714AA0", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060130F3 nativeRVA=0x714AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpawnBlocked__BackingField;
        }
        [Token(Token = "0x60130F4")]
        [Address(RVA = "0x10C6AA0", Offset = "0x10C54A0", VA = "0x1810C6AA0", Slot = "7")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060130F4 nativeRVA=0x10C6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SpawnBlocked__BackingField = value;
        }
    }

    [Token(Token = "0x170030F3")]
    private Vector3 EFT_002EGame_002ESpawning_002EISpawnPoint_002EPosition
    {
        [Token(Token = "0x60130F5")]
        [Address(RVA = "0xBC81E0", Offset = "0xBC6BE0", VA = "0x180BC81E0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130F5 token=0x60130F5 RVA=0xBC81E0"); }
    }

    [Token(Token = "0x170030F4")]
    private Vector3 IPositionPoint_002EPosition
    {
        [Token(Token = "0x60130F6")]
        [Address(RVA = "0xBC81E0", Offset = "0xBC6BE0", VA = "0x180BC81E0", Slot = "26")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130F6 token=0x60130F6 RVA=0xBC81E0"); }
    }

    [Token(Token = "0x170030F5")]
    private Quaternion EFT_002EGame_002ESpawning_002EISpawnPoint_002ERotation
    {
        [Token(Token = "0x60130F7")]
        [Address(RVA = "0x11F6570", Offset = "0x11F4F70", VA = "0x1811F6570", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130F7 token=0x60130F7 RVA=0x11F6570"); }
    }

    [Token(Token = "0x170030F6")]
    private EPlayerSideMask EFT_002EGame_002ESpawning_002EISpawnPoint_002ESides
    {
        [Token(Token = "0x60130F8")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80", Slot = "10")]
        get
        {
            // Reimplemented token=0x060130F8 nativeRVA=0x871A80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Sides;
        }
    }

    [Token(Token = "0x170030F7")]
    private ESpawnCategoryMask EFT_002EGame_002ESpawning_002EISpawnPoint_002ECategories
    {
        [Token(Token = "0x60130F9")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00", Slot = "11")]
        get
        {
            // Reimplemented token=0x060130F9 nativeRVA=0x759E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Categories;
        }
    }

    [Token(Token = "0x170030F8")]
    private string EFT_002EGame_002ESpawning_002EISpawnPoint_002EInfiltration
    {
        [Token(Token = "0x60130FA")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "12")]
        get
        {
            // Reimplemented token=0x060130FA nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Infiltration;
        }
    }

    [Token(Token = "0x170030F9")]
    private string EFT_002EGame_002ESpawning_002EISpawnPoint_002EBotZoneName
    {
        [Token(Token = "0x60130FB")]
        [Address(RVA = "0x11F6580", Offset = "0x11F4F80", VA = "0x1811F6580", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130FB token=0x60130FB RVA=0x11F6580"); }
    }

    [Token(Token = "0x170030FA")]
    private bool EFT_002EGame_002ESpawning_002EISpawnPoint_002EIsSnipeZone
    {
        [Token(Token = "0x60130FC")]
        [Address(RVA = "0x11F6670", Offset = "0x11F5070", VA = "0x1811F6670", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130FC token=0x60130FC RVA=0x11F6670"); }
    }

    [Token(Token = "0x170030FB")]
    private float EFT_002EGame_002ESpawning_002EISpawnPoint_002EDelayToCanSpawnSec
    {
        [Token(Token = "0x60130FD")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40", Slot = "15")]
        get
        {
            // Reimplemented token=0x060130FD nativeRVA=0x927B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DelayToCanSpawnSec;
        }
    }

    [Token(Token = "0x170030FC")]
    public float NextBornTime
    {
        [Token(Token = "0x60130FE")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060130FE nativeRVA=0xBE6AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NextBornTime__BackingField;
        }
        [Token(Token = "0x60130FF")]
        [Address(RVA = "0xFBB800", Offset = "0xFBA200", VA = "0x180FBB800", Slot = "17")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060130FF nativeRVA=0xFBB800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.NextBornTime__BackingField = value;
        }
    }

    [Token(Token = "0x170030FD")]
    private int EFT_002EGame_002ESpawning_002EISpawnPoint_002ECorePointId
    {
        [Token(Token = "0x6013100")]
        [Address(RVA = "0x702D00", Offset = "0x701700", VA = "0x180702D00", Slot = "18")]
        get
        {
            // Reimplemented token=0x06013100 nativeRVA=0x702D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CorePointId;
        }
        [Token(Token = "0x6013101")]
        [Address(RVA = "0x702D10", Offset = "0x701710", VA = "0x180702D10", Slot = "19")]
        set
        {
            // Reimplemented token=0x06013101 nativeRVA=0x702D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CorePointId = value;
        }
    }

    [Token(Token = "0x6013102")]
    [Address(RVA = "0x11F6760", Offset = "0x11F5160", VA = "0x1811F6760", Slot = "21")]
    public float CalcMultiSpawnDelay(float additionalDelay, BotCreationData creationData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013102 token=0x6013102 RVA=0x11F6760");
    }

    [Token(Token = "0x6013103")]
    [Address(RVA = "0x11F6C00", Offset = "0x11F5600", VA = "0x1811F6C00")]
    private void TryInitRuntimeConstants()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013103 token=0x6013103 RVA=0x11F6C00");
    }

    [Token(Token = "0x6013104")]
    [Address(RVA = "0x11F6D50", Offset = "0x11F5750", VA = "0x1811F6D50", Slot = "22")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013104 token=0x6013104 RVA=0x11F6D50");
    }

    [Token(Token = "0x6013105")]
    [Address(RVA = "0x11F6E80", Offset = "0x11F5880", VA = "0x1811F6E80", Slot = "23")]
    public bool IsNotCollidedArtillery(ArtilleryShellingControllerServer artilleryShelling)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013105 token=0x6013105 RVA=0x11F6E80");
    }

    [Token(Token = "0x6013106")]
    [Address(RVA = "0x11F6EE0", Offset = "0x11F58E0", VA = "0x1811F6EE0", Slot = "24")]
    public bool IsInPlayersIndividualLimits(BotCreationData creationData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013106 token=0x6013106 RVA=0x11F6EE0");
    }

    [Token(Token = "0x6013107")]
    [Address(RVA = "0x11F75B0", Offset = "0x11F5FB0", VA = "0x1811F75B0")]
    private Player GetNearestPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013107 token=0x6013107 RVA=0x11F75B0");
    }

    [Token(Token = "0x6013108")]
    [Address(RVA = "0x11F7990", Offset = "0x11F6390", VA = "0x1811F7990", Slot = "25")]
    public void IncreaseUsedPlayerSpawnsForNearestPlayer(BotCreationData creationData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013108 token=0x6013108 RVA=0x11F7990");
    }

    [Token(Token = "0x6013109")]
    [Address(RVA = "0x11F7B00", Offset = "0x11F6500", VA = "0x1811F7B00")]
    public SpawnPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013109 token=0x6013109 RVA=0x11F7B00");
    }
}
