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
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003CD9")]
public abstract class Window<TContext>
    : UIInputNode,
        IPointerDownHandler,
        IEventSystemHandler,
        IPointerUpHandler,
        IPointerClickHandler,
        IBeginDragHandler
    where TContext : WindowContext, new()
{
    [Serializable]
    [Token(Token = "0x2003CDA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013A85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013A86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Predicate<ECommand> _003C_003E9__38_0;

        [Token(Token = "0x6017258")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017258 token=0x6017258 RVA=unavailable");
        }

        [Token(Token = "0x6017259")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017259 token=0x6017259 RVA=unavailable");
        }

        [Token(Token = "0x601725A")]
        internal bool _003CTranslateInput_003Eb__38_0(ECommand command)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601725A token=0x601725A RVA=unavailable");
        }
    }

    [Token(Token = "0x2003CDB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass33_0
    {
        [Token(Token = "0x4013A87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TContext windowContext;

        [Token(Token = "0x4013A88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Window<TContext> _003C_003E4__this;

        [Token(Token = "0x601725B")]
        public _003C_003Ec__DisplayClass33_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601725B token=0x601725B RVA=unavailable");
        }

        [Token(Token = "0x601725C")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601725C token=0x601725C RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003CDC")]
    [CompilerGenerated]
    private struct _003CCloseAsync_003Ed__40 : IAsyncStateMachine
    {
        [Token(Token = "0x4013A89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013A8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013A8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Window<TContext> _003C_003E4__this;

        [Token(Token = "0x4013A8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x601725D")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601725D token=0x601725D RVA=unavailable");
        }

        [Token(Token = "0x601725E")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601725E token=0x601725E RVA=unavailable");
        }
    }

    [Token(Token = "0x4013A7D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private RectTransform _windowTransform;

    [Token(Token = "0x4013A7E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private GameObject _captionPanel;

    [Token(Token = "0x4013A7F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private TextMeshProUGUI _caption;

    [Token(Token = "0x4013A80")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Button _closeButton;

    [Token(Token = "0x4013A81")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private TContext WindowContext__BackingField;

    [Token(Token = "0x4013A82")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected bool Open;

    [Token(Token = "0x4013A83")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private Task<bool> _closeTask;

    [Token(Token = "0x4013A84")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private IDisposable _windowInput;

    [Token(Token = "0x17003AB7")]
    protected TContext WindowContext
    {
        [Token(Token = "0x6017237")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017237 token=0x6017237 RVA=unavailable"); }
        [Token(Token = "0x6017238")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017238 token=0x6017238 RVA=unavailable"); }
    }

    [Token(Token = "0x17003AB8")]
    protected virtual bool IsModal
    {
        [Token(Token = "0x6017239")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017239 token=0x6017239 RVA=unavailable"); }
    }

    [Token(Token = "0x17003AB9")]
    protected virtual UIEventSystem.EWindowPriority InputPriority
    {
        [Token(Token = "0x601723A")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601723A token=0x601723A RVA=unavailable"); }
    }

    [Token(Token = "0x17003ABA")]
    protected virtual bool DragEnabled
    {
        [Token(Token = "0x6017240")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017240 token=0x6017240 RVA=unavailable"); }
    }

    [Token(Token = "0x17003ABB")]
    protected virtual bool ClickPutsOnTop
    {
        [Token(Token = "0x6017241")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017241 token=0x6017241 RVA=unavailable"); }
    }

    [Token(Token = "0x17003ABC")]
    protected virtual bool ShowOnTop
    {
        [Token(Token = "0x6017242")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017242 token=0x6017242 RVA=unavailable"); }
    }

    [Token(Token = "0x17003ABD")]
    protected TextMeshProUGUI Caption
    {
        [Token(Token = "0x6017243")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017243 token=0x6017243 RVA=unavailable"); }
    }

    [Token(Token = "0x17003ABE")]
    protected RectTransform WindowTransform
    {
        [Token(Token = "0x6017244")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017244 token=0x6017244 RVA=unavailable"); }
    }

    [Token(Token = "0x17003ABF")]
    protected Button CloseButton
    {
        [Token(Token = "0x6017245")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017245 token=0x6017245 RVA=unavailable"); }
    }

    [Token(Token = "0x601723B")]
    protected virtual void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601723B token=0x601723B RVA=unavailable");
    }

    [Token(Token = "0x601723C")]
    protected virtual void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601723C token=0x601723C RVA=unavailable");
    }

    [Token(Token = "0x601723D")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601723D token=0x601723D RVA=unavailable");
    }

    [Token(Token = "0x601723E")]
    private void AcquireWindowInput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601723E token=0x601723E RVA=unavailable");
    }

    [Token(Token = "0x601723F")]
    private void ReleaseWindowInput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601723F token=0x601723F RVA=unavailable");
    }

    [Token(Token = "0x6017246")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017246 token=0x6017246 RVA=unavailable");
    }

    [Token(Token = "0x6017247")]
    protected TContext Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017247 token=0x6017247 RVA=unavailable");
    }

    [Token(Token = "0x6017248")]
    protected virtual Task<bool> CloseInterruption()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017248 token=0x6017248 RVA=unavailable");
    }

    [Token(Token = "0x6017249")]
    protected virtual TContext CreateContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017249 token=0x6017249 RVA=unavailable");
    }

    [Token(Token = "0x601724A")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601724A token=0x601724A RVA=unavailable");
    }

    [Token(Token = "0x601724B")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601724B token=0x601724B RVA=unavailable");
    }

    [Token(Token = "0x601724C")]
    protected override void TranslateInput(List<ECommand> commands, ref float[] axes, ref ECursorResult shouldLockCursor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601724C token=0x601724C RVA=unavailable");
    }

    [Token(Token = "0x601724D")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601724D token=0x601724D RVA=unavailable");
    }

    [Token(Token = "0x601724E")]
    [AsyncStateMachine(typeof(Window<>._003CCloseAsync_003Ed__40))]
    private Task CloseAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601724E token=0x601724E RVA=unavailable");
    }

    [Token(Token = "0x601724F")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601724F token=0x601724F RVA=unavailable");
    }

    [Token(Token = "0x6017250")]
    public void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017250 token=0x6017250 RVA=unavailable");
    }

    [Token(Token = "0x6017251")]
    public void OnBeginDrag(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017251 token=0x6017251 RVA=unavailable");
    }

    [Token(Token = "0x6017252")]
    private void UnityEngine_002EEventSystems_002EIPointerDownHandler_002EOnPointerDown(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017252 token=0x6017252 RVA=unavailable");
    }

    [Token(Token = "0x6017253")]
    protected virtual void PointerDownHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017253 token=0x6017253 RVA=unavailable");
    }

    [Token(Token = "0x6017254")]
    private void UnityEngine_002EEventSystems_002EIPointerUpHandler_002EOnPointerUp(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017254 token=0x6017254 RVA=unavailable");
    }

    [Token(Token = "0x6017255")]
    protected virtual void PointerUpHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017255 token=0x6017255 RVA=unavailable");
    }

    [Token(Token = "0x6017256")]
    protected Window()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017256 token=0x6017256 RVA=unavailable");
    }

    [Token(Token = "0x6017257")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__32_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017257 token=0x6017257 RVA=unavailable");
    }
}
