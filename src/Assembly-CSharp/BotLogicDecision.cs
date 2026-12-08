// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x20003A4")]
public enum BotLogicDecision
{
    [Token(Token = "0x40012F9")]
    doorOpen,

    [Token(Token = "0x40012FA")]
    warnPlayer,

    [Token(Token = "0x40012FB")]
    shootToSmoke,

    [Token(Token = "0x40012FC")]
    holdPosition,

    [Token(Token = "0x40012FD")]
    runToCover,

    [Token(Token = "0x40012FE")]
    attackMoving,

    [Token(Token = "0x40012FF")]
    attackMovingWithSuppress,

    [Token(Token = "0x4001300")]
    bossBoarAttackMoving,

    [Token(Token = "0x4001301")]
    shootFromPlace,

    [Token(Token = "0x4001302")]
    goToEnemy,

    [Token(Token = "0x4001303")]
    heal,

    [Token(Token = "0x4001304")]
    goToCoverPoint,

    [Token(Token = "0x4001305")]
    repairMalfunction,

    [Token(Token = "0x4001306")]
    goToCoverPointTactical,

    [Token(Token = "0x4001307")]
    goToPointTactical,

    [Token(Token = "0x4001308")]
    lay,

    [Token(Token = "0x4001309")]
    search,

    [Token(Token = "0x400130A")]
    shootFromCover,

    [Token(Token = "0x400130B")]
    dogFight,

    [Token(Token = "0x400130C")]
    turnAwayLight,

    [Token(Token = "0x400130D")]
    suppressFromCover,

    [Token(Token = "0x400130E")]
    standBy,

    [Token(Token = "0x400130F")]
    cullingNode,

    [Token(Token = "0x4001310")]
    suppressFire,

    [Token(Token = "0x4001311")]
    suppressGrenade,

    [Token(Token = "0x4001312")]
    throwGrenadeFromPlace,

    [Token(Token = "0x4001313")]
    runAndThrowGrenadeFromPlace,

    [Token(Token = "0x4001314")]
    runToEnemy,

    [Token(Token = "0x4001315")]
    runToEnemyZigZag,

    [Token(Token = "0x4001316")]
    goToEnemyZigZag,

    [Token(Token = "0x4001317")]
    goToPoint,

    [Token(Token = "0x4001318")]
    panicSitting,

    [Token(Token = "0x4001319")]
    runToStationary,

    [Token(Token = "0x400131A")]
    shootFromStationary,

    [Token(Token = "0x400131B")]
    suppressStationary,

    [Token(Token = "0x400131C")]
    healStimulators,

    [Token(Token = "0x400131D")]
    axeTarget,

    [Token(Token = "0x400131E")]
    healAnotherTarget,

    [Token(Token = "0x400131F")]
    oneMeleeAttack,

    [Token(Token = "0x4001320")]
    grenadeSuicide,

    [Token(Token = "0x4001321")]
    leaveMap,

    [Token(Token = "0x4001322")]
    deadBody,

    [Token(Token = "0x4001323")]
    friendlyTilt,

    [Token(Token = "0x4001324")]
    eatDrink,

    [Token(Token = "0x4001325")]
    watchSecondWeapon,

    [Token(Token = "0x4001326")]
    peaceHardAim,

    [Token(Token = "0x4001327")]
    peaceLook,

    [Token(Token = "0x4001328")]
    gesture,

    [Token(Token = "0x4001329")]
    peaceful,

    [Token(Token = "0x400132A")]
    botDropItem,

    [Token(Token = "0x400132B")]
    botTakeItem,

    [Token(Token = "0x400132C")]
    followerPatrol,

    [Token(Token = "0x400132D")]
    alternativePatrol,

    [Token(Token = "0x400132E")]
    blackDivisionSeasonPatrol,

    [Token(Token = "0x400132F")]
    simplePatrol,

    [Token(Token = "0x4001330")]
    runAwayGrenade,

    [Token(Token = "0x4001331")]
    runGas,

    [Token(Token = "0x4001332")]
    runAwayArtillery,

    [Token(Token = "0x4001333")]
    runAwayBTR,

    [Token(Token = "0x4001334")]
    followMeRequest,

    [Token(Token = "0x4001335")]
    runToCoverZigZag,

    [Token(Token = "0x4001336")]
    flashed,

    [Token(Token = "0x4001337")]
    teleportToCover,

    [Token(Token = "0x4001338")]
    crawl,

    [Token(Token = "0x4001339")]
    moveStealthy,

    [Token(Token = "0x400133A")]
    plantMine,

    [Token(Token = "0x400133B")]
    attackMovingFlank,

    [Token(Token = "0x400133C")]
    attackMovingFlankToPoint,

    [Token(Token = "0x400133D")]
    deactivateMine,

    [Token(Token = "0x400133E")]
    goToLootPointNode,

    [Token(Token = "0x400133F")]
    goToExfiltrationPointNode,

    [Token(Token = "0x4001340")]
    khorovodChristmasEvent,

    [Token(Token = "0x4001341")]
    doGiftChristmasEvent,

    [Token(Token = "0x4001342")]
    summon,

    [Token(Token = "0x4001343")]
    followPlayer,

    [Token(Token = "0x4001344")]
    goToEnemyWithSuppress,

    [Token(Token = "0x4001345")]
    debugMove,

    [Token(Token = "0x4001346")]
    debugRun,

    [Token(Token = "0x4001347")]
    debugDrop,

    [Token(Token = "0x4001348")]
    debugTake,

    [Token(Token = "0x4001349")]
    debugGestus,

    [Token(Token = "0x400134A")]
    debugMeleeChange,

    [Token(Token = "0x400134B")]
    debugGrenade,

    [Token(Token = "0x400134C")]
    debugLay,

    [Token(Token = "0x400134D")]
    debugMelee,

    [Token(Token = "0x400134E")]
    debugShuttle,

    [Token(Token = "0x400134F")]
    debugTacticalShuttle,

    [Token(Token = "0x4001350")]
    debugRotateHead,

    [Token(Token = "0x4001351")]
    debugRotate,

    [Token(Token = "0x4001352")]
    debugRotateLay,

    [Token(Token = "0x4001353")]
    debugRunToPoint,

    [Token(Token = "0x4001354")]
    debugShoot,

    [Token(Token = "0x4001355")]
    debugStationary,

    [Token(Token = "0x4001356")]
    debugWeaponChange,

    [Token(Token = "0x4001357")]
    debugStationaryInstantTake,

    [Token(Token = "0x4001358")]
    debugRunToCloseCover,

    [Token(Token = "0x4001359")]
    debugZigZagRunNode,

    [Token(Token = "0x400135A")]
    debugMeds,

    [Token(Token = "0x400135B")]
    debugtacticalMove,

    [Token(Token = "0x400135C")]
    debugToggleLauncher,

    [Token(Token = "0x400135D")]
    debugLoot,

    [Token(Token = "0x400135E")]
    debugShootFromCover,

    [Token(Token = "0x400135F")]
    debugSuppressFromCover,

    [Token(Token = "0x4001360")]
    debugGrenadeHoldPlace,
}
