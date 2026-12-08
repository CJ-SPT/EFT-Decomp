// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT;
using EFT.HealthSystem;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000235")]
public struct DebugBotStruct
{
    [Token(Token = "0x2000236")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass242_0
    {
        [Token(Token = "0x4000B87")]
        [FieldOffset(Offset = "0x10")]
        public DebugBotStruct cache;

        [Token(Token = "0x4000B88")]
        [FieldOffset(Offset = "0x278")]
        public IObserverToPlayerBridge player;

        [Token(Token = "0x6000C9E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass242_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C9E token=0x6000C9E RVA=0x6C2000");
        }

        [Token(Token = "0x6000C9F")]
        [Address(RVA = "0x1FF3720", Offset = "0x1FF2120", VA = "0x181FF3720")]
        internal void _003CInitProfile_003Eg__OnIPlayerDeadOrUnspawn_007C0(IPlayer obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C9F token=0x6000C9F RVA=0x1FF3720");
        }
    }

    [Token(Token = "0x4000B75")]
    public const int MAX_HEALTH = 16000;

    [Token(Token = "0x4000B76")]
    public const int MAX_WAY_POINTS = 8;

    [Token(Token = "0x4000B77")]
    [FieldOffset(Offset = "0x0")]
    public DebugBotDataStructInner BotData;

    [Token(Token = "0x4000B78")]
    [FieldOffset(Offset = "0x168")]
    public DebugAIDataStruct AIData;

    [Token(Token = "0x4000B79")]
    [FieldOffset(Offset = "0x1B0")]
    public DebugHeathsDataStructInner HeathsData;

    [Token(Token = "0x4000B7A")]
    [FieldOffset(Offset = "0x208")]
    public DebugBotCoverStruct CoverStruct;

    [Token(Token = "0x4000B7B")]
    [FieldOffset(Offset = "0x230")]
    public DebugBotVisionStruct VisionData;

    [Token(Token = "0x4000B7C")]
    [FieldOffset(Offset = "0x240")]
    public float Dist;

    [Token(Token = "0x4000B7D")]
    [FieldOffset(Offset = "0x248")]
    public IObserverToPlayerBridge PlayerOwner;

    [Token(Token = "0x4000B7E")]
    [FieldOffset(Offset = "0x250")]
    [CompilerGenerated]
    private string FakeProfileID__BackingField;

    [Token(Token = "0x4000B7F")]
    [FieldOffset(Offset = "0x258")]
    public int PlayerRaidId;

    [Token(Token = "0x4000B80")]
    [FieldOffset(Offset = "0x25C")]
    [CompilerGenerated]
    private bool IsLeavedOrDead__BackingField;

    [Token(Token = "0x4000B81")]
    [FieldOffset(Offset = "0x25D")]
    public bool CanLookThoughtGrass;

    [Token(Token = "0x4000B82")]
    [FieldOffset(Offset = "0x25E")]
    public bool InBuildingTarget;

    [Token(Token = "0x4000B83")]
    [FieldOffset(Offset = "0x25F")]
    public bool InBuildingMe;

    [Token(Token = "0x4000B84")]
    [FieldOffset(Offset = "0x260")]
    public bool CanShoot;

    [Token(Token = "0x4000B85")]
    [FieldOffset(Offset = "0x0")]
    private static bool _clientDebugBotPanelSessionErrorLogged;

    [Token(Token = "0x4000B86")]
    [FieldOffset(Offset = "0x4")]
    [CompilerGenerated]
    private static int BrokenPacketErrorsCount__BackingField;

    [Token(Token = "0x170002D9")]
    public bool InitedBotData
    {
        [Token(Token = "0x6000C18")]
        [Address(RVA = "0xC80F80", Offset = "0xC7F980", VA = "0x180C80F80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C18 token=0x6000C18 RVA=0xC80F80"); }
    }

    [Token(Token = "0x170002DA")]
    public string Name
    {
        [Token(Token = "0x6000C19")]
        [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C19 token=0x6000C19 RVA=0x911A20"); }
    }

    [Token(Token = "0x170002DB")]
    public EBotState Status
    {
        [Token(Token = "0x6000C1A")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C1A token=0x6000C1A RVA=0x804E20"); }
    }

    [Token(Token = "0x170002DC")]
    public int MainTactic
    {
        [Token(Token = "0x6000C1B")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C1B token=0x6000C1B RVA=0x871A20"); }
    }

    [Token(Token = "0x170002DD")]
    public string StrategyName
    {
        [Token(Token = "0x6000C1C")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C1C token=0x6000C1C RVA=0x765DD0"); }
    }

    [Token(Token = "0x170002DE")]
    public int Ammo
    {
        [Token(Token = "0x6000C1D")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C1D token=0x6000C1D RVA=0x8093C0"); }
    }

    [Token(Token = "0x170002DF")]
    public string LookDirType
    {
        [Token(Token = "0x6000C1E")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C1E token=0x6000C1E RVA=0x7246A0"); }
    }

    [Token(Token = "0x170002E0")]
    public string Target
    {
        [Token(Token = "0x6000C1F")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C1F token=0x6000C1F RVA=0x78C440"); }
    }

    [Token(Token = "0x170002E1")]
    public float VisibleDist
    {
        [Token(Token = "0x6000C20")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C20 token=0x6000C20 RVA=0x715F00"); }
    }

    [Token(Token = "0x170002E2")]
    public float GreenDist
    {
        [Token(Token = "0x6000C21")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C21 token=0x6000C21 RVA=0x715F20"); }
    }

    [Token(Token = "0x170002E3")]
    public int HourServer
    {
        [Token(Token = "0x6000C22")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C22 token=0x6000C22 RVA=0x759E00"); }
    }

    [Token(Token = "0x170002E4")]
    public bool InCover
    {
        [Token(Token = "0x6000C23")]
        [Address(RVA = "0x8A8D90", Offset = "0x8A7790", VA = "0x1808A8D90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C23 token=0x6000C23 RVA=0x8A8D90"); }
    }

    [Token(Token = "0x170002E5")]
    public byte GreenType
    {
        [Token(Token = "0x6000C24")]
        [Address(RVA = "0x8A8DB0", Offset = "0x8A77B0", VA = "0x1808A8DB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C24 token=0x6000C24 RVA=0x8A8DB0"); }
    }

    [Token(Token = "0x170002E6")]
    public int CoverIndex
    {
        [Token(Token = "0x6000C25")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C25 token=0x6000C25 RVA=0xBE6A50"); }
    }

    [Token(Token = "0x170002E7")]
    public bool UnderFire
    {
        [Token(Token = "0x6000C26")]
        [Address(RVA = "0xBE6A60", Offset = "0xBE5460", VA = "0x180BE6A60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C26 token=0x6000C26 RVA=0xBE6A60"); }
    }

    [Token(Token = "0x170002E8")]
    public bool TriangleLoad
    {
        [Token(Token = "0x6000C27")]
        [Address(RVA = "0xD99210", Offset = "0xD97C10", VA = "0x180D99210")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C27 token=0x6000C27 RVA=0xD99210"); }
    }

    [Token(Token = "0x170002E9")]
    public bool IsInSpawnWeapon
    {
        [Token(Token = "0x6000C28")]
        [Address(RVA = "0xD99230", Offset = "0xD97C30", VA = "0x180D99230")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C28 token=0x6000C28 RVA=0xD99230"); }
    }

    [Token(Token = "0x170002EA")]
    public bool Reloading
    {
        [Token(Token = "0x6000C29")]
        [Address(RVA = "0x1FED670", Offset = "0x1FEC070", VA = "0x181FED670")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C29 token=0x6000C29 RVA=0x1FED670"); }
    }

    [Token(Token = "0x170002EB")]
    public bool HaveAxeEnemy
    {
        [Token(Token = "0x6000C2A")]
        [Address(RVA = "0x7187F0", Offset = "0x7171F0", VA = "0x1807187F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C2A token=0x6000C2A RVA=0x7187F0"); }
    }

    [Token(Token = "0x170002EC")]
    public bool IsProblem
    {
        [Token(Token = "0x6000C2B")]
        [Address(RVA = "0x8AB160", Offset = "0x8A9B60", VA = "0x1808AB160")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C2B token=0x6000C2B RVA=0x8AB160"); }
    }

    [Token(Token = "0x170002ED")]
    public int Request
    {
        [Token(Token = "0x6000C2C")]
        [Address(RVA = "0xDBE320", Offset = "0xDBCD20", VA = "0x180DBE320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C2C token=0x6000C2C RVA=0xDBE320"); }
    }

    [Token(Token = "0x170002EE")]
    public int HealthHead
    {
        [Token(Token = "0x6000C2D")]
        [Address(RVA = "0x10DD670", Offset = "0x10DC070", VA = "0x1810DD670")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C2D token=0x6000C2D RVA=0x10DD670"); }
    }

    [Token(Token = "0x170002EF")]
    public int HealthBody
    {
        [Token(Token = "0x6000C2E")]
        [Address(RVA = "0x10DD680", Offset = "0x10DC080", VA = "0x1810DD680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C2E token=0x6000C2E RVA=0x10DD680"); }
    }

    [Token(Token = "0x170002F0")]
    public int HealthStomach
    {
        [Token(Token = "0x6000C2F")]
        [Address(RVA = "0x1FED680", Offset = "0x1FEC080", VA = "0x181FED680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C2F token=0x6000C2F RVA=0x1FED680"); }
    }

    [Token(Token = "0x170002F1")]
    public int HealthLeftArm
    {
        [Token(Token = "0x6000C30")]
        [Address(RVA = "0x1FED690", Offset = "0x1FEC090", VA = "0x181FED690")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C30 token=0x6000C30 RVA=0x1FED690"); }
    }

    [Token(Token = "0x170002F2")]
    public int HealthRightArm
    {
        [Token(Token = "0x6000C31")]
        [Address(RVA = "0x1FED6A0", Offset = "0x1FEC0A0", VA = "0x181FED6A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C31 token=0x6000C31 RVA=0x1FED6A0"); }
    }

    [Token(Token = "0x170002F3")]
    public int HealthLeftLeg
    {
        [Token(Token = "0x6000C32")]
        [Address(RVA = "0x109BF70", Offset = "0x109A970", VA = "0x18109BF70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C32 token=0x6000C32 RVA=0x109BF70"); }
    }

    [Token(Token = "0x170002F4")]
    public int HealthRightLeg
    {
        [Token(Token = "0x6000C33")]
        [Address(RVA = "0x1FED6B0", Offset = "0x1FEC0B0", VA = "0x181FED6B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C33 token=0x6000C33 RVA=0x1FED6B0"); }
    }

    [Token(Token = "0x170002F5")]
    public int MaxHealthHead
    {
        [Token(Token = "0x6000C34")]
        [Address(RVA = "0x1FED6C0", Offset = "0x1FEC0C0", VA = "0x181FED6C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C34 token=0x6000C34 RVA=0x1FED6C0"); }
    }

    [Token(Token = "0x170002F6")]
    public int MaxHealthBody
    {
        [Token(Token = "0x6000C35")]
        [Address(RVA = "0x10C0860", Offset = "0x10BF260", VA = "0x1810C0860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C35 token=0x6000C35 RVA=0x10C0860"); }
    }

    [Token(Token = "0x170002F7")]
    public int MaxHealthStomach
    {
        [Token(Token = "0x6000C36")]
        [Address(RVA = "0x1FED6D0", Offset = "0x1FEC0D0", VA = "0x181FED6D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C36 token=0x6000C36 RVA=0x1FED6D0"); }
    }

    [Token(Token = "0x170002F8")]
    public int MaxHealthLeftArm
    {
        [Token(Token = "0x6000C37")]
        [Address(RVA = "0x1FED6E0", Offset = "0x1FEC0E0", VA = "0x181FED6E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C37 token=0x6000C37 RVA=0x1FED6E0"); }
    }

    [Token(Token = "0x170002F9")]
    public int MaxHealthRightArm
    {
        [Token(Token = "0x6000C38")]
        [Address(RVA = "0x15C5FE0", Offset = "0x15C49E0", VA = "0x1815C5FE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C38 token=0x6000C38 RVA=0x15C5FE0"); }
    }

    [Token(Token = "0x170002FA")]
    public int MaxHealthLeftLeg
    {
        [Token(Token = "0x6000C39")]
        [Address(RVA = "0x15C60E0", Offset = "0x15C4AE0", VA = "0x1815C60E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C39 token=0x6000C39 RVA=0x15C60E0"); }
    }

    [Token(Token = "0x170002FB")]
    public int MaxHealthRightLeg
    {
        [Token(Token = "0x6000C3A")]
        [Address(RVA = "0x1FED6F0", Offset = "0x1FEC0F0", VA = "0x181FED6F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C3A token=0x6000C3A RVA=0x1FED6F0"); }
    }

    [Token(Token = "0x170002FC")]
    public bool HealthHeadBL
    {
        [Token(Token = "0x6000C3B")]
        [Address(RVA = "0x1FED700", Offset = "0x1FEC100", VA = "0x181FED700")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C3B token=0x6000C3B RVA=0x1FED700"); }
    }

    [Token(Token = "0x170002FD")]
    public bool HealthBodyBL
    {
        [Token(Token = "0x6000C3C")]
        [Address(RVA = "0x1FED710", Offset = "0x1FEC110", VA = "0x181FED710")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C3C token=0x6000C3C RVA=0x1FED710"); }
    }

    [Token(Token = "0x170002FE")]
    public bool HealthStomachBL
    {
        [Token(Token = "0x6000C3D")]
        [Address(RVA = "0x1FED720", Offset = "0x1FEC120", VA = "0x181FED720")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C3D token=0x6000C3D RVA=0x1FED720"); }
    }

    [Token(Token = "0x170002FF")]
    public bool HealthLeftArmBL
    {
        [Token(Token = "0x6000C3E")]
        [Address(RVA = "0x1FED730", Offset = "0x1FEC130", VA = "0x181FED730")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C3E token=0x6000C3E RVA=0x1FED730"); }
    }

    [Token(Token = "0x17000300")]
    public bool HealthRightArmBL
    {
        [Token(Token = "0x6000C3F")]
        [Address(RVA = "0xB80B60", Offset = "0xB7F560", VA = "0x180B80B60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C3F token=0x6000C3F RVA=0xB80B60"); }
    }

    [Token(Token = "0x17000301")]
    public bool HealthLeftLegBL
    {
        [Token(Token = "0x6000C40")]
        [Address(RVA = "0x1FED740", Offset = "0x1FEC140", VA = "0x181FED740")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C40 token=0x6000C40 RVA=0x1FED740"); }
    }

    [Token(Token = "0x17000302")]
    public bool HealthRightLegBL
    {
        [Token(Token = "0x6000C41")]
        [Address(RVA = "0x1FED750", Offset = "0x1FEC150", VA = "0x181FED750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C41 token=0x6000C41 RVA=0x1FED750"); }
    }

    [Token(Token = "0x17000303")]
    public bool HealthRightLegBroken
    {
        [Token(Token = "0x6000C42")]
        [Address(RVA = "0x1FED760", Offset = "0x1FEC160", VA = "0x181FED760")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C42 token=0x6000C42 RVA=0x1FED760"); }
    }

    [Token(Token = "0x17000304")]
    public bool HealthHeadBroken
    {
        [Token(Token = "0x6000C43")]
        [Address(RVA = "0x1FED770", Offset = "0x1FEC170", VA = "0x181FED770")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C43 token=0x6000C43 RVA=0x1FED770"); }
    }

    [Token(Token = "0x17000305")]
    public bool HealthBodyBroken
    {
        [Token(Token = "0x6000C44")]
        [Address(RVA = "0x1F49CE0", Offset = "0x1F486E0", VA = "0x181F49CE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C44 token=0x6000C44 RVA=0x1F49CE0"); }
    }

    [Token(Token = "0x17000306")]
    public bool HealthStomachBroken
    {
        [Token(Token = "0x6000C45")]
        [Address(RVA = "0x1F49C80", Offset = "0x1F48680", VA = "0x181F49C80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C45 token=0x6000C45 RVA=0x1F49C80"); }
    }

    [Token(Token = "0x17000307")]
    public bool HealthLeftArmBroken
    {
        [Token(Token = "0x6000C46")]
        [Address(RVA = "0x1FED780", Offset = "0x1FEC180", VA = "0x181FED780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C46 token=0x6000C46 RVA=0x1FED780"); }
    }

    [Token(Token = "0x17000308")]
    public bool HealthRightArmBroken
    {
        [Token(Token = "0x6000C47")]
        [Address(RVA = "0x1FED790", Offset = "0x1FEC190", VA = "0x181FED790")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C47 token=0x6000C47 RVA=0x1FED790"); }
    }

    [Token(Token = "0x17000309")]
    public bool HealthLeftLegBroken
    {
        [Token(Token = "0x6000C48")]
        [Address(RVA = "0x1FED7A0", Offset = "0x1FEC1A0", VA = "0x181FED7A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C48 token=0x6000C48 RVA=0x1FED7A0"); }
    }

    [Token(Token = "0x1700030A")]
    public bool Shooting
    {
        [Token(Token = "0x6000C49")]
        [Address(RVA = "0x714AA0", Offset = "0x7134A0", VA = "0x180714AA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C49 token=0x6000C49 RVA=0x714AA0"); }
    }

    [Token(Token = "0x1700030B")]
    public bool HaveGrenade
    {
        [Token(Token = "0x6000C4A")]
        [Address(RVA = "0x1FED7B0", Offset = "0x1FEC1B0", VA = "0x181FED7B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C4A token=0x6000C4A RVA=0x1FED7B0"); }
    }

    [Token(Token = "0x1700030C")]
    public bool HaveUnderbarrelLauncher
    {
        [Token(Token = "0x6000C4B")]
        [Address(RVA = "0x1975A50", Offset = "0x1974450", VA = "0x181975A50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C4B token=0x6000C4B RVA=0x1975A50"); }
    }

    [Token(Token = "0x1700030D")]
    public bool UnderbarrelLauncherActive
    {
        [Token(Token = "0x6000C4C")]
        [Address(RVA = "0x1FED7C0", Offset = "0x1FEC1C0", VA = "0x181FED7C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C4C token=0x6000C4C RVA=0x1FED7C0"); }
    }

    [Token(Token = "0x1700030E")]
    public bool UnderbarrelLauncherHasAmmoInChamber
    {
        [Token(Token = "0x6000C4D")]
        [Address(RVA = "0x1FED7D0", Offset = "0x1FEC1D0", VA = "0x181FED7D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C4D token=0x6000C4D RVA=0x1FED7D0"); }
    }

    [Token(Token = "0x1700030F")]
    public bool IsFlashed
    {
        [Token(Token = "0x6000C4E")]
        [Address(RVA = "0x1FED7E0", Offset = "0x1FEC1E0", VA = "0x181FED7E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C4E token=0x6000C4E RVA=0x1FED7E0"); }
    }

    [Token(Token = "0x17000310")]
    public bool IsParametesChanged
    {
        [Token(Token = "0x6000C4F")]
        [Address(RVA = "0x8F0EA0", Offset = "0x8EF8A0", VA = "0x1808F0EA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C4F token=0x6000C4F RVA=0x8F0EA0"); }
    }

    [Token(Token = "0x17000311")]
    public bool IsLay
    {
        [Token(Token = "0x6000C50")]
        [Address(RVA = "0x1FED7F0", Offset = "0x1FEC1F0", VA = "0x181FED7F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C50 token=0x6000C50 RVA=0x1FED7F0"); }
    }

    [Token(Token = "0x17000312")]
    public bool IsInPronePos
    {
        [Token(Token = "0x6000C51")]
        [Address(RVA = "0x8F0E80", Offset = "0x8EF880", VA = "0x1808F0E80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C51 token=0x6000C51 RVA=0x8F0E80"); }
    }

    [Token(Token = "0x17000313")]
    public float PoseLevel
    {
        [Token(Token = "0x6000C52")]
        [Address(RVA = "0xBE6AE0", Offset = "0xBE54E0", VA = "0x180BE6AE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C52 token=0x6000C52 RVA=0xBE6AE0"); }
    }

    [Token(Token = "0x17000314")]
    public bool IsGoalEnemyVisible
    {
        [Token(Token = "0x6000C53")]
        [Address(RVA = "0x8F0EC0", Offset = "0x8EF8C0", VA = "0x1808F0EC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C53 token=0x6000C53 RVA=0x8F0EC0"); }
    }

    [Token(Token = "0x17000315")]
    public float BaseVisibilityChangeSpeed
    {
        [Token(Token = "0x6000C54")]
        [Address(RVA = "0xBE6AF0", Offset = "0xBE54F0", VA = "0x180BE6AF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C54 token=0x6000C54 RVA=0xBE6AF0"); }
    }

    [Token(Token = "0x17000316")]
    public int GoalEnemyPlayerId
    {
        [Token(Token = "0x6000C55")]
        [Address(RVA = "0xFCDD40", Offset = "0xFCC740", VA = "0x180FCDD40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C55 token=0x6000C55 RVA=0xFCDD40"); }
    }

    [Token(Token = "0x17000317")]
    public float AccuratySpeed
    {
        [Token(Token = "0x6000C56")]
        [Address(RVA = "0xBE6B00", Offset = "0xBE5500", VA = "0x180BE6B00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C56 token=0x6000C56 RVA=0xBE6B00"); }
    }

    [Token(Token = "0x17000318")]
    public float ScatteringPerMeter
    {
        [Token(Token = "0x6000C57")]
        [Address(RVA = "0x8612B0", Offset = "0x85FCB0", VA = "0x1808612B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C57 token=0x6000C57 RVA=0x8612B0"); }
    }

    [Token(Token = "0x17000319")]
    public float RuntimeVisionEffectK
    {
        [Token(Token = "0x6000C58")]
        [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C58 token=0x6000C58 RVA=0x8094C0"); }
    }

    [Token(Token = "0x1700031A")]
    public float RuntimeVisionEffectKCur
    {
        [Token(Token = "0x6000C59")]
        [Address(RVA = "0xBE6B10", Offset = "0xBE5510", VA = "0x180BE6B10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C59 token=0x6000C59 RVA=0xBE6B10"); }
    }

    [Token(Token = "0x1700031B")]
    public float ScatteringPerMeterCur
    {
        [Token(Token = "0x6000C5A")]
        [Address(RVA = "0x87D750", Offset = "0x87C150", VA = "0x18087D750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C5A token=0x6000C5A RVA=0x87D750"); }
    }

    [Token(Token = "0x1700031C")]
    public bool ShallRunIfNoAmmo
    {
        [Token(Token = "0x6000C5B")]
        [Address(RVA = "0xDA8300", Offset = "0xDA6D00", VA = "0x180DA8300")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C5B token=0x6000C5B RVA=0xDA8300"); }
    }

    [Token(Token = "0x1700031D")]
    public string LayerName
    {
        [Token(Token = "0x6000C5C")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C5C token=0x6000C5C RVA=0x702D40"); }
    }

    [Token(Token = "0x1700031E")]
    public string NodeName
    {
        [Token(Token = "0x6000C5D")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C5D token=0x6000C5D RVA=0x702D20"); }
    }

    [Token(Token = "0x1700031F")]
    public int NodeRepeats
    {
        [Token(Token = "0x6000C5E")]
        [Address(RVA = "0x7298B0", Offset = "0x7282B0", VA = "0x1807298B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C5E token=0x6000C5E RVA=0x7298B0"); }
    }

    [Token(Token = "0x17000320")]
    public string PrevNodeName
    {
        [Token(Token = "0x6000C5F")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C5F token=0x6000C5F RVA=0x722BC0"); }
    }

    [Token(Token = "0x17000321")]
    public string Reason
    {
        [Token(Token = "0x6000C60")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C60 token=0x6000C60 RVA=0x722C30"); }
    }

    [Token(Token = "0x17000322")]
    public string PrevNodeExitReason
    {
        [Token(Token = "0x6000C61")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C61 token=0x6000C61 RVA=0x722CA0"); }
    }

    [Token(Token = "0x17000323")]
    public string CustomData
    {
        [Token(Token = "0x6000C62")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C62 token=0x6000C62 RVA=0x722D10"); }
    }

    [Token(Token = "0x17000324")]
    public int BotRole
    {
        [Token(Token = "0x6000C63")]
        [Address(RVA = "0x729A30", Offset = "0x728430", VA = "0x180729A30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C63 token=0x6000C63 RVA=0x729A30"); }
    }

    [Token(Token = "0x17000325")]
    public int BotDifficulty
    {
        [Token(Token = "0x6000C64")]
        [Address(RVA = "0x729A50", Offset = "0x728450", VA = "0x180729A50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C64 token=0x6000C64 RVA=0x729A50"); }
    }

    [Token(Token = "0x17000326")]
    public BotStandByType StandBy
    {
        [Token(Token = "0x6000C65")]
        [Address(RVA = "0x729A90", Offset = "0x728490", VA = "0x180729A90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C65 token=0x6000C65 RVA=0x729A90"); }
    }

    [Token(Token = "0x17000327")]
    public bool UseMeds
    {
        [Token(Token = "0x6000C66")]
        [Address(RVA = "0xA991A0", Offset = "0xA97BA0", VA = "0x180A991A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C66 token=0x6000C66 RVA=0xA991A0"); }
    }

    [Token(Token = "0x17000328")]
    public bool HaveMeds
    {
        [Token(Token = "0x6000C67")]
        [Address(RVA = "0x1FED800", Offset = "0x1FEC200", VA = "0x181FED800")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C67 token=0x6000C67 RVA=0x1FED800"); }
    }

    [Token(Token = "0x17000329")]
    public bool Damaged
    {
        [Token(Token = "0x6000C68")]
        [Address(RVA = "0xD2D8A0", Offset = "0xD2C2A0", VA = "0x180D2D8A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C68 token=0x6000C68 RVA=0xD2D8A0"); }
    }

    [Token(Token = "0x1700032A")]
    public bool HaveStimulator
    {
        [Token(Token = "0x6000C69")]
        [Address(RVA = "0x1FED810", Offset = "0x1FEC210", VA = "0x181FED810")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C69 token=0x6000C69 RVA=0x1FED810"); }
    }

    [Token(Token = "0x1700032B")]
    public bool UseStimulator
    {
        [Token(Token = "0x6000C6A")]
        [Address(RVA = "0x1CF4400", Offset = "0x1CF2E00", VA = "0x181CF4400")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C6A token=0x6000C6A RVA=0x1CF4400"); }
    }

    [Token(Token = "0x1700032C")]
    public bool IsInInteractionStrictCheck
    {
        [Token(Token = "0x6000C6B")]
        [Address(RVA = "0x1FED820", Offset = "0x1FEC220", VA = "0x181FED820")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C6B token=0x6000C6B RVA=0x1FED820"); }
    }

    [Token(Token = "0x1700032D")]
    public bool HaveSurgical
    {
        [Token(Token = "0x6000C6C")]
        [Address(RVA = "0x1FED830", Offset = "0x1FEC230", VA = "0x181FED830")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C6C token=0x6000C6C RVA=0x1FED830"); }
    }

    [Token(Token = "0x1700032E")]
    public bool UseSurgical
    {
        [Token(Token = "0x6000C6D")]
        [Address(RVA = "0x1FED840", Offset = "0x1FEC240", VA = "0x181FED840")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C6D token=0x6000C6D RVA=0x1FED840"); }
    }

    [Token(Token = "0x1700032F")]
    public bool Hands
    {
        [Token(Token = "0x6000C6E")]
        [Address(RVA = "0x1FED850", Offset = "0x1FEC250", VA = "0x181FED850")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C6E token=0x6000C6E RVA=0x1FED850"); }
    }

    [Token(Token = "0x17000330")]
    public bool StateIsSuitableForHandInput
    {
        [Token(Token = "0x6000C6F")]
        [Address(RVA = "0x1FED860", Offset = "0x1FEC260", VA = "0x181FED860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C6F token=0x6000C6F RVA=0x1FED860"); }
    }

    [Token(Token = "0x17000331")]
    public bool IsChangingWeapon
    {
        [Token(Token = "0x6000C70")]
        [Address(RVA = "0x1FED870", Offset = "0x1FEC270", VA = "0x181FED870")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C70 token=0x6000C70 RVA=0x1FED870"); }
    }

    [Token(Token = "0x17000332")]
    public bool HandsControllerCanRemove
    {
        [Token(Token = "0x6000C71")]
        [Address(RVA = "0x1FED880", Offset = "0x1FEC280", VA = "0x181FED880")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C71 token=0x6000C71 RVA=0x1FED880"); }
    }

    [Token(Token = "0x17000333")]
    public bool IsHandsNull
    {
        [Token(Token = "0x6000C72")]
        [Address(RVA = "0x14DB6A0", Offset = "0x14DA0A0", VA = "0x1814DB6A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C72 token=0x6000C72 RVA=0x14DB6A0"); }
    }

    [Token(Token = "0x17000334")]
    public int HitsOnMe
    {
        [Token(Token = "0x6000C73")]
        [Address(RVA = "0x729B30", Offset = "0x728530", VA = "0x180729B30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C73 token=0x6000C73 RVA=0x729B30"); }
    }

    [Token(Token = "0x17000335")]
    public int ShootsOnMe
    {
        [Token(Token = "0x6000C74")]
        [Address(RVA = "0x729B50", Offset = "0x728550", VA = "0x180729B50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C74 token=0x6000C74 RVA=0x729B50"); }
    }

    [Token(Token = "0x17000336")]
    public int Id
    {
        [Token(Token = "0x6000C75")]
        [Address(RVA = "0x729B70", Offset = "0x728570", VA = "0x180729B70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C75 token=0x6000C75 RVA=0x729B70"); }
    }

    [Token(Token = "0x17000337")]
    public bool PatrolPointStatus
    {
        [Token(Token = "0x6000C76")]
        [Address(RVA = "0x1FED890", Offset = "0x1FEC290", VA = "0x181FED890")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C76 token=0x6000C76 RVA=0x1FED890"); }
    }

    [Token(Token = "0x17000338")]
    public bool PatrolWayStatus
    {
        [Token(Token = "0x6000C77")]
        [Address(RVA = "0x1FED8A0", Offset = "0x1FEC2A0", VA = "0x181FED8A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C77 token=0x6000C77 RVA=0x1FED8A0"); }
    }

    [Token(Token = "0x17000339")]
    public Vector3 TargetPoint
    {
        [Token(Token = "0x6000C78")]
        [Address(RVA = "0x1FED8B0", Offset = "0x1FEC2B0", VA = "0x181FED8B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C78 token=0x6000C78 RVA=0x1FED8B0"); }
    }

    [Token(Token = "0x1700033A")]
    public Vector3 PositionOnWay
    {
        [Token(Token = "0x6000C79")]
        [Address(RVA = "0x140A5E0", Offset = "0x1408FE0", VA = "0x18140A5E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C79 token=0x6000C79 RVA=0x140A5E0"); }
    }

    [Token(Token = "0x1700033B")]
    public int WayPointsCount
    {
        [Token(Token = "0x6000C7A")]
        [Address(RVA = "0x1FED8D0", Offset = "0x1FEC2D0", VA = "0x181FED8D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C7A token=0x6000C7A RVA=0x1FED8D0"); }
    }

    [Token(Token = "0x1700033C")]
    public Vector3[] WayPoints
    {
        [Token(Token = "0x6000C7B")]
        [Address(RVA = "0x723220", Offset = "0x721C20", VA = "0x180723220")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C7B token=0x6000C7B RVA=0x723220"); }
    }

    [Token(Token = "0x1700033D")]
    public int BotMoverCurrentState
    {
        [Token(Token = "0x6000C7C")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C7C token=0x6000C7C RVA=0xCB3470"); }
    }

    [Token(Token = "0x1700033E")]
    public Vector3 DoorOpenerCurrentDoorPosition
    {
        [Token(Token = "0x6000C7D")]
        [Address(RVA = "0xEDC830", Offset = "0xEDB230", VA = "0x180EDC830")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C7D token=0x6000C7D RVA=0xEDC830"); }
    }

    [Token(Token = "0x1700033F")]
    public string CurrentHandsControllerState
    {
        [Token(Token = "0x6000C7E")]
        [Address(RVA = "0x809690", Offset = "0x808090", VA = "0x180809690")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C7E token=0x6000C7E RVA=0x809690"); }
    }

    [Token(Token = "0x17000340")]
    public string CurrentHandsItemTemplateId
    {
        [Token(Token = "0x6000C7F")]
        [Address(RVA = "0x809700", Offset = "0x808100", VA = "0x180809700")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C7F token=0x6000C7F RVA=0x809700"); }
    }

    [Token(Token = "0x17000341")]
    public string FakeProfileID
    {
        [Token(Token = "0x6000C80")]
        [Address(RVA = "0x80A310", Offset = "0x808D10", VA = "0x18080A310")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C80 token=0x6000C80 RVA=0x80A310"); }
        [Token(Token = "0x6000C81")]
        [Address(RVA = "0x80A320", Offset = "0x808D20", VA = "0x18080A320")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C81 token=0x6000C81 RVA=0x80A320"); }
    }

    [Token(Token = "0x17000342")]
    public bool AnyInited
    {
        [Token(Token = "0x6000C82")]
        [Address(RVA = "0x1FED8F0", Offset = "0x1FEC2F0", VA = "0x181FED8F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C82 token=0x6000C82 RVA=0x1FED8F0"); }
    }

    [Token(Token = "0x17000343")]
    public EPlayerState PlayerState
    {
        [Token(Token = "0x6000C83")]
        [Address(RVA = "0xE20290", Offset = "0xE1EC90", VA = "0x180E20290")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C83 token=0x6000C83 RVA=0xE20290"); }
    }

    [Token(Token = "0x17000344")]
    public bool IsLeavedOrDead
    {
        [Token(Token = "0x6000C84")]
        [Address(RVA = "0x1FED910", Offset = "0x1FEC310", VA = "0x181FED910")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C84 token=0x6000C84 RVA=0x1FED910"); }
        [Token(Token = "0x6000C85")]
        [Address(RVA = "0x1FED920", Offset = "0x1FEC320", VA = "0x181FED920")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C85 token=0x6000C85 RVA=0x1FED920"); }
    }

    [Token(Token = "0x17000345")]
    public static int BrokenPacketErrorsCount
    {
        [Token(Token = "0x6000C86")]
        [Address(RVA = "0x1FED930", Offset = "0x1FEC330", VA = "0x181FED930")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C86 token=0x6000C86 RVA=0x1FED930"); }
        [Token(Token = "0x6000C87")]
        [Address(RVA = "0x1FED970", Offset = "0x1FEC370", VA = "0x181FED970")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C87 token=0x6000C87 RVA=0x1FED970"); }
    }

    [Token(Token = "0x6000C88")]
    [Address(RVA = "0x1FED9B0", Offset = "0x1FEC3B0", VA = "0x181FED9B0")]
    public static bool TryDeserializeForDebugPanel(ref DebugBotStruct data, IBitStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C88 token=0x6000C88 RVA=0x1FED9B0");
    }

    [Token(Token = "0x6000C89")]
    [Address(RVA = "0x1FEDAF0", Offset = "0x1FEC4F0", VA = "0x181FEDAF0")]
    public static void SafeExecuteDebugPanelClientOperation(Action operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C89 token=0x6000C89 RVA=0x1FEDAF0");
    }

    [Token(Token = "0x6000C8A")]
    [Address(RVA = "0x1FEDBA0", Offset = "0x1FEC5A0", VA = "0x181FEDBA0")]
    public static void Serialize(ref DebugBotStruct data, IBitStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C8A token=0x6000C8A RVA=0x1FEDBA0");
    }

    [Token(Token = "0x6000C8B")]
    [Address(RVA = "0x1FEDC40", Offset = "0x1FEC640", VA = "0x181FEDC40")]
    private static void InitProfile(ref DebugBotStruct data, IBitStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C8B token=0x6000C8B RVA=0x1FEDC40");
    }

    [Token(Token = "0x6000C8C")]
    [Address(RVA = "0x1FEE170", Offset = "0x1FECB70", VA = "0x181FEE170")]
    private static void SerializeAIData(ref DebugBotStruct data, IBitStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C8C token=0x6000C8C RVA=0x1FEE170");
    }

    [Token(Token = "0x6000C8D")]
    [Address(RVA = "0x1FEE3A0", Offset = "0x1FECDA0", VA = "0x181FEE3A0")]
    private static void SerializeAICoverData(ref DebugBotStruct data, IBitStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C8D token=0x6000C8D RVA=0x1FEE3A0");
    }

    [Token(Token = "0x6000C8E")]
    [Address(RVA = "0x1FEE400", Offset = "0x1FECE00", VA = "0x181FEE400")]
    private static void SerializeVisionData(ref DebugBotStruct data, IBitStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C8E token=0x6000C8E RVA=0x1FEE400");
    }

    [Token(Token = "0x6000C8F")]
    [Address(RVA = "0x1FEE880", Offset = "0x1FED280", VA = "0x181FEE880")]
    private static void SerializeBotData(ref DebugBotStruct data, IBitStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C8F token=0x6000C8F RVA=0x1FEE880");
    }

    [Token(Token = "0x6000C90")]
    [Address(RVA = "0x1FEFC90", Offset = "0x1FEE690", VA = "0x181FEFC90")]
    private static void SerializeCoversLastSearch(ref DebugBotStruct data, IBitStream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C90 token=0x6000C90 RVA=0x1FEFC90");
    }

    [Token(Token = "0x6000C91")]
    [Address(RVA = "0x1FEFFE0", Offset = "0x1FEE9E0", VA = "0x181FEFFE0")]
    public DebugBotStruct(IAIData aiData, float dist, IPlayer currentPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C91 token=0x6000C91 RVA=0x1FEFFE0");
    }

    [Token(Token = "0x6000C92")]
    [Address(RVA = "0x1FF0140", Offset = "0x1FEEB40", VA = "0x181FF0140")]
    private void InitAIData(IAIData aiData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C92 token=0x6000C92 RVA=0x1FF0140");
    }

    [Token(Token = "0x6000C93")]
    [Address(RVA = "0x1FF0900", Offset = "0x1FEF300", VA = "0x181FF0900")]
    public DebugBotStruct(BotOwner owner, float dist, IPlayer currentPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C93 token=0x6000C93 RVA=0x1FF0900");
    }

    [Token(Token = "0x6000C94")]
    [Address(RVA = "0x1FF2540", Offset = "0x1FF0F40", VA = "0x181FF2540")]
    private void SetDebugCovers(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C94 token=0x6000C94 RVA=0x1FF2540");
    }

    [Token(Token = "0x6000C95")]
    [Address(RVA = "0x1FF25B0", Offset = "0x1FF0FB0", VA = "0x181FF25B0")]
    private void SetCoverStruct(IDebugCoverSearchGraph info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C95 token=0x6000C95 RVA=0x1FF25B0");
    }

    [Token(Token = "0x6000C96")]
    [Address(RVA = "0x1FF2900", Offset = "0x1FF1300", VA = "0x181FF2900")]
    private void SetHealthData(IHealthController healthController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C96 token=0x6000C96 RVA=0x1FF2900");
    }

    [Token(Token = "0x6000C97")]
    [Address(RVA = "0x1FF2E30", Offset = "0x1FF1830", VA = "0x181FF2E30")]
    private Vector3[] GetWayPoints(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C97 token=0x6000C97 RVA=0x1FF2E30");
    }

    [Token(Token = "0x6000C98")]
    [Address(RVA = "0x1FF2FA0", Offset = "0x1FF19A0", VA = "0x181FF2FA0")]
    private Vector3 GetTargetPoint(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C98 token=0x6000C98 RVA=0x1FF2FA0");
    }

    [Token(Token = "0x6000C99")]
    [Address(RVA = "0x1FF3110", Offset = "0x1FF1B10", VA = "0x181FF3110")]
    private bool HaveBloodloss(IHealthController owner, EBodyPart part)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C99 token=0x6000C99 RVA=0x1FF3110");
    }

    [Token(Token = "0x6000C9A")]
    [Address(RVA = "0x1FF3170", Offset = "0x1FF1B70", VA = "0x181FF3170")]
    private bool IsBroken(BotOwner owner, EBodyPart part)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C9A token=0x6000C9A RVA=0x1FF3170");
    }

    [Token(Token = "0x6000C9B")]
    [Address(RVA = "0x1FF31F0", Offset = "0x1FF1BF0", VA = "0x181FF31F0")]
    private void SetMemorySettings(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C9B token=0x6000C9B RVA=0x1FF31F0");
    }

    [Token(Token = "0x6000C9C")]
    [Address(RVA = "0x1FF3220", Offset = "0x1FF1C20", VA = "0x181FF3220")]
    private void SetSettings(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C9C token=0x6000C9C RVA=0x1FF3220");
    }

    [Token(Token = "0x6000C9D")]
    [Address(RVA = "0x1FF3380", Offset = "0x1FF1D80", VA = "0x181FF3380")]
    private static EDebugBotEffect GetDebugEffects(IEnumerable<IHealthEffect> activeEffects)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C9D token=0x6000C9D RVA=0x1FF3380");
    }
}
