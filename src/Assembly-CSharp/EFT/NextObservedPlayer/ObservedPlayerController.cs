// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A8A")]
public class ObservedPlayerController : ICommandExecutable, IDisposable
{
    [Token(Token = "0x2002A8B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass77_0
    {
        [Token(Token = "0x400EB29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public byte[] prefabsData;

        [Token(Token = "0x400EB2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public byte[] customizationsData;

        [Token(Token = "0x6010A62")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass77_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A62 token=0x6010A62 RVA=0x6C2000");
        }

        [Token(Token = "0x6010A63")]
        [Address(RVA = "0xF7BAA0", Offset = "0xF7A4A0", VA = "0x180F7BAA0")]
        internal ResourceKey[] _003CLoadProfileResources_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A63 token=0x6010A63 RVA=0xF7BAA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002A8C")]
    [CompilerGenerated]
    private struct _003CCreateInstance_003Ed__0<TObservedPlayerController, TObservedPlayerView> : IAsyncStateMachine
        where TObservedPlayerController : ObservedPlayerController, new()
        where TObservedPlayerView : ObservedPlayerView
    {
        [Token(Token = "0x400EB2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400EB2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<TObservedPlayerController> _003C_003Et__builder;

        [Token(Token = "0x400EB2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ObservedPlayerSpawnMessage message;

        [Token(Token = "0x400EB2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int id;

        [Token(Token = "0x400EB2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6010A64")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A64 token=0x6010A64 RVA=unavailable");
        }

        [Token(Token = "0x6010A65")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A65 token=0x6010A65 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002A8D")]
    [CompilerGenerated]
    private struct _003CLoadProfileResources_003Ed__77 : IAsyncStateMachine
    {
        [Token(Token = "0x400EB30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400EB31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400EB32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public byte[] prefabsData;

        [Token(Token = "0x400EB33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public byte[] customizationsData;

        [Token(Token = "0x400EB34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private ResourceKey[] _003Ckeys_003E5__2;

        [Token(Token = "0x400EB35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<ResourceKey[]> _003C_003Eu__1;

        [Token(Token = "0x400EB36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private object _003C_003Eu__2;

        [Token(Token = "0x400EB37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__3;

        [Token(Token = "0x6010A66")]
        [Address(RVA = "0xF7BCE0", Offset = "0xF7A6E0", VA = "0x180F7BCE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A66 token=0x6010A66 RVA=0xF7BCE0");
        }

        [Token(Token = "0x6010A67")]
        [Address(RVA = "0xF7C900", Offset = "0xF7B300", VA = "0x180F7C900", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A67 token=0x6010A67 RVA=0xF7C900");
        }
    }

    [Token(Token = "0x400EB12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private ObservedPlayerInventoryController InventoryController__BackingField;

    [Token(Token = "0x400EB13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private ObservedPlayerView PlayerView__BackingField;

    [Token(Token = "0x400EB14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private ObservedPlayerModel Model__BackingField;

    [Token(Token = "0x400EB15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private ObserverPlayerCulling Culling__BackingField;

    [Token(Token = "0x400EB16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private ObservedPlayerInfoContainer InfoContainer__BackingField;

    [Token(Token = "0x400EB17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private ObservedPlayerMovementController MovementController__BackingField;

    [Token(Token = "0x400EB18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private ObservedPlayerInterpolator Interpolator__BackingField;

    [Token(Token = "0x400EB19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private ObservedPlayerHealthController HealthController__BackingField;

    [Token(Token = "0x400EB1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private Action<bool> m_OnSpectatorWhiteNoiseStatusChangedEvent;

    [Token(Token = "0x400EB1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private ObservedPlayerAudioController AudioController__BackingField;

    [Token(Token = "0x400EB1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private ObservedPlayerVoIP VoIPController__BackingField;

    [Token(Token = "0x400EB1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private int Id__BackingField;

    [Token(Token = "0x400EB1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private ObservedPlayerEquipmentViewController EquipmentViewController__BackingField;

    [Token(Token = "0x400EB1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private ObservedPlayerArmorInfoController ArmorInfoController__BackingField;

    [Token(Token = "0x400EB20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private TriggerColliderSearcher TriggerColliderSearcher__BackingField;

    [Token(Token = "0x400EB21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private ObservedPlayerHandsController HandsController__BackingField;

    [Token(Token = "0x400EB22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [CompilerGenerated]
    private bool CachedSpectatorWhiteNoiseStatus__BackingField;

    [Token(Token = "0x400EB23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private ObservedPlayerGestureController _gestureController;

    [Token(Token = "0x400EB24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private ObservedPlayerDeadBodyCulling _playerDeadBodyCulling;

    [Token(Token = "0x400EB25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private ObservedPlayerBodyAnimatorController _bodyAnimatorController;

    [Token(Token = "0x400EB26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private bool _disposed;

    [Token(Token = "0x400EB27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static int _evenOrNotEvenUpdateLastValue;

    [Token(Token = "0x400EB28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x16C")]
    private int _evenOrNotEvenUpdate;

    [Token(Token = "0x17002853")]
    public ObservedPlayerInventoryController InventoryController
    {
        [Token(Token = "0x6010A33")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010A33 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InventoryController__BackingField;
        }
        [Token(Token = "0x6010A34")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A34 token=0x6010A34 RVA=0x700780"); }
    }

    [Token(Token = "0x17002854")]
    public ObservedPlayerView PlayerView
    {
        [Token(Token = "0x6010A35")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010A35 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerView__BackingField;
        }
        [Token(Token = "0x6010A36")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A36 token=0x6010A36 RVA=0x759C30"); }
    }

    [Token(Token = "0x17002855")]
    public ObservedPlayerModel Model
    {
        [Token(Token = "0x6010A37")]
        [Address(RVA = "0xF78B60", Offset = "0xF77560", VA = "0x180F78B60")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A37 token=0x6010A37 RVA=0xF78B60"); }
        [Token(Token = "0x6010A38")]
        [Address(RVA = "0xF78BF0", Offset = "0xF775F0", VA = "0x180F78BF0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A38 token=0x6010A38 RVA=0xF78BF0"); }
    }

    [Token(Token = "0x17002856")]
    public ObserverPlayerCulling Culling
    {
        [Token(Token = "0x6010A39")]
        [Address(RVA = "0x722E50", Offset = "0x721850", VA = "0x180722E50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010A39 nativeRVA=0x722E50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Culling__BackingField;
        }
        [Token(Token = "0x6010A3A")]
        [Address(RVA = "0x722E60", Offset = "0x721860", VA = "0x180722E60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A3A token=0x6010A3A RVA=0x722E60"); }
    }

    [Token(Token = "0x17002857")]
    public ObservedPlayerInfoContainer InfoContainer
    {
        [Token(Token = "0x6010A3B")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010A3B nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InfoContainer__BackingField;
        }
        [Token(Token = "0x6010A3C")]
        [Address(RVA = "0x722ED0", Offset = "0x7218D0", VA = "0x180722ED0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A3C token=0x6010A3C RVA=0x722ED0"); }
    }

    [Token(Token = "0x17002858")]
    public ObservedPlayerMovementController MovementController
    {
        [Token(Token = "0x6010A3D")]
        [Address(RVA = "0x722F30", Offset = "0x721930", VA = "0x180722F30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010A3D nativeRVA=0x722F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MovementController__BackingField;
        }
        [Token(Token = "0x6010A3E")]
        [Address(RVA = "0x722F40", Offset = "0x721940", VA = "0x180722F40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A3E token=0x6010A3E RVA=0x722F40"); }
    }

    [Token(Token = "0x17002859")]
    public ObservedPlayerInterpolator Interpolator
    {
        [Token(Token = "0x6010A3F")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010A3F nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Interpolator__BackingField;
        }
        [Token(Token = "0x6010A40")]
        [Address(RVA = "0x722FB0", Offset = "0x7219B0", VA = "0x180722FB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A40 token=0x6010A40 RVA=0x722FB0"); }
    }

    [Token(Token = "0x1700285A")]
    public ObservedPlayerHealthController HealthController
    {
        [Token(Token = "0x6010A41")]
        [Address(RVA = "0x723010", Offset = "0x721A10", VA = "0x180723010")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010A41 nativeRVA=0x723010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HealthController__BackingField;
        }
        [Token(Token = "0x6010A42")]
        [Address(RVA = "0x723020", Offset = "0x721A20", VA = "0x180723020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A42 token=0x6010A42 RVA=0x723020"); }
    }

    [Token(Token = "0x1700285B")]
    public ObservedPlayerAudioController AudioController
    {
        [Token(Token = "0x6010A45")]
        [Address(RVA = "0x702DA0", Offset = "0x7017A0", VA = "0x180702DA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010A45 nativeRVA=0x702DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AudioController__BackingField;
        }
        [Token(Token = "0x6010A46")]
        [Address(RVA = "0x7230F0", Offset = "0x721AF0", VA = "0x1807230F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A46 token=0x6010A46 RVA=0x7230F0"); }
    }

    [Token(Token = "0x1700285C")]
    public ObservedPlayerVoIP VoIPController
    {
        [Token(Token = "0x6010A47")]
        [Address(RVA = "0x702DB0", Offset = "0x7017B0", VA = "0x180702DB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010A47 nativeRVA=0x702DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VoIPController__BackingField;
        }
        [Token(Token = "0x6010A48")]
        [Address(RVA = "0x723150", Offset = "0x721B50", VA = "0x180723150")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A48 token=0x6010A48 RVA=0x723150"); }
    }

    [Token(Token = "0x1700285D")]
    public int Id
    {
        [Token(Token = "0x6010A49")]
        [Address(RVA = "0x729CB0", Offset = "0x7286B0", VA = "0x180729CB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010A49 nativeRVA=0x729CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
        [Token(Token = "0x6010A4A")]
        [Address(RVA = "0x729CC0", Offset = "0x7286C0", VA = "0x180729CC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010A4A nativeRVA=0x729CC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Id__BackingField = value;
        }
    }

    [Token(Token = "0x1700285E")]
    public ObservedPlayerEquipmentViewController EquipmentViewController
    {
        [Token(Token = "0x6010A4B")]
        [Address(RVA = "0x723220", Offset = "0x721C20", VA = "0x180723220")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010A4B nativeRVA=0x723220.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EquipmentViewController__BackingField;
        }
        [Token(Token = "0x6010A4C")]
        [Address(RVA = "0x723230", Offset = "0x721C30", VA = "0x180723230")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A4C token=0x6010A4C RVA=0x723230"); }
    }

    [Token(Token = "0x1700285F")]
    public ObservedPlayerArmorInfoController ArmorInfoController
    {
        [Token(Token = "0x6010A4D")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010A4D nativeRVA=0x723290.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ArmorInfoController__BackingField;
        }
        [Token(Token = "0x6010A4E")]
        [Address(RVA = "0x7232A0", Offset = "0x721CA0", VA = "0x1807232A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A4E token=0x6010A4E RVA=0x7232A0"); }
    }

    [Token(Token = "0x17002860")]
    public TriggerColliderSearcher TriggerColliderSearcher
    {
        [Token(Token = "0x6010A4F")]
        [Address(RVA = "0x723300", Offset = "0x721D00", VA = "0x180723300")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010A4F nativeRVA=0x723300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TriggerColliderSearcher__BackingField;
        }
        [Token(Token = "0x6010A50")]
        [Address(RVA = "0x723310", Offset = "0x721D10", VA = "0x180723310")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A50 token=0x6010A50 RVA=0x723310"); }
    }

    [Token(Token = "0x17002861")]
    public ObservedPlayerStateContext StateContext
    {
        [Token(Token = "0x6010A51")]
        [Address(RVA = "0xF78F00", Offset = "0xF77900", VA = "0x180F78F00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A51 token=0x6010A51 RVA=0xF78F00"); }
    }

    [Token(Token = "0x17002862")]
    public ObservedPlayerHandsController HandsController
    {
        [Token(Token = "0x6010A52")]
        [Address(RVA = "0x809540", Offset = "0x807F40", VA = "0x180809540")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010A52 nativeRVA=0x809540.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HandsController__BackingField;
        }
        [Token(Token = "0x6010A53")]
        [Address(RVA = "0x809550", Offset = "0x807F50", VA = "0x180809550")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A53 token=0x6010A53 RVA=0x809550"); }
    }

    [Token(Token = "0x17002863")]
    public bool CachedSpectatorWhiteNoiseStatus
    {
        [Token(Token = "0x6010A54")]
        [Address(RVA = "0xF78F30", Offset = "0xF77930", VA = "0x180F78F30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010A54 nativeRVA=0xF78F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CachedSpectatorWhiteNoiseStatus__BackingField;
        }
        [Token(Token = "0x6010A55")]
        [Address(RVA = "0xF78F40", Offset = "0xF77940", VA = "0x180F78F40")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010A55 nativeRVA=0xF78F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CachedSpectatorWhiteNoiseStatus__BackingField = value;
        }
    }

    [Token(Token = "0x14000336")]
    public event Action<bool> OnSpectatorWhiteNoiseStatusChangedEvent
    {
        [Token(Token = "0x6010A43")]
        [Address(RVA = "0xF78CC0", Offset = "0xF776C0", VA = "0x180F78CC0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A43 token=0x6010A43 RVA=0xF78CC0"); }
        [Token(Token = "0x6010A44")]
        [Address(RVA = "0xF78DE0", Offset = "0xF777E0", VA = "0x180F78DE0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A44 token=0x6010A44 RVA=0xF78DE0"); }
    }

    [Token(Token = "0x6010A32")]
    [AsyncStateMachine(typeof(_003CCreateInstance_003Ed__0<,>))]
    public static Task<TObservedPlayerController> CreateInstance<TObservedPlayerController, TObservedPlayerView>(
        int id,
        ObservedPlayerSpawnMessage message
    )
        where TObservedPlayerController : ObservedPlayerController, new()
        where TObservedPlayerView : ObservedPlayerView
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A32 token=0x6010A32 RVA=unavailable");
    }

    [Token(Token = "0x6010A56")]
    private static TObservedPlayerController Create<TObservedPlayerController>(
        int id,
        ObservedPlayerView player,
        ObservedPlayerModel model,
        ObservedPlayerSpawnMessage spawnMessage
    )
        where TObservedPlayerController : ObservedPlayerController, new()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A56 token=0x6010A56 RVA=unavailable");
    }

    [Token(Token = "0x6010A57")]
    [Address(RVA = "0xF78F50", Offset = "0xF77950", VA = "0x180F78F50")]
    [AsyncStateMachine(typeof(_003CLoadProfileResources_003Ed__77))]
    private static Task LoadProfileResources(byte[] prefabsData, byte[] customizationsData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A57 token=0x6010A57 RVA=0xF78F50");
    }

    [Token(Token = "0x6010A58")]
    [Address(RVA = "0xF79160", Offset = "0xF77B60", VA = "0x180F79160")]
    public void ManualUpdate(float frameCountDividedByTwo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A58 token=0x6010A58 RVA=0xF79160");
    }

    [Token(Token = "0x6010A59")]
    [Address(RVA = "0xF792C0", Offset = "0xF77CC0", VA = "0x180F792C0")]
    public void Apply(ObservedPlayerModel nextModel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A59 token=0x6010A59 RVA=0xF792C0");
    }

    [Token(Token = "0x6010A5A")]
    [Address(RVA = "0xF7A200", Offset = "0xF78C00", VA = "0x180F7A200", Slot = "4")]
    public void Execute(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A5A token=0x6010A5A RVA=0xF7A200");
    }

    [Token(Token = "0x6010A5B")]
    [Address(RVA = "0xF7A6C0", Offset = "0xF790C0", VA = "0x180F7A6C0")]
    public void ExecuteSpectator(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A5B token=0x6010A5B RVA=0xF7A6C0");
    }

    [Token(Token = "0x6010A5C")]
    [Address(RVA = "0xF7A9A0", Offset = "0xF793A0", VA = "0x180F7A9A0")]
    public void ApplyDeath(CreateCorpsePacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A5C token=0x6010A5C RVA=0xF7A9A0");
    }

    [Token(Token = "0x6010A5D")]
    [Address(RVA = "0xF7B0D0", Offset = "0xF79AD0", VA = "0x180F7B0D0")]
    private void ExecuteOnDeadPlayer(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A5D token=0x6010A5D RVA=0xF7B0D0");
    }

    [Token(Token = "0x6010A5E")]
    [Address(RVA = "0xF7B140", Offset = "0xF79B40", VA = "0x180F7B140")]
    private void OnBeforeDeath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A5E token=0x6010A5E RVA=0xF7B140");
    }

    [Token(Token = "0x6010A5F")]
    [Address(RVA = "0xF7B2D0", Offset = "0xF79CD0", VA = "0x180F7B2D0")]
    public void SetupPlayerDeadBodyCulling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A5F token=0x6010A5F RVA=0xF7B2D0");
    }

    [Token(Token = "0x6010A60")]
    [Address(RVA = "0xF7B3D0", Offset = "0xF79DD0", VA = "0x180F7B3D0", Slot = "5")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A60 token=0x6010A60 RVA=0xF7B3D0");
    }

    [Token(Token = "0x6010A61")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ObservedPlayerController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A61 token=0x6010A61 RVA=0x6C2000");
    }
}
