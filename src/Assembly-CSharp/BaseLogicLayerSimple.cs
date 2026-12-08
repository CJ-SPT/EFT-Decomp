// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003A6")]
public abstract class BaseLogicLayerSimple : AICoreLayer<BotLogicDecision>
{
    [Token(Token = "0x4001368")]
    [FieldOffset(Offset = "0x28")]
    protected BotOwner _owner;

    [Token(Token = "0x4001369")]
    [FieldOffset(Offset = "0x30")]
    protected bool _nextFrameDropAction;

    [Token(Token = "0x400136A")]
    [FieldOffset(Offset = "0x38")]
    protected AICoreActionEnd FinishNodeLogic;

    [Token(Token = "0x400136B")]
    [FieldOffset(Offset = "0x48")]
    protected AICoreActionEnd ContinueNodeLogic;

    [Token(Token = "0x400136C")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private readonly int Priority__BackingField;

    [Token(Token = "0x1700054D")]
    public sealed override int Priority
    {
        [Token(Token = "0x6001863")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001863 nativeRVA=0xCB3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Priority__BackingField;
        }
    }

    [Token(Token = "0x6001861")]
    [Address(RVA = "0xF24170", Offset = "0xF22B70", VA = "0x180F24170")]
    public static BotLogicDecision HoldOrCover(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001861 token=0x6001861 RVA=0xF24170");
    }

    [Token(Token = "0x6001862")]
    [Address(RVA = "0xF241C0", Offset = "0xF22BC0", VA = "0x180F241C0")]
    public static BotLogicDecision HoldOrCoverRun(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001862 token=0x6001862 RVA=0xF241C0");
    }

    [Token(Token = "0x6001864")]
    [Address(RVA = "0xF24210", Offset = "0xF22C10", VA = "0x180F24210")]
    protected BaseLogicLayerSimple(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001864 token=0x6001864 RVA=0xF24210");
    }

    [Token(Token = "0x6001865")]
    [Address(RVA = "0xF24380", Offset = "0xF22D80", VA = "0x180F24380", Slot = "9")]
    protected override void DecisionChanged(
        AICoreActionResult<BotLogicDecision, CoreActionResultParams>? prevDecision,
        AICoreActionResult<BotLogicDecision, CoreActionResultParams> nextDecision
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001865 token=0x6001865 RVA=0xF24380");
    }

    [Token(Token = "0x6001866")]
    [Address(RVA = "0xF24420", Offset = "0xF22E20", VA = "0x180F24420", Slot = "6")]
    public override AICoreActionEnd ShallEndCurrentDecision(AICoreActionResult<BotLogicDecision, CoreActionResultParams> curDecision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001866 token=0x6001866 RVA=0xF24420");
    }

    [Token(Token = "0x6001867")]
    [Address(RVA = "0xF254E0", Offset = "0xF23EE0", VA = "0x180F254E0")]
    private AICoreActionEnd EndCullingMain()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001867 token=0x6001867 RVA=0xF254E0");
    }

    [Token(Token = "0x6001868")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40")]
    private AICoreActionEnd EndDebugToggleLauncher()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001868 token=0x6001868 RVA=0xF21D40");
    }

    [Token(Token = "0x6001869")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40")]
    private AICoreActionEnd EndTeleportlNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001869 token=0x6001869 RVA=0xF21D40");
    }

