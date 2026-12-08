// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonAssets.Scripts.Game;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Cutscenes;

[Token(Token = "0x20015DB")]
public class FinallExitZone : MonoBehaviour, IPhysicsTrigger
{
    [Token(Token = "0x20015DC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass46_0
    {
        [Token(Token = "0x4008375")]
        [FieldOffset(Offset = "0x10")]
        public HashSet<int> cutsceneStartedProfileIds;

        [Token(Token = "0x6008D13")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass46_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D13 token=0x6008D13 RVA=0x6C2000");
        }

        [Token(Token = "0x6008D14")]
        [Address(RVA = "0x2467B50", Offset = "0x2466550", VA = "0x182467B50")]
        internal void _003CFinalizeEvacuatedPlayers_003Eg__ExitZoneEvent_007C0(FinalCutsceneStartEvent cutsceneEvent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D14 token=0x6008D14 RVA=0x2467B50");
        }
    }

    [Token(Token = "0x20015DD")]
    [CompilerGenerated]
    private sealed class _003CFinalizeEvacuatedPlayers_003Ed__46 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4008376")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4008377")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4008378")]
        [FieldOffset(Offset = "0x20")]
        public FinallExitZone _003C_003E4__this;

        [Token(Token = "0x4008379")]
        [FieldOffset(Offset = "0x28")]
        private _003C_003Ec__DisplayClass46_0 _003C_003E8__1;

        [Token(Token = "0x400837A")]
        [FieldOffset(Offset = "0x30")]
        private EndByExitTrigerScenario.IGame _003Cgame_003E5__2;

        [Token(Token = "0x400837B")]
        [FieldOffset(Offset = "0x38")]
        private List<IObserverToPlayerBridge> _003Cpending_003E5__3;

        [Token(Token = "0x400837C")]
        [FieldOffset(Offset = "0x40")]
        private HashSet<int> _003CevacuateDoneProfileIds_003E5__4;

        [Token(Token = "0x400837D")]
        [FieldOffset(Offset = "0x48")]
        private List<IObserverToPlayerBridge> _003CremoveBuffer_003E5__5;

        [Token(Token = "0x400837E")]
        [FieldOffset(Offset = "0x50")]
        private TimeSpan _003Ctimeout_003E5__6;

        [Token(Token = "0x400837F")]
        [FieldOffset(Offset = "0x58")]
        private float _003CstartTime_003E5__7;

        [Token(Token = "0x4008380")]
        [FieldOffset(Offset = "0x60")]
        private Action _003Cunsub_003E5__8;

        [Token(Token = "0x17001494")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6008D18")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D18 token=0x6008D18 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001495")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008D1A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D1A token=0x6008D1A RVA=0x765DD0"); }
        }

        [Token(Token = "0x6008D15")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFinalizeEvacuatedPlayers_003Ed__46(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D15 token=0x6008D15 RVA=0x6C2010");
        }

        [Token(Token = "0x6008D16")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D16 token=0x6008D16 RVA=0x6C2000");
        }

        [Token(Token = "0x6008D17")]
        [Address(RVA = "0x2467BC0", Offset = "0x24665C0", VA = "0x182467BC0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D17 token=0x6008D17 RVA=0x2467BC0");
        }

        [Token(Token = "0x6008D19")]
        [Address(RVA = "0x2468880", Offset = "0x2467280", VA = "0x182468880", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D19 token=0x6008D19 RVA=0x2468880");
        }
    }

    [Token(Token = "0x20015DE")]
    [CompilerGenerated]
    private sealed class _003CInitCoroutine_003Ed__36 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4008381")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4008382")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4008383")]
        [FieldOffset(Offset = "0x20")]
        private AbstractGame _003Cgame_003E5__2;

