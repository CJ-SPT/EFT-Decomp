// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BitPacking;
using Diz.LanguageExtensions;
using EFT.Ballistics;
using EFT.CameraControl;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

namespace EFT;

[Token(Token = "0x2001AD3")]
public sealed class BotOwner : MonoBehaviour, IPlayer, IBotOwner
{
    [Token(Token = "0x4009C96")]
    public const float DIST_CHECK_NAVMESH = 0.6f;

    [Token(Token = "0x4009C97")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly Vector3 STAY_HEIGHT;

    [Token(Token = "0x4009C98")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
    public static readonly Vector3 SIT_HEIGHT;

    [Token(Token = "0x4009C99")]
    public const string PATH_TO_AI = "AI";

    [Token(Token = "0x4009C9A")]
    public const string PATH_TO_AI_DEBUG = "AIDebug";

    [Token(Token = "0x4009C9B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int RaidId__BackingField;

    [Token(Token = "0x4009C9C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public static int BotCount;

    [Token(Token = "0x4009C9D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Action<BotOwner> _botDiedCallback;

    [Token(Token = "0x4009C9E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private EBotState _botState;

    [Token(Token = "0x4009C9F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    private bool _lastHitEvent;

    [Token(Token = "0x4009CA0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private float _nextGetGoalTime;

    [Token(Token = "0x4009CA1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    private float _preActivateTime;

    [Token(Token = "0x4009CA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private float _activateTime;

    [Token(Token = "0x4009CA3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    private float _nextTimeCheckBorn;

    [Token(Token = "0x4009CA4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public DecisionProxy DecisionProxy;

    [Token(Token = "0x4009CA5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public BotDebugMemory DebugMemory;

    [Token(Token = "0x4009CA6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public Transform LookedTransform;

    [Token(Token = "0x4009CA7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private BotMemory Memory__BackingField;

    [Token(Token = "0x4009CA8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private BotSettings Settings__BackingField;

    [Token(Token = "0x4009CA9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private bool _isLocalGame;

    [Token(Token = "0x4009CAA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    public float InertiaonDownSpeedTEMP;

    [Token(Token = "0x4009CAB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public float CollectedAngDownSpeedTEMP;

    [Token(Token = "0x4009CAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private StandartBotBrain Brain__BackingField;

    [Token(Token = "0x4009CAD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private float ENEMY_LOOK_AT_ME__BackingField;

    [Token(Token = "0x4009CAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private LookSensor LookSensor__BackingField;

    [Token(Token = "0x4009CAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private DeadBodyData DeadBodyData__BackingField;

    [Token(Token = "0x4009CB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private BotLay BotLay__BackingField;

    [Token(Token = "0x4009CB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private BotTilt Tilt__BackingField;

    [Token(Token = "0x4009CB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private BotExfiltrationData Exfiltration__BackingField;

    [Token(Token = "0x4009CB3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private BotCalcGoal GoalCulculator__BackingField;

    [Token(Token = "0x4009CB4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private BotGoToPointData GoToSomePointData__BackingField;

    [Token(Token = "0x4009CB5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private LookData LookData__BackingField;

    [Token(Token = "0x4009CB6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private BotLight BotLight__BackingField;

    [Token(Token = "0x4009CB7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private BotTurnAwayLight BotTurnAwayLight__BackingField;

    [Token(Token = "0x4009CB8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private BotCoverSearchInfo CoverSearchInfo__BackingField;

    [Token(Token = "0x4009CB9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private BotBoss Boss__BackingField;

    [Token(Token = "0x4009CBA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private BotLeaveData LeaveData__BackingField;

    [Token(Token = "0x4009CBB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private BotFollower BotFollower__BackingField;

    [Token(Token = "0x4009CBC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private BotNeutralsCheskData NeutralsCheskData__BackingField;

    [Token(Token = "0x4009CBD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private BotNightVisionData NightVision__BackingField;

    [Token(Token = "0x4009CBE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private BotLoyaltyData LoyaltyData__BackingField;

    [Token(Token = "0x4009CBF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private BotMinesData MinesData__BackingField;

    [Token(Token = "0x4009CC0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private BotMinesRealtimePlaceFinder MinesRealtimePlaceFinder__BackingField;

    [Token(Token = "0x4009CC1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private BotVoxelesPersonalData VoxelesPersonalData__BackingField;

    [Token(Token = "0x4009CC2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private BotAssaultBuildingData AssaultBuildingData__BackingField;

    [Token(Token = "0x4009CC3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private BotRun BotRun__BackingField;

    [Token(Token = "0x4009CC4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private BotMoveOutFriend BotMoveOutFriend__BackingField;

    [Token(Token = "0x4009CC5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [CompilerGenerated]
    private BotSteering Steering__BackingField;

    [Token(Token = "0x4009CC6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private BotEnemyLookData EnemyLookData__BackingField;

    [Token(Token = "0x4009CC7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private BotGrenadeToPortal GrenadeToPortal__BackingField;

    [Token(Token = "0x4009CC8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [CompilerGenerated]
    private FindPlaceToShootManager FindPlaceToShoot__BackingField;

    [Token(Token = "0x4009CC9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private BotHealAnotherTarget HealAnotherTarget__BackingField;

    [Token(Token = "0x4009CCA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [CompilerGenerated]
    private BotNearDoorData NearDoorData__BackingField;

    [Token(Token = "0x4009CCB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    [CompilerGenerated]
    private BotRandomPlanItemDropper RandomPlanItemDropper__BackingField;

    [Token(Token = "0x4009CCC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    [CompilerGenerated]
    private BotPeaceHardAim PeaceHardAim__BackingField;

    [Token(Token = "0x4009CCD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    [CompilerGenerated]
    private BotPeaceLook PeaceLook__BackingField;

    [Token(Token = "0x4009CCE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    [CompilerGenerated]
    private BotUnityEditorRunChecker UnityEditorRunChecker__BackingField;

    [Token(Token = "0x4009CCF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    [CompilerGenerated]
    private BotDogFight DogFight__BackingField;

    [Token(Token = "0x4009CD0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    [CompilerGenerated]
    private BotPriorityAxeTarget PriorityAxeTarget__BackingField;

    [Token(Token = "0x4009CD1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    [CompilerGenerated]
    private BotFriendChecker FriendChecker__BackingField;

    [Token(Token = "0x4009CD2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    [CompilerGenerated]
    private BotNavMeshCutterController NavMeshCutterController__BackingField;

    [Token(Token = "0x4009CD3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    [CompilerGenerated]
    private BotAvoidDangerPlaces BotAvoidDangerPlaces__BackingField;

    [Token(Token = "0x4009CD4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    [CompilerGenerated]
    private BotBewarePlantedMine BewarePlantedMine__BackingField;

    [Token(Token = "0x4009CD5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    [CompilerGenerated]
    private BotBewareGrenade BewareGrenade__BackingField;

    [Token(Token = "0x4009CD6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    [CompilerGenerated]
    private BotBewareGas BewareGas__BackingField;

    [Token(Token = "0x4009CD7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    [CompilerGenerated]
    private BotBewareBTR BewareBTR__BackingField;

    [Token(Token = "0x4009CD8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    [CompilerGenerated]
    private BotPlayerFollowData PlayerFollowData__BackingField;

    [Token(Token = "0x4009CD9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    [CompilerGenerated]
    private BotMoveToEnemyData MoveToEnemyData__BackingField;

    [Token(Token = "0x4009CDA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    [CompilerGenerated]
    private BotMoveByMiddleGraph MoveByMiddleGraph__BackingField;

    [Token(Token = "0x4009CDB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
    [CompilerGenerated]
    private ArtilleryDangerPlace ArtilleryDangerPlace__BackingField;

    [Token(Token = "0x4009CDC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    [CompilerGenerated]
    private BewareArtillery BewareArtillery__BackingField;

    [Token(Token = "0x4009CDD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    [CompilerGenerated]
    private BotFlashGrenade FlashGrenade__BackingField;

    [Token(Token = "0x4009CDE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x210")]
    [CompilerGenerated]
    private GrenadeSuicideBotData GrenadeSuicide__BackingField;

    [Token(Token = "0x4009CDF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x218")]
    [CompilerGenerated]
    private BotHealingBySomebody HealingBySomebody__BackingField;

    [Token(Token = "0x4009CE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x220")]
    [CompilerGenerated]
    private BotPeacefulActions PeacefulActions__BackingField;

    [Token(Token = "0x4009CE1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x228")]
    [CompilerGenerated]
    private BotDeadBodyWork DeadBodyWork__BackingField;

    [Token(Token = "0x4009CE2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x230")]
    [CompilerGenerated]
    private BotLootingData Looting__BackingField;

    [Token(Token = "0x4009CE3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x238")]
    [CompilerGenerated]
    private BotMagazineChecker MagazineChecker__BackingField;

    [Token(Token = "0x4009CE4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x240")]
    [CompilerGenerated]
    private BotSmokeGrenade SmokeGrenade__BackingField;

    [Token(Token = "0x4009CE5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x248")]
    [CompilerGenerated]
    private BotSuppressShoot SuppressShoot__BackingField;

    [Token(Token = "0x4009CE6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x250")]
    [CompilerGenerated]
    private BotSuppressStationary SuppressStationary__BackingField;

    [Token(Token = "0x4009CE7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x258")]
    [CompilerGenerated]
    private BotEnemyChooser EnemyChooser__BackingField;

    [Token(Token = "0x4009CE8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x260")]
    [CompilerGenerated]
    private BotGiftData GiftData__BackingField;

    [Token(Token = "0x4009CE9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x268")]
    [CompilerGenerated]
    private BotDangerPointsData DangerPointsData__BackingField;

    [Token(Token = "0x4009CEA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x270")]
    [CompilerGenerated]
    private BotSuppressGrenade SuppressGrenade__BackingField;

    [Token(Token = "0x4009CEB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x278")]
    [CompilerGenerated]
    private BotBtrData BotBtrData__BackingField;

    [Token(Token = "0x4009CEC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x280")]
    [CompilerGenerated]
    private ShootData ShootData__BackingField;

    [Token(Token = "0x4009CED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x288")]
    [CompilerGenerated]
    private BotEnemiesController EnemiesController__BackingField;

    [Token(Token = "0x4009CEE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x290")]
    [CompilerGenerated]
    private AimingManager AimingManager__BackingField;

    [Token(Token = "0x4009CEF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x298")]
    [CompilerGenerated]
    private BotPlanDropItem PlanDropItem__BackingField;

    [Token(Token = "0x4009CF0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A0")]
    [CompilerGenerated]
    private BotStandBy StandBy__BackingField;

    [Token(Token = "0x4009CF1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A8")]
    [CompilerGenerated]
    private BotCullingState BotCullingState__BackingField;

    [Token(Token = "0x4009CF2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B0")]
    [CompilerGenerated]
    private BotHeadData HeadData__BackingField;

    [Token(Token = "0x4009CF3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B8")]
    [CompilerGenerated]
    private BotEatDrinkData EatDrinkData__BackingField;

    [Token(Token = "0x4009CF4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C0")]
    [CompilerGenerated]
    private BotSecondWeaponData SecondWeaponData__BackingField;

    [Token(Token = "0x4009CF5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C8")]
    [CompilerGenerated]
    private BotMedecine Medecine__BackingField;

    [Token(Token = "0x4009CF6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D0")]
    [CompilerGenerated]
    private RecoilData RecoilData__BackingField;

    [Token(Token = "0x4009CF7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D8")]
    [CompilerGenerated]
    private BotCallForHelp CallForHelp__BackingField;

    [Token(Token = "0x4009CF8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E0")]
    [CompilerGenerated]
    private BotCalledData CalledData__BackingField;

    [Token(Token = "0x4009CF9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E8")]
    [CompilerGenerated]
    private BotAmbushData Ambush__BackingField;

    [Token(Token = "0x4009CFA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F0")]
    [CompilerGenerated]
    private BotFriendlyTilt FriendlyTilt__BackingField;

    [Token(Token = "0x4009CFB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F8")]
    [CompilerGenerated]
    private BotLootOpener LootOpener__BackingField;

    [Token(Token = "0x4009CFC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x300")]
    [CompilerGenerated]
    private BotCoversData Covers__BackingField;

    [Token(Token = "0x4009CFD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x308")]
    [CompilerGenerated]
    private BotWeaponManager WeaponManager__BackingField;

    [Token(Token = "0x4009CFE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x310")]
    [CompilerGenerated]
    private BotTacticData Tactic__BackingField;

    [Token(Token = "0x4009CFF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x318")]
    [CompilerGenerated]
    private BotDoorOpener DoorOpener__BackingField;

    [Token(Token = "0x4009D00")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x320")]
    [CompilerGenerated]
    private BotGesture Gesture__BackingField;

    [Token(Token = "0x4009D01")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x328")]
    [CompilerGenerated]
    private BotDangerArea DangerArea__BackingField;

    [Token(Token = "0x4009D02")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x330")]
    [CompilerGenerated]
    private BotAssaultDangerArea AssaultDangerArea__BackingField;

    [Token(Token = "0x4009D03")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x338")]
    [CompilerGenerated]
    private BotReceiver Receiver__BackingField;

    [Token(Token = "0x4009D04")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x340")]
    [CompilerGenerated]
    private BotItemTaker ItemTaker__BackingField;

    [Token(Token = "0x4009D05")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x348")]
    [CompilerGenerated]
    private BotExternalItemsController ExternalItemsController__BackingField;

    [Token(Token = "0x4009D06")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x350")]
    [CompilerGenerated]
    private BotItemDropper ItemDropper__BackingField;

    [Token(Token = "0x4009D07")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x358")]
    [CompilerGenerated]
    private BotSearchData SearchData__BackingField;

    [Token(Token = "0x4009D08")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x360")]
    [CompilerGenerated]
    private BotPersonalStats BotPersonalStats__BackingField;

    [Token(Token = "0x4009D09")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x368")]
    [CompilerGenerated]
    private BotShootFromPlace ShootFromPlace__BackingField;

    [Token(Token = "0x4009D0A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x370")]
    [CompilerGenerated]
    private BotWarnData WarnData__BackingField;

    [Token(Token = "0x4009D0B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x378")]
    [CompilerGenerated]
    private BotZoneMigration BotZoneMigration__BackingField;

    [Token(Token = "0x4009D0C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x380")]
    [CompilerGenerated]
    private BotHearingSensor HearingSensor__BackingField;

    [Token(Token = "0x4009D0D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x388")]
    [CompilerGenerated]
    private BotRequestController BotRequestController__BackingField;

    [Token(Token = "0x4009D0E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x390")]
    [CompilerGenerated]
    private BotsController BotsController__BackingField;

    [Token(Token = "0x4009D0F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x398")]
    [CompilerGenerated]
    private BifacialTransform MyHead__BackingField;

    [Token(Token = "0x4009D10")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3A0")]
    [CompilerGenerated]
    private DecisionQueue DecisionQueue__BackingField;

    [Token(Token = "0x4009D11")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3A8")]
    [CompilerGenerated]
    private BotGameEventsData GameEventsData__BackingField;

    [Token(Token = "0x4009D12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3B0")]
    [CompilerGenerated]
    private AICorePoint StartCorePoint__BackingField;

    [Token(Token = "0x4009D13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3B8")]
    [CompilerGenerated]
    private GameDateTime GameDateTime__BackingField;

    [Token(Token = "0x4009D14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C0")]
    [CompilerGenerated]
    private Vector2 Lean__BackingField;

    [Token(Token = "0x4009D15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C8")]
    [CompilerGenerated]
    private BotAttackManager BotAttackManager__BackingField;

    [Token(Token = "0x4009D16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3D0")]
    [CompilerGenerated]
    private BotMover Mover__BackingField;

    [Token(Token = "0x4009D17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3D8")]
    [CompilerGenerated]
    private BotTalk BotTalk__BackingField;

    [Token(Token = "0x4009D18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3E0")]
    [CompilerGenerated]
    private IGetProfileData SpawnProfileData__BackingField;

    [Token(Token = "0x4009D19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3E8")]
    [CompilerGenerated]
    private Action<EBotState> m_OnBotStateChange;

    [Token(Token = "0x4009D1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3F0")]
    [CompilerGenerated]
    private BotsGroup BotsGroup__BackingField;

    [Token(Token = "0x4009D1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3F8")]
    [CompilerGenerated]
    private PatrollingData PatrollingData__BackingField;

    [Token(Token = "0x4009D1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x400")]
    [CompilerGenerated]
    private string ProfileId__BackingField;

    [Token(Token = "0x4009D1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x408")]
    [CompilerGenerated]
    private int Id__BackingField;

    [Token(Token = "0x4009D1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x410")]
    [CompilerGenerated]
    private BotZone SpawnBotZone__BackingField;

    [Token(Token = "0x4009D1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x418")]
    [CompilerGenerated]
    private Player GetPlayer__BackingField;

    [Token(Token = "0x4009D20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x420")]
    [CompilerGenerated]
    private Action<IPlayer> m_OnIPlayerDeadOrUnspawn;

    [Token(Token = "0x4009D21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x428")]
    [CompilerGenerated]
    private bool IsInBufferZone__BackingField;

    [Token(Token = "0x4009D22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x42C")]
    [CompilerGenerated]
    private EPlayerBtrState BtrState__BackingField;

    [Token(Token = "0x4009D23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x430")]
    [CompilerGenerated]
    private readonly byte ChannelIndex__BackingField;

    [Token(Token = "0x4009D24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x431")]
    [CompilerGenerated]
    private bool IsDead__BackingField;

    [Token(Token = "0x4009D25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x434")]
    [CompilerGenerated]
    private readonly ECameraType VisibleToCameraType__BackingField;

    [Token(Token = "0x4009D26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x438")]
    [CompilerGenerated]
    private readonly bool IsVisibleToCamera__BackingField;

    [Token(Token = "0x170019F0")]
    public int RaidId
    {
        [Token(Token = "0x600AFA2")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFA2 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RaidId__BackingField;
        }
        [Token(Token = "0x600AFA3")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600AFA3 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.RaidId__BackingField = value;
        }
    }

    [Token(Token = "0x170019F1")]
    public bool KeepZoneOnSpawn
    {
        [Token(Token = "0x600AFA4")]
        [Address(RVA = "0x8093E0", Offset = "0x807DE0", VA = "0x1808093E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFA4 token=0x600AFA4 RVA=0x8093E0"); }
    }

    [Token(Token = "0x170019F2")]
    public BotMemory Memory
    {
        [Token(Token = "0x600AFA5")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "57")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFA5 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Memory__BackingField;
        }
        [Token(Token = "0x600AFA6")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFA6 token=0x600AFA6 RVA=0x7227D0"); }
    }

    [Token(Token = "0x170019F3")]
    public WildSpawnType Role
    {
        [Token(Token = "0x600AFA7")]
        [Address(RVA = "0x809440", Offset = "0x807E40", VA = "0x180809440", Slot = "53")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFA7 token=0x600AFA7 RVA=0x809440"); }
    }

    [Token(Token = "0x170019F4")]
    public BotDifficulty Difficulty
    {
        [Token(Token = "0x600AFA8")]
        [Address(RVA = "0x809480", Offset = "0x807E80", VA = "0x180809480", Slot = "54")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFA8 token=0x600AFA8 RVA=0x809480"); }
    }

    [Token(Token = "0x170019F5")]
    public BotSettings Settings
    {
        [Token(Token = "0x600AFA9")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "55")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFA9 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Settings__BackingField;
        }
        [Token(Token = "0x600AFAA")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFAA token=0x600AFAA RVA=0x722840"); }
    }

    [Token(Token = "0x170019F6")]
    public StandartBotBrain Brain
    {
        [Token(Token = "0x600AFAB")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "59")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFAB nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Brain__BackingField;
        }
        [Token(Token = "0x600AFAC")]
        [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFAC token=0x600AFAC RVA=0x722970"); }
    }

    [Token(Token = "0x170019F7")]
    public float ENEMY_LOOK_AT_ME
    {
        [Token(Token = "0x600AFAD")]
        [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFAD nativeRVA=0x8094C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ENEMY_LOOK_AT_ME__BackingField;
        }
        [Token(Token = "0x600AFAE")]
        [Address(RVA = "0x8094D0", Offset = "0x807ED0", VA = "0x1808094D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600AFAE nativeRVA=0x8094D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ENEMY_LOOK_AT_ME__BackingField = value;
        }
    }

    [Token(Token = "0x170019F8")]
    public float ActivateTime
    {
        [Token(Token = "0x600AFAF")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x0600AFAF nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._activateTime;
        }
    }

    [Token(Token = "0x170019F9")]
    public BotHostilityData BotHostilityData
    {
        [Token(Token = "0x600AFB0")]
        [Address(RVA = "0x8094E0", Offset = "0x807EE0", VA = "0x1808094E0", Slot = "76")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFB0 token=0x600AFB0 RVA=0x8094E0"); }
    }

    [Token(Token = "0x170019FA")]
    public LookSensor LookSensor
    {
        [Token(Token = "0x600AFB1")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFB1 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LookSensor__BackingField;
        }
        [Token(Token = "0x600AFB2")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFB2 token=0x600AFB2 RVA=0x722A40"); }
    }

    [Token(Token = "0x170019FB")]
    public DeadBodyData DeadBodyData
    {
        [Token(Token = "0x600AFB3")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFB3 nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DeadBodyData__BackingField;
        }
        [Token(Token = "0x600AFB4")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFB4 token=0x600AFB4 RVA=0x722AA0"); }
    }

    [Token(Token = "0x170019FC")]
    public BotLay BotLay
    {
        [Token(Token = "0x600AFB5")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFB5 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotLay__BackingField;
        }
        [Token(Token = "0x600AFB6")]
        [Address(RVA = "0x722B00", Offset = "0x721500", VA = "0x180722B00")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFB6 token=0x600AFB6 RVA=0x722B00"); }
    }

    [Token(Token = "0x170019FD")]
    public BotTilt Tilt
    {
        [Token(Token = "0x600AFB7")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFB7 nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Tilt__BackingField;
        }
        [Token(Token = "0x600AFB8")]
        [Address(RVA = "0x722B60", Offset = "0x721560", VA = "0x180722B60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFB8 token=0x600AFB8 RVA=0x722B60"); }
    }

    [Token(Token = "0x170019FE")]
    public BotExfiltrationData Exfiltration
    {
        [Token(Token = "0x600AFB9")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFB9 nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Exfiltration__BackingField;
        }
        [Token(Token = "0x600AFBA")]
        [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFBA token=0x600AFBA RVA=0x722BD0"); }
    }

    [Token(Token = "0x170019FF")]
    public BotCalcGoal GoalCulculator
    {
        [Token(Token = "0x600AFBB")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFBB nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GoalCulculator__BackingField;
        }
        [Token(Token = "0x600AFBC")]
        [Address(RVA = "0x722C40", Offset = "0x721640", VA = "0x180722C40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFBC token=0x600AFBC RVA=0x722C40"); }
    }

    [Token(Token = "0x17001A00")]
    public BotGoToPointData GoToSomePointData
    {
        [Token(Token = "0x600AFBD")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFBD nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GoToSomePointData__BackingField;
        }
        [Token(Token = "0x600AFBE")]
        [Address(RVA = "0x722CB0", Offset = "0x7216B0", VA = "0x180722CB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFBE token=0x600AFBE RVA=0x722CB0"); }
    }

    [Token(Token = "0x17001A01")]
    public LookData LookData
    {
        [Token(Token = "0x600AFBF")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFBF nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LookData__BackingField;
        }
        [Token(Token = "0x600AFC0")]
        [Address(RVA = "0x722D20", Offset = "0x721720", VA = "0x180722D20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFC0 token=0x600AFC0 RVA=0x722D20"); }
    }

    [Token(Token = "0x17001A02")]
    public BotLight BotLight
    {
        [Token(Token = "0x600AFC1")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFC1 nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotLight__BackingField;
        }
        [Token(Token = "0x600AFC2")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFC2 token=0x600AFC2 RVA=0x722D80"); }
    }

    [Token(Token = "0x17001A03")]
    public BotTurnAwayLight BotTurnAwayLight
    {
        [Token(Token = "0x600AFC3")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFC3 nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotTurnAwayLight__BackingField;
        }
        [Token(Token = "0x600AFC4")]
        [Address(RVA = "0x722DF0", Offset = "0x7217F0", VA = "0x180722DF0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFC4 token=0x600AFC4 RVA=0x722DF0"); }
    }

    [Token(Token = "0x17001A04")]
    public BotCoverSearchInfo CoverSearchInfo
    {
        [Token(Token = "0x600AFC5")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFC5 nativeRVA=0x722E50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CoverSearchInfo__BackingField;
        }
        [Token(Token = "0x600AFC6")]
        [Address(RVA = "0x722E60", Offset = "0x721860", VA = "0x180722E60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFC6 token=0x600AFC6 RVA=0x722E60"); }
    }

    [Token(Token = "0x17001A05")]
    public BotBoss Boss
    {
        [Token(Token = "0x600AFC7")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0", Slot = "68")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFC7 nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Boss__BackingField;
        }
        [Token(Token = "0x600AFC8")]
        [Address(RVA = "0x722ED0", Offset = "0x7218D0", VA = "0x180722ED0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFC8 token=0x600AFC8 RVA=0x722ED0"); }
    }

    [Token(Token = "0x17001A06")]
    public BotLeaveData LeaveData
    {
        [Token(Token = "0x600AFC9")]
        [Address(RVA = "0x722F30", Offset = "0x721930", VA = "0x180722F30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFC9 nativeRVA=0x722F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LeaveData__BackingField;
        }
        [Token(Token = "0x600AFCA")]
        [Address(RVA = "0x722F40", Offset = "0x721940", VA = "0x180722F40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFCA token=0x600AFCA RVA=0x722F40"); }
    }

    [Token(Token = "0x17001A07")]
    public BotFollower BotFollower
    {
        [Token(Token = "0x600AFCB")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0", Slot = "78")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFCB nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotFollower__BackingField;
        }
        [Token(Token = "0x600AFCC")]
        [Address(RVA = "0x722FB0", Offset = "0x7219B0", VA = "0x180722FB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFCC token=0x600AFCC RVA=0x722FB0"); }
    }

    [Token(Token = "0x17001A08")]
    public BotNeutralsCheskData NeutralsCheskData
    {
        [Token(Token = "0x600AFCD")]
        [Address(RVA = "0x723010", Offset = "0x721A10", VA = "0x180723010")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFCD nativeRVA=0x723010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NeutralsCheskData__BackingField;
        }
        [Token(Token = "0x600AFCE")]
        [Address(RVA = "0x723020", Offset = "0x721A20", VA = "0x180723020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFCE token=0x600AFCE RVA=0x723020"); }
    }

    [Token(Token = "0x17001A09")]
    public BotNightVisionData NightVision
    {
        [Token(Token = "0x600AFCF")]
        [Address(RVA = "0x723080", Offset = "0x721A80", VA = "0x180723080")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFCF nativeRVA=0x723080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NightVision__BackingField;
        }
        [Token(Token = "0x600AFD0")]
        [Address(RVA = "0x723090", Offset = "0x721A90", VA = "0x180723090")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFD0 token=0x600AFD0 RVA=0x723090"); }
    }

    [Token(Token = "0x17001A0A")]
    public BotLoyaltyData LoyaltyData
    {
        [Token(Token = "0x600AFD1")]
        [Address(RVA = "0x702DA0", Offset = "0x7017A0", VA = "0x180702DA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFD1 nativeRVA=0x702DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LoyaltyData__BackingField;
        }
        [Token(Token = "0x600AFD2")]
        [Address(RVA = "0x7230F0", Offset = "0x721AF0", VA = "0x1807230F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFD2 token=0x600AFD2 RVA=0x7230F0"); }
    }

    [Token(Token = "0x17001A0B")]
    public BotMinesData MinesData
    {
        [Token(Token = "0x600AFD3")]
        [Address(RVA = "0x702DB0", Offset = "0x7017B0", VA = "0x180702DB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFD3 nativeRVA=0x702DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinesData__BackingField;
        }
        [Token(Token = "0x600AFD4")]
        [Address(RVA = "0x723150", Offset = "0x721B50", VA = "0x180723150")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFD4 token=0x600AFD4 RVA=0x723150"); }
    }

    [Token(Token = "0x17001A0C")]
    public BotMinesRealtimePlaceFinder MinesRealtimePlaceFinder
    {
        [Token(Token = "0x600AFD5")]
        [Address(RVA = "0x7231B0", Offset = "0x721BB0", VA = "0x1807231B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFD5 nativeRVA=0x7231B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinesRealtimePlaceFinder__BackingField;
        }
        [Token(Token = "0x600AFD6")]
        [Address(RVA = "0x7231C0", Offset = "0x721BC0", VA = "0x1807231C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFD6 token=0x600AFD6 RVA=0x7231C0"); }
    }

    [Token(Token = "0x17001A0D")]
    public BotVoxelesPersonalData VoxelesPersonalData
    {
        [Token(Token = "0x600AFD7")]
        [Address(RVA = "0x723220", Offset = "0x721C20", VA = "0x180723220")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFD7 nativeRVA=0x723220.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VoxelesPersonalData__BackingField;
        }
        [Token(Token = "0x600AFD8")]
        [Address(RVA = "0x723230", Offset = "0x721C30", VA = "0x180723230")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFD8 token=0x600AFD8 RVA=0x723230"); }
    }

    [Token(Token = "0x17001A0E")]
    public BotAssaultBuildingData AssaultBuildingData
    {
        [Token(Token = "0x600AFD9")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290", Slot = "85")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFD9 nativeRVA=0x723290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AssaultBuildingData__BackingField;
        }
        [Token(Token = "0x600AFDA")]
        [Address(RVA = "0x7232A0", Offset = "0x721CA0", VA = "0x1807232A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFDA token=0x600AFDA RVA=0x7232A0"); }
    }

    [Token(Token = "0x17001A0F")]
    public BotRun BotRun
    {
        [Token(Token = "0x600AFDB")]
        [Address(RVA = "0x723300", Offset = "0x721D00", VA = "0x180723300")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFDB nativeRVA=0x723300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotRun__BackingField;
        }
        [Token(Token = "0x600AFDC")]
        [Address(RVA = "0x723310", Offset = "0x721D10", VA = "0x180723310")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFDC token=0x600AFDC RVA=0x723310"); }
    }

    [Token(Token = "0x17001A10")]
    public BotMoveOutFriend BotMoveOutFriend
    {
        [Token(Token = "0x600AFDD")]
        [Address(RVA = "0x809540", Offset = "0x807F40", VA = "0x180809540")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFDD nativeRVA=0x809540.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotMoveOutFriend__BackingField;
        }
        [Token(Token = "0x600AFDE")]
        [Address(RVA = "0x809550", Offset = "0x807F50", VA = "0x180809550")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFDE token=0x600AFDE RVA=0x809550"); }
    }

    [Token(Token = "0x17001A11")]
    public BotSteering Steering
    {
        [Token(Token = "0x600AFDF")]
        [Address(RVA = "0x8095B0", Offset = "0x807FB0", VA = "0x1808095B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFDF nativeRVA=0x8095B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Steering__BackingField;
        }
        [Token(Token = "0x600AFE0")]
        [Address(RVA = "0x8095C0", Offset = "0x807FC0", VA = "0x1808095C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFE0 token=0x600AFE0 RVA=0x8095C0"); }
    }

    [Token(Token = "0x17001A12")]
    public BotEnemyLookData EnemyLookData
    {
        [Token(Token = "0x600AFE1")]
        [Address(RVA = "0x809620", Offset = "0x808020", VA = "0x180809620")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFE1 nativeRVA=0x809620.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemyLookData__BackingField;
        }
        [Token(Token = "0x600AFE2")]
        [Address(RVA = "0x809630", Offset = "0x808030", VA = "0x180809630")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFE2 token=0x600AFE2 RVA=0x809630"); }
    }

    [Token(Token = "0x17001A13")]
    public BotGrenadeToPortal GrenadeToPortal
    {
        [Token(Token = "0x600AFE3")]
        [Address(RVA = "0x809690", Offset = "0x808090", VA = "0x180809690")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFE3 nativeRVA=0x809690.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GrenadeToPortal__BackingField;
        }
        [Token(Token = "0x600AFE4")]
        [Address(RVA = "0x8096A0", Offset = "0x8080A0", VA = "0x1808096A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFE4 token=0x600AFE4 RVA=0x8096A0"); }
    }

    [Token(Token = "0x17001A14")]
    public FindPlaceToShootManager FindPlaceToShoot
    {
        [Token(Token = "0x600AFE5")]
        [Address(RVA = "0x809700", Offset = "0x808100", VA = "0x180809700")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFE5 nativeRVA=0x809700.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FindPlaceToShoot__BackingField;
        }
        [Token(Token = "0x600AFE6")]
        [Address(RVA = "0x809710", Offset = "0x808110", VA = "0x180809710")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFE6 token=0x600AFE6 RVA=0x809710"); }
    }

    [Token(Token = "0x17001A15")]
    public BotHealAnotherTarget HealAnotherTarget
    {
        [Token(Token = "0x600AFE7")]
        [Address(RVA = "0x809770", Offset = "0x808170", VA = "0x180809770")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFE7 nativeRVA=0x809770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HealAnotherTarget__BackingField;
        }
        [Token(Token = "0x600AFE8")]
        [Address(RVA = "0x809780", Offset = "0x808180", VA = "0x180809780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFE8 token=0x600AFE8 RVA=0x809780"); }
    }

    [Token(Token = "0x17001A16")]
    public BotNearDoorData NearDoorData
    {
        [Token(Token = "0x600AFE9")]
        [Address(RVA = "0x8097E0", Offset = "0x8081E0", VA = "0x1808097E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFE9 nativeRVA=0x8097E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NearDoorData__BackingField;
        }
        [Token(Token = "0x600AFEA")]
        [Address(RVA = "0x8097F0", Offset = "0x8081F0", VA = "0x1808097F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFEA token=0x600AFEA RVA=0x8097F0"); }
    }

    [Token(Token = "0x17001A17")]
    public BotRandomPlanItemDropper RandomPlanItemDropper
    {
        [Token(Token = "0x600AFEB")]
        [Address(RVA = "0x70C2A0", Offset = "0x70ACA0", VA = "0x18070C2A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFEB nativeRVA=0x70C2A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RandomPlanItemDropper__BackingField;
        }
        [Token(Token = "0x600AFEC")]
        [Address(RVA = "0x809850", Offset = "0x808250", VA = "0x180809850")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFEC token=0x600AFEC RVA=0x809850"); }
    }

    [Token(Token = "0x17001A18")]
    public BotPeaceHardAim PeaceHardAim
    {
        [Token(Token = "0x600AFED")]
        [Address(RVA = "0x8098B0", Offset = "0x8082B0", VA = "0x1808098B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFED nativeRVA=0x8098B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PeaceHardAim__BackingField;
        }
        [Token(Token = "0x600AFEE")]
        [Address(RVA = "0x8098C0", Offset = "0x8082C0", VA = "0x1808098C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFEE token=0x600AFEE RVA=0x8098C0"); }
    }

    [Token(Token = "0x17001A19")]
    public BotPeaceLook PeaceLook
    {
        [Token(Token = "0x600AFEF")]
        [Address(RVA = "0x809920", Offset = "0x808320", VA = "0x180809920")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFEF nativeRVA=0x809920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PeaceLook__BackingField;
        }
        [Token(Token = "0x600AFF0")]
        [Address(RVA = "0x809930", Offset = "0x808330", VA = "0x180809930")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFF0 token=0x600AFF0 RVA=0x809930"); }
    }

    [Token(Token = "0x17001A1A")]
    public BotUnityEditorRunChecker UnityEditorRunChecker
    {
        [Token(Token = "0x600AFF1")]
        [Address(RVA = "0x809990", Offset = "0x808390", VA = "0x180809990")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFF1 nativeRVA=0x809990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UnityEditorRunChecker__BackingField;
        }
        [Token(Token = "0x600AFF2")]
        [Address(RVA = "0x8099A0", Offset = "0x8083A0", VA = "0x1808099A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFF2 token=0x600AFF2 RVA=0x8099A0"); }
    }

    [Token(Token = "0x17001A1B")]
    public BotDogFight DogFight
    {
        [Token(Token = "0x600AFF3")]
        [Address(RVA = "0x809A00", Offset = "0x808400", VA = "0x180809A00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFF3 nativeRVA=0x809A00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DogFight__BackingField;
        }
        [Token(Token = "0x600AFF4")]
        [Address(RVA = "0x809A10", Offset = "0x808410", VA = "0x180809A10")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFF4 token=0x600AFF4 RVA=0x809A10"); }
    }

    [Token(Token = "0x17001A1C")]
    public BotPriorityAxeTarget PriorityAxeTarget
    {
        [Token(Token = "0x600AFF5")]
        [Address(RVA = "0x760DA0", Offset = "0x75F7A0", VA = "0x180760DA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFF5 nativeRVA=0x760DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PriorityAxeTarget__BackingField;
        }
        [Token(Token = "0x600AFF6")]
        [Address(RVA = "0x760DB0", Offset = "0x75F7B0", VA = "0x180760DB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFF6 token=0x600AFF6 RVA=0x760DB0"); }
    }

    [Token(Token = "0x17001A1D")]
    public BotFriendChecker FriendChecker
    {
        [Token(Token = "0x600AFF7")]
        [Address(RVA = "0x760E80", Offset = "0x75F880", VA = "0x180760E80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFF7 nativeRVA=0x760E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FriendChecker__BackingField;
        }
        [Token(Token = "0x600AFF8")]
        [Address(RVA = "0x809A70", Offset = "0x808470", VA = "0x180809A70")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFF8 token=0x600AFF8 RVA=0x809A70"); }
    }

    [Token(Token = "0x17001A1E")]
    public BotNavMeshCutterController NavMeshCutterController
    {
        [Token(Token = "0x600AFF9")]
        [Address(RVA = "0x7E2DB0", Offset = "0x7E17B0", VA = "0x1807E2DB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFF9 nativeRVA=0x7E2DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NavMeshCutterController__BackingField;
        }
        [Token(Token = "0x600AFFA")]
        [Address(RVA = "0x809AD0", Offset = "0x8084D0", VA = "0x180809AD0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFFA token=0x600AFFA RVA=0x809AD0"); }
    }

    [Token(Token = "0x17001A1F")]
    public BotAvoidDangerPlaces BotAvoidDangerPlaces
    {
        [Token(Token = "0x600AFFB")]
        [Address(RVA = "0x809B30", Offset = "0x808530", VA = "0x180809B30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFFB nativeRVA=0x809B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotAvoidDangerPlaces__BackingField;
        }
        [Token(Token = "0x600AFFC")]
        [Address(RVA = "0x809B40", Offset = "0x808540", VA = "0x180809B40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFFC token=0x600AFFC RVA=0x809B40"); }
    }

    [Token(Token = "0x17001A20")]
    public BotBewarePlantedMine BewarePlantedMine
    {
        [Token(Token = "0x600AFFD")]
        [Address(RVA = "0x809BA0", Offset = "0x8085A0", VA = "0x180809BA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFFD nativeRVA=0x809BA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BewarePlantedMine__BackingField;
        }
        [Token(Token = "0x600AFFE")]
        [Address(RVA = "0x809BB0", Offset = "0x8085B0", VA = "0x180809BB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFFE token=0x600AFFE RVA=0x809BB0"); }
    }

    [Token(Token = "0x17001A21")]
    public BotBewareGrenade BewareGrenade
    {
        [Token(Token = "0x600AFFF")]
        [Address(RVA = "0x809C10", Offset = "0x808610", VA = "0x180809C10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AFFF nativeRVA=0x809C10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BewareGrenade__BackingField;
        }
        [Token(Token = "0x600B000")]
        [Address(RVA = "0x809C20", Offset = "0x808620", VA = "0x180809C20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B000 token=0x600B000 RVA=0x809C20"); }
    }

    [Token(Token = "0x17001A22")]
    public BotBewareGas BewareGas
    {
        [Token(Token = "0x600B001")]
        [Address(RVA = "0x72C9E0", Offset = "0x72B3E0", VA = "0x18072C9E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B001 nativeRVA=0x72C9E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BewareGas__BackingField;
        }
        [Token(Token = "0x600B002")]
        [Address(RVA = "0x72C9F0", Offset = "0x72B3F0", VA = "0x18072C9F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B002 token=0x600B002 RVA=0x72C9F0"); }
    }

    [Token(Token = "0x17001A23")]
    public BotBewareBTR BewareBTR
    {
        [Token(Token = "0x600B003")]
        [Address(RVA = "0x809C80", Offset = "0x808680", VA = "0x180809C80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B003 nativeRVA=0x809C80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BewareBTR__BackingField;
        }
        [Token(Token = "0x600B004")]
        [Address(RVA = "0x809C90", Offset = "0x808690", VA = "0x180809C90")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B004 token=0x600B004 RVA=0x809C90"); }
    }

    [Token(Token = "0x17001A24")]
    public BotPlayerFollowData PlayerFollowData
    {
        [Token(Token = "0x600B005")]
        [Address(RVA = "0x809CF0", Offset = "0x8086F0", VA = "0x180809CF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B005 nativeRVA=0x809CF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerFollowData__BackingField;
        }
        [Token(Token = "0x600B006")]
        [Address(RVA = "0x809D00", Offset = "0x808700", VA = "0x180809D00")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B006 token=0x600B006 RVA=0x809D00"); }
    }

    [Token(Token = "0x17001A25")]
    public BotMoveToEnemyData MoveToEnemyData
    {
        [Token(Token = "0x600B007")]
        [Address(RVA = "0x809D60", Offset = "0x808760", VA = "0x180809D60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B007 nativeRVA=0x809D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MoveToEnemyData__BackingField;
        }
        [Token(Token = "0x600B008")]
        [Address(RVA = "0x809D70", Offset = "0x808770", VA = "0x180809D70")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B008 token=0x600B008 RVA=0x809D70"); }
    }

    [Token(Token = "0x17001A26")]
    public BotMoveByMiddleGraph MoveByMiddleGraph
    {
        [Token(Token = "0x600B009")]
        [Address(RVA = "0x809DD0", Offset = "0x8087D0", VA = "0x180809DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B009 nativeRVA=0x809DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MoveByMiddleGraph__BackingField;
        }
        [Token(Token = "0x600B00A")]
        [Address(RVA = "0x809DE0", Offset = "0x8087E0", VA = "0x180809DE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B00A token=0x600B00A RVA=0x809DE0"); }
    }

    [Token(Token = "0x17001A27")]
    public ArtilleryDangerPlace ArtilleryDangerPlace
    {
        [Token(Token = "0x600B00B")]
        [Address(RVA = "0x809E40", Offset = "0x808840", VA = "0x180809E40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B00B nativeRVA=0x809E40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ArtilleryDangerPlace__BackingField;
        }
        [Token(Token = "0x600B00C")]
        [Address(RVA = "0x809E50", Offset = "0x808850", VA = "0x180809E50")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B00C token=0x600B00C RVA=0x809E50"); }
    }

    [Token(Token = "0x17001A28")]
    public BewareArtillery BewareArtillery
    {
        [Token(Token = "0x600B00D")]
        [Address(RVA = "0x809EB0", Offset = "0x8088B0", VA = "0x180809EB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B00D nativeRVA=0x809EB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BewareArtillery__BackingField;
        }
        [Token(Token = "0x600B00E")]
        [Address(RVA = "0x809EC0", Offset = "0x8088C0", VA = "0x180809EC0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B00E token=0x600B00E RVA=0x809EC0"); }
    }

    [Token(Token = "0x17001A29")]
    public BotFlashGrenade FlashGrenade
    {
        [Token(Token = "0x600B00F")]
        [Address(RVA = "0x809F20", Offset = "0x808920", VA = "0x180809F20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B00F nativeRVA=0x809F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FlashGrenade__BackingField;
        }
        [Token(Token = "0x600B010")]
        [Address(RVA = "0x809F30", Offset = "0x808930", VA = "0x180809F30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B010 token=0x600B010 RVA=0x809F30"); }
    }

    [Token(Token = "0x17001A2A")]
    public GrenadeSuicideBotData GrenadeSuicide
    {
        [Token(Token = "0x600B011")]
        [Address(RVA = "0x809F90", Offset = "0x808990", VA = "0x180809F90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B011 nativeRVA=0x809F90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GrenadeSuicide__BackingField;
        }
        [Token(Token = "0x600B012")]
        [Address(RVA = "0x809FA0", Offset = "0x8089A0", VA = "0x180809FA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B012 token=0x600B012 RVA=0x809FA0"); }
    }

    [Token(Token = "0x17001A2B")]
    public BotHealingBySomebody HealingBySomebody
    {
        [Token(Token = "0x600B013")]
        [Address(RVA = "0x80A000", Offset = "0x808A00", VA = "0x18080A000")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B013 nativeRVA=0x80A000.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HealingBySomebody__BackingField;
        }
        [Token(Token = "0x600B014")]
        [Address(RVA = "0x80A010", Offset = "0x808A10", VA = "0x18080A010")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B014 token=0x600B014 RVA=0x80A010"); }
    }

    [Token(Token = "0x17001A2C")]
    public BotPeacefulActions PeacefulActions
    {
        [Token(Token = "0x600B015")]
        [Address(RVA = "0x80A070", Offset = "0x808A70", VA = "0x18080A070")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B015 nativeRVA=0x80A070.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PeacefulActions__BackingField;
        }
        [Token(Token = "0x600B016")]
        [Address(RVA = "0x80A080", Offset = "0x808A80", VA = "0x18080A080")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B016 token=0x600B016 RVA=0x80A080"); }
    }

    [Token(Token = "0x17001A2D")]
    public BotDeadBodyWork DeadBodyWork
    {
        [Token(Token = "0x600B017")]
        [Address(RVA = "0x80A0E0", Offset = "0x808AE0", VA = "0x18080A0E0", Slot = "80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B017 nativeRVA=0x80A0E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DeadBodyWork__BackingField;
        }
        [Token(Token = "0x600B018")]
        [Address(RVA = "0x80A0F0", Offset = "0x808AF0", VA = "0x18080A0F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B018 token=0x600B018 RVA=0x80A0F0"); }
    }

    [Token(Token = "0x17001A2E")]
    public BotLootingData Looting
    {
        [Token(Token = "0x600B019")]
        [Address(RVA = "0x80A150", Offset = "0x808B50", VA = "0x18080A150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B019 nativeRVA=0x80A150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Looting__BackingField;
        }
        [Token(Token = "0x600B01A")]
        [Address(RVA = "0x80A160", Offset = "0x808B60", VA = "0x18080A160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B01A token=0x600B01A RVA=0x80A160"); }
    }

    [Token(Token = "0x17001A2F")]
    public BotMagazineChecker MagazineChecker
    {
        [Token(Token = "0x600B01B")]
        [Address(RVA = "0x80A1C0", Offset = "0x808BC0", VA = "0x18080A1C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B01B nativeRVA=0x80A1C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MagazineChecker__BackingField;
        }
        [Token(Token = "0x600B01C")]
        [Address(RVA = "0x80A1D0", Offset = "0x808BD0", VA = "0x18080A1D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B01C token=0x600B01C RVA=0x80A1D0"); }
    }

    [Token(Token = "0x17001A30")]
    public BotSmokeGrenade SmokeGrenade
    {
        [Token(Token = "0x600B01D")]
        [Address(RVA = "0x80A230", Offset = "0x808C30", VA = "0x18080A230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B01D nativeRVA=0x80A230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SmokeGrenade__BackingField;
        }
        [Token(Token = "0x600B01E")]
        [Address(RVA = "0x80A240", Offset = "0x808C40", VA = "0x18080A240")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B01E token=0x600B01E RVA=0x80A240"); }
    }

    [Token(Token = "0x17001A31")]
    public BotSuppressShoot SuppressShoot
    {
        [Token(Token = "0x600B01F")]
        [Address(RVA = "0x80A2A0", Offset = "0x808CA0", VA = "0x18080A2A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B01F nativeRVA=0x80A2A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SuppressShoot__BackingField;
        }
        [Token(Token = "0x600B020")]
        [Address(RVA = "0x80A2B0", Offset = "0x808CB0", VA = "0x18080A2B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B020 token=0x600B020 RVA=0x80A2B0"); }
    }

    [Token(Token = "0x17001A32")]
    public BotSuppressStationary SuppressStationary
    {
        [Token(Token = "0x600B021")]
        [Address(RVA = "0x80A310", Offset = "0x808D10", VA = "0x18080A310", Slot = "81")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B021 nativeRVA=0x80A310.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SuppressStationary__BackingField;
        }
        [Token(Token = "0x600B022")]
        [Address(RVA = "0x80A320", Offset = "0x808D20", VA = "0x18080A320")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B022 token=0x600B022 RVA=0x80A320"); }
    }

    [Token(Token = "0x17001A33")]
    public BotEnemyChooser EnemyChooser
    {
        [Token(Token = "0x600B023")]
        [Address(RVA = "0x80A380", Offset = "0x808D80", VA = "0x18080A380")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B023 nativeRVA=0x80A380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemyChooser__BackingField;
        }
        [Token(Token = "0x600B024")]
        [Address(RVA = "0x80A390", Offset = "0x808D90", VA = "0x18080A390")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B024 token=0x600B024 RVA=0x80A390"); }
    }

    [Token(Token = "0x17001A34")]
    public BotGiftData GiftData
    {
        [Token(Token = "0x600B025")]
        [Address(RVA = "0x80A3F0", Offset = "0x808DF0", VA = "0x18080A3F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B025 nativeRVA=0x80A3F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GiftData__BackingField;
        }
        [Token(Token = "0x600B026")]
        [Address(RVA = "0x80A400", Offset = "0x808E00", VA = "0x18080A400")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B026 token=0x600B026 RVA=0x80A400"); }
    }

    [Token(Token = "0x17001A35")]
    public BotDangerPointsData DangerPointsData
    {
        [Token(Token = "0x600B027")]
        [Address(RVA = "0x80A460", Offset = "0x808E60", VA = "0x18080A460", Slot = "91")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B027 nativeRVA=0x80A460.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DangerPointsData__BackingField;
        }
        [Token(Token = "0x600B028")]
        [Address(RVA = "0x80A470", Offset = "0x808E70", VA = "0x18080A470")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B028 token=0x600B028 RVA=0x80A470"); }
    }

    [Token(Token = "0x17001A36")]
    public BotSuppressGrenade SuppressGrenade
    {
        [Token(Token = "0x600B029")]
        [Address(RVA = "0x80A4D0", Offset = "0x808ED0", VA = "0x18080A4D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B029 nativeRVA=0x80A4D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SuppressGrenade__BackingField;
        }
        [Token(Token = "0x600B02A")]
        [Address(RVA = "0x80A4E0", Offset = "0x808EE0", VA = "0x18080A4E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B02A token=0x600B02A RVA=0x80A4E0"); }
    }

    [Token(Token = "0x17001A37")]
    public BotBtrData BotBtrData
    {
        [Token(Token = "0x600B02B")]
        [Address(RVA = "0x80A540", Offset = "0x808F40", VA = "0x18080A540")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B02B nativeRVA=0x80A540.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotBtrData__BackingField;
        }
        [Token(Token = "0x600B02C")]
        [Address(RVA = "0x80A550", Offset = "0x808F50", VA = "0x18080A550")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B02C token=0x600B02C RVA=0x80A550"); }
    }

    [Token(Token = "0x17001A38")]
    public ShootData ShootData
    {
        [Token(Token = "0x600B02D")]
        [Address(RVA = "0x80A5B0", Offset = "0x808FB0", VA = "0x18080A5B0", Slot = "84")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B02D nativeRVA=0x80A5B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShootData__BackingField;
        }
        [Token(Token = "0x600B02E")]
        [Address(RVA = "0x80A5C0", Offset = "0x808FC0", VA = "0x18080A5C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B02E token=0x600B02E RVA=0x80A5C0"); }
    }

    [Token(Token = "0x17001A39")]
    public BotEnemiesController EnemiesController
    {
        [Token(Token = "0x600B02F")]
        [Address(RVA = "0x80A620", Offset = "0x809020", VA = "0x18080A620", Slot = "65")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B02F nativeRVA=0x80A620.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnemiesController__BackingField;
        }
        [Token(Token = "0x600B030")]
        [Address(RVA = "0x80A630", Offset = "0x809030", VA = "0x18080A630")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B030 token=0x600B030 RVA=0x80A630"); }
    }

    [Token(Token = "0x17001A3A")]
    public AimingManager AimingManager
    {
        [Token(Token = "0x600B031")]
        [Address(RVA = "0x80A690", Offset = "0x809090", VA = "0x18080A690")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B031 nativeRVA=0x80A690.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AimingManager__BackingField;
        }
        [Token(Token = "0x600B032")]
        [Address(RVA = "0x80A6A0", Offset = "0x8090A0", VA = "0x18080A6A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B032 token=0x600B032 RVA=0x80A6A0"); }
    }

    [Token(Token = "0x17001A3B")]
    public BotPlanDropItem PlanDropItem
    {
        [Token(Token = "0x600B033")]
        [Address(RVA = "0x80A700", Offset = "0x809100", VA = "0x18080A700")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B033 nativeRVA=0x80A700.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlanDropItem__BackingField;
        }
        [Token(Token = "0x600B034")]
        [Address(RVA = "0x80A710", Offset = "0x809110", VA = "0x18080A710")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B034 token=0x600B034 RVA=0x80A710"); }
    }

    [Token(Token = "0x17001A3C")]
    public BotStandBy StandBy
    {
        [Token(Token = "0x600B035")]
        [Address(RVA = "0x80A770", Offset = "0x809170", VA = "0x18080A770")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B035 nativeRVA=0x80A770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StandBy__BackingField;
        }
        [Token(Token = "0x600B036")]
        [Address(RVA = "0x80A780", Offset = "0x809180", VA = "0x18080A780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B036 token=0x600B036 RVA=0x80A780"); }
    }

    [Token(Token = "0x17001A3D")]
    public BotCullingState BotCullingState
    {
        [Token(Token = "0x600B037")]
        [Address(RVA = "0x80A7E0", Offset = "0x8091E0", VA = "0x18080A7E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B037 nativeRVA=0x80A7E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotCullingState__BackingField;
        }
        [Token(Token = "0x600B038")]
        [Address(RVA = "0x80A7F0", Offset = "0x8091F0", VA = "0x18080A7F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B038 token=0x600B038 RVA=0x80A7F0"); }
    }

    [Token(Token = "0x17001A3E")]
    public BotHeadData HeadData
    {
        [Token(Token = "0x600B039")]
        [Address(RVA = "0x80A850", Offset = "0x809250", VA = "0x18080A850")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B039 nativeRVA=0x80A850.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HeadData__BackingField;
        }
        [Token(Token = "0x600B03A")]
        [Address(RVA = "0x80A860", Offset = "0x809260", VA = "0x18080A860")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B03A token=0x600B03A RVA=0x80A860"); }
    }

    [Token(Token = "0x17001A3F")]
    public BotEatDrinkData EatDrinkData
    {
        [Token(Token = "0x600B03B")]
        [Address(RVA = "0x80A8C0", Offset = "0x8092C0", VA = "0x18080A8C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B03B nativeRVA=0x80A8C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EatDrinkData__BackingField;
        }
        [Token(Token = "0x600B03C")]
        [Address(RVA = "0x80A8D0", Offset = "0x8092D0", VA = "0x18080A8D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B03C token=0x600B03C RVA=0x80A8D0"); }
    }

    [Token(Token = "0x17001A40")]
    public BotSecondWeaponData SecondWeaponData
    {
        [Token(Token = "0x600B03D")]
        [Address(RVA = "0x80A930", Offset = "0x809330", VA = "0x18080A930")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B03D nativeRVA=0x80A930.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SecondWeaponData__BackingField;
        }
        [Token(Token = "0x600B03E")]
        [Address(RVA = "0x80A940", Offset = "0x809340", VA = "0x18080A940")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B03E token=0x600B03E RVA=0x80A940"); }
    }

    [Token(Token = "0x17001A41")]
    public BotMedecine Medecine
    {
        [Token(Token = "0x600B03F")]
        [Address(RVA = "0x80A9A0", Offset = "0x8093A0", VA = "0x18080A9A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B03F nativeRVA=0x80A9A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Medecine__BackingField;
        }
        [Token(Token = "0x600B040")]
        [Address(RVA = "0x80A9B0", Offset = "0x8093B0", VA = "0x18080A9B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B040 token=0x600B040 RVA=0x80A9B0"); }
    }

    [Token(Token = "0x17001A42")]
    public RecoilData RecoilData
    {
        [Token(Token = "0x600B041")]
        [Address(RVA = "0x80AA10", Offset = "0x809410", VA = "0x18080AA10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B041 nativeRVA=0x80AA10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RecoilData__BackingField;
        }
        [Token(Token = "0x600B042")]
        [Address(RVA = "0x80AA20", Offset = "0x809420", VA = "0x18080AA20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B042 token=0x600B042 RVA=0x80AA20"); }
    }

    [Token(Token = "0x17001A43")]
    public BotCallForHelp CallForHelp
    {
        [Token(Token = "0x600B043")]
        [Address(RVA = "0x80AA80", Offset = "0x809480", VA = "0x18080AA80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B043 nativeRVA=0x80AA80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CallForHelp__BackingField;
        }
        [Token(Token = "0x600B044")]
        [Address(RVA = "0x80AA90", Offset = "0x809490", VA = "0x18080AA90")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B044 token=0x600B044 RVA=0x80AA90"); }
    }

    [Token(Token = "0x17001A44")]
    public BotCalledData CalledData
    {
        [Token(Token = "0x600B045")]
        [Address(RVA = "0x80AAF0", Offset = "0x8094F0", VA = "0x18080AAF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B045 nativeRVA=0x80AAF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CalledData__BackingField;
        }
        [Token(Token = "0x600B046")]
        [Address(RVA = "0x80AB00", Offset = "0x809500", VA = "0x18080AB00")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B046 token=0x600B046 RVA=0x80AB00"); }
    }

    [Token(Token = "0x17001A45")]
    public BotAmbushData Ambush
    {
        [Token(Token = "0x600B047")]
        [Address(RVA = "0x80AB60", Offset = "0x809560", VA = "0x18080AB60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B047 nativeRVA=0x80AB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Ambush__BackingField;
        }
        [Token(Token = "0x600B048")]
        [Address(RVA = "0x80AB70", Offset = "0x809570", VA = "0x18080AB70")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B048 token=0x600B048 RVA=0x80AB70"); }
    }

    [Token(Token = "0x17001A46")]
    public BotFriendlyTilt FriendlyTilt
    {
        [Token(Token = "0x600B049")]
        [Address(RVA = "0x80ABD0", Offset = "0x8095D0", VA = "0x18080ABD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B049 nativeRVA=0x80ABD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FriendlyTilt__BackingField;
        }
        [Token(Token = "0x600B04A")]
        [Address(RVA = "0x80ABE0", Offset = "0x8095E0", VA = "0x18080ABE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B04A token=0x600B04A RVA=0x80ABE0"); }
    }

    [Token(Token = "0x17001A47")]
    public BotLootOpener LootOpener
    {
        [Token(Token = "0x600B04B")]
        [Address(RVA = "0x80AC40", Offset = "0x809640", VA = "0x18080AC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B04B nativeRVA=0x80AC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LootOpener__BackingField;
        }
        [Token(Token = "0x600B04C")]
        [Address(RVA = "0x80AC50", Offset = "0x809650", VA = "0x18080AC50")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B04C token=0x600B04C RVA=0x80AC50"); }
    }

    [Token(Token = "0x17001A48")]
    public BotCoversData Covers
    {
        [Token(Token = "0x600B04D")]
        [Address(RVA = "0x80ACB0", Offset = "0x8096B0", VA = "0x18080ACB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B04D nativeRVA=0x80ACB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Covers__BackingField;
        }
        [Token(Token = "0x600B04E")]
        [Address(RVA = "0x80ACC0", Offset = "0x8096C0", VA = "0x18080ACC0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B04E token=0x600B04E RVA=0x80ACC0"); }
    }

    [Token(Token = "0x17001A49")]
    public BotWeaponManager WeaponManager
    {
        [Token(Token = "0x600B04F")]
        [Address(RVA = "0x80AD20", Offset = "0x809720", VA = "0x18080AD20", Slot = "69")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B04F nativeRVA=0x80AD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WeaponManager__BackingField;
        }
        [Token(Token = "0x600B050")]
        [Address(RVA = "0x80AD30", Offset = "0x809730", VA = "0x18080AD30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B050 token=0x600B050 RVA=0x80AD30"); }
    }

    [Token(Token = "0x17001A4A")]
    public BotTacticData Tactic
    {
        [Token(Token = "0x600B051")]
        [Address(RVA = "0x80AD90", Offset = "0x809790", VA = "0x18080AD90", Slot = "82")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B051 nativeRVA=0x80AD90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Tactic__BackingField;
        }
        [Token(Token = "0x600B052")]
        [Address(RVA = "0x80ADA0", Offset = "0x8097A0", VA = "0x18080ADA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B052 token=0x600B052 RVA=0x80ADA0"); }
    }

    [Token(Token = "0x17001A4B")]
    public BotDoorOpener DoorOpener
    {
        [Token(Token = "0x600B053")]
        [Address(RVA = "0x80AE00", Offset = "0x809800", VA = "0x18080AE00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B053 nativeRVA=0x80AE00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DoorOpener__BackingField;
        }
        [Token(Token = "0x600B054")]
        [Address(RVA = "0x80AE10", Offset = "0x809810", VA = "0x18080AE10")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B054 token=0x600B054 RVA=0x80AE10"); }
    }

    [Token(Token = "0x17001A4C")]
    public BotGesture Gesture
    {
        [Token(Token = "0x600B055")]
        [Address(RVA = "0x80AE70", Offset = "0x809870", VA = "0x18080AE70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B055 nativeRVA=0x80AE70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Gesture__BackingField;
        }
        [Token(Token = "0x600B056")]
        [Address(RVA = "0x80AE80", Offset = "0x809880", VA = "0x18080AE80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B056 token=0x600B056 RVA=0x80AE80"); }
    }

    [Token(Token = "0x17001A4D")]
    public BotDangerArea DangerArea
    {
        [Token(Token = "0x600B057")]
        [Address(RVA = "0x80AEE0", Offset = "0x8098E0", VA = "0x18080AEE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B057 nativeRVA=0x80AEE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DangerArea__BackingField;
        }
        [Token(Token = "0x600B058")]
        [Address(RVA = "0x80AEF0", Offset = "0x8098F0", VA = "0x18080AEF0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B058 token=0x600B058 RVA=0x80AEF0"); }
    }

    [Token(Token = "0x17001A4E")]
    public BotAssaultDangerArea AssaultDangerArea
    {
        [Token(Token = "0x600B059")]
        [Address(RVA = "0x80AF50", Offset = "0x809950", VA = "0x18080AF50", Slot = "67")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B059 nativeRVA=0x80AF50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AssaultDangerArea__BackingField;
        }
        [Token(Token = "0x600B05A")]
        [Address(RVA = "0x80AF60", Offset = "0x809960", VA = "0x18080AF60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B05A token=0x600B05A RVA=0x80AF60"); }
    }

    [Token(Token = "0x17001A4F")]
    public BotReceiver Receiver
    {
        [Token(Token = "0x600B05B")]
        [Address(RVA = "0x80AFC0", Offset = "0x8099C0", VA = "0x18080AFC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B05B nativeRVA=0x80AFC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Receiver__BackingField;
        }
        [Token(Token = "0x600B05C")]
        [Address(RVA = "0x80AFD0", Offset = "0x8099D0", VA = "0x18080AFD0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B05C token=0x600B05C RVA=0x80AFD0"); }
    }

    [Token(Token = "0x17001A50")]
    public BotItemTaker ItemTaker
    {
        [Token(Token = "0x600B05D")]
        [Address(RVA = "0x80B030", Offset = "0x809A30", VA = "0x18080B030", Slot = "72")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B05D nativeRVA=0x80B030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemTaker__BackingField;
        }
        [Token(Token = "0x600B05E")]
        [Address(RVA = "0x80B040", Offset = "0x809A40", VA = "0x18080B040")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B05E token=0x600B05E RVA=0x80B040"); }
    }

    [Token(Token = "0x17001A51")]
    public BotExternalItemsController ExternalItemsController
    {
        [Token(Token = "0x600B05F")]
        [Address(RVA = "0x80B0A0", Offset = "0x809AA0", VA = "0x18080B0A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B05F nativeRVA=0x80B0A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExternalItemsController__BackingField;
        }
        [Token(Token = "0x600B060")]
        [Address(RVA = "0x80B0B0", Offset = "0x809AB0", VA = "0x18080B0B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B060 token=0x600B060 RVA=0x80B0B0"); }
    }

    [Token(Token = "0x17001A52")]
    public BotItemDropper ItemDropper
    {
        [Token(Token = "0x600B061")]
        [Address(RVA = "0x80B110", Offset = "0x809B10", VA = "0x18080B110")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B061 nativeRVA=0x80B110.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemDropper__BackingField;
        }
        [Token(Token = "0x600B062")]
        [Address(RVA = "0x80B120", Offset = "0x809B20", VA = "0x18080B120")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B062 token=0x600B062 RVA=0x80B120"); }
    }

    [Token(Token = "0x17001A53")]
    public BotSearchData SearchData
    {
        [Token(Token = "0x600B063")]
        [Address(RVA = "0x80B180", Offset = "0x809B80", VA = "0x18080B180")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B063 nativeRVA=0x80B180.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SearchData__BackingField;
        }
        [Token(Token = "0x600B064")]
        [Address(RVA = "0x80B190", Offset = "0x809B90", VA = "0x18080B190")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B064 token=0x600B064 RVA=0x80B190"); }
    }

    [Token(Token = "0x17001A54")]
    public BotPersonalStats BotPersonalStats
    {
        [Token(Token = "0x600B065")]
        [Address(RVA = "0x80B1F0", Offset = "0x809BF0", VA = "0x18080B1F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B065 nativeRVA=0x80B1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotPersonalStats__BackingField;
        }
        [Token(Token = "0x600B066")]
        [Address(RVA = "0x80B200", Offset = "0x809C00", VA = "0x18080B200")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B066 token=0x600B066 RVA=0x80B200"); }
    }

    [Token(Token = "0x17001A55")]
    public BotShootFromPlace ShootFromPlace
    {
        [Token(Token = "0x600B067")]
        [Address(RVA = "0x80B260", Offset = "0x809C60", VA = "0x18080B260")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B067 nativeRVA=0x80B260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShootFromPlace__BackingField;
        }
        [Token(Token = "0x600B068")]
        [Address(RVA = "0x80B270", Offset = "0x809C70", VA = "0x18080B270")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B068 token=0x600B068 RVA=0x80B270"); }
    }

    [Token(Token = "0x17001A56")]
    public BotWarnData WarnData
    {
        [Token(Token = "0x600B069")]
        [Address(RVA = "0x80B2D0", Offset = "0x809CD0", VA = "0x18080B2D0", Slot = "88")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B069 nativeRVA=0x80B2D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WarnData__BackingField;
        }
        [Token(Token = "0x600B06A")]
        [Address(RVA = "0x80B2E0", Offset = "0x809CE0", VA = "0x18080B2E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B06A token=0x600B06A RVA=0x80B2E0"); }
    }

    [Token(Token = "0x17001A57")]
    public BotZoneMigration BotZoneMigration
    {
        [Token(Token = "0x600B06B")]
        [Address(RVA = "0x80B340", Offset = "0x809D40", VA = "0x18080B340")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B06B nativeRVA=0x80B340.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotZoneMigration__BackingField;
        }
        [Token(Token = "0x600B06C")]
        [Address(RVA = "0x80B350", Offset = "0x809D50", VA = "0x18080B350")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B06C token=0x600B06C RVA=0x80B350"); }
    }

    [Token(Token = "0x17001A58")]
    public BotHearingSensor HearingSensor
    {
        [Token(Token = "0x600B06D")]
        [Address(RVA = "0x80B3B0", Offset = "0x809DB0", VA = "0x18080B3B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B06D nativeRVA=0x80B3B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HearingSensor__BackingField;
        }
        [Token(Token = "0x600B06E")]
        [Address(RVA = "0x80B3C0", Offset = "0x809DC0", VA = "0x18080B3C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B06E token=0x600B06E RVA=0x80B3C0"); }
    }

    [Token(Token = "0x17001A59")]
    public BotRequestController BotRequestController
    {
        [Token(Token = "0x600B06F")]
        [Address(RVA = "0x80B420", Offset = "0x809E20", VA = "0x18080B420", Slot = "74")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B06F nativeRVA=0x80B420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotRequestController__BackingField;
        }
        [Token(Token = "0x600B070")]
        [Address(RVA = "0x80B430", Offset = "0x809E30", VA = "0x18080B430")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B070 token=0x600B070 RVA=0x80B430"); }
    }

    [Token(Token = "0x17001A5A")]
    public BotsController BotsController
    {
        [Token(Token = "0x600B071")]
        [Address(RVA = "0x80B490", Offset = "0x809E90", VA = "0x18080B490")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B071 nativeRVA=0x80B490.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotsController__BackingField;
        }
        [Token(Token = "0x600B072")]
        [Address(RVA = "0x80B4A0", Offset = "0x809EA0", VA = "0x18080B4A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B072 token=0x600B072 RVA=0x80B4A0"); }
    }

    [Token(Token = "0x17001A5B")]
    public BifacialTransform MyHead
    {
        [Token(Token = "0x600B073")]
        [Address(RVA = "0x80B500", Offset = "0x809F00", VA = "0x18080B500")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B073 nativeRVA=0x80B500.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MyHead__BackingField;
        }
        [Token(Token = "0x600B074")]
        [Address(RVA = "0x7DE7E0", Offset = "0x7DD1E0", VA = "0x1807DE7E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B074 token=0x600B074 RVA=0x7DE7E0"); }
    }

    [Token(Token = "0x17001A5C")]
    public DecisionQueue DecisionQueue
    {
        [Token(Token = "0x600B075")]
        [Address(RVA = "0x80B510", Offset = "0x809F10", VA = "0x18080B510")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B075 nativeRVA=0x80B510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DecisionQueue__BackingField;
        }
        [Token(Token = "0x600B076")]
        [Address(RVA = "0x80B520", Offset = "0x809F20", VA = "0x18080B520")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B076 token=0x600B076 RVA=0x80B520"); }
    }

    [Token(Token = "0x17001A5D")]
    public BotGameEventsData GameEventsData
    {
        [Token(Token = "0x600B077")]
        [Address(RVA = "0x80B580", Offset = "0x809F80", VA = "0x18080B580", Slot = "77")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B077 nativeRVA=0x80B580.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameEventsData__BackingField;
        }
        [Token(Token = "0x600B078")]
        [Address(RVA = "0x80B590", Offset = "0x809F90", VA = "0x18080B590")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B078 token=0x600B078 RVA=0x80B590"); }
    }

    [Token(Token = "0x17001A5E")]
    public AICorePoint StartCorePoint
    {
        [Token(Token = "0x600B079")]
        [Address(RVA = "0x80B5F0", Offset = "0x809FF0", VA = "0x18080B5F0", Slot = "87")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B079 nativeRVA=0x80B5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StartCorePoint__BackingField;
        }
        [Token(Token = "0x600B07A")]
        [Address(RVA = "0x80B600", Offset = "0x80A000", VA = "0x18080B600")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B07A token=0x600B07A RVA=0x80B600"); }
    }

    [Token(Token = "0x17001A5F")]
    public GameDateTime GameDateTime
    {
        [Token(Token = "0x600B07B")]
        [Address(RVA = "0x80B660", Offset = "0x80A060", VA = "0x18080B660")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B07B nativeRVA=0x80B660.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GameDateTime__BackingField;
        }
        [Token(Token = "0x600B07C")]
        [Address(RVA = "0x80B670", Offset = "0x80A070", VA = "0x18080B670")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B07C token=0x600B07C RVA=0x80B670"); }
    }

    [Token(Token = "0x17001A60")]
    public Vector2 Lean
    {
        [Token(Token = "0x600B07D")]
        [Address(RVA = "0x80B6D0", Offset = "0x80A0D0", VA = "0x18080B6D0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B07D token=0x600B07D RVA=0x80B6D0"); }
        [Token(Token = "0x600B07E")]
        [Address(RVA = "0x80B6F0", Offset = "0x80A0F0", VA = "0x18080B6F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B07E token=0x600B07E RVA=0x80B6F0"); }
    }

    [Token(Token = "0x17001A61")]
    public Vector3? Destination
    {
        [Token(Token = "0x600B07F")]
        [Address(RVA = "0x80B700", Offset = "0x80A100", VA = "0x18080B700")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B07F token=0x600B07F RVA=0x80B700"); }
    }

    [Token(Token = "0x17001A62")]
    public BotAttackManager BotAttackManager
    {
        [Token(Token = "0x600B080")]
        [Address(RVA = "0x80B760", Offset = "0x80A160", VA = "0x18080B760")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B080 nativeRVA=0x80B760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotAttackManager__BackingField;
        }
        [Token(Token = "0x600B081")]
        [Address(RVA = "0x80B770", Offset = "0x80A170", VA = "0x18080B770")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B081 token=0x600B081 RVA=0x80B770"); }
    }

    [Token(Token = "0x17001A63")]
    public BotMover Mover
    {
        [Token(Token = "0x600B082")]
        [Address(RVA = "0x80B7D0", Offset = "0x80A1D0", VA = "0x18080B7D0", Slot = "70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B082 nativeRVA=0x80B7D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Mover__BackingField;
        }
        [Token(Token = "0x600B083")]
        [Address(RVA = "0x80B7E0", Offset = "0x80A1E0", VA = "0x18080B7E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B083 token=0x600B083 RVA=0x80B7E0"); }
    }

    [Token(Token = "0x17001A64")]
    public BotTalk BotTalk
    {
        [Token(Token = "0x600B084")]
        [Address(RVA = "0x80B840", Offset = "0x80A240", VA = "0x18080B840", Slot = "75")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B084 nativeRVA=0x80B840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotTalk__BackingField;
        }
        [Token(Token = "0x600B085")]
        [Address(RVA = "0x80B850", Offset = "0x80A250", VA = "0x18080B850")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B085 token=0x600B085 RVA=0x80B850"); }
    }

    [Token(Token = "0x17001A65")]
    public IGetProfileData SpawnProfileData
    {
        [Token(Token = "0x600B086")]
        [Address(RVA = "0x80B8B0", Offset = "0x80A2B0", VA = "0x18080B8B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B086 nativeRVA=0x80B8B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpawnProfileData__BackingField;
        }
        [Token(Token = "0x600B087")]
        [Address(RVA = "0x80B8C0", Offset = "0x80A2C0", VA = "0x18080B8C0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B087 token=0x600B087 RVA=0x80B8C0"); }
    }

    [Token(Token = "0x17001A66")]
    public AITaskManager AITaskManager
    {
        [Token(Token = "0x600B088")]
        [Address(RVA = "0x80B920", Offset = "0x80A320", VA = "0x18080B920", Slot = "73")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B088 token=0x600B088 RVA=0x80B920"); }
    }

    [Token(Token = "0x17001A67")]
    public BotsGroup BotsGroup
    {
        [Token(Token = "0x600B08B")]
        [Address(RVA = "0x80BB80", Offset = "0x80A580", VA = "0x18080BB80", Slot = "63")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B08B nativeRVA=0x80BB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotsGroup__BackingField;
        }
        [Token(Token = "0x600B08C")]
        [Address(RVA = "0x80BB90", Offset = "0x80A590", VA = "0x18080BB90")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B08C token=0x600B08C RVA=0x80BB90"); }
    }

    [Token(Token = "0x17001A68")]
    public EBotState BotState
    {
        [Token(Token = "0x600B08D")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0", Slot = "71")]
        get
        {
            // Reimplemented token=0x0600B08D nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._botState;
        }
        [Token(Token = "0x600B08E")]
        [Address(RVA = "0x80BBF0", Offset = "0x80A5F0", VA = "0x18080BBF0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B08E token=0x600B08E RVA=0x80BBF0"); }
    }

    [Token(Token = "0x17001A69")]
    public BifacialTransform Fireport
    {
        [Token(Token = "0x600B08F")]
        [Address(RVA = "0x80BC20", Offset = "0x80A620", VA = "0x18080BC20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B08F token=0x600B08F RVA=0x80BC20"); }
    }

    [Token(Token = "0x17001A6A")]
    public bool CanSprintPlayer
    {
        [Token(Token = "0x600B090")]
        [Address(RVA = "0x80BCE0", Offset = "0x80A6E0", VA = "0x18080BCE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B090 token=0x600B090 RVA=0x80BCE0"); }
    }

    [Token(Token = "0x17001A6B")]
    [Obsolete("Use Player.Transform instead!", true)]
    public new Transform transform
    {
        [Token(Token = "0x600B091")]
        [Address(RVA = "0x80BD20", Offset = "0x80A720", VA = "0x18080BD20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B091 token=0x600B091 RVA=0x80BD20"); }
    }

    [Token(Token = "0x17001A6C")]
    public PatrollingData PatrollingData
    {
        [Token(Token = "0x600B092")]
        [Address(RVA = "0x80BD30", Offset = "0x80A730", VA = "0x18080BD30", Slot = "64")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B092 nativeRVA=0x80BD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PatrollingData__BackingField;
        }
        [Token(Token = "0x600B093")]
        [Address(RVA = "0x80BD40", Offset = "0x80A740", VA = "0x18080BD40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B093 token=0x600B093 RVA=0x80BD40"); }
    }

    [Token(Token = "0x17001A6D")]
    public Vector3 Position
    {
        [Token(Token = "0x600B094")]
        [Address(RVA = "0x80BDA0", Offset = "0x80A7A0", VA = "0x18080BDA0", Slot = "60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B094 token=0x600B094 RVA=0x80BDA0"); }
    }

    [Token(Token = "0x17001A6E")]
    public string GroupId
    {
        [Token(Token = "0x600B095")]
        [Address(RVA = "0x80BE00", Offset = "0x80A800", VA = "0x18080BE00", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B095 token=0x600B095 RVA=0x80BE00"); }
    }

    [Token(Token = "0x17001A6F")]
    public string TeamId
    {
        [Token(Token = "0x600B096")]
        [Address(RVA = "0x80BE40", Offset = "0x80A840", VA = "0x18080BE40", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B096 token=0x600B096 RVA=0x80BE40"); }
    }

    [Token(Token = "0x17001A70")]
    public string Infiltration
    {
        [Token(Token = "0x600B097")]
        [Address(RVA = "0x80BE80", Offset = "0x80A880", VA = "0x18080BE80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B097 token=0x600B097 RVA=0x80BE80"); }
    }

    [Token(Token = "0x17001A71")]
    public string AccountId
    {
        [Token(Token = "0x600B098")]
        [Address(RVA = "0x80BEC0", Offset = "0x80A8C0", VA = "0x18080BEC0", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B098 token=0x600B098 RVA=0x80BEC0"); }
    }

    [Token(Token = "0x17001A72")]
    public string ProfileId
    {
        [Token(Token = "0x600B099")]
        [Address(RVA = "0x80BEF0", Offset = "0x80A8F0", VA = "0x18080BEF0", Slot = "19")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B099 nativeRVA=0x80BEF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProfileId__BackingField;
        }
        [Token(Token = "0x600B09A")]
        [Address(RVA = "0x80BF00", Offset = "0x80A900", VA = "0x18080BF00")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B09A token=0x600B09A RVA=0x80BF00"); }
    }

    [Token(Token = "0x17001A73")]
    public int Id
    {
        [Token(Token = "0x600B09B")]
        [Address(RVA = "0x80BF60", Offset = "0x80A960", VA = "0x18080BF60", Slot = "56")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B09B nativeRVA=0x80BF60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
        [Token(Token = "0x600B09C")]
        [Address(RVA = "0x80BF70", Offset = "0x80A970", VA = "0x18080BF70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B09C nativeRVA=0x80BF70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Id__BackingField = value;
        }
    }

    [Token(Token = "0x17001A74")]
    public EPlayerSide Side
    {
        [Token(Token = "0x600B09D")]
        [Address(RVA = "0x80BF80", Offset = "0x80A980", VA = "0x18080BF80", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B09D token=0x600B09D RVA=0x80BF80"); }
    }

    [Token(Token = "0x17001A75")]
    public BifacialTransform Transform
    {
        [Token(Token = "0x600B09E")]
        [Address(RVA = "0x80BFC0", Offset = "0x80A9C0", VA = "0x18080BFC0", Slot = "83")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B09E token=0x600B09E RVA=0x80BFC0"); }
    }

    [Token(Token = "0x17001A76")]
    public BifacialTransform WeaponRoot
    {
        [Token(Token = "0x600B09F")]
        [Address(RVA = "0x80BFF0", Offset = "0x80A9F0", VA = "0x18080BFF0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B09F token=0x600B09F RVA=0x80BFF0"); }
    }

    [Token(Token = "0x17001A77")]
    public IHealthController HealthController
    {
        [Token(Token = "0x600B0A0")]
        [Address(RVA = "0x80C020", Offset = "0x80AA20", VA = "0x18080C020", Slot = "79")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0A0 token=0x600B0A0 RVA=0x80C020"); }
    }

    [Token(Token = "0x17001A78")]
    public PlayerBones PlayerBones
    {
        [Token(Token = "0x600B0A1")]
        [Address(RVA = "0x80C050", Offset = "0x80AA50", VA = "0x18080C050", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0A1 token=0x600B0A1 RVA=0x80C050"); }
    }

    [Token(Token = "0x17001A79")]
    public Profile Profile
    {
        [Token(Token = "0x600B0A2")]
        [Address(RVA = "0x80C080", Offset = "0x80AA80", VA = "0x18080C080", Slot = "61")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0A2 token=0x600B0A2 RVA=0x80C080"); }
    }

    [Token(Token = "0x17001A7A")]
    public InventoryController InventoryController
    {
        [Token(Token = "0x600B0A3")]
        [Address(RVA = "0x80C0B0", Offset = "0x80AAB0", VA = "0x18080C0B0", Slot = "21")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0A3 token=0x600B0A3 RVA=0x80C0B0"); }
    }

    [Token(Token = "0x17001A7B")]
    public IPlayerSearchController SearchController
    {
        [Token(Token = "0x600B0A4")]
        [Address(RVA = "0x80C0E0", Offset = "0x80AAE0", VA = "0x18080C0E0", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0A4 token=0x600B0A4 RVA=0x80C0E0"); }
    }

    [Token(Token = "0x17001A7C")]
    public BotZone SpawnBotZone
    {
        [Token(Token = "0x600B0A5")]
        [Address(RVA = "0x80C120", Offset = "0x80AB20", VA = "0x18080C120")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B0A5 nativeRVA=0x80C120.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpawnBotZone__BackingField;
        }
        [Token(Token = "0x600B0A6")]
        [Address(RVA = "0x80C130", Offset = "0x80AB30", VA = "0x18080C130")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0A6 token=0x600B0A6 RVA=0x80C130"); }
    }

    [Token(Token = "0x17001A7D")]
    public PlayerRecorderController RecorderController
    {
        [Token(Token = "0x600B0A7")]
        [Address(RVA = "0x80C190", Offset = "0x80AB90", VA = "0x18080C190", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0A7 token=0x600B0A7 RVA=0x80C190"); }
    }

    [Token(Token = "0x17001A7E")]
    public Player GetPlayer
    {
        [Token(Token = "0x600B0A8")]
        [Address(RVA = "0x80C1C0", Offset = "0x80ABC0", VA = "0x18080C1C0", Slot = "66")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B0A8 nativeRVA=0x80C1C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GetPlayer__BackingField;
        }
        [Token(Token = "0x600B0A9")]
        [Address(RVA = "0x80C1D0", Offset = "0x80ABD0", VA = "0x18080C1D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0A9 token=0x600B0A9 RVA=0x80C1D0"); }
    }

    [Token(Token = "0x17001A7F")]
    public IAIData AIData
    {
        [Token(Token = "0x600B0AA")]
        [Address(RVA = "0x80C230", Offset = "0x80AC30", VA = "0x18080C230", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0AA token=0x600B0AA RVA=0x80C230"); }
    }

    [Token(Token = "0x17001A80")]
    public bool IsAI
    {
        [Token(Token = "0x600B0AB")]
        [Address(RVA = "0x80C260", Offset = "0x80AC60", VA = "0x18080C260", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0AB token=0x600B0AB RVA=0x80C260"); }
    }

    [Token(Token = "0x17001A81")]
    public bool IsInBufferZone
    {
        [Token(Token = "0x600B0B2")]
        [Address(RVA = "0x80C570", Offset = "0x80AF70", VA = "0x18080C570", Slot = "35")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B0B2 nativeRVA=0x80C570.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInBufferZone__BackingField;
        }
        [Token(Token = "0x600B0B3")]
        [Address(RVA = "0x80C580", Offset = "0x80AF80", VA = "0x18080C580", Slot = "36")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600B0B3 nativeRVA=0x80C580.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInBufferZone__BackingField = value;
        }
    }

    [Token(Token = "0x17001A82")]
    public EPlayerBtrState BtrState
    {
        [Token(Token = "0x600B0B4")]
        [Address(RVA = "0x80C590", Offset = "0x80AF90", VA = "0x18080C590", Slot = "37")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B0B4 nativeRVA=0x80C590.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BtrState__BackingField;
        }
        [Token(Token = "0x600B0B5")]
        [Address(RVA = "0x80C5A0", Offset = "0x80AFA0", VA = "0x18080C5A0", Slot = "38")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600B0B5 nativeRVA=0x80C5A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BtrState__BackingField = value;
        }
    }

    [Token(Token = "0x17001A83")]
    public bool StateIsSuitableForHandInput
    {
        [Token(Token = "0x600B0B6")]
        [Address(RVA = "0x80C5B0", Offset = "0x80AFB0", VA = "0x18080C5B0", Slot = "39")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0B6 token=0x600B0B6 RVA=0x80C5B0"); }
    }

    [Token(Token = "0x17001A84")]
    public Vector2 Rotation
    {
        [Token(Token = "0x600B0BB")]
        [Address(RVA = "0x80C670", Offset = "0x80B070", VA = "0x18080C670", Slot = "44")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0BB token=0x600B0BB RVA=0x80C670"); }
    }

    [Token(Token = "0x17001A85")]
    public Vector3 Velocity
    {
        [Token(Token = "0x600B0BD")]
        [Address(RVA = "0x80C6F0", Offset = "0x80B0F0", VA = "0x18080C6F0", Slot = "46")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0BD token=0x600B0BD RVA=0x80C6F0"); }
    }

    [Token(Token = "0x17001A86")]
    public byte ChannelIndex
    {
        [Token(Token = "0x600B0BE")]
        [Address(RVA = "0x80C790", Offset = "0x80B190", VA = "0x18080C790")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B0BE nativeRVA=0x80C790.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ChannelIndex__BackingField;
        }
    }

    [Token(Token = "0x17001A87")]
    public bool IsYourPlayer
    {
        [Token(Token = "0x600B0BF")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "26")]
        get
        {
            // Reimplemented token=0x0600B0BF nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17001A88")]
    public ICharacterController CharacterController
    {
        [Token(Token = "0x600B0C0")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "28")]
        get
        {
            // Reimplemented token=0x0600B0C0 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x17001A89")]
    public PlayerBody PlayerBody
    {
        [Token(Token = "0x600B0C1")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "27")]
        get
        {
            // Reimplemented token=0x0600B0C1 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x17001A8A")]
    public PlayerLoyaltyData Loyalty
    {
        [Token(Token = "0x600B0C2")]
        [Address(RVA = "0x80C7A0", Offset = "0x80B1A0", VA = "0x18080C7A0", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0C2 token=0x600B0C2 RVA=0x80C7A0"); }
    }

    [Token(Token = "0x17001A8B")]
    public Dictionary<BodyPartType, EnemyPart> MainParts
    {
        [Token(Token = "0x600B0C3")]
        [Address(RVA = "0x80C7D0", Offset = "0x80B1D0", VA = "0x18080C7D0", Slot = "18")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0C3 token=0x600B0C3 RVA=0x80C7D0"); }
    }

    [Token(Token = "0x17001A8C")]
    public Vector3 LookDirection
    {
        [Token(Token = "0x600B0C4")]
        [Address(RVA = "0x80C800", Offset = "0x80B200", VA = "0x18080C800", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0C4 token=0x600B0C4 RVA=0x80C800"); }
    }

    [Token(Token = "0x17001A8D")]
    public bool IsDead
    {
        [Token(Token = "0x600B0C5")]
        [Address(RVA = "0x80C840", Offset = "0x80B240", VA = "0x18080C840", Slot = "62")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B0C5 nativeRVA=0x80C840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsDead__BackingField;
        }
        [Token(Token = "0x600B0C6")]
        [Address(RVA = "0x80C850", Offset = "0x80B250", VA = "0x18080C850")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600B0C6 nativeRVA=0x80C850.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsDead__BackingField = value;
        }
    }

    [Token(Token = "0x17001A8E")]
    public bool HasPathAndNotComplete
    {
        [Token(Token = "0x600B0C7")]
        [Address(RVA = "0x80C860", Offset = "0x80B260", VA = "0x18080C860", Slot = "89")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0C7 token=0x600B0C7 RVA=0x80C860"); }
    }

    [Token(Token = "0x17001A8F")]
    public Player.EUpdateMode ArmsUpdateMode
    {
        [Token(Token = "0x600B0C8")]
        [Address(RVA = "0x80C8B0", Offset = "0x80B2B0", VA = "0x18080C8B0", Slot = "49")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0C8 token=0x600B0C8 RVA=0x80C8B0"); }
    }

    [Token(Token = "0x17001A90")]
    public EUpdateQueue ArmsUpdateQueue
    {
        [Token(Token = "0x600B0C9")]
        [Address(RVA = "0x80C8E0", Offset = "0x80B2E0", VA = "0x18080C8E0", Slot = "50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0C9 token=0x600B0C9 RVA=0x80C8E0"); }
    }

    [Token(Token = "0x17001A91")]
    public ECameraType VisibleToCameraType
    {
        [Token(Token = "0x600B0CA")]
        [Address(RVA = "0x80C910", Offset = "0x80B310", VA = "0x18080C910", Slot = "51")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B0CA nativeRVA=0x80C910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VisibleToCameraType__BackingField;
        }
    }

    [Token(Token = "0x17001A92")]
    public bool IsVisibleToCamera
    {
        [Token(Token = "0x600B0CB")]
        [Address(RVA = "0x80C920", Offset = "0x80B320", VA = "0x18080C920", Slot = "52")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B0CB nativeRVA=0x80C920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsVisibleToCamera__BackingField;
        }
    }

    [Token(Token = "0x140001D8")]
    public event Action<EBotState> OnBotStateChange
    {
        [Token(Token = "0x600B089")]
        [Address(RVA = "0x80B940", Offset = "0x80A340", VA = "0x18080B940")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B089 token=0x600B089 RVA=0x80B940"); }
        [Token(Token = "0x600B08A")]
        [Address(RVA = "0x80BA60", Offset = "0x80A460", VA = "0x18080BA60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B08A token=0x600B08A RVA=0x80BA60"); }
    }

    [Token(Token = "0x140001D9")]
    public event Action<IPlayer> OnIPlayerDeadOrUnspawn
    {
        [Token(Token = "0x600B0B0")]
        [Address(RVA = "0x80C330", Offset = "0x80AD30", VA = "0x18080C330", Slot = "33")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0B0 token=0x600B0B0 RVA=0x80C330"); }
        [Token(Token = "0x600B0B1")]
        [Address(RVA = "0x80C450", Offset = "0x80AE50", VA = "0x18080C450", Slot = "34")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0B1 token=0x600B0B1 RVA=0x80C450"); }
    }

    [Token(Token = "0x600B0AC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "29")]
    public void OnDeserializeFromServer(byte channelId, IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0AC token=0x600B0AC RVA=0x6C2000");
    }

    [Token(Token = "0x600B0AD")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "30")]
    public RadioTransmitterRecodableComponent FindRadioTransmitter()
    {
        // Reimplemented token=0x0600B0AD nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x600B0AE")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "31")]
    public CultistAmulet FindCultistAmulet()
    {
        // Reimplemented token=0x0600B0AE nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x600B0AF")]
    [Address(RVA = "0x80C2D0", Offset = "0x80ACD0", VA = "0x18080C2D0", Slot = "32")]
    public bool HasMarkOfUnknown(out MarkOfUnknown markOfUnknown)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0AF token=0x600B0AF RVA=0x80C2D0");
    }

    [Token(Token = "0x600B0B7")]
    [Address(RVA = "0x80C5E0", Offset = "0x80AFE0", VA = "0x18080C5E0", Slot = "40")]
    public void SetInteractInHands(EInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0B7 token=0x600B0B7 RVA=0x80C5E0");
    }

    [Token(Token = "0x600B0B8")]
    [Address(RVA = "0x80C610", Offset = "0x80B010", VA = "0x18080C610", Slot = "41")]
    public void PlantItemLocalOnly(Item item, string zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0B8 token=0x600B0B8 RVA=0x80C610");
    }

    [Token(Token = "0x600B0B9")]
    [Address(RVA = "0x80C640", Offset = "0x80B040", VA = "0x18080C640", Slot = "42")]
    public void UpdateInteractionCast()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0B9 token=0x600B0B9 RVA=0x80C640");
    }

    [Token(Token = "0x600B0BA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "43")]
    public void HandleFlareSuccessEvent(Vector3 position, AmmoTemplate ammoTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0BA token=0x600B0BA RVA=0x6C2000");
    }

    [Token(Token = "0x600B0BC")]
    [Address(RVA = "0x80C6A0", Offset = "0x80B0A0", VA = "0x18080C6A0", Slot = "45")]
    public Vector3 PlayerColliderPointOnCenterAxis(float relativeHeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0BC token=0x600B0BC RVA=0x80C6A0");
    }

    [Token(Token = "0x600B0CC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SayGroupAboutEnemy(IPlayer person, [Optional] Vector3? partPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0CC token=0x600B0CC RVA=0x6C2000");
    }

    [Token(Token = "0x600B0CD")]
    [Address(RVA = "0x80C930", Offset = "0x80B330", VA = "0x18080C930")]
    public void GoToPoint(CustomNavigationPoint targetPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0CD token=0x600B0CD RVA=0x80C930");
    }

    [Token(Token = "0x600B0CE")]
    [Address(RVA = "0x80C960", Offset = "0x80B360", VA = "0x18080C960")]
    public static BotOwner Create(
        Player player,
        GameObject behaviourTreePrefab,
        GameDateTime gameDataTime,
        BotsController botsController,
        bool isLocalGame,
        AICorePoint corePointId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0CE token=0x600B0CE RVA=0x80C960");
    }

    [Token(Token = "0x600B0CF")]
    [Address(RVA = "0x80FF80", Offset = "0x80E980", VA = "0x18080FF80")]
    public void PreActivate(BotZone zone, GameDateTime time, BotsGroup group, AICoversData covers, bool autoActivate = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0CF token=0x600B0CF RVA=0x80FF80");
    }

    [Token(Token = "0x600B0D0")]
    [Address(RVA = "0x8106A0", Offset = "0x80F0A0", VA = "0x1808106A0")]
    public void PostActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0D0 token=0x600B0D0 RVA=0x8106A0");
    }

    [Token(Token = "0x600B0D1")]
    [Address(RVA = "0x8106E0", Offset = "0x80F0E0", VA = "0x1808106E0")]
    private void ExcludeCollisions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0D1 token=0x600B0D1 RVA=0x8106E0");
    }

    [Token(Token = "0x600B0D2")]
    [Address(RVA = "0x810A40", Offset = "0x80F440", VA = "0x180810A40")]
    [CanBeNull]
    public ShootToPoint CurrentEnemyTargetPosition(bool sensPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0D2 token=0x600B0D2 RVA=0x810A40");
    }

    [Token(Token = "0x600B0D3")]
    [Address(RVA = "0x810BF0", Offset = "0x80F5F0", VA = "0x180810BF0")]
    private void DestroyInfo(Func<int, bool> condition, IPlayer person)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0D3 token=0x600B0D3 RVA=0x810BF0");
    }

    [Token(Token = "0x600B0D4")]
    [Address(RVA = "0x810D30", Offset = "0x80F730", VA = "0x180810D30")]
    public void Sprint(bool val, bool withDebugCallback = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0D4 token=0x600B0D4 RVA=0x810D30");
    }

    [Token(Token = "0x600B0D5")]
    [Address(RVA = "0x810E50", Offset = "0x80F850", VA = "0x180810E50")]
    private void AfterActivationSubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0D5 token=0x600B0D5 RVA=0x810E50");
    }

    [Token(Token = "0x600B0D6")]
    [Address(RVA = "0x810F50", Offset = "0x80F950", VA = "0x180810F50")]
    private void OnBeenKilledByAggressor(Player player, IPlayer lastAggressor, DamageInfo lastDamageInfo, EBodyPart lastBodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0D6 token=0x600B0D6 RVA=0x810F50");
    }

    [Token(Token = "0x600B0D7")]
    [Address(RVA = "0x811470", Offset = "0x80FE70", VA = "0x180811470")]
    private void SubscribeOnPlayerEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0D7 token=0x600B0D7 RVA=0x811470");
    }

    [Token(Token = "0x600B0D8")]
    [Address(RVA = "0x811770", Offset = "0x810170", VA = "0x180811770")]
    private void OnBodyBotDead(Vector3 obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0D8 token=0x600B0D8 RVA=0x811770");
    }

    [Token(Token = "0x600B0D9")]
    [Address(RVA = "0x811900", Offset = "0x810300", VA = "0x180811900")]
    private void OnDied(EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0D9 token=0x600B0D9 RVA=0x811900");
    }

    [Token(Token = "0x600B0DA")]
    [Address(RVA = "0x811E50", Offset = "0x810850", VA = "0x180811E50")]
    public void Dispose(bool withNulls = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0DA token=0x600B0DA RVA=0x811E50");
    }

    [Token(Token = "0x600B0DB")]
    [Address(RVA = "0x813CD0", Offset = "0x8126D0", VA = "0x180813CD0")]
    public bool IsRole(WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0DB token=0x600B0DB RVA=0x813CD0");
    }

    [Token(Token = "0x600B0DC")]
    [Address(RVA = "0x813D40", Offset = "0x812740", VA = "0x180813D40")]
    public bool IsFollower()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0DC token=0x600B0DC RVA=0x813D40");
    }

    [Token(Token = "0x600B0DD")]
    [Address(RVA = "0x813E00", Offset = "0x812800", VA = "0x180813E00")]
    public float DistTo(Vector3 v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0DD token=0x600B0DD RVA=0x813E00");
    }

    [Token(Token = "0x600B0DE")]
    [Address(RVA = "0x813F20", Offset = "0x812920", VA = "0x180813F20")]
    public float SDistTo(Vector3 v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0DE token=0x600B0DE RVA=0x813F20");
    }

    [Token(Token = "0x600B0DF")]
    [Address(RVA = "0x813FB0", Offset = "0x8129B0", VA = "0x180813FB0")]
    private void OnApplyDamage(EBodyPart bodyPart, float damage, DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0DF token=0x600B0DF RVA=0x813FB0");
    }

    [Token(Token = "0x600B0E0")]
    [Address(RVA = "0x814030", Offset = "0x812A30", VA = "0x180814030")]
    public bool IsEnemyLookingAtMe(EnemyInfo goalEnemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0E0 token=0x600B0E0 RVA=0x814030");
    }

    [Token(Token = "0x600B0E1")]
    [Address(RVA = "0x814200", Offset = "0x812C00", VA = "0x180814200", Slot = "86")]
    public bool IsEnemyLookingAtMe(IPlayer gamePerson)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0E1 token=0x600B0E1 RVA=0x814200");
    }

    [Token(Token = "0x600B0E2")]
    [Address(RVA = "0x8143B0", Offset = "0x812DB0", VA = "0x1808143B0")]
    private void UnsubscribeAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0E2 token=0x600B0E2 RVA=0x8143B0");
    }

    [Token(Token = "0x600B0E3")]
    [Address(RVA = "0x814770", Offset = "0x813170", VA = "0x180814770")]
    private void OnGetHit(DamageInfo damageInfo, EBodyPart bodyType, float damageReducedByArmor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0E3 token=0x600B0E3 RVA=0x814770");
    }

    [Token(Token = "0x600B0E4")]
    [Address(RVA = "0x815530", Offset = "0x813F30", VA = "0x180815530")]
    private void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0E4 token=0x600B0E4 RVA=0x815530");
    }

    [Token(Token = "0x600B0E5")]
    [Address(RVA = "0x817A10", Offset = "0x816410", VA = "0x180817A10")]
    private void ApplyEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0E5 token=0x600B0E5 RVA=0x817A10");
    }

    [Token(Token = "0x600B0E6")]
    [Address(RVA = "0x817E10", Offset = "0x816810", VA = "0x180817E10")]
    public void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0E6 token=0x600B0E6 RVA=0x817E10");
    }

    [Token(Token = "0x600B0E7")]
    [Address(RVA = "0x817E40", Offset = "0x816840", VA = "0x180817E40")]
    public void UpdateManual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0E7 token=0x600B0E7 RVA=0x817E40");
    }

    [Token(Token = "0x600B0E8")]
    [Address(RVA = "0x817E10", Offset = "0x816810", VA = "0x180817E10")]
    public void Deactivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0E8 token=0x600B0E8 RVA=0x817E10");
    }

    [Token(Token = "0x600B0E9")]
    [Address(RVA = "0x818EA0", Offset = "0x8178A0", VA = "0x180818EA0")]
    public void CalcGoal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0E9 token=0x600B0E9 RVA=0x818EA0");
    }

    [Token(Token = "0x600B0EA")]
    [Address(RVA = "0x818F80", Offset = "0x817980", VA = "0x180818F80")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0EA token=0x600B0EA RVA=0x818F80");
    }

    [Token(Token = "0x600B0EB")]
    [Address(RVA = "0x80B6F0", Offset = "0x80A0F0", VA = "0x18080B6F0")]
    public void SetLean(Vector2 lean)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0EB token=0x600B0EB RVA=0x80B6F0");
    }

    [Token(Token = "0x600B0EC")]
    [Address(RVA = "0x819000", Offset = "0x817A00", VA = "0x180819000")]
    public void StopMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0EC token=0x600B0EC RVA=0x819000");
    }

    [Token(Token = "0x600B0ED")]
    [Address(RVA = "0x819050", Offset = "0x817A50", VA = "0x180819050")]
    public void SetTargetMoveSpeed(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0ED token=0x600B0ED RVA=0x819050");
    }

    [Token(Token = "0x600B0EE")]
    [Address(RVA = "0x819080", Offset = "0x817A80", VA = "0x180819080")]
    public void MovementResume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0EE token=0x600B0EE RVA=0x819080");
    }

    [Token(Token = "0x600B0EF")]
    [Address(RVA = "0x8190B0", Offset = "0x817AB0", VA = "0x1808190B0")]
    public void SetPose(float targetPose)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0EF token=0x600B0EF RVA=0x8190B0");
    }

    [Token(Token = "0x600B0F0")]
    [Address(RVA = "0x8190E0", Offset = "0x817AE0", VA = "0x1808190E0")]
    public void MovementPause(float pauseTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0F0 token=0x600B0F0 RVA=0x8190E0");
    }

    [Token(Token = "0x600B0F1")]
    [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
    public void SetDieCallback(Action<BotOwner> botDied)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0F1 token=0x600B0F1 RVA=0x7246B0");
    }

    [Token(Token = "0x600B0F2")]
    [Address(RVA = "0x819170", Offset = "0x817B70", VA = "0x180819170")]
    public void GoToByWay(Vector3[] way, float reachDist = -1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0F2 token=0x600B0F2 RVA=0x819170");
    }

    [Token(Token = "0x600B0F3")]
    [Address(RVA = "0x8191D0", Offset = "0x817BD0", VA = "0x1808191D0")]
    public NavMeshPathStatus GoToPoint(
        Vector3 position,
        bool slowAtTheEnd = true,
        float reachDist = -1f,
        bool getUpWithCheck = false,
        bool mustHaveWay = true,
        bool mustGetUp = true,
        bool onlyShortTrie = false,
        bool force = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0F3 token=0x600B0F3 RVA=0x8191D0");
    }

    [Token(Token = "0x600B0F4")]
    [Address(RVA = "0x819260", Offset = "0x817C60", VA = "0x180819260")]
    public void SetBotPlayerColliderState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0F4 token=0x600B0F4 RVA=0x819260");
    }

    [Token(Token = "0x600B0F5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0F5 token=0x600B0F5 RVA=0x6C2000");
    }

    [Token(Token = "0x600B0F6")]
    [Address(RVA = "0x8192E0", Offset = "0x817CE0", VA = "0x1808192E0")]
    public void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0F6 token=0x600B0F6 RVA=0x8192E0");
    }

    [Token(Token = "0x600B0F7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetHandle(string toString)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0F7 token=0x600B0F7 RVA=0x6C2000");
    }

    [Token(Token = "0x600B0F8")]
    [Address(RVA = "0x8192F0", Offset = "0x817CF0", VA = "0x1808192F0")]
    public HashSet<Vector3> CarePositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0F8 token=0x600B0F8 RVA=0x8192F0");
    }

    [Token(Token = "0x600B0F9")]
    [Address(RVA = "0x819320", Offset = "0x817D20", VA = "0x180819320", Slot = "47")]
    public IAnimator GetArmsAnimatorCommon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0F9 token=0x600B0F9 RVA=0x819320");
    }

    [Token(Token = "0x600B0FA")]
    [Address(RVA = "0x819350", Offset = "0x817D50", VA = "0x180819350", Slot = "48")]
    public void SetArmsAnimatorCommon(IAnimator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0FA token=0x600B0FA RVA=0x819350");
    }

    [Token(Token = "0x600B0FB")]
    [Address(RVA = "0x8193C0", Offset = "0x817DC0", VA = "0x1808193C0", Slot = "23")]
    public Option<Item> FindItemById(MongoID itemId, bool checkDistance = true, bool checkOwnership = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0FB token=0x600B0FB RVA=0x8193C0");
    }

    [Token(Token = "0x600B0FC")]
    [Address(RVA = "0x819430", Offset = "0x817E30", VA = "0x180819430")]
    public float SqrDistHorizontal(Vector3 trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0FC token=0x600B0FC RVA=0x819430");
    }

    [Token(Token = "0x600B0FD")]
    [Address(RVA = "0x8194F0", Offset = "0x817EF0", VA = "0x1808194F0")]
    public bool ShouldApplyDamage(Player target, DamageInfo damage, EBodyPart bodyPartType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0FD token=0x600B0FD RVA=0x8194F0");
    }

    [Token(Token = "0x600B0FE")]
    [Address(RVA = "0x8195C0", Offset = "0x817FC0", VA = "0x1808195C0")]
    public void MigrateTo(AICorePoint selectedCore, BotZone zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0FE token=0x600B0FE RVA=0x8195C0");
    }

    [Token(Token = "0x600B0FF")]
    [Address(RVA = "0x819680", Offset = "0x818080", VA = "0x180819680")]
    public BotOwner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B0FF token=0x600B0FF RVA=0x819680");
    }

    [Token(Token = "0x600B100")]
    [Address(RVA = "0x8196E0", Offset = "0x8180E0", VA = "0x1808196E0")]
    static BotOwner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B100 token=0x600B100 RVA=0x8196E0");
    }

    [Token(Token = "0x600B101")]
    [Address(RVA = "0x819760", Offset = "0x818160", VA = "0x180819760", Slot = "58")]
    private string IBotOwner_002Eget_name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B101 token=0x600B101 RVA=0x819760");
    }

    [Token(Token = "0x600B102")]
    [Address(RVA = "0x819770", Offset = "0x818170", VA = "0x180819770", Slot = "90")]
    private bool IBotOwner_002Eget_isActiveAndEnabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B102 token=0x600B102 RVA=0x819770");
    }
}
