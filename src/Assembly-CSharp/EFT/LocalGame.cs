// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Bots;
using EFT.Game.Spawning;
using EFT.InputSystem;
using EFT.UI;
using EFT.UI.Insurance;
using EFT.UI.Matchmaker;
using EFT.Utilities;
using EFT.Weather;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2002047")]
internal sealed class LocalGame : BaseLocalGame<EftGamePlayerOwner>, IBotGame
{
    [Token(Token = "0x2002048")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400BB78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<string, int> _003C0_003E__Parse;
    }

    [Serializable]
    [Token(Token = "0x2002049")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400BB79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400BB7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<WildSpawnWave, WildSpawnWave> _003C_003E9__0_0;

        [Token(Token = "0x400BB7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<int, int> _003C_003E9__20_0;

        [Token(Token = "0x400BB7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<int, int> _003C_003E9__20_1;

        [Token(Token = "0x400BB7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<int, int> _003C_003E9__20_2;

        [Token(Token = "0x400BB7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<int, int> _003C_003E9__20_3;

        [Token(Token = "0x400BB7F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<float> _003C_003E9__21_0;

        [Token(Token = "0x400BB80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<float> _003C_003E9__21_1;

        [Token(Token = "0x600D06D")]
        [Address(RVA = "0xB10DA0", Offset = "0xB0F7A0", VA = "0x180B10DA0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D06D token=0x600D06D RVA=0xB10DA0");
        }

        [Token(Token = "0x600D06E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D06E token=0x600D06E RVA=0x6C2000");
        }

        [Token(Token = "0x600D06F")]
        [Address(RVA = "0xB10E40", Offset = "0xB0F840", VA = "0x180B10E40")]
        internal WildSpawnWave _003CCreate_003Eb__0_0(WildSpawnWave w)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D06F token=0x600D06F RVA=0xB10E40");
        }

        [Token(Token = "0x600D070")]
        [Address(RVA = "0x947D40", Offset = "0x946740", VA = "0x180947D40")]
        internal int _003CModifyBossWaveSettings_003Eb__20_0(int x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D070 token=0x600D070 RVA=0x947D40");
        }

        [Token(Token = "0x600D071")]
        [Address(RVA = "0x947D40", Offset = "0x946740", VA = "0x180947D40")]
        internal int _003CModifyBossWaveSettings_003Eb__20_1(int x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D071 token=0x600D071 RVA=0x947D40");
        }

        [Token(Token = "0x600D072")]
        [Address(RVA = "0x947D40", Offset = "0x946740", VA = "0x180947D40")]
        internal int _003CModifyBossWaveSettings_003Eb__20_2(int x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D072 token=0x600D072 RVA=0x947D40");
        }

        [Token(Token = "0x600D073")]
        [Address(RVA = "0x947D40", Offset = "0x946740", VA = "0x180947D40")]
        internal int _003CModifyBossWaveSettings_003Eb__20_3(int x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D073 token=0x600D073 RVA=0x947D40");
        }

        [Token(Token = "0x600D074")]
        [Address(RVA = "0x6C37D0", Offset = "0x6C21D0", VA = "0x1806C37D0")]
        internal float _003CCreateBotByProfile_003Eb__21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D074 token=0x600D074 RVA=0x6C37D0");
        }

        [Token(Token = "0x600D075")]
        [Address(RVA = "0x6C37D0", Offset = "0x6C21D0", VA = "0x1806C37D0")]
        internal float _003CCreateBotByProfile_003Eb__21_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D075 token=0x600D075 RVA=0x6C37D0");
        }
    }

    [Token(Token = "0x200204A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass0_0
    {
        [Token(Token = "0x400BB81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public LocalGame game;

        [Token(Token = "0x600D076")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass0_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D076 token=0x600D076 RVA=0x6C2000");
        }

        [Token(Token = "0x600D077")]
        [Address(RVA = "0xB10E60", Offset = "0xB0F860", VA = "0x180B10E60")]
        internal Task _003CCreate_003Eb__1(SpawnWave wave)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D077 token=0x600D077 RVA=0xB10E60");
        }

        [Token(Token = "0x600D078")]
        [Address(RVA = "0xB10E90", Offset = "0xB0F890", VA = "0x180B10E90")]
        internal void _003CCreate_003Eb__2(BossLocationSpawn bossWave)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D078 token=0x600D078 RVA=0xB10E90");
        }
    }

    [Token(Token = "0x200204B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x400BB82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Task musicTask;

        [Token(Token = "0x400BB83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Task task;

        [Token(Token = "0x600D079")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D079 token=0x600D079 RVA=0x6C2000");
        }

        [Token(Token = "0x600D07A")]
        [Address(RVA = "0xB10EC0", Offset = "0xB0F8C0", VA = "0x180B10EC0")]
        internal bool _003CSessionRun_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D07A token=0x600D07A RVA=0xB10EC0");
        }

        [Token(Token = "0x600D07B")]
        [Address(RVA = "0xB10F30", Offset = "0xB0F930", VA = "0x180B10F30")]
        internal bool _003CSessionRun_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D07B token=0x600D07B RVA=0xB10F30");
        }
    }

    [Token(Token = "0x200204C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_1
    {
        [Token(Token = "0x400BB84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Task<WeatherResponse> weather;

        [Token(Token = "0x600D07C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D07C token=0x600D07C RVA=0x6C2000");
        }

        [Token(Token = "0x600D07D")]
        [Address(RVA = "0xB10EC0", Offset = "0xB0F8C0", VA = "0x180B10EC0")]
        internal bool _003CSessionRun_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D07D token=0x600D07D RVA=0xB10EC0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200204D")]
    [CompilerGenerated]
    private struct _003CCreateBotByProfile_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x400BB85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BB86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<LocalPlayer> _003C_003Et__builder;

        [Token(Token = "0x400BB87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LocalGame _003C_003E4__this;

        [Token(Token = "0x400BB88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Profile profile;

        [Token(Token = "0x400BB89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Vector3 position;

        [Token(Token = "0x400BB8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<LocalPlayer> _003C_003Eu__1;

        [Token(Token = "0x600D07E")]
        [Address(RVA = "0xB10FA0", Offset = "0xB0F9A0", VA = "0x180B10FA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D07E token=0x600D07E RVA=0xB10FA0");
        }

        [Token(Token = "0x600D07F")]
        [Address(RVA = "0xB11B80", Offset = "0xB10580", VA = "0x180B11B80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D07F token=0x600D07F RVA=0xB11B80");
        }
    }

    [Token(Token = "0x200204E")]
    [CompilerGenerated]
    private sealed class _003CInitSessionUI_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400BB8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400BB8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400BB8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LocalGame _003C_003E4__this;

        [Token(Token = "0x17001E28")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600D083")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D083 token=0x600D083 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001E29")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600D085")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D085 token=0x600D085 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600D080")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CInitSessionUI_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D080 token=0x600D080 RVA=0x6C2010");
        }

        [Token(Token = "0x600D081")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D081 token=0x600D081 RVA=0x6C2000");
        }

        [Token(Token = "0x600D082")]
        [Address(RVA = "0xB11BF0", Offset = "0xB105F0", VA = "0x180B11BF0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D082 token=0x600D082 RVA=0xB11BF0");
        }

        [Token(Token = "0x600D084")]
        [Address(RVA = "0xB12020", Offset = "0xB10A20", VA = "0x180B12020", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D084 token=0x600D084 RVA=0xB12020");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200204F")]
    [CompilerGenerated]
    private struct _003CLocalBotsControllerInitialization_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x400BB8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BB8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BB90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LocalGame _003C_003E4__this;

        [Token(Token = "0x400BB91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BotControllerSettings controllerSettings;

        [Token(Token = "0x400BB92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public ISpawnSystem spawnSystem;

        [Token(Token = "0x400BB93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private BotProfileClient _003CprofileCreator_003E5__2;

        [Token(Token = "0x400BB94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D086")]
        [Address(RVA = "0xB12060", Offset = "0xB10A60", VA = "0x180B12060", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D086 token=0x600D086 RVA=0xB12060");
        }

        [Token(Token = "0x600D087")]
        [Address(RVA = "0xB12C90", Offset = "0xB11690", VA = "0x180B12C90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D087 token=0x600D087 RVA=0xB12C90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002050")]
    [CompilerGenerated]
    private struct _003CLocalBotsSpawnInitialization_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x400BB95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BB96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BB97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LocalGame _003C_003E4__this;

        [Token(Token = "0x400BB98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D088")]
        [Address(RVA = "0xB12CF0", Offset = "0xB116F0", VA = "0x180B12CF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D088 token=0x600D088 RVA=0xB12CF0");
        }

        [Token(Token = "0x600D089")]
        [Address(RVA = "0xB13370", Offset = "0xB11D70", VA = "0x180B13370", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D089 token=0x600D089 RVA=0xB13370");
        }
    }

    [Token(Token = "0x2002051")]
    [CompilerGenerated]
    private sealed class _003CSessionRun_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400BB99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400BB9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400BB9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LocalGame _003C_003E4__this;

        [Token(Token = "0x400BB9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private _003C_003Ec__DisplayClass14_1 _003C_003E8__1;

        [Token(Token = "0x400BB9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass14_0 _003C_003E8__2;

        [Token(Token = "0x400BB9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Action runCallback;

        [Token(Token = "0x17001E2A")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600D08D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D08D token=0x600D08D RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001E2B")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600D08F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D08F token=0x600D08F RVA=0x765DD0"); }
        }

        [Token(Token = "0x600D08A")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSessionRun_003Ed__14(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D08A token=0x600D08A RVA=0x6C2010");
        }

        [Token(Token = "0x600D08B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D08B token=0x600D08B RVA=0x6C2000");
        }

        [Token(Token = "0x600D08C")]
        [Address(RVA = "0xB133D0", Offset = "0xB11DD0", VA = "0x180B133D0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D08C token=0x600D08C RVA=0xB133D0");
        }

        [Token(Token = "0x600D08E")]
        [Address(RVA = "0xB141B0", Offset = "0xB12BB0", VA = "0x180B141B0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D08E token=0x600D08E RVA=0xB141B0");
        }
    }

    [Token(Token = "0x2002052")]
    [CompilerGenerated]
    private sealed class _003CShowCountdown_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400BB9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400BBA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400BBA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LocalGame _003C_003E4__this;

        [Token(Token = "0x17001E2C")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600D093")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D093 token=0x600D093 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001E2D")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600D095")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D095 token=0x600D095 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600D090")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CShowCountdown_003Ed__16(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D090 token=0x600D090 RVA=0x6C2010");
        }

        [Token(Token = "0x600D091")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D091 token=0x600D091 RVA=0x6C2000");
        }

        [Token(Token = "0x600D092")]
        [Address(RVA = "0xB141F0", Offset = "0xB12BF0", VA = "0x180B141F0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D092 token=0x600D092 RVA=0xB141F0");
        }

        [Token(Token = "0x600D094")]
        [Address(RVA = "0xB147E0", Offset = "0xB131E0", VA = "0x180B147E0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D094 token=0x600D094 RVA=0xB147E0");
        }
    }

    [Token(Token = "0x2002053")]
    [CompilerGenerated]
    private sealed class _003CShowIntroVideo_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400BBA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400BBA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400BBA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LocalGame _003C_003E4__this;

        [Token(Token = "0x400BBA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private MatchmakerIntroVideoScreen.MatchmakerIntroVideoScreenController _003CintroVideoScreenController_003E5__2;

        [Token(Token = "0x17001E2E")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600D099")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D099 token=0x600D099 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001E2F")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600D09B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D09B token=0x600D09B RVA=0x765DD0"); }
        }

        [Token(Token = "0x600D096")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CShowIntroVideo_003Ed__17(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D096 token=0x600D096 RVA=0x6C2010");
        }

        [Token(Token = "0x600D097")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D097 token=0x600D097 RVA=0x6C2000");
        }

        [Token(Token = "0x600D098")]
        [Address(RVA = "0xB14820", Offset = "0xB13220", VA = "0x180B14820", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D098 token=0x600D098 RVA=0xB14820");
        }

        [Token(Token = "0x600D09A")]
        [Address(RVA = "0xB14D50", Offset = "0xB13750", VA = "0x180B14D50", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D09A token=0x600D09A RVA=0xB14D50");
        }
    }

    [Token(Token = "0x400BB74")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private BossSpawnScenario _bossSpawnScenario;

    [Token(Token = "0x400BB75")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private WavesSpawnScenario _wavesSpawnScenario;

    [Token(Token = "0x400BB76")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private NonWavesSpawnScenario _nonWavesSpawnScenario;

    [Token(Token = "0x400BB77")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private readonly Dictionary<string, Player> _bots;

    [Token(Token = "0x17001E25")]
    private BotsController IBotGame_002EBotsController
    {
        [Token(Token = "0x600D05A")]
        [Address(RVA = "0x723290", Offset = "0x721C90", VA = "0x180723290", Slot = "45")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D05A token=0x600D05A RVA=0x723290"); }
    }

    [Token(Token = "0x17001E26")]
    public IWeatherCurve WeatherCurve
    {
        [Token(Token = "0x600D05B")]
        [Address(RVA = "0xB0F470", Offset = "0xB0DE70", VA = "0x180B0F470", Slot = "46")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D05B token=0x600D05B RVA=0xB0F470"); }
    }

    [Token(Token = "0x17001E27")]
    public BossSpawnScenario BossSpawnScenario
    {
        [Token(Token = "0x600D05C")]
        [Address(RVA = "0x809620", Offset = "0x808020", VA = "0x180809620", Slot = "47")]
        get
        {
            // Reimplemented token=0x0600D05C nativeRVA=0x809620.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._bossSpawnScenario;
        }
    }

    [Token(Token = "0x600D059")]
    [Address(RVA = "0xB0EBF0", Offset = "0xB0D5F0", VA = "0x180B0EBF0")]
    internal static LocalGame Create(
        IInputTree inputTree,
        Profile profile,
        GameWorld gameWorld,
        GameDateTime backendDateTime,
        InsuranceCompany insurance,
        GameUI gameUI,
        LocationSettings.Location location,
        TimeAndWeatherSettings timeAndWeather,
        WavesSettings wavesSettings,
        EDateTime dateTime,
        Callback<ExitStatus, TimeSpan, ClientMetrics> callback,
        float fixedDeltaTime,
        EUpdateQueue updateQueue,
        IEftSession backEndSession,
        TimeSpan sessionTime,
        ClientMetricsEvents metricsEvents,
        ClientMetricsCollector metricsCollector,
        LocalRaidSettings raidSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D059 token=0x600D059 RVA=0xB0EBF0");
    }

    [Token(Token = "0x600D05D")]
    [Address(RVA = "0xB0F4E0", Offset = "0xB0DEE0", VA = "0x180B0F4E0", Slot = "12")]
    protected override void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D05D token=0x600D05D RVA=0xB0F4E0");
    }

    [Token(Token = "0x600D05E")]
    [Address(RVA = "0xB0F500", Offset = "0xB0DF00", VA = "0x180B0F500", Slot = "29")]
    [AsyncStateMachine(typeof(_003CLocalBotsSpawnInitialization_003Ed__12))]
    protected override Task LocalBotsSpawnInitialization()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D05E token=0x600D05E RVA=0xB0F500");
    }

    [Token(Token = "0x600D05F")]
    [Address(RVA = "0xB0F6B0", Offset = "0xB0E0B0", VA = "0x180B0F6B0", Slot = "30")]
    [AsyncStateMachine(typeof(_003CLocalBotsControllerInitialization_003Ed__13))]
    protected override Task LocalBotsControllerInitialization(BotControllerSettings controllerSettings, ISpawnSystem spawnSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D05F token=0x600D05F RVA=0xB0F6B0");
    }

    [Token(Token = "0x600D060")]
    [Address(RVA = "0xB0F950", Offset = "0xB0E350", VA = "0x180B0F950", Slot = "34")]
    [IteratorStateMachine(typeof(_003CSessionRun_003Ed__14))]
    protected override IEnumerator SessionRun(Action runCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D060 token=0x600D060 RVA=0xB0F950");
    }

    [Token(Token = "0x600D061")]
    [Address(RVA = "0xB0FA50", Offset = "0xB0E450", VA = "0x180B0FA50", Slot = "31")]
    [IteratorStateMachine(typeof(_003CInitSessionUI_003Ed__15))]
    protected override IEnumerator InitSessionUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D061 token=0x600D061 RVA=0xB0FA50");
    }

    [Token(Token = "0x600D062")]
    [Address(RVA = "0xB0FAF0", Offset = "0xB0E4F0", VA = "0x180B0FAF0")]
    [IteratorStateMachine(typeof(_003CShowCountdown_003Ed__16))]
    private IEnumerator ShowCountdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D062 token=0x600D062 RVA=0xB0FAF0");
    }

    [Token(Token = "0x600D063")]
    [Address(RVA = "0xB0FB90", Offset = "0xB0E590", VA = "0x180B0FB90")]
    [IteratorStateMachine(typeof(_003CShowIntroVideo_003Ed__17))]
    private IEnumerator ShowIntroVideo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D063 token=0x600D063 RVA=0xB0FB90");
    }

    [Token(Token = "0x600D064")]
    [Address(RVA = "0xB0FC30", Offset = "0xB0E630", VA = "0x180B0FC30", Slot = "38")]
    protected override void Spawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D064 token=0x600D064 RVA=0xB0FC30");
    }

    [Token(Token = "0x600D065")]
    [Address(RVA = "0xB0FD70", Offset = "0xB0E770", VA = "0x180B0FD70")]
    private static WildSpawnWave[] ModifySettings(WavesSettings wavesSettings, WildSpawnWave[] waves)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D065 token=0x600D065 RVA=0xB0FD70");
    }

    [Token(Token = "0x600D066")]
    [Address(RVA = "0xB0FE90", Offset = "0xB0E890", VA = "0x180B0FE90")]
    private static BossLocationSpawn[] ModifyBossWaveSettings(
        ELocalMode localRaidMode,
        WavesSettings wavesSettings,
        BossLocationSpawn[] bossLocationSpawn
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D066 token=0x600D066 RVA=0xB0FE90");
    }

    [Token(Token = "0x600D067")]
    [Address(RVA = "0xB10790", Offset = "0xB0F190", VA = "0x180B10790")]
    [AsyncStateMachine(typeof(_003CCreateBotByProfile_003Ed__21))]
    [CanBeNull]
    private Task<LocalPlayer> CreateBotByProfile(GameWorld gw, Profile profile, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D067 token=0x600D067 RVA=0xB10790");
    }

    [Token(Token = "0x600D068")]
    [Address(RVA = "0xB109A0", Offset = "0xB0F3A0", VA = "0x180B109A0", Slot = "27")]
    protected override void CreateSpawnLogger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D068 token=0x600D068 RVA=0xB109A0");
    }

    [Token(Token = "0x600D069")]
    [Address(RVA = "0xB10A70", Offset = "0xB0F470", VA = "0x180B10A70", Slot = "40")]
    public override void Stop(string profileId, ExitStatus exitStatus, string exitName, float delay = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D069 token=0x600D069 RVA=0xB10A70");
    }

    [Token(Token = "0x600D06A")]
    [Address(RVA = "0xB10B20", Offset = "0xB0F520", VA = "0x180B10B20", Slot = "42")]
    public override void CleanUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D06A token=0x600D06A RVA=0xB10B20");
    }

    [Token(Token = "0x600D06B")]
    [Address(RVA = "0xB10BA0", Offset = "0xB0F5A0", VA = "0x180B10BA0")]
    public LocalGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D06B token=0x600D06B RVA=0xB10BA0");
    }

    [Token(Token = "0x600D06C")]
    [Address(RVA = "0xB10C80", Offset = "0xB0F680", VA = "0x180B10C80")]
    [CompilerGenerated]
    [DebuggerHidden]
    private IEnumerator _003C_003En__0(Action runCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D06C token=0x600D06C RVA=0xB10C80");
    }
}
