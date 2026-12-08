// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.AnimatedInteractionsSubsystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BB1")]
public class PlayerAnimator
{
    [Token(Token = "0x2001BB2")]
    public enum EDoorInteractionIndex
    {
        [Token(Token = "0x400A186")]
        PullLeft,

        [Token(Token = "0x400A187")]
        PullRight,

        [Token(Token = "0x400A188")]
        Push,
    }

    [Token(Token = "0x2001BB3")]
    public enum EWeaponAnimationType
    {
        [Token(Token = "0x400A18A")]
        Rifle,

        [Token(Token = "0x400A18B")]
        Pistol,

        [Token(Token = "0x400A18C")]
        ThrowWeapon,

        [Token(Token = "0x400A18D")]
        Knife,

        [Token(Token = "0x400A18E")]
        EmptyHands,

        [Token(Token = "0x400A18F")]
        RocketLauncher,
    }

    [Token(Token = "0x2001BB4")]
    [CompilerGenerated]
    private sealed class _003CSmoothlyDisableInteractionLayer_003Ed__202 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400A190")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400A191")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400A192")]
        [FieldOffset(Offset = "0x20")]
        public PlayerAnimator _003C_003E4__this;

        [Token(Token = "0x400A193")]
        [FieldOffset(Offset = "0x28")]
        private float _003Cvalue_003E5__2;

        [Token(Token = "0x17001B33")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600B5E5")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5E5 token=0x600B5E5 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001B34")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600B5E7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5E7 token=0x600B5E7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600B5E2")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSmoothlyDisableInteractionLayer_003Ed__202(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5E2 token=0x600B5E2 RVA=0x6C2010");
        }

        [Token(Token = "0x600B5E3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5E3 token=0x600B5E3 RVA=0x6C2000");
        }

        [Token(Token = "0x600B5E4")]
        [Address(RVA = "0x898BE0", Offset = "0x8975E0", VA = "0x180898BE0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5E4 token=0x600B5E4 RVA=0x898BE0");
        }

        [Token(Token = "0x600B5E6")]
        [Address(RVA = "0x898E20", Offset = "0x897820", VA = "0x180898E20", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5E6 token=0x600B5E6 RVA=0x898E20");
        }
    }

    [Token(Token = "0x400A0EC")]
    public const int GUI_LAYER_INDEX = 11;

    [Token(Token = "0x400A0ED")]
    private const string BASE_LAYER_NAME = "Base Layer";

    [Token(Token = "0x400A0EE")]
    private const string WEAPON_LAYER_NAME = "Weapon";

    [Token(Token = "0x400A0EF")]
    private const string TAGILLA_REGULAR_OPERATIONS_LAYER_NAME = "TagillaSyncLayerForRegularOperations";

    [Token(Token = "0x400A0F0")]
    private const string TAGILLA_OVERRIDE_LAYER_NAME = "TagillaOverride";

    [Token(Token = "0x400A0F1")]
    private const string INTRO_ANIMATION_LAYER_NAME = "Intro_anim";

    [Token(Token = "0x400A0F2")]
    private const string BTR_INTERACTION_LAYER_NAME = "Btr";

    [Token(Token = "0x400A0F3")]
    private const string BOAR_OVERRIDE_LAYER_NAME = "BoarOverride";

    [Token(Token = "0x400A0F4")]
    private const string INTERACTIONS_LAYER_NAME = "InteractionsLayer";

    [Token(Token = "0x400A0F5")]
    private const string SYNC_SPRINT_HANDS_LAYER_NAME = "Sync_SprintHands";

    [Token(Token = "0x400A0F6")]
    private const string UTILITY_OPERATIONS_LAYER_NAME = "UtilityOperation";

    [Token(Token = "0x400A0F7")]
    private const string ADDITIVE_AIMING_LAYER_NAME = "Additive_Aiming";

    [Token(Token = "0x400A0F8")]
    private const string LEFT_STANCE_LAYER_NAME = "LS";

    [Token(Token = "0x400A0F9")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private int BaseLayer__BackingField;

    [Token(Token = "0x400A0FA")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private int WeaponLayer__BackingField;

    [Token(Token = "0x400A0FB")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int TagilaRegularOperationsLayer__BackingField;

    [Token(Token = "0x400A0FC")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private int TagilaOverriderLayer__BackingField;

    [Token(Token = "0x400A0FD")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int IntroLayer__BackingField;

    [Token(Token = "0x400A0FE")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private int BtrInteractionLayer__BackingField;

    [Token(Token = "0x400A0FF")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private int BoarLayer__BackingField;

    [Token(Token = "0x400A100")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private int InteractionsLayer__BackingField;

    [Token(Token = "0x400A101")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private int SyncSprintHandsLayer__BackingField;

    [Token(Token = "0x400A102")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private int UtilityOperationLayer__BackingField;

    [Token(Token = "0x400A103")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private int AdditiveAimingLayer__BackingField;

    [Token(Token = "0x400A104")]
    [FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private int LeftStanceLayer__BackingField;

    [Token(Token = "0x400A105")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int POSE_LEVEL_PARAM_HASH;

    [Token(Token = "0x400A106")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int DIRECTION_X_PARAM_HASH;

    [Token(Token = "0x400A107")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int DIRECTION_Y_PARAM_HASH;

    [Token(Token = "0x400A108")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int DIRECTION_PARAM_HASH;

    [Token(Token = "0x400A109")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int SPEED_PARAM_HASH;

    [Token(Token = "0x400A10A")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int SPRINT_SPEED_PARAM_HASH;

    [Token(Token = "0x400A10B")]
    [FieldOffset(Offset = "0x18")]
    public static readonly int SWING_SPEED_PARAM_HASH;

    [Token(Token = "0x400A10C")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int SPRINT_INERTIA_PARAM_HASH;

    [Token(Token = "0x400A10D")]
    [FieldOffset(Offset = "0x20")]
    public static readonly int WEAPON_SIZE_MODIFIER_PARAM_HASH;

    [Token(Token = "0x400A10E")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int DELTA_ROTATION_PARAM_HASH;

    [Token(Token = "0x400A10F")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int SPRINT_PARAM_HASH;

    [Token(Token = "0x400A110")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int JUMP_PARAM_HASH;

    [Token(Token = "0x400A111")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int LANDING_PARAM_HASH;

    [Token(Token = "0x400A112")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int FALLING_DOWN_PARAM_HASH;

    [Token(Token = "0x400A113")]
    [FieldOffset(Offset = "0x38")]
    private static readonly int AIM_ANGLE_PARAM_HASH;

    [Token(Token = "0x400A114")]
    [FieldOffset(Offset = "0x3C")]
    private static readonly int INERT_PARAM_HASH;

    [Token(Token = "0x400A115")]
    [FieldOffset(Offset = "0x40")]
    private static readonly int INERT_FLOAT_PARAM_HASH;

    [Token(Token = "0x400A116")]
    [FieldOffset(Offset = "0x44")]
    private static readonly int PRONE_PARAM_HASH;

    [Token(Token = "0x400A117")]
    [FieldOffset(Offset = "0x48")]
    private static readonly int PRONE_RELOAD_PARAM_HASH;

    [Token(Token = "0x400A118")]
    [FieldOffset(Offset = "0x4C")]
    public static readonly int KICK_PARAM_HASH;

    [Token(Token = "0x400A119")]
    [FieldOffset(Offset = "0x50")]
    public static readonly int KICK_SUCCEED_PARAM_HASH;

    [Token(Token = "0x400A11A")]
    [FieldOffset(Offset = "0x54")]
    public static readonly int BTR_GO_IN_PARAM_HASH;

    [Token(Token = "0x400A11B")]
    [FieldOffset(Offset = "0x58")]
    public static readonly int BTR_GO_OUT_PARAM_HASH;

    [Token(Token = "0x400A11C")]
    [FieldOffset(Offset = "0x5C")]
    public static readonly int BTR_GO_IN_FAST_PARAM_HASH;

    [Token(Token = "0x400A11D")]
    [FieldOffset(Offset = "0x60")]
    public static readonly int BTR_GO_OUT_FAST_PARAM_HASH;

    [Token(Token = "0x400A11E")]
    [FieldOffset(Offset = "0x64")]
    public static readonly int BTR_ITEM_USE_PARAM_HASH;

    [Token(Token = "0x400A11F")]
    [FieldOffset(Offset = "0x68")]
    private static readonly int LOOT_PARAM_HASH;

    [Token(Token = "0x400A120")]
    [FieldOffset(Offset = "0x6C")]
    private static readonly int TILT_PARAM_HASH;

    [Token(Token = "0x400A121")]
    [FieldOffset(Offset = "0x70")]
    private static readonly int BLIND_FIRE_PARAM_HASH;

    [Token(Token = "0x400A122")]
    [FieldOffset(Offset = "0x74")]
    private static readonly int BLIND_FIRE_FLOAT_PARAM_HASH;

    [Token(Token = "0x400A123")]
    [FieldOffset(Offset = "0x78")]
    private static readonly int STEP_PARAM_HASH;

    [Token(Token = "0x400A124")]
    [FieldOffset(Offset = "0x7C")]
    private static readonly int FOOT_STEP_PARAM_HASH;

    [Token(Token = "0x400A125")]
    [FieldOffset(Offset = "0x80")]
    public static readonly int PICKUP_PARAM_HASH;

    [Token(Token = "0x400A126")]
    [FieldOffset(Offset = "0x84")]
    public static readonly int INTERACT_PARAM_HASH;

    [Token(Token = "0x400A127")]
    [FieldOffset(Offset = "0x88")]
    public static readonly int APPROACHED_HASH;

    [Token(Token = "0x400A128")]
    [FieldOffset(Offset = "0x8C")]
    public static readonly int WEAPON_TYPE;

    [Token(Token = "0x400A129")]
    [FieldOffset(Offset = "0x90")]
    public static readonly int STATIONARY_HASH;

    [Token(Token = "0x400A12A")]
    [FieldOffset(Offset = "0x94")]
    public static readonly int STATIONARY_TYPE_HASH;

    [Token(Token = "0x400A12B")]
    [FieldOffset(Offset = "0x98")]
    public static readonly int THIRDPERSON_HASH;

    [Token(Token = "0x400A12C")]
    [FieldOffset(Offset = "0x9C")]
    public static readonly int THIRDPERSON_FLOAT_HASH;

    [Token(Token = "0x400A12D")]
    [FieldOffset(Offset = "0xA0")]
    public static readonly int DEFLECTED_HASH;

    [Token(Token = "0x400A12E")]
    [FieldOffset(Offset = "0xA4")]
    public static readonly int TRANSITION_SPEED_HASH;

    [Token(Token = "0x400A12F")]
    [FieldOffset(Offset = "0xA8")]
    public static readonly int WEAPON_TYPE_FLOAT_HASH;

    [Token(Token = "0x400A130")]
    [FieldOffset(Offset = "0xAC")]
    public static readonly int RELOAD_FLOAT_PARAM_HASH;

    [Token(Token = "0x400A131")]
    [FieldOffset(Offset = "0xB0")]
    private static readonly int FALLINGDOWN_FLOAT_PARAM_HASH;

    [Token(Token = "0x400A132")]
    [FieldOffset(Offset = "0xB4")]
    public static readonly int WEAPON_OVERLAP_HASH;

    [Token(Token = "0x400A133")]
    [FieldOffset(Offset = "0xB8")]
    public static readonly int WEAPON_OVERLAP_FLOAT_HASH;

    [Token(Token = "0x400A134")]
    [FieldOffset(Offset = "0xBC")]
    public static readonly int SIDESTEP_FLOAT_HASH;

    [Token(Token = "0x400A135")]
    [FieldOffset(Offset = "0xC0")]
    public static readonly int BOAR_WEAPON_PKM;

    [Token(Token = "0x400A136")]
    [FieldOffset(Offset = "0xC4")]
    public static readonly int FLOAT_VAULTING_HEIGHT;

    [Token(Token = "0x400A137")]
    [FieldOffset(Offset = "0xC8")]
    public static readonly int FLOAT_VAULTING_LENGTH;

    [Token(Token = "0x400A138")]
    [FieldOffset(Offset = "0xCC")]
    public static readonly int BOOL_DO_VAULT;

    [Token(Token = "0x400A139")]
    [FieldOffset(Offset = "0xD0")]
    public static readonly int BOOL_DO_CLIMB;

    [Token(Token = "0x400A13A")]
    [FieldOffset(Offset = "0xD4")]
    public static readonly int BOOL_IS_VAULTING;

    [Token(Token = "0x400A13B")]
    [FieldOffset(Offset = "0xD8")]
    public static readonly int BOOL_IS_GROUNDED;

    [Token(Token = "0x400A13C")]
    [FieldOffset(Offset = "0xDC")]
    public static readonly int FLOAT_ABSOLUTE_FORWARD_VELOCITY;

    [Token(Token = "0x400A13D")]
    [FieldOffset(Offset = "0xE0")]
    public static readonly int FLOAT_OVER_OBSTACLE_HEIGHT;

    [Token(Token = "0x400A13E")]
    [FieldOffset(Offset = "0xE4")]
    public static readonly int VAULTING_SPEED_HASH;

    [Token(Token = "0x400A13F")]
    [FieldOffset(Offset = "0xE8")]
    public static readonly int LEFT_STANCE_BOOL_HASH;

    [Token(Token = "0x400A140")]
    [FieldOffset(Offset = "0xEC")]
    public static readonly int LEFT_STANCE_FORCE_BOOL_HASH;

    [Token(Token = "0x400A141")]
    [FieldOffset(Offset = "0xF0")]
    public static readonly int PRONE_BIPODS_ON;

    [Token(Token = "0x400A142")]
    [FieldOffset(Offset = "0xF4")]
    public static readonly int UI_WEAPON_OPERATION;

    [Token(Token = "0x400A143")]
    [FieldOffset(Offset = "0xF8")]
    public static readonly int UI_RANDOM_ANIMATIONS_COUNT;

    [Token(Token = "0x400A144")]
    [FieldOffset(Offset = "0xFC")]
    public static readonly int UI_RANDOM_TRANSITION;

    [Token(Token = "0x400A145")]
    [FieldOffset(Offset = "0x100")]
    public static readonly int UI_WEAPON_TYPE;

    [Token(Token = "0x400A146")]
    [FieldOffset(Offset = "0x104")]
    public static readonly int ELBOW_LEFT_WEIGHT;

    [Token(Token = "0x400A147")]
    [FieldOffset(Offset = "0x108")]
    public static readonly int ELBOW_RIGHT_WEIGHT;

    [Token(Token = "0x400A148")]
    [FieldOffset(Offset = "0x10C")]
    public static readonly int LEFT_HAND_WEIGHT;

    [Token(Token = "0x400A149")]
    [FieldOffset(Offset = "0x110")]
    public static readonly int LEFT_HAND_PATROL_WEIGHT;

    [Token(Token = "0x400A14A")]
    [FieldOffset(Offset = "0x114")]
    public static readonly int RIGHT_HAND_WEIGHT;

    [Token(Token = "0x400A14B")]
    [FieldOffset(Offset = "0x118")]
    public static readonly int RIGHT_HAND_DETACH_WEIGHT;

    [Token(Token = "0x400A14C")]
    [FieldOffset(Offset = "0x11C")]
    public static readonly int LEFT_SHOULDER_WEIGHT;

    [Token(Token = "0x400A14D")]
    [FieldOffset(Offset = "0x120")]
    public static readonly int RIGHT_SHOULDER_WEIGHT;

    [Token(Token = "0x400A14E")]
    [FieldOffset(Offset = "0x124")]
    public static readonly int WEAPON_ROOT_3RD;

    [Token(Token = "0x400A14F")]
    [FieldOffset(Offset = "0x128")]
    public static readonly int CAMERA_3RD;

    [Token(Token = "0x400A150")]
    [FieldOffset(Offset = "0x12C")]
    public static readonly int FIRST_PERSON_CURVE_WEIGHT;

    [Token(Token = "0x400A151")]
    [FieldOffset(Offset = "0x130")]
    public static readonly int FIRST_PERSON_ACTION;

    [Token(Token = "0x400A152")]
    [FieldOffset(Offset = "0x134")]
    public static readonly int POSITION_CACHE_FOR_WEAPON_PROCEDURAL;

    [Token(Token = "0x400A153")]
    [FieldOffset(Offset = "0x138")]
    public static readonly int LEFT_STANCE_CURVE;

    [Token(Token = "0x400A154")]
    [FieldOffset(Offset = "0x13C")]
    public static readonly int MOUSE_LOOK_CURVE;

    [Token(Token = "0x400A155")]
    [FieldOffset(Offset = "0x140")]
    public static readonly int AIMING_LAYER_CURVE;

    [Token(Token = "0x400A156")]
    [FieldOffset(Offset = "0x144")]
    public static readonly int TURN;

    [Token(Token = "0x400A157")]
    [FieldOffset(Offset = "0x148")]
    public static readonly int OUT_TO_IDLE_END_HASH;

    [Token(Token = "0x400A158")]
    [FieldOffset(Offset = "0x14C")]
    public static readonly int TURN_LEFT_90_AIM_HASH;

    [Token(Token = "0x400A159")]
    [FieldOffset(Offset = "0x150")]
    public static readonly int TURN_RIGHT_90_AIM_HASH;

    [Token(Token = "0x400A15A")]
    [FieldOffset(Offset = "0x154")]
    public static readonly int SIDEBACK_SPEED_PARAMETR_HASH;

    [Token(Token = "0x400A15B")]
    [FieldOffset(Offset = "0x158")]
    public static readonly int INVENTORY_PARAMETR_HASH;

    [Token(Token = "0x400A15C")]
    [FieldOffset(Offset = "0x15C")]
    public static readonly int INVENTORY_OPERATION_PARAMETR_HASH;

    [Token(Token = "0x400A15D")]
    [FieldOffset(Offset = "0x160")]
    public static readonly int TRIGGER_TUTORIAL_INTRO_HASH;

    [Token(Token = "0x400A15E")]
    [FieldOffset(Offset = "0x164")]
    public static readonly int UI_CHARACTERSELECTIONSCREEN_HASH;

    [Token(Token = "0x400A15F")]
    public const int ATTACK_NO_INERT_LAYER_INDEX = 2;

    [Token(Token = "0x400A160")]
    [FieldOffset(Offset = "0x168")]
    public static readonly int IS_ALERTED;

    [Token(Token = "0x400A161")]
    [FieldOffset(Offset = "0x16C")]
    public static readonly int IS_ALERTED_FLOAT;

    [Token(Token = "0x400A162")]
    [FieldOffset(Offset = "0x170")]
    public static readonly int IS_LOST;

    [Token(Token = "0x400A163")]
    [FieldOffset(Offset = "0x174")]
    public static readonly int IS_HIT;

    [Token(Token = "0x400A164")]
    [FieldOffset(Offset = "0x178")]
    public static readonly int HIT_INDEX_FLOAT;

    [Token(Token = "0x400A165")]
    [FieldOffset(Offset = "0x17C")]
    public static readonly int HIT_DIRECTION_X;

    [Token(Token = "0x400A166")]
    [FieldOffset(Offset = "0x180")]
    public static readonly int HIT_DIRECTION_Y;

    [Token(Token = "0x400A167")]
    [FieldOffset(Offset = "0x184")]
    public static readonly int IS_ATTACKING;

    [Token(Token = "0x400A168")]
    [FieldOffset(Offset = "0x188")]
    public static readonly int ATTACK_VARIANT;

    [Token(Token = "0x400A169")]
    [FieldOffset(Offset = "0x18C")]
    public static readonly int IS_TURNING;

    [Token(Token = "0x400A16A")]
    [FieldOffset(Offset = "0x190")]
    public static readonly int TURNING_DELTA_ROTATION;

    [Token(Token = "0x400A16B")]
    [FieldOffset(Offset = "0x194")]
    public static readonly int DOOR_INTERACTION_ID;

    [Token(Token = "0x400A16C")]
    [FieldOffset(Offset = "0x198")]
    public static readonly int ZOMBIE_WEAPON_TYPE_FLOAT_HASH;

    [Token(Token = "0x400A16D")]
    [FieldOffset(Offset = "0x19C")]
    public static readonly int IS_AIMING_BOOL_HASH;

    [Token(Token = "0x400A16E")]
    [FieldOffset(Offset = "0x1A0")]
    public static readonly int USE_LEFT_HAND_BOOL_HASH;

    [Token(Token = "0x400A16F")]
    [FieldOffset(Offset = "0x1A4")]
    public static readonly int REMOVE_LEFT_HAND_SPEED_FLOAT_HASH;

    [Token(Token = "0x400A170")]
    [FieldOffset(Offset = "0x40")]
    private Func<IAnimator> _animatorGetter;

    [Token(Token = "0x400A171")]
    [FieldOffset(Offset = "0x48")]
    private PlayerAnimatorEventsDispatcher _eventsDispatcher;

    [Token(Token = "0x400A172")]
    [FieldOffset(Offset = "0x50")]
    private MonoBehaviour _coroutineRunner;

    [Token(Token = "0x400A173")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private IAnimatedInteractions AnimatedInteractions__BackingField;

    [Token(Token = "0x400A174")]
    [FieldOffset(Offset = "0x60")]
    private bool _isInventoryOpened;

    [Token(Token = "0x400A175")]
    [FieldOffset(Offset = "0x61")]
    private bool _leftHandInUse;

    [Token(Token = "0x400A176")]
    [FieldOffset(Offset = "0x68")]
    private Coroutine _changeInteractionLayerWeightCoroutine;

    [Token(Token = "0x400A177")]
    [FieldOffset(Offset = "0x70")]
    private float _cachedSidebackSpeed;

    [Token(Token = "0x400A178")]
    [FieldOffset(Offset = "0x74")]
    private float _cachedSidestepFloat;

    [Token(Token = "0x400A179")]
    [FieldOffset(Offset = "0x78")]
    private float _cachedPoseLevel;

    [Token(Token = "0x400A17A")]
    [FieldOffset(Offset = "0x7C")]
    private float _cachedHandsToBodyAngle;

    [Token(Token = "0x400A17B")]
    [FieldOffset(Offset = "0x80")]
    private float _cachedaimAngle;

    [Token(Token = "0x400A17C")]
    [FieldOffset(Offset = "0x84")]
    private Vector2 _cachedMovemenDirection;

    [Token(Token = "0x400A17D")]
    [FieldOffset(Offset = "0x8C")]
    private EMovementDirection _cachedDirection;

    [Token(Token = "0x400A17E")]
    [FieldOffset(Offset = "0x90")]
    private float _cachedCharaterMovementSpeed;

    [Token(Token = "0x400A17F")]
    [FieldOffset(Offset = "0x94")]
    private float _cachedCharacterSprintSpeed;

    [Token(Token = "0x400A180")]
    [FieldOffset(Offset = "0x98")]
    private float _cachedTilt;

    [Token(Token = "0x400A181")]
    [FieldOffset(Offset = "0x9C")]
    private float _cachedBlindFireFloat;

    [Token(Token = "0x400A182")]
    [FieldOffset(Offset = "0xA0")]
    private int _cachedStep;

    [Token(Token = "0x400A183")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private Action m_OnJumpEvent;

    [Token(Token = "0x400A184")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private Action m_OnLandEvent;

    [Token(Token = "0x17001B22")]
    public int BaseLayer
    {
        [Token(Token = "0x600B552")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B552 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BaseLayer__BackingField;
        }
        [Token(Token = "0x600B553")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B553 nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BaseLayer__BackingField = value;
        }
    }

    [Token(Token = "0x17001B23")]
    public int WeaponLayer
    {
        [Token(Token = "0x600B554")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B554 nativeRVA=0x871A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WeaponLayer__BackingField;
        }
        [Token(Token = "0x600B555")]
        [Address(RVA = "0x871A30", Offset = "0x870430", VA = "0x180871A30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B555 nativeRVA=0x871A30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WeaponLayer__BackingField = value;
        }
    }

    [Token(Token = "0x17001B24")]
    public int TagilaRegularOperationsLayer
    {
        [Token(Token = "0x600B556")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B556 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TagilaRegularOperationsLayer__BackingField;
        }
        [Token(Token = "0x600B557")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B557 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TagilaRegularOperationsLayer__BackingField = value;
        }
    }

    [Token(Token = "0x17001B25")]
    public int TagilaOverriderLayer
    {
        [Token(Token = "0x600B558")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B558 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TagilaOverriderLayer__BackingField;
        }
        [Token(Token = "0x600B559")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B559 nativeRVA=0x7DDD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TagilaOverriderLayer__BackingField = value;
        }
    }

    [Token(Token = "0x17001B26")]
    public int IntroLayer
    {
        [Token(Token = "0x600B55A")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B55A nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IntroLayer__BackingField;
        }
        [Token(Token = "0x600B55B")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B55B nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IntroLayer__BackingField = value;
        }
    }

    [Token(Token = "0x17001B27")]
    public int BtrInteractionLayer
    {
        [Token(Token = "0x600B55C")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B55C nativeRVA=0x70EAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BtrInteractionLayer__BackingField;
        }
        [Token(Token = "0x600B55D")]
        [Address(RVA = "0x871A40", Offset = "0x870440", VA = "0x180871A40")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B55D nativeRVA=0x871A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BtrInteractionLayer__BackingField = value;
        }
    }

    [Token(Token = "0x17001B28")]
    public int BoarLayer
    {
        [Token(Token = "0x600B55E")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B55E nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BoarLayer__BackingField;
        }
        [Token(Token = "0x600B55F")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B55F nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BoarLayer__BackingField = value;
        }
    }

    [Token(Token = "0x17001B29")]
    public int InteractionsLayer
    {
        [Token(Token = "0x600B560")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B560 nativeRVA=0x871A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InteractionsLayer__BackingField;
        }
        [Token(Token = "0x600B561")]
        [Address(RVA = "0x871A60", Offset = "0x870460", VA = "0x180871A60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B561 nativeRVA=0x871A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.InteractionsLayer__BackingField = value;
        }
    }

    [Token(Token = "0x17001B2A")]
    public int SyncSprintHandsLayer
    {
        [Token(Token = "0x600B562")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B562 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SyncSprintHandsLayer__BackingField;
        }
        [Token(Token = "0x600B563")]
        [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B563 nativeRVA=0x7C6400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SyncSprintHandsLayer__BackingField = value;
        }
    }

    [Token(Token = "0x17001B2B")]
    public int UtilityOperationLayer
    {
        [Token(Token = "0x600B564")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B564 nativeRVA=0x70EAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UtilityOperationLayer__BackingField;
        }
        [Token(Token = "0x600B565")]
        [Address(RVA = "0x75CC70", Offset = "0x75B670", VA = "0x18075CC70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B565 nativeRVA=0x75CC70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.UtilityOperationLayer__BackingField = value;
        }
    }

    [Token(Token = "0x17001B2C")]
    public int AdditiveAimingLayer
    {
        [Token(Token = "0x600B566")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B566 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AdditiveAimingLayer__BackingField;
        }
        [Token(Token = "0x600B567")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B567 nativeRVA=0x7C4DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AdditiveAimingLayer__BackingField = value;
        }
    }

    [Token(Token = "0x17001B2D")]
    public int LeftStanceLayer
    {
        [Token(Token = "0x600B568")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B568 nativeRVA=0x871A80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LeftStanceLayer__BackingField;
        }
        [Token(Token = "0x600B569")]
        [Address(RVA = "0x871A90", Offset = "0x870490", VA = "0x180871A90")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B569 nativeRVA=0x871A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LeftStanceLayer__BackingField = value;
        }
    }

    [Token(Token = "0x17001B2E")]
    public IAnimator Animator
    {
        [Token(Token = "0x600B56A")]
        [Address(RVA = "0x871AA0", Offset = "0x8704A0", VA = "0x180871AA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B56A token=0x600B56A RVA=0x871AA0"); }
    }

    [Token(Token = "0x17001B2F")]
    public Vector3 DeltaPosition
    {
        [Token(Token = "0x600B56B")]
        [Address(RVA = "0x871AD0", Offset = "0x8704D0", VA = "0x180871AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B56B token=0x600B56B RVA=0x871AD0"); }
    }

    [Token(Token = "0x17001B30")]
    public Quaternion DeltaRotation
    {
        [Token(Token = "0x600B56C")]
        [Address(RVA = "0x871B60", Offset = "0x870560", VA = "0x180871B60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B56C token=0x600B56C RVA=0x871B60"); }
    }

    [Token(Token = "0x17001B31")]
    public PlayerAnimatorEventsDispatcher EventsDispatcher
    {
        [Token(Token = "0x600B56D")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x0600B56D nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._eventsDispatcher;
        }
    }

    [Token(Token = "0x17001B32")]
    public IAnimatedInteractions AnimatedInteractions
    {
        [Token(Token = "0x600B56E")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B56E nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AnimatedInteractions__BackingField;
        }
        [Token(Token = "0x600B56F")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B56F token=0x600B56F RVA=0x722760"); }
    }

    [Token(Token = "0x140001E0")]
    public event Action OnJumpEvent
    {
        [Token(Token = "0x600B59B")]
        [Address(RVA = "0x8745B0", Offset = "0x872FB0", VA = "0x1808745B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B59B token=0x600B59B RVA=0x8745B0"); }
        [Token(Token = "0x600B59C")]
        [Address(RVA = "0x8746B0", Offset = "0x8730B0", VA = "0x1808746B0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B59C token=0x600B59C RVA=0x8746B0"); }
    }

    [Token(Token = "0x140001E1")]
    public event Action OnLandEvent
    {
        [Token(Token = "0x600B59D")]
        [Address(RVA = "0x8747B0", Offset = "0x8731B0", VA = "0x1808747B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B59D token=0x600B59D RVA=0x8747B0"); }
        [Token(Token = "0x600B59E")]
        [Address(RVA = "0x8748B0", Offset = "0x8732B0", VA = "0x1808748B0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B59E token=0x600B59E RVA=0x8748B0"); }
    }

    [Token(Token = "0x600B570")]
    [Address(RVA = "0x871BE0", Offset = "0x8705E0", VA = "0x180871BE0")]
    public PlayerAnimator(Func<IAnimator> animatorGetter, MonoBehaviour coroutineRunner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B570 token=0x600B570 RVA=0x871BE0");
    }

    [Token(Token = "0x600B571")]
    [Address(RVA = "0x871EA0", Offset = "0x8708A0", VA = "0x180871EA0")]
    private void UpdateLayerIndexes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B571 token=0x600B571 RVA=0x871EA0");
    }

    [Token(Token = "0x600B572")]
    [Address(RVA = "0x872140", Offset = "0x870B40", VA = "0x180872140")]
    public void ResetAnimatedInteractions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B572 token=0x600B572 RVA=0x872140");
    }

    [Token(Token = "0x600B573")]
    [Address(RVA = "0x8722C0", Offset = "0x870CC0", VA = "0x1808722C0")]
    public void SetSidebackSpeed(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B573 token=0x600B573 RVA=0x8722C0");
    }

    [Token(Token = "0x600B574")]
    [Address(RVA = "0x8723B0", Offset = "0x870DB0", VA = "0x1808723B0")]
    public void SetSidestepFloat(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B574 token=0x600B574 RVA=0x8723B0");
    }

    [Token(Token = "0x600B575")]
    [Address(RVA = "0x8724A0", Offset = "0x870EA0", VA = "0x1808724A0")]
    public void SetLayerWeight(int index, float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B575 token=0x600B575 RVA=0x8724A0");
    }

    [Token(Token = "0x600B576")]
    [Address(RVA = "0x872530", Offset = "0x870F30", VA = "0x180872530")]
    public void SetPoseLevel(float poseLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B576 token=0x600B576 RVA=0x872530");
    }

    [Token(Token = "0x600B577")]
    [Address(RVA = "0x872610", Offset = "0x871010", VA = "0x180872610")]
    public void UpdateLayersAfterInitialization()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B577 token=0x600B577 RVA=0x872610");
    }

    [Token(Token = "0x600B578")]
    [Address(RVA = "0x872650", Offset = "0x871050", VA = "0x180872650")]
    public void UpdateInteractionLayerWeight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B578 token=0x600B578 RVA=0x872650");
    }

    [Token(Token = "0x600B579")]
    [Address(RVA = "0x872860", Offset = "0x871260", VA = "0x180872860")]
    public void SetLeftHandInteractionLayer(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B579 token=0x600B579 RVA=0x872860");
    }

    [Token(Token = "0x600B57A")]
    [Address(RVA = "0x872880", Offset = "0x871280", VA = "0x180872880")]
    private bool IsInteractionLayerRequired()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B57A token=0x600B57A RVA=0x872880");
    }

    [Token(Token = "0x600B57B")]
    [Address(RVA = "0x8728E0", Offset = "0x8712E0", VA = "0x1808728E0")]
    private void SetInteractionLayerWeightImmediate(float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B57B token=0x600B57B RVA=0x8728E0");
    }

    [Token(Token = "0x600B57C")]
    [Address(RVA = "0x872970", Offset = "0x871370", VA = "0x180872970")]
    private void StopInteractionLayerWeightChange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B57C token=0x600B57C RVA=0x872970");
    }

    [Token(Token = "0x600B57D")]
    [Address(RVA = "0x872AC0", Offset = "0x8714C0", VA = "0x180872AC0")]
    [IteratorStateMachine(typeof(_003CSmoothlyDisableInteractionLayer_003Ed__202))]
    private IEnumerator SmoothlyDisableInteractionLayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B57D token=0x600B57D RVA=0x872AC0");
    }

    [Token(Token = "0x600B57E")]
    [Address(RVA = "0x872B60", Offset = "0x871560", VA = "0x180872B60")]
    public void SetSwingSpeed(float swingSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B57E token=0x600B57E RVA=0x872B60");
    }

    [Token(Token = "0x600B57F")]
    [Address(RVA = "0x872C20", Offset = "0x871620", VA = "0x180872C20")]
    internal void SetSpeedParameters(float reload = 1f, float draw = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B57F token=0x600B57F RVA=0x872C20");
    }

    [Token(Token = "0x600B580")]
    [Address(RVA = "0x872DD0", Offset = "0x8717D0", VA = "0x180872DD0")]
    internal void SetMalfRepairSpeed(float fix = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B580 token=0x600B580 RVA=0x872DD0");
    }

    [Token(Token = "0x600B581")]
    [Address(RVA = "0x872ED0", Offset = "0x8718D0", VA = "0x180872ED0")]
    public void EnableInert(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B581 token=0x600B581 RVA=0x872ED0");
    }

    [Token(Token = "0x600B582")]
    [Address(RVA = "0x873000", Offset = "0x871A00", VA = "0x180873000")]
    public void SetFallingDownFloat(float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B582 token=0x600B582 RVA=0x873000");
    }

    [Token(Token = "0x600B583")]
    [Address(RVA = "0x873130", Offset = "0x871B30", VA = "0x180873130")]
    public void SetKickSucceed(bool succeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B583 token=0x600B583 RVA=0x873130");
    }

    [Token(Token = "0x600B584")]
    [Address(RVA = "0x8731F0", Offset = "0x871BF0", VA = "0x1808731F0")]
    public void EnableSprint(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B584 token=0x600B584 RVA=0x8731F0");
    }

    [Token(Token = "0x600B585")]
    [Address(RVA = "0x8732B0", Offset = "0x871CB0", VA = "0x1808732B0")]
    public void EnableJump(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B585 token=0x600B585 RVA=0x8732B0");
    }

    [Token(Token = "0x600B586")]
    [Address(RVA = "0x873370", Offset = "0x871D70", VA = "0x180873370")]
    public void EnableBoarPkm(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B586 token=0x600B586 RVA=0x873370");
    }

    [Token(Token = "0x600B587")]
    [Address(RVA = "0x873430", Offset = "0x871E30", VA = "0x180873430")]
    public void SetDeltaRotation(float handsToBodyAngle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B587 token=0x600B587 RVA=0x873430");
    }

    [Token(Token = "0x600B588")]
    [Address(RVA = "0x873510", Offset = "0x871F10", VA = "0x180873510")]
    public void SetRotationSpeed(float rotationSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B588 token=0x600B588 RVA=0x873510");
    }

    [Token(Token = "0x600B589")]
    [Address(RVA = "0x873570", Offset = "0x871F70", VA = "0x180873570")]
    public void SetAimAngle(float aimAngle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B589 token=0x600B589 RVA=0x873570");
    }

    [Token(Token = "0x600B58A")]
    [Address(RVA = "0x873680", Offset = "0x872080", VA = "0x180873680")]
    public void EnableProneReload(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B58A token=0x600B58A RVA=0x873680");
    }

    [Token(Token = "0x600B58B")]
    [Address(RVA = "0x873740", Offset = "0x872140", VA = "0x180873740")]
    public void EnableFallingDown(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B58B token=0x600B58B RVA=0x873740");
    }

    [Token(Token = "0x600B58C")]
    [Address(RVA = "0x873800", Offset = "0x872200", VA = "0x180873800")]
    public void EnableLanding(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B58C token=0x600B58C RVA=0x873800");
    }

    [Token(Token = "0x600B58D")]
    [Address(RVA = "0x8738C0", Offset = "0x8722C0", VA = "0x1808738C0")]
    public void SetMovementDirection(Vector2 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B58D token=0x600B58D RVA=0x8738C0");
    }

    [Token(Token = "0x600B58E")]
    [Address(RVA = "0x873AA0", Offset = "0x8724A0", VA = "0x180873AA0")]
    public void SetDiscreteDirection(EMovementDirection direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B58E token=0x600B58E RVA=0x873AA0");
    }

    [Token(Token = "0x600B58F")]
    [Address(RVA = "0x873BB0", Offset = "0x8725B0", VA = "0x180873BB0")]
    public void SetDiscreteDirection(float direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B58F token=0x600B58F RVA=0x873BB0");
    }

    [Token(Token = "0x600B590")]
    [Address(RVA = "0x873C70", Offset = "0x872670", VA = "0x180873C70")]
    public void SetSprintInertia(float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B590 token=0x600B590 RVA=0x873C70");
    }

    [Token(Token = "0x600B591")]
    [Address(RVA = "0x873D30", Offset = "0x872730", VA = "0x180873D30")]
    public void SetCharacterMovementSpeed(float charaterMovementSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B591 token=0x600B591 RVA=0x873D30");
    }

    [Token(Token = "0x600B592")]
    [Address(RVA = "0x873E40", Offset = "0x872840", VA = "0x180873E40")]
    public float GetCharacterMovementSpeed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B592 token=0x600B592 RVA=0x873E40");
    }

    [Token(Token = "0x600B593")]
    [Address(RVA = "0x873EE0", Offset = "0x8728E0", VA = "0x180873EE0")]
    public void SetCharacterSprintSpeed(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B593 token=0x600B593 RVA=0x873EE0");
    }

    [Token(Token = "0x600B594")]
    [Address(RVA = "0x873FF0", Offset = "0x8729F0", VA = "0x180873FF0")]
    public void EnableKick(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B594 token=0x600B594 RVA=0x873FF0");
    }

    [Token(Token = "0x600B595")]
    [Address(RVA = "0x8740B0", Offset = "0x872AB0", VA = "0x1808740B0")]
    public void SetLeftStance(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B595 token=0x600B595 RVA=0x8740B0");
    }

    [Token(Token = "0x600B596")]
    [Address(RVA = "0x874170", Offset = "0x872B70", VA = "0x180874170")]
    public void SetLeftStanceForceInOneFrame(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B596 token=0x600B596 RVA=0x874170");
    }

    [Token(Token = "0x600B597")]
    [Address(RVA = "0x874230", Offset = "0x872C30", VA = "0x180874230")]
    public void EnableLoot(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B597 token=0x600B597 RVA=0x874230");
    }

    [Token(Token = "0x600B598")]
    [Address(RVA = "0x8742F0", Offset = "0x872CF0", VA = "0x1808742F0")]
    public void SetTilt(float tilt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B598 token=0x600B598 RVA=0x8742F0");
    }

    [Token(Token = "0x600B599")]
    [Address(RVA = "0x874400", Offset = "0x872E00", VA = "0x180874400")]
    public void SetBlindFire(float blindFire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B599 token=0x600B599 RVA=0x874400");
    }

    [Token(Token = "0x600B59A")]
    [Address(RVA = "0x8744C0", Offset = "0x872EC0", VA = "0x1808744C0")]
    public void SetBlindFireFloat(float blindFireFloatValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B59A token=0x600B59A RVA=0x8744C0");
    }

    [Token(Token = "0x600B59F")]
    [Address(RVA = "0x8749B0", Offset = "0x8733B0", VA = "0x1808749B0")]
    public void SetStep(int step)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B59F token=0x600B59F RVA=0x8749B0");
    }

    [Token(Token = "0x600B5A0")]
    [Address(RVA = "0x874A80", Offset = "0x873480", VA = "0x180874A80")]
    public void SetFootStep(float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5A0 token=0x600B5A0 RVA=0x874A80");
    }

    [Token(Token = "0x600B5A1")]
    [Address(RVA = "0x874B40", Offset = "0x873540", VA = "0x180874B40")]
    public void EnableProne(bool prone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5A1 token=0x600B5A1 RVA=0x874B40");
    }

    [Token(Token = "0x600B5A2")]
    [Address(RVA = "0x874C00", Offset = "0x873600", VA = "0x180874C00")]
    public void EnablePickup(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5A2 token=0x600B5A2 RVA=0x874C00");
    }

    [Token(Token = "0x600B5A3")]
    [Address(RVA = "0x874CC0", Offset = "0x8736C0", VA = "0x180874CC0")]
    public void SetInteraction(bool isInteracting, bool approached = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5A3 token=0x600B5A3 RVA=0x874CC0");
    }

    [Token(Token = "0x600B5A4")]
    [Address(RVA = "0x874DB0", Offset = "0x8737B0", VA = "0x180874DB0")]
    public bool IsInteractionOn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5A4 token=0x600B5A4 RVA=0x874DB0");
    }

    [Token(Token = "0x600B5A5")]
    [Address(RVA = "0x874F40", Offset = "0x873940", VA = "0x180874F40")]
    public bool IsProneReload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5A5 token=0x600B5A5 RVA=0x874F40");
    }

    [Token(Token = "0x600B5A6")]
    [Address(RVA = "0x874FE0", Offset = "0x8739E0", VA = "0x180874FE0")]
    public void SetDoorBreak(bool isInteracting, bool approached = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5A6 token=0x600B5A6 RVA=0x874FE0");
    }

    [Token(Token = "0x600B5A7")]
    [Address(RVA = "0x8750D0", Offset = "0x873AD0", VA = "0x1808750D0")]
    public void SetBtrLayerEnabled(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5A7 token=0x600B5A7 RVA=0x8750D0");
    }

    [Token(Token = "0x600B5A8")]
    [Address(RVA = "0x8750F0", Offset = "0x873AF0", VA = "0x1808750F0")]
    public void SetBtrGoIn(bool fast)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5A8 token=0x600B5A8 RVA=0x8750F0");
    }

    [Token(Token = "0x600B5A9")]
    [Address(RVA = "0x8751D0", Offset = "0x873BD0", VA = "0x1808751D0")]
    public void SetBtrGoOut(bool fast)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5A9 token=0x600B5A9 RVA=0x8751D0");
    }

    [Token(Token = "0x600B5AA")]
    [Address(RVA = "0x8752B0", Offset = "0x873CB0", VA = "0x1808752B0")]
    public void SetItemUse(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5AA token=0x600B5AA RVA=0x8752B0");
    }

    [Token(Token = "0x600B5AB")]
    [Address(RVA = "0x875370", Offset = "0x873D70", VA = "0x180875370")]
    public bool GetItemUse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5AB token=0x600B5AB RVA=0x875370");
    }

    [Token(Token = "0x600B5AC")]
    [Address(RVA = "0x875410", Offset = "0x873E10", VA = "0x180875410")]
    public void SetApproached(bool isInPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5AC token=0x600B5AC RVA=0x875410");
    }

    [Token(Token = "0x600B5AD")]
    [Address(RVA = "0x8754D0", Offset = "0x873ED0", VA = "0x1808754D0")]
    public void SetStationary(bool stationary)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5AD token=0x600B5AD RVA=0x8754D0");
    }

    [Token(Token = "0x600B5AE")]
    [Address(RVA = "0x875590", Offset = "0x873F90", VA = "0x180875590")]
    public void SetStationaryType(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5AE token=0x600B5AE RVA=0x875590");
    }

    [Token(Token = "0x600B5AF")]
    [Address(RVA = "0x875650", Offset = "0x874050", VA = "0x180875650")]
    public void SetTransitionSpeed(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5AF token=0x600B5AF RVA=0x875650");
    }

    [Token(Token = "0x600B5B0")]
    [Address(RVA = "0x875710", Offset = "0x874110", VA = "0x180875710")]
    public void SetVaultingHeight(float height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5B0 token=0x600B5B0 RVA=0x875710");
    }

    [Token(Token = "0x600B5B1")]
    [Address(RVA = "0x8757D0", Offset = "0x8741D0", VA = "0x1808757D0")]
    public float GetVaultingHeight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5B1 token=0x600B5B1 RVA=0x8757D0");
    }

    [Token(Token = "0x600B5B2")]
    [Address(RVA = "0x875880", Offset = "0x874280", VA = "0x180875880")]
    public void SetVaultingLength(float length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5B2 token=0x600B5B2 RVA=0x875880");
    }

    [Token(Token = "0x600B5B3")]
    [Address(RVA = "0x875940", Offset = "0x874340", VA = "0x180875940")]
    public float GetVaultingLength()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5B3 token=0x600B5B3 RVA=0x875940");
    }

    [Token(Token = "0x600B5B4")]
    [Address(RVA = "0x8759F0", Offset = "0x8743F0", VA = "0x1808759F0")]
    public void SetDoVault(bool doVaulting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5B4 token=0x600B5B4 RVA=0x8759F0");
    }

    [Token(Token = "0x600B5B5")]
    [Address(RVA = "0x875AB0", Offset = "0x8744B0", VA = "0x180875AB0")]
    public bool GetDoVault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5B5 token=0x600B5B5 RVA=0x875AB0");
    }

    [Token(Token = "0x600B5B6")]
    [Address(RVA = "0x875B60", Offset = "0x874560", VA = "0x180875B60")]
    public void SetDoClimb(bool doClimb)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5B6 token=0x600B5B6 RVA=0x875B60");
    }

    [Token(Token = "0x600B5B7")]
    [Address(RVA = "0x875C20", Offset = "0x874620", VA = "0x180875C20")]
    public bool GetDoClimb()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5B7 token=0x600B5B7 RVA=0x875C20");
    }

    [Token(Token = "0x600B5B8")]
    [Address(RVA = "0x875CD0", Offset = "0x8746D0", VA = "0x180875CD0")]
    public void SetAbsoluteForwardVelocity(float velocity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5B8 token=0x600B5B8 RVA=0x875CD0");
    }

    [Token(Token = "0x600B5B9")]
    [Address(RVA = "0x875D90", Offset = "0x874790", VA = "0x180875D90")]
    public float GetAbsoluteForwardVelocity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5B9 token=0x600B5B9 RVA=0x875D90");
    }

    [Token(Token = "0x600B5BA")]
    [Address(RVA = "0x875E40", Offset = "0x874840", VA = "0x180875E40")]
    public void SetBehindObstacleRatio(float height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5BA token=0x600B5BA RVA=0x875E40");
    }

    [Token(Token = "0x600B5BB")]
    [Address(RVA = "0x875F00", Offset = "0x874900", VA = "0x180875F00")]
    public float GetBehindObstacleRatio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5BB token=0x600B5BB RVA=0x875F00");
    }

    [Token(Token = "0x600B5BC")]
    [Address(RVA = "0x875FB0", Offset = "0x8749B0", VA = "0x180875FB0")]
    public void SetIsVaulting(bool isVaulting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5BC token=0x600B5BC RVA=0x875FB0");
    }

    [Token(Token = "0x600B5BD")]
    [Address(RVA = "0x876070", Offset = "0x874A70", VA = "0x180876070")]
    public void SetTutorialIntro()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5BD token=0x600B5BD RVA=0x876070");
    }

    [Token(Token = "0x600B5BE")]
    [Address(RVA = "0x876120", Offset = "0x874B20", VA = "0x180876120")]
    public bool GetIsVaulting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5BE token=0x600B5BE RVA=0x876120");
    }

    [Token(Token = "0x600B5BF")]
    [Address(RVA = "0x8761D0", Offset = "0x874BD0", VA = "0x1808761D0")]
    public void SetVaultingSpeed(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5BF token=0x600B5BF RVA=0x8761D0");
    }

    [Token(Token = "0x600B5C0")]
    [Address(RVA = "0x876290", Offset = "0x874C90", VA = "0x180876290")]
    public float GetVaultingSpeed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5C0 token=0x600B5C0 RVA=0x876290");
    }

    [Token(Token = "0x600B5C1")]
    [Address(RVA = "0x876340", Offset = "0x874D40", VA = "0x180876340")]
    public void SetIsGrounded(bool isGrounded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5C1 token=0x600B5C1 RVA=0x876340");
    }

    [Token(Token = "0x600B5C2")]
    [Address(RVA = "0x876400", Offset = "0x874E00", VA = "0x180876400")]
    public bool GetLeftStance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5C2 token=0x600B5C2 RVA=0x876400");
    }

    [Token(Token = "0x600B5C3")]
    [Address(RVA = "0x8764B0", Offset = "0x874EB0", VA = "0x1808764B0")]
    public void SetInventory(bool inventory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5C3 token=0x600B5C3 RVA=0x8764B0");
    }

    [Token(Token = "0x600B5C4")]
    [Address(RVA = "0x876580", Offset = "0x874F80", VA = "0x180876580")]
    public void SetInventoryOperation(bool isOperation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5C4 token=0x600B5C4 RVA=0x876580");
    }

    [Token(Token = "0x600B5C5")]
    [Address(RVA = "0x876640", Offset = "0x875040", VA = "0x180876640")]
    public void SetProneBipodMount(bool isProneBipodMounted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5C5 token=0x600B5C5 RVA=0x876640");
    }

    [Token(Token = "0x600B5C6")]
    [Address(RVA = "0x876700", Offset = "0x875100", VA = "0x180876700")]
    public void SetAlert(bool isAlerted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5C6 token=0x600B5C6 RVA=0x876700");
    }

    [Token(Token = "0x600B5C7")]
    [Address(RVA = "0x8767C0", Offset = "0x8751C0", VA = "0x1808767C0")]
    public void SetAlertFloat(float alertFloat)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5C7 token=0x600B5C7 RVA=0x8767C0");
    }

    [Token(Token = "0x600B5C8")]
    [Address(RVA = "0x876880", Offset = "0x875280", VA = "0x180876880")]
    public void TriggerIsLost()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5C8 token=0x600B5C8 RVA=0x876880");
    }

    [Token(Token = "0x600B5C9")]
    [Address(RVA = "0x876930", Offset = "0x875330", VA = "0x180876930")]
    public void SetHit(int hitIndex, float hitDirectionY, float hitDirectionX)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5C9 token=0x600B5C9 RVA=0x876930");
    }

    [Token(Token = "0x600B5CA")]
    [Address(RVA = "0x876B00", Offset = "0x875500", VA = "0x180876B00")]
    public void SetAttack(float attackVariant)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5CA token=0x600B5CA RVA=0x876B00");
    }

    [Token(Token = "0x600B5CB")]
    [Address(RVA = "0x876BC0", Offset = "0x8755C0", VA = "0x180876BC0")]
    public void TriggerAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5CB token=0x600B5CB RVA=0x876BC0");
    }

    [Token(Token = "0x600B5CC")]
    [Address(RVA = "0x876C70", Offset = "0x875670", VA = "0x180876C70")]
    public void SetTurning(bool isTurning)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5CC token=0x600B5CC RVA=0x876C70");
    }

    [Token(Token = "0x600B5CD")]
    [Address(RVA = "0x876D30", Offset = "0x875730", VA = "0x180876D30")]
    public void SetTurnDeltaAngle(float turnDeltaAngle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5CD token=0x600B5CD RVA=0x876D30");
    }

    [Token(Token = "0x600B5CE")]
    [Address(RVA = "0x876DF0", Offset = "0x8757F0", VA = "0x180876DF0")]
    public void SetDoorInteraction(EDoorInteractionIndex doorInteractionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5CE token=0x600B5CE RVA=0x876DF0");
    }

    [Token(Token = "0x600B5CF")]
    [Address(RVA = "0x876EB0", Offset = "0x8758B0", VA = "0x180876EB0")]
    public void SetAiming(bool isAiming)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5CF token=0x600B5CF RVA=0x876EB0");
    }

    [Token(Token = "0x600B5D0")]
    [Address(RVA = "0x876F70", Offset = "0x875970", VA = "0x180876F70")]
    public void SetUseLeftHand(bool val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5D0 token=0x600B5D0 RVA=0x876F70");
    }

    [Token(Token = "0x600B5D1")]
    [Address(RVA = "0x877050", Offset = "0x875A50", VA = "0x180877050")]
    public void SetRemoveLeftHandSpeed(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5D1 token=0x600B5D1 RVA=0x877050");
    }

    [Token(Token = "0x600B5D2")]
    [Address(RVA = "0x877110", Offset = "0x875B10", VA = "0x180877110")]
    public bool GetTurning()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5D2 token=0x600B5D2 RVA=0x877110");
    }

    [Token(Token = "0x600B5D3")]
    [Address(RVA = "0x8771C0", Offset = "0x875BC0", VA = "0x1808771C0")]
    public float GetTurningRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5D3 token=0x600B5D3 RVA=0x8771C0");
    }

    [Token(Token = "0x600B5D4")]
    [Address(RVA = "0x877270", Offset = "0x875C70", VA = "0x180877270")]
    public bool IsJumpSetted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5D4 token=0x600B5D4 RVA=0x877270");
    }

    [Token(Token = "0x600B5D5")]
    [Address(RVA = "0x877310", Offset = "0x875D10", VA = "0x180877310")]
    public void SetWeaponId(EWeaponAnimationType val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5D5 token=0x600B5D5 RVA=0x877310");
    }

    [Token(Token = "0x600B5D6")]
    [Address(RVA = "0x877430", Offset = "0x875E30", VA = "0x180877430")]
    public void SetWeaponType(EWeaponAnimationType value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5D6 token=0x600B5D6 RVA=0x877430");
    }

    [Token(Token = "0x600B5D7")]
    [Address(RVA = "0x8774F0", Offset = "0x875EF0", VA = "0x1808774F0")]
    public void SetWeaponTypeFloat(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5D7 token=0x600B5D7 RVA=0x8774F0");
    }

    [Token(Token = "0x600B5D8")]
    [Address(RVA = "0x8775B0", Offset = "0x875FB0", VA = "0x1808775B0")]
    public float GetWeaponTypeFloat()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5D8 token=0x600B5D8 RVA=0x8775B0");
    }

    [Token(Token = "0x600B5D9")]
    [Address(RVA = "0x877660", Offset = "0x876060", VA = "0x180877660")]
    public void SetIsThirdPerson(bool isItThough)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5D9 token=0x600B5D9 RVA=0x877660");
    }

    [Token(Token = "0x600B5DA")]
    [Address(RVA = "0x877790", Offset = "0x876190", VA = "0x180877790")]
    public void SetDeflected(bool deflected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5DA token=0x600B5DA RVA=0x877790");
    }

    [Token(Token = "0x600B5DB")]
    [Address(RVA = "0x877860", Offset = "0x876260", VA = "0x180877860")]
    public void SetWeaponOverlap(float overlap)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5DB token=0x600B5DB RVA=0x877860");
    }

    [Token(Token = "0x600B5DC")]
    [Address(RVA = "0x877990", Offset = "0x876390", VA = "0x180877990")]
    public void SetProneStateForce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5DC token=0x600B5DC RVA=0x877990");
    }

    [Token(Token = "0x600B5DD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void DoAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5DD token=0x600B5DD RVA=0x6C2000");
    }

    [Token(Token = "0x600B5DE")]
    [Address(RVA = "0x877A40", Offset = "0x876440", VA = "0x180877A40")]
    public void OnJump()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5DE token=0x600B5DE RVA=0x877A40");
    }

    [Token(Token = "0x600B5DF")]
    [Address(RVA = "0x877A60", Offset = "0x876460", VA = "0x180877A60")]
    public void OnLand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5DF token=0x600B5DF RVA=0x877A60");
    }

    [Token(Token = "0x600B5E0")]
    [Address(RVA = "0x877A80", Offset = "0x876480", VA = "0x180877A80")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5E0 token=0x600B5E0 RVA=0x877A80");
    }

    [Token(Token = "0x600B5E1")]
    [Address(RVA = "0x877AB0", Offset = "0x8764B0", VA = "0x180877AB0")]
    static PlayerAnimator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B5E1 token=0x600B5E1 RVA=0x877AB0");
    }
}
