// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.AnimationSequencePlayer;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x200343C")]
public sealed class MediaAnimationController : ITraderAnimationController, IDisposable
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200343D")]
    [CompilerGenerated]
    private struct _003CExecuteDialogOption_003Ed__30 : IAsyncStateMachine
    {
        [Token(Token = "0x4010B50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010B51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010B52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CombinedAnimationData animationData;

        [Token(Token = "0x4010B53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MediaAnimationController _003C_003E4__this;

        [Token(Token = "0x4010B54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6013D0B")]
        [Address(RVA = "0x12A18D0", Offset = "0x12A02D0", VA = "0x1812A18D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D0B token=0x6013D0B RVA=0x12A18D0");
        }

        [Token(Token = "0x6013D0C")]
        [Address(RVA = "0x12A1D50", Offset = "0x12A0750", VA = "0x1812A1D50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D0C token=0x6013D0C RVA=0x12A1D50");
        }
    }

    [Token(Token = "0x4010B44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<string> m_OnSpriteChanged;

    [Token(Token = "0x4010B45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<string> m_OnMusicChanged;

    [Token(Token = "0x4010B46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<string> m_OnSoundChanged;

    [Token(Token = "0x4010B47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action m_OnSkipTypeWriter;

    [Token(Token = "0x4010B48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<string> m_OnStartTypeWriter;

    [Token(Token = "0x4010B49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action m_OnCompleteTypeWriter;

    [Token(Token = "0x4010B4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly ClientDialogController ClientDialogController__BackingField;

    [Token(Token = "0x4010B4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private TaskCompletionSource<bool> _typeWriterCompletionSource;

    [Token(Token = "0x4010B4C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly IImageLoader _imageLoader;

    [Token(Token = "0x4010B4D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly Dictionary<MongoID, bool> _initializedDialogs;

    [Token(Token = "0x4010B4E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private bool _disposed;

    [Token(Token = "0x4010B4F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly ClientDialogController _clientDialogController;

    [Token(Token = "0x170033EB")]
    public NPCObject Animator
    {
        [Token(Token = "0x6013D04")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "5")]
        get
        {
            // Reimplemented token=0x06013D04 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170033EC")]
    public ClientDialogController ClientDialogController
    {
        [Token(Token = "0x6013D05")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013D05 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ClientDialogController__BackingField;
        }
    }

    [Token(Token = "0x140003E7")]
    public event Action<string> OnSpriteChanged
    {
        [Token(Token = "0x6013CF8")]
        [Address(RVA = "0x12A0680", Offset = "0x129F080", VA = "0x1812A0680")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CF8 token=0x6013CF8 RVA=0x12A0680"); }
        [Token(Token = "0x6013CF9")]
        [Address(RVA = "0x12A0790", Offset = "0x129F190", VA = "0x1812A0790")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CF9 token=0x6013CF9 RVA=0x12A0790"); }
    }

    [Token(Token = "0x140003E8")]
    public event Action<string> OnMusicChanged
    {
        [Token(Token = "0x6013CFA")]
        [Address(RVA = "0x12A08A0", Offset = "0x129F2A0", VA = "0x1812A08A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CFA token=0x6013CFA RVA=0x12A08A0"); }
        [Token(Token = "0x6013CFB")]
        [Address(RVA = "0x12A09B0", Offset = "0x129F3B0", VA = "0x1812A09B0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CFB token=0x6013CFB RVA=0x12A09B0"); }
    }

    [Token(Token = "0x140003E9")]
    public event Action<string> OnSoundChanged
    {
        [Token(Token = "0x6013CFC")]
        [Address(RVA = "0x12A0AC0", Offset = "0x129F4C0", VA = "0x1812A0AC0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CFC token=0x6013CFC RVA=0x12A0AC0"); }
        [Token(Token = "0x6013CFD")]
        [Address(RVA = "0x12A0BD0", Offset = "0x129F5D0", VA = "0x1812A0BD0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CFD token=0x6013CFD RVA=0x12A0BD0"); }
    }

    [Token(Token = "0x140003EA")]
    public event Action OnSkipTypeWriter
    {
        [Token(Token = "0x6013CFE")]
        [Address(RVA = "0x12A0CE0", Offset = "0x129F6E0", VA = "0x1812A0CE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CFE token=0x6013CFE RVA=0x12A0CE0"); }
        [Token(Token = "0x6013CFF")]
        [Address(RVA = "0x12A0DD0", Offset = "0x129F7D0", VA = "0x1812A0DD0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CFF token=0x6013CFF RVA=0x12A0DD0"); }
    }

    [Token(Token = "0x140003EB")]
    public event Action<string> OnStartTypeWriter
    {
        [Token(Token = "0x6013D00")]
        [Address(RVA = "0x12A0EC0", Offset = "0x129F8C0", VA = "0x1812A0EC0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D00 token=0x6013D00 RVA=0x12A0EC0"); }
        [Token(Token = "0x6013D01")]
        [Address(RVA = "0x12A0FD0", Offset = "0x129F9D0", VA = "0x1812A0FD0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D01 token=0x6013D01 RVA=0x12A0FD0"); }
    }

    [Token(Token = "0x140003EC")]
    public event Action OnCompleteTypeWriter
    {
        [Token(Token = "0x6013D02")]
        [Address(RVA = "0x12A10E0", Offset = "0x129FAE0", VA = "0x1812A10E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D02 token=0x6013D02 RVA=0x12A10E0"); }
        [Token(Token = "0x6013D03")]
        [Address(RVA = "0x12A11D0", Offset = "0x129FBD0", VA = "0x1812A11D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D03 token=0x6013D03 RVA=0x12A11D0"); }
    }

    [Token(Token = "0x6013CF7")]
    [Address(RVA = "0x12A0460", Offset = "0x129EE60", VA = "0x1812A0460")]
    public MediaAnimationController(ClientDialogController clientDialogController, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013CF7 token=0x6013CF7 RVA=0x12A0460");
    }

    [Token(Token = "0x6013D06")]
    [Address(RVA = "0x12A12C0", Offset = "0x129FCC0", VA = "0x1812A12C0")]
    private void OnDialogChanged(BaseTraderDialog newDialog)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D06 token=0x6013D06 RVA=0x12A12C0");
    }

    [Token(Token = "0x6013D07")]
    [Address(RVA = "0x12A14C0", Offset = "0x129FEC0", VA = "0x1812A14C0", Slot = "4")]
    [AsyncStateMachine(typeof(_003CExecuteDialogOption_003Ed__30))]
    public Task ExecuteDialogOption(CombinedAnimationData animationData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D07 token=0x6013D07 RVA=0x12A14C0");
    }

    [Token(Token = "0x6013D08")]
    [Address(RVA = "0xEB1020", Offset = "0xEAFA20", VA = "0x180EB1020", Slot = "7")]
    public void SkipAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D08 token=0x6013D08 RVA=0xEB1020");
    }

    [Token(Token = "0x6013D09")]
    [Address(RVA = "0x12A16C0", Offset = "0x12A00C0", VA = "0x1812A16C0")]
    public void CompleteTypeWriter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D09 token=0x6013D09 RVA=0x12A16C0");
    }

    [Token(Token = "0x6013D0A")]
    [Address(RVA = "0x12A17A0", Offset = "0x12A01A0", VA = "0x1812A17A0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D0A token=0x6013D0A RVA=0x12A17A0");
    }
}
