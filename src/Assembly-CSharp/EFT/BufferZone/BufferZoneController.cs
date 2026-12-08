// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.Ballistics;
using EFT.Communications;
using Il2CppDummyDll;
using Mirror;

namespace EFT.BufferZone;

[Token(Token = "0x20034DB")]
public class BufferZoneController
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20034DC")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__29 : IAsyncStateMachine
    {
        [Token(Token = "0x4010EB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010EB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010EB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BufferZoneController _003C_003E4__this;

        [Token(Token = "0x4010EB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4010EB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6014202")]
        [Address(RVA = "0x12F97B0", Offset = "0x12F81B0", VA = "0x1812F97B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014202 token=0x6014202 RVA=0x12F97B0");
        }

        [Token(Token = "0x6014203")]
        [Address(RVA = "0x12F9BC0", Offset = "0x12F85C0", VA = "0x1812F9BC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014203 token=0x6014203 RVA=0x12F9BC0");
        }
    }

    [Token(Token = "0x4010EA7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private BufferZoneAlreadyHaveCustomerNotification _alreadyHaveCustomers;

    [Token(Token = "0x4010EA8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private BufferGateNotAvailableNotification _gateUnavailable;

    [Token(Token = "0x4010EA9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private BufferZoneAccessDeniedNotification _accessDenied;

    [Token(Token = "0x4010EAA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private BufferZoneUsageTimeEndedNotification _usageTimeEnded;

    [Token(Token = "0x4010EAB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private BufferZoneTimerReminderNotification _timerReminder;

    [Token(Token = "0x4010EAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private BufferZoneKickAlarmNotification _kickReminder;

    [Token(Token = "0x4010EAD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static Action m_OnInitialized;

    [Token(Token = "0x4010EAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private bool _inited;

    [Token(Token = "0x4010EAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x41")]
    private bool _isOfflineMode;

    [Token(Token = "0x4010EB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private GlobalConfiguration.BufferZoneSettings _settings;

    [Token(Token = "0x4010EB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private BufferZoneContainer _container;

    [Token(Token = "0x4010EB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private CancellationTokenSource _initializeCancellationTokenSource;

    [Token(Token = "0x170034F4")]
    public static BufferZoneController Instance
    {
        [Token(Token = "0x60141EA")]
        [Address(RVA = "0x12F7990", Offset = "0x12F6390", VA = "0x1812F7990")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141EA token=0x60141EA RVA=0x12F7990"); }
    }

    [Token(Token = "0x170034F5")]
    public GlobalConfiguration.BufferZoneSettings Settings
    {
        [Token(Token = "0x60141ED")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x060141ED nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._settings;
        }
    }

    [Token(Token = "0x170034F6")]
    public bool IsInnerZoneAvailable
    {
        [Token(Token = "0x60141EE")]
        [Address(RVA = "0x12F7D00", Offset = "0x12F6700", VA = "0x1812F7D00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141EE token=0x60141EE RVA=0x12F7D00"); }
    }

    [Token(Token = "0x170034F7")]
    public bool IsBufferZoneExists
    {
        [Token(Token = "0x60141EF")]
        [Address(RVA = "0x12F7E00", Offset = "0x12F6800", VA = "0x1812F7E00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141EF token=0x60141EF RVA=0x12F7E00"); }
    }

    [Token(Token = "0x14000415")]
    public static event Action OnInitialized
    {
        [Token(Token = "0x60141EB")]
        [Address(RVA = "0x12F7AE0", Offset = "0x12F64E0", VA = "0x1812F7AE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141EB token=0x60141EB RVA=0x12F7AE0"); }
        [Token(Token = "0x60141EC")]
        [Address(RVA = "0x12F7BF0", Offset = "0x12F65F0", VA = "0x1812F7BF0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141EC token=0x60141EC RVA=0x12F7BF0"); }
    }

    [Token(Token = "0x60141E3")]
    [Address(RVA = "0x12F74A0", Offset = "0x12F5EA0", VA = "0x1812F74A0")]
    public void ShowAlreadyHaveCustomersNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141E3 token=0x60141E3 RVA=0x12F74A0");
    }

    [Token(Token = "0x60141E4")]
    [Address(RVA = "0x12F74B0", Offset = "0x12F5EB0", VA = "0x1812F74B0")]
    public void ShowGateNotAvailableNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141E4 token=0x60141E4 RVA=0x12F74B0");
    }

    [Token(Token = "0x60141E5")]
    [Address(RVA = "0x12F74C0", Offset = "0x12F5EC0", VA = "0x1812F74C0")]
    public void ShowAccessDeniedNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141E5 token=0x60141E5 RVA=0x12F74C0");
    }

    [Token(Token = "0x60141E6")]
    [Address(RVA = "0x12F74D0", Offset = "0x12F5ED0", VA = "0x1812F74D0")]
    public void ShowUsageTimeEndedNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141E6 token=0x60141E6 RVA=0x12F74D0");
    }

    [Token(Token = "0x60141E7")]
    [Address(RVA = "0x12F74E0", Offset = "0x12F5EE0", VA = "0x1812F74E0")]
    public void ShowTimerRemindNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141E7 token=0x60141E7 RVA=0x12F74E0");
    }

    [Token(Token = "0x60141E8")]
    [Address(RVA = "0x12F74F0", Offset = "0x12F5EF0", VA = "0x1812F74F0")]
    public void ShowGateKickAlarmNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141E8 token=0x60141E8 RVA=0x12F74F0");
    }

    [Token(Token = "0x60141E9")]
    [Address(RVA = "0x12F7500", Offset = "0x12F5F00", VA = "0x1812F7500")]
    public BufferZoneController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141E9 token=0x60141E9 RVA=0x12F7500");
    }

    [Token(Token = "0x60141F0")]
    [Address(RVA = "0x12F7ED0", Offset = "0x12F68D0", VA = "0x1812F7ED0")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__29))]
    private Task Init(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141F0 token=0x60141F0 RVA=0x12F7ED0");
    }

    [Token(Token = "0x60141F1")]
    [Address(RVA = "0x12F80D0", Offset = "0x12F6AD0", VA = "0x1812F80D0")]
    private void OnGameTypeSeted(EGameType gameType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141F1 token=0x60141F1 RVA=0x12F80D0");
    }

    [Token(Token = "0x60141F2")]
    [Address(RVA = "0x12F8360", Offset = "0x12F6D60", VA = "0x1812F8360")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141F2 token=0x60141F2 RVA=0x12F8360");
    }

    [Token(Token = "0x60141F3")]
    [Address(RVA = "0x12F8990", Offset = "0x12F7390", VA = "0x1812F8990")]
    public void RegisterContainer(BufferZoneContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141F3 token=0x60141F3 RVA=0x12F8990");
    }

    [Token(Token = "0x60141F4")]
    [Address(RVA = "0x12F8BC0", Offset = "0x12F75C0", VA = "0x1812F8BC0")]
    public void SetInnerZoneAvailabilityStatus(bool isZoneAvaliable, EBufferZoneData changesDataType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141F4 token=0x60141F4 RVA=0x12F8BC0");
    }

    [Token(Token = "0x60141F5")]
    [Address(RVA = "0x12F8BF0", Offset = "0x12F75F0", VA = "0x1812F8BF0")]
    public void SetPlayerAccessStatus(int raidID, bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141F5 token=0x60141F5 RVA=0x12F8BF0");
    }

    [Token(Token = "0x60141F6")]
    [Address(RVA = "0x12F8C20", Offset = "0x12F7620", VA = "0x1812F8C20")]
    public void SetPlayerInZoneStatus(int raidID, bool inZone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141F6 token=0x60141F6 RVA=0x12F8C20");
    }

    [Token(Token = "0x60141F7")]
    [Address(RVA = "0x12F8C60", Offset = "0x12F7660", VA = "0x1812F8C60")]
    public bool IsPlayerCanAccessBufferZone(int raidID, out BufferAccessStatusType receivedAccessStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141F7 token=0x60141F7 RVA=0x12F8C60");
    }

    [Token(Token = "0x60141F8")]
    [Address(RVA = "0x12F8D00", Offset = "0x12F7700", VA = "0x1812F8D00")]
    public bool IsPlayerHaveAccessToInnerZone(int raidID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141F8 token=0x60141F8 RVA=0x12F8D00");
    }

    [Token(Token = "0x60141F9")]
    [Address(RVA = "0x12F8DC0", Offset = "0x12F77C0", VA = "0x1812F8DC0")]
    public int GetPlayerBufferZoneUsageTimeLeft(int raidID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141F9 token=0x60141F9 RVA=0x12F8DC0");
    }

    [Token(Token = "0x60141FA")]
    [Address(RVA = "0x12F8EE0", Offset = "0x12F78E0", VA = "0x1812F8EE0")]
    public void HandleReconnectedPlayer(
        bool isInBufferZone,
        Player player,
        int bufferZoneUsageTimeLeft,
        Task onCurrentHandsControllerSpawned
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141FA token=0x60141FA RVA=0x12F8EE0");
    }

    [Token(Token = "0x60141FB")]
    [Address(RVA = "0x12F90A0", Offset = "0x12F7AA0", VA = "0x1812F90A0")]
    public void WriteStates(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141FB token=0x60141FB RVA=0x12F90A0");
    }

    [Token(Token = "0x60141FC")]
    [Address(RVA = "0x12F9280", Offset = "0x12F7C80", VA = "0x1812F9280")]
    public void ReadStates(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141FC token=0x60141FC RVA=0x12F9280");
    }

    [Token(Token = "0x60141FD")]
    [Address(RVA = "0x12F93D0", Offset = "0x12F7DD0", VA = "0x1812F93D0")]
    private void OnPlayerKilled(Player killedPlayer, IPlayer killer, DamageInfo damageInfo, EBodyPart part)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141FD token=0x60141FD RVA=0x12F93D0");
    }

    [Token(Token = "0x60141FE")]
    [Address(RVA = "0x12F9730", Offset = "0x12F8130", VA = "0x1812F9730")]
    private void OnPlayerInZoneStatusChanged(int playerRaidID, bool inZone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141FE token=0x60141FE RVA=0x12F9730");
    }

    [Token(Token = "0x60141FF")]
    [Address(RVA = "0x12F9770", Offset = "0x12F8170", VA = "0x1812F9770")]
    private void OnPlayerAllowStatusChanged(int raidID, bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060141FF token=0x60141FF RVA=0x12F9770");
    }

    [Token(Token = "0x6014200")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void DevSetPlayerAccessLevel(Player player, int levelAccess)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014200 token=0x6014200 RVA=0x6C2000");
    }

    [Token(Token = "0x6014201")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void DevResetPlayerUsageTime(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014201 token=0x6014201 RVA=0x6C2000");
    }
}
