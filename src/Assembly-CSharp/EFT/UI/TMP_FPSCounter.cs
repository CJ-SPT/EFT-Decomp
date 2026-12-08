// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Il2CppDummyDll;
using TMPro;
using UnityDiagnostics;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003780")]
public sealed class TMP_FPSCounter : MonoBehaviour
{
    [Token(Token = "0x2003781")]
    private sealed class CounterLevel
    {
        [Token(Token = "0x4011D64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly float Width;

        [Token(Token = "0x4011D65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly MonoBehaviour _parent;

        [Token(Token = "0x4011D66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private readonly Func<IEnumerator> _routineGenerator;

        [Token(Token = "0x4011D67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Coroutine _startedRoutine;

        [Token(Token = "0x601546B")]
        [Address(RVA = "0x14A7CB0", Offset = "0x14A66B0", VA = "0x1814A7CB0")]
        public CounterLevel(MonoBehaviour parent, Func<IEnumerator> routineGenerator, float width)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601546B token=0x601546B RVA=0x14A7CB0");
        }

        [Token(Token = "0x601546C")]
        [Address(RVA = "0x14A7D70", Offset = "0x14A6770", VA = "0x1814A7D70")]
        public void Start()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601546C token=0x601546C RVA=0x14A7D70");
        }

        [Token(Token = "0x601546D")]
        [Address(RVA = "0x14A7E20", Offset = "0x14A6820", VA = "0x1814A7E20")]
        public void Stop()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601546D token=0x601546D RVA=0x14A7E20");
        }
    }

    [Token(Token = "0x2003782")]
    [CompilerGenerated]
    private sealed class _003CCo_ExtendedCounters_003Ed__97 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011D68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011D69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011D6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TMP_FPSCounter _003C_003E4__this;

        [Token(Token = "0x17003785")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6015471")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015471 token=0x6015471 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003786")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6015473")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015473 token=0x6015473 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601546E")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_ExtendedCounters_003Ed__97(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601546E token=0x601546E RVA=0x6C2010");
        }

        [Token(Token = "0x601546F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601546F token=0x601546F RVA=0x6C2000");
        }

        [Token(Token = "0x6015470")]
        [Address(RVA = "0x14A7EA0", Offset = "0x14A68A0", VA = "0x1814A7EA0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015470 token=0x6015470 RVA=0x14A7EA0");
        }

        [Token(Token = "0x6015472")]
        [Address(RVA = "0x14A8F80", Offset = "0x14A7980", VA = "0x1814A8F80", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015472 token=0x6015472 RVA=0x14A8F80");
        }
    }

    [Token(Token = "0x2003783")]
    [CompilerGenerated]
    private sealed class _003CCo_FpsAndLimitCounters_003Ed__95 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011D6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011D6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011D6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TMP_FPSCounter _003C_003E4__this;

        [Token(Token = "0x17003787")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6015477")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015477 token=0x6015477 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003788")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6015479")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015479 token=0x6015479 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6015474")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_FpsAndLimitCounters_003Ed__95(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015474 token=0x6015474 RVA=0x6C2010");
        }

        [Token(Token = "0x6015475")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015475 token=0x6015475 RVA=0x6C2000");
        }

        [Token(Token = "0x6015476")]
        [Address(RVA = "0x14A8FC0", Offset = "0x14A79C0", VA = "0x1814A8FC0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015476 token=0x6015476 RVA=0x14A8FC0");
        }

        [Token(Token = "0x6015478")]
        [Address(RVA = "0x14A9430", Offset = "0x14A7E30", VA = "0x1814A9430", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015478 token=0x6015478 RVA=0x14A9430");
        }
    }

    [Token(Token = "0x2003784")]
    [CompilerGenerated]
    private sealed class _003CCo_NetworkCounters_003Ed__96 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011D6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011D6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011D70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TMP_FPSCounter _003C_003E4__this;

        [Token(Token = "0x17003789")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x601547D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601547D token=0x601547D RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700378A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601547F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601547F token=0x601547F RVA=0x765DD0"); }
        }

        [Token(Token = "0x601547A")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_NetworkCounters_003Ed__96(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601547A token=0x601547A RVA=0x6C2010");
        }

        [Token(Token = "0x601547B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601547B token=0x601547B RVA=0x6C2000");
        }

        [Token(Token = "0x601547C")]
        [Address(RVA = "0x14A9470", Offset = "0x14A7E70", VA = "0x1814A9470", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601547C token=0x601547C RVA=0x14A9470");
        }

        [Token(Token = "0x601547E")]
        [Address(RVA = "0x14A9A20", Offset = "0x14A8420", VA = "0x1814A9A20", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601547E token=0x601547E RVA=0x14A9A20");
        }
    }

    [Token(Token = "0x2003785")]
    [CompilerGenerated]
    private sealed class _003CCo_WebsocketCounters_003Ed__98 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011D71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011D72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011D73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TMP_FPSCounter _003C_003E4__this;

        [Token(Token = "0x1700378B")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6015483")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015483 token=0x6015483 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700378C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6015485")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015485 token=0x6015485 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6015480")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_WebsocketCounters_003Ed__98(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015480 token=0x6015480 RVA=0x6C2010");
        }

        [Token(Token = "0x6015481")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015481 token=0x6015481 RVA=0x6C2000");
        }

        [Token(Token = "0x6015482")]
        [Address(RVA = "0x14A9A60", Offset = "0x14A8460", VA = "0x1814A9A60", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015482 token=0x6015482 RVA=0x14A9A60");
        }

        [Token(Token = "0x6015484")]
        [Address(RVA = "0x14A9B00", Offset = "0x14A8500", VA = "0x1814A9B00", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015484 token=0x6015484 RVA=0x14A9B00");
        }
    }

    [Token(Token = "0x2003786")]
    [CompilerGenerated]
    private sealed class _003CPerformanceTest_003Ed__104 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011D74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011D75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011D76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TMP_FPSCounter _003C_003E4__this;

        [Token(Token = "0x4011D77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int overall;

        [Token(Token = "0x4011D78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public int every;

        [Token(Token = "0x4011D79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string label;

        [Token(Token = "0x4011D7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Action onTestComplete;

        [Token(Token = "0x4011D7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private float _003CendTime_003E5__2;

        [Token(Token = "0x4011D7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private WaitForSeconds _003CwaitForSeconds_003E5__3;

        [Token(Token = "0x1700378D")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6015489")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015489 token=0x6015489 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700378E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601548B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601548B token=0x601548B RVA=0x765DD0"); }
        }

        [Token(Token = "0x6015486")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CPerformanceTest_003Ed__104(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015486 token=0x6015486 RVA=0x6C2010");
        }

        [Token(Token = "0x6015487")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015487 token=0x6015487 RVA=0x6C2000");
        }

        [Token(Token = "0x6015488")]
        [Address(RVA = "0x14A9B40", Offset = "0x14A8540", VA = "0x1814A9B40", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015488 token=0x6015488 RVA=0x14A9B40");
        }

        [Token(Token = "0x601548A")]
        [Address(RVA = "0x14AA530", Offset = "0x14A8F30", VA = "0x1814AA530", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601548A token=0x601548A RVA=0x14AA530");
        }
    }

    [Token(Token = "0x4011D0E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [Header("UI Components")]
    [SerializeField]
    private LayoutElement _layoutElement;

    [Token(Token = "0x4011D0F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private TextMeshProUGUI _fpsCounterLabel;

    [Token(Token = "0x4011D10")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private TextMeshProUGUI _fpsMaxCounterLabel;

    [Token(Token = "0x4011D11")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private TextMeshProUGUI _rttTimeCounterLabel;

    [Token(Token = "0x4011D12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    private TextMeshProUGUI _serverFixedUpdateCounterLabel;

    [Token(Token = "0x4011D13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [SerializeField]
    private TextMeshProUGUI _serverTimeDiffCounterLabel;

    [Token(Token = "0x4011D14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [Header("Extended Panel Labels")]
    [SerializeField]
    private GameObject _extendedLabelsPanel;

    [Token(Token = "0x4011D15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    private TextMeshProUGUI _averageFpsLabel;

    [Token(Token = "0x4011D16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    private TextMeshProUGUI _onePercentLowLabel;

    [Token(Token = "0x4011D17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [SerializeField]
    private TextMeshProUGUI _fixedUpdateFpsLabel;

    [Token(Token = "0x4011D18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private TextMeshProUGUI _averageFixedUpdateFpsLabel;

    [Token(Token = "0x4011D19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _singleFixedUpdateFpsLabel;

    [Token(Token = "0x4011D1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TextMeshProUGUI _fixedUpdateBetweenUpdatesLabel;

    [Token(Token = "0x4011D1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TextMeshProUGUI _updateMeasurerLabel;

    [Token(Token = "0x4011D1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TextMeshProUGUI _gameUpdateLabel;

    [Token(Token = "0x4011D1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TextMeshProUGUI _renderMsLabel;

    [Token(Token = "0x4011D1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TextMeshProUGUI _frameMsLabel;

    [Token(Token = "0x4011D1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TextMeshProUGUI _distantShadowObjectsLabel;

    [Token(Token = "0x4011D20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TextMeshProUGUI LocalVRamTotal;

    [Token(Token = "0x4011D21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TextMeshProUGUI LocalVRamUsage;

    [Token(Token = "0x4011D22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TextMeshProUGUI MaxLocalVRamUsage;

    [Token(Token = "0x4011D23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TextMeshProUGUI TotalLocalVRam;

    [Token(Token = "0x4011D24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private TextMeshProUGUI DiskUsage;

    [Token(Token = "0x4011D25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private TextMeshProUGUI DiskRead;

    [Token(Token = "0x4011D26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private TextMeshProUGUI DiskWrite;

    [Token(Token = "0x4011D27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private TextMeshProUGUI VirtualMemoryBytes;

    [Token(Token = "0x4011D28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private TextMeshProUGUI GpuUtilization;

    [Token(Token = "0x4011D29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private TextMeshProUGUI _networkRttLabel;

    [Token(Token = "0x4011D2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private TextMeshProUGUI _networkLossLabel;

    [Token(Token = "0x4011D2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private TextMeshProUGUI _bufferCountLabel;

    [Token(Token = "0x4011D2C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private TextMeshProUGUI _cameraPositionLabel;

    [Token(Token = "0x4011D2D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private TextMeshProUGUI _desiredTextureMemory;

    [Token(Token = "0x4011D2E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private TextMeshProUGUI _totalMemoryReserved;

    [Token(Token = "0x4011D2F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [SerializeField]
    private RawImage _uiGraphImage;

    [Token(Token = "0x4011D30")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [Header("WebSocket Counters")]
    [SerializeField]
    private GameObject _webSocketLabelsPanel;

    [Token(Token = "0x4011D31")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [SerializeField]
    private TextMeshProUGUI _webSocketConnStatus;

    [Token(Token = "0x4011D32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [SerializeField]
    private TextMeshProUGUI _webSocketCloseStatusCode;

    [Token(Token = "0x4011D33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [SerializeField]
    private TextMeshProUGUI _webSocketConnIsAlive;

    [Token(Token = "0x4011D34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [SerializeField]
    private TextMeshProUGUI _webSocketRequestsInProgressCount;

    [Token(Token = "0x4011D35")]
    private const int LINE_SIZE = 4;

    [Token(Token = "0x4011D36")]
    private const int TICK_LENGTH = 1;

    [Token(Token = "0x4011D37")]
    private const float WS_CONN_UPDATE_INTERVAL = 0.1f;

    [Token(Token = "0x4011D38")]
    private const long BYTES_IN_MB = 1048576L;

    [Token(Token = "0x4011D39")]
    private const int GRAPH_WIDTH = 300;

    [Token(Token = "0x4011D3A")]
    private const int GRAPH_HEIGHT = 50;

    [Token(Token = "0x4011D3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private readonly Color32 _graphBackgroundColor;

    [Token(Token = "0x4011D3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x15C")]
    private readonly Color32 _graphBarColor;

    [Token(Token = "0x4011D3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [CompilerGenerated]
    private bool Active__BackingField;

    [Token(Token = "0x4011D3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x161")]
    [CompilerGenerated]
    private bool ShowGraphs__BackingField;

    [Token(Token = "0x4011D3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x162")]
    private bool _showUiGraph;

    [Token(Token = "0x4011D40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private FrameMeasurer _frameMeasurer;

    [Token(Token = "0x4011D41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private IMeasureStatistics _singleFixedUpdateStatistics;

    [Token(Token = "0x4011D42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private IMeasureStatistics _fixedUpdateBetweenUpdatesStatistics;

    [Token(Token = "0x4011D43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private IMeasureStatistics _updateMeasurerStatistics;

    [Token(Token = "0x4011D44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private IMeasureStatistics _renderMeasurerStatistics;

    [Token(Token = "0x4011D45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private IMeasureStatistics _frameMeasurerStatistics;

    [Token(Token = "0x4011D46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private IMeasureStatistics _gameUpdateStatistics;

    [Token(Token = "0x4011D47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    private IMeasureStatistics _fpsMeasureStatistics;

    [Token(Token = "0x4011D48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    private IMeasureStatistics _fixedUpdatesPerFrameStatistics;

    [Token(Token = "0x4011D49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    private IMeasureStatistics _GPUUtilizationStatistics;

    [Token(Token = "0x4011D4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    private IMeasureStatistics _diskIdleStatistics;

    [Token(Token = "0x4011D4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    private IMeasureStatistics _diskReadBytesStatistics;

    [Token(Token = "0x4011D4C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    private IMeasureStatistics _diskWriteBytesStatistics;

    [Token(Token = "0x4011D4D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    private IMeasureStatistics _privateBytesStatistics;

    [Token(Token = "0x4011D4E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    private IMeasureStatistics _desiredTextureMemoryStatistics;

    [Token(Token = "0x4011D4F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    private bool _isPerfTestRunning;

    [Token(Token = "0x4011D50")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E4")]
    private float _notFetchPerfCountersTime;

    [Token(Token = "0x4011D51")]
    private const float AUTO_STOP_TIME = 2f;

    [Token(Token = "0x4011D52")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    private AvgMeasurer GPUUtilizationMeasurer;

    [Token(Token = "0x4011D53")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    private AvgMeasurer DiskIdleMeasurer;

    [Token(Token = "0x4011D54")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
    private AvgMeasurer DiskReadBytesMeasurer;

    [Token(Token = "0x4011D55")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    private AvgMeasurer DiskWriteBytesMeasurer;

    [Token(Token = "0x4011D56")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    private AvgMeasurer PrivateBytesMeasurer;

    [Token(Token = "0x4011D57")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x210")]
    private AvgMeasurer DesiredTextureMemoryMeasurer;

    [Token(Token = "0x4011D58")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x218")]
    private CounterLevel[] _levels;

    [Token(Token = "0x4011D59")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x220")]
    private Texture2D _uiGraphTexture;

    [Token(Token = "0x4011D5A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x228")]
    private Color32[] _uiGraphPixels;

    [Token(Token = "0x4011D5B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x230")]
    private float[] _fpsHistory;

    [Token(Token = "0x4011D5C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x238")]
    private int _fpsHistoryIndex;

    [Token(Token = "0x4011D5D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x240")]
    private float[] _sortedFps;

    [Token(Token = "0x4011D5E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x248")]
    private float _onePercentLow;

    [Token(Token = "0x4011D5F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x250")]
    private readonly StringBuilder _stringBuilder;

    [Token(Token = "0x4011D60")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x258")]
    private readonly WaitForSeconds _wsOneSecond;

    [Token(Token = "0x4011D61")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x260")]
    private readonly WaitForSeconds _wsConnUpdate;

    [Token(Token = "0x4011D62")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x268")]
    private readonly List<double> _performanceData;

    [Token(Token = "0x4011D63")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x270")]
    private readonly object _lockObject;

    [Token(Token = "0x17003783")]
    public bool Active
    {
        [Token(Token = "0x6015458")]
        [Address(RVA = "0xFD2410", Offset = "0xFD0E10", VA = "0x180FD2410")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06015458 nativeRVA=0xFD2410.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Active__BackingField;
        }
        [Token(Token = "0x6015459")]
        [Address(RVA = "0xFD2420", Offset = "0xFD0E20", VA = "0x180FD2420")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06015459 nativeRVA=0xFD2420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Active__BackingField = value;
        }
    }

    [Token(Token = "0x17003784")]
    public bool ShowGraphs
    {
        [Token(Token = "0x601545A")]
        [Address(RVA = "0x10BAD90", Offset = "0x10B9790", VA = "0x1810BAD90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601545A nativeRVA=0x10BAD90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShowGraphs__BackingField;
        }
        [Token(Token = "0x601545B")]
        [Address(RVA = "0x10BADA0", Offset = "0x10B97A0", VA = "0x1810BADA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0601545B nativeRVA=0x10BADA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ShowGraphs__BackingField = value;
        }
    }

    [Token(Token = "0x601545C")]
    [Address(RVA = "0x14A52B0", Offset = "0x14A3CB0", VA = "0x1814A52B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601545C token=0x601545C RVA=0x14A52B0");
    }

    [Token(Token = "0x601545D")]
    [Address(RVA = "0x14A5FE0", Offset = "0x14A49E0", VA = "0x1814A5FE0")]
    public void Show(int level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601545D token=0x601545D RVA=0x14A5FE0");
    }

    [Token(Token = "0x601545E")]
    [Address(RVA = "0x14A63A0", Offset = "0x14A4DA0", VA = "0x1814A63A0")]
    private void InitGraph(int level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601545E token=0x601545E RVA=0x14A63A0");
    }

    [Token(Token = "0x601545F")]
    [Address(RVA = "0x14A64E0", Offset = "0x14A4EE0", VA = "0x1814A64E0")]
    [IteratorStateMachine(typeof(_003CCo_FpsAndLimitCounters_003Ed__95))]
    private IEnumerator Co_FpsAndLimitCounters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601545F token=0x601545F RVA=0x14A64E0");
    }

    [Token(Token = "0x6015460")]
    [Address(RVA = "0x14A6580", Offset = "0x14A4F80", VA = "0x1814A6580")]
    [IteratorStateMachine(typeof(_003CCo_NetworkCounters_003Ed__96))]
    private IEnumerator Co_NetworkCounters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015460 token=0x6015460 RVA=0x14A6580");
    }

    [Token(Token = "0x6015461")]
    [Address(RVA = "0x14A6620", Offset = "0x14A5020", VA = "0x1814A6620")]
    [IteratorStateMachine(typeof(_003CCo_ExtendedCounters_003Ed__97))]
    private IEnumerator Co_ExtendedCounters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015461 token=0x6015461 RVA=0x14A6620");
    }

    [Token(Token = "0x6015462")]
    [Address(RVA = "0x14A66C0", Offset = "0x14A50C0", VA = "0x1814A66C0")]
    [IteratorStateMachine(typeof(_003CCo_WebsocketCounters_003Ed__98))]
    private IEnumerator Co_WebsocketCounters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015462 token=0x6015462 RVA=0x14A66C0");
    }

    [Token(Token = "0x6015463")]
    [Address(RVA = "0x14A6760", Offset = "0x14A5160", VA = "0x1814A6760")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015463 token=0x6015463 RVA=0x14A6760");
    }

    [Token(Token = "0x6015464")]
    [Address(RVA = "0x14A6AA0", Offset = "0x14A54A0", VA = "0x1814A6AA0")]
    private void RenderFpsGraph()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015464 token=0x6015464 RVA=0x14A6AA0");
    }

    [Token(Token = "0x6015465")]
    [Address(RVA = "0x14A6F90", Offset = "0x14A5990", VA = "0x1814A6F90")]
    private void RenderFrameTimeGraph()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015465 token=0x6015465 RVA=0x14A6F90");
    }

    [Token(Token = "0x6015466")]
    [Address(RVA = "0x14A7200", Offset = "0x14A5C00", VA = "0x1814A7200")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015466 token=0x6015466 RVA=0x14A7200");
    }

    [Token(Token = "0x6015467")]
    [Address(RVA = "0x14A7330", Offset = "0x14A5D30", VA = "0x1814A7330")]
    public void GetPerformanceState(
        out double fpsMeasure,
        out double gameUpdate,
        out double renderMeasurer,
        out double frameMeasurer,
        out double diskIdleMeasurer,
        out double diskReadBytesMeasurer,
        out double diskWriteBytesMeasurer,
        out double localVRAMUsageMBytes,
        out double privateMemMBytes,
        out double desiredTextureMemoryMBytes,
        out double totalReservedMemory,
        out double gpuUtilization
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015467 token=0x6015467 RVA=0x14A7330");
    }

    [Token(Token = "0x6015468")]
    [Address(RVA = "0x14A77A0", Offset = "0x14A61A0", VA = "0x1814A77A0")]
    [IteratorStateMachine(typeof(_003CPerformanceTest_003Ed__104))]
    public IEnumerator PerformanceTest(
        int overall,
        int every,
        [Optional] [DefaultParameterValue("label")] string label,
        [Optional] Action onTestComplete
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015468 token=0x6015468 RVA=0x14A77A0");
    }

    [Token(Token = "0x6015469")]
    [Address(RVA = "0x14A7920", Offset = "0x14A6320", VA = "0x1814A7920")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015469 token=0x6015469 RVA=0x14A7920");
    }

    [Token(Token = "0x601546A")]
    [Address(RVA = "0x14A7950", Offset = "0x14A6350", VA = "0x1814A7950")]
    public TMP_FPSCounter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601546A token=0x601546A RVA=0x14A7950");
    }
}
