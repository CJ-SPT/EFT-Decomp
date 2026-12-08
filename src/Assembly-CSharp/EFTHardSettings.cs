// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Ballistics;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x20000D8")]
public sealed class EFTHardSettings : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x20000D9")]
    public class ShellsSettings
    {
        [Token(Token = "0x40005B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float radius;

        [Token(Token = "0x40005B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        [Tooltip("Playback speed")]
        public float playMult;

        [Token(Token = "0x40005BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [Tooltip("Bigger value for better smoothness")]
        public int maxCastCount;

        [Token(Token = "0x40005BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float deltaTimeStep;

        [Token(Token = "0x40005BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float randomReboundSpread;

        [Token(Token = "0x40005BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        [Tooltip("intial speed")]
        public float velocityMult;

        [Token(Token = "0x40005BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float velocityRotation;

        [Token(Token = "0x40005BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float bounceSpeedMult;

        [Token(Token = "0x40005C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float enforceSurfaceNormals;

        [Token(Token = "0x40005C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public Vector2 ReboundRotationX;

        [Token(Token = "0x40005C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public Vector2 ReboundRotationY;

        [Token(Token = "0x40005C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        public Vector2 ReboundRotationZ;

        [Token(Token = "0x40005C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        public bool showDebug;

        [Token(Token = "0x600057F")]
        [Address(RVA = "0x16F76D0", Offset = "0x16F60D0", VA = "0x1816F76D0")]
        public ShellsSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600057F token=0x600057F RVA=0x16F76D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20000DA")]
    [CompilerGenerated]
    private struct _003CLoad_003Ed__41 : IAsyncStateMachine
    {
        [Token(Token = "0x40005C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40005C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40005C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private ResourceRequest _003CloadOperation_003E5__2;

        [Token(Token = "0x40005C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6000580")]
        [Address(RVA = "0x16F7710", Offset = "0x16F6110", VA = "0x1816F7710", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000580 token=0x6000580 RVA=0x16F7710");
        }

        [Token(Token = "0x6000581")]
        [Address(RVA = "0x16F7BB0", Offset = "0x16F65B0", VA = "0x1816F7BB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000581 token=0x6000581 RVA=0x16F7BB0");
        }
    }

    [Token(Token = "0x40004E4")]
    public const string PATH = "eftsettings";

    [Token(Token = "0x40004E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static EFTHardSettings _instance;

    [Token(Token = "0x40004E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public AnimationCurve PoseInertiaDamp;

    [Token(Token = "0x40004E7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public AnimationCurve SpeedLimitAfterFall;

    [Token(Token = "0x40004E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public AnimationCurve SpeedLimitDuration;

    [Token(Token = "0x40004E9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public AnimationCurve PoseInertiaOverFallDistance;

    [Token(Token = "0x40004EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public AnimationCurve CrouchAccelerationWeightRange;

    [Token(Token = "0x40004EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public AnimationCurve MovementAccelerationRange;

    [Token(Token = "0x40004EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public float IdleStateMotionPreservation;

    [Token(Token = "0x40004ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    public float InertiaInputMaxSpeed;

    [Token(Token = "0x40004EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public float DecelerationSpeed;

    [Token(Token = "0x40004EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public AnimationCurve InertiaTiltCurve;

    [Token(Token = "0x40004F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public float StartingSprintSpeed;

    [Token(Token = "0x40004F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public AnimationCurve sprintSpeedInertiaCurve;

    [Token(Token = "0x40004F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public AnimationCurve PlaneHeightChangeCurve;

    [Token(Token = "0x40004F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public AnimationCurve PlaneVolumeCurve;

    [Token(Token = "0x40004F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public AnimationCurve AdditionalTimeCurve;

    [Token(Token = "0x40004F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [Header("Airdrop")]
    public float WindFactor;

    [Token(Token = "0x40004F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
    public float WindTurningOffHeight;

    [Token(Token = "0x40004F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public float ShakingCoef;

    [Token(Token = "0x40004F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    public float ShakingTime;

    [Token(Token = "0x40004F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public Vector3 DebugWind;

    [Token(Token = "0x40004FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    [Header("Swing")]
    public float TiltAngleDeceleration;

    [Token(Token = "0x40004FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    public float SwingSpeed;

    [Token(Token = "0x40004FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    public float MinTiltAngle;

    [Token(Token = "0x40004FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    public float MaxTiltAngle;

    [Token(Token = "0x40004FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB4")]
    public float MinSwingValue;

    [Token(Token = "0x40004FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [Header("Torque")]
    public float MaxTorque;

    [Token(Token = "0x4000500")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xBC")]
    public float TorqueDeceleration;

    [Token(Token = "0x4000501")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    public float ToqueMinValue;

    [Token(Token = "0x4000502")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    public float DeltaTimeModificator;

    [Token(Token = "0x4000503")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    public AnimationCurve XPositionCurve;

    [Token(Token = "0x4000504")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    public AnimationCurve YPositionCurve;

    [Token(Token = "0x4000505")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    public AnimationCurve ZPositionCurve;

    [Token(Token = "0x4000506")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    public AnimationCurve XRotationCurve;

    [Token(Token = "0x4000507")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    public AnimationCurve YRotationCurve;

    [Token(Token = "0x4000508")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    public AnimationCurve ZRotationCurve;

    [Token(Token = "0x4000509")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [NotNull]
    public AnimationCurve DoorCurve;

    [Token(Token = "0x400050A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    public EPlayerState[] UnsuitableStates;

    [Token(Token = "0x400050B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    public AnimationCurve StairsSoundOcclusionCurve;

    [Token(Token = "0x400050C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [Range(0f, 2f)]
    public float VerticalSoundFactor;

    [Token(Token = "0x400050D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x114")]
    public float SoundOcclusionUpdateInterval;

    [Token(Token = "0x400050E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    public float SoundOcclusionWidening;

    [Token(Token = "0x400050F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x11C")]
    public float ListenerOcclusionWidening;

    [Token(Token = "0x4000510")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    public float OcclusionHeight;

    [Token(Token = "0x4000511")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x124")]
    public bool DebugRays;

    [Token(Token = "0x4000512")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    public Vector3[] BleedingCenters;

    [Token(Token = "0x4000513")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    public float MAXIMUM_BODYPART_VELOCITY;

    [Token(Token = "0x4000514")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x134")]
    public float HIT_FORCE;

    [Token(Token = "0x4000515")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    public float AIR_CONTROL_SAME_DIR;

    [Token(Token = "0x4000516")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x13C")]
    public float AIR_CONTROL_BACK_DIR;

    [Token(Token = "0x4000517")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    public float AIR_CONTROL_NONE_OR_ORT_DIR;

    [Token(Token = "0x4000518")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x144")]
    public float JumpTimeDescendingForStateEnter;

    [Token(Token = "0x4000519")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    public float JumpTimeDescendingForStateExit;

    [Token(Token = "0x400051A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14C")]
    public float ObservedJumpTimeDescendingForStateExit;

    [Token(Token = "0x400051B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    public float VaultingClimbOverTimeDescendingForStateEnter;

    [Token(Token = "0x400051C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x154")]
    public float VaultingClimbUpTimeDescendingForStateEnter;

    [Token(Token = "0x400051D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    public float PICKUP_DELAY;

    [Token(Token = "0x400051E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    public AnimationCurve CURVA;

    [Token(Token = "0x400051F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    public float LOOT_RAYCAST_DISTANCE;

    [Token(Token = "0x4000520")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x16C")]
    public float DOOR_RAYCAST_DISTANCE;

    [Token(Token = "0x4000521")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    public float BEHIND_CAST;

    [Token(Token = "0x4000522")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x174")]
    public float PLAYER_RAYCAST_DISTANCE;

    [Token(Token = "0x4000523")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    public float CULL_RECOIL;

    [Token(Token = "0x4000524")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x17C")]
    public float CULL_GROUNDER;

    [Token(Token = "0x4000525")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    public float CULL_GROUNDER_QUALITY;

    [Token(Token = "0x4000526")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    [Header("Player.AudioController")]
    public AnimationCurve SoundRolloff;

    [Token(Token = "0x4000527")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    public AnimationCurve SpreadCurve;

    [Token(Token = "0x4000528")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    public AnimationCurve LandingVolumeCurve;

    [Token(Token = "0x4000529")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    [Range(0f, 0.5f)]
    public float SpeechInterruptFadeSec;

    [Token(Token = "0x400052A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A4")]
    [Min(0f)]
    public float CoughLoopIntervalSec;

    [Token(Token = "0x400052B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    public float TURN_SOUND_DELAY;

    [Token(Token = "0x400052C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1AC")]
    public float TURN_ANGLE;

    [Token(Token = "0x400052D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    public float GEAR_SOUND_DELAY;

    [Token(Token = "0x400052E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    public AnimationCurve LOWER_LOWPASS;

    [Token(Token = "0x400052F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    public AnimationCurve UPPER_LOWPASS;

    [Token(Token = "0x4000530")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    public LayerMask GunshotMask;

    [Token(Token = "0x4000531")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1CC")]
    public LayerMask BaseMask;

    [Token(Token = "0x4000532")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    public Vector2 VERTICAL_DOT_RANGE;

    [Token(Token = "0x4000533")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    public Vector2 VERTICAL_DOT_RANGE_STAIRS;

    [Token(Token = "0x4000534")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    public AnimationCurve VOLUME_BY_FLOOR_THICKNESS;

    [Token(Token = "0x4000535")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    public bool SqrRootDecay;

    [Token(Token = "0x4000536")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1EC")]
    public Vector2 ABOVE_OR_BELOW;

    [Token(Token = "0x4000537")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F4")]
    public Vector2 ABOVE_OR_BELOW_STAIRS;

    [Token(Token = "0x4000538")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1FC")]
    [Header("Weapon")]
    public float STOP_AIMING_AT;

    [Token(Token = "0x4000539")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    public bool OFFSET_FOLDED_WEAPON;

    [Token(Token = "0x400053A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    public double IDLING_MAX_TIME;

    [Token(Token = "0x400053B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x210")]
    public Weapon.EMalfunctionState FORCE_MALFUNCTION;

    [Token(Token = "0x400053C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x214")]
    public bool FORCE_MALFUNCTION_LOOPED;

    [Token(Token = "0x400053D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x215")]
    public bool FORCE_MALFUNCTION_ONCE;

    [Token(Token = "0x400053E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x216")]
    public bool NEXT_MALF_IS_UNKNOWN;

    [Token(Token = "0x400053F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x218")]
    public float FORCE_NEXT_MALF_CHANCE;

    [Token(Token = "0x4000540")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x21C")]
    public int FORCE_MALFUNCTION_IN_SHOT;

    [Token(Token = "0x4000541")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x220")]
    public LayerMask WEAPON_OCCLUSION_LAYERS;

    [Token(Token = "0x4000542")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x224")]
    public LayerMask WEAPON_OCCLUSION_SERVER_LAYERS;

    [Token(Token = "0x4000543")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x228")]
    public bool OVERHEAT_ALLOW_REDUCE_COI;

    [Token(Token = "0x4000544")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x229")]
    public bool OVERHEAT_ALLOW_BARREL_MOVE;

    [Token(Token = "0x4000545")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x22C")]
    public float OVERHEAT_INCREASE_MULT;

    [Token(Token = "0x4000546")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x230")]
    public float DURABILITY_LOSS_MULT;

    [Token(Token = "0x4000547")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x234")]
    public float SCOPE_ROTATION_THRESHOLD;

    [Token(Token = "0x4000548")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x238")]
    [Header("Shell Shot Extraction")]
    public Vector2 SHELLS_EXCTRACT_FORCE_X_RANGE;

    [Token(Token = "0x4000549")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x240")]
    public Vector2 SHELLS_EXCTRACT_FORCE_Y_RANGE;

    [Token(Token = "0x400054A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x248")]
    public Vector2 SHELLS_EXCTRACT_FORCE_Z_RANGE;

    [Token(Token = "0x400054B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x250")]
    public Vector2 SHELLS_EXCTRACT_ROTATION_RANGE_X;

    [Token(Token = "0x400054C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x258")]
    public Vector2 SHELLS_EXCTRACT_ROTATION_RANGE_Y;

    [Token(Token = "0x400054D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x260")]
    public Vector2 SHELLS_EXCTRACT_ROTATION_RANGE_Z;

    [Token(Token = "0x400054E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x268")]
    public float SHELL_FORCE_MULTIPLIER;

    [Token(Token = "0x400054F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x26C")]
    [Header("Shell MISFIRE Extraction")]
    public Vector2 SHELLS_MISFIRE_FORCE_X_RANGE;

    [Token(Token = "0x4000550")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x274")]
    public Vector2 SHELLS_MISFIRE_FORCE_Y_RANGE;

    [Token(Token = "0x4000551")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x27C")]
    public Vector2 SHELLS_MISFIRE_FORCE_Z_RANGE;

    [Token(Token = "0x4000552")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x284")]
    public Vector2 SHELLS_MISFIRE_ROTATION_RANGE_X;

    [Token(Token = "0x4000553")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28C")]
    public Vector2 SHELLS_MISFIRE_ROTATION_RANGE_Y;

    [Token(Token = "0x4000554")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x294")]
    public Vector2 SHELLS_MISFIRE_ROTATION_RANGE_Z;

    [Token(Token = "0x4000555")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x29C")]
    [Header("Shell JAM Extraction")]
    public Vector2 SHELLS_JAM_FORCE_X_RANGE;

    [Token(Token = "0x4000556")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A4")]
    public Vector2 SHELLS_JAM_FORCE_Y_RANGE;

    [Token(Token = "0x4000557")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2AC")]
    public Vector2 SHELLS_JAM_FORCE_Z_RANGE;

    [Token(Token = "0x4000558")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B4")]
    public Vector2 SHELLS_JAM_ROTATION_RANGE_X;

    [Token(Token = "0x4000559")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2BC")]
    public Vector2 SHELLS_JAM_ROTATION_RANGE_Y;

    [Token(Token = "0x400055A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C4")]
    public Vector2 SHELLS_JAM_ROTATION_RANGE_Z;

    [Token(Token = "0x400055B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2CC")]
    [Header("Grenade")]
    public float GrenadeForce;

    [Token(Token = "0x400055C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D0")]
    public ForceMode GrenadeForceMode;

    [Token(Token = "0x400055D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D4")]
    [Header("Visual Effects")]
    public bool PLAYER_HIT_DECALS_ENEBLED;

    [Token(Token = "0x400055E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D5")]
    public bool HIT_EFFECTS_ENABLED;

    [Token(Token = "0x400055F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D6")]
    public bool HEAT_EMITTER_ENABLED;

    [Token(Token = "0x4000560")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D7")]
    public bool SHOT_EFFECTS_ENABLED;

    [Token(Token = "0x4000561")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D8")]
    public bool DEFERRED_DECALS_ENABLED;

    [Token(Token = "0x4000562")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D9")]
    public bool STATIC_DEFERRED_DECALS_ENABLED;

    [Token(Token = "0x4000563")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E0")]
    [Header("Player")]
    public AnimationCurve SprintSpeedImitatorCurve;

    [Token(Token = "0x4000564")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E8")]
    public AnimationCurve WalkSpeedImitatorCurve;

    [Token(Token = "0x4000565")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F0")]
    public float ZombieStepSpeedModifier;

    [Token(Token = "0x4000566")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F8")]
    public AnimationCurve ObservedPlayerStepsImitatorCurve;

    [Token(Token = "0x4000567")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x300")]
    public AnimationCurve ObservedPlayerSprintImitatorCurve;

    [Token(Token = "0x4000568")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x308")]
    public float SIDESTEP_TO_MOVE_DURATION;

    [Token(Token = "0x4000569")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30C")]
    public float HumanPyramidExtraDepenetration;

    [Token(Token = "0x400056A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x310")]
    public float HumanPyramidSlopeLength;

    [Token(Token = "0x400056B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x314")]
    public bool IS_CHARACTER_SPEED_OVERRIDDEN;

    [Token(Token = "0x400056C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x318")]
    [Range(0f, 1f)]
    public float OVERRIDDEN_CHARACTER_SPEED;

    [Token(Token = "0x400056D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x31C")]
    public float PRONE_ALIGN_SPEED;

    [Token(Token = "0x400056E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x320")]
    public AnimationCurve SWAY_STRENGTH_PER_KG;

    [Token(Token = "0x400056F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x328")]
    public AnimationCurve DISPLACEMENT_STRENGTH_PER_KG;

    [Token(Token = "0x4000570")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x330")]
    public Vector2 MOUSE_LOOK_HORIZONTAL_LIMIT;

    [Token(Token = "0x4000571")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x338")]
    public Vector2 MOUSE_LOOK_VERTICAL_LIMIT;

    [Token(Token = "0x4000572")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x340")]
    public float MOUSE_LOOK_LIMIT_IN_AIMING_COEF;

    [Token(Token = "0x4000573")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x348")]
    [SerializeField]
    private EPlayerState[] NO_AIM_STATES;

    [Token(Token = "0x4000574")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x350")]
    public float DELTA_SPEED;

    [Token(Token = "0x4000575")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x354")]
    public Vector2 SWAY_DAMPING_NORMAL_DAMAGED;

    [Token(Token = "0x4000576")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x35C")]
    public Vector2 SWAY_FREQ_NORMAL_DAMAGED;

    [Token(Token = "0x4000577")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x364")]
    public float DELTA_LEVEL;

    [Token(Token = "0x4000578")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x368")]
    public float DIRECTION_LERP_SPEED;

    [Token(Token = "0x4000579")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x36C")]
    public float HANDS_TO_BODY_MAX_ANGLE;

    [Token(Token = "0x400057A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x370")]
    public float POSE_CHANGING_SPEED;

    [Token(Token = "0x400057B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x374")]
    public float TILT_CHANGING_SPEED;

    [Token(Token = "0x400057C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x378")]
    public float CHARACTER_SPEED_CHANGING_SPEED;

    [Token(Token = "0x400057D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x37C")]
    public float TRANSFORM_ROTATION_LERP_SPEED;

    [Token(Token = "0x400057E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x380")]
    public AnimationCurve DIRECTION_CURVE;

    [Token(Token = "0x400057F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x388")]
    public AnimationCurve LIFT_VELOCITY_BY_SPEED;

    [Token(Token = "0x4000580")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x390")]
    public AnimationCurve JUMP_DELAY_BY_SPEED;

    [Token(Token = "0x4000581")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x398")]
    public float AIR_MIN_SPEED;

    [Token(Token = "0x4000582")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x39C")]
    public float AIR_LERP;

    [Token(Token = "0x4000583")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3A0")]
    public LayerMask MOVEMENT_MASK;

    [Token(Token = "0x4000584")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3A4")]
    public bool MED_EFFECT_USING_PANEL;

    [Token(Token = "0x4000585")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3A5")]
    [Header("Roll State Parameters")]
    public bool UseRibcage;

    [Token(Token = "0x4000586")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3A8")]
    public Vector3 RollCheckShift;

    [Token(Token = "0x4000587")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3B4")]
    public Vector3 RollCheckSize;

    [Token(Token = "0x4000588")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C0")]
    public Vector3 ProneTiltCheckShift;

    [Token(Token = "0x4000589")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3CC")]
    public Vector3 ProneTiltCheckSize;

    [Token(Token = "0x400058A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3D8")]
    public float RollCheckGroundCastLength;

    [Token(Token = "0x400058B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3E0")]
    [Header("Ballistic")]
    public BallisticPreset[] ColliderPresets;

    [Token(Token = "0x400058C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3E8")]
    public float DECAL_SHIFT;

    [Token(Token = "0x400058D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3EC")]
    public float AIM_PROCEDURAL_INTENSITY;

    [Token(Token = "0x400058E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3F0")]
    public float PROCEDURAL_INTENSITY_AT_ZERO_LEVEL_POSE;

    [Token(Token = "0x400058F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3F4")]
    [Header("BallisticEffects")]
    public float DRAW_BLOOD_ON_WALLS_MAX_DISTANCE;

    [Token(Token = "0x4000590")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3F8")]
    public float DRAW_BLEEDING_MAX_DISTANCE;

    [Token(Token = "0x4000591")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3FC")]
    public LayerMask ENVIRONMENT_HIT_MASK;

    [Token(Token = "0x4000592")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x400")]
    public bool DRAW_DEFERRED_DECALS;

    [Token(Token = "0x4000593")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x404")]
    [Header("Door")]
    public float DOOR_BREACH_THRESHOLD;

    [Token(Token = "0x4000594")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x408")]
    [Header("Icons")]
    public StaticIcons StaticIcons;

    [Token(Token = "0x4000595")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x410")]
    public ChatSpecialIconSettings ChatSpecialIconSettings;

    [Token(Token = "0x4000596")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x418")]
    public SeasonsRanksConfig SeasonsRanksConfig;

    [Token(Token = "0x4000597")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x420")]
    public SeasonCarouselData SeasonsIntroCarouselData;

    [Token(Token = "0x4000598")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x428")]
    public SeasonCarouselData SeasonsLeaguesCarouselData;

    [Token(Token = "0x4000599")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x430")]
    public Quaternion[] LEFT_HAND_QTS;

    [Token(Token = "0x400059A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x438")]
    public Quaternion[] RIGHT_HAND_QTS;

    [Token(Token = "0x400059B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x440")]
    [Header("Culling")]
    public float CULLING_PLAYER_SPHERE_RADIUS;

    [Token(Token = "0x400059C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x444")]
    public float CULLING_PLAYER_SPHERE_DEAD_BODY_RADIUS;

    [Token(Token = "0x400059D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x448")]
    public Vector3 CULLING_PLAYER_SPHERE_SHIFT;

    [Token(Token = "0x400059E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x454")]
    public float CULLING_PLAYER_DEAD_BODY_DISTANCE;

    [Token(Token = "0x400059F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x458")]
    public float CULLING_PLAYER_DISTANCE;

    [Token(Token = "0x40005A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x45C")]
    public float CULLING_PLAYER_BALLISTICS_ANGLE;

    [Token(Token = "0x40005A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x460")]
    public float PATRONS_MANIPULATIONS_VISIBLE_DISTANCE;

    [Token(Token = "0x40005A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x464")]
    public float FLYING_SHELLS_VISIBLE_DISTANCE;

    [Token(Token = "0x40005A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x468")]
    [Header("-------- Simple character controller")]
    public float SIMPLE_CHARACTER_CONTROLLER_FIXED_DELTA_DISTANCE;

    [Token(Token = "0x40005A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x46C")]
    public LayerMask TriggersCastLayerMask;

    [Token(Token = "0x40005A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x470")]
    public LayerMask TriggersCastLayerMaskForObservedPlayers;

    [Token(Token = "0x40005A6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x474")]
    public LayerMask ServerTriggersCastLayerMask;

    [Token(Token = "0x40005A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x478")]
    public float HoboCastTimeBreakInterval;

    [Token(Token = "0x40005A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x47C")]
    public float DelayToOpenContainer;

    [Token(Token = "0x40005A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x480")]
    public float GrenadeFullSyncDelay;

    [Token(Token = "0x40005AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x484")]
    public bool DisableDoorColliderOnInteraction;

    [Token(Token = "0x40005AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x488")]
    public float AnimatorCullDistance;

    [Token(Token = "0x40005AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x490")]
    public AnimationCurve StrafeInertionCurve;

    [Token(Token = "0x40005AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x498")]
    public float StrafeInertionCoefficient;

    [Token(Token = "0x40005AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4A0")]
    [Header("Shells")]
    public ShellsSettings Shells;

    [Token(Token = "0x40005AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4A8")]
    [Tooltip(
        "This option will enable high quallity physics simulation if loot volume (size.x * size.y * size.z) is less than value\nNote: Continuous Collision Detection is only supported for Rigidbodies with Sphere-, Capsule- or BoxColliders"
    )]
    public float LootVolumeForHighQuallityPhysicsClient;

    [Token(Token = "0x40005B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4AC")]
    public float LootVolumeForHighQuallityPhysicsServer;

    [Token(Token = "0x40005B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4B0")]
    public float ThrowLootMakeVisibleDelay;

    [Token(Token = "0x40005B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4B4")]
    [Header("Corpse")]
    public float CorpseEnergyToSleep;

    [Token(Token = "0x40005B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4B8")]
    public float CorpseMaxDepenetrationVelocity;

    [Token(Token = "0x40005B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4BC")]
    public float CorpseApplyHardSyncMinDistanceSqr;

    [Token(Token = "0x40005B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C0")]
    public float MaxSmoothPhysicsDeltaTime;

    [Token(Token = "0x40005B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C8")]
    private HashSet<EPlayerState> _noAimStatesHashSet;

    [Token(Token = "0x40005B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4D0")]
    public bool DEBUG_CORPSE_PHYSICS;

    [Token(Token = "0x170001C3")]
    public static EFTHardSettings Instance
    {
        [Token(Token = "0x6000579")]
        [Address(RVA = "0x16F62D0", Offset = "0x16F4CD0", VA = "0x1816F62D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000579 token=0x6000579 RVA=0x16F62D0"); }
    }

    [Token(Token = "0x600057A")]
    [Address(RVA = "0x16F64A0", Offset = "0x16F4EA0", VA = "0x1816F64A0")]
    [AsyncStateMachine(typeof(_003CLoad_003Ed__41))]
    public static Task Load()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600057A token=0x600057A RVA=0x16F64A0");
    }

    [Token(Token = "0x600057B")]
    [Address(RVA = "0x16F65E0", Offset = "0x16F4FE0", VA = "0x1816F65E0")]
    public static void Set(string key, string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600057B token=0x600057B RVA=0x16F65E0");
    }

    [Token(Token = "0x600057C")]
    [Address(RVA = "0x16F6AC0", Offset = "0x16F54C0", VA = "0x1816F6AC0")]
    public bool CanAimInState(EPlayerState currentStateName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600057C token=0x600057C RVA=0x16F6AC0");
    }

    [Token(Token = "0x600057D")]
    [Address(RVA = "0x16F6C20", Offset = "0x16F5620", VA = "0x1816F6C20")]
    public BallisticPreset GetPresetFromCollider(BallisticCollider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600057D token=0x600057D RVA=0x16F6C20");
    }

    [Token(Token = "0x600057E")]
    [Address(RVA = "0x16F6CC0", Offset = "0x16F56C0", VA = "0x1816F6CC0")]
    public EFTHardSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600057E token=0x600057E RVA=0x16F6CC0");
    }
}
