// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using Il2CppDummyDll;

namespace CommonAssets.Scripts.Cutscenes;

[Token(Token = "0x20015E8")]
public class CutscenesServerController : IDisposable
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20015E9")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x40083B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40083BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40083BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CutscenesServerController _003C_003E4__this;

        [Token(Token = "0x40083BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6008D5C")]
        [Address(RVA = "0x246E9A0", Offset = "0x246D3A0", VA = "0x18246E9A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D5C token=0x6008D5C RVA=0x246E9A0");
        }

        [Token(Token = "0x6008D5D")]
        [Address(RVA = "0x246EE20", Offset = "0x246D820", VA = "0x18246EE20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D5D token=0x6008D5D RVA=0x246EE20");
        }
    }

    [Token(Token = "0x40083AD")]
    private const int MAX_POOLED_PROCESS_ID_BUFFERS = 4;

    [Token(Token = "0x40083AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private MapTimelinesBank _timelinesMapBank;

    [Token(Token = "0x40083AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private Dictionary<string, CutsceneBaseAction> _actions;

    [Token(Token = "0x40083B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private CancellationTokenSource _initializeCancellationTokenSource;

    [Token(Token = "0x40083B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x40083B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private bool _offlineMode;

    [Token(Token = "0x40083B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private Dictionary<int, CutsceneProcess> _cutsceneProcesses;

    [Token(Token = "0x40083B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private Dictionary<int, HashSet<int>> _skipIntentionsByProcess;

    [Token(Token = "0x40083B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly Stack<List<int>> _processIdBuffersPool;

    [Token(Token = "0x40083B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private int _nextProcessId;

    [Token(Token = "0x40083B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    private float _lagTimeCompensation;

    [Token(Token = "0x40083B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private float _syncProcessTime;

    [Token(Token = "0x6008D42")]
    [Address(RVA = "0x246A140", Offset = "0x2468B40", VA = "0x18246A140")]
    public CutscenesServerController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D42 token=0x6008D42 RVA=0x246A140");
    }

    [Token(Token = "0x6008D43")]
    [Address(RVA = "0x246A680", Offset = "0x2469080", VA = "0x18246A680")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__13))]
    private Task Init(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D43 token=0x6008D43 RVA=0x246A680");
    }

    [Token(Token = "0x6008D44")]
    [Address(RVA = "0x246A830", Offset = "0x2469230", VA = "0x18246A830")]
    public void RegisterCutSceneAction(CutsceneBaseAction action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D44 token=0x6008D44 RVA=0x246A830");
    }

    [Token(Token = "0x6008D45")]
    [Address(RVA = "0x246A8F0", Offset = "0x24692F0", VA = "0x18246A8F0")]
    private void FindMapTimelinesBank()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D45 token=0x6008D45 RVA=0x246A8F0");
    }

    [Token(Token = "0x6008D46")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D46 token=0x6008D46 RVA=0x6C2000");
    }

    [Token(Token = "0x6008D47")]
    [Address(RVA = "0x246AAE0", Offset = "0x24694E0", VA = "0x18246AAE0")]
    private void OnUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D47 token=0x6008D47 RVA=0x246AAE0");
    }

    [Token(Token = "0x6008D48")]
    [Address(RVA = "0x246AF50", Offset = "0x2469950", VA = "0x18246AF50")]
    public CutsceneProcess StartCutscene(
        string cutsceneId,
        List<int> playersId,
        bool fixedTime = false,
        bool forceMode = false,
        float initTime = 0f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D48 token=0x6008D48 RVA=0x246AF50");
    }

    [Token(Token = "0x6008D49")]
    [Address(RVA = "0x246B6A0", Offset = "0x246A0A0", VA = "0x18246B6A0")]
    private bool TryFindTimelineData(string cutsceneId, out MapTimelineData timelineData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D49 token=0x6008D49 RVA=0x246B6A0");
    }

    [Token(Token = "0x6008D4A")]
    [Address(RVA = "0x246B920", Offset = "0x246A320", VA = "0x18246B920")]
    private void ForceEndCutscenesIfPlayersInProcess(List<int> playersId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D4A token=0x6008D4A RVA=0x246B920");
    }

    [Token(Token = "0x6008D4B")]
    [Address(RVA = "0x246BFA0", Offset = "0x246A9A0", VA = "0x18246BFA0")]
    public void StartCutsceneWithTime(string cutsceneId, List<int> playersId, bool fixedTime = false, bool forceMode = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D4B token=0x6008D4B RVA=0x246BFA0");
    }

    [Token(Token = "0x6008D4C")]
    [Address(RVA = "0x246C300", Offset = "0x246AD00", VA = "0x18246C300")]
    public bool CheckPlayerInCutscene(IPlayer player, out CutsceneProcess cutsceneProcess)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D4C token=0x6008D4C RVA=0x246C300");
    }

    [Token(Token = "0x6008D4D")]
    [Address(RVA = "0x246C660", Offset = "0x246B060", VA = "0x18246C660")]
    public void SkipCutscene(int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D4D token=0x6008D4D RVA=0x246C660");
    }

    [Token(Token = "0x6008D4E")]
    [Address(RVA = "0x246C9E0", Offset = "0x246B3E0", VA = "0x18246C9E0")]
    public void PlayerViewCutsceneComplete(string cutsceneId, int cutsceneProcessId, int playerID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D4E token=0x6008D4E RVA=0x246C9E0");
    }

    [Token(Token = "0x6008D4F")]
    [Address(RVA = "0x246CB80", Offset = "0x246B580", VA = "0x18246CB80")]
    private CutsceneProcess FindPlayerProcessByCutsceneId(string cutsceneId, int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D4F token=0x6008D4F RVA=0x246CB80");
    }

    [Token(Token = "0x6008D50")]
    [Address(RVA = "0x246CE60", Offset = "0x246B860", VA = "0x18246CE60")]
    private void EndCutscene(string cutsceneId, int cutsceneProcessId, CutsceneProcess process, List<int> playersId, bool skip = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D50 token=0x6008D50 RVA=0x246CE60");
    }

    [Token(Token = "0x6008D51")]
    [Address(RVA = "0x246D2E0", Offset = "0x246BCE0", VA = "0x18246D2E0")]
    private void EndCutscenes(List<int> processIds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D51 token=0x6008D51 RVA=0x246D2E0");
    }

    [Token(Token = "0x6008D52")]
    [Address(RVA = "0x246D400", Offset = "0x246BE00", VA = "0x18246D400")]
    public void ImmediateEndAllCutscenes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D52 token=0x6008D52 RVA=0x246D400");
    }

    [Token(Token = "0x6008D53")]
    [Address(RVA = "0x246D770", Offset = "0x246C170", VA = "0x18246D770")]
    private void ClearSkipIntentions(int processId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D53 token=0x6008D53 RVA=0x246D770");
    }

    [Token(Token = "0x6008D54")]
    [Address(RVA = "0x246D7D0", Offset = "0x246C1D0", VA = "0x18246D7D0")]
    private void TrimSkipIntentions(CutsceneProcess process)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D54 token=0x6008D54 RVA=0x246D7D0");
    }

    [Token(Token = "0x6008D55")]
    [Address(RVA = "0x246DBE0", Offset = "0x246C5E0", VA = "0x18246DBE0")]
    private void RemoveSkipIntention(CutsceneProcess process, int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D55 token=0x6008D55 RVA=0x246DBE0");
    }

    [Token(Token = "0x6008D56")]
    [Address(RVA = "0x246DCE0", Offset = "0x246C6E0", VA = "0x18246DCE0")]
    private void BroadcastSkipIntentions(CutsceneProcess process)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D56 token=0x6008D56 RVA=0x246DCE0");
    }

    [Token(Token = "0x6008D57")]
    [Address(RVA = "0x246E0F0", Offset = "0x246CAF0", VA = "0x18246E0F0")]
    private void InitActions(string[] actionsId, List<int> playersId, string cutsceneId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D57 token=0x6008D57 RVA=0x246E0F0");
    }

    [Token(Token = "0x6008D58")]
    [Address(RVA = "0x246E320", Offset = "0x246CD20", VA = "0x18246E320")]
    private void InitAction(string actionId, [Optional] List<int> playersId, string cutsceneId = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D58 token=0x6008D58 RVA=0x246E320");
    }

    [Token(Token = "0x6008D59")]
    [Address(RVA = "0x246E500", Offset = "0x246CF00", VA = "0x18246E500")]
    private void DeinitAllActions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D59 token=0x6008D59 RVA=0x246E500");
    }

    [Token(Token = "0x6008D5A")]
    [Address(RVA = "0x246E7F0", Offset = "0x246D1F0", VA = "0x18246E7F0")]
    private List<int> RentProcessIdBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D5A token=0x6008D5A RVA=0x246E7F0");
    }

    [Token(Token = "0x6008D5B")]
    [Address(RVA = "0x246E900", Offset = "0x246D300", VA = "0x18246E900")]
    private void ReturnProcessIdBuffer(List<int> buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D5B token=0x6008D5B RVA=0x246E900");
    }
}
