// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x200341F")]
public sealed class DialogEmbedQuestDialogAction : DialogQuestAction
{
    [Token(Token = "0x4010AD6")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private MongoID? TargetDialogId__BackingField;

    [Token(Token = "0x170033B5")]
    public MongoID? TargetDialogId
    {
        [Token(Token = "0x6013C4B")]
        [Address(RVA = "0x1299B30", Offset = "0x1298530", VA = "0x181299B30")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C4B token=0x6013C4B RVA=0x1299B30"); }
        [Token(Token = "0x6013C4C")]
        [Address(RVA = "0x1299B50", Offset = "0x1298550", VA = "0x181299B50")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C4C token=0x6013C4C RVA=0x1299B50"); }
    }

    [Token(Token = "0x170033B6")]
    public override EActionType Type
    {
        [Token(Token = "0x6013C4D")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C4D token=0x6013C4D RVA=0xB5BC10"); }
    }

    [Token(Token = "0x170033B7")]
    public override bool Queued
    {
        [Token(Token = "0x6013C4E")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x06013C4E nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6013C49")]
    [Address(RVA = "0x1298800", Offset = "0x1297200", VA = "0x181298800")]
    public DialogEmbedQuestDialogAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C49 token=0x6013C49 RVA=0x1298800");
    }

    [Token(Token = "0x6013C4A")]
    [Address(RVA = "0x129AAB0", Offset = "0x12994B0", VA = "0x18129AAB0")]
    public DialogEmbedQuestDialogAction(MongoID targetDialogId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C4A token=0x6013C4A RVA=0x129AAB0");
    }

    [Token(Token = "0x6013C4F")]
    [Address(RVA = "0x129ABD0", Offset = "0x12995D0", VA = "0x18129ABD0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013C4F token=0x6013C4F RVA=0x129ABD0");
    }
}
