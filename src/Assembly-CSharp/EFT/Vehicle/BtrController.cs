// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT.Vehicle;

[Token(Token = "0x2003207")]
public sealed class BtrController : IDisposable
{
    [Serializable]
    [Token(Token = "0x2003208")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401037C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401037D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<PathConfig, bool> _003C_003E9__65_0;

        [Token(Token = "0x6012FF7")]
        [Address(RVA = "0x11E0FD0", Offset = "0x11DF9D0", VA = "0x1811E0FD0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FF7 token=0x6012FF7 RVA=0x11E0FD0");
        }

        [Token(Token = "0x6012FF8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FF8 token=0x6012FF8 RVA=0x6C2000");
        }

        [Token(Token = "0x6012FF9")]
        [Address(RVA = "0x11E1070", Offset = "0x11DFA70", VA = "0x1811E1070")]
        internal bool _003CInitBTRServer_003Eb__65_0(PathConfig x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FF9 token=0x6012FF9 RVA=0x11E1070");
        }
    }

    [Token(Token = "0x2003209")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass56_0
    {
        [Token(Token = "0x401037E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string locationId;

        [Token(Token = "0x6012FFA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass56_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FFA token=0x6012FFA RVA=0x6C2000");
        }

        [Token(Token = "0x6012FFB")]
        [Address(RVA = "0x11E1090", Offset = "0x11DFA90", VA = "0x1811E1090")]
        internal bool _003CInitServer_003Eb__0(KeyValuePair<string, ServerMapBTRSettings> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FFB token=0x6012FFB RVA=0x11E1090");
        }

        [Token(Token = "0x6012FFC")]
        [Address(RVA = "0x11E1130", Offset = "0x11DFB30", VA = "0x1811E1130")]
        internal bool _003CInitServer_003Eb__1(KeyValuePair<string, BTRMapPath> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FFC token=0x6012FFC RVA=0x11E1130");
        }
    }

    [Token(Token = "0x200320A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass60_0
    {
        [Token(Token = "0x401037F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string locationId;

        [Token(Token = "0x6012FFD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass60_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FFD token=0x6012FFD RVA=0x6C2000");
        }

        [Token(Token = "0x6012FFE")]
        [Address(RVA = "0x11E11D0", Offset = "0x11DFBD0", VA = "0x1811E11D0")]
        internal bool _003CInitClient_003Eb__0(KeyValuePair<string, BTRMapPath> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FFE token=0x6012FFE RVA=0x11E11D0");
        }
    }

    [Token(Token = "0x200320B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass84_0
    {
        [Token(Token = "0x4010380")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string subServiceId;

        [Token(Token = "0x6012FFF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass84_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FFF token=0x6012FFF RVA=0x6C2000");
        }

        [Token(Token = "0x6013000")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CGetPlayerTaxiPriceForProfile_003Eb__0(SubService x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013000 token=0x6013000 RVA=0x966AF0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200320C")]
    [CompilerGenerated]
    private struct _003CInitClient_003Ed__60 : IAsyncStateMachine
    {
        [Token(Token = "0x4010381")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010382")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010383")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BtrController _003C_003E4__this;

        [Token(Token = "0x6013001")]
        [Address(RVA = "0x11E1270", Offset = "0x11DFC70", VA = "0x1811E1270", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013001 token=0x6013001 RVA=0x11E1270");
        }

        [Token(Token = "0x6013002")]
        [Address(RVA = "0x11E1800", Offset = "0x11E0200", VA = "0x1811E1800", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013002 token=0x6013002 RVA=0x11E1800");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200320D")]
    [CompilerGenerated]
    private struct _003CInitController_003Ed__55 : IAsyncStateMachine
    {
        [Token(Token = "0x4010384")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010385")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010386")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BtrController _003C_003E4__this;

        [Token(Token = "0x4010387")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4010388")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6013003")]
        [Address(RVA = "0x11E1860", Offset = "0x11E0260", VA = "0x1811E1860", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013003 token=0x6013003 RVA=0x11E1860");
        }

        [Token(Token = "0x6013004")]
        [Address(RVA = "0x11E1CA0", Offset = "0x11E06A0", VA = "0x1811E1CA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013004 token=0x6013004 RVA=0x11E1CA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200320E")]
    [CompilerGenerated]
    private struct _003CInitServer_003Ed__56 : IAsyncStateMachine
    {
        [Token(Token = "0x4010389")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401038A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401038B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BtrController _003C_003E4__this;

        [Token(Token = "0x401038C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private _003C_003Ec__DisplayClass56_0 _003C_003E8__1;

        [Token(Token = "0x401038D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x401038E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x401038F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6013005")]
        [Address(RVA = "0x11E1D00", Offset = "0x11E0700", VA = "0x1811E1D00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013005 token=0x6013005 RVA=0x11E1D00");
        }

        [Token(Token = "0x6013006")]
        [Address(RVA = "0x11E2D10", Offset = "0x11E1710", VA = "0x1811E2D10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013006 token=0x6013006 RVA=0x11E2D10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200320F")]
    [CompilerGenerated]
    private struct _003CInteractWithBtrView_003Ed__86 : IAsyncStateMachine
    {
        [Token(Token = "0x4010390")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010391")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010392")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BtrController _003C_003E4__this;

        [Token(Token = "0x4010393")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Player player;

        [Token(Token = "0x4010394")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public InteractWithBtrPacket packet;

        [Token(Token = "0x4010395")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x4010396")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6013007")]
        [Address(RVA = "0x11E2D70", Offset = "0x11E1770", VA = "0x1811E2D70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013007 token=0x6013007 RVA=0x11E2D70");
        }

        [Token(Token = "0x6013008")]
        [Address(RVA = "0x11E3190", Offset = "0x11E1B90", VA = "0x1811E3190", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013008 token=0x6013008 RVA=0x11E3190");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003210")]
    [CompilerGenerated]
    private struct _003CRegisterBotShooterBTR_003Ed__54 : IAsyncStateMachine
    {
        [Token(Token = "0x4010397")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010398")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010399")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BtrController _003C_003E4__this;

        [Token(Token = "0x401039A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BotOwner owner;

        [Token(Token = "0x401039B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6013009")]
        [Address(RVA = "0x11E31F0", Offset = "0x11E1BF0", VA = "0x1811E31F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013009 token=0x6013009 RVA=0x11E31F0");
        }

        [Token(Token = "0x601300A")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601300A token=0x601300A RVA=0x9C8840");
        }
    }

    [Token(Token = "0x401035C")]
    public const string BTR_INTERACTION_MESSAGE_KEY = "Btr/InteractionMessage";

    [Token(Token = "0x401035D")]
    private const string BTR_SERVICE_PURCHASED = "Btr/ServicePurchased";

    [Token(Token = "0x401035E")]
    private const string MAP_PATH_CONFIGURATIONS_ROOT_DIRECTORY = "MapPathsConfigurations";

    [Token(Token = "0x401035F")]
    private const string MAP_LOAD_PATH_POSTFIX = "MapPathsConfiguration";

    [Token(Token = "0x4010360")]
    private const string BTR_SERVER_TEMPLATE_PATH = "BTRTemplates/Server/BTRTemplate";

    [Token(Token = "0x4010361")]
    private const string BTR_CLIENT_TEMPLATE_ROOT_PATH = "BTRTemplates/Client/BTRView/Variants";

    [Token(Token = "0x4010362")]
    private const string BTR_VIEW_NAME_BASE = "BTRView";

    [Token(Token = "0x4010363")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static BtrController Instance__BackingField;

    [Token(Token = "0x4010364")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly GameWorld _gameWorld;

    [Token(Token = "0x4010365")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private TransferItemsController TransferItemsController__BackingField;

    [Token(Token = "0x4010366")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private Dictionary<string, int> destinationPrices;

    [Token(Token = "0x4010367")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public Vector2 WaitForPassengerRange;

    [Token(Token = "0x4010368")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private float _chanceSpawnBTR;

    [Token(Token = "0x4010369")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    private Vector2 _spawnPeriod;

    [Token(Token = "0x401036A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    private int _calculatedSpawnTime;

    [Token(Token = "0x401036B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private bool _spawnBTR;

    [Token(Token = "0x401036C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x41")]
    private bool _offlineGame;

    [Token(Token = "0x401036D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private BTRVehicle BtrVehicle__BackingField;

    [Token(Token = "0x401036E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private BTRView BtrView__BackingField;

    [Token(Token = "0x401036F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private bool IsBtrPaid__BackingField;

    [Token(Token = "0x4010370")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public MapPathConfig MapPathsConfiguration;

    [Token(Token = "0x4010371")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private CancellationTokenSource _initializeCancellationTokenSource;

    [Token(Token = "0x4010372")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private Action _unsubscribeBtrServicePurchased;

    [Token(Token = "0x4010373")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private Action _unsubscribeBtrNotificationInteractionMessage;

    [Token(Token = "0x4010374")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private Action _unsubscribeBtrReadyViewMessage;

    [Token(Token = "0x4010375")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private Action _unsubscribePlayerDisconnected;

    [Token(Token = "0x4010376")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private BTRGlobalSettings _btrGlobalSettings;

    [Token(Token = "0x4010377")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private BotOwner BotShooterBtr__BackingField;

    [Token(Token = "0x4010378")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private BTRServerSettings _btrServerSettings;

    [Token(Token = "0x4010379")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private bool _botCoverPaid;

    [Token(Token = "0x401037A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA9")]
    private bool _serverInited;

    [Token(Token = "0x401037B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    private ShapshotBTRMessage _offlineSyncPacket;

    [Token(Token = "0x170030D4")]
    public static BtrController Instance
    {
        [Token(Token = "0x6012FC2")]
        [Address(RVA = "0x11DAAF0", Offset = "0x11D94F0", VA = "0x1811DAAF0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FC2 token=0x6012FC2 RVA=0x11DAAF0"); }
        [Token(Token = "0x6012FC3")]
        [Address(RVA = "0x11DAB30", Offset = "0x11D9530", VA = "0x1811DAB30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FC3 token=0x6012FC3 RVA=0x11DAB30"); }
    }

    [Token(Token = "0x170030D5")]
    public TransferItemsController TransferItemsController
    {
        [Token(Token = "0x6012FC4")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012FC4 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TransferItemsController__BackingField;
        }
        [Token(Token = "0x6012FC5")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FC5 token=0x6012FC5 RVA=0x759C30"); }
    }

    [Token(Token = "0x170030D6")]
    public BTRVehicle BtrVehicle
    {
        [Token(Token = "0x6012FC6")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012FC6 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BtrVehicle__BackingField;
        }
        [Token(Token = "0x6012FC7")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FC7 token=0x6012FC7 RVA=0x718790"); }
    }

    [Token(Token = "0x170030D7")]
    public BTRView BtrView
    {
        [Token(Token = "0x6012FC8")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012FC8 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BtrView__BackingField;
        }
        [Token(Token = "0x6012FC9")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FC9 token=0x6012FC9 RVA=0x7226F0"); }
    }

    [Token(Token = "0x170030D8")]
    public bool IsBtrPaid
    {
        [Token(Token = "0x6012FCA")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012FCA nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsBtrPaid__BackingField;
        }
        [Token(Token = "0x6012FCB")]
        [Address(RVA = "0xC20920", Offset = "0xC1F320", VA = "0x180C20920")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06012FCB nativeRVA=0xC20920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsBtrPaid__BackingField = value;
        }
    }

    [Token(Token = "0x170030D9")]
    public BotOwner BotShooterBtr
    {
        [Token(Token = "0x6012FCC")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012FCC nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotShooterBtr__BackingField;
        }
        [Token(Token = "0x6012FCD")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FCD token=0x6012FCD RVA=0x722AA0"); }
    }

    [Token(Token = "0x6012FC1")]
    [Address(RVA = "0x11DA7F0", Offset = "0x11D91F0", VA = "0x1811DA7F0")]
    public BtrController(GameWorld gameWorld)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FC1 token=0x6012FC1 RVA=0x11DA7F0");
    }

    [Token(Token = "0x6012FCE")]
    [Address(RVA = "0x11DABD0", Offset = "0x11D95D0", VA = "0x1811DABD0")]
    public bool Initiated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FCE token=0x6012FCE RVA=0x11DABD0");
    }

    [Token(Token = "0x6012FCF")]
    [Address(RVA = "0x11DACA0", Offset = "0x11D96A0", VA = "0x1811DACA0")]
    public void ExplosionCheck(Collider affectedCollider, Vector3 explosionPosition, int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FCF token=0x6012FCF RVA=0x11DACA0");
    }

    [Token(Token = "0x6012FD0")]
    [Address(RVA = "0x11DB1F0", Offset = "0x11D9BF0", VA = "0x1811DB1F0")]
    public void HitFromPlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FD0 token=0x6012FD0 RVA=0x11DB1F0");
    }

    [Token(Token = "0x6012FD1")]
    [Address(RVA = "0x11DB240", Offset = "0x11D9C40", VA = "0x1811DB240")]
    [AsyncStateMachine(typeof(_003CRegisterBotShooterBTR_003Ed__54))]
    public void RegisterBotShooterBTR(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FD1 token=0x6012FD1 RVA=0x11DB240");
    }

    [Token(Token = "0x6012FD2")]
    [Address(RVA = "0x11DB460", Offset = "0x11D9E60", VA = "0x1811DB460")]
    [AsyncStateMachine(typeof(_003CInitController_003Ed__55))]
    private Task InitController(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FD2 token=0x6012FD2 RVA=0x11DB460");
    }

    [Token(Token = "0x6012FD3")]
    [Address(RVA = "0x11DB660", Offset = "0x11DA060", VA = "0x1811DB660")]
    [AsyncStateMachine(typeof(_003CInitServer_003Ed__56))]
    private Task InitServer(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FD3 token=0x6012FD3 RVA=0x11DB660");
    }

    [Token(Token = "0x6012FD4")]
    [Address(RVA = "0x11DB870", Offset = "0x11DA270", VA = "0x1811DB870")]
    private void OnUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FD4 token=0x6012FD4 RVA=0x11DB870");
    }

    [Token(Token = "0x6012FD5")]
    [Address(RVA = "0x11DB9E0", Offset = "0x11DA3E0", VA = "0x1811DB9E0")]
    private void SyncBtrOffline()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FD5 token=0x6012FD5 RVA=0x11DB9E0");
    }

    [Token(Token = "0x6012FD6")]
    [Address(RVA = "0x11DC0C0", Offset = "0x11DAAC0", VA = "0x1811DC0C0")]
    private void CreateFakeBtrServerSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FD6 token=0x6012FD6 RVA=0x11DC0C0");
    }

    [Token(Token = "0x6012FD7")]
    [Address(RVA = "0x11DC3A0", Offset = "0x11DADA0", VA = "0x1811DC3A0")]
    [AsyncStateMachine(typeof(_003CInitClient_003Ed__60))]
    private Task InitClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FD7 token=0x6012FD7 RVA=0x11DC3A0");
    }

    [Token(Token = "0x6012FD8")]
    [Address(RVA = "0x11DC540", Offset = "0x11DAF40", VA = "0x1811DC540")]
    private void LoadBTRView(string btrVariantString)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FD8 token=0x6012FD8 RVA=0x11DC540");
    }

    [Token(Token = "0x6012FD9")]
    [Address(RVA = "0x11DC740", Offset = "0x11DB140", VA = "0x1811DC740")]
    private void LoadBTRVehicle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FD9 token=0x6012FD9 RVA=0x11DC740");
    }

    [Token(Token = "0x6012FDA")]
    [Address(RVA = "0x11DC910", Offset = "0x11DB310", VA = "0x1811DC910")]
    private void LoadMapPathsConfiguration(string locationID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FDA token=0x6012FDA RVA=0x11DC910");
    }

    [Token(Token = "0x6012FDB")]
    [Address(RVA = "0x11DCC30", Offset = "0x11DB630", VA = "0x1811DCC30")]
    private void BtrImplementationsPhysicsIgnore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FDB token=0x6012FDB RVA=0x11DCC30");
    }

    [Token(Token = "0x6012FDC")]
    [Address(RVA = "0x11DCE50", Offset = "0x11DB850", VA = "0x1811DCE50")]
    private void InitBTRServer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FDC token=0x6012FDC RVA=0x11DCE50");
    }

    [Token(Token = "0x6012FDD")]
    [Address(RVA = "0x11DDB00", Offset = "0x11DC500", VA = "0x1811DDB00")]
    private void OnReadyClientView(BtrViewReadyEvent readyEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FDD token=0x6012FDD RVA=0x11DDB00");
    }

    [Token(Token = "0x6012FDE")]
    [Address(RVA = "0x11DDDC0", Offset = "0x11DC7C0", VA = "0x1811DDDC0")]
    public void MoveToDestination(string idPathDestination, int playerId = -1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FDE token=0x6012FDE RVA=0x11DDDC0");
    }

    [Token(Token = "0x6012FDF")]
    [Address(RVA = "0x11DE160", Offset = "0x11DCB60", VA = "0x1811DE160")]
    public void BotCoverPurchase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FDF token=0x6012FDF RVA=0x11DE160");
    }

    [Token(Token = "0x6012FE0")]
    [Address(RVA = "0x11DE7A0", Offset = "0x11DD1A0", VA = "0x1811DE7A0")]
    private void NotifyPurchaseService(List<int> playersToNotify, ETraderServiceType serviceType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FE0 token=0x6012FE0 RVA=0x11DE7A0");
    }

    [Token(Token = "0x6012FE1")]
    [Address(RVA = "0x11DE890", Offset = "0x11DD290", VA = "0x1811DE890")]
    private void OnIncomingToDestination(PathDestination destinationPoint, bool isFirst, bool isFinal, bool lastRoutePoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FE1 token=0x6012FE1 RVA=0x11DE890");
    }

    [Token(Token = "0x6012FE2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void TriggerNearbyTripwires()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FE2 token=0x6012FE2 RVA=0x6C2000");
    }

    [Token(Token = "0x6012FE3")]
    [Address(RVA = "0x11DE8A0", Offset = "0x11DD2A0", VA = "0x1811DE8A0")]
    private int GetNearestDestinationIndex(string destinationID, int currentDestinationIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FE3 token=0x6012FE3 RVA=0x11DE8A0");
    }

    [Token(Token = "0x6012FE4")]
    [Address(RVA = "0x11DECB0", Offset = "0x11DD6B0", VA = "0x1811DECB0")]
    private void CalculatePricesToDestination(PathDestination currentDestinationPoint, bool lastRoutePoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FE4 token=0x6012FE4 RVA=0x11DECB0");
    }

    [Token(Token = "0x6012FE5")]
    [Address(RVA = "0x11DF8F0", Offset = "0x11DE2F0", VA = "0x1811DF8F0")]
    private void InitBTROnClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FE5 token=0x6012FE5 RVA=0x11DF8F0");
    }

    [Token(Token = "0x6012FE6")]
    [Address(RVA = "0x11DFB10", Offset = "0x11DE510", VA = "0x1811DFB10")]
    private void ClientSyncServicePurchaseEvent(BtrServicePurchaseEvent servicePurchaseEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FE6 token=0x6012FE6 RVA=0x11DFB10");
    }

    [Token(Token = "0x6012FE7")]
    [Address(RVA = "0x11DFC90", Offset = "0x11DE690", VA = "0x1811DFC90")]
    private void ClientNotificationInteractionMessageHandler(BtrNotificationInteractionMessageEvent notificationInteractionMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FE7 token=0x6012FE7 RVA=0x11DFC90");
    }

    [Token(Token = "0x6012FE8")]
    [Address(RVA = "0x11DFDD0", Offset = "0x11DE7D0", VA = "0x1811DFDD0")]
    public void HandleReconnectOnClient(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FE8 token=0x6012FE8 RVA=0x11DFDD0");
    }

    [Token(Token = "0x6012FE9")]
    [Address(RVA = "0x11DFEB0", Offset = "0x11DE8B0", VA = "0x1811DFEB0")]
    public void SyncBTRVehicleFromServer(ShapshotBTRMessage snapshotMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FE9 token=0x6012FE9 RVA=0x11DFEB0");
    }

    [Token(Token = "0x6012FEA")]
    [Address(RVA = "0x11DFFB0", Offset = "0x11DE9B0", VA = "0x1811DFFB0")]
    private void GenerateChanceSpawnBtr()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FEA token=0x6012FEA RVA=0x11DFFB0");
    }

    [Token(Token = "0x6012FEB")]
    [Address(RVA = "0x11E0080", Offset = "0x11DEA80", VA = "0x1811E0080")]
    private void OnPlayerAddedToBtr(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FEB token=0x6012FEB RVA=0x11E0080");
    }

    [Token(Token = "0x6012FEC")]
    [Address(RVA = "0x11E0130", Offset = "0x11DEB30", VA = "0x1811E0130")]
    private void OnPlayerRemovedFromBtr(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FEC token=0x6012FEC RVA=0x11E0130");
    }

    [Token(Token = "0x6012FED")]
    [Address(RVA = "0x11E01E0", Offset = "0x11DEBE0", VA = "0x1811E01E0")]
    private void GetOrUpdateTraderServiceData(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FED token=0x6012FED RVA=0x11E01E0");
    }

    [Token(Token = "0x6012FEE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void GetBtrTraderServiceData(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FEE token=0x6012FEE RVA=0x6C2000");
    }

    [Token(Token = "0x6012FEF")]
    [Address(RVA = "0x11E0360", Offset = "0x11DED60", VA = "0x1811E0360")]
    public int GetPlayerTaxiPriceForProfile(string subServiceId, string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FEF token=0x6012FEF RVA=0x11E0360");
    }

    [Token(Token = "0x6012FF0")]
    [Address(RVA = "0x11E0560", Offset = "0x11DEF60", VA = "0x1811E0560")]
    public int GetBotCoverPriceForProfile(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FF0 token=0x6012FF0 RVA=0x11E0560");
    }

    [Token(Token = "0x6012FF1")]
    [Address(RVA = "0x11E05B0", Offset = "0x11DEFB0", VA = "0x1811E05B0")]
    [AsyncStateMachine(typeof(_003CInteractWithBtrView_003Ed__86))]
    public Task InteractWithBtrView(Player player, InteractWithBtrPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FF1 token=0x6012FF1 RVA=0x11E05B0");
    }

    [Token(Token = "0x6012FF2")]
    [Address(RVA = "0x11E07F0", Offset = "0x11DF1F0", VA = "0x1811E07F0")]
    public void LocalBtrInteraction(Player player, InteractWithBtrPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FF2 token=0x6012FF2 RVA=0x11E07F0");
    }

    [Token(Token = "0x6012FF3")]
    [Address(RVA = "0x11E08A0", Offset = "0x11DF2A0", VA = "0x1811E08A0")]
    public void LocalGoIn(Player player, byte side, byte placeId, bool fast)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FF3 token=0x6012FF3 RVA=0x11E08A0");
    }

    [Token(Token = "0x6012FF4")]
    [Address(RVA = "0x11E09D0", Offset = "0x11DF3D0", VA = "0x1811E09D0")]
    public void LocalGoOut(Player player, byte side, byte placeId, bool fast)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FF4 token=0x6012FF4 RVA=0x11E09D0");
    }

    [Token(Token = "0x6012FF5")]
    [Address(RVA = "0x11E0B00", Offset = "0x11DF500", VA = "0x1811E0B00", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FF5 token=0x6012FF5 RVA=0x11E0B00");
    }

    [Token(Token = "0x6012FF6")]
    [Address(RVA = "0x11E0F20", Offset = "0x11DF920", VA = "0x1811E0F20")]
    [CompilerGenerated]
    private bool _003CInitBTRServer_003Eb__65_1(KeyValuePair<string, ServerMapBTRSettings> x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012FF6 token=0x6012FF6 RVA=0x11E0F20");
    }
}
