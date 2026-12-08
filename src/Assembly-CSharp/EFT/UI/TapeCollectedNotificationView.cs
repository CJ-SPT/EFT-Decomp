// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Communications;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20039D5")]
public sealed class TapeCollectedNotificationView : BaseNotificationView, INotificationView<NotificationTapeCollected>
{
    [Token(Token = "0x4012A5D")]
    private const string TITLE_LOCALE_KEY = "tapes/tapeFoundNotify{0}";

    [Token(Token = "0x4012A5E")]
    private const string TITLE_SHORT_LOCALE_KEY = "tapes/tapeFoundNotify";

    [Token(Token = "0x4012A5F")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private TMP_Text _title;

    [Token(Token = "0x17003933")]
    public override bool ReturnToPool
    {
        [Token(Token = "0x60161F0")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "20")]
        get
        {
            // Reimplemented token=0x060161F0 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x60161F1")]
    [Address(RVA = "0x15E66E0", Offset = "0x15E50E0", VA = "0x1815E66E0", Slot = "22")]
    public void Init(NotificationTapeCollected notification)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161F1 token=0x60161F1 RVA=0x15E66E0");
    }

    [Token(Token = "0x60161F2")]
    [Address(RVA = "0x15E6890", Offset = "0x15E5290", VA = "0x1815E6890")]
    public TapeCollectedNotificationView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060161F2 token=0x60161F2 RVA=0x15E6890");
    }
}