    [Token(Token = "0x600186A")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "15")]
    protected virtual AICoreActionEnd EndCulling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600186A token=0x600186A RVA=0xF21D40");
    }

    [Token(Token = "0x600186B")]
    [Address(RVA = "0xF25570", Offset = "0xF23F70", VA = "0x180F25570", Slot = "16")]
    protected virtual AICoreActionEnd EndAttackMovingWithSuppress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600186B token=0x600186B RVA=0xF25570");
    }

    [Token(Token = "0x600186C")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "17")]
    protected virtual AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600186C token=0x600186C RVA=0xF21D40");
    }

    [Token(Token = "0x600186D")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "18")]
    protected virtual AICoreActionEnd EndStandBy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600186D token=0x600186D RVA=0xF21D40");
    }

    [Token(Token = "0x600186E")]
    [Address(RVA = "0xF255A0", Offset = "0xF23FA0", VA = "0x180F255A0", Slot = "19")]
    protected virtual AICoreActionEnd EndGoToLootPointNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600186E token=0x600186E RVA=0xF255A0");
    }

    [Token(Token = "0x600186F")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "20")]
    protected virtual AICoreActionEnd EndGoToExfiltrationPointNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600186F token=0x600186F RVA=0xF21D40");
    }

    [Token(Token = "0x6001870")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "21")]
    protected virtual AICoreActionEnd EndKhorovodChristmasEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001870 token=0x6001870 RVA=0xF21D40");
    }

    [Token(Token = "0x6001871")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "22")]
    protected virtual AICoreActionEnd EndSummon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001871 token=0x6001871 RVA=0xF21D40");
    }

    [Token(Token = "0x6001872")]
    [Address(RVA = "0xF255F0", Offset = "0xF23FF0", VA = "0x180F255F0")]
    private AICoreActionEnd BaseEndSummon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001872 token=0x6001872 RVA=0xF255F0");
    }

    [Token(Token = "0x6001873")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "23")]
    protected virtual AICoreActionEnd EndDoGiftChristmasEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001873 token=0x6001873 RVA=0xF21D40");
    }

    [Token(Token = "0x6001874")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "24")]
    protected virtual AICoreActionEnd EndTurnAway()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001874 token=0x6001874 RVA=0xF21D40");
    }

    [Token(Token = "0x6001875")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "25")]
    protected virtual AICoreActionEnd EndDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001875 token=0x6001875 RVA=0xF21D40");
    }

    [Token(Token = "0x6001876")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "26")]
    protected virtual AICoreActionEnd EndRunToStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001876 token=0x6001876 RVA=0xF21D40");
    }

    [Token(Token = "0x6001877")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "27")]
    protected virtual AICoreActionEnd EndPanicSitting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001877 token=0x6001877 RVA=0xF21D40");
    }

    [Token(Token = "0x6001878")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "28")]
    protected virtual AICoreActionEnd EndRunToEnemyZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001878 token=0x6001878 RVA=0xF21D40");
    }

    [Token(Token = "0x6001879")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "29")]
    protected virtual AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001879 token=0x6001879 RVA=0xF21D40");
    }

    [Token(Token = "0x600187A")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "30")]
    protected virtual AICoreActionEnd EndSuppressFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600187A token=0x600187A RVA=0xF21D40");
    }

    [Token(Token = "0x600187B")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "31")]
    protected virtual AICoreActionEnd EndSuppressFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600187B token=0x600187B RVA=0xF21D40");
    }

    [Token(Token = "0x600187C")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "32")]
    protected virtual AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600187C token=0x600187C RVA=0xF21D40");
    }

    [Token(Token = "0x600187D")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "33")]
    protected virtual AICoreActionEnd EndPlayerFollow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600187D token=0x600187D RVA=0xF21D40");
    }

    [Token(Token = "0x600187E")]
    [Address(RVA = "0xF25620", Offset = "0xF24020", VA = "0x180F25620", Slot = "34")]
    protected virtual AICoreActionEnd EndRepairMalfunction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600187E token=0x600187E RVA=0xF25620");
    }

    [Token(Token = "0x600187F")]
    [Address(RVA = "0xF256C0", Offset = "0xF240C0", VA = "0x180F256C0", Slot = "35")]
    protected virtual AICoreActionEnd EndPlantMine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600187F token=0x600187F RVA=0xF256C0");
    }

    [Token(Token = "0x6001880")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "36")]
    protected virtual AICoreActionEnd EndMoveStealthy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001880 token=0x6001880 RVA=0xF21D40");
    }

    [Token(Token = "0x6001881")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "37")]
    protected virtual AICoreActionEnd EndAttackMovingFlank()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001881 token=0x6001881 RVA=0xF21D40");
    }

    [Token(Token = "0x6001882")]
    [Address(RVA = "0xF25700", Offset = "0xF24100", VA = "0x180F25700", Slot = "38")]
    protected virtual AICoreActionEnd EndAttackMovingFlankToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001882 token=0x6001882 RVA=0xF25700");
    }

    [Token(Token = "0x6001883")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "39")]
    protected virtual AICoreActionEnd EndCrawlNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001883 token=0x6001883 RVA=0xF21D40");
    }

    [Token(Token = "0x6001884")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "40")]
    protected virtual AICoreActionEnd EndLayNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001884 token=0x6001884 RVA=0xF21D40");
    }

    [Token(Token = "0x6001885")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "41")]
    protected virtual AICoreActionEnd EndSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001885 token=0x6001885 RVA=0xF21D40");
    }

    [Token(Token = "0x6001886")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "42")]
    protected virtual AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001886 token=0x6001886 RVA=0xF21D40");
    }

    [Token(Token = "0x6001887")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "43")]
    protected virtual AICoreActionEnd EndHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001887 token=0x6001887 RVA=0xF21D40");
    }

    [Token(Token = "0x6001888")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "44")]
    protected virtual AICoreActionEnd EndSimplePatrol()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001888 token=0x6001888 RVA=0xF21D40");
    }

    [Token(Token = "0x6001889")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "45")]
    protected virtual AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001889 token=0x6001889 RVA=0xF21D40");
    }

    [Token(Token = "0x600188A")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "46")]
    protected virtual AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600188A token=0x600188A RVA=0xF21D40");
    }

    [Token(Token = "0x600188B")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "47")]
    protected virtual AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600188B token=0x600188B RVA=0xF21D40");
    }

    [Token(Token = "0x600188C")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "48")]
    protected virtual AICoreActionEnd EndSuppressGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600188C token=0x600188C RVA=0xF21D40");
    }

    [Token(Token = "0x600188D")]
    [Address(RVA = "0xF25730", Offset = "0xF24130", VA = "0x180F25730", Slot = "49")]
    protected virtual AICoreActionEnd EndRunAndThrowGrenadeFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600188D token=0x600188D RVA=0xF25730");
    }

    [Token(Token = "0x600188E")]
    [Address(RVA = "0xF25730", Offset = "0xF24130", VA = "0x180F25730", Slot = "50")]
    protected virtual AICoreActionEnd EndThrowGrenadeFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600188E token=0x600188E RVA=0xF25730");
    }

    [Token(Token = "0x600188F")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "51")]
    protected virtual AICoreActionEnd EndOneMeleeAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600188F token=0x600188F RVA=0xF21D40");
    }

    [Token(Token = "0x6001890")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "52")]
    protected virtual AICoreActionEnd EndHealAnotherTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001890 token=0x6001890 RVA=0xF21D40");
    }

    [Token(Token = "0x6001891")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "53")]
    protected virtual AICoreActionEnd EndAxeTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001891 token=0x6001891 RVA=0xF21D40");
    }

    [Token(Token = "0x6001892")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "54")]
    protected virtual AICoreActionEnd EndStimulators()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001892 token=0x6001892 RVA=0xF21D40");
    }

    [Token(Token = "0x6001893")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "55")]
    protected virtual AICoreActionEnd EndShootFromStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001893 token=0x6001893 RVA=0xF21D40");
    }

    [Token(Token = "0x6001894")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "56")]
    protected virtual AICoreActionEnd EndSuppressStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001894 token=0x6001894 RVA=0xF21D40");
    }

    [Token(Token = "0x6001895")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "57")]
    protected virtual AICoreActionEnd EndGrenadeSuicide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001895 token=0x6001895 RVA=0xF21D40");
    }

    [Token(Token = "0x6001896")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "58")]
    protected virtual AICoreActionEnd EndGoSomePointTactical()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001896 token=0x6001896 RVA=0xF21D40");
    }

    [Token(Token = "0x6001897")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "59")]
    protected virtual AICoreActionEnd EndGoToCoverPointTactical()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001897 token=0x6001897 RVA=0xF21D40");
    }

    [Token(Token = "0x6001898")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "60")]
    protected virtual AICoreActionEnd EndLeaveMap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001898 token=0x6001898 RVA=0xF21D40");
    }

    [Token(Token = "0x6001899")]
    [Address(RVA = "0xF22230", Offset = "0xF20C30", VA = "0x180F22230", Slot = "61")]
    protected virtual AICoreActionEnd EndDeadBody()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001899 token=0x6001899 RVA=0xF22230");
    }

    [Token(Token = "0x600189A")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "62")]
    protected virtual AICoreActionEnd EndFriendlyTilt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600189A token=0x600189A RVA=0xF21D40");
    }

    [Token(Token = "0x600189B")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "63")]
    protected virtual AICoreActionEnd EndEatDrink()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600189B token=0x600189B RVA=0xF21D40");
    }

    [Token(Token = "0x600189C")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "64")]
    protected virtual AICoreActionEnd EndWatchSecondWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600189C token=0x600189C RVA=0xF21D40");
    }

    [Token(Token = "0x600189D")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "65")]
    protected virtual AICoreActionEnd EndRunToCoverZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600189D token=0x600189D RVA=0xF21D40");
    }

    [Token(Token = "0x600189E")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "66")]
    protected virtual AICoreActionEnd EndRunAwayGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600189E token=0x600189E RVA=0xF21D40");
    }

    [Token(Token = "0x600189F")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "67")]
    protected virtual AICoreActionEnd EndRunGas()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600189F token=0x600189F RVA=0xF21D40");
    }

    [Token(Token = "0x60018A0")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "68")]
    protected virtual AICoreActionEnd EndRunAwayBTR()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018A0 token=0x60018A0 RVA=0xF21D40");
    }

    [Token(Token = "0x60018A1")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "69")]
    protected virtual AICoreActionEnd EndDeactivateMine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018A1 token=0x60018A1 RVA=0xF21D40");
    }

    [Token(Token = "0x60018A2")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "70")]
    protected virtual AICoreActionEnd EndFollowerPatrolItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018A2 token=0x60018A2 RVA=0xF21D40");
    }

    [Token(Token = "0x60018A3")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "71")]
    protected virtual AICoreActionEnd EndAlternativePatrol()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018A3 token=0x60018A3 RVA=0xF21D40");
    }

    [Token(Token = "0x60018A4")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "72")]
    protected virtual AICoreActionEnd EndTakeItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018A4 token=0x60018A4 RVA=0xF21D40");
    }

    [Token(Token = "0x60018A5")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "73")]
    protected virtual AICoreActionEnd EndDropItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018A5 token=0x60018A5 RVA=0xF21D40");
    }

    [Token(Token = "0x60018A6")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "74")]
    protected virtual AICoreActionEnd EndGestus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018A6 token=0x60018A6 RVA=0xF21D40");
    }

    [Token(Token = "0x60018A7")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "75")]
    protected virtual AICoreActionEnd EndPeaceful()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018A7 token=0x60018A7 RVA=0xF21D40");
    }

    [Token(Token = "0x60018A8")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "76")]
    protected virtual AICoreActionEnd EndPeaceHardAim()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018A8 token=0x60018A8 RVA=0xF21D40");
    }

    [Token(Token = "0x60018A9")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "77")]
    protected virtual AICoreActionEnd EndPeaceLook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018A9 token=0x60018A9 RVA=0xF21D40");
    }

    [Token(Token = "0x60018AA")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "78")]
    protected virtual AICoreActionEnd EndGoToEnemyZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018AA token=0x60018AA RVA=0xF21D40");
    }

    [Token(Token = "0x60018AB")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "79")]
    protected virtual AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018AB token=0x60018AB RVA=0xF21D40");
    }

    [Token(Token = "0x60018AC")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "80")]
    protected virtual AICoreActionEnd EndGoToEnemyWithSuppress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018AC token=0x60018AC RVA=0xF21D40");
    }

    [Token(Token = "0x60018AD")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "81")]
    protected virtual AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018AD token=0x60018AD RVA=0xF21D40");
    }

    [Token(Token = "0x60018AE")]
    [Address(RVA = "0xF25780", Offset = "0xF24180", VA = "0x180F25780", Slot = "82")]
    protected virtual AICoreActionEnd EndFlashed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018AE token=0x60018AE RVA=0xF25780");
    }

    [Token(Token = "0x60018AF")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "83")]
    protected virtual AICoreActionEnd EndShootToSmoke()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018AF token=0x60018AF RVA=0xF21D40");
    }

    [Token(Token = "0x60018B0")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "84")]
    protected virtual AICoreActionEnd EndDoorOpenRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018B0 token=0x60018B0 RVA=0xF21D40");
    }

    [Token(Token = "0x60018B1")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "85")]
    protected virtual AICoreActionEnd EndWarnPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018B1 token=0x60018B1 RVA=0xF21D40");
    }

    [Token(Token = "0x60018B2")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "86")]
    protected virtual AICoreActionEnd EndFollowMeRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018B2 token=0x60018B2 RVA=0xF21D40");
    }

    [Token(Token = "0x60018B3")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "87")]
    protected virtual AICoreActionEnd EndDebugMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018B3 token=0x60018B3 RVA=0xF21D40");
    }

    [Token(Token = "0x60018B4")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "88")]
    protected virtual AICoreActionEnd EndDebugRun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018B4 token=0x60018B4 RVA=0xF21D40");
    }

    [Token(Token = "0x60018B5")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "89")]
    protected virtual AICoreActionEnd EndDebugDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018B5 token=0x60018B5 RVA=0xF21D40");
    }

    [Token(Token = "0x60018B6")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "90")]
    protected virtual AICoreActionEnd EndDebugTake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018B6 token=0x60018B6 RVA=0xF21D40");
    }

    [Token(Token = "0x60018B7")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "91")]
    protected virtual AICoreActionEnd EndDebugGestus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018B7 token=0x60018B7 RVA=0xF21D40");
    }

    [Token(Token = "0x60018B8")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "92")]
    protected virtual AICoreActionEnd EndDebugLay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018B8 token=0x60018B8 RVA=0xF21D40");
    }

    [Token(Token = "0x60018B9")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "93")]
    protected virtual AICoreActionEnd EndDebugGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018B9 token=0x60018B9 RVA=0xF21D40");
    }

    [Token(Token = "0x60018BA")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "94")]
    protected virtual AICoreActionEnd EndDebugGrenadeHoldPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018BA token=0x60018BA RVA=0xF21D40");
    }

    [Token(Token = "0x60018BB")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "95")]
    protected virtual AICoreActionEnd EndDebugMelee()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018BB token=0x60018BB RVA=0xF21D40");
    }

    [Token(Token = "0x60018BC")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "96")]
    protected virtual AICoreActionEnd EndDebugTaticalShuttle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018BC token=0x60018BC RVA=0xF21D40");
    }

    [Token(Token = "0x60018BD")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "97")]
    protected virtual AICoreActionEnd EndDebugShuttle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018BD token=0x60018BD RVA=0xF21D40");
    }

    [Token(Token = "0x60018BE")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "98")]
    protected virtual AICoreActionEnd EndDebugShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018BE token=0x60018BE RVA=0xF21D40");
    }

    [Token(Token = "0x60018BF")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "99")]
    protected virtual AICoreActionEnd EndDebugSuppressFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018BF token=0x60018BF RVA=0xF21D40");
    }

    [Token(Token = "0x60018C0")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "100")]
    protected virtual AICoreActionEnd EndDebugMeleeChange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018C0 token=0x60018C0 RVA=0xF21D40");
    }

    [Token(Token = "0x60018C1")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "101")]
    protected virtual AICoreActionEnd EndDebugRotateHead()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018C1 token=0x60018C1 RVA=0xF21D40");
    }

    [Token(Token = "0x60018C2")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "102")]
    protected virtual AICoreActionEnd EndDebugRotate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018C2 token=0x60018C2 RVA=0xF21D40");
    }

    [Token(Token = "0x60018C3")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "103")]
    protected virtual AICoreActionEnd EndDebugRotateLay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018C3 token=0x60018C3 RVA=0xF21D40");
    }

    [Token(Token = "0x60018C4")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "104")]
    protected virtual AICoreActionEnd EndDebugRunToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018C4 token=0x60018C4 RVA=0xF21D40");
    }

    [Token(Token = "0x60018C5")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "105")]
    protected virtual AICoreActionEnd EndDebugRunToCloseCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018C5 token=0x60018C5 RVA=0xF21D40");
    }

    [Token(Token = "0x60018C6")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "106")]
    protected virtual AICoreActionEnd EndDebugZigZagRunNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018C6 token=0x60018C6 RVA=0xF21D40");
    }

    [Token(Token = "0x60018C7")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "107")]
    protected virtual AICoreActionEnd EndMedsNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018C7 token=0x60018C7 RVA=0xF21D40");
    }

    [Token(Token = "0x60018C8")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "108")]
    protected virtual AICoreActionEnd EndDebugShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018C8 token=0x60018C8 RVA=0xF21D40");
    }

    [Token(Token = "0x60018C9")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "109")]
    protected virtual AICoreActionEnd EndDebugStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018C9 token=0x60018C9 RVA=0xF21D40");
    }

    [Token(Token = "0x60018CA")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "110")]
    protected virtual AICoreActionEnd EndDebugWeaponChange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018CA token=0x60018CA RVA=0xF21D40");
    }

    [Token(Token = "0x60018CB")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "111")]
    protected virtual AICoreActionEnd EndDebugTacticalMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018CB token=0x60018CB RVA=0xF21D40");
    }

    [Token(Token = "0x60018CC")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "112")]
    protected virtual AICoreActionEnd EndRunAwayArtillery()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018CC token=0x60018CC RVA=0xF21D40");
    }

    [Token(Token = "0x60018CD")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "113")]
    protected virtual AICoreActionEnd EndDebugLoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018CD token=0x60018CD RVA=0xF21D40");
    }
}
