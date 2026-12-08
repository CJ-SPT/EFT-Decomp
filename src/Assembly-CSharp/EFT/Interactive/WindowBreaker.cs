// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.Interactive;

[Token(Token = "0x20034E6")]
[ScriptOrder(22001)]
[ExecuteInEditMode]
public sealed class WindowBreaker : MonoBehaviour, IMapEditable, WindowBreakerManager.IBreakable
{
    [Token(Token = "0x20034E7")]
    public enum RotationAngle
    {
        [Token(Token = "0x4010EF7")]
        Random,

        [Token(Token = "0x4010EF8")]
        Square90,

        [Token(Token = "0x4010EF9")]
        HorizontalRectangle180,

        [Token(Token = "0x4010EFA")]
        VerticalRectangle180,
    }

    [Token(Token = "0x20034E8")]
    private sealed class Piece
    {
        [Token(Token = "0x4010EFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string Id;

        [Token(Token = "0x4010EFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BrokenWindowPiece Description;

        [Token(Token = "0x4010EFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public Vector2 Center;

        [Token(Token = "0x4010EFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public WindowBreakingConfig.MeshPiece MeshPiece;

        [Token(Token = "0x4010EFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public bool Stuck;

        [Token(Token = "0x4010F00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x71")]
        public bool Edge;

        [Token(Token = "0x4010F01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
        public float Mass;

        [Token(Token = "0x6014481")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Piece()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014481 token=0x6014481 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20034E9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010F02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010F03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Piece, bool> _003C_003E9__91_0;

        [Token(Token = "0x6014482")]
        [Address(RVA = "0x134DA10", Offset = "0x134C410", VA = "0x18134DA10")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014482 token=0x6014482 RVA=0x134DA10");
        }

        [Token(Token = "0x6014483")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014483 token=0x6014483 RVA=0x6C2000");
        }

        [Token(Token = "0x6014484")]
        [Address(RVA = "0x134DAB0", Offset = "0x134C4B0", VA = "0x18134DAB0")]
        internal bool _003CUpdateMesh_003Eb__91_0(Piece x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014484 token=0x6014484 RVA=0x134DAB0");
        }
    }

    [Token(Token = "0x20034EA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass88_0
    {
        [Token(Token = "0x4010F04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public WindowBreaker _003C_003E4__this;

        [Token(Token = "0x4010F05")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int id;

        [Token(Token = "0x4010F06")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BrokenWindowPiece piece;

        [Token(Token = "0x6014485")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass88_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014485 token=0x6014485 RVA=0x6C2000");
        }

        [Token(Token = "0x6014486")]
        [Address(RVA = "0x134DAD0", Offset = "0x134C4D0", VA = "0x18134DAD0")]
        internal void _003CUpdateToStuck_003Eb__0(DamageInfo info)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014486 token=0x6014486 RVA=0x134DAD0");
        }

        [Token(Token = "0x6014487")]
        [Address(RVA = "0x134DB10", Offset = "0x134C510", VA = "0x18134DB10")]
        internal void _003CUpdateToStuck_003Eb__1(Vector3 p, Vector3 d)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014487 token=0x6014487 RVA=0x134DB10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20034EB")]
    [CompilerGenerated]
    private struct _003CPieceDestroyTask_003Ed__90 : IAsyncStateMachine
    {
        [Token(Token = "0x4010F07")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010F08")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010F09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Piece stuckPiece;

        [Token(Token = "0x4010F0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public WindowBreaker _003C_003E4__this;

        [Token(Token = "0x4010F0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Vector3 position;

        [Token(Token = "0x4010F0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public Vector3 force;

        [Token(Token = "0x4010F0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public float destroyTime;

        [Token(Token = "0x4010F0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private Transform _003CstuckTransform_003E5__2;

        [Token(Token = "0x4010F0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private Vector3 _003CrandomRotation_003E5__3;

        [Token(Token = "0x4010F10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
        private Vector3 _003CbasePosition_003E5__4;

        [Token(Token = "0x4010F11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private float _003Ctime_003E5__5;

        [Token(Token = "0x4010F12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6014488")]
        [Address(RVA = "0x134DD10", Offset = "0x134C710", VA = "0x18134DD10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014488 token=0x6014488 RVA=0x134DD10");
        }

        [Token(Token = "0x6014489")]
        [Address(RVA = "0x134E4E0", Offset = "0x134CEE0", VA = "0x18134E4E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014489 token=0x6014489 RVA=0x134E4E0");
        }
    }

    [Token(Token = "0x4010EC7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public string Id;

    [Token(Token = "0x4010EC8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public bool BrakeByDefault;

    [Token(Token = "0x4010EC9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public Collider ObstructiveCollider;

    [Token(Token = "0x4010ECA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public BallisticCollider GlassBallisticCollider;

    [Token(Token = "0x4010ECB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private MeshCollider _collider;

    [Token(Token = "0x4010ECC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Vector3? FirstHitPosition__BackingField;

    [Token(Token = "0x4010ECD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action<WindowBreaker> m_OnBroken;

    [Token(Token = "0x4010ECE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private int _cachedSeed;

    [Token(Token = "0x4010ECF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    private Bounds _intactBoundsSnapshot;

    [Token(Token = "0x4010ED0")]
    private const string WINDOW_GAG_KEY = "window";

    [Token(Token = "0x4010ED1")]
    private const float GRAVACC = 9.81f;

    [Token(Token = "0x4010ED2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public WindowBreakingConfig BrokenWindow;

    [Token(Token = "0x4010ED3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public Material Material;

    [Token(Token = "0x4010ED4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public Renderer Renderer;

    [Token(Token = "0x4010ED5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [Header("Window")]
    [FormerlySerializedAs("RotationAngle")]
    public RotationAngle AngleMode;

    [Token(Token = "0x4010ED6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
    public float MinThickness;

    [Token(Token = "0x4010ED7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public float ThicknessMultyplier;

    [Token(Token = "0x4010ED8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    public float EdgesWidth;

    [Token(Token = "0x4010ED9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    public float CracksScale;

    [Token(Token = "0x4010EDA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    [Header("Part")]
    public float MassMultyplier;

    [Token(Token = "0x4010EDB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    public float AirDrag;

    [Token(Token = "0x4010EDC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB4")]
    public float TimeUntilPartDie;

    [Token(Token = "0x4010EDD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [Header("Shots")]
    public float FirstShotRadius;

    [Token(Token = "0x4010EDE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xBC")]
    public float ShotRadius;

    [Token(Token = "0x4010EDF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    public float FirstShotSoundVolume;

    [Token(Token = "0x4010EE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    public Vector2 TorqueRandomMinMaxCoefs;

    [Token(Token = "0x4010EE1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCC")]
    public float InstantExplosionCoef;

    [Token(Token = "0x4010EE2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    public float ShotDirectionCoef;

    [Token(Token = "0x4010EE3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD4")]
    [Space(32f)]
    [HideInInspector]
    [SerializeField]
    private int AxisX;

    [Token(Token = "0x4010EE4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [Space(32f)]
    [HideInInspector]
    [SerializeField]
    private int AxisY;

    [Token(Token = "0x4010EE5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xDC")]
    [Space(32f)]
    [HideInInspector]
    [SerializeField]
    private int AxisZ;

    [Token(Token = "0x4010EE6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [HideInInspector]
    [SerializeField]
    private Vector2 UvMult;

    [Token(Token = "0x4010EE7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [HideInInspector]
    [SerializeField]
    private Vector2 UvAdd;

    [Token(Token = "0x4010EE8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [HideInInspector]
    [SerializeField]
    private Vector2 ZSurfs;

    [Token(Token = "0x4010EE9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [HideInInspector]
    [SerializeField]
    private Vector4 Box;

    [Token(Token = "0x4010EEA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [HideInInspector]
    [SerializeField]
    private Quaternion Rotation;

    [Token(Token = "0x4010EEB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [HideInInspector]
    [SerializeField]
    private bool NeedToSwap;

    [Token(Token = "0x4010EEC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x11C")]
    private int _localUniquePieceCounter;

    [Token(Token = "0x4010EED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private float _silent;

    [Token(Token = "0x4010EEE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private Piece[] _pieces;

    [Token(Token = "0x4010EEF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private MeshFilter _stuckMeshFilter;

    [Token(Token = "0x4010EF0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private Vector2 _add;

    [Token(Token = "0x4010EF1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private Vector2 _gagRadius;

    [Token(Token = "0x4010EF2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private Mesh _mesh;

    [Token(Token = "0x4010EF3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static Action<WindowBreaker, DamageInfo, WindowBreakingConfig.Crack, float> m_OnWindowHitAction;

    [Token(Token = "0x4010EF4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly List<Piece> PiecesList;

    [Token(Token = "0x4010EF5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static readonly float[] SwapArray;

    [Token(Token = "0x170034F8")]
    public Vector3? FirstHitPosition
    {
        [Token(Token = "0x601444E")]
        [Address(RVA = "0x1254FC0", Offset = "0x12539C0", VA = "0x181254FC0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601444E token=0x601444E RVA=0x1254FC0"); }
        [Token(Token = "0x601444F")]
        [Address(RVA = "0x1345510", Offset = "0x1343F10", VA = "0x181345510")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601444F token=0x601444F RVA=0x1345510"); }
    }

    [Token(Token = "0x170034F9")]
    public bool IsDamaged
    {
        [Token(Token = "0x6014450")]
        [Address(RVA = "0x1345520", Offset = "0x1343F20", VA = "0x181345520")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014450 token=0x6014450 RVA=0x1345520"); }
    }

    [Token(Token = "0x170034FA")]
    public int NetId
    {
        [Token(Token = "0x6014451")]
        [Address(RVA = "0x1345560", Offset = "0x1343F60", VA = "0x181345560")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014451 token=0x6014451 RVA=0x1345560"); }
    }

    [Token(Token = "0x170034FB")]
    public bool AvailableToSync
    {
        [Token(Token = "0x6014454")]
        [Address(RVA = "0x1345840", Offset = "0x1344240", VA = "0x181345840")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014454 token=0x6014454 RVA=0x1345840"); }
    }

    [Token(Token = "0x170034FC")]
    private GameObject EFT_002EInteractive_002EIMapEditable_002EGameObject
    {
        [Token(Token = "0x6014455")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014455 token=0x6014455 RVA=0x1229920"); }
    }

    [Token(Token = "0x170034FD")]
    public string TypeKey
    {
        [Token(Token = "0x6014456")]
        [Address(RVA = "0x1345860", Offset = "0x1344260", VA = "0x181345860", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014456 token=0x6014456 RVA=0x1345860"); }
    }

    [Token(Token = "0x170034FE")]
    private string EFT_002EInteractive_002EIMapEditable_002EIdEditable
    {
        [Token(Token = "0x6014458")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x06014458 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id;
        }
        [Token(Token = "0x6014459")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014459 token=0x6014459 RVA=0x710A20"); }
    }

    [Token(Token = "0x170034FF")]
    private int Seed
    {
        [Token(Token = "0x601445A")]
        [Address(RVA = "0x13458C0", Offset = "0x13442C0", VA = "0x1813458C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601445A token=0x601445A RVA=0x13458C0"); }
    }

    [Token(Token = "0x17003500")]
    private bool HasPieces
    {
        [Token(Token = "0x6014465")]
        [Address(RVA = "0x13481C0", Offset = "0x1346BC0", VA = "0x1813481C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014465 token=0x6014465 RVA=0x13481C0"); }
    }

    [Token(Token = "0x14000416")]
    public event Action<WindowBreaker> OnBroken
    {
        [Token(Token = "0x6014452")]
        [Address(RVA = "0x1345620", Offset = "0x1344020", VA = "0x181345620")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014452 token=0x6014452 RVA=0x1345620"); }
        [Token(Token = "0x6014453")]
        [Address(RVA = "0x1345730", Offset = "0x1344130", VA = "0x181345730")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014453 token=0x6014453 RVA=0x1345730"); }
    }

    [Token(Token = "0x14000417")]
    public static event Action<WindowBreaker, DamageInfo, WindowBreakingConfig.Crack, float> OnWindowHitAction
    {
        [Token(Token = "0x6014466")]
        [Address(RVA = "0x13481E0", Offset = "0x1346BE0", VA = "0x1813481E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014466 token=0x6014466 RVA=0x13481E0"); }
        [Token(Token = "0x6014467")]
        [Address(RVA = "0x1348340", Offset = "0x1346D40", VA = "0x181348340")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014467 token=0x6014467 RVA=0x1348340"); }
    }

    [Token(Token = "0x6014457")]
    [Address(RVA = "0x13458A0", Offset = "0x13442A0", VA = "0x1813458A0")]
    public Bounds GetIntactBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014457 token=0x6014457 RVA=0x13458A0");
    }

    [Token(Token = "0x601445B")]
    [Address(RVA = "0x1345920", Offset = "0x1344320", VA = "0x181345920")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601445B token=0x601445B RVA=0x1345920");
    }

    [Token(Token = "0x601445C")]
    [Address(RVA = "0x1345960", Offset = "0x1344360", VA = "0x181345960")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601445C token=0x601445C RVA=0x1345960");
    }

    [Token(Token = "0x601445D")]
    [Address(RVA = "0x1346200", Offset = "0x1344C00", VA = "0x181346200")]
    private void OnWindowHit(DamageInfo hitInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601445D token=0x601445D RVA=0x1346200");
    }

    [Token(Token = "0x601445E")]
    [Address(RVA = "0x1346220", Offset = "0x1344C20", VA = "0x181346220")]
    public void MakeHit(in DamageInfo hitInfo, bool instantFall = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601445E token=0x601445E RVA=0x1346220");
    }

    [Token(Token = "0x601445F")]
    [Address(RVA = "0x13462F0", Offset = "0x1344CF0", VA = "0x1813462F0")]
    public void TryToBlowUp(IExplosiveItem grenadeItem, in Vector3 grenadePosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601445F token=0x601445F RVA=0x13462F0");
    }

    [Token(Token = "0x6014460")]
    [Address(RVA = "0x1346800", Offset = "0x1345200", VA = "0x181346800")]
    private bool IsBrokenByExplosion(IExplosiveItem item, float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014460 token=0x6014460 RVA=0x1346800");
    }

    [Token(Token = "0x6014461")]
    [Address(RVA = "0x1346960", Offset = "0x1345360", VA = "0x181346960")]
    private void UnsubscribeCollider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014461 token=0x6014461 RVA=0x1346960");
    }

    [Token(Token = "0x6014462")]
    [Address(RVA = "0x1346A50", Offset = "0x1345450", VA = "0x181346A50")]
    private void FillDependencies()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014462 token=0x6014462 RVA=0x1346A50");
    }

    [Token(Token = "0x6014463")]
    [Address(RVA = "0x1347040", Offset = "0x1345A40", VA = "0x181347040")]
    private void AnalyzeDependencies()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014463 token=0x6014463 RVA=0x1347040");
    }

    [Token(Token = "0x6014464")]
    [Address(RVA = "0x1347440", Offset = "0x1345E40", VA = "0x181347440")]
    private void AnalyzeMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014464 token=0x6014464 RVA=0x1347440");
    }

    [Token(Token = "0x6014468")]
    [Address(RVA = "0x13484A0", Offset = "0x1346EA0", VA = "0x1813484A0")]
    private void AwakeClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014468 token=0x6014468 RVA=0x13484A0");
    }

    [Token(Token = "0x6014469")]
    [Address(RVA = "0x1348640", Offset = "0x1347040", VA = "0x181348640")]
    private static bool NeedToSwapCalc(Vector2 v0, Vector2 v1, Vector2 uv0, Vector2 uv1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014469 token=0x6014469 RVA=0x1348640");
    }

    [Token(Token = "0x601446A")]
    [Address(RVA = "0x13486B0", Offset = "0x13470B0", VA = "0x1813486B0")]
    private void Break(
        WindowBreakingConfig.Crack crack,
        in Vector3 position,
        in Vector3 force,
        float angle,
        bool isStatic = false,
        bool instantFall = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601446A token=0x601446A RVA=0x13486B0");
    }

    [Token(Token = "0x601446B")]
    [Address(RVA = "0x1349200", Offset = "0x1347C00", VA = "0x181349200")]
    private void BreakStatic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601446B token=0x601446B RVA=0x1349200");
    }

    [Token(Token = "0x601446C")]
    [Address(RVA = "0x1349580", Offset = "0x1347F80", VA = "0x181349580")]
    private BrokenWindowPiece GetStuckPieceDescription(Piece piece, Vector2 add)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601446C token=0x601446C RVA=0x1349580");
    }

    [Token(Token = "0x601446D")]
    [Address(RVA = "0x1349DC0", Offset = "0x13487C0", VA = "0x181349DC0")]
    private void UpdateToStuck(BrokenWindowPiece piece, int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601446D token=0x601446D RVA=0x1349DC0");
    }

    [Token(Token = "0x601446E")]
    [Address(RVA = "0x134A570", Offset = "0x1348F70", VA = "0x18134A570")]
    private void UpdateToFalling(Piece piece, bool wasStuck, in Vector3 position, in Vector3 force, bool instantFall = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601446E token=0x601446E RVA=0x134A570");
    }

    [Token(Token = "0x601446F")]
    [Address(RVA = "0x134A7E0", Offset = "0x13491E0", VA = "0x18134A7E0")]
    [AsyncStateMachine(typeof(_003CPieceDestroyTask_003Ed__90))]
    private Task PieceDestroyTask(Piece stuckPiece, float destroyTime, Vector3 position, Vector3 force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601446F token=0x601446F RVA=0x134A7E0");
    }

    [Token(Token = "0x6014470")]
    [Address(RVA = "0x134AA40", Offset = "0x1349440", VA = "0x18134AA40")]
    private void UpdateMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014470 token=0x6014470 RVA=0x134AA40");
    }

    [Token(Token = "0x6014471")]
    [Address(RVA = "0x134AD20", Offset = "0x1349720", VA = "0x18134AD20")]
    private static void DestroyPiece(Piece piece)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014471 token=0x6014471 RVA=0x134AD20");
    }

    [Token(Token = "0x6014472")]
    [Address(RVA = "0x134B000", Offset = "0x1349A00", VA = "0x18134B000")]
    private Piece[] GetPieces(WindowBreakingConfig.Crack crack, Vector2 add, Vector2 shift, float angle, float scale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014472 token=0x6014472 RVA=0x134B000");
    }

    [Token(Token = "0x6014473")]
    [Address(RVA = "0x134B5F0", Offset = "0x1349FF0", VA = "0x18134B5F0")]
    private static Mesh CombineStuckPieces(Piece[] pieces, Vector2 add, int axisX, int axisY, int axisZ, Vector2 zSurfs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014473 token=0x6014473 RVA=0x134B5F0");
    }

    [Token(Token = "0x6014474")]
    [Address(RVA = "0x134BDF0", Offset = "0x134A7F0", VA = "0x18134BDF0")]
    private void BreakByHit(in DamageInfo info, bool instantFall)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014474 token=0x6014474 RVA=0x134BDF0");
    }

    [Token(Token = "0x6014475")]
    [Address(RVA = "0x134C1B0", Offset = "0x134ABB0", VA = "0x18134C1B0")]
    private void OnPieceHitByPlayer(Vector3 hitpoint, Vector3 direction, int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014475 token=0x6014475 RVA=0x134C1B0");
    }

    [Token(Token = "0x6014476")]
    [Address(RVA = "0x134C360", Offset = "0x134AD60", VA = "0x18134C360")]
    private void OnPieceHit(in DamageInfo info, int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014476 token=0x6014476 RVA=0x134C360");
    }

    [Token(Token = "0x6014477")]
    [Address(RVA = "0x134C5B0", Offset = "0x134AFB0", VA = "0x18134C5B0")]
    private void BlowUp(in Vector3 force, int piecesToDestroy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014477 token=0x6014477 RVA=0x134C5B0");
    }

    [Token(Token = "0x6014478")]
    [Address(RVA = "0x134CA70", Offset = "0x134B470", VA = "0x18134CA70")]
    private float GetAngle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014478 token=0x6014478 RVA=0x134CA70");
    }

    [Token(Token = "0x6014479")]
    [Address(RVA = "0x134CB80", Offset = "0x134B580", VA = "0x18134CB80")]
    private static Vector3 GetVectorBySeed(int seed, float min, float max)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014479 token=0x6014479 RVA=0x134CB80");
    }

    [Token(Token = "0x601447A")]
    [Address(RVA = "0x134CCC0", Offset = "0x134B6C0", VA = "0x18134CCC0")]
    private WindowBreakingConfig.Crack GetCrack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601447A token=0x601447A RVA=0x134CCC0");
    }

    [Token(Token = "0x601447B")]
    [Address(RVA = "0x134CD00", Offset = "0x134B700", VA = "0x18134CD00")]
    private void CleanPieces()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601447B token=0x601447B RVA=0x134CD00");
    }

    [Token(Token = "0x601447C")]
    [Address(RVA = "0x134CE30", Offset = "0x134B830", VA = "0x18134CE30")]
    private void PlayHitSound(in Vector3 hitPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601447C token=0x601447C RVA=0x134CE30");
    }

    [Token(Token = "0x601447D")]
    [Address(RVA = "0x134D230", Offset = "0x134BC30", VA = "0x18134D230")]
    private void PlayPieceSound(in Vector3 hitPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601447D token=0x601447D RVA=0x134D230");
    }

    [Token(Token = "0x601447E")]
    [Address(RVA = "0x134D700", Offset = "0x134C100", VA = "0x18134D700", Slot = "8")]
    private void EFT_002EInteractive_002EWindowBreakerManager_002EIBreakable_002EBreak(
        WindowBreakingConfig.Crack crack,
        in Vector3 position,
        in Vector3 force,
        float angle
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601447E token=0x601447E RVA=0x134D700");
    }

    [Token(Token = "0x601447F")]
    [Address(RVA = "0x134D730", Offset = "0x134C130", VA = "0x18134D730")]
    public WindowBreaker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601447F token=0x601447F RVA=0x134D730");
    }

    [Token(Token = "0x6014480")]
    [Address(RVA = "0x134D820", Offset = "0x134C220", VA = "0x18134D820")]
    static WindowBreaker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014480 token=0x6014480 RVA=0x134D820");
    }
}
