// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20018F5")]
public class RadioTransmitterHandler : BaseRecodableItemHandler
{
    [Token(Token = "0x40093EF")]
    private const string LIGHTHOUSE_LOCATION_ID = "Lighthouse";

    [Token(Token = "0x40093F0")]
    [FieldOffset(Offset = "0x18")]
    private Player _player;

    [Token(Token = "0x40093F1")]
    [FieldOffset(Offset = "0x20")]
    private RadioTransmitterRecodableComponent _recodableComponent;

    [Token(Token = "0x40093F2")]
    [FieldOffset(Offset = "0x28")]
    private bool _isOfflineGame;

    [Token(Token = "0x40093F3")]
    [FieldOffset(Offset = "0x29")]
    private bool _inLighthouseLocation;

    [Token(Token = "0x40093F4")]
    [FieldOffset(Offset = "0x30")]
    private List<IPlayer> _teammatesList;

    [Token(Token = "0x40093F5")]
    [FieldOffset(Offset = "0x38")]
    private List<BotOwner> _exceptionBotsList;

    [Token(Token = "0x40093F6")]
    [FieldOffset(Offset = "0x40")]
    private WildSpawnType[] _exceptionBotRoles;

    [Token(Token = "0x40093F7")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action<Player> m_OnStatusChanged;

    [Token(Token = "0x40093F8")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action m_OnAllTeammatesChangeRadioTransmitterStatus;

    [Token(Token = "0x17001840")]
    public RadioTransmitterStatus Status
    {
        [Token(Token = "0x6009EB3")]
        [Address(RVA = "0x2595170", Offset = "0x2593B70", VA = "0x182595170")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EB3 token=0x6009EB3 RVA=0x2595170"); }
    }

    [Token(Token = "0x17001841")]
    public RadioTransmitterRecodableComponent RecodableComponent
    {
        [Token(Token = "0x6009EB4")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06009EB4 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._recodableComponent;
        }
    }

    [Token(Token = "0x140001AA")]
    public event Action<Player> OnStatusChanged
    {
        [Token(Token = "0x6009EAF")]
        [Address(RVA = "0x2594D70", Offset = "0x2593770", VA = "0x182594D70")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EAF token=0x6009EAF RVA=0x2594D70"); }
        [Token(Token = "0x6009EB0")]
        [Address(RVA = "0x2594E80", Offset = "0x2593880", VA = "0x182594E80")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EB0 token=0x6009EB0 RVA=0x2594E80"); }
    }

    [Token(Token = "0x140001AB")]
    public event Action OnAllTeammatesChangeRadioTransmitterStatus
    {
        [Token(Token = "0x6009EB1")]
        [Address(RVA = "0x2594F90", Offset = "0x2593990", VA = "0x182594F90")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EB1 token=0x6009EB1 RVA=0x2594F90"); }
        [Token(Token = "0x6009EB2")]
        [Address(RVA = "0x2595080", Offset = "0x2593A80", VA = "0x182595080")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EB2 token=0x6009EB2 RVA=0x2595080"); }
    }

    [Token(Token = "0x6009EB5")]
    [Address(RVA = "0x2595190", Offset = "0x2593B90", VA = "0x182595190")]
    public RadioTransmitterHandler(RadioTransmitterRecodableComponent radioTransmitterRecodableComponent, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EB5 token=0x6009EB5 RVA=0x2595190");
    }

    [Token(Token = "0x6009EB6")]
    [Address(RVA = "0x25953C0", Offset = "0x2593DC0", VA = "0x1825953C0")]
    private void InitializeHandler(RadioTransmitterRecodableComponent radioTransmitterRecodableComponent, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EB6 token=0x6009EB6 RVA=0x25953C0");
    }

    [Token(Token = "0x6009EB7")]
    [Address(RVA = "0x2595630", Offset = "0x2594030", VA = "0x182595630")]
    public void ReInitInOfflineGame(RadioTransmitterRecodableComponent radioTransmitterRecodableComponent, LocalPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EB7 token=0x6009EB7 RVA=0x2595630");
    }

    [Token(Token = "0x6009EB8")]
    [Address(RVA = "0xCCD1B0", Offset = "0xCCBBB0", VA = "0x180CCD1B0", Slot = "1")]
    ~RadioTransmitterHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EB8 token=0x6009EB8 RVA=0xCCD1B0");
    }

    [Token(Token = "0x6009EB9")]
    [Address(RVA = "0x2595640", Offset = "0x2594040", VA = "0x182595640")]
    public void OnPlayerAddRecodableHandler(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EB9 token=0x6009EB9 RVA=0x2595640");
    }

    [Token(Token = "0x6009EBA")]
    [Address(RVA = "0x25956C0", Offset = "0x25940C0", VA = "0x1825956C0")]
    public void OnPlayerRemoveRecodableHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EBA token=0x6009EBA RVA=0x25956C0");
    }

    [Token(Token = "0x6009EBB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnStartSession()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EBB token=0x6009EBB RVA=0x6C2000");
    }

    [Token(Token = "0x6009EBC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnPlayerConnectOrReconnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EBC token=0x6009EBC RVA=0x6C2000");
    }

    [Token(Token = "0x6009EBD")]
    [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
    private void SetPlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EBD token=0x6009EBD RVA=0x759C30");
    }

    [Token(Token = "0x6009EBE")]
    [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
    private void SetRecodableComponent(RadioTransmitterRecodableComponent recodableComponent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EBE token=0x6009EBE RVA=0x710A20");
    }

    [Token(Token = "0x6009EBF")]
    [Address(RVA = "0x2595780", Offset = "0x2594180", VA = "0x182595780")]
    private void SetInitialStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EBF token=0x6009EBF RVA=0x2595780");
    }

    [Token(Token = "0x6009EC0")]
    [Address(RVA = "0x2595820", Offset = "0x2594220", VA = "0x182595820")]
    public void SetEncoded(bool isEncoded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EC0 token=0x6009EC0 RVA=0x2595820");
    }

    [Token(Token = "0x6009EC1")]
    [Address(RVA = "0x2595870", Offset = "0x2594270", VA = "0x182595870")]
    private void DetermainLocation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EC1 token=0x6009EC1 RVA=0x2595870");
    }

    [Token(Token = "0x6009EC2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void DetermainServerMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EC2 token=0x6009EC2 RVA=0x6C2000");
    }

    [Token(Token = "0x6009EC3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EC3 token=0x6009EC3 RVA=0x6C2000");
    }

    [Token(Token = "0x6009EC4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EC4 token=0x6009EC4 RVA=0x6C2000");
    }

    [Token(Token = "0x6009EC5")]
    [Address(RVA = "0x2595940", Offset = "0x2594340", VA = "0x182595940")]
    private void FindExceptionBots()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EC5 token=0x6009EC5 RVA=0x2595940");
    }

    [Token(Token = "0x6009EC6")]
    [Address(RVA = "0x2595D60", Offset = "0x2594760", VA = "0x182595D60")]
    private void FindPlayerTeammates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EC6 token=0x6009EC6 RVA=0x2595D60");
    }

    [Token(Token = "0x6009EC7")]
    [Address(RVA = "0x25961E0", Offset = "0x2594BE0", VA = "0x1825961E0")]
    private void SetInitialRadioTransmitterState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EC7 token=0x6009EC7 RVA=0x25961E0");
    }

    [Token(Token = "0x6009EC8")]
    [Address(RVA = "0x25961E0", Offset = "0x2594BE0", VA = "0x1825961E0")]
    private void RecalculateStatuses()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EC8 token=0x6009EC8 RVA=0x25961E0");
    }

