// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.DependencyManager;
using Diz.Resources;
using EFT;
using EFT.GlobalEvents.ArtilleryShellingEcents;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.ArtilleryShelling.Client.Audio;

[Token(Token = "0x200162F")]
public class ArtilleryShellingSoundControllerClient : IDisposable
{
    [Token(Token = "0x2001630")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x400853E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ArtilleryShellingSoundControllerClient _003C_003E4__this;

        [Token(Token = "0x400853F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int projectileID;

        [Token(Token = "0x4008540")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BetterSource source;

        [Token(Token = "0x6008E9E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E9E token=0x6008E9E RVA=0x6C2000");
        }

        [Token(Token = "0x6008E9F")]
        [Address(RVA = "0x2486540", Offset = "0x2484F40", VA = "0x182486540")]
        internal void _003CShellExplosionHandler_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E9F token=0x6008E9F RVA=0x2486540");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001631")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x4008541")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4008542")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4008543")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ArtilleryShellingSoundControllerClient _003C_003E4__this;

        [Token(Token = "0x4008544")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<ArtilleryShellingSoundsSO> _003C_003Eu__1;

        [Token(Token = "0x6008EA0")]
        [Address(RVA = "0x2486570", Offset = "0x2484F70", VA = "0x182486570", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EA0 token=0x6008EA0 RVA=0x2486570");
        }

        [Token(Token = "0x6008EA1")]
        [Address(RVA = "0x2486A80", Offset = "0x2485480", VA = "0x182486A80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EA1 token=0x6008EA1 RVA=0x2486A80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001632")]
    [CompilerGenerated]
    private struct _003CLoadSoundsSo_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x4008545")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4008546")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<ArtilleryShellingSoundsSO> _003C_003Et__builder;

        [Token(Token = "0x4008547")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ArtilleryShellingSoundControllerClient _003C_003E4__this;

        [Token(Token = "0x4008548")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6008EA2")]
        [Address(RVA = "0x2486AE0", Offset = "0x24854E0", VA = "0x182486AE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EA2 token=0x6008EA2 RVA=0x2486AE0");
        }

        [Token(Token = "0x6008EA3")]
        [Address(RVA = "0x2486F60", Offset = "0x2485960", VA = "0x182486F60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EA3 token=0x6008EA3 RVA=0x2486F60");
        }
    }

    [Token(Token = "0x2001633")]
    [CompilerGenerated]
    private sealed class _003CPlayMortarSoundWithDelayCoroutine_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4008549")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400854A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400854B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float delay;

        [Token(Token = "0x400854C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ArtilleryShellingSoundControllerClient _003C_003E4__this;

        [Token(Token = "0x400854D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Vector3 startPosition;

        [Token(Token = "0x170014CA")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6008EA7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EA7 token=0x6008EA7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170014CB")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008EA9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EA9 token=0x6008EA9 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6008EA4")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CPlayMortarSoundWithDelayCoroutine_003Ed__16(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EA4 token=0x6008EA4 RVA=0x6C2010");
        }

        [Token(Token = "0x6008EA5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EA5 token=0x6008EA5 RVA=0x6C2000");
        }

        [Token(Token = "0x6008EA6")]
        [Address(RVA = "0x2486FD0", Offset = "0x24859D0", VA = "0x182486FD0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EA6 token=0x6008EA6 RVA=0x2486FD0");
        }

        [Token(Token = "0x6008EA8")]
        [Address(RVA = "0x2487380", Offset = "0x2485D80", VA = "0x182487380", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EA8 token=0x6008EA8 RVA=0x2487380");
        }
    }

    [Token(Token = "0x2001634")]
    [CompilerGenerated]
    private sealed class _003CWhistleCoroutine_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400854E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400854F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4008550")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ArtilleryShellingSoundControllerClient _003C_003E4__this;

        [Token(Token = "0x4008551")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Vector3 startPos;

        [Token(Token = "0x4008552")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public Vector3 endPos;

        [Token(Token = "0x4008553")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public float speed;

        [Token(Token = "0x4008554")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public IAudioClipContainer clipContainer;

        [Token(Token = "0x4008555")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public int projectileID;

        [Token(Token = "0x4008556")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public BetterSource source;

        [Token(Token = "0x4008557")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private float _003Cvolume_003E5__2;

        [Token(Token = "0x4008558")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
        private float _003CrndPitch_003E5__3;

        [Token(Token = "0x4008559")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private float _003CtotalTime_003E5__4;

        [Token(Token = "0x400855A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private AudioClip _003Cclip_003E5__5;

        [Token(Token = "0x400855B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private float _003CtimeToPlay_003E5__6;

        [Token(Token = "0x400855C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
        private float _003CelapsedTime_003E5__7;

        [Token(Token = "0x170014CC")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6008EAD")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EAD token=0x6008EAD RVA=0x765DD0"); }
        }

        [Token(Token = "0x170014CD")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008EAF")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EAF token=0x6008EAF RVA=0x765DD0"); }
        }

        [Token(Token = "0x6008EAA")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CWhistleCoroutine_003Ed__19(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EAA token=0x6008EAA RVA=0x6C2010");
        }

        [Token(Token = "0x6008EAB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EAB token=0x6008EAB RVA=0x6C2000");
        }

        [Token(Token = "0x6008EAC")]
        [Address(RVA = "0x24873C0", Offset = "0x2485DC0", VA = "0x1824873C0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EAC token=0x6008EAC RVA=0x24873C0");
        }

        [Token(Token = "0x6008EAE")]
        [Address(RVA = "0x24878D0", Offset = "0x24862D0", VA = "0x1824878D0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008EAE token=0x6008EAE RVA=0x24878D0");
        }
    }

    [Token(Token = "0x4008534")]
    private const float LOOP_SOURCE_FADE_DURATION_SEC = 0.3f;

    [Token(Token = "0x4008535")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly StaticManager _staticManager;

    [Token(Token = "0x4008536")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly IEasyAssets _easyAssets;

    [Token(Token = "0x4008537")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly IReadOnlyDictionary<int, ArtilleryProjectileClient> _activeClientProjectiles;

    [Token(Token = "0x4008538")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly Dictionary<int, BetterSource> _shellLoopSources;

    [Token(Token = "0x4008539")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly Dictionary<int, Coroutine> _whistlesCoroutines;

    [Token(Token = "0x400853A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private DependencyGraph<IEasyBundle>.Token _token;

    [Token(Token = "0x400853B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private ArtilleryShellingSoundsSO _artilleryShellingSounds;

    [Token(Token = "0x400853C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private bool _disposed;

    [Token(Token = "0x400853D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private Action _unsubscribeOnDispose;

    [Token(Token = "0x6008E8C")]
    [Address(RVA = "0x24840F0", Offset = "0x2482AF0", VA = "0x1824840F0")]
    public ArtilleryShellingSoundControllerClient(IReadOnlyDictionary<int, ArtilleryProjectileClient> activeClientProjectiles)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E8C token=0x6008E8C RVA=0x24840F0");
    }

    [Token(Token = "0x6008E8D")]
    [Address(RVA = "0x24843C0", Offset = "0x2482DC0", VA = "0x1824843C0")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__11))]
    public Task Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E8D token=0x6008E8D RVA=0x24843C0");
    }

    [Token(Token = "0x6008E8E")]
    [Address(RVA = "0x2484570", Offset = "0x2482F70", VA = "0x182484570")]
    [AsyncStateMachine(typeof(_003CLoadSoundsSo_003Ed__12))]
    private Task<ArtilleryShellingSoundsSO> LoadSoundsSo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E8E token=0x6008E8E RVA=0x2484570");
    }

    [Token(Token = "0x6008E8F")]
    [Address(RVA = "0x24846F0", Offset = "0x24830F0", VA = "0x1824846F0")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E8F token=0x6008E8F RVA=0x24846F0");
    }

    [Token(Token = "0x6008E90")]
    [Address(RVA = "0x2484A60", Offset = "0x2483460", VA = "0x182484A60")]
    private void ShellCreatedHandler(ShellProjectileCreateEvent createEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E90 token=0x6008E90 RVA=0x2484A60");
    }

    [Token(Token = "0x6008E91")]
    [Address(RVA = "0x2484C50", Offset = "0x2483650", VA = "0x182484C50")]
    private void PlayMortarSoundWithDelay(Vector3 startPosition, float distanceToListener)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E91 token=0x6008E91 RVA=0x2484C50");
    }

    [Token(Token = "0x6008E92")]
    [Address(RVA = "0x2484D40", Offset = "0x2483740", VA = "0x182484D40")]
    [IteratorStateMachine(typeof(_003CPlayMortarSoundWithDelayCoroutine_003Ed__16))]
    private IEnumerator PlayMortarSoundWithDelayCoroutine(float delay, Vector3 startPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E92 token=0x6008E92 RVA=0x2484D40");
    }

    [Token(Token = "0x6008E93")]
    [Address(RVA = "0x2484E00", Offset = "0x2483800", VA = "0x182484E00")]
    private void PlayMortarShotSound(Vector3 startPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E93 token=0x6008E93 RVA=0x2484E00");
    }

    [Token(Token = "0x6008E94")]
    [Address(RVA = "0x24850B0", Offset = "0x2483AB0", VA = "0x1824850B0")]
    private void PlayWhistleSound(BetterSource source, AudioClip clip, float rolloff, float volume, float pitch, Transform parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E94 token=0x6008E94 RVA=0x24850B0");
    }

    [Token(Token = "0x6008E95")]
    [Address(RVA = "0x24853B0", Offset = "0x2483DB0", VA = "0x1824853B0")]
    [IteratorStateMachine(typeof(_003CWhistleCoroutine_003Ed__19))]
    private IEnumerator WhistleCoroutine(
        BetterSource source,
        int projectileID,
        IAudioClipContainer clipContainer,
        Vector3 startPos,
        Vector3 endPos,
        float speed
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E95 token=0x6008E95 RVA=0x24853B0");
    }

    [Token(Token = "0x6008E96")]
    [Address(RVA = "0x2485550", Offset = "0x2483F50", VA = "0x182485550")]
    private void ShellExplosionHandler(ShellProjectileExplosionEvent explosionEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E96 token=0x6008E96 RVA=0x2485550");
    }

    [Token(Token = "0x6008E97")]
    [Address(RVA = "0x2485720", Offset = "0x2484120", VA = "0x182485720")]
    private void ShellingProjectileInitFlyHandler(InitShellingProjectileFlyEvent flyEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E97 token=0x6008E97 RVA=0x2485720");
    }

    [Token(Token = "0x6008E98")]
    [Address(RVA = "0x2485A00", Offset = "0x2484400", VA = "0x182485A00")]
    private void ClearLoopSource(int id, BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E98 token=0x6008E98 RVA=0x2485A00");
    }

    [Token(Token = "0x6008E99")]
    [Address(RVA = "0x2485A80", Offset = "0x2484480", VA = "0x182485A80")]
    private void ReleaseSource(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E99 token=0x6008E99 RVA=0x2485A80");
    }

    [Token(Token = "0x6008E9A")]
    [Address(RVA = "0x2485BE0", Offset = "0x24845E0", VA = "0x182485BE0")]
    private void StopWhistleCoroutine(int projectileID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E9A token=0x6008E9A RVA=0x2485BE0");
    }

    [Token(Token = "0x6008E9B")]
    [Address(RVA = "0x2485FB0", Offset = "0x24849B0", VA = "0x182485FB0")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E9B token=0x6008E9B RVA=0x2485FB0");
    }

    [Token(Token = "0x6008E9C")]
    [Address(RVA = "0x2486030", Offset = "0x2484A30", VA = "0x182486030", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E9C token=0x6008E9C RVA=0x2486030");
    }

    [Token(Token = "0x6008E9D")]
    [Address(RVA = "0x2486480", Offset = "0x2484E80", VA = "0x182486480", Slot = "1")]
    ~ArtilleryShellingSoundControllerClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E9D token=0x6008E9D RVA=0x2486480");
    }
}
