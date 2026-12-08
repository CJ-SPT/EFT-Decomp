// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InputSystem;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.Hideout;

[Token(Token = "0x20025ED")]
public sealed class AreasPanel : UIInputNode, IPointerExitHandler, IEventSystemHandler, IPointerEnterHandler
{
    [Token(Token = "0x20025EE")]
    private sealed class AreasPanelComparer : IComparer<AreaData>
    {
        [Token(Token = "0x400D524")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static readonly Dictionary<EAreaStatus, int> _orderList;

        [Token(Token = "0x400D525")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static readonly AreasPanelComparer Instance;

        [Token(Token = "0x600EE94")]
        [Address(RVA = "0xD6C8E0", Offset = "0xD6B2E0", VA = "0x180D6C8E0", Slot = "4")]
        public int Compare(AreaData x, AreaData y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE94 token=0x600EE94 RVA=0xD6C8E0");
        }

        [Token(Token = "0x600EE95")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public AreasPanelComparer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE95 token=0x600EE95 RVA=0x6C2000");
        }

        [Token(Token = "0x600EE96")]
        [Address(RVA = "0xD6CAB0", Offset = "0xD6B4B0", VA = "0x180D6CAB0")]
        static AreasPanelComparer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE96 token=0x600EE96 RVA=0xD6CAB0");
        }
    }

