// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using AnimationSystem.RootMotionTable;
using EFT.AssetsManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.AI;

namespace EFT;

[Token(Token = "0x2001C06")]
[DisallowMultipleComponent]
public abstract class PlayerSpiritBase : AssetPoolObject
{
    [Serializable]
    [Token(Token = "0x2001C07")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400A3D1")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400A3D2")]
        [FieldOffset(Offset = "0x8")]
        public static Action<Vector3> _003C_003E9__35_37;

        [Token(Token = "0x400A3D3")]
        [FieldOffset(Offset = "0x10")]
        public static Action<Quaternion> _003C_003E9__35_39;

        [Token(Token = "0x400A3D4")]
        [FieldOffset(Offset = "0x18")]
        public static Action<Vector3, Quaternion> _003C_003E9__35_40;

        [Token(Token = "0x600BA96")]
        [Address(RVA = "0x8DF630", Offset = "0x8DE030", VA = "0x1808DF630")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA96 token=0x600BA96 RVA=0x8DF630");
        }

        [Token(Token = "0x600BA97")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA97 token=0x600BA97 RVA=0x6C2000");
        }

        [Token(Token = "0x600BA98")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CInit_003Eb__35_37(Vector3 value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA98 token=0x600BA98 RVA=0x6C2000");
        }

        [Token(Token = "0x600BA99")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CInit_003Eb__35_39(Quaternion value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA99 token=0x600BA99 RVA=0x6C2000");
        }

        [Token(Token = "0x600BA9A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CInit_003Eb__35_40(Vector3 pos, Quaternion rot)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA9A token=0x600BA9A RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400A3B7")]
    [FieldOffset(Offset = "0x90")]
    public Animator BodyAnimator;

    [Token(Token = "0x400A3B8")]
    [FieldOffset(Offset = "0x98")]
    private IAnimator _bodyAnimatorWrapper;

    [Token(Token = "0x400A3B9")]
    [FieldOffset(Offset = "0xA0")]
    [HideInInspector]
    public IAnimator ArmsAnimator;

    [Token(Token = "0x400A3BA")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    protected Transform _bodyTransform;

    [Token(Token = "0x400A3BB")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    protected Transform _animatedTransform;

    [Token(Token = "0x400A3BC")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    protected RootMotionBlendTable RootMotionTable;

    [Token(Token = "0x400A3BD")]
    [FieldOffset(Offset = "0xC0")]
    [HideInInspector]
    public Vector2 LookRotation;

    [Token(Token = "0x400A3BE")]
    [FieldOffset(Offset = "0xC8")]
    [HideInInspector]
    public Vector2 PreviousLookRotation;

    [Token(Token = "0x400A3BF")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    protected CharacterControllerSpawner _characterControllerSpawner;

    [Token(Token = "0x400A3C0")]
    [FieldOffset(Offset = "0xD8")]
    protected ICharacterController _characterController;

    [Token(Token = "0x400A3C1")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    public PlayerSpiritAura PlayerSpiritAura;

    [Token(Token = "0x400A3C2")]
    [FieldOffset(Offset = "0xE8")]
    public NavMeshAgent NavMeshAgent;

    [Token(Token = "0x400A3C3")]
    [FieldOffset(Offset = "0xF0")]
    public PlayerSpiritBones Bones;

    [Token(Token = "0x400A3C4")]
    [FieldOffset(Offset = "0xF8")]
    protected float _armsLength;

    [Token(Token = "0x400A3C5")]
    public const int FOOTPRINTS_POOL_LENGTH = 300;

    [Token(Token = "0x400A3C6")]
    [FieldOffset(Offset = "0x0")]
    public static int PLAYER_FOOTPRINTS_HISTORY_LENGTH;

    [Token(Token = "0x400A3C7")]
    [FieldOffset(Offset = "0x4")]
    public static int BOT_FOOTPRINTS_HISTORY_LENGTH;

    [Token(Token = "0x400A3C8")]
    [FieldOffset(Offset = "0x100")]
    [HideInInspector]
    public Player _player;

    [Token(Token = "0x400A3C9")]
    [FieldOffset(Offset = "0x108")]
    protected bool _isActive;

    [Token(Token = "0x400A3CA")]
    [FieldOffset(Offset = "0x109")]
    protected bool _isBodyAnimatorUpdating;

    [Token(Token = "0x400A3CB")]
    [FieldOffset(Offset = "0x10A")]
    protected bool _updateFastAnimator;

    [Token(Token = "0x400A3CC")]
    [FieldOffset(Offset = "0x110")]
    private CharacterControllerSpawner.Mode _characterControllerMode;

    [Token(Token = "0x400A3CD")]
    [FieldOffset(Offset = "0x118")]
    private CharacterControllerSpawner.Mode _disconnectedCharacterControllerMode;

    [Token(Token = "0x400A3CE")]
    [FieldOffset(Offset = "0x120")]
    private bool _isInDisconnectedMode;

    [Token(Token = "0x400A3CF")]
    [FieldOffset(Offset = "0x121")]
    private bool _needAuraUpdate;

    [Token(Token = "0x400A3D0")]
    [FieldOffset(Offset = "0x122")]
    private bool PlayerSynced;

    [Token(Token = "0x17001BFF")]
    public virtual IAnimator BodyAnimatorWrapper
    {
        [Token(Token = "0x600BA3F")]
        [Address(RVA = "0x8D8C10", Offset = "0x8D7610", VA = "0x1808D8C10", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA3F token=0x600BA3F RVA=0x8D8C10"); }
    }

    [Token(Token = "0x17001C00")]
    public ICharacterController CharacterController
    {
        [Token(Token = "0x600BA40")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        get
        {
            // Reimplemented token=0x0600BA40 nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._characterController;
        }
    }

    [Token(Token = "0x17001C01")]
    public TriggerColliderSearcher TriggerColliderSearcher
    {
        [Token(Token = "0x600BA41")]
        [Address(RVA = "0x8D8CC0", Offset = "0x8D76C0", VA = "0x1808D8CC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA41 token=0x600BA41 RVA=0x8D8CC0"); }
    }

    [Token(Token = "0x17001C02")]
    public bool IsActive
    {
        [Token(Token = "0x600BA42")]
        [Address(RVA = "0x8D8CE0", Offset = "0x8D76E0", VA = "0x1808D8CE0")]
        get
        {
            // Reimplemented token=0x0600BA42 nativeRVA=0x8D8CE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isActive;
        }
    }

    [Token(Token = "0x17001C03")]
    public CharacterControllerSpawner.Mode CharacterControllerMode
    {
        [Token(Token = "0x600BA43")]
        [Address(RVA = "0x8D8CF0", Offset = "0x8D76F0", VA = "0x1808D8CF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA43 token=0x600BA43 RVA=0x8D8CF0"); }
    }

    [Token(Token = "0x600BA44")]
    [Address(RVA = "0x8D8D10", Offset = "0x8D7710", VA = "0x1808D8D10", Slot = "12")]
    public virtual void Init(
        Player player,
        Vector3 position,
        bool isBodyAnimatorUpdating,
        CharacterControllerSpawner.Mode characterControllerMode,
        CharacterControllerSpawner.Mode disconnectedCharacterControllerMode
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA44 token=0x600BA44 RVA=0x8D8D10");
    }

    [Token(Token = "0x600BA45")]
    [Address(RVA = "0x8DA2E0", Offset = "0x8D8CE0", VA = "0x1808DA2E0", Slot = "13")]
    public virtual void InitAfterPlayerInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA45 token=0x600BA45 RVA=0x8DA2E0");
    }

    [Token(Token = "0x600BA46")]
    [Address(RVA = "0x8DA620", Offset = "0x8D9020", VA = "0x1808DA620")]
    public void BotOnlySetCollidersState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA46 token=0x600BA46 RVA=0x8DA620");
    }

    [Token(Token = "0x600BA47")]
    [Address(RVA = "0x8DA690", Offset = "0x8D9090", VA = "0x1808DA690", Slot = "10")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA47 token=0x600BA47 RVA=0x8DA690");
    }

    [Token(Token = "0x600BA48")]
    [Address(RVA = "0x8DAB40", Offset = "0x8D9540", VA = "0x1808DAB40")]
    protected void EnableBoneImitation(bool useImitation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA48 token=0x600BA48 RVA=0x8DAB40");
    }

    [Token(Token = "0x600BA49")]
    [Address(RVA = "0x8DAB70", Offset = "0x8D9570", VA = "0x1808DAB70")]
    protected Vector3 NotImplementedPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA49 token=0x600BA49 RVA=0x8DAB70");
    }

    [Token(Token = "0x600BA4A")]
    [Address(RVA = "0x8DAC20", Offset = "0x8D9620", VA = "0x1808DAC20")]
    protected Quaternion NotImplementedRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA4A token=0x600BA4A RVA=0x8DAC20");
    }

    [Token(Token = "0x600BA4B")]
    [Address(RVA = "0x8DACC0", Offset = "0x8D96C0", VA = "0x1808DACC0")]
    public void InitBodyAnimator(AnimatorUpdateMode updateMode, bool useFastAnimator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA4B token=0x600BA4B RVA=0x8DACC0");
    }

    [Token(Token = "0x600BA4C")]
    [Address(RVA = "0x8DAE70", Offset = "0x8D9870", VA = "0x1808DAE70")]
    private void SetSpiritAnimatorController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA4C token=0x600BA4C RVA=0x8DAE70");
    }

    [Token(Token = "0x600BA4D")]
    [Address(RVA = "0x8DB0B0", Offset = "0x8D9AB0", VA = "0x1808DB0B0")]
    public void InitArmsAnimator(
        IAnimator animator,
        RuntimeAnimatorController animatorController,
        IAnimator animatorRoleModel,
        bool isAnimatorEnabled
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA4D token=0x600BA4D RVA=0x8DB0B0");
    }

    [Token(Token = "0x600BA4E")]
    [Address(RVA = "0x8DB300", Offset = "0x8D9D00", VA = "0x1808DB300")]
    protected PlayerSpiritFootprint CreateFootprint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA4E token=0x600BA4E RVA=0x8DB300");
    }

    [Token(Token = "0x600BA4F")]
    public abstract void PlayerSync();

    [Token(Token = "0x600BA50")]
    [Address(RVA = "0x8DB6F0", Offset = "0x8DA0F0", VA = "0x1808DB6F0")]
    public void PlayerSync(PlayerSpiritFootprint footprint, bool updateAnimator = true, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA50 token=0x600BA50 RVA=0x8DB6F0");
    }

    [Token(Token = "0x600BA51")]
    [Address(RVA = "0x8DB950", Offset = "0x8DA350", VA = "0x1808DB950")]
    protected void PlayerBodySync(PlayerSpiritFootprint footprint, bool updateAnimator = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA51 token=0x600BA51 RVA=0x8DB950");
    }

    [Token(Token = "0x600BA52")]
    [Address(RVA = "0x8DBF40", Offset = "0x8DA940", VA = "0x1808DBF40")]
    protected void PlayerArmsSync(PlayerSpiritFootprint footprint, bool updateAnimator = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA52 token=0x600BA52 RVA=0x8DBF40");
    }

    [Token(Token = "0x600BA53")]
    [Address(RVA = "0x8DC090", Offset = "0x8DAA90", VA = "0x1808DC090")]
    protected void SyncAnimators(IAnimator animatorRecipient, AnimatorFootprint footprint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA53 token=0x600BA53 RVA=0x8DC090");
    }

    [Token(Token = "0x600BA54")]
    [Address(RVA = "0x8DC4C0", Offset = "0x8DAEC0", VA = "0x1808DC4C0")]
    private static void PlayIfStateExists(IAnimator animator, int stateNameHash, int layer, float normalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA54 token=0x600BA54 RVA=0x8DC4C0");
    }

    [Token(Token = "0x600BA55")]
    [Address(RVA = "0x8DC630", Offset = "0x8DB030", VA = "0x1808DC630")]
    protected void OnCharacterControllerHeightChanged(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA55 token=0x600BA55 RVA=0x8DC630");
    }

    [Token(Token = "0x600BA56")]
    [Address(RVA = "0x8DC630", Offset = "0x8DB030", VA = "0x1808DC630")]
    public void OnTiltChanged(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA56 token=0x600BA56 RVA=0x8DC630");
    }

    [Token(Token = "0x600BA57")]
    [Address(RVA = "0x8DC630", Offset = "0x8DB030", VA = "0x1808DC630")]
    private void OnStepChanged(int before, int after)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA57 token=0x600BA57 RVA=0x8DC630");
    }

    [Token(Token = "0x600BA58")]
    [Address(RVA = "0x8DC640", Offset = "0x8DB040", VA = "0x1808DC640")]
    protected void ChangePose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA58 token=0x600BA58 RVA=0x8DC640");
    }

    [Token(Token = "0x600BA59")]
    [Address(RVA = "0x8DC840", Offset = "0x8DB240", VA = "0x1808DC840")]
    protected void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA59 token=0x600BA59 RVA=0x8DC840");
    }

    [Token(Token = "0x600BA5A")]
    [Address(RVA = "0x8DCA80", Offset = "0x8DB480", VA = "0x1808DCA80")]
    protected void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA5A token=0x600BA5A RVA=0x8DCA80");
    }

    [Token(Token = "0x600BA5B")]
    [Address(RVA = "0x8DCA90", Offset = "0x8DB490", VA = "0x1808DCA90")]
    public void Die()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA5B token=0x600BA5B RVA=0x8DCA90");
    }

    [Token(Token = "0x600BA5C")]
    [Address(RVA = "0x8DCB50", Offset = "0x8DB550", VA = "0x1808DCB50")]
    public void SetActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA5C token=0x600BA5C RVA=0x8DCB50");
    }

    [Token(Token = "0x600BA5D")]
    [Address(RVA = "0x8DCBC0", Offset = "0x8DB5C0", VA = "0x1808DCBC0", Slot = "15")]
    protected virtual void TranslateAnimatorState(IAnimator animatorRecipient, IAnimator animatorDonor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA5D token=0x600BA5D RVA=0x8DCBC0");
    }

    [Token(Token = "0x600BA5E")]
    [Address(RVA = "0x8DD1A0", Offset = "0x8DBBA0", VA = "0x1808DD1A0")]
    public Transform GetActiveTransform()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA5E token=0x600BA5E RVA=0x8DD1A0");
    }

    [Token(Token = "0x600BA5F")]
    [Address(RVA = "0x8DD1F0", Offset = "0x8DBBF0", VA = "0x1808DD1F0")]
    public void SwitchToDisconnectedMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA5F token=0x600BA5F RVA=0x8DD1F0");
    }

    [Token(Token = "0x600BA60")]
    [Address(RVA = "0x8DD220", Offset = "0x8DBC20", VA = "0x1808DD220")]
    public void SwitchToNormalMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA60 token=0x600BA60 RVA=0x8DD220");
    }

    [Token(Token = "0x600BA61")]
    [Address(RVA = "0x8DD250", Offset = "0x8DBC50", VA = "0x1808DD250")]
    private void CreateCharacterController(CharacterControllerSpawner.Mode characterControllerMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA61 token=0x600BA61 RVA=0x8DD250");
    }

    [Token(Token = "0x600BA62")]
    [Address(RVA = "0x8DD5D0", Offset = "0x8DBFD0", VA = "0x1808DD5D0")]
    protected PlayerSpiritBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA62 token=0x600BA62 RVA=0x8DD5D0");
    }

    [Token(Token = "0x600BA63")]
    [Address(RVA = "0x8DD630", Offset = "0x8DC030", VA = "0x1808DD630")]
    static PlayerSpiritBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA63 token=0x600BA63 RVA=0x8DD630");
    }

    [Token(Token = "0x600BA64")]
    [Address(RVA = "0x8DD690", Offset = "0x8DC090", VA = "0x1808DD690")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA64 token=0x600BA64 RVA=0x8DD690");
    }

    [Token(Token = "0x600BA65")]
    [Address(RVA = "0x8DD770", Offset = "0x8DC170", VA = "0x1808DD770")]
    [CompilerGenerated]
    private void _003CInit_003Eb__35_1(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA65 token=0x600BA65 RVA=0x8DD770");
    }

    [Token(Token = "0x600BA66")]
    [Address(RVA = "0x8DD830", Offset = "0x8DC230", VA = "0x1808DD830")]
    [CompilerGenerated]
    private Quaternion _003CInit_003Eb__35_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA66 token=0x600BA66 RVA=0x8DD830");
    }

    [Token(Token = "0x600BA67")]
    [Address(RVA = "0x8DD900", Offset = "0x8DC300", VA = "0x1808DD900")]
    [CompilerGenerated]
    private void _003CInit_003Eb__35_3(Quaternion value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA67 token=0x600BA67 RVA=0x8DD900");
    }

    [Token(Token = "0x600BA68")]
    [Address(RVA = "0x8DD9B0", Offset = "0x8DC3B0", VA = "0x1808DD9B0")]
    [CompilerGenerated]
    private void _003CInit_003Eb__35_4(Vector3 pos, Quaternion rot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA68 token=0x600BA68 RVA=0x8DD9B0");
    }

    [Token(Token = "0x600BA69")]
    [Address(RVA = "0x8DDA80", Offset = "0x8DC480", VA = "0x1808DDA80")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_5()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA69 token=0x600BA69 RVA=0x8DDA80");
    }

    [Token(Token = "0x600BA6A")]
    [Address(RVA = "0x8DDB60", Offset = "0x8DC560", VA = "0x1808DDB60")]
    [CompilerGenerated]
    private void _003CInit_003Eb__35_6(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA6A token=0x600BA6A RVA=0x8DDB60");
    }

    [Token(Token = "0x600BA6B")]
    [Address(RVA = "0x8DDC20", Offset = "0x8DC620", VA = "0x1808DDC20")]
    [CompilerGenerated]
    private Quaternion _003CInit_003Eb__35_7()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA6B token=0x600BA6B RVA=0x8DDC20");
    }

    [Token(Token = "0x600BA6C")]
    [Address(RVA = "0x8DDCF0", Offset = "0x8DC6F0", VA = "0x1808DDCF0")]
    [CompilerGenerated]
    private void _003CInit_003Eb__35_8(Quaternion value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA6C token=0x600BA6C RVA=0x8DDCF0");
    }

    [Token(Token = "0x600BA6D")]
    [Address(RVA = "0x8DDDA0", Offset = "0x8DC7A0", VA = "0x1808DDDA0")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_9()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA6D token=0x600BA6D RVA=0x8DDDA0");
    }

    [Token(Token = "0x600BA6E")]
    [Address(RVA = "0x8DDDE0", Offset = "0x8DC7E0", VA = "0x1808DDDE0")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_10()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA6E token=0x600BA6E RVA=0x8DDDE0");
    }

    [Token(Token = "0x600BA6F")]
    [Address(RVA = "0x8DDE20", Offset = "0x8DC820", VA = "0x1808DDE20")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_11()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA6F token=0x600BA6F RVA=0x8DDE20");
    }

    [Token(Token = "0x600BA70")]
    [Address(RVA = "0x8DDE60", Offset = "0x8DC860", VA = "0x1808DDE60")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_12()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA70 token=0x600BA70 RVA=0x8DDE60");
    }

    [Token(Token = "0x600BA71")]
    [Address(RVA = "0x8DDEA0", Offset = "0x8DC8A0", VA = "0x1808DDEA0")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_13(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA71 token=0x600BA71 RVA=0x8DDEA0");
    }

    [Token(Token = "0x600BA72")]
    [Address(RVA = "0x8DDF90", Offset = "0x8DC990", VA = "0x1808DDF90")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_14(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA72 token=0x600BA72 RVA=0x8DDF90");
    }

    [Token(Token = "0x600BA73")]
    [Address(RVA = "0x8DE080", Offset = "0x8DCA80", VA = "0x1808DE080")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_15(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA73 token=0x600BA73 RVA=0x8DE080");
    }

    [Token(Token = "0x600BA74")]
    [Address(RVA = "0x8DE170", Offset = "0x8DCB70", VA = "0x1808DE170")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_16(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA74 token=0x600BA74 RVA=0x8DE170");
    }

    [Token(Token = "0x600BA75")]
    [Address(RVA = "0x8DE260", Offset = "0x8DCC60", VA = "0x1808DE260")]
    [CompilerGenerated]
    private void _003CInit_003Eb__35_17(Vector3 v1, Vector3 v2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA75 token=0x600BA75 RVA=0x8DE260");
    }

    [Token(Token = "0x600BA76")]
    [Address(RVA = "0x8DE330", Offset = "0x8DCD30", VA = "0x1808DE330")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_18()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA76 token=0x600BA76 RVA=0x8DE330");
    }

    [Token(Token = "0x600BA77")]
    [Address(RVA = "0x8DE410", Offset = "0x8DCE10", VA = "0x1808DE410")]
    [CompilerGenerated]
    private void _003CInit_003Eb__35_19(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA77 token=0x600BA77 RVA=0x8DE410");
    }

    [Token(Token = "0x600BA78")]
    [Address(RVA = "0x8DE4D0", Offset = "0x8DCED0", VA = "0x1808DE4D0")]
    [CompilerGenerated]
    private Quaternion _003CInit_003Eb__35_20()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA78 token=0x600BA78 RVA=0x8DE4D0");
    }

    [Token(Token = "0x600BA79")]
    [Address(RVA = "0x8DE5A0", Offset = "0x8DCFA0", VA = "0x1808DE5A0")]
    [CompilerGenerated]
    private void _003CInit_003Eb__35_21(Quaternion value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA79 token=0x600BA79 RVA=0x8DE5A0");
    }

    [Token(Token = "0x600BA7A")]
    [Address(RVA = "0x8DE650", Offset = "0x8DD050", VA = "0x1808DE650")]
    [CompilerGenerated]
    private void _003CInit_003Eb__35_22(Vector3 pos, Quaternion rot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA7A token=0x600BA7A RVA=0x8DE650");
    }

    [Token(Token = "0x600BA7B")]
    [Address(RVA = "0x8DE720", Offset = "0x8DD120", VA = "0x1808DE720")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_23()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA7B token=0x600BA7B RVA=0x8DE720");
    }

    [Token(Token = "0x600BA7C")]
    [Address(RVA = "0x8DE800", Offset = "0x8DD200", VA = "0x1808DE800")]
    [CompilerGenerated]
    private void _003CInit_003Eb__35_24(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA7C token=0x600BA7C RVA=0x8DE800");
    }

    [Token(Token = "0x600BA7D")]
    [Address(RVA = "0x8DE8C0", Offset = "0x8DD2C0", VA = "0x1808DE8C0")]
    [CompilerGenerated]
    private Quaternion _003CInit_003Eb__35_25()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA7D token=0x600BA7D RVA=0x8DE8C0");
    }

    [Token(Token = "0x600BA7E")]
    [Address(RVA = "0x8DE990", Offset = "0x8DD390", VA = "0x1808DE990")]
    [CompilerGenerated]
    private void _003CInit_003Eb__35_26(Quaternion value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA7E token=0x600BA7E RVA=0x8DE990");
    }

    [Token(Token = "0x600BA7F")]
    [Address(RVA = "0x8DEA40", Offset = "0x8DD440", VA = "0x1808DEA40")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_27()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA7F token=0x600BA7F RVA=0x8DEA40");
    }

    [Token(Token = "0x600BA80")]
    [Address(RVA = "0x8DEA80", Offset = "0x8DD480", VA = "0x1808DEA80")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_28()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA80 token=0x600BA80 RVA=0x8DEA80");
    }

    [Token(Token = "0x600BA81")]
    [Address(RVA = "0x8DEAC0", Offset = "0x8DD4C0", VA = "0x1808DEAC0")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_29()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA81 token=0x600BA81 RVA=0x8DEAC0");
    }

    [Token(Token = "0x600BA82")]
    [Address(RVA = "0x8DEB00", Offset = "0x8DD500", VA = "0x1808DEB00")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_30()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA82 token=0x600BA82 RVA=0x8DEB00");
    }

    [Token(Token = "0x600BA83")]
    [Address(RVA = "0x8DEB40", Offset = "0x8DD540", VA = "0x1808DEB40")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_31(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA83 token=0x600BA83 RVA=0x8DEB40");
    }

    [Token(Token = "0x600BA84")]
    [Address(RVA = "0x8DEC30", Offset = "0x8DD630", VA = "0x1808DEC30")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_32(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA84 token=0x600BA84 RVA=0x8DEC30");
    }

    [Token(Token = "0x600BA85")]
    [Address(RVA = "0x8DED20", Offset = "0x8DD720", VA = "0x1808DED20")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_33(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA85 token=0x600BA85 RVA=0x8DED20");
    }

    [Token(Token = "0x600BA86")]
    [Address(RVA = "0x8DEE10", Offset = "0x8DD810", VA = "0x1808DEE10")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_34(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA86 token=0x600BA86 RVA=0x8DEE10");
    }

    [Token(Token = "0x600BA87")]
    [Address(RVA = "0x8DEF00", Offset = "0x8DD900", VA = "0x1808DEF00")]
    [CompilerGenerated]
    private void _003CInit_003Eb__35_35(Vector3 v1, Vector3 v2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA87 token=0x600BA87 RVA=0x8DEF00");
    }

    [Token(Token = "0x600BA88")]
    [Address(RVA = "0x8DEFD0", Offset = "0x8DD9D0", VA = "0x1808DEFD0")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_36()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA88 token=0x600BA88 RVA=0x8DEFD0");
    }

    [Token(Token = "0x600BA89")]
    [Address(RVA = "0x8DF0D0", Offset = "0x8DDAD0", VA = "0x1808DF0D0")]
    [CompilerGenerated]
    private Quaternion _003CInit_003Eb__35_38()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA89 token=0x600BA89 RVA=0x8DF0D0");
    }

    [Token(Token = "0x600BA8A")]
    [Address(RVA = "0x8DAB70", Offset = "0x8D9570", VA = "0x1808DAB70")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_41()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA8A token=0x600BA8A RVA=0x8DAB70");
    }

    [Token(Token = "0x600BA8B")]
    [Address(RVA = "0x8DF1D0", Offset = "0x8DDBD0", VA = "0x1808DF1D0")]
    [CompilerGenerated]
    private void _003CInit_003Eb__35_42(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA8B token=0x600BA8B RVA=0x8DF1D0");
    }

    [Token(Token = "0x600BA8C")]
    [Address(RVA = "0x8DAC20", Offset = "0x8D9620", VA = "0x1808DAC20")]
    [CompilerGenerated]
    private Quaternion _003CInit_003Eb__35_43()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA8C token=0x600BA8C RVA=0x8DAC20");
    }

    [Token(Token = "0x600BA8D")]
    [Address(RVA = "0x8DF250", Offset = "0x8DDC50", VA = "0x1808DF250")]
    [CompilerGenerated]
    private void _003CInit_003Eb__35_44(Quaternion value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA8D token=0x600BA8D RVA=0x8DF250");
    }

    [Token(Token = "0x600BA8E")]
    [Address(RVA = "0x8DF2D0", Offset = "0x8DDCD0", VA = "0x1808DF2D0")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_45()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA8E token=0x600BA8E RVA=0x8DF2D0");
    }

    [Token(Token = "0x600BA8F")]
    [Address(RVA = "0x8DF450", Offset = "0x8DDE50", VA = "0x1808DF450")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_46()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA8F token=0x600BA8F RVA=0x8DF450");
    }

    [Token(Token = "0x600BA90")]
    [Address(RVA = "0x8DF4B0", Offset = "0x8DDEB0", VA = "0x1808DF4B0")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_47()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA90 token=0x600BA90 RVA=0x8DF4B0");
    }

    [Token(Token = "0x600BA91")]
    [Address(RVA = "0x8DAB70", Offset = "0x8D9570", VA = "0x1808DAB70")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_48(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA91 token=0x600BA91 RVA=0x8DAB70");
    }

    [Token(Token = "0x600BA92")]
    [Address(RVA = "0x8DAB70", Offset = "0x8D9570", VA = "0x1808DAB70")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_49(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA92 token=0x600BA92 RVA=0x8DAB70");
    }

    [Token(Token = "0x600BA93")]
    [Address(RVA = "0x8DAB70", Offset = "0x8D9570", VA = "0x1808DAB70")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_50(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA93 token=0x600BA93 RVA=0x8DAB70");
    }

    [Token(Token = "0x600BA94")]
    [Address(RVA = "0x8DAB70", Offset = "0x8D9570", VA = "0x1808DAB70")]
    [CompilerGenerated]
    private Vector3 _003CInit_003Eb__35_51(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA94 token=0x600BA94 RVA=0x8DAB70");
    }

    [Token(Token = "0x600BA95")]
    [Address(RVA = "0x8DF250", Offset = "0x8DDC50", VA = "0x1808DF250")]
    [CompilerGenerated]
    private void _003CInit_003Eb__35_52(Vector3 v1, Vector3 v2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA95 token=0x600BA95 RVA=0x8DF250");
    }
}
