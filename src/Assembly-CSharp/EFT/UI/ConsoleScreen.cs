// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using EFT.Console.Core;
using EFT.InputSystem;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200368F")]
public sealed class ConsoleScreen : UIInputNode
{
    [Serializable]
    [Token(Token = "0x2003690")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401178A")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401178B")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string, string, string> _003C_003E9__71_0;

        [Token(Token = "0x6014E75")]
        [Address(RVA = "0x1434520", Offset = "0x1432F20", VA = "0x181434520")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E75 token=0x6014E75 RVA=0x1434520");
        }

        [Token(Token = "0x6014E76")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E76 token=0x6014E76 RVA=0x6C2000");
        }

        [Token(Token = "0x6014E77")]
        [Address(RVA = "0x14345C0", Offset = "0x1432FC0", VA = "0x1814345C0")]
        internal string _003CPrintUnityLog_003Eb__71_0(string current, string item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E77 token=0x6014E77 RVA=0x14345C0");
        }
    }

    [Token(Token = "0x4011769")]
    public const string CONSOLE_START_COMMANDS_SAVE_KEY = "ConsoleStartCommands";

    [Token(Token = "0x401176A")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Slider _consoleSlider;

    [Token(Token = "0x401176B")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TMP_InputField _enterCommandField;

    [Token(Token = "0x401176C")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TextMeshProUGUI _timePanel;

    [Token(Token = "0x401176D")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TMP_InputFieldNoScroll _logsPanel;

    [Token(Token = "0x401176E")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private ConsoleAutoCompletePanel _consoleAutoCompletePanel;

    [Token(Token = "0x401176F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly StringBuilder _sharedStringBuilder;

    [Token(Token = "0x4011770")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private bool IsConsoleVisible__BackingField;

    [Token(Token = "0x4011771")]
    [FieldOffset(Offset = "0x8")]
    public static readonly ConsoleProcessor Processor;

    [Token(Token = "0x4011772")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private static bool WarningVisibility__BackingField;

    [Token(Token = "0x4011773")]
    [FieldOffset(Offset = "0x11")]
    [CompilerGenerated]
    private static bool ErrorsVisibility__BackingField;

    [Token(Token = "0x4011774")]
    [FieldOffset(Offset = "0x12")]
    [CompilerGenerated]
    private static bool LogsVisibility__BackingField;

    [Token(Token = "0x4011775")]
    [FieldOffset(Offset = "0x13")]
    [CompilerGenerated]
    private static bool IAmDevShowMeLogs__BackingField;

    [Token(Token = "0x4011776")]
    [FieldOffset(Offset = "0xB0")]
    private readonly string[] _logTextArray;

    [Token(Token = "0x4011777")]
    [FieldOffset(Offset = "0xB8")]
    private readonly string[] _timeTextArray;

    [Token(Token = "0x4011778")]
    [FieldOffset(Offset = "0xC0")]
    private int _logCount;

    [Token(Token = "0x4011779")]
    [FieldOffset(Offset = "0xC4")]
    private int _logHead;

    [Token(Token = "0x401177A")]
    [FieldOffset(Offset = "0xC8")]
    private int _pendingRefreshCount;

    [Token(Token = "0x401177B")]
    [FieldOffset(Offset = "0xD0")]
    private DateTime _lastRefreshTime;

    [Token(Token = "0x401177C")]
    [FieldOffset(Offset = "0xD8")]
    private Dictionary<string, string> _logMarkers;

    [Token(Token = "0x401177D")]
    [FieldOffset(Offset = "0xE0")]
    private int _linesSkipped;

    [Token(Token = "0x401177E")]
    [FieldOffset(Offset = "0xE8")]
    private string _lastAutoCompleteText;

    [Token(Token = "0x401177F")]
    [FieldOffset(Offset = "0xF0")]
    private bool _isAutoCompleteEnabledNow;

    [Token(Token = "0x4011780")]
    private const int REFRESH_INTERVAL_MS = 100;

    [Token(Token = "0x4011781")]
    private const int VISIBLE_LINES = 60;

    [Token(Token = "0x4011782")]
    private const int MAX_LOG_ENTRIES = 2000;

    [Token(Token = "0x4011783")]
    [FieldOffset(Offset = "0xF4")]
    private int _lastInputIndex;

    [Token(Token = "0x4011784")]
    [FieldOffset(Offset = "0xF8")]
    private string _historyDraftInput;

    [Token(Token = "0x4011785")]
    [FieldOffset(Offset = "0x100")]
    private EMemberCategory _memberCategory;

    [Token(Token = "0x4011786")]
    [FieldOffset(Offset = "0x108")]
    private readonly List<string> _inputs;

    [Token(Token = "0x4011787")]
    [FieldOffset(Offset = "0x110")]
    private Coroutine _oneFrameCoroutine;

    [Token(Token = "0x4011788")]
    [FieldOffset(Offset = "0x118")]
    private bool _silentMode;

    [Token(Token = "0x4011789")]
    [FieldOffset(Offset = "0x119")]
    private bool _initialized;

    [Token(Token = "0x170036D0")]
    public bool IsConsoleVisible
    {
        [Token(Token = "0x6014E3D")]
        [Address(RVA = "0x8C3F10", Offset = "0x8C2910", VA = "0x1808C3F10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014E3D nativeRVA=0x8C3F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsConsoleVisible__BackingField;
        }
        [Token(Token = "0x6014E3E")]
        [Address(RVA = "0x8C3F20", Offset = "0x8C2920", VA = "0x1808C3F20")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06014E3E nativeRVA=0x8C3F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsConsoleVisible__BackingField = value;
        }
    }

    [Token(Token = "0x170036D1")]
    public static bool WarningVisibility
    {
        [Token(Token = "0x6014E3F")]
        [Address(RVA = "0x142EC70", Offset = "0x142D670", VA = "0x18142EC70")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E3F token=0x6014E3F RVA=0x142EC70"); }
        [Token(Token = "0x6014E40")]
        [Address(RVA = "0x142ECD0", Offset = "0x142D6D0", VA = "0x18142ECD0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E40 token=0x6014E40 RVA=0x142ECD0"); }
    }

    [Token(Token = "0x170036D2")]
    public static bool ErrorsVisibility
    {
        [Token(Token = "0x6014E41")]
        [Address(RVA = "0x142ED30", Offset = "0x142D730", VA = "0x18142ED30")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E41 token=0x6014E41 RVA=0x142ED30"); }
        [Token(Token = "0x6014E42")]
        [Address(RVA = "0x142ED90", Offset = "0x142D790", VA = "0x18142ED90")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E42 token=0x6014E42 RVA=0x142ED90"); }
    }

    [Token(Token = "0x170036D3")]
    public static bool LogsVisibility
    {
        [Token(Token = "0x6014E43")]
        [Address(RVA = "0x142EDF0", Offset = "0x142D7F0", VA = "0x18142EDF0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E43 token=0x6014E43 RVA=0x142EDF0"); }
        [Token(Token = "0x6014E44")]
        [Address(RVA = "0x142EE50", Offset = "0x142D850", VA = "0x18142EE50")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E44 token=0x6014E44 RVA=0x142EE50"); }
    }

    [Token(Token = "0x170036D4")]
    public static bool IAmDevShowMeLogs
    {
        [Token(Token = "0x6014E45")]
        [Address(RVA = "0x142EEB0", Offset = "0x142D8B0", VA = "0x18142EEB0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E45 token=0x6014E45 RVA=0x142EEB0"); }
        [Token(Token = "0x6014E46")]
        [Address(RVA = "0x142EF10", Offset = "0x142D910", VA = "0x18142EF10")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E46 token=0x6014E46 RVA=0x142EF10"); }
    }

    [Token(Token = "0x170036D5")]
    private int LinesSkipped
    {
        [Token(Token = "0x6014E47")]
        [Address(RVA = "0x729AB0", Offset = "0x7284B0", VA = "0x180729AB0")]
        get
        {
            // Reimplemented token=0x06014E47 nativeRVA=0x729AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._linesSkipped;
        }
        [Token(Token = "0x6014E48")]
        [Address(RVA = "0x142EF70", Offset = "0x142D970", VA = "0x18142EF70")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E48 token=0x6014E48 RVA=0x142EF70"); }
    }

    [Token(Token = "0x6014E39")]
    [Address(RVA = "0x142E9B0", Offset = "0x142D3B0", VA = "0x18142E9B0")]
    private void AddCommands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E39 token=0x6014E39 RVA=0x142E9B0");
    }

    [Token(Token = "0x6014E3A")]
    [Address(RVA = "0x142EA60", Offset = "0x142D460", VA = "0x18142EA60")]
    public static void ApplyStartCommands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E3A token=0x6014E3A RVA=0x142EA60");
    }

    [Token(Token = "0x6014E3B")]
    [Address(RVA = "0x142EBC0", Offset = "0x142D5C0", VA = "0x18142EBC0")]
    public static void SwitchDebugLogEnabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E3B token=0x6014E3B RVA=0x142EBC0");
    }

    [Token(Token = "0x6014E3C")]
    [Address(RVA = "0x142EBE0", Offset = "0x142D5E0", VA = "0x18142EBE0")]
    public static void SwitchStackTraceEnabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E3C token=0x6014E3C RVA=0x142EBE0");
    }

    [Token(Token = "0x6014E49")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E49 token=0x6014E49 RVA=0x6C2000");
    }

    [Token(Token = "0x6014E4A")]
    [Address(RVA = "0x142EFB0", Offset = "0x142D9B0", VA = "0x18142EFB0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E4A token=0x6014E4A RVA=0x142EFB0");
    }

    [Token(Token = "0x6014E4B")]
    [Address(RVA = "0x142F0E0", Offset = "0x142DAE0", VA = "0x18142F0E0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E4B token=0x6014E4B RVA=0x142F0E0");
    }

    [Token(Token = "0x6014E4C")]
    [Address(RVA = "0x142F3A0", Offset = "0x142DDA0", VA = "0x18142F3A0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E4C token=0x6014E4C RVA=0x142F3A0");
    }

    [Token(Token = "0x6014E4D")]
    [Address(RVA = "0x142F570", Offset = "0x142DF70", VA = "0x18142F570")]
    public void OnProfileReceive(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E4D token=0x6014E4D RVA=0x142F570");
    }

    [Token(Token = "0x6014E4E")]
    [Address(RVA = "0x142F6E0", Offset = "0x142E0E0", VA = "0x18142F6E0")]
    public void InitConsole()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E4E token=0x6014E4E RVA=0x142F6E0");
    }

    [Token(Token = "0x6014E4F")]
    [Address(RVA = "0x142FD80", Offset = "0x142E780", VA = "0x18142FD80")]
    public static void Log(string statement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E4F token=0x6014E4F RVA=0x142FD80");
    }

    [Token(Token = "0x6014E50")]
    [Address(RVA = "0x142FE40", Offset = "0x142E840", VA = "0x18142FE40")]
    public static void LogWarning(string statement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E50 token=0x6014E50 RVA=0x142FE40");
    }

    [Token(Token = "0x6014E51")]
    [Address(RVA = "0x142FF00", Offset = "0x142E900", VA = "0x18142FF00")]
    public static void LogFormat(string statement, params object[] args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E51 token=0x6014E51 RVA=0x142FF00");
    }

    [Token(Token = "0x6014E52")]
    [Address(RVA = "0x1430090", Offset = "0x142EA90", VA = "0x181430090")]
    public static void LogError(string statement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E52 token=0x6014E52 RVA=0x1430090");
    }

    [Token(Token = "0x6014E53")]
    [Address(RVA = "0x1430150", Offset = "0x142EB50", VA = "0x181430150")]
    public static void LogException(Exception exception)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E53 token=0x6014E53 RVA=0x1430150");
    }

    [Token(Token = "0x6014E54")]
    [Address(RVA = "0x1430250", Offset = "0x142EC50", VA = "0x181430250")]
    private void SetVisible(bool isActive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E54 token=0x6014E54 RVA=0x1430250");
    }

    [Token(Token = "0x6014E55")]
    [Address(RVA = "0x14307D0", Offset = "0x142F1D0", VA = "0x1814307D0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E55 token=0x6014E55 RVA=0x14307D0");
    }

    [Token(Token = "0x6014E56")]
    [Address(RVA = "0x14309E0", Offset = "0x142F3E0", VA = "0x1814309E0")]
    public void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E56 token=0x6014E56 RVA=0x14309E0");
    }

    [Token(Token = "0x6014E57")]
    [Address(RVA = "0x1430D70", Offset = "0x142F770", VA = "0x181430D70")]
    private void AddSilentMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E57 token=0x6014E57 RVA=0x1430D70");
    }

    [Token(Token = "0x6014E58")]
    [Address(RVA = "0x1430E90", Offset = "0x142F890", VA = "0x181430E90")]
    private void OnUnityLog(string condition, string stacktrace, LogType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E58 token=0x6014E58 RVA=0x1430E90");
    }

    [Token(Token = "0x6014E59")]
    [Address(RVA = "0x1431070", Offset = "0x142FA70", VA = "0x181431070")]
    private void PrintUnityLog(string condition, string stacktrace, LogType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E59 token=0x6014E59 RVA=0x1431070");
    }

    [Token(Token = "0x6014E5A")]
    [Address(RVA = "0x14319E0", Offset = "0x14303E0", VA = "0x1814319E0")]
    public void PullUpConsole()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E5A token=0x6014E5A RVA=0x14319E0");
    }

    [Token(Token = "0x6014E5B")]
    [Address(RVA = "0x1431A40", Offset = "0x1430440", VA = "0x181431A40")]
    private static string TimeStamp(string color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E5B token=0x6014E5B RVA=0x1431A40");
    }

    [Token(Token = "0x6014E5C")]
    [Address(RVA = "0x1431BF0", Offset = "0x14305F0", VA = "0x181431BF0")]
    private void AddLogEntry(string log, string timeStamp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E5C token=0x6014E5C RVA=0x1431BF0");
    }

    [Token(Token = "0x6014E5D")]
    [Address(RVA = "0x1431E10", Offset = "0x1430810", VA = "0x181431E10")]
    private void OnSliderValueChanged(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E5D token=0x6014E5D RVA=0x1431E10");
    }

    [Token(Token = "0x6014E5E")]
    [Address(RVA = "0x1431E60", Offset = "0x1430860", VA = "0x181431E60")]
    private void RefreshParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E5E token=0x6014E5E RVA=0x1431E60");
    }

    [Token(Token = "0x6014E5F")]
    [Address(RVA = "0x14323C0", Offset = "0x1430DC0", VA = "0x1814323C0")]
    public void TryCommand(IConsoleCommand input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E5F token=0x6014E5F RVA=0x14323C0");
    }

    [Token(Token = "0x6014E60")]
    [Address(RVA = "0x1432450", Offset = "0x1430E50", VA = "0x181432450")]
    public void TryCommand(string input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E60 token=0x6014E60 RVA=0x1432450");
    }

    [Token(Token = "0x6014E61")]
    [Address(RVA = "0x1432A60", Offset = "0x1431460", VA = "0x181432A60", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E61 token=0x6014E61 RVA=0x1432A60");
    }

    [Token(Token = "0x6014E62")]
    [Address(RVA = "0x1432C60", Offset = "0x1431660", VA = "0x181432C60")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E62 token=0x6014E62 RVA=0x1432C60");
    }

    [Token(Token = "0x6014E63")]
    [Address(RVA = "0x1432E90", Offset = "0x1431890", VA = "0x181432E90")]
    private static bool IsInputContainsOpenConsoleKey(string input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E63 token=0x6014E63 RVA=0x1432E90");
    }

    [Token(Token = "0x6014E64")]
    [Address(RVA = "0x1432FA0", Offset = "0x14319A0", VA = "0x181432FA0")]
    private void SetLastInput(int historyOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E64 token=0x6014E64 RVA=0x1432FA0");
    }

    [Token(Token = "0x6014E65")]
    [Address(RVA = "0x14331E0", Offset = "0x1431BE0", VA = "0x1814331E0")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E65 token=0x6014E65 RVA=0x14331E0");
    }

    [Token(Token = "0x6014E66")]
    [Address(RVA = "0x14332D0", Offset = "0x1431CD0", VA = "0x1814332D0")]
    private void CheckLastCommandSuggestion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E66 token=0x6014E66 RVA=0x14332D0");
    }

    [Token(Token = "0x6014E67")]
    [Address(RVA = "0x14333B0", Offset = "0x1431DB0", VA = "0x1814333B0")]
    private void ProcessAutoCompleteVariants()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E67 token=0x6014E67 RVA=0x14333B0");
    }

    [Token(Token = "0x6014E68")]
    [Address(RVA = "0x1433560", Offset = "0x1431F60", VA = "0x181433560")]
    private void ShowAutoComplete(string input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E68 token=0x6014E68 RVA=0x1433560");
    }

    [Token(Token = "0x6014E69")]
    [Address(RVA = "0x1433690", Offset = "0x1432090", VA = "0x181433690")]
    private void HideAutoComplete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E69 token=0x6014E69 RVA=0x1433690");
    }

    [Token(Token = "0x6014E6A")]
    [Address(RVA = "0x1433750", Offset = "0x1432150", VA = "0x181433750")]
    private void OnAutoCompleteSelected(AutoCompleteItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E6A token=0x6014E6A RVA=0x1433750");
    }

    [Token(Token = "0x6014E6B")]
    [Address(RVA = "0x1433B30", Offset = "0x1432530", VA = "0x181433B30", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E6B token=0x6014E6B RVA=0x1433B30");
    }

    [Token(Token = "0x6014E6C")]
    [Address(RVA = "0x1433CB0", Offset = "0x14326B0", VA = "0x181433CB0", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E6C token=0x6014E6C RVA=0x1433CB0");
    }

    [Token(Token = "0x6014E6D")]
    [Address(RVA = "0x1433D10", Offset = "0x1432710", VA = "0x181433D10", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E6D token=0x6014E6D RVA=0x1433D10");
    }

    [Token(Token = "0x6014E6E")]
    [Address(RVA = "0x1433D20", Offset = "0x1432720", VA = "0x181433D20")]
    private void OnScroll(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E6E token=0x6014E6E RVA=0x1433D20");
    }

    [Token(Token = "0x6014E6F")]
    [Address(RVA = "0x1433DD0", Offset = "0x14327D0", VA = "0x181433DD0")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E6F token=0x6014E6F RVA=0x1433DD0");
    }

    [Token(Token = "0x6014E70")]
    [Address(RVA = "0x1433E30", Offset = "0x1432830", VA = "0x181433E30")]
    public ConsoleScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E70 token=0x6014E70 RVA=0x1433E30");
    }

    [Token(Token = "0x6014E71")]
    [Address(RVA = "0x1434070", Offset = "0x1432A70", VA = "0x181434070")]
    static ConsoleScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E71 token=0x6014E71 RVA=0x1434070");
    }

    [Token(Token = "0x6014E72")]
    [Address(RVA = "0x1434270", Offset = "0x1432C70", VA = "0x181434270")]
    [CompilerGenerated]
    private void _003CInitConsole_003Eb__60_0(string txt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E72 token=0x6014E72 RVA=0x1434270");
    }

    [Token(Token = "0x6014E73")]
    [Address(RVA = "0x1434290", Offset = "0x1432C90", VA = "0x181434290")]
    [CompilerGenerated]
    private void _003CShow_003Eb__68_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E73 token=0x6014E73 RVA=0x1434290");
    }

    [Token(Token = "0x6014E74")]
    [Address(RVA = "0x1434510", Offset = "0x1432F10", VA = "0x181434510")]
    [CompilerGenerated]
    private void _003CAddSilentMode_003Eb__69_0(bool isEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E74 token=0x6014E74 RVA=0x1434510");
    }
}
