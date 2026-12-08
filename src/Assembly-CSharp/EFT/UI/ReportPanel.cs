// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003A71")]
public sealed class ReportPanel : ButtonFeedback
{
    [Serializable]
    [Token(Token = "0x2003A72")]
    private struct ReportButton
    {
        [Token(Token = "0x4012E0A")]
        [FieldOffset(Offset = "0x0")]
        public Button Button;

        [Token(Token = "0x4012E0B")]
        [FieldOffset(Offset = "0x8")]
        public CanvasGroup CanvasGroup;
    }

    [Serializable]
    [Token(Token = "0x2003A73")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012E0C")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012E0D")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<EReportType, ReportButton>, bool> _003C_003E9__15_0;

        [Token(Token = "0x601653E")]
        [Address(RVA = "0x1630CA0", Offset = "0x162F6A0", VA = "0x181630CA0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601653E token=0x601653E RVA=0x1630CA0");
        }

        [Token(Token = "0x601653F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601653F token=0x601653F RVA=0x6C2000");
        }

        [Token(Token = "0x6016540")]
        [Address(RVA = "0x1630D40", Offset = "0x162F740", VA = "0x181630D40")]
        internal bool _003CUpdateCanvasGroupInteraction_003Eb__15_0(KeyValuePair<EReportType, ReportButton> buttonStruct)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016540 token=0x6016540 RVA=0x1630D40");
        }
    }

    [Token(Token = "0x2003A74")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x4012E0E")]
        [FieldOffset(Offset = "0x10")]
        public EReportType reportType;

        [Token(Token = "0x4012E0F")]
        [FieldOffset(Offset = "0x18")]
        public ReportButton buttonStruct;

        [Token(Token = "0x4012E10")]
        [FieldOffset(Offset = "0x28")]
        public ReportPanel _003C_003E4__this;

        [Token(Token = "0x6016541")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016541 token=0x6016541 RVA=0x6C2000");
        }

        [Token(Token = "0x6016542")]
        [Address(RVA = "0x1630E00", Offset = "0x162F800", VA = "0x181630E00")]
        internal void _003CUpdateButtonsView_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016542 token=0x6016542 RVA=0x1630E00");
        }

        [Token(Token = "0x6016543")]
        [Address(RVA = "0x1630E30", Offset = "0x162F830", VA = "0x181630E30")]
        internal void _003CUpdateButtonsView_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016543 token=0x6016543 RVA=0x1630E30");
        }
    }

    [Token(Token = "0x4012E02")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private EReportType _availableReports;

    [Token(Token = "0x4012E03")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Dictionary<EReportType, ReportButton> _reportButtons;

    [Token(Token = "0x4012E04")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Button _reportDropdownButton;

    [Token(Token = "0x4012E05")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _reportDropdownPanel;

    [Token(Token = "0x4012E06")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4012E07")]
    [FieldOffset(Offset = "0xD0")]
    private bool _isOpen;

    [Token(Token = "0x4012E08")]
    [FieldOffset(Offset = "0xD8")]
    private IEftSession _session;

    [Token(Token = "0x4012E09")]
    [FieldOffset(Offset = "0xE0")]
    private string _reportAccountId;

    [Token(Token = "0x6016533")]
    [Address(RVA = "0x162F7B0", Offset = "0x162E1B0", VA = "0x18162F7B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016533 token=0x6016533 RVA=0x162F7B0");
    }

    [Token(Token = "0x6016534")]
    [Address(RVA = "0x162F860", Offset = "0x162E260", VA = "0x18162F860")]
    public void Show(IEftSession session, string reportAccountId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016534 token=0x6016534 RVA=0x162F860");
    }

    [Token(Token = "0x6016535")]
    [Address(RVA = "0x162F880", Offset = "0x162E280", VA = "0x18162F880")]
    public void Show(IEftSession session, string reportAccountId, EReportType availableReports)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016535 token=0x6016535 RVA=0x162F880");
    }

    [Token(Token = "0x6016536")]
    [Address(RVA = "0x162F9B0", Offset = "0x162E3B0", VA = "0x18162F9B0")]
    private void UpdateButtonsView(EReportType availableReports)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016536 token=0x6016536 RVA=0x162F9B0");
    }

    [Token(Token = "0x6016537")]
    [Address(RVA = "0x16304D0", Offset = "0x162EED0", VA = "0x1816304D0")]
    private void ChangeReportButtonsShowState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016537 token=0x6016537 RVA=0x16304D0");
    }

    [Token(Token = "0x6016538")]
    [Address(RVA = "0x1630510", Offset = "0x162EF10", VA = "0x181630510")]
    private void SendReport(EReportType reportType, CanvasGroup buttonCanvas)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016538 token=0x6016538 RVA=0x1630510");
    }

    [Token(Token = "0x6016539")]
    [Address(RVA = "0x16306E0", Offset = "0x162F0E0", VA = "0x1816306E0")]
    private void UpdateCanvasGroupInteraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016539 token=0x6016539 RVA=0x16306E0");
    }

    [Token(Token = "0x601653A")]
    [Address(RVA = "0x1630980", Offset = "0x162F380", VA = "0x181630980")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601653A token=0x601653A RVA=0x1630980");
    }

    [Token(Token = "0x601653B")]
    [Address(RVA = "0x1630B70", Offset = "0x162F570", VA = "0x181630B70", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601653B token=0x601653B RVA=0x1630B70");
    }

    [Token(Token = "0x601653C")]
    [Address(RVA = "0xD95F80", Offset = "0xD94980", VA = "0x180D95F80")]
    public ReportPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601653C token=0x601653C RVA=0xD95F80");
    }

    [Token(Token = "0x601653D")]
    [Address(RVA = "0x1630BE0", Offset = "0x162F5E0", VA = "0x181630BE0")]
    [CompilerGenerated]
    private void _003CSendReport_003Eb__14_0(IResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601653D token=0x601653D RVA=0x1630BE0");
    }
}
