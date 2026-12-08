// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Hideout;

[Token(Token = "0x2001019")]
public sealed class ConnectionDynamicTextOutputView : DynamicIterativeTextOutput
{
    [Token(Token = "0x400642A")]
    [FieldOffset(Offset = "0x58")]
    [Space]
    [SerializeField]
    private bool _showEndStatus;

    [Token(Token = "0x400642B")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Image _endStatusImage;

    [Token(Token = "0x400642C")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private Sprite _successStatusSprite;

    [Token(Token = "0x400642D")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private float _showEndStatusTime;

    [Token(Token = "0x400642E")]
    private const string OK = "[OK][|time|][{0}]\n";

    [Token(Token = "0x400642F")]
    private const string ERROR = "<color=red>[ERR][|time|][{0}]</color>\n";

    [Token(Token = "0x4006430")]
    private const string COMPLETE = "<color=green>[ERR][|time|][{0}]</color>\n";

    [Token(Token = "0x4006431")]
    private const string CONNECTING = "Connecting to server {ip}";

    [Token(Token = "0x4006432")]
    private const string CONNECTED = "Connected to server {ip}";

    [Token(Token = "0x4006433")]
    private const string CHECK_ANOTHER_CONNECTIONS = "Check another connections on {ip}";

    [Token(Token = "0x4006434")]
    private const string APPLY_DROP_RULES = "Apply drop rules to iptables on {ip}";

    [Token(Token = "0x4006435")]
    private const string CHECK_SSL_LIB = "Check ssl-lib on {ip}";

    [Token(Token = "0x4006436")]
    private const string CHECK_SSL_PASS_LIB = "Check ssh-pass-lib on {ip}";

    [Token(Token = "0x4006437")]
    private const string CHECK_SSL_KEY = "Check ssh keys on {ip}";

    [Token(Token = "0x4006438")]
    private const string CHECK_ROOT_USER_ACTIVITY = "Check root user activity on {ip}";

    [Token(Token = "0x4006439")]
    private const string CHECK_CONNECTION = "Check connection to 192.168.8.31 on {ip}";

    [Token(Token = "0x400643A")]
    private const string ATTEMPTING_TO_CONNECT = "Attempting to connect to 192.168.8.31...";

    [Token(Token = "0x400643B")]
    private const string STABLE_CHAIN = "A stable chain of servers is established";

    [Token(Token = "0x400643C")]
    [FieldOffset(Offset = "0x78")]
    private List<string> _commonLines;

    [Token(Token = "0x400643D")]
    [FieldOffset(Offset = "0x80")]
    private List<string> _completeLines;

    [Token(Token = "0x400643E")]
    [FieldOffset(Offset = "0x88")]
    private List<string> _ips;

    [Token(Token = "0x400643F")]
    [FieldOffset(Offset = "0x90")]
    private string _lastIp;

    [Token(Token = "0x6006BE7")]
    [Address(RVA = "0x2179620", Offset = "0x2178020", VA = "0x182179620", Slot = "5")]
    public override void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BE7 token=0x6006BE7 RVA=0x2179620");
    }

    [Token(Token = "0x6006BE8")]
    [Address(RVA = "0x2179F70", Offset = "0x2178970", VA = "0x182179F70")]
    private string GetRandomIp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BE8 token=0x6006BE8 RVA=0x2179F70");
    }

    [Token(Token = "0x6006BE9")]
    [Address(RVA = "0x217A360", Offset = "0x2178D60", VA = "0x18217A360", Slot = "7")]
    protected override void StartNextIteration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BE9 token=0x6006BE9 RVA=0x217A360");
    }

    [Token(Token = "0x6006BEA")]
    [Address(RVA = "0x217A620", Offset = "0x2179020", VA = "0x18217A620")]
    private void UpdateIps()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BEA token=0x6006BEA RVA=0x217A620");
    }

    [Token(Token = "0x6006BEB")]
    [Address(RVA = "0x217A700", Offset = "0x2179100", VA = "0x18217A700", Slot = "8")]
    protected override List<string> GetNextLines()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BEB token=0x6006BEB RVA=0x217A700");
    }

    [Token(Token = "0x6006BEC")]
    [Address(RVA = "0x217A740", Offset = "0x2179140", VA = "0x18217A740", Slot = "9")]
    protected override string FormatTextLine(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BEC token=0x6006BEC RVA=0x217A740");
    }

    [Token(Token = "0x6006BED")]
    [Address(RVA = "0x217A890", Offset = "0x2179290", VA = "0x18217A890", Slot = "10")]
    protected override void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BED token=0x6006BED RVA=0x217A890");
    }

    [Token(Token = "0x6006BEE")]
    [Address(RVA = "0x217AA60", Offset = "0x2179460", VA = "0x18217AA60", Slot = "11")]
    protected override void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BEE token=0x6006BEE RVA=0x217AA60");
    }

    [Token(Token = "0x6006BEF")]
    [Address(RVA = "0x217ABB0", Offset = "0x21795B0", VA = "0x18217ABB0")]
    public ConnectionDynamicTextOutputView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BEF token=0x6006BEF RVA=0x217ABB0");
    }
}
