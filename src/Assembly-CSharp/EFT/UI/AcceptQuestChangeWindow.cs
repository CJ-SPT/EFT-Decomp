// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003CB6")]
public sealed class AcceptQuestChangeWindow : DialogWindow<DialogWindowContext>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003CB7")]
    [CompilerGenerated]
    private struct _003CSetAvatar_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x40139B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40139B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40139B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AcceptQuestChangeWindow _003C_003E4__this;

        [Token(Token = "0x40139B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6017137")]
        [Address(RVA = "0x1760F60", Offset = "0x175F960", VA = "0x181760F60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017137 token=0x6017137 RVA=0x1760F60");
        }

        [Token(Token = "0x6017138")]
        [Address(RVA = "0x1761590", Offset = "0x175FF90", VA = "0x181761590", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017138 token=0x6017138 RVA=0x1761590");
        }
    }

    [Token(Token = "0x40139AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private TextMeshProUGUI _traderReplica;

    [Token(Token = "0x40139AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private TextMeshProUGUI _timer;

    [Token(Token = "0x40139AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private Image _avatar;

    [Token(Token = "0x40139AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private GameObject _loader;

    [Token(Token = "0x40139AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private GameObject _priceContainer;

    [Token(Token = "0x40139AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private GameObject[] _timerElements;

    [Token(Token = "0x40139B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private PriceRow _priceRowOriginal;

    [Token(Token = "0x40139B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private readonly List<PriceRow> _spawnedPrices;

    [Token(Token = "0x40139B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private AcceptQuestChangeArgs _arguments;

    [Token(Token = "0x40139B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private bool _isBlockInput;

    [Token(Token = "0x40139B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private DateTime _lastTimerUpdate;

    [Token(Token = "0x17003A96")]
    protected override bool CloseOnAccept
    {
        [Token(Token = "0x6017129")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "41")]
        get
        {
            // Reimplemented token=0x06017129 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x601712A")]
    [Address(RVA = "0x175FBF0", Offset = "0x175E5F0", VA = "0x18175FBF0")]
    public DialogWindowContext Show(AcceptQuestChangeArgs arguments)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601712A token=0x601712A RVA=0x175FBF0");
    }

    [Token(Token = "0x601712B")]
    [Address(RVA = "0x1760030", Offset = "0x175EA30", VA = "0x181760030", Slot = "45")]
    protected override void Accept()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601712B token=0x601712B RVA=0x1760030");
    }

    [Token(Token = "0x601712C")]
    [Address(RVA = "0x17600A0", Offset = "0x175EAA0", VA = "0x1817600A0", Slot = "46")]
    public override void Decline()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601712C token=0x601712C RVA=0x17600A0");
    }

    [Token(Token = "0x601712D")]
    [Address(RVA = "0x17601E0", Offset = "0x175EBE0", VA = "0x1817601E0")]
    private void SetInputInteractive(bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601712D token=0x601712D RVA=0x17601E0");
    }

    [Token(Token = "0x601712E")]
    [Address(RVA = "0x1760260", Offset = "0x175EC60", VA = "0x181760260", Slot = "43")]
    protected override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601712E token=0x601712E RVA=0x1760260");
    }

    [Token(Token = "0x601712F")]
    [Address(RVA = "0x17602E0", Offset = "0x175ECE0", VA = "0x1817602E0")]
    private void UpdateTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601712F token=0x601712F RVA=0x17602E0");
    }

    [Token(Token = "0x6017130")]
    [Address(RVA = "0x17605D0", Offset = "0x175EFD0", VA = "0x1817605D0")]
    private void SetTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017130 token=0x6017130 RVA=0x17605D0");
    }

    [Token(Token = "0x6017131")]
    [Address(RVA = "0x1760680", Offset = "0x175F080", VA = "0x181760680")]
    private void SetPrice()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017131 token=0x6017131 RVA=0x1760680");
    }

    [Token(Token = "0x6017132")]
    [Address(RVA = "0x1760780", Offset = "0x175F180", VA = "0x181760780")]
    [AsyncStateMachine(typeof(_003CSetAvatar_003Ed__21))]
    private Task SetAvatar()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017132 token=0x6017132 RVA=0x1760780");
    }

    [Token(Token = "0x6017133")]
    [Address(RVA = "0x1760930", Offset = "0x175F330", VA = "0x181760930", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017133 token=0x6017133 RVA=0x1760930");
    }

    [Token(Token = "0x6017134")]
    [Address(RVA = "0x1760CE0", Offset = "0x175F6E0", VA = "0x181760CE0")]
    public AcceptQuestChangeWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017134 token=0x6017134 RVA=0x1760CE0");
    }

    [Token(Token = "0x6017135")]
    [Address(RVA = "0x1760DC0", Offset = "0x175F7C0", VA = "0x181760DC0")]
    [CompilerGenerated]
    private void _003CSetTimer_003Eb__19_0(GameObject te)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017135 token=0x6017135 RVA=0x1760DC0");
    }

    [Token(Token = "0x6017136")]
    [Address(RVA = "0x1760E30", Offset = "0x175F830", VA = "0x181760E30")]
    [CompilerGenerated]
    private void _003CSetPrice_003Eb__20_0(SingleLineInfo priceInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017136 token=0x6017136 RVA=0x1760E30");
    }
}
