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
using EFT;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.GameEvents;

[Token(Token = "0x2001297")]
public class HalloweenInfectedEventAudioPlayer : IGameEventAudioPlayer
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001298")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x4007101")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4007102")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4007103")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HalloweenInfectedEventAudioPlayer _003C_003E4__this;

        [Token(Token = "0x4007104")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4007105")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<SoundBank> _003C_003Eu__1;

        [Token(Token = "0x6007992")]
        [Address(RVA = "0x225A120", Offset = "0x2258B20", VA = "0x18225A120", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007992 token=0x6007992 RVA=0x225A120");
        }

        [Token(Token = "0x6007993")]
        [Address(RVA = "0x225A940", Offset = "0x2259340", VA = "0x18225A940", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007993 token=0x6007993 RVA=0x225A940");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001299")]
    [CompilerGenerated]
    private struct _003CLoadBank_003Ed__14 : IAsyncStateMachine
    {
        [Token(Token = "0x4007106")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4007107")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<SoundBank> _003C_003Et__builder;

        [Token(Token = "0x4007108")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string path;

        [Token(Token = "0x4007109")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400710A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private ResourceRequest _003CloadOperation_003E5__2;

        [Token(Token = "0x400710B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6007994")]
        [Address(RVA = "0x225A9A0", Offset = "0x22593A0", VA = "0x18225A9A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007994 token=0x6007994 RVA=0x225A9A0");
        }

        [Token(Token = "0x6007995")]
        [Address(RVA = "0x225ADB0", Offset = "0x22597B0", VA = "0x18225ADB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007995 token=0x6007995 RVA=0x225ADB0");
        }
    }

    [Token(Token = "0x40070F8")]
    private const string ZOMBIE_CROWD_SOUND_BANK_PATH = "Audio/Events/InfectedEvent/ZombieAttackEventScreams";

    [Token(Token = "0x40070F9")]
    private const int MAX_ZOMBIE_SCREAMS_COUNT = 10;

    [Token(Token = "0x40070FA")]
    private const float MAX_ZOMBIE_SCREAM_RADIUS = 100f;

    [Token(Token = "0x40070FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly HashSet<Vector3> _randomPoints;

    [Token(Token = "0x40070FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly Vector2 _screamsRandomDelayRange;

    [Token(Token = "0x40070FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private CancellationTokenSource _tokenSource;

    [Token(Token = "0x40070FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private SoundBank _zombieCrowdSoundBank;

    [Token(Token = "0x40070FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private Action _unsubscribeOnStop;

    [Token(Token = "0x4007100")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private bool IsRunning__BackingField;

    [Token(Token = "0x17001265")]
    public bool IsRunning
    {
        [Token(Token = "0x6007988")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007988 nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsRunning__BackingField;
        }
        [Token(Token = "0x6007989")]
        [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007989 nativeRVA=0x73CB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsRunning__BackingField = value;
        }
    }

    [Token(Token = "0x600798A")]
    [Address(RVA = "0x2258D10", Offset = "0x2257710", VA = "0x182258D10", Slot = "5")]
    public void Run()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600798A token=0x600798A RVA=0x2258D10");
    }

    [Token(Token = "0x600798B")]
    [Address(RVA = "0x2258FB0", Offset = "0x22579B0", VA = "0x182258FB0")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__13))]
    private Task Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600798B token=0x600798B RVA=0x2258FB0");
    }

    [Token(Token = "0x600798C")]
    [Address(RVA = "0x2259160", Offset = "0x2257B60", VA = "0x182259160")]
    [AsyncStateMachine(typeof(_003CLoadBank_003Ed__14))]
    private Task<SoundBank> LoadBank(string path, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600798C token=0x600798C RVA=0x2259160");
    }

    [Token(Token = "0x600798D")]
    [Address(RVA = "0x2259350", Offset = "0x2257D50", VA = "0x182259350", Slot = "6")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600798D token=0x600798D RVA=0x2259350");
    }

    [Token(Token = "0x600798E")]
    [Address(RVA = "0x22593E0", Offset = "0x2257DE0", VA = "0x1822593E0")]
    private void ZombieAttackEventHandler(BotsCrowdSpawnEvent spawnEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600798E token=0x600798E RVA=0x22593E0");
    }

    [Token(Token = "0x600798F")]
    [Address(RVA = "0x2259AB0", Offset = "0x22584B0", VA = "0x182259AB0")]
    private HashSet<Vector3> GetRandomPointsInCircle(Vector3 center, float radius, int pointsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600798F token=0x600798F RVA=0x2259AB0");
    }

    [Token(Token = "0x6007990")]
    [Address(RVA = "0x2259CC0", Offset = "0x22586C0", VA = "0x182259CC0")]
    private void PlayZombieAttackEventSound(Vector3 position, EnvironmentType environment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007990 token=0x6007990 RVA=0x2259CC0");
    }

    [Token(Token = "0x6007991")]
    [Address(RVA = "0x225A060", Offset = "0x2258A60", VA = "0x18225A060")]
    public HalloweenInfectedEventAudioPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007991 token=0x6007991 RVA=0x225A060");
    }
}
