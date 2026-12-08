// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.AnimationSequencePlayer;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Dialogs;

[Token(Token = "0x2003403")]
public abstract class BaseTraderDialogLine
{
    [Token(Token = "0x4010A9C")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action m_OnRedrawDialog;

    [Token(Token = "0x4010A9D")]
    [FieldOffset(Offset = "0x18")]
    public bool IsActiveAndInteractive;

    [Token(Token = "0x4010A9E")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly IDialogContext Context__BackingField;

    [Token(Token = "0x4010A9F")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly DialogLineTemplate Template__BackingField;

    [Token(Token = "0x17003379")]
    protected IDialogContext Context
    {
        [Token(Token = "0x6013BC2")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013BC2 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Context__BackingField;
        }
    }

    [Token(Token = "0x1700337A")]
    public DialogLineTemplate Template
    {
        [Token(Token = "0x6013BC3")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013BC3 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Template__BackingField;
        }
    }

    [Token(Token = "0x1700337B")]
    public virtual IReadOnlyList<DialogAction> Actions
    {
        [Token(Token = "0x6013BC4")]
        [Address(RVA = "0x1295AB0", Offset = "0x12944B0", VA = "0x181295AB0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BC4 token=0x6013BC4 RVA=0x1295AB0"); }
    }

    [Token(Token = "0x1700337C")]
    public CombinedAnimationData AnimationData
    {
        [Token(Token = "0x6013BC5")]
        [Address(RVA = "0x1295AD0", Offset = "0x12944D0", VA = "0x181295AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BC5 token=0x6013BC5 RVA=0x1295AD0"); }
    }

    [Token(Token = "0x1700337D")]
    protected virtual DialogLineTemplate.EDialogLineIconType IconType
    {
        [Token(Token = "0x6013BC6")]
        [Address(RVA = "0x1295AF0", Offset = "0x12944F0", VA = "0x181295AF0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BC6 token=0x6013BC6 RVA=0x1295AF0"); }
    }

    [Token(Token = "0x1700337E")]
    public EDialogSide DialogSide
    {
        [Token(Token = "0x6013BC7")]
        [Address(RVA = "0x1295B10", Offset = "0x1294510", VA = "0x181295B10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BC7 token=0x6013BC7 RVA=0x1295B10"); }
    }

    [Token(Token = "0x1700337F")]
    public string SpeakerName
    {
        [Token(Token = "0x6013BC8")]
        [Address(RVA = "0x1295B30", Offset = "0x1294530", VA = "0x181295B30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BC8 token=0x6013BC8 RVA=0x1295B30"); }
    }

    [Token(Token = "0x17003380")]
    public abstract DialogLineTextConstructor LineTextConstructor
    {
        [Token(Token = "0x6013BC9")]
        get;
    }

    [Token(Token = "0x17003381")]
    public Sprite Icon
    {
        [Token(Token = "0x6013BCA")]
        [Address(RVA = "0x1295CD0", Offset = "0x12946D0", VA = "0x181295CD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BCA token=0x6013BCA RVA=0x1295CD0"); }
    }

    [Token(Token = "0x140003E5")]
    public event Action OnRedrawDialog
    {
        [Token(Token = "0x6013BC0")]
        [Address(RVA = "0x12958D0", Offset = "0x12942D0", VA = "0x1812958D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BC0 token=0x6013BC0 RVA=0x12958D0"); }
        [Token(Token = "0x6013BC1")]
        [Address(RVA = "0x12959C0", Offset = "0x12943C0", VA = "0x1812959C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BC1 token=0x6013BC1 RVA=0x12959C0"); }
    }

    [Token(Token = "0x6013BBF")]
    [Address(RVA = "0x1295810", Offset = "0x1294210", VA = "0x181295810")]
    protected BaseTraderDialogLine(DialogLineTemplate template, IDialogContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BBF token=0x6013BBF RVA=0x1295810");
    }

    [Token(Token = "0x6013BCB")]
    [Address(RVA = "0xE97980", Offset = "0xE96380", VA = "0x180E97980")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BCB token=0x6013BCB RVA=0xE97980");
    }

    [Token(Token = "0x6013BCC")]
    [Address(RVA = "0x8F63A0", Offset = "0x8F4DA0", VA = "0x1808F63A0", Slot = "7")]
    protected virtual void ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013BCC token=0x6013BCC RVA=0x8F63A0");
    }
}
