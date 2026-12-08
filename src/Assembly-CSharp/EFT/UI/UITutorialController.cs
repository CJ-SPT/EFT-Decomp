// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InputSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003C37")]
public class UITutorialController : UIInputNode
{
    [Token(Token = "0x2003C38")]
    public class UITutorialData
    {
        [Token(Token = "0x401379D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public List<UITutorialStepData> Steps;

        [Token(Token = "0x401379E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string PrefsKey;

        [Token(Token = "0x6016E76")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public UITutorialData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E76 token=0x6016E76 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2003C39")]
    public class UITutorialStepData
    {
        [Token(Token = "0x401379F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string MainText;

        [Token(Token = "0x40137A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string CompletionText;

        [Token(Token = "0x40137A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RectTransform Target;

        [Token(Token = "0x40137A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EUITutorialInteractionType Interaction;

        [Token(Token = "0x40137A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public UITutorialFocusArea FocusArea;

        [Token(Token = "0x40137A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public UITutorialHintAnchor HintAnchor;

        [Token(Token = "0x17003A44")]
        public bool IsWaitingAreaClick
        {
            [Token(Token = "0x6016E77")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
            get
            {
                // Reimplemented token=0x06016E77 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003A45")]
        public bool IsWaitingShadowClick
        {
            [Token(Token = "0x6016E78")]
            [Address(RVA = "0x1740080", Offset = "0x173EA80", VA = "0x181740080")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E78 token=0x6016E78 RVA=0x1740080"); }
        }

        [Token(Token = "0x6016E79")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
        public bool IsWaitingCommand(ECommand command)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E79 token=0x6016E79 RVA=0x6C3680");
        }

        [Token(Token = "0x6016E7A")]
        [Address(RVA = "0x1740080", Offset = "0x173EA80", VA = "0x181740080")]
        public bool IsWaitingKey(KeyCode key)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E7A token=0x6016E7A RVA=0x1740080");
        }

        [Token(Token = "0x6016E7B")]
        [Address(RVA = "0x1740090", Offset = "0x173EA90", VA = "0x181740090", Slot = "4")]
        public virtual void ShowHint(UITutorialControllerHint hint, string indexText)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E7B token=0x6016E7B RVA=0x1740090");
        }

        [Token(Token = "0x6016E7C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        public virtual void OnStart()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E7C token=0x6016E7C RVA=0x6C2000");
        }

        [Token(Token = "0x6016E7D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
        public virtual void OnComplete()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E7D token=0x6016E7D RVA=0x6C2000");
        }

        [Token(Token = "0x6016E7E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public UITutorialStepData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E7E token=0x6016E7E RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2003C3A")]
    public class ForceShowTooltipUITutorialStepData : UITutorialStepData
    {
        [Token(Token = "0x40137A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Vector2 TooltipPos;

        [Token(Token = "0x40137A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public string TooltipText;

        [Token(Token = "0x40137A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private Canvas _tooltipCanvas;

        [Token(Token = "0x6016E7F")]
        [Address(RVA = "0x1740220", Offset = "0x173EC20", VA = "0x181740220", Slot = "5")]
        public override void OnStart()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E7F token=0x6016E7F RVA=0x1740220");
        }

        [Token(Token = "0x6016E80")]
        [Address(RVA = "0x1740410", Offset = "0x173EE10", VA = "0x181740410", Slot = "6")]
        public override void OnComplete()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E80 token=0x6016E80 RVA=0x1740410");
        }

        [Token(Token = "0x6016E81")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ForceShowTooltipUITutorialStepData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E81 token=0x6016E81 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2003C3B")]
    public class FinalInfoUITutorialData : UITutorialStepData
    {
        [Token(Token = "0x6016E82")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
        public override void ShowHint(UITutorialControllerHint hint, string indexText)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E82 token=0x6016E82 RVA=0x6C2000");
        }

        [Token(Token = "0x6016E83")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FinalInfoUITutorialData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E83 token=0x6016E83 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2003C3C")]
    public enum EUITutorialInteractionType
    {
        [Token(Token = "0x40137A9")]
        AnyKey,

        [Token(Token = "0x40137AA")]
        AreaClick,
    }

    [Token(Token = "0x2003C3D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003C3E")]
        private struct _003C_003CStartNextStep_003Eg__AddCanvasDelayed_007C0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x40137AD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x40137AE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x40137AF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass18_0 _003C_003E4__this;

            [Token(Token = "0x40137B0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

            [Token(Token = "0x6016E86")]
            [Address(RVA = "0x17406C0", Offset = "0x173F0C0", VA = "0x1817406C0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E86 token=0x6016E86 RVA=0x17406C0");
            }

            [Token(Token = "0x6016E87")]
            [Address(RVA = "0x1740AF0", Offset = "0x173F4F0", VA = "0x181740AF0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E87 token=0x6016E87 RVA=0x1740AF0");
            }
        }

        [Token(Token = "0x40137AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public UITutorialStepData step;

        [Token(Token = "0x40137AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public UITutorialController _003C_003E4__this;

        [Token(Token = "0x6016E84")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E84 token=0x6016E84 RVA=0x6C2000");
        }

        [Token(Token = "0x6016E85")]
        [Address(RVA = "0x1740510", Offset = "0x173EF10", VA = "0x181740510")]
        [AsyncStateMachine(typeof(_003C_003CStartNextStep_003Eg__AddCanvasDelayed_007C0_003Ed))]
        internal Task _003CStartNextStep_003Eg__AddCanvasDelayed_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E85 token=0x6016E85 RVA=0x1740510");
        }
    }

    [Token(Token = "0x4013795")]
    private const double MIN_DELAY = 500.0;

    [Token(Token = "0x4013796")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private UITutorialControllerHint _hintView;

    [Token(Token = "0x4013797")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private UITutorialFocusArea _commonFocusArea;

    [Token(Token = "0x4013798")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private UITutorialData _currentData;

    [Token(Token = "0x4013799")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private int _currentStepId;

    [Token(Token = "0x401379A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private TaskCompletionSource _completionSource;

    [Token(Token = "0x401379B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private DateTime _stepStartTime;

    [Token(Token = "0x401379C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private List<Canvas> _stepHighlightCanvas;

    [Token(Token = "0x17003A43")]
    private UITutorialStepData CurrentStep
    {
        [Token(Token = "0x6016E68")]
        [Address(RVA = "0x173E7B0", Offset = "0x173D1B0", VA = "0x18173E7B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E68 token=0x6016E68 RVA=0x173E7B0"); }
    }

    [Token(Token = "0x6016E69")]
    [Address(RVA = "0x173E830", Offset = "0x173D230", VA = "0x18173E830")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E69 token=0x6016E69 RVA=0x173E830");
    }

    [Token(Token = "0x6016E6A")]
    [Address(RVA = "0x173E910", Offset = "0x173D310", VA = "0x18173E910")]
    public Task Show(UITutorialData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E6A token=0x6016E6A RVA=0x173E910");
    }

    [Token(Token = "0x6016E6B")]
    [Address(RVA = "0x173EAA0", Offset = "0x173D4A0", VA = "0x18173EAA0")]
    private bool TryGetCurrentStep(out UITutorialStepData step)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E6B token=0x6016E6B RVA=0x173EAA0");
    }

    [Token(Token = "0x6016E6C")]
    [Address(RVA = "0x173EBD0", Offset = "0x173D5D0", VA = "0x18173EBD0")]
    private void StartNextStep()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E6C token=0x6016E6C RVA=0x173EBD0");
    }

    [Token(Token = "0x6016E6D")]
    [Address(RVA = "0x173F490", Offset = "0x173DE90", VA = "0x18173F490")]
    private void CompleteStep()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E6D token=0x6016E6D RVA=0x173F490");
    }

    [Token(Token = "0x6016E6E")]
    [Address(RVA = "0x173FC30", Offset = "0x173E630", VA = "0x18173FC30")]
    private void MainClick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E6E token=0x6016E6E RVA=0x173FC30");
    }

    [Token(Token = "0x6016E6F")]
    [Address(RVA = "0x173FC80", Offset = "0x173E680", VA = "0x18173FC80")]
    private void ShadowClick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E6F token=0x6016E6F RVA=0x173FC80");
    }

    [Token(Token = "0x6016E70")]
    [Address(RVA = "0x173FCD0", Offset = "0x173E6D0", VA = "0x18173FCD0")]
    private void CompleteTutorial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E70 token=0x6016E70 RVA=0x173FCD0");
    }

    [Token(Token = "0x6016E71")]
    [Address(RVA = "0x173FE10", Offset = "0x173E810", VA = "0x18173FE10", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E71 token=0x6016E71 RVA=0x173FE10");
    }

    [Token(Token = "0x6016E72")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E72 token=0x6016E72 RVA=0x6C2000");
    }

    [Token(Token = "0x6016E73")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E73 token=0x6016E73 RVA=0x6C36F0");
    }

    [Token(Token = "0x6016E74")]
    [Address(RVA = "0x173FE50", Offset = "0x173E850", VA = "0x18173FE50")]
    private void OnGUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E74 token=0x6016E74 RVA=0x173FE50");
    }

    [Token(Token = "0x6016E75")]
    [Address(RVA = "0x173FFB0", Offset = "0x173E9B0", VA = "0x18173FFB0")]
    public UITutorialController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016E75 token=0x6016E75 RVA=0x173FFB0");
    }
}