    [Serializable]
    [Token(Token = "0x20025EF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D526")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D527")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<AreaData, AreaData> _003C_003E9__36_0;

        [Token(Token = "0x600EE97")]
        [Address(RVA = "0xD6CE50", Offset = "0xD6B850", VA = "0x180D6CE50")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE97 token=0x600EE97 RVA=0xD6CE50");
        }

        [Token(Token = "0x600EE98")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE98 token=0x600EE98 RVA=0x6C2000");
        }

        [Token(Token = "0x600EE99")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal AreaData _003COrderAreas_003Eb__36_0(AreaData x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE99 token=0x600EE99 RVA=0x7BF0C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20025F0")]
    [CompilerGenerated]
    private struct _003CFinishShow_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x400D528")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D529")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D52A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AreasPanel _003C_003E4__this;

        [Token(Token = "0x400D52B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public AreaData[] areas;

        [Token(Token = "0x400D52C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool firstStart;

        [Token(Token = "0x400D52D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x31")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EE9A")]
        [Address(RVA = "0xD6CEF0", Offset = "0xD6B8F0", VA = "0x180D6CEF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE9A token=0x600EE9A RVA=0xD6CEF0");
        }

        [Token(Token = "0x600EE9B")]
        [Address(RVA = "0xD6D250", Offset = "0xD6BC50", VA = "0x180D6D250", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE9B token=0x600EE9B RVA=0xD6D250");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20025F1")]
    [CompilerGenerated]
    private struct _003CJumpToAreaPanel_003Ed__33 : IAsyncStateMachine
    {
        [Token(Token = "0x400D52E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D52F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D530")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AreaPanel panel;

        [Token(Token = "0x400D531")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public AreasPanel _003C_003E4__this;

        [Token(Token = "0x400D532")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EE9C")]
        [Address(RVA = "0xD6D2B0", Offset = "0xD6BCB0", VA = "0x180D6D2B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE9C token=0x600EE9C RVA=0xD6D2B0");
        }

        [Token(Token = "0x600EE9D")]
        [Address(RVA = "0xD6D810", Offset = "0xD6C210", VA = "0x180D6D810", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE9D token=0x600EE9D RVA=0xD6D810");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20025F2")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x400D533")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D534")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D535")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public AreasPanel _003C_003E4__this;

        [Token(Token = "0x400D536")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action<AreaPanel> onSelected;

        [Token(Token = "0x400D537")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public AreaData[] areas;

        [Token(Token = "0x400D538")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EE9E")]
        [Address(RVA = "0xD6D870", Offset = "0xD6C270", VA = "0x180D6D870", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE9E token=0x600EE9E RVA=0xD6D870");
        }

        [Token(Token = "0x600EE9F")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE9F token=0x600EE9F RVA=0x9C8840");
        }
    }

    [Token(Token = "0x400D512")]
    private const float SCROLL_STEP = 200f;

    [Token(Token = "0x400D513")]
    private const float SCROLL_SPEED = 0.5f;

    [Token(Token = "0x400D514")]
    private const float MARGIN_OFFSET = 120f;

    [Token(Token = "0x400D515")]
    private const float DELAY_BEFORE_MOVEMENT = 0.3f;

    [Token(Token = "0x400D516")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private AreaPanel _areaPanelTemplate;

    [Token(Token = "0x400D517")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private RectTransform _areaPanelsContainer;

    [Token(Token = "0x400D518")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private AreasScrollRect _scrollView;

    [Token(Token = "0x400D519")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Button _leftButton;

    [Token(Token = "0x400D51A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Button _rightButton;

    [Token(Token = "0x400D51B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private AreaData[] _areas;

    [Token(Token = "0x400D51C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private BindableViewList<AreaData, AreaPanel> _viewList;

    [Token(Token = "0x400D51D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private Action<AreaPanel> _onSelected;

    [Token(Token = "0x400D51E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private AreaPanel _selectedArea;

    [Token(Token = "0x400D51F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private bool _captureCommands;

    [Token(Token = "0x400D520")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC9")]
    private bool _freeScroll;

    [Token(Token = "0x400D521")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCA")]
    private bool _selectedStatus;

    [Token(Token = "0x400D522")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCB")]
    private bool _scrollListenersBound;

    [Token(Token = "0x400D523")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCC")]
    private Vector2 _buttonSize;

    [Token(Token = "0x600EE76")]
    [Address(RVA = "0xD6A690", Offset = "0xD69090", VA = "0x180D6A690")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE76 token=0x600EE76 RVA=0xD6A690");
    }

    [Token(Token = "0x600EE77")]
    [Address(RVA = "0xD6A830", Offset = "0xD69230", VA = "0x180D6A830")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__20))]
    public void Show(AreaData[] areas, Action<AreaPanel> onSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE77 token=0x600EE77 RVA=0xD6A830");
    }

    [Token(Token = "0x600EE78")]
    [Address(RVA = "0xD6AAC0", Offset = "0xD694C0", VA = "0x180D6AAC0")]
    [AsyncStateMachine(typeof(_003CFinishShow_003Ed__21))]
    private Task FinishShow(AreaData[] areas, bool firstStart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE78 token=0x600EE78 RVA=0xD6AAC0");
    }

    [Token(Token = "0x600EE79")]
    [Address(RVA = "0xD6ACE0", Offset = "0xD696E0", VA = "0x180D6ACE0")]
    private static bool SameAreas(AreaData[] left, AreaData[] right)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE79 token=0x600EE79 RVA=0xD6ACE0");
    }

    [Token(Token = "0x600EE7A")]
    [Address(RVA = "0xD6AD50", Offset = "0xD69750", VA = "0x180D6AD50")]
    private void SwitchArea(int direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE7A token=0x600EE7A RVA=0xD6AD50");
    }

    [Token(Token = "0x600EE7B")]
    [Address(RVA = "0xD6B100", Offset = "0xD69B00", VA = "0x180D6B100")]
    public void SelectArea(AreaData area)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE7B token=0x600EE7B RVA=0xD6B100");
    }

    [Token(Token = "0x600EE7C")]
    [Address(RVA = "0xD6B310", Offset = "0xD69D10", VA = "0x180D6B310", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE7C token=0x600EE7C RVA=0xD6B310");
    }

    [Token(Token = "0x600EE7D")]
    [Address(RVA = "0xD6B380", Offset = "0xD69D80", VA = "0x180D6B380")]
    public void SetSelectedStatus(bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE7D token=0x600EE7D RVA=0xD6B380");
    }

    [Token(Token = "0x600EE7E")]
    [Address(RVA = "0xD6B500", Offset = "0xD69F00", VA = "0x180D6B500")]
    private void OnScrollHandler(Vector2 scrollPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE7E token=0x600EE7E RVA=0xD6B500");
    }

    [Token(Token = "0x600EE7F")]
    [Address(RVA = "0xD6B580", Offset = "0xD69F80", VA = "0x180D6B580")]
    public void OnStartDrag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE7F token=0x600EE7F RVA=0xD6B580");
    }

    [Token(Token = "0x600EE80")]
    [Address(RVA = "0xD6B650", Offset = "0xD6A050", VA = "0x180D6B650", Slot = "25")]
    public void OnPointerEnter(PointerEventData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE80 token=0x600EE80 RVA=0xD6B650");
    }

    [Token(Token = "0x600EE81")]
    [Address(RVA = "0xD6B660", Offset = "0xD6A060", VA = "0x180D6B660", Slot = "24")]
    public void OnPointerExit(PointerEventData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE81 token=0x600EE81 RVA=0xD6B660");
    }

    [Token(Token = "0x600EE82")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE82 token=0x600EE82 RVA=0x6C2000");
    }

    [Token(Token = "0x600EE83")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE83 token=0x600EE83 RVA=0x6C36F0");
    }

    [Token(Token = "0x600EE84")]
    [Address(RVA = "0xD6B670", Offset = "0xD6A070", VA = "0x180D6B670")]
    [AsyncStateMachine(typeof(_003CJumpToAreaPanel_003Ed__33))]
    private Task JumpToAreaPanel(AreaPanel panel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE84 token=0x600EE84 RVA=0xD6B670");
    }

    [Token(Token = "0x600EE85")]
    [Address(RVA = "0xD6B870", Offset = "0xD6A270", VA = "0x180D6B870")]
    private float ClampScroll(float normalizedPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE85 token=0x600EE85 RVA=0xD6B870");
    }

    [Token(Token = "0x600EE86")]
    [Address(RVA = "0xD6BA90", Offset = "0xD6A490", VA = "0x180D6BA90")]
    private void DoScroll(float normalizedPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE86 token=0x600EE86 RVA=0xD6BA90");
    }

    [Token(Token = "0x600EE87")]
    [Address(RVA = "0xD6BE00", Offset = "0xD6A800", VA = "0x180D6BE00")]
    private void OrderAreas()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE87 token=0x600EE87 RVA=0xD6BE00");
    }

    [Token(Token = "0x600EE88")]
    [Address(RVA = "0xD6C110", Offset = "0xD6AB10", VA = "0x180D6C110")]
    private bool IsAreasOrderUpToDate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE88 token=0x600EE88 RVA=0xD6C110");
    }

    [Token(Token = "0x600EE89")]
    [Address(RVA = "0xD6C3B0", Offset = "0xD6ADB0", VA = "0x180D6C3B0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE89 token=0x600EE89 RVA=0xD6C3B0");
    }

    [Token(Token = "0x600EE8A")]
    [Address(RVA = "0xD6C430", Offset = "0xD6AE30", VA = "0x180D6C430")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE8A token=0x600EE8A RVA=0xD6C430");
    }

    [Token(Token = "0x600EE8B")]
    [Address(RVA = "0xD6C590", Offset = "0xD6AF90", VA = "0x180D6C590")]
    public AreasPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE8B token=0x600EE8B RVA=0xD6C590");
    }

    [Token(Token = "0x600EE8C")]
    [Address(RVA = "0xD6C5A0", Offset = "0xD6AFA0", VA = "0x180D6C5A0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__19_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE8C token=0x600EE8C RVA=0xD6C5A0");
    }

    [Token(Token = "0x600EE8D")]
    [Address(RVA = "0xD6C5B0", Offset = "0xD6AFB0", VA = "0x180D6C5B0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__19_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE8D token=0x600EE8D RVA=0xD6C5B0");
    }

    [Token(Token = "0x600EE8E")]
    [Address(RVA = "0xD6C5C0", Offset = "0xD6AFC0", VA = "0x180D6C5C0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__20_0(AreaData item, AreaPanel view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE8E token=0x600EE8E RVA=0xD6C5C0");
    }

    [Token(Token = "0x600EE8F")]
    [Address(RVA = "0xD6C700", Offset = "0xD6B100", VA = "0x180D6C700")]
    [CompilerGenerated]
    private void _003CShow_003Eb__20_3(AreaPanel panel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE8F token=0x600EE8F RVA=0xD6C700");
    }

    [Token(Token = "0x600EE90")]
    [Address(RVA = "0xD6C720", Offset = "0xD6B120", VA = "0x180D6C720")]
    [CompilerGenerated]
    private void _003CShow_003Eb__20_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE90 token=0x600EE90 RVA=0xD6C720");
    }

    [Token(Token = "0x600EE91")]
    [Address(RVA = "0xD6C800", Offset = "0xD6B200", VA = "0x180D6C800")]
    [CompilerGenerated]
    private void _003CShow_003Eb__20_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE91 token=0x600EE91 RVA=0xD6C800");
    }

    [Token(Token = "0x600EE92")]
    [Address(RVA = "0xD6C8D0", Offset = "0xD6B2D0", VA = "0x180D6C8D0")]
    [CompilerGenerated]
    private void _003CDoScroll_003Eb__35_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE92 token=0x600EE92 RVA=0xD6C8D0");
    }

    [Token(Token = "0x600EE93")]
    [Address(RVA = "0xD6C8D0", Offset = "0xD6B2D0", VA = "0x180D6C8D0")]
    [CompilerGenerated]
    private void _003CDoScroll_003Eb__35_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EE93 token=0x600EE93 RVA=0xD6C8D0");
    }
}
