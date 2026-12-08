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
using EFT.GlobalEvents;
using EFT.Interactive;
using EFT.Interactive.SecretExfiltrations;
using EFT.UI.BattleTimer;
using EFT.Vehicle;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003788")]
public sealed class ExtractionTimersPanel : UIElement
{
    [Token(Token = "0x2003789")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass57_0
    {
        [Token(Token = "0x4011DAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ExtractionTimersPanel _003C_003E4__this;

        [Token(Token = "0x4011DAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BTRView btrView;

        [Token(Token = "0x60154BA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass57_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154BA token=0x60154BA RVA=0x6C2000");
        }

        [Token(Token = "0x60154BB")]
        [Address(RVA = "0x14B1920", Offset = "0x14B0320", VA = "0x1814B1920")]
        internal void _003CSetTime_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154BB token=0x60154BB RVA=0x14B1920");
        }
    }

    [Token(Token = "0x200378A")]
    [CompilerGenerated]
    private sealed class _003CChangeColor_003Ed__81 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011DAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011DB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011DB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float delay;

        [Token(Token = "0x4011DB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ExitTimerPanel panel;

        [Token(Token = "0x4011DB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Color color;

        [Token(Token = "0x4011DB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public int count;

        [Token(Token = "0x4011DB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public ExtractionTimersPanel _003C_003E4__this;

        [Token(Token = "0x4011DB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private int _003Ci_003E5__2;

        [Token(Token = "0x17003791")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60154BF")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154BF token=0x60154BF RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003792")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60154C1")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154C1 token=0x60154C1 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60154BC")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CChangeColor_003Ed__81(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154BC token=0x60154BC RVA=0x6C2010");
        }

        [Token(Token = "0x60154BD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154BD token=0x60154BD RVA=0x6C2000");
        }

        [Token(Token = "0x60154BE")]
        [Address(RVA = "0x14B19C0", Offset = "0x14B03C0", VA = "0x1814B19C0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154BE token=0x60154BE RVA=0x14B19C0");
        }

        [Token(Token = "0x60154C0")]
        [Address(RVA = "0x14B1C20", Offset = "0x14B0620", VA = "0x1814B1C20", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154C0 token=0x60154C0 RVA=0x14B1C20");
        }
    }

    [Token(Token = "0x200378B")]
    [CompilerGenerated]
    private sealed class _003CCo_MovePanel_003Ed__84 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011DB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011DB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011DB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RectTransform panel;

        [Token(Token = "0x4011DBA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Vector3 to;

        [Token(Token = "0x4011DBB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ExtractionTimersPanel _003C_003E4__this;

        [Token(Token = "0x4011DBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private float _003Ct_003E5__2;

        [Token(Token = "0x4011DBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        private float _003CspeedFactor_003E5__3;

        [Token(Token = "0x17003793")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60154C5")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154C5 token=0x60154C5 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003794")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60154C7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154C7 token=0x60154C7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60154C2")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_MovePanel_003Ed__84(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154C2 token=0x60154C2 RVA=0x6C2010");
        }

        [Token(Token = "0x60154C3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154C3 token=0x60154C3 RVA=0x6C2000");
        }

        [Token(Token = "0x60154C4")]
        [Address(RVA = "0x14B1C60", Offset = "0x14B0660", VA = "0x1814B1C60", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154C4 token=0x60154C4 RVA=0x14B1C60");
        }

        [Token(Token = "0x60154C6")]
        [Address(RVA = "0x14B1F20", Offset = "0x14B0920", VA = "0x1814B1F20", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154C6 token=0x60154C6 RVA=0x14B1F20");
        }
    }

    [Token(Token = "0x200378C")]
    [CompilerGenerated]
    private sealed class _003CCo_MovePivot_003Ed__85 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011DBE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011DBF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011DC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RectTransform panel;

        [Token(Token = "0x4011DC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Vector2 to;

        [Token(Token = "0x4011DC2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ExtractionTimersPanel _003C_003E4__this;

        [Token(Token = "0x4011DC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _003Ct_003E5__2;

        [Token(Token = "0x4011DC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        private float _003CspeedFactor_003E5__3;

        [Token(Token = "0x17003795")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60154CB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154CB token=0x60154CB RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003796")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60154CD")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154CD token=0x60154CD RVA=0x765DD0"); }
        }

        [Token(Token = "0x60154C8")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_MovePivot_003Ed__85(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154C8 token=0x60154C8 RVA=0x6C2010");
        }

        [Token(Token = "0x60154C9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154C9 token=0x60154C9 RVA=0x6C2000");
        }

        [Token(Token = "0x60154CA")]
        [Address(RVA = "0x14B1F60", Offset = "0x14B0960", VA = "0x1814B1F60", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154CA token=0x60154CA RVA=0x14B1F60");
        }

        [Token(Token = "0x60154CC")]
        [Address(RVA = "0x14B2230", Offset = "0x14B0C30", VA = "0x1814B2230", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154CC token=0x60154CC RVA=0x14B2230");
        }
    }

    [Token(Token = "0x200378D")]
    [CompilerGenerated]
    private sealed class _003CCo_PullUpPanel_003Ed__82 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011DC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011DC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011DC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ExtractionTimersPanel _003C_003E4__this;

        [Token(Token = "0x17003797")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60154D1")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154D1 token=0x60154D1 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003798")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60154D3")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154D3 token=0x60154D3 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60154CE")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_PullUpPanel_003Ed__82(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154CE token=0x60154CE RVA=0x6C2010");
        }

        [Token(Token = "0x60154CF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154CF token=0x60154CF RVA=0x6C2000");
        }

        [Token(Token = "0x60154D0")]
        [Address(RVA = "0x14B2270", Offset = "0x14B0C70", VA = "0x1814B2270", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154D0 token=0x60154D0 RVA=0x14B2270");
        }

        [Token(Token = "0x60154D2")]
        [Address(RVA = "0x14B2480", Offset = "0x14B0E80", VA = "0x1814B2480", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154D2 token=0x60154D2 RVA=0x14B2480");
        }
    }

    [Token(Token = "0x200378E")]
    [CompilerGenerated]
    private sealed class _003CCo_PullUpPanelWithTimers_003Ed__83 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011DC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011DC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011DCA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ExtractionTimersPanel _003C_003E4__this;

        [Token(Token = "0x17003799")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60154D7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154D7 token=0x60154D7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700379A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60154D9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154D9 token=0x60154D9 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60154D4")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_PullUpPanelWithTimers_003Ed__83(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154D4 token=0x60154D4 RVA=0x6C2010");
        }

        [Token(Token = "0x60154D5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154D5 token=0x60154D5 RVA=0x6C2000");
        }

        [Token(Token = "0x60154D6")]
        [Address(RVA = "0x14B24C0", Offset = "0x14B0EC0", VA = "0x1814B24C0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154D6 token=0x60154D6 RVA=0x14B24C0");
        }

        [Token(Token = "0x60154D8")]
        [Address(RVA = "0x14B2910", Offset = "0x14B1310", VA = "0x1814B2910", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154D8 token=0x60154D8 RVA=0x14B2910");
        }
    }

    [Token(Token = "0x4011D7E")]
    private const string DEFAULT_FORMAT = "00:00:00";

    [Token(Token = "0x4011D7F")]
    private const string BUFFER_ZONE_TIMER = "Buffer Zone Timer";

    [Token(Token = "0x4011D80")]
    private const string BTR_TIMER = "BtrTimer";

    [Token(Token = "0x4011D81")]
    private const string FINAL_EXIT_TIMER = "FinalTimer";

    [Token(Token = "0x4011D82")]
    private const string EVENT_TIMER = "EventTimer";

    [Token(Token = "0x4011D83")]
    private const float MAIN_TIMER_WIDTH = 143f;

    [Token(Token = "0x4011D84")]
    private const int BUFFER_ZONE_ALWAYS_SHOW = 60;

    [Token(Token = "0x4011D85")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private AnimationCurve _inCurve;

    [Token(Token = "0x4011D86")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private float _animationSpeed;

    [Token(Token = "0x4011D87")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RectTransform _mainDescription;

    [Token(Token = "0x4011D88")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private RectTransform _timersPanel;

    [Token(Token = "0x4011D89")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private MainTimerPanel _mainTimerPanel;

    [Token(Token = "0x4011D8A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private ExitTimerPanel _timerPanelTemplate;

    [Token(Token = "0x4011D8B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private RectTransform _container;

    [Token(Token = "0x4011D8C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private ExitTimerPanel _bufferZoneTimerPanelTemplate;

    [Token(Token = "0x4011D8D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CustomTimerPanel _eventTimerTemplate;

    [Token(Token = "0x4011D8E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CustomTimerPanel _btrTimerTemplate;

    [Token(Token = "0x4011D8F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private FinalExitZoneTimerPanel _finalExitTimerTemplate;

    [Token(Token = "0x4011D90")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TransitTimerPanel _transitTimerTemplate;

    [Token(Token = "0x4011D91")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private RectTransform _mainContainer;

    [Token(Token = "0x4011D92")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private ExitTimerPanel _bufferZoneTimer;

    [Token(Token = "0x4011D93")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private CustomTimerPanel _customEventTimer;

    [Token(Token = "0x4011D94")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private CustomTimerPanel _btrTimer;

    [Token(Token = "0x4011D95")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private FinalExitZoneTimerPanel _finalExitTimer;

    [Token(Token = "0x4011D96")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private readonly Dictionary<string, ExitTimerPanel> _timers;

    [Token(Token = "0x4011D97")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private readonly Dictionary<string, TransitTimerPanel> _transits;

    [Token(Token = "0x4011D98")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private readonly Dictionary<string, CustomTimerPanel> _customTimers;

    [Token(Token = "0x4011D99")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private StringBuilder _stringBuilder;

    [Token(Token = "0x4011D9A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private Coroutine _panelCoroutine;

    [Token(Token = "0x4011D9B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private Coroutine _timerCoroutine;

    [Token(Token = "0x4011D9C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private Coroutine _timerColorCoroutine;

    [Token(Token = "0x4011D9D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private Coroutine _descriptionMoveCoroutine;

    [Token(Token = "0x4011D9E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private Coroutine _timersPivotCoroutine;

    [Token(Token = "0x4011D9F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private bool _restorePanelAnimationOnEnable;

    [Token(Token = "0x4011DA0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x141")]
    private bool _restoreTimerAnimationOnEnable;

    [Token(Token = "0x4011DA1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4011DA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private DateTime _startTime;

    [Token(Token = "0x4011DA3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private EPlayerSide _side;

    [Token(Token = "0x4011DA4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x15C")]
    private bool _playerInBufferZone;

    [Token(Token = "0x4011DA5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x15D")]
    private bool _alwaysShowTimerZone;

    [Token(Token = "0x4011DA6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x15E")]
    private bool _dontHideEvacuationPoints;

    [Token(Token = "0x4011DA7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x15F")]
    private bool _isBufferZoneExists;

    [Token(Token = "0x4011DA8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private Action _unSubscriptionBtrZoneOnClose;

    [Token(Token = "0x4011DA9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private Action _unSubscriptionBufferZoneOnClose;

    [Token(Token = "0x4011DAA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private bool _meInBtrZone;

    [Token(Token = "0x4011DAB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    [CompilerGenerated]
    private string ProfileId__BackingField;

    [Token(Token = "0x4011DAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    [CompilerGenerated]
    private int RaidID__BackingField;

    [Token(Token = "0x1700378F")]
    public string ProfileId
    {
        [Token(Token = "0x601548F")]
        [Address(RVA = "0x70C2A0", Offset = "0x70ACA0", VA = "0x18070C2A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601548F nativeRVA=0x70C2A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProfileId__BackingField;
        }
        [Token(Token = "0x6015490")]
        [Address(RVA = "0x809850", Offset = "0x808250", VA = "0x180809850")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015490 token=0x6015490 RVA=0x809850"); }
    }

    [Token(Token = "0x17003790")]
    public int RaidID
    {
        [Token(Token = "0x6015491")]
        [Address(RVA = "0x109BCE0", Offset = "0x109A6E0", VA = "0x18109BCE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06015491 nativeRVA=0x109BCE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RaidID__BackingField;
        }
        [Token(Token = "0x6015492")]
        [Address(RVA = "0x14AA5F0", Offset = "0x14A8FF0", VA = "0x1814AA5F0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06015492 nativeRVA=0x14AA5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.RaidID__BackingField = value;
        }
    }

    [Token(Token = "0x6015493")]
    [Address(RVA = "0x14AA600", Offset = "0x14A9000", VA = "0x1814AA600")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015493 token=0x6015493 RVA=0x14AA600");
    }

    [Token(Token = "0x6015494")]
    [Address(RVA = "0x14AA7B0", Offset = "0x14A91B0", VA = "0x1814AA7B0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015494 token=0x6015494 RVA=0x14AA7B0");
    }

    [Token(Token = "0x6015495")]
    [Address(RVA = "0x14AA7F0", Offset = "0x14A91F0", VA = "0x1814AA7F0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015495 token=0x6015495 RVA=0x14AA7F0");
    }

    [Token(Token = "0x6015496")]
    [Address(RVA = "0x14AAA00", Offset = "0x14A9400", VA = "0x1814AAA00")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015496 token=0x6015496 RVA=0x14AAA00");
    }

    [Token(Token = "0x6015497")]
    [Address(RVA = "0x14AAE50", Offset = "0x14A9850", VA = "0x1814AAE50")]
    public void SetTime(
        DateTime dateTime,
        EPlayerSide side,
        float seconds,
        ExfiltrationPoint[] points,
        SecretExfiltrationPoint[] secretPoints
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015497 token=0x6015497 RVA=0x14AAE50");
    }

    [Token(Token = "0x6015498")]
    [Address(RVA = "0x14AC360", Offset = "0x14AAD60", VA = "0x1814AC360")]
    public void SetTransits(IEnumerable<TransitPoint> transitPoints, bool eventPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015498 token=0x6015498 RVA=0x14AC360");
    }

    [Token(Token = "0x6015499")]
    [Address(RVA = "0x14ACA40", Offset = "0x14AB440", VA = "0x1814ACA40")]
    public void SetFinalExitZone(string exitName, string exitDescription)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015499 token=0x6015499 RVA=0x14ACA40");
    }

    [Token(Token = "0x601549A")]
    [Address(RVA = "0x14ACCB0", Offset = "0x14AB6B0", VA = "0x1814ACCB0")]
    public void SetFinalExitZoneTimer(int evacuateTime, string exitName, string exitDescription, string exitCondition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601549A token=0x601549A RVA=0x14ACCB0");
    }

    [Token(Token = "0x601549B")]
    [Address(RVA = "0x14ACF00", Offset = "0x14AB900", VA = "0x1814ACF00")]
    private void BtrViewOnOnStateChanged(EBtrState btrState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601549B token=0x601549B RVA=0x14ACF00");
    }

    [Token(Token = "0x601549C")]
    [Address(RVA = "0x14AD300", Offset = "0x14ABD00", VA = "0x1814AD300")]
    public void SetEventTimerText(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601549C token=0x601549C RVA=0x14AD300");
    }

    [Token(Token = "0x601549D")]
    [Address(RVA = "0x14AD420", Offset = "0x14ABE20", VA = "0x1814AD420")]
    public void SetBtrTimerText(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601549D token=0x601549D RVA=0x14AD420");
    }

    [Token(Token = "0x601549E")]
    [Address(RVA = "0x14AD570", Offset = "0x14ABF70", VA = "0x1814AD570")]
    public void ShowBtrTimer([Optional] DateTime dateTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601549E token=0x601549E RVA=0x14AD570");
    }

    [Token(Token = "0x601549F")]
    [Address(RVA = "0x14AD6E0", Offset = "0x14AC0E0", VA = "0x1814AD6E0")]
    public bool FinalExitTimerIsExist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601549F token=0x601549F RVA=0x14AD6E0");
    }

    [Token(Token = "0x60154A0")]
    [Address(RVA = "0x14AD7B0", Offset = "0x14AC1B0", VA = "0x1814AD7B0")]
    public void SetFinalExitZoneConditionText(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154A0 token=0x60154A0 RVA=0x14AD7B0");
    }

    [Token(Token = "0x60154A1")]
    [Address(RVA = "0x14AD840", Offset = "0x14AC240", VA = "0x1814AD840")]
    public void SetFinalExitZoneLockedText(bool locked)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154A1 token=0x60154A1 RVA=0x14AD840");
    }

    [Token(Token = "0x60154A2")]
    [Address(RVA = "0x14AD960", Offset = "0x14AC360", VA = "0x1814AD960")]
    public void ShowEventTimer([Optional] DateTime dateTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154A2 token=0x60154A2 RVA=0x14AD960");
    }

    [Token(Token = "0x60154A3")]
    [Address(RVA = "0x14ADAD0", Offset = "0x14AC4D0", VA = "0x1814ADAD0")]
    private void MyPlayerInBufferZone(MyPlayerInBufferZoneStatusEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154A3 token=0x60154A3 RVA=0x14ADAD0");
    }

    [Token(Token = "0x60154A4")]
    [Address(RVA = "0x14ADB30", Offset = "0x14AC530", VA = "0x1814ADB30")]
    private void MyPlayerInBtrZone(MyPlayerInBtrZoneEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154A4 token=0x60154A4 RVA=0x14ADB30");
    }

    [Token(Token = "0x60154A5")]
    [Address(RVA = "0x14ADC20", Offset = "0x14AC620", VA = "0x1814ADC20")]
    public void SwitchTimers([CanBeNull] string pointName, bool showOnePoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154A5 token=0x60154A5 RVA=0x14ADC20");
    }

    [Token(Token = "0x60154A6")]
    [Address(RVA = "0x14AEE60", Offset = "0x14AD860", VA = "0x1814AEE60")]
    public void ForceUpdateExfiltrationPointsVisitedStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154A6 token=0x60154A6 RVA=0x14AEE60");
    }

    [Token(Token = "0x60154A7")]
    [Address(RVA = "0x14AF1D0", Offset = "0x14ADBD0", VA = "0x1814AF1D0")]
    public void ForceLockedStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154A7 token=0x60154A7 RVA=0x14AF1D0");
    }

    [Token(Token = "0x60154A8")]
    [Address(RVA = "0x14AF4E0", Offset = "0x14ADEE0", VA = "0x1814AF4E0")]
    public void ForceNotVisitedStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154A8 token=0x60154A8 RVA=0x14AF4E0");
    }

    [Token(Token = "0x60154A9")]
    [Address(RVA = "0x14AF750", Offset = "0x14AE150", VA = "0x1814AF750")]
    public void UpdateExfiltrationTimers(
        ExfiltrationPoint point,
        bool availability,
        bool contains,
        bool initial,
        float time,
        EExfiltrationStatus status
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154A9 token=0x60154A9 RVA=0x14AF750");
    }

    [Token(Token = "0x60154AA")]
    [Address(RVA = "0x14AFE20", Offset = "0x14AE820", VA = "0x1814AFE20")]
    public void BlinkPointTimer(string point, Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154AA token=0x60154AA RVA=0x14AFE20");
    }

    [Token(Token = "0x60154AB")]
    [Address(RVA = "0x14B0090", Offset = "0x14AEA90", VA = "0x1814B0090")]
    public void SetMainTimerState(string pointName, EMainTimerState status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154AB token=0x60154AB RVA=0x14B0090");
    }

    [Token(Token = "0x60154AC")]
    [Address(RVA = "0x14B0280", Offset = "0x14AEC80", VA = "0x1814B0280")]
    public void HideRaidTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154AC token=0x60154AC RVA=0x14B0280");
    }

    [Token(Token = "0x60154AD")]
    [Address(RVA = "0x14B02C0", Offset = "0x14AECC0", VA = "0x1814B02C0")]
    public void SetDontHideEvacuationPoints(bool hide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154AD token=0x60154AD RVA=0x14B02C0");
    }

    [Token(Token = "0x60154AE")]
    [Address(RVA = "0x14B02D0", Offset = "0x14AECD0", VA = "0x1814B02D0")]
    public void ShowTimer(bool showExits, bool updateExits = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154AE token=0x60154AE RVA=0x14B02D0");
    }

    [Token(Token = "0x60154AF")]
    [Address(RVA = "0x14B0760", Offset = "0x14AF160", VA = "0x1814B0760")]
    [IteratorStateMachine(typeof(_003CChangeColor_003Ed__81))]
    private IEnumerator ChangeColor(ExitTimerPanel panel, int count, Color color, float delay = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154AF token=0x60154AF RVA=0x14B0760");
    }

    [Token(Token = "0x60154B0")]
    [Address(RVA = "0x14B0890", Offset = "0x14AF290", VA = "0x1814B0890")]
    [IteratorStateMachine(typeof(_003CCo_PullUpPanel_003Ed__82))]
    private IEnumerator Co_PullUpPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154B0 token=0x60154B0 RVA=0x14B0890");
    }

    [Token(Token = "0x60154B1")]
    [Address(RVA = "0x14B0930", Offset = "0x14AF330", VA = "0x1814B0930")]
    [IteratorStateMachine(typeof(_003CCo_PullUpPanelWithTimers_003Ed__83))]
    private IEnumerator Co_PullUpPanelWithTimers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154B1 token=0x60154B1 RVA=0x14B0930");
    }

    [Token(Token = "0x60154B2")]
    [Address(RVA = "0x14B09D0", Offset = "0x14AF3D0", VA = "0x1814B09D0")]
    [IteratorStateMachine(typeof(_003CCo_MovePanel_003Ed__84))]
    private IEnumerator Co_MovePanel(RectTransform panel, Vector3 to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154B2 token=0x60154B2 RVA=0x14B09D0");
    }

    [Token(Token = "0x60154B3")]
    [Address(RVA = "0x14B0AF0", Offset = "0x14AF4F0", VA = "0x1814B0AF0")]
    [IteratorStateMachine(typeof(_003CCo_MovePivot_003Ed__85))]
    private IEnumerator Co_MovePivot(RectTransform panel, Vector2 to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154B3 token=0x60154B3 RVA=0x14B0AF0");
    }

    [Token(Token = "0x60154B4")]
    [Address(RVA = "0x14B0C10", Offset = "0x14AF610", VA = "0x1814B0C10")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154B4 token=0x60154B4 RVA=0x14B0C10");
    }

    [Token(Token = "0x60154B5")]
    [Address(RVA = "0x14B0D00", Offset = "0x14AF700", VA = "0x1814B0D00")]
    public void Reveal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154B5 token=0x60154B5 RVA=0x14B0D00");
    }

    [Token(Token = "0x60154B6")]
    [Address(RVA = "0x14B0DF0", Offset = "0x14AF7F0", VA = "0x1814B0DF0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154B6 token=0x60154B6 RVA=0x14B0DF0");
    }

    [Token(Token = "0x60154B7")]
    [Address(RVA = "0x14B1620", Offset = "0x14B0020", VA = "0x1814B1620")]
    public ExtractionTimersPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154B7 token=0x60154B7 RVA=0x14B1620");
    }

    [Token(Token = "0x60154B8")]
    [Address(RVA = "0x14B1830", Offset = "0x14B0230", VA = "0x1814B1830")]
    [CompilerGenerated]
    private void _003CCo_PullUpPanel_003Eb__82_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154B8 token=0x60154B8 RVA=0x14B1830");
    }

    [Token(Token = "0x60154B9")]
    [Address(RVA = "0x14B1890", Offset = "0x14B0290", VA = "0x1814B1890")]
    [CompilerGenerated]
    private void _003CCo_PullUpPanelWithTimers_003Eb__83_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060154B9 token=0x60154B9 RVA=0x14B1890");
    }
}
