// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BitPacking;
using Diz.LanguageExtensions;
using EFT.Ballistics;
using EFT.CameraControl;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.Vehicle;
using Il2CppDummyDll;
using RootMotion.FinalIK;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B13")]
public class ObservedPlayerView : MonoBehaviour, IPlayer
{
    [Token(Token = "0x400EEB2")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int RaidId__BackingField;

    [Token(Token = "0x400EEB3")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private ObservedPlayerController ObservedPlayerController__BackingField;

    [Token(Token = "0x400EEB4")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly IPlayerSearchController SearchController__BackingField;

    [Token(Token = "0x400EEB5")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly PlayerRecorderController RecorderController__BackingField;

    [Token(Token = "0x400EEB6")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private string Voice__BackingField;

    [Token(Token = "0x400EEB7")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private IAnimator BodyAnimator__BackingField;

    [Token(Token = "0x400EEB8")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private PlayerAnimator PlayerAnimator__BackingField;

    [Token(Token = "0x400EEB9")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Collider[] Colliders__BackingField;

    [Token(Token = "0x400EEBA")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Transform SpectatorTransform__BackingField;

    [Token(Token = "0x400EEBB")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private ECameraType VisibleToCameraType__BackingField;

    [Token(Token = "0x400EEBC")]
    [FieldOffset(Offset = "0x6C")]
    [CompilerGenerated]
    private bool IsVisibleToCamera__BackingField;

    [Token(Token = "0x400EEBD")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private float WorldTime__BackingField;

    [Token(Token = "0x400EEBE")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private IAIData AIData__BackingField;

    [Token(Token = "0x400EEBF")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private EPlayerBtrState BtrState__BackingField;

    [Token(Token = "0x400EEC0")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private BTRSide BtrInteractionSide__BackingField;

    [Token(Token = "0x400EEC1")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private int Id__BackingField;

    [Token(Token = "0x400EEC2")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private string GroupId__BackingField;

    [Token(Token = "0x400EEC3")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private string TeamId__BackingField;

    [Token(Token = "0x400EEC4")]
    [FieldOffset(Offset = "0xA8")]
    public float RibcageScaleCurrent;

    [Token(Token = "0x400EEC5")]
    [FieldOffset(Offset = "0xAC")]
    public float RibcageScaleCurrentTarget;

    [Token(Token = "0x400EEC6")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private bool UsedSimplifiedSkeleton__BackingField;

    [Token(Token = "0x400EEC7")]
    [FieldOffset(Offset = "0xB1")]
    [CompilerGenerated]
    private bool UnlootedCorpseOnDeath__BackingField;

    [Token(Token = "0x400EEC8")]
    [FieldOffset(Offset = "0xB4")]
    [CompilerGenerated]
    private EPlayerSide Side__BackingField;

    [Token(Token = "0x400EEC9")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private PlayerLoyaltyData Loyalty__BackingField;

    [Token(Token = "0x400EECA")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private bool IsAI__BackingField;

    [Token(Token = "0x400EECB")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private string ProfileId__BackingField;

    [Token(Token = "0x400EECC")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private string VoipID__BackingField;

    [Token(Token = "0x400EECD")]
    [FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private string NickName__BackingField;

    [Token(Token = "0x400EECE")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private string AccountId__BackingField;

    [Token(Token = "0x400EECF")]
    [FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private readonly Dictionary<BodyPartType, EnemyPart> MainParts__BackingField;

    [Token(Token = "0x400EED0")]
    [FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private PlayerBones PlayerBones__BackingField;

    [Token(Token = "0x400EED1")]
    [FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private PlayerBody PlayerBody__BackingField;

    [Token(Token = "0x400EED2")]
    [FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private ICharacterController CharacterController__BackingField;

    [Token(Token = "0x400EED3")]
    [FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private bool IsSpectateTarget__BackingField;

    [Token(Token = "0x400EED4")]
    [FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private FirearmsAnimator FirearmsAnimator__BackingField;

    [Token(Token = "0x400EED5")]
    [FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private Action<IPlayer> m_OnIPlayerDeadOrUnspawn;

    [Token(Token = "0x400EED6")]
    [FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private bool IsInBufferZone__BackingField;

    [Token(Token = "0x400EED7")]
    [FieldOffset(Offset = "0x121")]
    [CompilerGenerated]
    private readonly bool StateIsSuitableForHandInput__BackingField;

    [Token(Token = "0x400EED8")]
    [FieldOffset(Offset = "0x128")]
    private Transform _playerLookRaycastTransform;

    [Token(Token = "0x400EED9")]
    [FieldOffset(Offset = "0x130")]
    private byte _channelIndex;

    [Token(Token = "0x400EEDA")]
    [FieldOffset(Offset = "0x138")]
    private IAnimator[] _animators;

    [Token(Token = "0x400EEDB")]
    [FieldOffset(Offset = "0x140")]
    private readonly List<BodyRenderer> _preAllocatedRenderersList;

    [Token(Token = "0x400EEDC")]
    [FieldOffset(Offset = "0x148")]
    private HitReaction _hitReaction;

    [Token(Token = "0x400EEDD")]
    [FieldOffset(Offset = "0x150")]
    private FullBodyBipedIK _fbbik;

    [Token(Token = "0x400EEDE")]
    [FieldOffset(Offset = "0x158")]
    private float _turnOffFbbikAt;

    [Token(Token = "0x400EEDF")]
    [FieldOffset(Offset = "0x160")]
    private readonly ObservedPlayerBatchTorsoReaction _batchTorsoReaction;

    [Token(Token = "0x400EEE0")]
    [FieldOffset(Offset = "0x168")]
    private ObservedPlayerBodyReactionFrameInput _torsoReactionFrameInput;

    [Token(Token = "0x400EEE1")]
    [FieldOffset(Offset = "0x1F8")]
    private bool _torsoReactionFrameReady;

    [Token(Token = "0x400EEE2")]
    [FieldOffset(Offset = "0x200")]
    private BundleAnimationBones _bundleAnimationBones;

    [Token(Token = "0x400EEE3")]
    [FieldOffset(Offset = "0x208")]
    private bool _isCapsuleVisible;

    [Token(Token = "0x400EEE4")]
    [FieldOffset(Offset = "0x209")]
    private bool _isInventoryOpened;

    [Token(Token = "0x400EEE5")]
    [FieldOffset(Offset = "0x20A")]
    private bool _isInventoryOperation;

    [Token(Token = "0x400EEE6")]
    [FieldOffset(Offset = "0x210")]
    public PhysicalBase Physical;

    [Token(Token = "0x400EEE7")]
    [FieldOffset(Offset = "0x218")]
    private BodyDetailTrauma _detailTrauma;

    [Token(Token = "0x400EEE8")]
    private const float FBB_IK_COOLDOWN = 0.6f;

    [Token(Token = "0x400EEE9")]
    [FieldOffset(Offset = "0x0")]
    private static readonly List<ObservedPlayerView> _activeViews;

    [Token(Token = "0x400EEEA")]
    [FieldOffset(Offset = "0x8")]
    private static int _lastBatchLateUpdateFrame;

    [Token(Token = "0x400EEEB")]
    [FieldOffset(Offset = "0xC")]
    private static bool _isBatchLateUpdateRunning;

    [Token(Token = "0x400EEEC")]
    [FieldOffset(Offset = "0x220")]
    private bool _lateUpdateSkipped;

    [Token(Token = "0x400EEED")]
    [FieldOffset(Offset = "0x221")]
    private bool _lateUpdateNeedsBundlePreStep;

    [Token(Token = "0x400EEEE")]
    [FieldOffset(Offset = "0x222")]
    private bool _lateUpdateNeedsIkPostStep;

    [Token(Token = "0x400EEEF")]
    [FieldOffset(Offset = "0x224")]
    private float _lateUpdateDistance;

    [Token(Token = "0x400EEF0")]
    [FieldOffset(Offset = "0x228")]
    private FollowerCullingObject _cullingObject;

    [Token(Token = "0x400EEF1")]
    [FieldOffset(Offset = "0x230")]
    private List<DisablerCullingObject> _enteredCullingZones;

    [Token(Token = "0x170028E3")]
    public int RaidId
    {
        [Token(Token = "0x6010D9F")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D9F nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RaidId__BackingField;
        }
        [Token(Token = "0x6010DA0")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010DA0 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.RaidId__BackingField = value;
        }
    }

    [Token(Token = "0x170028E4")]
    public Vector3 PlayerColliderCenter
    {
        [Token(Token = "0x6010DA1")]
        [Address(RVA = "0xFD3840", Offset = "0xFD2240", VA = "0x180FD3840")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DA1 token=0x6010DA1 RVA=0xFD3840"); }
    }

    [Token(Token = "0x170028E5")]
    public ObservedPlayerController ObservedPlayerController
    {
        [Token(Token = "0x6010DA2")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DA2 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ObservedPlayerController__BackingField;
        }
        [Token(Token = "0x6010DA3")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DA3 token=0x6010DA3 RVA=0x7246B0"); }
    }

    [Token(Token = "0x170028E6")]
    public InventoryController InventoryController
    {
        [Token(Token = "0x6010DA4")]
        [Address(RVA = "0xA97BC0", Offset = "0xA965C0", VA = "0x180A97BC0", Slot = "21")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DA4 token=0x6010DA4 RVA=0xA97BC0"); }
    }

    [Token(Token = "0x170028E7")]
    public IPlayerSearchController SearchController
    {
        [Token(Token = "0x6010DA5")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "22")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DA5 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SearchController__BackingField;
        }
    }

    [Token(Token = "0x170028E8")]
    public PlayerRecorderController RecorderController
    {
        [Token(Token = "0x6010DA6")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "24")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DA6 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RecorderController__BackingField;
        }
    }

    [Token(Token = "0x170028E9")]
    public string Voice
    {
        [Token(Token = "0x6010DA7")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DA7 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Voice__BackingField;
        }
        [Token(Token = "0x6010DA8")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DA8 token=0x6010DA8 RVA=0x7397B0"); }
    }

    [Token(Token = "0x170028EA")]
    public IAnimator BodyAnimator
    {
        [Token(Token = "0x6010DA9")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DA9 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BodyAnimator__BackingField;
        }
        [Token(Token = "0x6010DAA")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DAA token=0x6010DAA RVA=0x718790"); }
    }

    [Token(Token = "0x170028EB")]
    public PlayerAnimator PlayerAnimator
    {
        [Token(Token = "0x6010DAB")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DAB nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerAnimator__BackingField;
        }
        [Token(Token = "0x6010DAC")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DAC token=0x6010DAC RVA=0x7226F0"); }
    }

    [Token(Token = "0x170028EC")]
    public Ray InteractionRay
    {
        [Token(Token = "0x6010DAD")]
        [Address(RVA = "0xFD3900", Offset = "0xFD2300", VA = "0x180FD3900")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DAD token=0x6010DAD RVA=0xFD3900"); }
    }

    [Token(Token = "0x170028ED")]
    public Collider[] Colliders
    {
        [Token(Token = "0x6010DAE")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DAE nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Colliders__BackingField;
        }
        [Token(Token = "0x6010DAF")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DAF token=0x6010DAF RVA=0x722760"); }
    }

    [Token(Token = "0x170028EE")]
    public HitReaction HitReaction
    {
        [Token(Token = "0x6010DB0")]
        [Address(RVA = "0x8095B0", Offset = "0x807FB0", VA = "0x1808095B0")]
        get
        {
            // Reimplemented token=0x06010DB0 nativeRVA=0x8095B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._hitReaction;
        }
    }

    [Token(Token = "0x170028EF")]
    public BundleAnimationBones BundleAnimationBones
    {
        [Token(Token = "0x6010DB1")]
        [Address(RVA = "0x809EB0", Offset = "0x8088B0", VA = "0x180809EB0")]
        get
        {
            // Reimplemented token=0x06010DB1 nativeRVA=0x809EB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._bundleAnimationBones;
        }
    }

    [Token(Token = "0x170028F0")]
    public Transform SpectatorTransform
    {
        [Token(Token = "0x6010DB2")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DB2 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpectatorTransform__BackingField;
        }
        [Token(Token = "0x6010DB3")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DB3 token=0x6010DB3 RVA=0x7227D0"); }
    }

    [Token(Token = "0x170028F1")]
    public Player.EUpdateMode ArmsUpdateMode
    {
        [Token(Token = "0x6010DB4")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "49")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DB4 token=0x6010DB4 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x170028F2")]
    public EUpdateQueue ArmsUpdateQueue
    {
        [Token(Token = "0x6010DB5")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DB5 token=0x6010DB5 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x170028F3")]
    public ECameraType VisibleToCameraType
    {
        [Token(Token = "0x6010DB6")]
        [Address(RVA = "0x739D10", Offset = "0x738710", VA = "0x180739D10", Slot = "51")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DB6 nativeRVA=0x739D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VisibleToCameraType__BackingField;
        }
        [Token(Token = "0x6010DB7")]
        [Address(RVA = "0x8F0E70", Offset = "0x8EF870", VA = "0x1808F0E70")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06010DB7 nativeRVA=0x8F0E70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VisibleToCameraType__BackingField = value;
        }
    }

    [Token(Token = "0x170028F4")]
    public bool IsVisibleToCamera
    {
        [Token(Token = "0x6010DB8")]
        [Address(RVA = "0x8F0E80", Offset = "0x8EF880", VA = "0x1808F0E80", Slot = "52")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DB8 nativeRVA=0x8F0E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsVisibleToCamera__BackingField;
        }
        [Token(Token = "0x6010DB9")]
        [Address(RVA = "0x8F0E90", Offset = "0x8EF890", VA = "0x1808F0E90")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06010DB9 nativeRVA=0x8F0E90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsVisibleToCamera__BackingField = value;
        }
    }

    [Token(Token = "0x170028F5")]
    public float WorldTime
    {
        [Token(Token = "0x6010DBA")]
        [Address(RVA = "0xA6F990", Offset = "0xA6E390", VA = "0x180A6F990")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DBA nativeRVA=0xA6F990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WorldTime__BackingField;
        }
        [Token(Token = "0x6010DBB")]
        [Address(RVA = "0xFD3A80", Offset = "0xFD2480", VA = "0x180FD3A80")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06010DBB nativeRVA=0xFD3A80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WorldTime__BackingField = value;
        }
    }

    [Token(Token = "0x170028F6")]
    public IAIData AIData
    {
        [Token(Token = "0x6010DBC")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "15")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DBC nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AIData__BackingField;
        }
        [Token(Token = "0x6010DBD")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DBD token=0x6010DBD RVA=0x722910"); }
    }

    [Token(Token = "0x170028F7")]
    public EPlayerBtrState BtrState
    {
        [Token(Token = "0x6010DBE")]
        [Address(RVA = "0xBAC3F0", Offset = "0xBAADF0", VA = "0x180BAC3F0", Slot = "37")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DBE nativeRVA=0xBAC3F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BtrState__BackingField;
        }
        [Token(Token = "0x6010DBF")]
        [Address(RVA = "0xBAC400", Offset = "0xBAAE00", VA = "0x180BAC400", Slot = "38")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06010DBF nativeRVA=0xBAC400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BtrState__BackingField = value;
        }
    }

    [Token(Token = "0x170028F8")]
    public BTRSide BtrInteractionSide
    {
        [Token(Token = "0x6010DC0")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DC0 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BtrInteractionSide__BackingField;
        }
        [Token(Token = "0x6010DC1")]
        [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DC1 token=0x6010DC1 RVA=0x7229E0"); }
    }

    [Token(Token = "0x170028F9")]
    public int Id
    {
        [Token(Token = "0x6010DC2")]
        [Address(RVA = "0x85C030", Offset = "0x85AA30", VA = "0x18085C030", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DC2 nativeRVA=0x85C030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
        [Token(Token = "0x6010DC3")]
        [Address(RVA = "0x85C040", Offset = "0x85AA40", VA = "0x18085C040")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010DC3 nativeRVA=0x85C040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Id__BackingField = value;
        }
    }

    [Token(Token = "0x170028FA")]
    public string GroupId
    {
        [Token(Token = "0x6010DC4")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DC4 nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GroupId__BackingField;
        }
        [Token(Token = "0x6010DC5")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DC5 token=0x6010DC5 RVA=0x722AA0"); }
    }

    [Token(Token = "0x170028FB")]
    public string TeamId
    {
        [Token(Token = "0x6010DC6")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DC6 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TeamId__BackingField;
        }
        [Token(Token = "0x6010DC7")]
        [Address(RVA = "0x722B00", Offset = "0x721500", VA = "0x180722B00")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DC7 token=0x6010DC7 RVA=0x722B00"); }
    }

    [Token(Token = "0x170028FC")]
    public Vector3 LookDirection
    {
        [Token(Token = "0x6010DC8")]
        [Address(RVA = "0xFD3A90", Offset = "0xFD2490", VA = "0x180FD3A90", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DC8 token=0x6010DC8 RVA=0xFD3A90"); }
    }

    [Token(Token = "0x170028FD")]
    public IHealthController HealthController
    {
        [Token(Token = "0x6010DC9")]
        [Address(RVA = "0xFD3AE0", Offset = "0xFD24E0", VA = "0x180FD3AE0", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DC9 token=0x6010DC9 RVA=0xFD3AE0"); }
    }

    [Token(Token = "0x170028FE")]
    public Profile Profile
    {
        [Token(Token = "0x6010DCA")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "14")]
        get
        {
            // Reimplemented token=0x06010DCA nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170028FF")]
    public Vector3 Position
    {
        [Token(Token = "0x6010DCB")]
        [Address(RVA = "0xFD3B00", Offset = "0xFD2500", VA = "0x180FD3B00", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DCB token=0x6010DCB RVA=0xFD3B00"); }
        [Token(Token = "0x6010DCC")]
        [Address(RVA = "0xFD3B50", Offset = "0xFD2550", VA = "0x180FD3B50")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DCC token=0x6010DCC RVA=0xFD3B50"); }
    }

    [Token(Token = "0x17002900")]
    public BifacialTransform Transform
    {
        [Token(Token = "0x6010DCD")]
        [Address(RVA = "0xFD3BA0", Offset = "0xFD25A0", VA = "0x180FD3BA0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DCD token=0x6010DCD RVA=0xFD3BA0"); }
    }

    [Token(Token = "0x17002901")]
    public BifacialTransform WeaponRoot
    {
        [Token(Token = "0x6010DCE")]
        [Address(RVA = "0xFD3BD0", Offset = "0xFD25D0", VA = "0x180FD3BD0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DCE token=0x6010DCE RVA=0xFD3BD0"); }
    }

    [Token(Token = "0x17002902")]
    public Quaternion HandsRotation
    {
        [Token(Token = "0x6010DCF")]
        [Address(RVA = "0xFD3C00", Offset = "0xFD2600", VA = "0x180FD3C00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DCF token=0x6010DCF RVA=0xFD3C00"); }
    }

    [Token(Token = "0x17002903")]
    public bool UsedSimplifiedSkeleton
    {
        [Token(Token = "0x6010DD0")]
        [Address(RVA = "0xBD0070", Offset = "0xBCEA70", VA = "0x180BD0070")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DD0 nativeRVA=0xBD0070.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UsedSimplifiedSkeleton__BackingField;
        }
        [Token(Token = "0x6010DD1")]
        [Address(RVA = "0xBD0080", Offset = "0xBCEA80", VA = "0x180BD0080")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06010DD1 nativeRVA=0xBD0080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.UsedSimplifiedSkeleton__BackingField = value;
        }
    }

    [Token(Token = "0x17002904")]
    public bool UnlootedCorpseOnDeath
    {
        [Token(Token = "0x6010DD2")]
        [Address(RVA = "0xFCDB30", Offset = "0xFCC530", VA = "0x180FCDB30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DD2 nativeRVA=0xFCDB30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UnlootedCorpseOnDeath__BackingField;
        }
        [Token(Token = "0x6010DD3")]
        [Address(RVA = "0xFD3CD0", Offset = "0xFD26D0", VA = "0x180FD3CD0")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06010DD3 nativeRVA=0xFD3CD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.UnlootedCorpseOnDeath__BackingField = value;
        }
    }

    [Token(Token = "0x17002905")]
    public EPlayerSide Side
    {
        [Token(Token = "0x6010DD4")]
        [Address(RVA = "0x729950", Offset = "0x728350", VA = "0x180729950", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DD4 nativeRVA=0x729950.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Side__BackingField;
        }
        [Token(Token = "0x6010DD5")]
        [Address(RVA = "0x729960", Offset = "0x728360", VA = "0x180729960")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010DD5 nativeRVA=0x729960.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Side__BackingField = value;
        }
    }

    [Token(Token = "0x17002906")]
    public PlayerLoyaltyData Loyalty
    {
        [Token(Token = "0x6010DD6")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DD6 nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Loyalty__BackingField;
        }
        [Token(Token = "0x6010DD7")]
        [Address(RVA = "0x722C40", Offset = "0x721640", VA = "0x180722C40")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DD7 token=0x6010DD7 RVA=0x722C40"); }
    }

    [Token(Token = "0x17002907")]
    public bool IsAI
    {
        [Token(Token = "0x6010DD8")]
        [Address(RVA = "0xB25070", Offset = "0xB23A70", VA = "0x180B25070", Slot = "17")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DD8 nativeRVA=0xB25070.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsAI__BackingField;
        }
        [Token(Token = "0x6010DD9")]
        [Address(RVA = "0xB25080", Offset = "0xB23A80", VA = "0x180B25080")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010DD9 nativeRVA=0xB25080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsAI__BackingField = value;
        }
    }

    [Token(Token = "0x17002908")]
    public string ProfileId
    {
        [Token(Token = "0x6010DDA")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10", Slot = "19")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DDA nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProfileId__BackingField;
        }
        [Token(Token = "0x6010DDB")]
        [Address(RVA = "0x722D20", Offset = "0x721720", VA = "0x180722D20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DDB token=0x6010DDB RVA=0x722D20"); }
    }

    [Token(Token = "0x17002909")]
    public string VoipID
    {
        [Token(Token = "0x6010DDC")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DDC nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VoipID__BackingField;
        }
        [Token(Token = "0x6010DDD")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DDD token=0x6010DDD RVA=0x722D80"); }
    }

    [Token(Token = "0x1700290A")]
    public string NickName
    {
        [Token(Token = "0x6010DDE")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DDE nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NickName__BackingField;
        }
        [Token(Token = "0x6010DDF")]
        [Address(RVA = "0x722DF0", Offset = "0x7217F0", VA = "0x180722DF0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DDF token=0x6010DDF RVA=0x722DF0"); }
    }

    [Token(Token = "0x1700290B")]
    public string AccountId
    {
        [Token(Token = "0x6010DE0")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50", Slot = "20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DE0 nativeRVA=0x722E50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AccountId__BackingField;
        }
        [Token(Token = "0x6010DE1")]
        [Address(RVA = "0x722E60", Offset = "0x721860", VA = "0x180722E60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DE1 token=0x6010DE1 RVA=0x722E60"); }
    }

    [Token(Token = "0x1700290C")]
    public Dictionary<BodyPartType, EnemyPart> MainParts
    {
        [Token(Token = "0x6010DE2")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0", Slot = "18")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DE2 nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MainParts__BackingField;
        }
    }

    [Token(Token = "0x1700290D")]
    public IAnimator BodyAnimatorCommon
    {
        [Token(Token = "0x6010DE3")]
        [Address(RVA = "0xFD3CE0", Offset = "0xFD26E0", VA = "0x180FD3CE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DE3 token=0x6010DE3 RVA=0xFD3CE0"); }
    }

    [Token(Token = "0x1700290E")]
    public bool IsYourPlayer
    {
        [Token(Token = "0x6010DE4")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "26")]
        get
        {
            // Reimplemented token=0x06010DE4 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700290F")]
    public IAnimator ArmsAnimatorCommon
    {
        [Token(Token = "0x6010DE5")]
        [Address(RVA = "0xFD3D10", Offset = "0xFD2710", VA = "0x180FD3D10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DE5 token=0x6010DE5 RVA=0xFD3D10"); }
    }

    [Token(Token = "0x17002910")]
    public PlayerBones PlayerBones
    {
        [Token(Token = "0x6010DE6")]
        [Address(RVA = "0x722F30", Offset = "0x721930", VA = "0x180722F30", Slot = "25")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DE6 nativeRVA=0x722F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerBones__BackingField;
        }
        [Token(Token = "0x6010DE7")]
        [Address(RVA = "0x722F40", Offset = "0x721940", VA = "0x180722F40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DE7 token=0x6010DE7 RVA=0x722F40"); }
    }

    [Token(Token = "0x17002911")]
    public PlayerBody PlayerBody
    {
        [Token(Token = "0x6010DE8")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0", Slot = "27")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DE8 nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerBody__BackingField;
        }
        [Token(Token = "0x6010DE9")]
        [Address(RVA = "0x722FB0", Offset = "0x7219B0", VA = "0x180722FB0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DE9 token=0x6010DE9 RVA=0x722FB0"); }
    }

    [Token(Token = "0x17002912")]
    public ICharacterController CharacterController
    {
        [Token(Token = "0x6010DEA")]
        [Address(RVA = "0x723010", Offset = "0x721A10", VA = "0x180723010", Slot = "28")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DEA nativeRVA=0x723010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CharacterController__BackingField;
        }
        [Token(Token = "0x6010DEB")]
        [Address(RVA = "0x723020", Offset = "0x721A20", VA = "0x180723020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DEB token=0x6010DEB RVA=0x723020"); }
    }

    [Token(Token = "0x17002913")]
    public bool IsVisible
    {
        [Token(Token = "0x6010DEC")]
        [Address(RVA = "0xFD3D40", Offset = "0xFD2740", VA = "0x180FD3D40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DEC token=0x6010DEC RVA=0xFD3D40"); }
    }

    [Token(Token = "0x17002914")]
    public byte ChannelIndex
    {
        [Token(Token = "0x6010DED")]
        [Address(RVA = "0x776F50", Offset = "0x775950", VA = "0x180776F50")]
        get
        {
            // Reimplemented token=0x06010DED nativeRVA=0x776F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._channelIndex;
        }
    }

    [Token(Token = "0x17002915")]
    public bool IsSpectateTarget
    {
        [Token(Token = "0x6010DEE")]
        [Address(RVA = "0x8D8CE0", Offset = "0x8D76E0", VA = "0x1808D8CE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DEE nativeRVA=0x8D8CE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsSpectateTarget__BackingField;
        }
        [Token(Token = "0x6010DEF")]
        [Address(RVA = "0xD07BD0", Offset = "0xD065D0", VA = "0x180D07BD0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010DEF nativeRVA=0xD07BD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsSpectateTarget__BackingField = value;
        }
    }

    [Token(Token = "0x17002916")]
    public FirearmsAnimator FirearmsAnimator
    {
        [Token(Token = "0x6010DFA")]
        [Address(RVA = "0x702DA0", Offset = "0x7017A0", VA = "0x180702DA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DFA nativeRVA=0x702DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FirearmsAnimator__BackingField;
        }
        [Token(Token = "0x6010DFB")]
        [Address(RVA = "0x7230F0", Offset = "0x721AF0", VA = "0x1807230F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DFB token=0x6010DFB RVA=0x7230F0"); }
    }

    [Token(Token = "0x17002917")]
    public bool IsInBufferZone
    {
        [Token(Token = "0x6010DFE")]
        [Address(RVA = "0x702E20", Offset = "0x701820", VA = "0x180702E20", Slot = "35")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010DFE nativeRVA=0x702E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInBufferZone__BackingField;
        }
        [Token(Token = "0x6010DFF")]
        [Address(RVA = "0xFD49E0", Offset = "0xFD33E0", VA = "0x180FD49E0", Slot = "36")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06010DFF nativeRVA=0xFD49E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInBufferZone__BackingField = value;
        }
    }

    [Token(Token = "0x17002918")]
    public bool StateIsSuitableForHandInput
    {
        [Token(Token = "0x6010E00")]
        [Address(RVA = "0xFD49F0", Offset = "0xFD33F0", VA = "0x180FD49F0", Slot = "39")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010E00 nativeRVA=0xFD49F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StateIsSuitableForHandInput__BackingField;
        }
    }

    [Token(Token = "0x17002919")]
    public Vector2 Rotation
    {
        [Token(Token = "0x6010E06")]
        [Address(RVA = "0xFD4B70", Offset = "0xFD3570", VA = "0x180FD4B70", Slot = "44")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E06 token=0x6010E06 RVA=0xFD4B70"); }
    }

    [Token(Token = "0x1700291A")]
    public Vector3 Velocity
    {
        [Token(Token = "0x6010E08")]
        [Address(RVA = "0xFD4D20", Offset = "0xFD3720", VA = "0x180FD4D20", Slot = "46")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E08 token=0x6010E08 RVA=0xFD4D20"); }
    }

    [Token(Token = "0x1700291B")]
    public bool IsInventoryOpened
    {
        [Token(Token = "0x6010E09")]
        [Address(RVA = "0xFD4D70", Offset = "0xFD3770", VA = "0x180FD4D70")]
        get
        {
            // Reimplemented token=0x06010E09 nativeRVA=0xFD4D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isInventoryOpened;
        }
    }

    [Token(Token = "0x1700291C")]
    public bool IsInventoryOperation
    {
        [Token(Token = "0x6010E0A")]
        [Address(RVA = "0xFD4D80", Offset = "0xFD3780", VA = "0x180FD4D80")]
        get
        {
            // Reimplemented token=0x06010E0A nativeRVA=0xFD4D80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isInventoryOperation;
        }
    }

    [Token(Token = "0x1700291D")]
    public float TorsoReactionPitchDegrees
    {
        [Token(Token = "0x6010E18")]
        [Address(RVA = "0xFD6E30", Offset = "0xFD5830", VA = "0x180FD6E30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E18 token=0x6010E18 RVA=0xFD6E30"); }
    }

    [Token(Token = "0x1700291E")]
    public bool IsTorsoReactionPipelineActive
    {
        [Token(Token = "0x6010E1C")]
        [Address(RVA = "0xFD7080", Offset = "0xFD5A80", VA = "0x180FD7080")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E1C token=0x6010E1C RVA=0xFD7080"); }
    }

    [Token(Token = "0x1700291F")]
    private bool IsVisibleByCullingZones
    {
        [Token(Token = "0x6010E27")]
        [Address(RVA = "0xFD7A60", Offset = "0xFD6460", VA = "0x180FD7A60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E27 token=0x6010E27 RVA=0xFD7A60"); }
    }

    [Token(Token = "0x1400033E")]
    public event Action<IPlayer> OnIPlayerDeadOrUnspawn
    {
        [Token(Token = "0x6010DFC")]
        [Address(RVA = "0xFD47A0", Offset = "0xFD31A0", VA = "0x180FD47A0", Slot = "33")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DFC token=0x6010DFC RVA=0xFD47A0"); }
        [Token(Token = "0x6010DFD")]
        [Address(RVA = "0xFD48C0", Offset = "0xFD32C0", VA = "0x180FD48C0", Slot = "34")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DFD token=0x6010DFD RVA=0xFD48C0"); }
    }

    [Token(Token = "0x6010DF0")]
    [Address(RVA = "0xFD3D10", Offset = "0xFD2710", VA = "0x180FD3D10", Slot = "47")]
    public IAnimator GetArmsAnimatorCommon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DF0 token=0x6010DF0 RVA=0xFD3D10");
    }

    [Token(Token = "0x6010DF1")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "30")]
    public RadioTransmitterRecodableComponent FindRadioTransmitter()
    {
        // Reimplemented token=0x06010DF1 nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x6010DF2")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "31")]
    public CultistAmulet FindCultistAmulet()
    {
        // Reimplemented token=0x06010DF2 nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x6010DF3")]
    [Address(RVA = "0x80C2D0", Offset = "0x80ACD0", VA = "0x18080C2D0", Slot = "32")]
    public bool HasMarkOfUnknown(out MarkOfUnknown markOfUnknown)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DF3 token=0x6010DF3 RVA=0x80C2D0");
    }

    [Token(Token = "0x6010DF4")]
    [Address(RVA = "0xFD3CE0", Offset = "0xFD26E0", VA = "0x180FD3CE0")]
    public IAnimator GetBodyAnimatorCommon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DF4 token=0x6010DF4 RVA=0xFD3CE0");
    }

    [Token(Token = "0x6010DF5")]
    [Address(RVA = "0xFD3E40", Offset = "0xFD2840", VA = "0x180FD3E40", Slot = "48")]
    public void SetArmsAnimatorCommon(IAnimator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DF5 token=0x6010DF5 RVA=0xFD3E40");
    }

    [Token(Token = "0x6010DF6")]
    [Address(RVA = "0xFD3EB0", Offset = "0xFD28B0", VA = "0x180FD3EB0")]
    public void ApplySpectating(bool spectate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DF6 token=0x6010DF6 RVA=0xFD3EB0");
    }

    [Token(Token = "0x6010DF7")]
    [Address(RVA = "0xFD4700", Offset = "0xFD3100", VA = "0x180FD4700")]
    private bool IsOutToIdleState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DF7 token=0x6010DF7 RVA=0xFD4700");
    }

    [Token(Token = "0x6010DF8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void SetOutToIdleEndStateForce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DF8 token=0x6010DF8 RVA=0x6C2000");
    }

    [Token(Token = "0x6010DF9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "29")]
    public void OnDeserializeFromServer(byte channelId, IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010DF9 token=0x6010DF9 RVA=0x6C2000");
    }

    [Token(Token = "0x6010E01")]
    [Address(RVA = "0xFD4A00", Offset = "0xFD3400", VA = "0x180FD4A00", Slot = "40")]
    public void SetInteractInHands(EInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E01 token=0x6010E01 RVA=0xFD4A00");
    }

    [Token(Token = "0x6010E02")]
    [Address(RVA = "0xFD4B00", Offset = "0xFD3500", VA = "0x180FD4B00")]
    public void ResetGestureInHands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E02 token=0x6010E02 RVA=0xFD4B00");
    }

    [Token(Token = "0x6010E03")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "41")]
    public void PlantItemLocalOnly(Item item, string zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E03 token=0x6010E03 RVA=0x6C2000");
    }

    [Token(Token = "0x6010E04")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "42")]
    public void UpdateInteractionCast()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E04 token=0x6010E04 RVA=0x6C2000");
    }

    [Token(Token = "0x6010E05")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "43")]
    public void HandleFlareSuccessEvent(Vector3 position, AmmoTemplate ammoTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E05 token=0x6010E05 RVA=0x6C2000");
    }

    [Token(Token = "0x6010E07")]
    [Address(RVA = "0xFD4BC0", Offset = "0xFD35C0", VA = "0x180FD4BC0", Slot = "45")]
    public Vector3 PlayerColliderPointOnCenterAxis(float relativeHeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E07 token=0x6010E07 RVA=0xFD4BC0");
    }

    [Token(Token = "0x6010E0B")]
    [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
    public void SetController(ObservedPlayerController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E0B token=0x6010E0B RVA=0x7246B0");
    }

    [Token(Token = "0x6010E0C")]
    public static TObservedPlayerView Create<TObservedPlayerView>(int playerId, ObservedPlayerSpawnMessage message)
        where TObservedPlayerView : ObservedPlayerView
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E0C token=0x6010E0C RVA=unavailable");
    }

    [Token(Token = "0x6010E0D")]
    [Address(RVA = "0xFD4D90", Offset = "0xFD3790", VA = "0x180FD4D90")]
    public static void RunBatchLateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E0D token=0x6010E0D RVA=0xFD4D90");
    }

    [Token(Token = "0x6010E0E")]
    [Address(RVA = "0xFD5930", Offset = "0xFD4330", VA = "0x180FD5930")]
    private static void FlushPendingShotEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E0E token=0x6010E0E RVA=0xFD5930");
    }

    [Token(Token = "0x6010E0F")]
    [Address(RVA = "0xFD5B40", Offset = "0xFD4540", VA = "0x180FD5B40")]
    private void LateUpdatePreBatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E0F token=0x6010E0F RVA=0xFD5B40");
    }

    [Token(Token = "0x6010E10")]
    [Address(RVA = "0xFD5EF0", Offset = "0xFD48F0", VA = "0x180FD5EF0")]
    private void LateUpdateMidBatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E10 token=0x6010E10 RVA=0xFD5EF0");
    }

    [Token(Token = "0x6010E11")]
    [Address(RVA = "0xFD5F40", Offset = "0xFD4940", VA = "0x180FD5F40")]
    private void LateUpdatePostBatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E11 token=0x6010E11 RVA=0xFD5F40");
    }

    [Token(Token = "0x6010E12")]
    [Address(RVA = "0xFD6310", Offset = "0xFD4D10", VA = "0x180FD6310")]
    private static void RegisterActiveView(ObservedPlayerView playerView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E12 token=0x6010E12 RVA=0xFD6310");
    }

    [Token(Token = "0x6010E13")]
    [Address(RVA = "0xFD6510", Offset = "0xFD4F10", VA = "0x180FD6510")]
    private static void UnregisterActiveView(ObservedPlayerView playerView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E13 token=0x6010E13 RVA=0xFD6510");
    }

    [Token(Token = "0x6010E14")]
    [Address(RVA = "0xFD6640", Offset = "0xFD5040", VA = "0x180FD6640")]
    public void UpdateWeaponRoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E14 token=0x6010E14 RVA=0xFD6640");
    }

    [Token(Token = "0x6010E15")]
    [Address(RVA = "0xFD6710", Offset = "0xFD5110", VA = "0x180FD6710")]
    private void PrepareAndRegisterTorsoReaction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E15 token=0x6010E15 RVA=0xFD6710");
    }

    [Token(Token = "0x6010E16")]
    [Address(RVA = "0xFD6A60", Offset = "0xFD5460", VA = "0x180FD6A60")]
    private void ConfirmTorsoReactionApplied()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E16 token=0x6010E16 RVA=0xFD6A60");
    }

    [Token(Token = "0x6010E17")]
    [Address(RVA = "0xFD6AF0", Offset = "0xFD54F0", VA = "0x180FD6AF0")]
    private void RegisterFullBodyBurst(float distance, int updateInterval)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E17 token=0x6010E17 RVA=0xFD6AF0");
    }

    [Token(Token = "0x6010E19")]
    [Address(RVA = "0xFD6E70", Offset = "0xFD5870", VA = "0x180FD6E70")]
    public bool TryGetTorsoWeaponCounterRootRotation(out Quaternion counterRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E19 token=0x6010E19 RVA=0xFD6E70");
    }

    [Token(Token = "0x6010E1A")]
    [Address(RVA = "0xFD6EE0", Offset = "0xFD58E0", VA = "0x180FD6EE0")]
    public void ApplyExternalTorsoHitImpulse(Vector3 worldForce, EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E1A token=0x6010E1A RVA=0xFD6EE0");
    }

    [Token(Token = "0x6010E1B")]
    [Address(RVA = "0xFD7050", Offset = "0xFD5A50", VA = "0x180FD7050")]
    private Transform GetTorsoReactionBodyTransform()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E1B token=0x6010E1B RVA=0xFD7050");
    }

    [Token(Token = "0x6010E1D")]
    [Address(RVA = "0xFD7090", Offset = "0xFD5A90", VA = "0x180FD7090")]
    private bool IsTorsoReactionEligible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E1D token=0x6010E1D RVA=0xFD7090");
    }

    [Token(Token = "0x6010E1E")]
    [Address(RVA = "0xFD7130", Offset = "0xFD5B30", VA = "0x180FD7130")]
    private bool IsTorsoReactionVisible(float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E1E token=0x6010E1E RVA=0xFD7130");
    }

    [Token(Token = "0x6010E1F")]
    [Address(RVA = "0xFD7260", Offset = "0xFD5C60", VA = "0x180FD7260")]
    private bool ShouldApplyTorsoReactionImpulse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E1F token=0x6010E1F RVA=0xFD7260");
    }

    [Token(Token = "0x6010E20")]
    [Address(RVA = "0xFD73C0", Offset = "0xFD5DC0", VA = "0x180FD73C0")]
    public void SetWeaponRoot(Transform targetTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E20 token=0x6010E20 RVA=0xFD73C0");
    }

    [Token(Token = "0x6010E21")]
    [Address(RVA = "0xFD73F0", Offset = "0xFD5DF0", VA = "0x180FD73F0")]
    private void OnDurabilityChanged(ArmorDurabilityChangedCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E21 token=0x6010E21 RVA=0xFD73F0");
    }

    [Token(Token = "0x6010E22")]
    [Address(RVA = "0xFD7420", Offset = "0xFD5E20", VA = "0x180FD7420")]
    private void OnFullChangeArmor(ArmorFullChangeInfoCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E22 token=0x6010E22 RVA=0xFD7420");
    }

    [Token(Token = "0x6010E23")]
    [Address(RVA = "0xFD7450", Offset = "0xFD5E50", VA = "0x180FD7450", Slot = "23")]
    public Option<Item> FindItemById(MongoID itemId, bool checkDistance = true, bool checkOwnership = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E23 token=0x6010E23 RVA=0xFD7450");
    }

    [Token(Token = "0x6010E24")]
    [Address(RVA = "0xFD74D0", Offset = "0xFD5ED0", VA = "0x180FD74D0")]
    public void ApplyDeath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E24 token=0x6010E24 RVA=0xFD74D0");
    }

    [Token(Token = "0x6010E25")]
    [Address(RVA = "0xFD7550", Offset = "0xFD5F50", VA = "0x180FD7550")]
    private void SetupHitColliders()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E25 token=0x6010E25 RVA=0xFD7550");
    }

    [Token(Token = "0x6010E26")]
    [Address(RVA = "0xFD7680", Offset = "0xFD6080", VA = "0x180FD7680")]
    private void SetupBodyPartCollider(BodyPartCollider bodyPartCollider, bool includeChild)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E26 token=0x6010E26 RVA=0xFD7680");
    }

    [Token(Token = "0x6010E28")]
    [Address(RVA = "0xFD7C00", Offset = "0xFD6600", VA = "0x180FD7C00")]
    private void RegisterCulling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E28 token=0x6010E28 RVA=0xFD7C00");
    }

    [Token(Token = "0x6010E29")]
    [Address(RVA = "0xFD7EA0", Offset = "0xFD68A0", VA = "0x180FD7EA0")]
    private void UnregisterCulling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E29 token=0x6010E29 RVA=0xFD7EA0");
    }

    [Token(Token = "0x6010E2A")]
    [Address(RVA = "0xFD7F90", Offset = "0xFD6990", VA = "0x180FD7F90")]
    public void Execute(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E2A token=0x6010E2A RVA=0xFD7F90");
    }

    [Token(Token = "0x6010E2B")]
    [Address(RVA = "0xFD8970", Offset = "0xFD7370", VA = "0x180FD8970")]
    public void OnMakingShot(IWeapon weapon, Vector3 shotPosition, Vector3 shotDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E2B token=0x6010E2B RVA=0xFD8970");
    }

    [Token(Token = "0x6010E2C")]
    [Address(RVA = "0xFD8C30", Offset = "0xFD7630", VA = "0x180FD8C30")]
    private void CreateAnimator(Animator animator, bool isAI, WildSpawnType wildSpawnType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E2C token=0x6010E2C RVA=0xFD8C30");
    }

    [Token(Token = "0x6010E2D")]
    [Address(RVA = "0xFD8E90", Offset = "0xFD7890", VA = "0x180FD8E90")]
    private void TryToSetOverrideAnimatorController(bool isAI, WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E2D token=0x6010E2D RVA=0xFD8E90");
    }

    [Token(Token = "0x6010E2E")]
    [Address(RVA = "0xFD9550", Offset = "0xFD7F50", VA = "0x180FD9550")]
    private void SetLeftStance(SetLeftStanceCommandMessage setLeftStanceCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E2E token=0x6010E2E RVA=0xFD9550");
    }

    [Token(Token = "0x6010E2F")]
    [Address(RVA = "0xFD95D0", Offset = "0xFD7FD0", VA = "0x180FD95D0")]
    private void SetVaulting(VaultingCommandMessage vaultingCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E2F token=0x6010E2F RVA=0xFD95D0");
    }

    [Token(Token = "0x6010E30")]
    [Address(RVA = "0xFD97F0", Offset = "0xFD81F0", VA = "0x180FD97F0")]
    public void ReactionOnShot(DamageInfo shot, EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E30 token=0x6010E30 RVA=0xFD97F0");
    }

    [Token(Token = "0x6010E31")]
    [Address(RVA = "0xFDA4F0", Offset = "0xFD8EF0", VA = "0x180FDA4F0")]
    private void PresentDetailTraumaLocal(DamageInfo shot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E31 token=0x6010E31 RVA=0xFDA4F0");
    }

    [Token(Token = "0x6010E32")]
    [Address(RVA = "0xFDAB20", Offset = "0xFD9520", VA = "0x180FDAB20")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E32 token=0x6010E32 RVA=0xFDAB20");
    }

    [Token(Token = "0x6010E33")]
    [Address(RVA = "0xFDB2D0", Offset = "0xFD9CD0", VA = "0x180FDB2D0")]
    private void SetInteraction(InteractionCommandMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E33 token=0x6010E33 RVA=0xFDB2D0");
    }

    [Token(Token = "0x6010E34")]
    [Address(RVA = "0xFDB460", Offset = "0xFD9E60", VA = "0x180FDB460")]
    private void SetInventoryInteraction(InventoryInteractionCommandMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E34 token=0x6010E34 RVA=0xFDB460");
    }

    [Token(Token = "0x6010E35")]
    [Address(RVA = "0xFDB4F0", Offset = "0xFD9EF0", VA = "0x180FDB4F0")]
    public void SetMounting(MountingCommandMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E35 token=0x6010E35 RVA=0xFDB4F0");
    }

    [Token(Token = "0x6010E36")]
    [Address(RVA = "0xFDBC70", Offset = "0xFDA670", VA = "0x180FDBC70")]
    public void SetLefthandInfo(LeftHandCommandMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E36 token=0x6010E36 RVA=0xFDBC70");
    }

    [Token(Token = "0x6010E37")]
    [Address(RVA = "0xFDBDA0", Offset = "0xFDA7A0", VA = "0x180FDBDA0")]
    private void SetStationaryWeapon(SetStationaryWeaponCommandMessage setStationaryWeaponCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E37 token=0x6010E37 RVA=0xFDBDA0");
    }

    [Token(Token = "0x6010E38")]
    [Address(RVA = "0xFDBDD0", Offset = "0xFDA7D0", VA = "0x180FDBDD0")]
    public void SetAutocullVisibility(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E38 token=0x6010E38 RVA=0xFDBDD0");
    }

    [Token(Token = "0x6010E39")]
    [Address(RVA = "0xFDBEA0", Offset = "0xFDA8A0", VA = "0x180FDBEA0")]
    private void SetZombieLost()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E39 token=0x6010E39 RVA=0xFDBEA0");
    }

    [Token(Token = "0x6010E3A")]
    [Address(RVA = "0xFDBEC0", Offset = "0xFDA8C0", VA = "0x180FDBEC0")]
    public void ApplyDetailTraumaSnapshot(List<DetailTraumaStageState> stages)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E3A token=0x6010E3A RVA=0xFDBEC0");
    }

    [Token(Token = "0x6010E3B")]
    [Address(RVA = "0xFDC010", Offset = "0xFDAA10", VA = "0x180FDC010")]
    public void ApplyDetailTraumaDeath(List<DetailTraumaStageState> stages, Vector3 hitPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E3B token=0x6010E3B RVA=0xFDC010");
    }

    [Token(Token = "0x6010E3C")]
    [Address(RVA = "0xFDC110", Offset = "0xFDAB10", VA = "0x180FDC110")]
    public void DisableDetailTraumaCustomCollidersForDeath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E3C token=0x6010E3C RVA=0xFDC110");
    }

    [Token(Token = "0x6010E3D")]
    [Address(RVA = "0xFDC130", Offset = "0xFDAB30", VA = "0x180FDC130")]
    private void ApplyDetailTraumaStage(DetailTraumaStageCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E3D token=0x6010E3D RVA=0xFDC130");
    }

    [Token(Token = "0x6010E3E")]
    [Address(RVA = "0xFDC310", Offset = "0xFDAD10", VA = "0x180FDC310")]
    private bool IsLocalAggressor(int raidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E3E token=0x6010E3E RVA=0xFDC310");
    }

    [Token(Token = "0x6010E3F")]
    [Address(RVA = "0xFDC4A0", Offset = "0xFDAEA0", VA = "0x180FDC4A0")]
    private void SetZombieAlert(ZombieAlertUpdateCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E3F token=0x6010E3F RVA=0xFDC4A0");
    }

    [Token(Token = "0x6010E40")]
    [Address(RVA = "0xFDC500", Offset = "0xFDAF00", VA = "0x180FDC500")]
    private void SetZombieTurnDeltaAngle(ZombieSetTurnDeltaAngleMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E40 token=0x6010E40 RVA=0xFDC500");
    }

    [Token(Token = "0x6010E41")]
    [Address(RVA = "0xFDC530", Offset = "0xFDAF30", VA = "0x180FDC530")]
    public ObservedPlayerView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E41 token=0x6010E41 RVA=0xFDC530");
    }

    [Token(Token = "0x6010E42")]
    [Address(RVA = "0xFDC920", Offset = "0xFDB320", VA = "0x180FDC920")]
    static ObservedPlayerView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E42 token=0x6010E42 RVA=0xFDC920");
    }

    [Token(Token = "0x6010E43")]
    [Address(RVA = "0xFDCA80", Offset = "0xFDB480", VA = "0x180FDCA80")]
    [CompilerGenerated]
    private Transform _003CRegisterCulling_003Eb__262_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E43 token=0x6010E43 RVA=0xFDCA80");
    }
}
