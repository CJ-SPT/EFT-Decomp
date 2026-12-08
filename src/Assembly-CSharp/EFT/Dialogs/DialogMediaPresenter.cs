// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cinemachine;
using EFT.AnimationSequencePlayer;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x200345D")]
public abstract class DialogMediaPresenter : UIElement, ITraderAnimationController
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200345E")]
    [CompilerGenerated]
    private struct _003CAwaitSubtitles_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x4010BEE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010BEF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010BF0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DialogMediaPresenter _003C_003E4__this;

        [Token(Token = "0x4010BF1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public List<SubtitleParams> subtitleData;

        [Token(Token = "0x4010BF2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6013D9C")]
        [Address(RVA = "0x12B1670", Offset = "0x12B0070", VA = "0x1812B1670", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D9C token=0x6013D9C RVA=0x12B1670");
        }

        [Token(Token = "0x6013D9D")]
        [Address(RVA = "0x12B1980", Offset = "0x12B0380", VA = "0x1812B1980", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D9D token=0x6013D9D RVA=0x12B1980");
        }
    }

    [Token(Token = "0x4010BE7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    protected bool _questAccepted;

    [Token(Token = "0x4010BE8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x71")]
    protected bool _alwaysDisplay;

    [Token(Token = "0x4010BE9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    protected LipSyncDictionary _lipSyncDictionary;

    [Token(Token = "0x4010BEA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private CinemachineVirtualCamera _dialogueCamera;

    [Token(Token = "0x4010BEB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x4010BEC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private readonly NPCObject Animator__BackingField;

    [Token(Token = "0x4010BED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private ClientDialogController ClientDialogController__BackingField;

    [Token(Token = "0x170033FD")]
    public NPCObject Animator
    {
        [Token(Token = "0x6013D94")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013D94 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Animator__BackingField;
        }
    }

    [Token(Token = "0x170033FE")]
    public ClientDialogController ClientDialogController
    {
        [Token(Token = "0x6013D95")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40", Slot = "21")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013D95 nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ClientDialogController__BackingField;
        }
        [Token(Token = "0x6013D96")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D96 token=0x6013D96 RVA=0x722AA0"); }
    }

    [Token(Token = "0x6013D8D")]
    [Address(RVA = "0x12B0E20", Offset = "0x12AF820", VA = "0x1812B0E20", Slot = "23")]
    public virtual void Show(
        ClientDialogController dialogController,
        CinemachineVirtualCamera dialogueCamera,
        LipSyncDictionary lipSyncDictionary
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D8D token=0x6013D8D RVA=0x12B0E20");
    }

    [Token(Token = "0x6013D8E")]
    [Address(RVA = "0x12B11C0", Offset = "0x12AFBC0", VA = "0x1812B11C0")]
    public void Init(bool alwaysDisplay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D8E token=0x6013D8E RVA=0x12B11C0");
    }

    [Token(Token = "0x6013D8F")]
    public abstract void ShowPreview();

    [Token(Token = "0x6013D90")]
    [Address(RVA = "0x12B11D0", Offset = "0x12AFBD0", VA = "0x1812B11D0")]
    private void ActionFinishedHandler(DialogAction action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D90 token=0x6013D90 RVA=0x12B11D0");
    }

    [Token(Token = "0x6013D91")]
    [Address(RVA = "0x12B1250", Offset = "0x12AFC50", VA = "0x1812B1250", Slot = "25")]
    protected virtual void HandleQuitAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D91 token=0x6013D91 RVA=0x12B1250");
    }

    [Token(Token = "0x6013D92")]
    [Address(RVA = "0x12B1340", Offset = "0x12AFD40", VA = "0x1812B1340", Slot = "26")]
    protected virtual void HandleAcceptQuestAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D92 token=0x6013D92 RVA=0x12B1340");
    }

    [Token(Token = "0x6013D93")]
    [Address(RVA = "0x12B1350", Offset = "0x12AFD50", VA = "0x1812B1350")]
    [AsyncStateMachine(typeof(_003CAwaitSubtitles_003Ed__11))]
    protected Task AwaitSubtitles(List<SubtitleParams> subtitleData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D93 token=0x6013D93 RVA=0x12B1350");
    }

    [Token(Token = "0x6013D97")]
    public abstract Task ExecuteDialogOption(CombinedAnimationData animationData);

    [Token(Token = "0x6013D98")]
    [Address(RVA = "0x12B1550", Offset = "0x12AFF50", VA = "0x1812B1550", Slot = "22")]
    public void SkipAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D98 token=0x6013D98 RVA=0x12B1550");
    }

    [Token(Token = "0x6013D99")]
    [Address(RVA = "0x12B15B0", Offset = "0x12AFFB0", VA = "0x1812B15B0", Slot = "28")]
    public virtual void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D99 token=0x6013D99 RVA=0x12B15B0");
    }

    [Token(Token = "0x6013D9A")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    protected DialogMediaPresenter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D9A token=0x6013D9A RVA=0xBD6320");
    }

    [Token(Token = "0x6013D9B")]
    [Address(RVA = "0x12B15D0", Offset = "0x12AFFD0", VA = "0x1812B15D0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__5_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D9B token=0x6013D9B RVA=0x12B15D0");
    }
}