    [Token(Token = "0x6009EC9")]
    [Address(RVA = "0x25961F0", Offset = "0x2594BF0", VA = "0x1825961F0")]
    private bool AllTeammatesHaveEncodedRadioTransmitter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EC9 token=0x6009EC9 RVA=0x25961F0");
    }

    [Token(Token = "0x6009ECA")]
    [Address(RVA = "0x25963C0", Offset = "0x2594DC0", VA = "0x1825963C0")]
    private void RecalculatePlayerRadioTransmitterState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ECA token=0x6009ECA RVA=0x25963C0");
    }

    [Token(Token = "0x6009ECB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void RecalculateTeammatesRadioTransmitterState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ECB token=0x6009ECB RVA=0x6C2000");
    }

    [Token(Token = "0x6009ECC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void OnGetRadioTransmitterStatusFromClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ECC token=0x6009ECC RVA=0x6C2000");
    }

    [Token(Token = "0x6009ECD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void SendRadioTransmitterDataToClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ECD token=0x6009ECD RVA=0x6C2000");
    }

    [Token(Token = "0x6009ECE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void SendClientRadioTransmitterState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ECE token=0x6009ECE RVA=0x6C2000");
    }

    [Token(Token = "0x6009ECF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void SendObserverRadioTransmitterStateForAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ECF token=0x6009ECF RVA=0x6C2000");
    }
}
