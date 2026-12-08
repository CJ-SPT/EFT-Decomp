// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x20033EE")]
public abstract class BaseTraderDialog : IDisposable
{
    [Token(Token = "0x20033EF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0
    {
        [Token(Token = "0x4010A4A")]
        [FieldOffset(Offset = "0x10")]
        public BaseTraderDialogLine line;

        [Token(Token = "0x4010A4B")]
        [FieldOffset(Offset = "0x18")]
        public BaseTraderDialog _003C_003E4__this;

        [Token(Token = "0x6013B3F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B3F token=0x6013B3F RVA=0x6C2000");
        }

        [Token(Token = "0x6013B40")]
        [Address(RVA = "0x128CF10", Offset = "0x128B910", VA = "0x18128CF10")]
        internal void _003CInitLine_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B40 token=0x6013B40 RVA=0x128CF10");
        }

        [Token(Token = "0x6013B41")]
        [Address(RVA = "0xCDA060", Offset = "0xCD8A60", VA = "0x180CDA060")]
        internal void _003CInitLine_003Eg__RedrawDialog_007C1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B41 token=0x6013B41 RVA=0xCDA060");
        }
    }

    [Token(Token = "0x4010A42")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<BaseTraderDialogLine> m_OnExecuteLine;

    [Token(Token = "0x4010A43")]
    [FieldOffset(Offset = "0x18")]
    public readonly IDialogContext Context;

    [Token(Token = "0x4010A44")]
    [FieldOffset(Offset = "0x20")]
    public readonly TraderDialogTemplate Template;

    [Token(Token = "0x4010A45")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool IsBlocked__BackingField;

    [Token(Token = "0x4010A46")]
    [FieldOffset(Offset = "0x30")]
    protected readonly CompositeDisposable Disposable;

    [Token(Token = "0x4010A47")]
    [FieldOffset(Offset = "0x38")]
    protected MongoID lastGeneratedLineId;

    [Token(Token = "0x4010A48")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private IEnumerable<BaseTraderDialogLine> Lines__BackingField;

    [Token(Token = "0x4010A49")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private EDialogSide DialogSide__BackingField;

    [Token(Token = "0x17003362")]
    public bool IsBlocked
    {
        [Token(Token = "0x6013B31")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013B31 nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsBlocked__BackingField;
        }
        [Token(Token = "0x6013B32")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013B32 nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsBlocked__BackingField = value;
        }
    }

    [Token(Token = "0x17003363")]
    public MongoID Id
    {
        [Token(Token = "0x6013B33")]
        [Address(RVA = "0x128C6B0", Offset = "0x128B0B0", VA = "0x18128C6B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B33 token=0x6013B33 RVA=0x128C6B0"); }
    }

    [Token(Token = "0x17003364")]
    public IEnumerable<BaseTraderDialogLine> Lines
    {
        [Token(Token = "0x6013B34")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013B34 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Lines__BackingField;
        }
        [Token(Token = "0x6013B35")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B35 token=0x6013B35 RVA=0x7226F0"); }
    }

    [Token(Token = "0x17003365")]
    public EDialogSide DialogSide
    {
        [Token(Token = "0x6013B36")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013B36 nativeRVA=0xCB3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DialogSide__BackingField;
        }
        [Token(Token = "0x6013B37")]
        [Address(RVA = "0xCC40B0", Offset = "0xCC2AB0", VA = "0x180CC40B0")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06013B37 nativeRVA=0xCC40B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DialogSide__BackingField = value;
        }
    }

    [Token(Token = "0x140003E4")]
    public event Action<BaseTraderDialogLine> OnExecuteLine
    {
        [Token(Token = "0x6013B2F")]
        [Address(RVA = "0x128C490", Offset = "0x128AE90", VA = "0x18128C490")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B2F token=0x6013B2F RVA=0x128C490"); }
        [Token(Token = "0x6013B30")]
        [Address(RVA = "0x128C5A0", Offset = "0x128AFA0", VA = "0x18128C5A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B30 token=0x6013B30 RVA=0x128C5A0"); }
    }

    [Token(Token = "0x6013B2E")]
    [Address(RVA = "0x128C270", Offset = "0x128AC70", VA = "0x18128C270")]
    protected BaseTraderDialog(IDialogContext context, TraderDialogTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B2E token=0x6013B2E RVA=0x128C270");
    }

    [Token(Token = "0x6013B38")]
    [Address(RVA = "0x128C6E0", Offset = "0x128B0E0", VA = "0x18128C6E0")]
    protected void Init(IEnumerable<BaseTraderDialogLine> lines)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B38 token=0x6013B38 RVA=0x128C6E0");
    }

    [Token(Token = "0x6013B39")]
    [Address(RVA = "0x128CAA0", Offset = "0x128B4A0", VA = "0x18128CAA0")]
    private void OnBlockDialog(bool isBlocked)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B39 token=0x6013B39 RVA=0x128CAA0");
    }

    [Token(Token = "0x6013B3A")]
    [Address(RVA = "0x128CAB0", Offset = "0x128B4B0", VA = "0x18128CAB0")]
    private void InitLine(BaseTraderDialogLine line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B3A token=0x6013B3A RVA=0x128CAB0");
    }

    [Token(Token = "0x6013B3B")]
    [Address(RVA = "0x8E3730", Offset = "0x8E2130", VA = "0x1808E3730")]
    private void ChangeDialogHandler(BaseTraderDialogLine line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B3B token=0x6013B3B RVA=0x8E3730");
    }

    [Token(Token = "0x6013B3C")]
    [Address(RVA = "0x128CD40", Offset = "0x128B740", VA = "0x18128CD40")]
    public bool ExecuteLineByIndex(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B3C token=0x6013B3C RVA=0x128CD40");
    }

    [Token(Token = "0x6013B3D")]
    [Address(RVA = "0xCA6770", Offset = "0xCA5170", VA = "0x180CA6770", Slot = "5")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B3D token=0x6013B3D RVA=0xCA6770");
    }

    [Token(Token = "0x6013B3E")]
    [Address(RVA = "0x128CE60", Offset = "0x128B860", VA = "0x18128CE60")]
    [CompilerGenerated]
    private void _003CInit_003Eb__22_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013B3E token=0x6013B3E RVA=0x128CE60");
    }
}
