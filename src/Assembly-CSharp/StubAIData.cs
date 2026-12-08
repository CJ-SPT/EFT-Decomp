// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.EnvironmentEffect;
using EFT.Interactive;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005EC")]
public class StubAIData : IAIData
{
    [Token(Token = "0x4002048")]
    [FieldOffset(Offset = "0x10")]
    private StubAIDataRoomLogic _roomLogicLogic;

    [Token(Token = "0x4002049")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly PlayerHostilityData PlayerHostilityData__BackingField;

    [Token(Token = "0x400204A")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly BotHostilityData BotHostilityData__BackingField;

    [Token(Token = "0x400204B")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly AIVisitedThrowGrenadePlace VisitedThrowGrenadePlace__BackingField;

    [Token(Token = "0x400204C")]
    [FieldOffset(Offset = "0x30")]
    private HashSet<AIPlaceInfo> _currentZones;

    [Token(Token = "0x400204D")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly bool UseZombieSimpleAnimator__BackingField;

    [Token(Token = "0x400204E")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private BotOwner BotOwner__BackingField;

    [Token(Token = "0x400204F")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private readonly bool IsDrunk__BackingField;

    [Token(Token = "0x4002050")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly DateTime DrinkTimestamp__BackingField;

    [Token(Token = "0x4002051")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action<AIData> m_OnBecomeScavAttacker;

    [Token(Token = "0x4002052")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action<AIData> m_OnBecomeDrunk;

    [Token(Token = "0x4002053")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private Action<AIPlaceInfo> m_OnComeToPlace;

    [Token(Token = "0x4002054")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private Action<AIPlaceInfo> m_OnLeavePlace;

    [Token(Token = "0x17000743")]
    public PlayerHostilityData PlayerHostilityData
    {
        [Token(Token = "0x6002CC2")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002CC2 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerHostilityData__BackingField;
        }
    }

    [Token(Token = "0x17000744")]
    public BotHostilityData BotHostilityData
    {
        [Token(Token = "0x6002CC3")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002CC3 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotHostilityData__BackingField;
        }
    }

    [Token(Token = "0x17000745")]
    public AIVisitedThrowGrenadePlace VisitedThrowGrenadePlace
    {
        [Token(Token = "0x6002CC4")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002CC4 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VisitedThrowGrenadePlace__BackingField;
        }
    }

    [Token(Token = "0x17000746")]
    public IAIDataRoomLogic roomLogicLogic
    {
        [Token(Token = "0x6002CC5")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CC5 token=0x6002CC5 RVA=0x747140"); }
    }

    [Token(Token = "0x17000747")]
    public HashSet<AIPlaceInfo> CurrentZones
    {
        [Token(Token = "0x6002CC6")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "8")]
        get
        {
            // Reimplemented token=0x06002CC6 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentZones;
        }
    }

    [Token(Token = "0x17000748")]
    public bool IsAI
    {
        [Token(Token = "0x6002CC7")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "9")]
        get
        {
            // Reimplemented token=0x06002CC7 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17000749")]
    public bool UseZombieSimpleAnimator
    {
        [Token(Token = "0x6002CC8")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002CC8 nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UseZombieSimpleAnimator__BackingField;
        }
    }

    [Token(Token = "0x1700074A")]
    public BotOwner BotOwner
    {
        [Token(Token = "0x6002CC9")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002CC9 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotOwner__BackingField;
        }
        [Token(Token = "0x6002CCA")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0", Slot = "12")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CCA token=0x6002CCA RVA=0x7397B0"); }
    }

    [Token(Token = "0x1700074B")]
    public AIDataRequestController AskRequests
    {
        [Token(Token = "0x6002CCB")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
        get
        {
            // Reimplemented token=0x06002CCB nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x1700074C")]
    public int EnvironmentId
    {
        [Token(Token = "0x6002CCC")]
        [Address(RVA = "0xC3AF50", Offset = "0xC39950", VA = "0x180C3AF50", Slot = "14")]
        get
        {
            // Reimplemented token=0x06002CCC nativeRVA=0xC3AF50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return -1;
        }
    }

    [Token(Token = "0x1700074D")]
    public AIPlaceInfo PlaceInfo
    {
        [Token(Token = "0x6002CCD")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "15")]
        get
        {
            // Reimplemented token=0x06002CCD nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x1700074E")]
    public bool HaveHelmet
    {
        [Token(Token = "0x6002CCE")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "16")]
        get
        {
            // Reimplemented token=0x06002CCE nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700074F")]
    public bool IsAxe
    {
        [Token(Token = "0x6002CCF")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "17")]
        get
        {
            // Reimplemented token=0x06002CCF nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17000750")]
    public bool ShallPursuit
    {
        [Token(Token = "0x6002CD0")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "18")]
        get
        {
            // Reimplemented token=0x06002CD0 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17000751")]
    public bool IsInTree
    {
        [Token(Token = "0x6002CD1")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "19")]
        get
        {
            // Reimplemented token=0x06002CD1 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17000752")]
    public float FoliageIntersectionPercent
    {
        [Token(Token = "0x6002CD2")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CD2 token=0x6002CD2 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17000753")]
    public Transform CurrentFoliageRoot
    {
        [Token(Token = "0x6002CD3")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "21")]
        get
        {
            // Reimplemented token=0x06002CD3 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x17000754")]
    public Collider CurrentFoliageTrigger
    {
        [Token(Token = "0x6002CD4")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "22")]
        get
        {
            // Reimplemented token=0x06002CD4 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x17000755")]
    public float LastShotTime
    {
        [Token(Token = "0x6002CD5")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CD5 token=0x6002CD5 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17000756")]
    public float PowerOfEquipment
    {
        [Token(Token = "0x6002CD6")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CD6 token=0x6002CD6 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17000757")]
    public bool IsScavAttacker
    {
        [Token(Token = "0x6002CD7")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "25")]
        get
        {
            // Reimplemented token=0x06002CD7 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17000758")]
    public bool IAmBoss
    {
        [Token(Token = "0x6002CD8")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "26")]
        get
        {
            // Reimplemented token=0x06002CD8 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17000759")]
    public bool IsNoOffsetShooting
    {
        [Token(Token = "0x6002CD9")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "27")]
        get
        {
            // Reimplemented token=0x06002CD9 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700075A")]
    public bool PlayerLoyaltyIsAggressor
    {
        [Token(Token = "0x6002CDA")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "28")]
        get
        {
            // Reimplemented token=0x06002CDA nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700075B")]
    public bool PlayerLoyaltyBossNoAttack
    {
        [Token(Token = "0x6002CDB")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "29")]
        get
        {
            // Reimplemented token=0x06002CDB nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700075C")]
    public bool PlayerLoyaltyCanBeFreeKilled
    {
        [Token(Token = "0x6002CDC")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "30")]
        get
        {
            // Reimplemented token=0x06002CDC nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700075D")]
    public string PlayerProfileNickname
    {
        [Token(Token = "0x6002CDD")]
        [Address(RVA = "0x1B7BD00", Offset = "0x1B7A700", VA = "0x181B7BD00", Slot = "31")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CDD token=0x6002CDD RVA=0x1B7BD00"); }
    }

    [Token(Token = "0x1700075E")]
    public Player Player
    {
        [Token(Token = "0x6002CDE")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "32")]
        get
        {
            // Reimplemented token=0x06002CDE nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x1700075F")]
    public float FlarePower
    {
        [Token(Token = "0x6002CDF")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "33")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CDF token=0x6002CDF RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17000760")]
    public bool IsInside
    {
        [Token(Token = "0x6002CE0")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "34")]
        get
        {
            // Reimplemented token=0x06002CE0 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17000761")]
    public bool UsingLight
    {
        [Token(Token = "0x6002CE1")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "35")]
        get
        {
            // Reimplemented token=0x06002CE1 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17000762")]
    public bool GetFlare
    {
        [Token(Token = "0x6002CE2")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "36")]
        get
        {
            // Reimplemented token=0x06002CE2 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17000763")]
    public float PoseVisibilityCoef
    {
        [Token(Token = "0x6002CE3")]
        [Address(RVA = "0x6C37D0", Offset = "0x6C21D0", VA = "0x1806C37D0", Slot = "37")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CE3 token=0x6002CE3 RVA=0x6C37D0"); }
    }

    [Token(Token = "0x17000764")]
    public AIBossPlayer AIBossPlayer
    {
        [Token(Token = "0x6002CE4")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "38")]
        get
        {
            // Reimplemented token=0x06002CE4 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x17000765")]
    public float LastResetPlaceInfo
    {
        [Token(Token = "0x6002CE5")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "39")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CE5 token=0x6002CE5 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17000766")]
    public bool IsDrunk
    {
        [Token(Token = "0x6002CE6")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0", Slot = "40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002CE6 nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsDrunk__BackingField;
        }
    }

    [Token(Token = "0x17000767")]
    public DateTime DrinkTimestamp
    {
        [Token(Token = "0x6002CE7")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "41")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CE7 token=0x6002CE7 RVA=0x7226E0"); }
    }

    [Token(Token = "0x17000768")]
    public bool IsMute
    {
        [Token(Token = "0x6002CE8")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "42")]
        get
        {
            // Reimplemented token=0x06002CE8 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x14000060")]
    public event Action<AIData> OnBecomeScavAttacker
    {
        [Token(Token = "0x6002CE9")]
        [Address(RVA = "0x1B7BD40", Offset = "0x1B7A740", VA = "0x181B7BD40", Slot = "49")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CE9 token=0x6002CE9 RVA=0x1B7BD40"); }
        [Token(Token = "0x6002CEA")]
        [Address(RVA = "0x1B7BE50", Offset = "0x1B7A850", VA = "0x181B7BE50", Slot = "50")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CEA token=0x6002CEA RVA=0x1B7BE50"); }
    }

    [Token(Token = "0x14000061")]
    public event Action<AIData> OnBecomeDrunk
    {
        [Token(Token = "0x6002CEB")]
        [Address(RVA = "0x1B7BF60", Offset = "0x1B7A960", VA = "0x181B7BF60")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CEB token=0x6002CEB RVA=0x1B7BF60"); }
        [Token(Token = "0x6002CEC")]
        [Address(RVA = "0x1B7C070", Offset = "0x1B7AA70", VA = "0x181B7C070")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CEC token=0x6002CEC RVA=0x1B7C070"); }
    }

    [Token(Token = "0x14000062")]
    public event Action<AIPlaceInfo> OnComeToPlace
    {
        [Token(Token = "0x6002CED")]
        [Address(RVA = "0x1B7C180", Offset = "0x1B7AB80", VA = "0x181B7C180", Slot = "57")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CED token=0x6002CED RVA=0x1B7C180"); }
        [Token(Token = "0x6002CEE")]
        [Address(RVA = "0x1B7C290", Offset = "0x1B7AC90", VA = "0x181B7C290", Slot = "58")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CEE token=0x6002CEE RVA=0x1B7C290"); }
    }

    [Token(Token = "0x14000063")]
    public event Action<AIPlaceInfo> OnLeavePlace
    {
        [Token(Token = "0x6002CEF")]
        [Address(RVA = "0x1B7C3A0", Offset = "0x1B7ADA0", VA = "0x181B7C3A0", Slot = "59")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CEF token=0x6002CEF RVA=0x1B7C3A0"); }
        [Token(Token = "0x6002CF0")]
        [Address(RVA = "0x1B7C4B0", Offset = "0x1B7AEB0", VA = "0x181B7C4B0", Slot = "60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CF0 token=0x6002CF0 RVA=0x1B7C4B0"); }
    }

    [Token(Token = "0x6002CF1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "43")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CF1 token=0x6002CF1 RVA=0x6C2000");
    }

    [Token(Token = "0x6002CF2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "44")]
    public void KillEnemy(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CF2 token=0x6002CF2 RVA=0x6C2000");
    }

    [Token(Token = "0x6002CF3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "45")]
    public void TryPlayShootSound(Player getPlayer, Vector3 position, AISoundType spredPower)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CF3 token=0x6002CF3 RVA=0x6C2000");
    }

    [Token(Token = "0x6002CF4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "46")]
    public void SetStationaryWeapon(Weapon stationaryWeaponItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CF4 token=0x6002CF4 RVA=0x6C2000");
    }

    [Token(Token = "0x6002CF5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "47")]
    public void TacticalModeChange(bool p0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CF5 token=0x6002CF5 RVA=0x6C2000");
    }

    [Token(Token = "0x6002CF6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "48")]
    public void SetEnvironment(IndoorTrigger trigger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CF6 token=0x6002CF6 RVA=0x6C2000");
    }

    [Token(Token = "0x6002CF7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "64")]
    public void StayInTree(TreeInteractive treeInteractive, Collider enteredCollider, Collider triggerCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CF7 token=0x6002CF7 RVA=0x6C2000");
    }

    [Token(Token = "0x6002CF8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "65")]
    public void ExitTree(TreeInteractive treeInteractive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CF8 token=0x6002CF8 RVA=0x6C2000");
    }

    [Token(Token = "0x6002CF9")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "51")]
    public bool IsBossOrFollowerRequireRevenge()
    {
        // Reimplemented token=0x06002CF9 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6002CFA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "52")]
    public void LeavePlace(AIPlaceInfo aiPlaceInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CFA token=0x6002CFA RVA=0x6C2000");
    }

    [Token(Token = "0x6002CFB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "53")]
    public void AddPlaceInfo(AIPlaceInfo aiPlaceInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CFB token=0x6002CFB RVA=0x6C2000");
    }

    [Token(Token = "0x6002CFC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "54")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CFC token=0x6002CFC RVA=0x6C2000");
    }

    [Token(Token = "0x6002CFD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "55")]
    public void BecomeDrunk()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CFD token=0x6002CFD RVA=0x6C2000");
    }

    [Token(Token = "0x6002CFE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "56")]
    public void SetAttackByLoyalityScav()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CFE token=0x6002CFE RVA=0x6C2000");
    }

    [Token(Token = "0x6002CFF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "61")]
    public void DrawGizmosSelectedVoxel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CFF token=0x6002CFF RVA=0x6C2000");
    }

    [Token(Token = "0x6002D00")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "62")]
    public void CalcPower()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D00 token=0x6002D00 RVA=0x6C2000");
    }

    [Token(Token = "0x6002D01")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "63")]
    public void EnterTree(TreeInteractive treeInteractive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D01 token=0x6002D01 RVA=0x6C2000");
    }

    [Token(Token = "0x6002D02")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "66")]
    public void SetPosToVoxel(Vector3 ownerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D02 token=0x6002D02 RVA=0x6C2000");
    }

    [Token(Token = "0x6002D03")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "67")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D03 token=0x6002D03 RVA=0x6C2000");
    }

    [Token(Token = "0x6002D04")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "68")]
    public void DrawGizmosFoliageIntersection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D04 token=0x6002D04 RVA=0x6C2000");
    }

    [Token(Token = "0x6002D05")]
    [Address(RVA = "0x1B7C5C0", Offset = "0x1B7AFC0", VA = "0x181B7C5C0")]
    public StubAIData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D05 token=0x6002D05 RVA=0x1B7C5C0");
    }
}
