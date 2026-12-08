// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000807")]
public class BotProfileBackuploader
{
    [Serializable]
    [Token(Token = "0x2000808")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4002F14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4002F15")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<CountTypeBotWave, int> _003C_003E9__26_0;

        [Token(Token = "0x4002F16")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<CountTypeBotWave, int> _003C_003E9__26_1;

        [Token(Token = "0x4002F17")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<CountTypeBotWave, int> _003C_003E9__27_0;

        [Token(Token = "0x4002F18")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<CountTypeBotWave, int> _003C_003E9__29_0;

        [Token(Token = "0x4002F19")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<CountTypeBotWave, int> _003C_003E9__30_0;

        [Token(Token = "0x60038FF")]
        [Address(RVA = "0x1C90150", Offset = "0x1C8EB50", VA = "0x181C90150")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038FF token=0x60038FF RVA=0x1C90150");
        }

        [Token(Token = "0x6003900")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003900 token=0x6003900 RVA=0x6C2000");
        }

        [Token(Token = "0x6003901")]
        [Address(RVA = "0xAB4E10", Offset = "0xAB3810", VA = "0x180AB4E10")]
        internal int _003CCacheSimpleProfilesChecker_003Eb__26_0(CountTypeBotWave x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003901 token=0x6003901 RVA=0xAB4E10");
        }

        [Token(Token = "0x6003902")]
        [Address(RVA = "0xAB4E10", Offset = "0xAB3810", VA = "0x180AB4E10")]
        internal int _003CCacheSimpleProfilesChecker_003Eb__26_1(CountTypeBotWave x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003902 token=0x6003902 RVA=0xAB4E10");
        }

        [Token(Token = "0x6003903")]
        [Address(RVA = "0xAB4E10", Offset = "0xAB3810", VA = "0x180AB4E10")]
        internal int _003CAddProfileForBackup_003Eb__27_0(CountTypeBotWave x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003903 token=0x6003903 RVA=0xAB4E10");
        }

        [Token(Token = "0x6003904")]
        [Address(RVA = "0xAB4E10", Offset = "0xAB3810", VA = "0x180AB4E10")]
        internal int _003CDoLoad_003Eb__29_0(CountTypeBotWave x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003904 token=0x6003904 RVA=0xAB4E10");
        }

        [Token(Token = "0x6003905")]
        [Address(RVA = "0xAB4E10", Offset = "0xAB3810", VA = "0x180AB4E10")]
        internal int _003CLogsCache_003Eb__30_0(CountTypeBotWave x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003905 token=0x6003905 RVA=0xAB4E10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000809")]
    [CompilerGenerated]
    private struct _003CDoLoad_003Ed__29 : IAsyncStateMachine
    {
        [Token(Token = "0x4002F1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4002F1B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4002F1C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BotProfileBackuploader _003C_003E4__this;

        [Token(Token = "0x4002F1D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private float _003CstartTime_003E5__2;

        [Token(Token = "0x4002F1E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Profile[]> _003C_003Eu__1;

        [Token(Token = "0x6003906")]
        [Address(RVA = "0x1C901F0", Offset = "0x1C8EBF0", VA = "0x181C901F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003906 token=0x6003906 RVA=0x1C901F0");
        }

        [Token(Token = "0x6003907")]
        [Address(RVA = "0x1C91020", Offset = "0x1C8FA20", VA = "0x181C91020", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003907 token=0x6003907 RVA=0x1C91020");
        }
    }

    [Token(Token = "0x4002F01")]
    private const int OFFSET_SAFE = 3;

    [Token(Token = "0x4002F02")]
    private const int STANDART_BKACUP_COUNT = 8;

    [Token(Token = "0x4002F03")]
    private const int READY_TO_LOAD = 10;

    [Token(Token = "0x4002F04")]
    private const float CHECK_PERIOD = 2f;

    [Token(Token = "0x4002F05")]
    private const float SEND_PERIOD = 50f;

    [Token(Token = "0x4002F06")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private int _loadsProcess;

    [Token(Token = "0x4002F07")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    private int _totalBackups;

    [Token(Token = "0x4002F08")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private List<float> _periodsForBackups;

    [Token(Token = "0x4002F09")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private float _lastSendTime;

    [Token(Token = "0x4002F0A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    private float _checkPeriodTime;

    [Token(Token = "0x4002F0B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private ABotProfileCreator.ProfileLoader _profileLoader;

    [Token(Token = "0x4002F0C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private ABotProfileCreator _profileCreator;

    [Token(Token = "0x4002F0D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private Action<List<Profile>> _callback;

    [Token(Token = "0x4002F0E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private List<CountTypeBotWave> _cacheToLoad;

    [Token(Token = "0x4002F0F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private TimerManager.ITimer _timerToUpload;

    [Token(Token = "0x4002F10")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private TimerManager.ITimer _timerToCheckCache;

    [Token(Token = "0x4002F11")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private TwoDimensionalDictionary<WildSpawnType, BotDifficulty, int> _targetCount;

    [Token(Token = "0x4002F12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private float _nextCacheUpload;

    [Token(Token = "0x4002F13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    private bool _uploadCacheComplete;

    [Token(Token = "0x1700095F")]
    public int LoadsProcess
    {
        [Token(Token = "0x60038F5")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x060038F5 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._loadsProcess;
        }
    }

    [Token(Token = "0x17000960")]
    public int TotalBackups
    {
        [Token(Token = "0x60038F6")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        get
        {
            // Reimplemented token=0x060038F6 nativeRVA=0x871A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._totalBackups;
        }
    }

    [Token(Token = "0x17000961")]
    public List<float> PeriodsForBackups
    {
        [Token(Token = "0x60038F7")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060038F7 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._periodsForBackups;
        }
    }

    [Token(Token = "0x60038F8")]
    [Address(RVA = "0x1C8D6C0", Offset = "0x1C8C0C0", VA = "0x181C8D6C0")]
    public BotProfileBackuploader(
        ABotProfileCreator profileCreator,
        ABotProfileCreator.ProfileLoader profileLoader,
        Action<List<Profile>> callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038F8 token=0x60038F8 RVA=0x1C8D6C0");
    }

    [Token(Token = "0x60038F9")]
    [Address(RVA = "0x1C8DDF0", Offset = "0x1C8C7F0", VA = "0x181C8DDF0")]
    private void CacheSimpleProfilesChecker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038F9 token=0x60038F9 RVA=0x1C8DDF0");
    }

    [Token(Token = "0x60038FA")]
    [Address(RVA = "0x1C8EF70", Offset = "0x1C8D970", VA = "0x181C8EF70")]
    public void AddProfileForBackup(BotCreationData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038FA token=0x60038FA RVA=0x1C8EF70");
    }

    [Token(Token = "0x60038FB")]
    [Address(RVA = "0x1C8F420", Offset = "0x1C8DE20", VA = "0x181C8F420")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038FB token=0x60038FB RVA=0x1C8F420");
    }

    [Token(Token = "0x60038FC")]
    [Address(RVA = "0x1C8F670", Offset = "0x1C8E070", VA = "0x181C8F670")]
    [AsyncStateMachine(typeof(_003CDoLoad_003Ed__29))]
    private Task DoLoad()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038FC token=0x60038FC RVA=0x1C8F670");
    }

    [Token(Token = "0x60038FD")]
    [Address(RVA = "0x1C8F820", Offset = "0x1C8E220", VA = "0x181C8F820")]
    private void LogsCache(bool isError)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038FD token=0x60038FD RVA=0x1C8F820");
    }

    [Token(Token = "0x60038FE")]
    [Address(RVA = "0x1C8FEF0", Offset = "0x1C8E8F0", VA = "0x181C8FEF0")]
    public void AddToTargetBackup(BotDifficulty difficulty, WildSpawnType role, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060038FE token=0x60038FE RVA=0x1C8FEF0");
    }
}
