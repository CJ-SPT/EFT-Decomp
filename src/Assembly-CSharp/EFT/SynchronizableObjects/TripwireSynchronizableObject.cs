// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.Ballistics;
using EFT.InventoryLogic;
using EFT.PrefabSettings;
using EFT.Tripwire;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT.SynchronizableObjects;

[Token(Token = "0x20027E4")]
public sealed class TripwireSynchronizableObject : SynchronizableObject
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20027E5")]
    [CompilerGenerated]
    private struct _003CGrenadeInWorldDestroyed_003Ed__77 : IAsyncStateMachine
    {
        [Token(Token = "0x400DF34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DF35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DF36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TripwireSynchronizableObject _003C_003E4__this;

        [Token(Token = "0x400DF37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F915")]
        [Address(RVA = "0xE5B140", Offset = "0xE59B40", VA = "0x180E5B140", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F915 token=0x600F915 RVA=0xE5B140");
        }

        [Token(Token = "0x600F916")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F916 token=0x600F916 RVA=0x9C8840");
        }
    }

    [Token(Token = "0x400DF13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly Vector3 VALIDATION_OFFSET;

    [Token(Token = "0x400DF14")]
    public const float LINE_WIDTH = 0.003f;

    [Token(Token = "0x400DF15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
    private static readonly Vector3 DROP_DIRECTION_VECTOR;

    [Token(Token = "0x400DF16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [Space]
    [SerializeField]
    private GameObject _firstStake;

    [Token(Token = "0x400DF17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _firstStakeWireEnd;

    [Token(Token = "0x400DF18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _secondStake;

    [Token(Token = "0x400DF19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Transform _firstStakePivot;

    [Token(Token = "0x400DF1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TripwireProceduralMesh _line;

    [Token(Token = "0x400DF1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CapsuleCollider _collisionCollider;

    [Token(Token = "0x400DF1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CapsuleCollider _ballisticCapsule;

    [Token(Token = "0x400DF1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private SphereCollider _interactionCollider;

    [Token(Token = "0x400DF1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private BallisticCollider _ballisticCollider;

    [Token(Token = "0x400DF1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static RaycastHit _castHit;

    [Token(Token = "0x400DF20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private Grenade _grenadeInWorld;

    [Token(Token = "0x400DF21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private Transform _secondStakePivot;

    [Token(Token = "0x400DF22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private bool _grenadeActivated;

    [Token(Token = "0x400DF23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE4")]
    private ETripwireState _tripwireState;

    [Token(Token = "0x400DF24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private ThrowWeap _originalGrenade;

    [Token(Token = "0x400DF25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private TripwireVisual _grenadeVisual;

    [Token(Token = "0x400DF26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private GrenadePrefab _grenadeComponent;

    [Token(Token = "0x400DF27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private IEnumerator _inertCoroutine;

    [Token(Token = "0x400DF28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private ITripwireSoundController _soundController;

    [Token(Token = "0x400DF29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private GrenadeEmission _grenadeEmission;

    [Token(Token = "0x400DF2A")]
    public const float MAX_HEIGHT_DIFFERENCE = 0.2f;

    [Token(Token = "0x400DF2B")]
    public const float COLLISION_CAPSULE_RADIUS = 0.03f;

    [Token(Token = "0x400DF2C")]
    public const float COLLISION_CAPSULE_RADIUS_OFFSET = 0.06f;

    [Token(Token = "0x400DF2D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private MongoID GrenadeTemplateId__BackingField;

    [Token(Token = "0x400DF2E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private MongoID GrenadeItemId__BackingField;

    [Token(Token = "0x400DF2F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [CompilerGenerated]
    private int PlacerRaidId__BackingField;

    [Token(Token = "0x400DF30")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14C")]
    [CompilerGenerated]
    private Vector3 FromPosition__BackingField;

    [Token(Token = "0x400DF31")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private Vector3 ToPosition__BackingField;

    [Token(Token = "0x400DF32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private Action<TripwireSynchronizableObject> m_OnDestroyed;

    [Token(Token = "0x400DF33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [CompilerGenerated]
    private Action<ETripwireState> m_OnStateChanged;

    [Token(Token = "0x17002455")]
    private TripwiresGlobalSettings TripwiresSettings
    {
        [Token(Token = "0x600F8EA")]
        [Address(RVA = "0xE550D0", Offset = "0xE53AD0", VA = "0x180E550D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8EA token=0x600F8EA RVA=0xE550D0"); }
    }

    [Token(Token = "0x17002456")]
    public ETripwireState TripwireState
    {
        [Token(Token = "0x600F8EB")]
        [Address(RVA = "0x729AD0", Offset = "0x7284D0", VA = "0x180729AD0")]
        get
        {
            // Reimplemented token=0x0600F8EB nativeRVA=0x729AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._tripwireState;
        }
        [Token(Token = "0x600F8EC")]
        [Address(RVA = "0xE551D0", Offset = "0xE53BD0", VA = "0x180E551D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8EC token=0x600F8EC RVA=0xE551D0"); }
    }

    [Token(Token = "0x17002457")]
    public int NetId
    {
        [Token(Token = "0x600F8ED")]
        [Address(RVA = "0xE55290", Offset = "0xE53C90", VA = "0x180E55290")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8ED token=0x600F8ED RVA=0xE55290"); }
    }

    [Token(Token = "0x17002458")]
    private ISyncEnvironment GameWorld
    {
        [Token(Token = "0x600F8EE")]
        [Address(RVA = "0xE55380", Offset = "0xE53D80", VA = "0x180E55380")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8EE token=0x600F8EE RVA=0xE55380"); }
    }

    [Token(Token = "0x17002459")]
    public MongoID GrenadeTemplateId
    {
        [Token(Token = "0x600F8EF")]
        [Address(RVA = "0xE553E0", Offset = "0xE53DE0", VA = "0x180E553E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8EF token=0x600F8EF RVA=0xE553E0"); }
        [Token(Token = "0x600F8F0")]
        [Address(RVA = "0xE55400", Offset = "0xE53E00", VA = "0x180E55400")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8F0 token=0x600F8F0 RVA=0xE55400"); }
    }

    [Token(Token = "0x1700245A")]
    public MongoID GrenadeItemId
    {
        [Token(Token = "0x600F8F1")]
        [Address(RVA = "0xE55470", Offset = "0xE53E70", VA = "0x180E55470")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8F1 token=0x600F8F1 RVA=0xE55470"); }
        [Token(Token = "0x600F8F2")]
        [Address(RVA = "0xE55490", Offset = "0xE53E90", VA = "0x180E55490")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8F2 token=0x600F8F2 RVA=0xE55490"); }
    }

    [Token(Token = "0x1700245B")]
    public int PlacerRaidId
    {
        [Token(Token = "0x600F8F3")]
        [Address(RVA = "0x729DF0", Offset = "0x7287F0", VA = "0x180729DF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F8F3 nativeRVA=0x729DF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlacerRaidId__BackingField;
        }
        [Token(Token = "0x600F8F4")]
        [Address(RVA = "0x729E00", Offset = "0x728800", VA = "0x180729E00")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F8F4 nativeRVA=0x729E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlacerRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x1700245C")]
    public Vector3 FromPosition
    {
        [Token(Token = "0x600F8F5")]
        [Address(RVA = "0xE55500", Offset = "0xE53F00", VA = "0x180E55500")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8F5 token=0x600F8F5 RVA=0xE55500"); }
        [Token(Token = "0x600F8F6")]
        [Address(RVA = "0xE55520", Offset = "0xE53F20", VA = "0x180E55520")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8F6 token=0x600F8F6 RVA=0xE55520"); }
    }

    [Token(Token = "0x1700245D")]
    public Vector3 ToPosition
    {
        [Token(Token = "0x600F8F7")]
        [Address(RVA = "0xE55540", Offset = "0xE53F40", VA = "0x180E55540")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8F7 token=0x600F8F7 RVA=0xE55540"); }
        [Token(Token = "0x600F8F8")]
        [Address(RVA = "0xE55560", Offset = "0xE53F60", VA = "0x180E55560")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8F8 token=0x600F8F8 RVA=0xE55560"); }
    }

    [Token(Token = "0x140002ED")]
    public event Action<TripwireSynchronizableObject> OnDestroyed
    {
        [Token(Token = "0x600F8F9")]
        [Address(RVA = "0xE55580", Offset = "0xE53F80", VA = "0x180E55580")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8F9 token=0x600F8F9 RVA=0xE55580"); }
        [Token(Token = "0x600F8FA")]
        [Address(RVA = "0xE556A0", Offset = "0xE540A0", VA = "0x180E556A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8FA token=0x600F8FA RVA=0xE556A0"); }
    }

    [Token(Token = "0x140002EE")]
    public event Action<ETripwireState> OnStateChanged
    {
        [Token(Token = "0x600F8FB")]
        [Address(RVA = "0xE557C0", Offset = "0xE541C0", VA = "0x180E557C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8FB token=0x600F8FB RVA=0xE557C0"); }
        [Token(Token = "0x600F8FC")]
        [Address(RVA = "0xE558E0", Offset = "0xE542E0", VA = "0x180E558E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8FC token=0x600F8FC RVA=0xE558E0"); }
    }

    [Token(Token = "0x600F8FD")]
    [Address(RVA = "0xE55A00", Offset = "0xE54400", VA = "0x180E55A00")]
    public void SetupGrenade(ThrowWeap throwWeap, int playerRaidId, Vector3 fromPosition, Vector3 toPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8FD token=0x600F8FD RVA=0xE55A00");
    }

    [Token(Token = "0x600F8FE")]
    [Address(RVA = "0xE55E60", Offset = "0xE54860", VA = "0x180E55E60")]
    private void OnBallisticHit(DamageInfo _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8FE token=0x600F8FE RVA=0xE55E60");
    }

    [Token(Token = "0x600F8FF")]
    [Address(RVA = "0xE55F00", Offset = "0xE54900", VA = "0x180E55F00")]
    private void SetupStakes(Vector3 fromPosition, Vector3 toPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8FF token=0x600F8FF RVA=0xE55F00");
    }

    [Token(Token = "0x600F900")]
    [Address(RVA = "0xE57600", Offset = "0xE56000", VA = "0x180E57600")]
    private void SetupSoundController(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F900 token=0x600F900 RVA=0xE57600");
    }

    [Token(Token = "0x600F901")]
    [Address(RVA = "0xE576C0", Offset = "0xE560C0", VA = "0x180E576C0")]
    private void DisableTripwireByTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F901 token=0x600F901 RVA=0xE576C0");
    }

    [Token(Token = "0x600F902")]
    [Address(RVA = "0xE57770", Offset = "0xE56170", VA = "0x180E57770")]
    private void StopInertTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F902 token=0x600F902 RVA=0xE57770");
    }

    [Token(Token = "0x600F903")]
    [Address(RVA = "0xE577F0", Offset = "0xE561F0", VA = "0x180E577F0")]
    public void SetGrenadeState(bool activate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F903 token=0x600F903 RVA=0xE577F0");
    }

    [Token(Token = "0x600F904")]
    [Address(RVA = "0xE57920", Offset = "0xE56320", VA = "0x180E57920")]
    private void HideContent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F904 token=0x600F904 RVA=0xE57920");
    }

    [Token(Token = "0x600F905")]
    [Address(RVA = "0xE57AB0", Offset = "0xE564B0", VA = "0x180E57AB0")]
    private void ActivateGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F905 token=0x600F905 RVA=0xE57AB0");
    }

    [Token(Token = "0x600F906")]
    [Address(RVA = "0xE586D0", Offset = "0xE570D0", VA = "0x180E586D0")]
    private void HandleCook(ThrowWeap item, Transform grenadeTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F906 token=0x600F906 RVA=0xE586D0");
    }

    [Token(Token = "0x600F907")]
    [Address(RVA = "0xE589E0", Offset = "0xE573E0", VA = "0x180E589E0")]
    public void TriggerTripwire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F907 token=0x600F907 RVA=0xE589E0");
    }

    [Token(Token = "0x600F908")]
    [Address(RVA = "0xE589F0", Offset = "0xE573F0", VA = "0x180E589F0")]
    public void DisableTripwire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F908 token=0x600F908 RVA=0xE589F0");
    }

    [Token(Token = "0x600F909")]
    [Address(RVA = "0xE58A00", Offset = "0xE57400", VA = "0x180E58A00")]
    private void SpawnLootGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F909 token=0x600F909 RVA=0xE58A00");
    }

    [Token(Token = "0x600F90A")]
    [Address(RVA = "0xE58F90", Offset = "0xE57990", VA = "0x180E58F90")]
    private void OnLootGrenadeDestroyed(IKillable killable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F90A token=0x600F90A RVA=0xE58F90");
    }

    [Token(Token = "0x600F90B")]
    [Address(RVA = "0xE591D0", Offset = "0xE57BD0", VA = "0x180E591D0")]
    private void Destroyed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F90B token=0x600F90B RVA=0xE591D0");
    }

    [Token(Token = "0x600F90C")]
    [Address(RVA = "0xE59200", Offset = "0xE57C00", VA = "0x180E59200")]
    public void StartExplosion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F90C token=0x600F90C RVA=0xE59200");
    }

    [Token(Token = "0x600F90D")]
    [Address(RVA = "0xE59370", Offset = "0xE57D70", VA = "0x180E59370")]
    [AsyncStateMachine(typeof(_003CGrenadeInWorldDestroyed_003Ed__77))]
    private void GrenadeInWorldDestroyed(Throwable _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F90D token=0x600F90D RVA=0xE59370");
    }

    [Token(Token = "0x600F90E")]
    [Address(RVA = "0xE59530", Offset = "0xE57F30", VA = "0x180E59530", Slot = "10")]
    public override void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F90E token=0x600F90E RVA=0xE59530");
    }

    [Token(Token = "0x600F90F")]
    [Address(RVA = "0xE599B0", Offset = "0xE583B0", VA = "0x180E599B0")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F90F token=0x600F90F RVA=0xE599B0");
    }

    [Token(Token = "0x600F910")]
    [Address(RVA = "0xE5A0D0", Offset = "0xE58AD0", VA = "0x180E5A0D0")]
    public static bool ValidateTripwirePositionPlayer(Vector3 playerPosition, Vector3 firstPosition, Vector3 secondPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F910 token=0x600F910 RVA=0xE5A0D0");
    }

    [Token(Token = "0x600F911")]
    [Address(RVA = "0xE5A7B0", Offset = "0xE591B0", VA = "0x180E5A7B0")]
    public static bool ValidateTripwirePositionAI(
        Vector3 playerPosition,
        Vector3 firstPosition,
        Vector3 secondPosition,
        bool withLogs,
        bool useLayerWithoutPlayer = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F911 token=0x600F911 RVA=0xE5A7B0");
    }

    [Token(Token = "0x600F912")]
    [Address(RVA = "0xE5AF60", Offset = "0xE59960", VA = "0x180E5AF60")]
    public static bool ValidateTripwirePosition(
        Vector3 playerPosition,
        Vector3 firstPosition,
        Vector3 secondPosition,
        bool isAI,
        bool withLogs,
        bool useLayerWithoutPlayer = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F912 token=0x600F912 RVA=0xE5AF60");
    }

    [Token(Token = "0x600F913")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public TripwireSynchronizableObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F913 token=0x600F913 RVA=0x6C3700");
    }

    [Token(Token = "0x600F914")]
    [Address(RVA = "0xE5B0A0", Offset = "0xE59AA0", VA = "0x180E5B0A0")]
    static TripwireSynchronizableObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F914 token=0x600F914 RVA=0xE5B0A0");
    }
}
