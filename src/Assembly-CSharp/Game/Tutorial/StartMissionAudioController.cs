// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using AnimationEventSystem;
using Audio.Data;
using Diz.DependencyManager;
using Diz.Resources;
using EFT;
using Il2CppDummyDll;

namespace Game.Tutorial;

[Token(Token = "0x2001014")]
public class StartMissionAudioController : IDisposable
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001015")]
    [CompilerGenerated]
    private struct _003CPreloadSounds_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x400641E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400641F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4006420")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public StartMissionAudioController _003C_003E4__this;

        [Token(Token = "0x4006421")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private IEasyAssets _003CeasyAssets_003E5__2;

        [Token(Token = "0x4006422")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6006BDD")]
        [Address(RVA = "0x2178410", Offset = "0x2176E10", VA = "0x182178410", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BDD token=0x6006BDD RVA=0x2178410");
        }

        [Token(Token = "0x6006BDE")]
        [Address(RVA = "0x2178B10", Offset = "0x2177510", VA = "0x182178B10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BDE token=0x6006BDE RVA=0x2178B10");
        }
    }

    [Token(Token = "0x4006418")]
    private const float LOOPED_BREATH_FADE_OUT_TIME = 1f;

    [Token(Token = "0x4006419")]
    private const float LOOPED_BREATH_VOLUME = 0.5f;

    [Token(Token = "0x400641A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private LoopedSpeechPlayer _loopedBreathPlayer;

    [Token(Token = "0x400641B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private AudioLibrary _introAnimSounds;

    [Token(Token = "0x400641C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private DependencyGraph<IEasyBundle>.Token _token;

    [Token(Token = "0x400641D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Player _player;

    [Token(Token = "0x6006BD5")]
    [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
    public void Init(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BD5 token=0x6006BD5 RVA=0x7246B0");
    }

    [Token(Token = "0x6006BD6")]
    [Address(RVA = "0x21779E0", Offset = "0x21763E0", VA = "0x1821779E0")]
    public void PlayPlayerBreathSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BD6 token=0x6006BD6 RVA=0x21779E0");
    }

    [Token(Token = "0x6006BD7")]
    [Address(RVA = "0x2177AE0", Offset = "0x21764E0", VA = "0x182177AE0")]
    public void StopPlayerBreathSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BD7 token=0x6006BD7 RVA=0x2177AE0");
    }

    [Token(Token = "0x6006BD8")]
    [Address(RVA = "0x2177B00", Offset = "0x2176500", VA = "0x182177B00")]
    public void PlayAnimationSound(IAnimatorEventParameter param)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BD8 token=0x6006BD8 RVA=0x2177B00");
    }

    [Token(Token = "0x6006BD9")]
    [Address(RVA = "0x2177DD0", Offset = "0x21767D0", VA = "0x182177DD0")]
    [AsyncStateMachine(typeof(_003CPreloadSounds_003Ed__10))]
    public Task PreloadSounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BD9 token=0x6006BD9 RVA=0x2177DD0");
    }

    [Token(Token = "0x6006BDA")]
    [Address(RVA = "0x2177F80", Offset = "0x2176980", VA = "0x182177F80")]
    public void ToggleGunsMixerGroupVolume(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BDA token=0x6006BDA RVA=0x2177F80");
    }

    [Token(Token = "0x6006BDB")]
    [Address(RVA = "0x2178140", Offset = "0x2176B40", VA = "0x182178140", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BDB token=0x6006BDB RVA=0x2178140");
    }

    [Token(Token = "0x6006BDC")]
    [Address(RVA = "0x2178380", Offset = "0x2176D80", VA = "0x182178380")]
    public StartMissionAudioController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BDC token=0x6006BDC RVA=0x2178380");
    }
}