        [Token(Token = "0x17001496")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6008D1E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D1E token=0x6008D1E RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001497")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008D20")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D20 token=0x6008D20 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6008D1B")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CInitCoroutine_003Ed__36(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D1B token=0x6008D1B RVA=0x6C2010");
        }

        [Token(Token = "0x6008D1C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D1C token=0x6008D1C RVA=0x6C2000");
        }

        [Token(Token = "0x6008D1D")]
        [Address(RVA = "0x24688C0", Offset = "0x24672C0", VA = "0x1824688C0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D1D token=0x6008D1D RVA=0x24688C0");
        }

        [Token(Token = "0x6008D1F")]
        [Address(RVA = "0x2468C20", Offset = "0x2467620", VA = "0x182468C20", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D1F token=0x6008D1F RVA=0x2468C20");
        }
    }

    [Token(Token = "0x20015DF")]
    [CompilerGenerated]
    private sealed class _003COnFinalExitZoneInitCoroutine_003Ed__58 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4008384")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4008385")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4008386")]
        [FieldOffset(Offset = "0x20")]
        public FinallExitZone _003C_003E4__this;

        [Token(Token = "0x4008387")]
        [FieldOffset(Offset = "0x28")]
        public FinalExitZoneInitEvent finalExitZoneEvent;

        [Token(Token = "0x17001498")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6008D24")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D24 token=0x6008D24 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001499")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008D26")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D26 token=0x6008D26 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6008D21")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003COnFinalExitZoneInitCoroutine_003Ed__58(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D21 token=0x6008D21 RVA=0x6C2010");
        }

        [Token(Token = "0x6008D22")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D22 token=0x6008D22 RVA=0x6C2000");
        }

        [Token(Token = "0x6008D23")]
        [Address(RVA = "0x2468C60", Offset = "0x2467660", VA = "0x182468C60", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D23 token=0x6008D23 RVA=0x2468C60");
        }

        [Token(Token = "0x6008D25")]
        [Address(RVA = "0x2468F30", Offset = "0x2467930", VA = "0x182468F30", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D25 token=0x6008D25 RVA=0x2468F30");
        }
    }

    [Token(Token = "0x4008354")]
    [FieldOffset(Offset = "0x20")]
    public List<CutsceneVariant> finalCutscenesVariants;

    [Token(Token = "0x4008355")]
    [FieldOffset(Offset = "0x28")]
    private Dictionary<string, string> _cutsceneByQuest;

    [Token(Token = "0x4008356")]
    [FieldOffset(Offset = "0x30")]
    public List<FinalExitQuestRequirement> questItemsRequirements;

    [Token(Token = "0x4008357")]
    [FieldOffset(Offset = "0x38")]
    private Vector2 _playersToEvacuateRandom;

    [Token(Token = "0x4008358")]
    [FieldOffset(Offset = "0x40")]
    private int _minPLayersToEvacuate;

    [Token(Token = "0x4008359")]
    [FieldOffset(Offset = "0x44")]
    private int _playersToEvacuate;

    [Token(Token = "0x400835A")]
    [FieldOffset(Offset = "0x48")]
    private List<IObserverToPlayerBridge> _playersInZone;

    [Token(Token = "0x400835B")]
    [FieldOffset(Offset = "0x50")]
    private bool _evacuateInitialized;

    [Token(Token = "0x400835C")]
    [FieldOffset(Offset = "0x51")]
    private bool _waitingEvacuateTimeLeft;

    [Token(Token = "0x400835D")]
    [FieldOffset(Offset = "0x52")]
    private bool _showPlayersCounter;

    [Token(Token = "0x400835E")]
    [FieldOffset(Offset = "0x53")]
    private bool _zoneActive;

    [Token(Token = "0x400835F")]
    [FieldOffset(Offset = "0x54")]
    public float evacuateTimer;

    [Token(Token = "0x4008360")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private float _evacuateTimerElapsed;

    [Token(Token = "0x4008361")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private Action<EBtrState> m_OnStateChanged;

    [Token(Token = "0x4008362")]
    [FieldOffset(Offset = "0x68")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x4008363")]
    [FieldOffset(Offset = "0x70")]
    private int _alivePLayers;

    [Token(Token = "0x4008364")]
    [FieldOffset(Offset = "0x78")]
    private List<Player> _allAlivePlayersList;

    [Token(Token = "0x4008365")]
    private const string FINAL_EXIT_NAME = "FinalEvacuateExit";

    [Token(Token = "0x4008366")]
    private const string FINAL_EXIT_SEATS_DESCRIPTION = "FinalShipSeats";

    [Token(Token = "0x4008367")]
    private const string FINAL_EXIT_DESCRIPTION = "ExitZUBRDescriptions";

    [Token(Token = "0x4008368")]
    private const string FINAL_EXIT_CONDITION = "FinalShipSeatsCondition";

    [Token(Token = "0x4008369")]
    private const string FINAL_EXIT_CONDITION_SEATS_COUNT = "FinalSeats";

    [Token(Token = "0x400836A")]
    private const string FINAL_EXIT_CONDITION_SEATS_PLAYERS = "FinalPlayers";

    [Token(Token = "0x400836B")]
    private const string FINAL_NO_ITEM_EXIT_MESSAGE = "FinalNoQuestItemMesasge";

    [Token(Token = "0x400836C")]
    private const string FINAL_OVER_SEATS_EXIT_MESSAGE_PART1 = "FinalExitOverSeatsMesasgePt1";

    [Token(Token = "0x400836D")]
    private const string FINAL_OVER_SEATS_EXIT_MESSAGE_PART2 = "FinalExitOverSeatsMesasgePt2";

    [Token(Token = "0x400836E")]
    [FieldOffset(Offset = "0x80")]
    private bool _isWatchingFinalCutscene;

    [Token(Token = "0x400836F")]
    [FieldOffset(Offset = "0x84")]
    private float _toEndRaidTimeBuffer;

    [Token(Token = "0x4008370")]
    [FieldOffset(Offset = "0x88")]
    public int testALivePlayers;

    [Token(Token = "0x4008371")]
    [FieldOffset(Offset = "0x90")]
    private IEnumerable<Item> _playerInRaidItems;

    [Token(Token = "0x4008372")]
    [FieldOffset(Offset = "0x98")]
    private List<IObserverToPlayerBridge> _playersCompleteQuests;

    [Token(Token = "0x4008373")]
    [FieldOffset(Offset = "0xA0")]
    private List<IObserverToPlayerBridge> _playersSurvived;

    [Token(Token = "0x4008374")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x17001493")]
    public string Description
    {
        [Token(Token = "0x6008D09")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008D09 nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x14000165")]
    public event Action<EBtrState> OnStateChanged
    {
        [Token(Token = "0x6008CF6")]
        [Address(RVA = "0x2464F00", Offset = "0x2463900", VA = "0x182464F00")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CF6 token=0x6008CF6 RVA=0x2464F00"); }
        [Token(Token = "0x6008CF7")]
        [Address(RVA = "0x2465010", Offset = "0x2463A10", VA = "0x182465010")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CF7 token=0x6008CF7 RVA=0x2465010"); }
    }

    [Token(Token = "0x6008CF8")]
    [Address(RVA = "0x2465120", Offset = "0x2463B20", VA = "0x182465120")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CF8 token=0x6008CF8 RVA=0x2465120");
    }

    [Token(Token = "0x6008CF9")]
    [Address(RVA = "0x2465540", Offset = "0x2463F40", VA = "0x182465540")]
    private void OnFinalCutsceneStartEvent(FinalCutsceneStartEvent incomingEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CF9 token=0x6008CF9 RVA=0x2465540");
    }

    [Token(Token = "0x6008CFA")]
    [Address(RVA = "0x24655B0", Offset = "0x2463FB0", VA = "0x1824655B0")]
    [IteratorStateMachine(typeof(_003CInitCoroutine_003Ed__36))]
    private IEnumerator InitCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CFA token=0x6008CFA RVA=0x24655B0");
    }

    [Token(Token = "0x6008CFB")]
    [Address(RVA = "0x24655F0", Offset = "0x2463FF0", VA = "0x1824655F0")]
    private void OnPlayerConnectedOrReconnected(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CFB token=0x6008CFB RVA=0x24655F0");
    }

    [Token(Token = "0x6008CFC")]
    [Address(RVA = "0x2465670", Offset = "0x2464070", VA = "0x182465670")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CFC token=0x6008CFC RVA=0x2465670");
    }

    [Token(Token = "0x6008CFD")]
    [Address(RVA = "0x2465720", Offset = "0x2464120", VA = "0x182465720")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CFD token=0x6008CFD RVA=0x2465720");
    }

    [Token(Token = "0x6008CFE")]
    [Address(RVA = "0x2465DE0", Offset = "0x24647E0", VA = "0x182465DE0")]
    public void InitZoneServer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CFE token=0x6008CFE RVA=0x2465DE0");
    }

    [Token(Token = "0x6008CFF")]
    [Address(RVA = "0x2466220", Offset = "0x2464C20", VA = "0x182466220")]
    public void InitZoneClient(int playersToEvacuate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008CFF token=0x6008CFF RVA=0x2466220");
    }

    [Token(Token = "0x6008D00")]
    [Address(RVA = "0x24663F0", Offset = "0x2464DF0", VA = "0x1824663F0")]
    private void BuildCutsceneMapping()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D00 token=0x6008D00 RVA=0x24663F0");
    }

    [Token(Token = "0x6008D01")]
    [Address(RVA = "0x2466600", Offset = "0x2465000", VA = "0x182466600")]
    public void ActivateCutsceneForPlayer(Player player, string cutsceneId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D01 token=0x6008D01 RVA=0x2466600");
    }

    [Token(Token = "0x6008D02")]
    [Address(RVA = "0x24667C0", Offset = "0x24651C0", VA = "0x1824667C0")]
    public void WaitingEvacuateTimeLeft()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D02 token=0x6008D02 RVA=0x24667C0");
    }

    [Token(Token = "0x6008D03")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void InitEvacuate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D03 token=0x6008D03 RVA=0x6C2000");
    }

    [Token(Token = "0x6008D04")]
    [Address(RVA = "0x24667D0", Offset = "0x24651D0", VA = "0x1824667D0")]
    [IteratorStateMachine(typeof(_003CFinalizeEvacuatedPlayers_003Ed__46))]
    private IEnumerator FinalizeEvacuatedPlayers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D04 token=0x6008D04 RVA=0x24667D0");
    }

    [Token(Token = "0x6008D05")]
    [Address(RVA = "0x2466870", Offset = "0x2465270", VA = "0x182466870")]
    private void ImmediateBadEndForPlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D05 token=0x6008D05 RVA=0x2466870");
    }

    [Token(Token = "0x6008D06")]
    [Address(RVA = "0x2466930", Offset = "0x2465330", VA = "0x182466930")]
    private void CalculatePlayersCountToEvacuate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D06 token=0x6008D06 RVA=0x2466930");
    }

    [Token(Token = "0x6008D07")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public void OnTriggerEnter(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D07 token=0x6008D07 RVA=0x6C2000");
    }

    [Token(Token = "0x6008D08")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void OnTriggerExit(Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D08 token=0x6008D08 RVA=0x6C2000");
    }

    [Token(Token = "0x6008D0A")]
    [Address(RVA = "0x2466BE0", Offset = "0x24655E0", VA = "0x182466BE0")]
    private string GetVariantCutsceneId(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D0A token=0x6008D0A RVA=0x2466BE0");
    }

    [Token(Token = "0x6008D0B")]
    [Address(RVA = "0x2466EC0", Offset = "0x24658C0", VA = "0x182466EC0")]
    private void OnFinalExitZoneInitEvent(FinalExitZoneInitEvent finalExitZoneEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D0B token=0x6008D0B RVA=0x2466EC0");
    }

    [Token(Token = "0x6008D0C")]
    [Address(RVA = "0x2466FD0", Offset = "0x24659D0", VA = "0x182466FD0")]
    private void OnChangeFinalExitStateEvent(ChangeFinalExitStateEvent changeFinalExitStateEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D0C token=0x6008D0C RVA=0x2466FD0");
    }

    [Token(Token = "0x6008D0D")]
    [Address(RVA = "0x2467470", Offset = "0x2465E70", VA = "0x182467470")]
    private float GetEvacuateTimeRemaining()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D0D token=0x6008D0D RVA=0x2467470");
    }

    [Token(Token = "0x6008D0E")]
    [Address(RVA = "0x2467490", Offset = "0x2465E90", VA = "0x182467490")]
    [IteratorStateMachine(typeof(_003COnFinalExitZoneInitCoroutine_003Ed__58))]
    private IEnumerator OnFinalExitZoneInitCoroutine(FinalExitZoneInitEvent finalExitZoneEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D0E token=0x6008D0E RVA=0x2467490");
    }

    [Token(Token = "0x6008D0F")]
    [Address(RVA = "0x2467590", Offset = "0x2465F90", VA = "0x182467590")]
    public float GetEvacuateTimerByEndRaid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D0F token=0x6008D0F RVA=0x2467590");
    }

    [Token(Token = "0x6008D10")]
    [Address(RVA = "0x24676F0", Offset = "0x24660F0", VA = "0x1824676F0")]
    public FinallExitZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D10 token=0x6008D10 RVA=0x24676F0");
    }

    [Token(Token = "0x6008D11")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D11 token=0x6008D11 RVA=0x8209B0");
    }

    [Token(Token = "0x6008D12")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "7")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D12 token=0x6008D12 RVA=0x820A50");
    }
}
