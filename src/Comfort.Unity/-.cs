// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Comfort.Common;
using Comfort.Communication;
using Comfort.Communication.Core;
using Comfort.Net;
using Comfort.Net.Dispatching;
using Comfort.Net.Monitoring;
using Comfort.Transceivers;
using Il2CppDummyDll;

[Token(Token = "0x2000002")]
internal abstract class _E002
{
    [Token(Token = "0x2000003")]
    internal sealed class _E003
    {
        [Token(Token = "0x4000007")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly _E002 m__E000;

        [Token(Token = "0x17000008")]
        internal ErrorCode _E000
        {
            [Token(Token = "0x6000015")]
            [Address(RVA = "0x27738C0", Offset = "0x27722C0", VA = "0x1827738C0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=0x27738C0"); }
            [Token(Token = "0x6000016")]
            [Address(RVA = "0x27738E0", Offset = "0x27722E0", VA = "0x1827738E0")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0x27738E0"); }
        }

        [Token(Token = "0x17000009")]
        internal IDispatchingScheduler _E001
        {
            [Token(Token = "0x6000017")]
            [Address(RVA = "0xC93BA0", Offset = "0xC925A0", VA = "0x180C93BA0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=0xC93BA0"); }
        }

        [Token(Token = "0x1700000A")]
        internal ITransport _E002
        {
            [Token(Token = "0x6000018")]
            [Address(RVA = "0x10847F0", Offset = "0x10831F0", VA = "0x1810847F0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=0x10847F0"); }
        }

        [Token(Token = "0x6000014")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        internal _E003(_E002 _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x700780");
        }

        [Token(Token = "0x6000019")]
        [Address(RVA = "0x2773900", Offset = "0x2772300", VA = "0x182773900")]
        internal void _E000()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=0x2773900");
        }

        [Token(Token = "0x600001A")]
        [Address(RVA = "0x2773950", Offset = "0x2772350", VA = "0x182773950")]
        internal void _E001()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=0x2773950");
        }

        [Token(Token = "0x600001B")]
        [Address(RVA = "0x27739F0", Offset = "0x27723F0", VA = "0x1827739F0")]
        internal void _E002(object _E000, ConnectionClosingEventArgs _E001)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001B token=0x600001B RVA=0x27739F0");
        }

        [Token(Token = "0x600001C")]
        [Address(RVA = "0x2773A30", Offset = "0x2772430", VA = "0x182773A30")]
        internal void _E003()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001C token=0x600001C RVA=0x2773A30");
        }
    }

    [Token(Token = "0x4000001")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly _E012 m__E000;

    [Token(Token = "0x4000002")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly IDispatchingScheduler m__E001;

    [Token(Token = "0x4000003")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly List<Action<StatusChangedEventArgs>> m__E002;

    [Token(Token = "0x4000004")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Status m__E003;

    [Token(Token = "0x4000005")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private ErrorCode _E004;

    [Token(Token = "0x4000006")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool _E005;

    [Token(Token = "0x17000001")]
    protected IDispatchingScheduler _E000
    {
        [Token(Token = "0x6000002")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000002 token=0x6000002 RVA=0x765DD0"); }
    }

    [Token(Token = "0x17000002")]
    protected _E012 _E001
    {
        [Token(Token = "0x6000003")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000003 token=0x6000003 RVA=0x747140"); }
    }

    [Token(Token = "0x17000003")]
    protected abstract ITransport _E002
    {
        [Token(Token = "0x6000004")]
        get;
    }

    [Token(Token = "0x17000004")]
    protected abstract IConnector _E003
    {
        [Token(Token = "0x6000005")]
        get;
    }

    [Token(Token = "0x17000005")]
    public ErrorCode ErrorCode
    {
        [Token(Token = "0x6000006")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50", Slot = "6")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=0x871A50"); }
        [Token(Token = "0x6000007")]
        [Address(RVA = "0x871A60", Offset = "0x870460", VA = "0x180871A60")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=0x871A60"); }
    }

    [Token(Token = "0x17000006")]
    public bool ConnectionCached
    {
        [Token(Token = "0x6000008")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0", Slot = "7")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=0x70EAC0"); }
        [Token(Token = "0x6000009")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x75CC60"); }
    }

    [Token(Token = "0x17000007")]
    public Status Status
    {
        [Token(Token = "0x600000A")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=0x75EB90"); }
        [Token(Token = "0x600000B")]
        [Address(RVA = "0x2773220", Offset = "0x2771C20", VA = "0x182773220")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x2773220"); }
    }

    [Token(Token = "0x14000001")]
    public event Action<StatusChangedEventArgs> StatusChangedEvent
    {
        [Token(Token = "0x600000D")]
        [Address(RVA = "0x2773410", Offset = "0x2771E10", VA = "0x182773410", Slot = "9")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=0x2773410"); }
        [Token(Token = "0x600000E")]
        [Address(RVA = "0x27734B0", Offset = "0x2771EB0", VA = "0x1827734B0", Slot = "10")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=0x27734B0"); }
    }

    [Token(Token = "0x6000001")]
    [Address(RVA = "0x2773010", Offset = "0x2771A10", VA = "0x182773010")]
    protected _E002(IDispatchingScheduler _E000, Func<_E003, _E012> _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000001 token=0x6000001 RVA=0x2773010");
    }

    [Token(Token = "0x600000C")]
    [Address(RVA = "0x2773360", Offset = "0x2771D60", VA = "0x182773360")]
    private void _E000(StatusChangedEventArgs _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=0x2773360");
    }

    [Token(Token = "0x600000F")]
    [Address(RVA = "0x2773510", Offset = "0x2771F10", VA = "0x182773510", Slot = "11")]
    public void Reconnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=0x2773510");
    }

    [Token(Token = "0x6000010")]
    [Address(RVA = "0x27735C0", Offset = "0x2771FC0", VA = "0x1827735C0", Slot = "12")]
    public void Disconnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=0x27735C0");
    }

    [Token(Token = "0x6000011")]
    [Address(RVA = "0x2773670", Offset = "0x2772070", VA = "0x182773670", Slot = "13")]
    public void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x2773670");
    }

    [Token(Token = "0x6000012")]
    [Address(RVA = "0x2773760", Offset = "0x2772160", VA = "0x182773760")]
    [CompilerGenerated]
    private void _E001()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x2773760");
    }

    [Token(Token = "0x6000013")]
    [Address(RVA = "0x27737F0", Offset = "0x27721F0", VA = "0x1827737F0")]
    [CompilerGenerated]
    private void _E002()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x27737F0");
    }
}

[Token(Token = "0x2000004")]
internal static class _E009
{
    [Token(Token = "0x600001D")]
    [Address(RVA = "0x2773A70", Offset = "0x2772470", VA = "0x182773A70")]
    public static IPEndPoint _E000(string _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001D token=0x600001D RVA=0x2773A70");
    }

    [Token(Token = "0x600001E")]
    [Address(RVA = "0x2773A80", Offset = "0x2772480", VA = "0x182773A80")]
    public static IPEndPoint _E001(string _E000, int _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001E token=0x600001E RVA=0x2773A80");
    }

    [Token(Token = "0x600001F")]
    [Address(RVA = "0x2774410", Offset = "0x2772E10", VA = "0x182774410")]
    private static int _E002(string _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001F token=0x600001F RVA=0x2774410");
    }

    [Token(Token = "0x6000020")]
    [Address(RVA = "0x2774560", Offset = "0x2772F60", VA = "0x182774560")]
    private static IPAddress _E003(string _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000020 token=0x6000020 RVA=0x2774560");
    }
}

[Token(Token = "0x200001F")]
internal sealed class _E00B : _E002, ITcpClient, IClient, IPeer
{
    [Token(Token = "0x2000020")]
    [CompilerGenerated]
    private sealed class _E00C
    {
        [Token(Token = "0x4000032")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string _E000;

        [Token(Token = "0x4000033")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string _E001;

        [Token(Token = "0x4000034")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public _E00B _E002;

        [Token(Token = "0x6000078")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E00C()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000078 token=0x6000078 RVA=0x6C2000");
        }

        [Token(Token = "0x6000079")]
        [Address(RVA = "0x2775FC0", Offset = "0x27749C0", VA = "0x182775FC0")]
        internal void _E000(Socket _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000079 token=0x6000079 RVA=0x2775FC0");
        }
    }

    [Token(Token = "0x400002F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private new readonly _E00D m__E000;

    [Token(Token = "0x4000030")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private new readonly _E011 _E001;

    [Token(Token = "0x4000031")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private new readonly bool m__E002;

    [Token(Token = "0x17000019")]
    protected override ITransport _E002
    {
        [Token(Token = "0x6000070")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000070 token=0x6000070 RVA=0x7397A0"); }
    }

    [Token(Token = "0x1700001A")]
    protected override IConnector _E003
    {
        [Token(Token = "0x6000071")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000071 token=0x6000071 RVA=0x72C150"); }
    }

    [Token(Token = "0x600006F")]
    [Address(RVA = "0x2775590", Offset = "0x2773F90", VA = "0x182775590")]
    public _E00B(IDispatchingScheduler _E000, Func<_E003, _E012> _E001, NetClientMonitor _E002, bool _E003)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006F token=0x600006F RVA=0x2775590");
    }

    [Token(Token = "0x6000072")]
    [Address(RVA = "0x2775850", Offset = "0x2774250", VA = "0x182775850", Slot = "17")]
    public void Connect(string connectionPoint, string clientId, string versionId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000072 token=0x6000072 RVA=0x2775850");
    }

    [Token(Token = "0x6000073")]
    [Address(RVA = "0x2775990", Offset = "0x2774390", VA = "0x182775990", Slot = "14")]
    public void Connect(IPEndPoint endPoint, string clientId, string versionId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000073 token=0x6000073 RVA=0x2775990");
    }

    [Token(Token = "0x6000074")]
    [Address(RVA = "0x2775AC0", Offset = "0x27744C0", VA = "0x182775AC0", Slot = "15")]
    public void Connect(IPEndPoint endPoint, string clientId, string versionId, TimeSpan connectTimeout)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000074 token=0x6000074 RVA=0x2775AC0");
    }

    [Token(Token = "0x6000075")]
    [Address(RVA = "0x2775BA0", Offset = "0x27745A0", VA = "0x182775BA0", Slot = "18")]
    public void Connect(string connectionPoint, string clientId, string versionId, TimeSpan connectTimeout, TimeSpan reconnectTimeout)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000075 token=0x6000075 RVA=0x2775BA0");
    }

    [Token(Token = "0x6000076")]
    [Address(RVA = "0x2775C00", Offset = "0x2774600", VA = "0x182775C00", Slot = "16")]
    public void Connect(IPEndPoint endPoint, string clientId, string versionId, TimeSpan connectTimeout, TimeSpan reconnectTimeout)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000076 token=0x6000076 RVA=0x2775C00");
    }

    [Token(Token = "0x6000077")]
    [Address(RVA = "0x2775E10", Offset = "0x2774810", VA = "0x182775E10")]
    private new void _E000(Socket _E000, string _E001, string _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000077 token=0x6000077 RVA=0x2775E10");
    }
}

[Token(Token = "0x2000021")]
internal sealed class _E00D : IConnector
{
    [Serializable]
    [Token(Token = "0x2000022")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400003F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000040")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action _003C_003E9__11_0;

        [Token(Token = "0x4000041")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Action _003C_003E9__12_0;

        [Token(Token = "0x6000085")]
        [Address(RVA = "0x27773D0", Offset = "0x2775DD0", VA = "0x1827773D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000085 token=0x6000085 RVA=0x27773D0");
        }

        [Token(Token = "0x6000086")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000086 token=0x6000086 RVA=0x6C2000");
        }

        [Token(Token = "0x6000087")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _E000()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000087 token=0x6000087 RVA=0x6C2000");
        }

        [Token(Token = "0x6000088")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _E001()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000088 token=0x6000088 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000023")]
    [CompilerGenerated]
    private sealed class _E00E
    {
        [Token(Token = "0x4000042")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public object _E000;

        [Token(Token = "0x4000043")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SocketAsyncEventArgs _E001;

        [Token(Token = "0x4000044")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public _E00D _E002;

        [Token(Token = "0x6000089")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E00E()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000089 token=0x6000089 RVA=0x6C2000");
        }

        [Token(Token = "0x600008A")]
        [Address(RVA = "0x2777470", Offset = "0x2775E70", VA = "0x182777470")]
        internal void _E000()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008A token=0x600008A RVA=0x2777470");
        }
    }

    [Token(Token = "0x2000024")]
    [CompilerGenerated]
    private sealed class _E00F
    {
        [Token(Token = "0x4000045")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SocketAsyncEventArgs _E000;

        [Token(Token = "0x4000046")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _E00D _E001;

        [Token(Token = "0x600008B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E00F()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008B token=0x600008B RVA=0x6C2000");
        }

        [Token(Token = "0x600008C")]
        [Address(RVA = "0x27774A0", Offset = "0x2775EA0", VA = "0x1827774A0")]
        internal void _E000()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008C token=0x600008C RVA=0x27774A0");
        }
    }

    [Token(Token = "0x4000035")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly object m__E000;

    [Token(Token = "0x4000036")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly IDispatchingScheduler m__E001;

    [Token(Token = "0x4000037")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly NetClientMonitor m__E002;

    [Token(Token = "0x4000038")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Socket m__E003;

    [Token(Token = "0x4000039")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private IPEndPoint m__E004;

    [Token(Token = "0x400003A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private TimeSpan m__E005;

    [Token(Token = "0x400003B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private TimeSpan m__E006;

    [Token(Token = "0x400003C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private DateTime m__E007;

    [Token(Token = "0x400003D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private Action<Socket> _E008;

    [Token(Token = "0x400003E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private Action _E009;

    [Token(Token = "0x600007A")]
    [Address(RVA = "0x2776000", Offset = "0x2774A00", VA = "0x182776000")]
    internal _E00D(IDispatchingScheduler _E000, NetClientMonitor _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007A token=0x600007A RVA=0x2776000");
    }

    [Token(Token = "0x600007B")]
    [Address(RVA = "0x2776150", Offset = "0x2774B50", VA = "0x182776150")]
    internal void _E000(IPEndPoint _E000, TimeSpan _E001, TimeSpan _E002, Action<Socket> _E003)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007B token=0x600007B RVA=0x2776150");
    }

    [Token(Token = "0x600007C")]
    [Address(RVA = "0x2776380", Offset = "0x2774D80", VA = "0x182776380", Slot = "4")]
    public void Reconnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007C token=0x600007C RVA=0x2776380");
    }

    [Token(Token = "0x600007D")]
    [Address(RVA = "0x2776630", Offset = "0x2775030", VA = "0x182776630", Slot = "5")]
    private void Comfort_002ENet_002EIConnector_002EDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007D token=0x600007D RVA=0x2776630");
    }

    [Token(Token = "0x600007E")]
    [Address(RVA = "0x2776810", Offset = "0x2775210", VA = "0x182776810")]
    private void _E001(IPEndPoint _E000, TimeSpan _E001, Action<Socket> _E002, Action _E003)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007E token=0x600007E RVA=0x2776810");
    }

    [Token(Token = "0x600007F")]
    [Address(RVA = "0x2776AB0", Offset = "0x27754B0", VA = "0x182776AB0")]
    private void _E002()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007F token=0x600007F RVA=0x2776AB0");
    }

    [Token(Token = "0x6000080")]
    [Address(RVA = "0x2776C30", Offset = "0x2775630", VA = "0x182776C30")]
    private void _E003(SocketAsyncEventArgs _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000080 token=0x6000080 RVA=0x2776C30");
    }

    [Token(Token = "0x6000081")]
    [Address(RVA = "0x2776CD0", Offset = "0x27756D0", VA = "0x182776CD0")]
    private void _E004(object _E000, SocketAsyncEventArgs _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000081 token=0x6000081 RVA=0x2776CD0");
    }

    [Token(Token = "0x6000082")]
    [Address(RVA = "0x2776EC0", Offset = "0x27758C0", VA = "0x182776EC0")]
    private void _E005(object _E000, SocketAsyncEventArgs _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000082 token=0x6000082 RVA=0x2776EC0");
    }

    [Token(Token = "0x6000083")]
    [Address(RVA = "0x2777050", Offset = "0x2775A50", VA = "0x182777050")]
    private void _E006(SocketAsyncEventArgs _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000083 token=0x6000083 RVA=0x2777050");
    }

    [Token(Token = "0x6000084")]
    [Address(RVA = "0x27771E0", Offset = "0x2775BE0", VA = "0x1827771E0")]
    private void _E007(SocketAsyncEventArgs _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000084 token=0x6000084 RVA=0x27771E0");
    }
}

[Token(Token = "0x2000025")]
internal static class _E010
{
    [Token(Token = "0x600008D")]
    [Address(RVA = "0x27774D0", Offset = "0x2775ED0", VA = "0x1827774D0")]
    public static void _E000(this Socket _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008D token=0x600008D RVA=0x27774D0");
    }
}

[Token(Token = "0x2000026")]
internal sealed class _E011 : ITransport
{
    [Token(Token = "0x4000047")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly SocketAsyncEventArgs m__E000;

    [Token(Token = "0x4000048")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly SocketAsyncEventArgs m__E001;

    [Token(Token = "0x4000049")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly Action m__E002;

    [Token(Token = "0x400004A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Socket m__E003;

    [Token(Token = "0x400004B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private Action<int> m__E004;

    [Token(Token = "0x400004C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private Action<int> _E005;

    [Token(Token = "0x400004D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private TransportInfo _E006;

    [Token(Token = "0x1700001B")]
    public TransportInfo Info
    {
        [Token(Token = "0x600008F")]
        [Address(RVA = "0x8E9D10", Offset = "0x8E8710", VA = "0x1808E9D10", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008F token=0x600008F RVA=0x8E9D10"); }
    }

    [Token(Token = "0x600008E")]
    [Address(RVA = "0x2777570", Offset = "0x2775F70", VA = "0x182777570")]
    internal _E011(Action _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008E token=0x600008E RVA=0x2777570");
    }

    [Token(Token = "0x6000090")]
    [Address(RVA = "0x27778B0", Offset = "0x27762B0", VA = "0x1827778B0")]
    public void _E000(Socket _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000090 token=0x6000090 RVA=0x27778B0");
    }

    [Token(Token = "0x6000091")]
    [Address(RVA = "0x2777BD0", Offset = "0x27765D0", VA = "0x182777BD0", Slot = "5")]
    public bool CheckConnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000091 token=0x6000091 RVA=0x2777BD0");
    }

    [Token(Token = "0x6000092")]
    [Address(RVA = "0x2777DD0", Offset = "0x27767D0", VA = "0x182777DD0", Slot = "8")]
    public void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000092 token=0x6000092 RVA=0x2777DD0");
    }

    [Token(Token = "0x6000093")]
    [Address(RVA = "0x2778040", Offset = "0x2776A40", VA = "0x182778040", Slot = "9")]
    public void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000093 token=0x6000093 RVA=0x2778040");
    }

    [Token(Token = "0x6000094")]
    [Address(RVA = "0x2778220", Offset = "0x2776C20", VA = "0x182778220", Slot = "6")]
    public bool Send(ref ArraySegment<byte> segment, Action<int> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000094 token=0x6000094 RVA=0x2778220");
    }

    [Token(Token = "0x6000095")]
    [Address(RVA = "0x2778480", Offset = "0x2776E80", VA = "0x182778480")]
    private bool _E001()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000095 token=0x6000095 RVA=0x2778480");
    }

    [Token(Token = "0x6000096")]
    [Address(RVA = "0x27785A0", Offset = "0x2776FA0", VA = "0x1827785A0")]
    private void _E002(object _E000, SocketAsyncEventArgs _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000096 token=0x6000096 RVA=0x27785A0");
    }

    [Token(Token = "0x6000097")]
    [Address(RVA = "0x27787D0", Offset = "0x27771D0", VA = "0x1827787D0", Slot = "7")]
    public bool Receive(ref ArraySegment<byte> segment, Action<int> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000097 token=0x6000097 RVA=0x27787D0");
    }

    [Token(Token = "0x6000098")]
    [Address(RVA = "0x2778A30", Offset = "0x2777430", VA = "0x182778A30")]
    private bool _E003()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000098 token=0x6000098 RVA=0x2778A30");
    }

    [Token(Token = "0x6000099")]
    [Address(RVA = "0x2778B50", Offset = "0x2777550", VA = "0x182778B50")]
    private void _E004(object _E000, SocketAsyncEventArgs _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000099 token=0x6000099 RVA=0x2778B50");
    }
}

[Token(Token = "0x200002C")]
internal class _E012
{
    [Token(Token = "0x200002D")]
    private enum _E013 : byte
    {
        [Token(Token = "0x4000062")]
        _E000,

        [Token(Token = "0x4000063")]
        _E001,

        [Token(Token = "0x4000064")]
        _E002,
    }

    [Token(Token = "0x200002E")]
    [CompilerGenerated]
    private sealed class _E014
    {
        [Token(Token = "0x4000065")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Action<int> _E000;

        [Token(Token = "0x4000066")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _E012 _E001;

        [Token(Token = "0x60000D6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E014()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D6 token=0x60000D6 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200002F")]
    [CompilerGenerated]
    private sealed class _E015
    {
        [Token(Token = "0x4000067")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int _E000;

        [Token(Token = "0x4000068")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _E014 _E001;

        [Token(Token = "0x60000D7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E015()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D7 token=0x60000D7 RVA=0x6C2000");
        }

        [Token(Token = "0x60000D8")]
        [Address(RVA = "0x277C330", Offset = "0x277AD30", VA = "0x18277C330")]
        internal void _E000(int _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D8 token=0x60000D8 RVA=0x277C330");
        }
    }

    [Token(Token = "0x2000030")]
    [CompilerGenerated]
    private sealed class _E016
    {
        [Token(Token = "0x4000069")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Action<int> _E000;

        [Token(Token = "0x400006A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _E012 _E001;

        [Token(Token = "0x60000D9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E016()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D9 token=0x60000D9 RVA=0x6C2000");
        }

        [Token(Token = "0x60000DA")]
        [Address(RVA = "0x277C570", Offset = "0x277AF70", VA = "0x18277C570")]
        internal void _E000(int _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000DA token=0x60000DA RVA=0x277C570");
        }
    }

    [Token(Token = "0x2000031")]
    [CompilerGenerated]
    private sealed class _E017
    {
        [Token(Token = "0x400006B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public byte _E000;

        [Token(Token = "0x400006C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ConnectResponse _E001;

        [Token(Token = "0x400006D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ReconnectResponse _E002;

        [Token(Token = "0x400006E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public _E012 _E003;

        [Token(Token = "0x60000DB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E017()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000DB token=0x60000DB RVA=0x6C2000");
        }

        [Token(Token = "0x60000DC")]
        [Address(RVA = "0x277C760", Offset = "0x277B160", VA = "0x18277C760")]
        internal void _E000(BinaryReader _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000DC token=0x60000DC RVA=0x277C760");
        }

        [Token(Token = "0x60000DD")]
        [Address(RVA = "0x277C9E0", Offset = "0x277B3E0", VA = "0x18277C9E0")]
        internal void _E001()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000DD token=0x60000DD RVA=0x277C9E0");
        }

        [Token(Token = "0x60000DE")]
        [Address(RVA = "0x277CA20", Offset = "0x277B420", VA = "0x18277CA20")]
        internal void _E002()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000DE token=0x60000DE RVA=0x277CA20");
        }

        [Token(Token = "0x60000DF")]
        [Address(RVA = "0x277CA50", Offset = "0x277B450", VA = "0x18277CA50")]
        internal void _E003()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000DF token=0x60000DF RVA=0x277CA50");
        }
    }

    [Token(Token = "0x2000032")]
    [CompilerGenerated]
    private sealed class _E018
    {
        [Token(Token = "0x400006F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Action<int> _E000;

        [Token(Token = "0x4000070")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _E012 _E001;

        [Token(Token = "0x60000E0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E018()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E0 token=0x60000E0 RVA=0x6C2000");
        }

        [Token(Token = "0x60000E1")]
        [Address(RVA = "0x277CC00", Offset = "0x277B600", VA = "0x18277CC00")]
        internal void _E000(int _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E1 token=0x60000E1 RVA=0x277CC00");
        }
    }

    [Token(Token = "0x2000033")]
    [CompilerGenerated]
    private sealed class _E019
    {
        [Token(Token = "0x4000071")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public DateTime _E000;

        [Token(Token = "0x4000072")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action<int> _E001;

        [Token(Token = "0x4000073")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public _E012 _E002;

        [Token(Token = "0x60000E2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E019()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E2 token=0x60000E2 RVA=0x6C2000");
        }

        [Token(Token = "0x60000E3")]
        [Address(RVA = "0x277CD10", Offset = "0x277B710", VA = "0x18277CD10")]
        internal void _E000(int _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E3 token=0x60000E3 RVA=0x277CD10");
        }
    }

    [Token(Token = "0x4000053")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly _E002._E003 m__E000;

    [Token(Token = "0x4000054")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly ConnectionAcceptor m__E001;

    [Token(Token = "0x4000055")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly INetClientMonitor m__E002;

    [Token(Token = "0x4000056")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly ReceiveBuffer m__E003;

    [Token(Token = "0x4000057")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly SendBuffer m__E004;

    [Token(Token = "0x4000058")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private ConnectDescription m__E005;

    [Token(Token = "0x4000059")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private _E01A._E01B m__E006;

    [Token(Token = "0x400005A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private _E013 m__E007;

    [Token(Token = "0x400005B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private DateTime m__E008;

    [Token(Token = "0x400005C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static int m__E009;

    [Token(Token = "0x400005D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private DateTime m__E00A;

    [Token(Token = "0x400005E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
    private static int m__E00B;

    [Token(Token = "0x400005F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private TimeSpan m__E00C;

    [Token(Token = "0x4000060")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private int m__E00D;

    [Token(Token = "0x17000022")]
    private _E01A._E01B _E000
    {
        [Token(Token = "0x60000BE")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BE token=0x60000BE RVA=0x722750"); }
        [Token(Token = "0x60000BF")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BF token=0x60000BF RVA=0x722760"); }
    }

    [Token(Token = "0x17000023")]
    public bool _E001
    {
        [Token(Token = "0x60000C4")]
        [Address(RVA = "0x2779AA0", Offset = "0x27784A0", VA = "0x182779AA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C4 token=0x60000C4 RVA=0x2779AA0"); }
    }

    [Token(Token = "0x60000C0")]
    [Address(RVA = "0x2779370", Offset = "0x2777D70", VA = "0x182779370")]
    internal _E012(_E002._E003 _E000, ConnectionAcceptor _E001, INetClientMonitor _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C0 token=0x60000C0 RVA=0x2779370");
    }

    [Token(Token = "0x60000C1")]
    [Address(RVA = "0x2779610", Offset = "0x2778010", VA = "0x182779610")]
    public void _E000(string _E000, string _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C1 token=0x60000C1 RVA=0x2779610");
    }

    [Token(Token = "0x60000C2")]
    [Address(RVA = "0x2779970", Offset = "0x2778370", VA = "0x182779970")]
    public void _E001()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C2 token=0x60000C2 RVA=0x2779970");
    }

    [Token(Token = "0x60000C3")]
    [Address(RVA = "0x2779A30", Offset = "0x2778430", VA = "0x182779A30")]
    private void _E002(long _E000, ulong _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C3 token=0x60000C3 RVA=0x2779A30");
    }

    [Token(Token = "0x60000C5")]
    [Address(RVA = "0x2779AB0", Offset = "0x27784B0", VA = "0x182779AB0")]
    public void _E003()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C5 token=0x60000C5 RVA=0x2779AB0");
    }

    [Token(Token = "0x60000C6")]
    [Address(RVA = "0x2779F10", Offset = "0x2778910", VA = "0x182779F10")]
    public void _E004()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C6 token=0x60000C6 RVA=0x2779F10");
    }

    [Token(Token = "0x60000C7")]
    [Address(RVA = "0x2779FE0", Offset = "0x27789E0", VA = "0x182779FE0")]
    private void _E005()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C7 token=0x60000C7 RVA=0x2779FE0");
    }

    [Token(Token = "0x60000C8")]
    [Address(RVA = "0x277A470", Offset = "0x2778E70", VA = "0x18277A470")]
    public void _E006()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C8 token=0x60000C8 RVA=0x277A470");
    }

    [Token(Token = "0x60000C9")]
    [Address(RVA = "0x277A4F0", Offset = "0x2778EF0", VA = "0x18277A4F0")]
    private void _E007(long _E000, ulong _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C9 token=0x60000C9 RVA=0x277A4F0");
    }

    [Token(Token = "0x60000CA")]
    [Address(RVA = "0x277A710", Offset = "0x2779110", VA = "0x18277A710")]
    private void _E008()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CA token=0x60000CA RVA=0x277A710");
    }

    [Token(Token = "0x60000CB")]
    [Address(RVA = "0x277A9E0", Offset = "0x27793E0", VA = "0x18277A9E0")]
    private void _E009()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CB token=0x60000CB RVA=0x277A9E0");
    }

    [Token(Token = "0x60000CC")]
    [Address(RVA = "0x277ABD0", Offset = "0x27795D0", VA = "0x18277ABD0")]
    private void _E00A()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CC token=0x60000CC RVA=0x277ABD0");
    }

    [Token(Token = "0x60000CD")]
    [Address(RVA = "0x277AC40", Offset = "0x2779640", VA = "0x18277AC40")]
    private void _E00B(ref ArraySegment<byte> _E000, Action<int> _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CD token=0x60000CD RVA=0x277AC40");
    }

    [Token(Token = "0x60000CE")]
    [Address(RVA = "0x277AE30", Offset = "0x2779830", VA = "0x18277AE30")]
    private void _E00C(ConnectResponse _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CE token=0x60000CE RVA=0x277AE30");
    }

    [Token(Token = "0x60000CF")]
    [Address(RVA = "0x277B3F0", Offset = "0x2779DF0", VA = "0x18277B3F0")]
    private void _E00D(ReconnectResponse _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CF token=0x60000CF RVA=0x277B3F0");
    }

    [Token(Token = "0x60000D0")]
    [Address(RVA = "0x277B760", Offset = "0x277A160", VA = "0x18277B760")]
    private void _E00E()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D0 token=0x60000D0 RVA=0x277B760");
    }

    [Token(Token = "0x60000D1")]
    [Address(RVA = "0x277B9D0", Offset = "0x277A3D0", VA = "0x18277B9D0")]
    private void _E00F()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D1 token=0x60000D1 RVA=0x277B9D0");
    }

    [Token(Token = "0x60000D2")]
    [Address(RVA = "0x277BB90", Offset = "0x277A590", VA = "0x18277BB90")]
    private void _E010()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D2 token=0x60000D2 RVA=0x277BB90");
    }

    [Token(Token = "0x60000D3")]
    [Address(RVA = "0x277BD30", Offset = "0x277A730", VA = "0x18277BD30")]
    private void _E011()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D3 token=0x60000D3 RVA=0x277BD30");
    }

    [Token(Token = "0x60000D4")]
    [Address(RVA = "0x277BF10", Offset = "0x277A910", VA = "0x18277BF10")]
    private void _E012()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D4 token=0x60000D4 RVA=0x277BF10");
    }

    [Token(Token = "0x60000D5")]
    [Address(RVA = "0x277C180", Offset = "0x277AB80", VA = "0x18277C180")]
    [CompilerGenerated]
    private void _E013()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D5 token=0x60000D5 RVA=0x277C180");
    }
}

[Token(Token = "0x2000034")]
internal sealed class _E01A : IConnection
{
    [Token(Token = "0x2000035")]
    internal sealed class _E01B
    {
        [Token(Token = "0x400007D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly _E024 m__E000;

        [Token(Token = "0x400007E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly ConnectionPerformance m__E001;

        [Token(Token = "0x400007F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private readonly _E01A m__E002;

        [Token(Token = "0x4000080")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Transceiver m__E003;

        [Token(Token = "0x4000081")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Action m__E004;

        [Token(Token = "0x4000082")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private ConnectionState m__E005;

        [Token(Token = "0x4000083")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        internal readonly SendBuffer _E006;

        [Token(Token = "0x4000084")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        internal readonly ReceiveBuffer _E007;

        [Token(Token = "0x4000085")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private ArraySegment<byte> m__E008;

        [Token(Token = "0x4000086")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private int m__E009;

        [Token(Token = "0x4000087")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private ArraySegment<byte> m__E00A;

        [Token(Token = "0x4000088")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private int m__E00B;

        [Token(Token = "0x4000089")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
        private int m__E00C;

        [Token(Token = "0x1700002B")]
        public IFrameIndexer _E000
        {
            [Token(Token = "0x60000FB")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FB token=0x60000FB RVA=0x747140"); }
        }

        [Token(Token = "0x1700002C")]
        internal ConnectionState _E001
        {
            [Token(Token = "0x60000FC")]
            [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FC token=0x60000FC RVA=0x871A70"); }
            [Token(Token = "0x60000FD")]
            [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FD token=0x60000FD RVA=0x7C4DB0"); }
        }

        [Token(Token = "0x1700002D")]
        internal IConnection _E002
        {
            [Token(Token = "0x60000FE")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FE token=0x60000FE RVA=0x710A10"); }
        }

        [Token(Token = "0x1700002E")]
        internal Transceiver _E003
        {
            [Token(Token = "0x60000FF")]
            [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FF token=0x60000FF RVA=0x7246A0"); }
            [Token(Token = "0x6000100")]
            [Address(RVA = "0x277D880", Offset = "0x277C280", VA = "0x18277D880")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000100 token=0x6000100 RVA=0x277D880"); }
        }

        [Token(Token = "0x1700002F")]
        internal Action _E004
        {
            [Token(Token = "0x6000101")]
            [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000101 token=0x6000101 RVA=0x78C440"); }
        }

        [Token(Token = "0x60000FA")]
        [Address(RVA = "0x277D380", Offset = "0x277BD80", VA = "0x18277D380")]
        public _E01B(long _E000, string _E001, Func<ulong> _E002, ConnectionPerformance _E003)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FA token=0x60000FA RVA=0x277D380");
        }

        [Token(Token = "0x6000102")]
        [Address(RVA = "0x277D8E0", Offset = "0x277C2E0", VA = "0x18277D8E0")]
        internal void _E000(Action _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000102 token=0x6000102 RVA=0x277D8E0");
        }

        [Token(Token = "0x6000103")]
        [Address(RVA = "0x277DA20", Offset = "0x277C420", VA = "0x18277DA20")]
        internal void _E001(ErrorCode _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000103 token=0x6000103 RVA=0x277DA20");
        }

        [Token(Token = "0x6000104")]
        [Address(RVA = "0x277DB50", Offset = "0x277C550", VA = "0x18277DB50")]
        internal int _E002(ref ArraySegment<byte> _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000104 token=0x6000104 RVA=0x277DB50");
        }

        [Token(Token = "0x6000105")]
        [Address(RVA = "0x277DBF0", Offset = "0x277C5F0", VA = "0x18277DBF0")]
        internal int _E003(ref ArraySegment<byte> _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000105 token=0x6000105 RVA=0x277DBF0");
        }

        [Token(Token = "0x6000106")]
        [Address(RVA = "0x277DC00", Offset = "0x277C600", VA = "0x18277DC00")]
        internal void _E004()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000106 token=0x6000106 RVA=0x277DC00");
        }

        [Token(Token = "0x6000107")]
        [Address(RVA = "0x277DC40", Offset = "0x277C640", VA = "0x18277DC40")]
        private int _E005(ref ArraySegment<byte> _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000107 token=0x6000107 RVA=0x277DC40");
        }

        [Token(Token = "0x6000108")]
        [Address(RVA = "0x277DDC0", Offset = "0x277C7C0", VA = "0x18277DDC0")]
        private void _E006(int _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000108 token=0x6000108 RVA=0x277DDC0");
        }

        [Token(Token = "0x6000109")]
        [Address(RVA = "0x277E0A0", Offset = "0x277CAA0", VA = "0x18277E0A0")]
        private void _E007(ErrorCode _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000109 token=0x6000109 RVA=0x277E0A0");
        }

        [Token(Token = "0x600010A")]
        [Address(RVA = "0x277E210", Offset = "0x277CC10", VA = "0x18277E210")]
        internal void _E008()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010A token=0x600010A RVA=0x277E210");
        }

        [Token(Token = "0x600010B")]
        [Address(RVA = "0x277E460", Offset = "0x277CE60", VA = "0x18277E460")]
        private int _E009(ref ArraySegment<byte> _E000, Transceiver _E001)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010B token=0x600010B RVA=0x277E460");
        }

        [Token(Token = "0x600010C")]
        [Address(RVA = "0x277E630", Offset = "0x277D030", VA = "0x18277E630")]
        private int _E00A(byte[] _E000, int _E001, int _E002)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010C token=0x600010C RVA=0x277E630");
        }

        [Token(Token = "0x600010D")]
        [Address(RVA = "0x277EBA0", Offset = "0x277D5A0", VA = "0x18277EBA0")]
        internal void _E00B(ErrorCode _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010D token=0x600010D RVA=0x277EBA0");
        }

        [Token(Token = "0x600010E")]
        [Address(RVA = "0x277EFE0", Offset = "0x277D9E0", VA = "0x18277EFE0")]
        internal void _E00C(ErrorCode _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010E token=0x600010E RVA=0x277EFE0");
        }

        [Token(Token = "0x600010F")]
        [Address(RVA = "0x277F220", Offset = "0x277DC20", VA = "0x18277F220")]
        internal void _E00D(EventHandler<ConnectionClosingEventArgs> _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010F token=0x600010F RVA=0x277F220");
        }
    }

    [Token(Token = "0x2000036")]
    internal sealed class _E01C
    {
        [Token(Token = "0x2000037")]
        private abstract class _E01D
        {
            [Token(Token = "0x17000030")]
            internal abstract Delegate _E000
            {
                [Token(Token = "0x600011B")]
                get;
            }

            [Token(Token = "0x600011C")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
            internal virtual void _E003(object _E000, ConnectionLostedEventArgs _E001)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600011C token=0x600011C RVA=0x6C2000");
            }

            [Token(Token = "0x600011D")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
            internal virtual void _E003(object _E000, ConnectionRestoredEventArgs _E001)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600011D token=0x600011D RVA=0x6C2000");
            }

            [Token(Token = "0x600011E")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
            internal virtual void _E003(object _E000, ConnectionClosingEventArgs _E001)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600011E token=0x600011E RVA=0x6C2000");
            }

            [Token(Token = "0x600011F")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
            internal virtual void _E003(object _E000, ConnectionClosedEventArgs _E001)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600011F token=0x600011F RVA=0x6C2000");
            }

            [Token(Token = "0x6000120")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            protected _E01D()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000120 token=0x6000120 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x2000038")]
        private sealed class _E01E : _E01D
        {
            [Token(Token = "0x400008C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            private new readonly EventHandler<ConnectionLostedEventArgs> m__E000;

            [Token(Token = "0x17000031")]
            internal override Delegate _E000
            {
                [Token(Token = "0x6000122")]
                [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000122 token=0x6000122 RVA=0x747140"); }
            }

            [Token(Token = "0x6000121")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            internal _E01E(EventHandler<ConnectionLostedEventArgs> _E000)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000121 token=0x6000121 RVA=0x700780");
            }

            [Token(Token = "0x6000123")]
            [Address(RVA = "0x2780620", Offset = "0x277F020", VA = "0x182780620", Slot = "5")]
            internal override void _E003(object _E000, ConnectionLostedEventArgs _E001)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000123 token=0x6000123 RVA=0x2780620");
            }
        }

        [Token(Token = "0x2000039")]
        private sealed class _E01F : _E01D
        {
            [Token(Token = "0x400008D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            private new readonly EventHandler<ConnectionRestoredEventArgs> m__E000;

            [Token(Token = "0x17000032")]
            internal override Delegate _E000
            {
                [Token(Token = "0x6000125")]
                [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000125 token=0x6000125 RVA=0x747140"); }
            }

            [Token(Token = "0x6000124")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            internal _E01F(EventHandler<ConnectionRestoredEventArgs> _E000)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000124 token=0x6000124 RVA=0x700780");
            }

            [Token(Token = "0x6000126")]
            [Address(RVA = "0x2780620", Offset = "0x277F020", VA = "0x182780620", Slot = "6")]
            internal override void _E003(object _E000, ConnectionRestoredEventArgs _E001)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000126 token=0x6000126 RVA=0x2780620");
            }
        }

        [Token(Token = "0x200003A")]
        private sealed class _E020 : _E01D
        {
            [Token(Token = "0x400008E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            private new readonly EventHandler<ConnectionClosingEventArgs> m__E000;

            [Token(Token = "0x17000033")]
            internal override Delegate _E000
            {
                [Token(Token = "0x6000128")]
                [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000128 token=0x6000128 RVA=0x747140"); }
            }

            [Token(Token = "0x6000127")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            internal _E020(EventHandler<ConnectionClosingEventArgs> _E000)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000127 token=0x6000127 RVA=0x700780");
            }

            [Token(Token = "0x6000129")]
            [Address(RVA = "0x2780620", Offset = "0x277F020", VA = "0x182780620", Slot = "7")]
            internal override void _E003(object _E000, ConnectionClosingEventArgs _E001)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000129 token=0x6000129 RVA=0x2780620");
            }
        }

        [Token(Token = "0x200003B")]
        private sealed class _E021 : _E01D
        {
            [Token(Token = "0x400008F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            private new readonly EventHandler<ConnectionClosedEventArgs> m__E000;

            [Token(Token = "0x17000034")]
            internal override Delegate _E000
            {
                [Token(Token = "0x600012B")]
                [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600012B token=0x600012B RVA=0x747140"); }
            }

            [Token(Token = "0x600012A")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            internal _E021(EventHandler<ConnectionClosedEventArgs> _E000)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600012A token=0x600012A RVA=0x700780");
            }

            [Token(Token = "0x600012C")]
            [Address(RVA = "0x2780620", Offset = "0x277F020", VA = "0x182780620", Slot = "8")]
            internal override void _E003(object _E000, ConnectionClosedEventArgs _E001)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600012C token=0x600012C RVA=0x2780620");
            }
        }

        [Token(Token = "0x200003C")]
        [CompilerGenerated]
        private sealed class _E022
        {
            [Token(Token = "0x4000090")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Delegate _E000;

            [Token(Token = "0x600012D")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _E022()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600012D token=0x600012D RVA=0x6C2000");
            }

            [Token(Token = "0x600012E")]
            [Address(RVA = "0x2780650", Offset = "0x277F050", VA = "0x182780650")]
            internal bool _E000(_E01D _E000)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600012E token=0x600012E RVA=0x2780650");
            }
        }

        [Token(Token = "0x400008A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly IConnection m__E000;

        [Token(Token = "0x400008B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly List<_E01D> m__E001;

        [Token(Token = "0x6000110")]
        [Address(RVA = "0x277F250", Offset = "0x277DC50", VA = "0x18277F250")]
        internal _E01C(IConnection _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000110 token=0x6000110 RVA=0x277F250");
        }

        [Token(Token = "0x6000111")]
        [Address(RVA = "0x277F3D0", Offset = "0x277DDD0", VA = "0x18277F3D0")]
        internal void _E000(EventHandler<ConnectionLostedEventArgs> _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000111 token=0x6000111 RVA=0x277F3D0");
        }

        [Token(Token = "0x6000112")]
        [Address(RVA = "0x277F550", Offset = "0x277DF50", VA = "0x18277F550")]
        internal void _E001(EventHandler<ConnectionRestoredEventArgs> _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000112 token=0x6000112 RVA=0x277F550");
        }

        [Token(Token = "0x6000113")]
        [Address(RVA = "0x277F6D0", Offset = "0x277E0D0", VA = "0x18277F6D0")]
        internal void _E002(EventHandler<ConnectionClosingEventArgs> _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000113 token=0x6000113 RVA=0x277F6D0");
        }

        [Token(Token = "0x6000114")]
        [Address(RVA = "0x277F850", Offset = "0x277E250", VA = "0x18277F850")]
        internal void _E003(EventHandler<ConnectionClosedEventArgs> _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000114 token=0x6000114 RVA=0x277F850");
        }

        [Token(Token = "0x6000115")]
        [Address(RVA = "0x277F9D0", Offset = "0x277E3D0", VA = "0x18277F9D0")]
        internal void _E004(Delegate _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000115 token=0x6000115 RVA=0x277F9D0");
        }

        [Token(Token = "0x6000116")]
        [Address(RVA = "0x277FBE0", Offset = "0x277E5E0", VA = "0x18277FBE0")]
        internal void _E005(EventHandler<ConnectionClosingEventArgs> _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000116 token=0x6000116 RVA=0x277FBE0");
        }

        [Token(Token = "0x6000117")]
        [Address(RVA = "0x277FD70", Offset = "0x277E770", VA = "0x18277FD70")]
        internal void _E006(ErrorCode _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000117 token=0x6000117 RVA=0x277FD70");
        }

        [Token(Token = "0x6000118")]
        [Address(RVA = "0x277FF90", Offset = "0x277E990", VA = "0x18277FF90")]
        internal void _E007(ErrorCode _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000118 token=0x6000118 RVA=0x277FF90");
        }

        [Token(Token = "0x6000119")]
        [Address(RVA = "0x27801B0", Offset = "0x277EBB0", VA = "0x1827801B0")]
        internal void _E008(ErrorCode _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000119 token=0x6000119 RVA=0x27801B0");
        }

        [Token(Token = "0x600011A")]
        [Address(RVA = "0x27803D0", Offset = "0x277EDD0", VA = "0x1827803D0")]
        internal void _E009(ErrorCode _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600011A token=0x600011A RVA=0x27803D0");
        }
    }

    [Token(Token = "0x4000074")]
    private const int m__E000 = 34;

    [Token(Token = "0x4000075")]
    public const string _E001 = ".E.1";

    [Token(Token = "0x4000076")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly _E01B _E002;

    [Token(Token = "0x4000077")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly long _E003;

    [Token(Token = "0x4000078")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly string _E004;

    [Token(Token = "0x4000079")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly _E01C _E005;

    [Token(Token = "0x400007A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private TimeSpan _E006;

    [Token(Token = "0x400007B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private DateTime _E007;

    [Token(Token = "0x400007C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private DateTime _E008;

    [Token(Token = "0x17000024")]
    public long Id
    {
        [Token(Token = "0x60000E5")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E5 token=0x60000E5 RVA=0x765DD0"); }
    }

    [Token(Token = "0x17000025")]
    public string ClientId
    {
        [Token(Token = "0x60000E6")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E6 token=0x60000E6 RVA=0x710A10"); }
    }

    [Token(Token = "0x17000026")]
    public IFrameIndexer FrameIndexer
    {
        [Token(Token = "0x60000E7")]
        [Address(RVA = "0xC93B80", Offset = "0xC92580", VA = "0x180C93B80", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E7 token=0x60000E7 RVA=0xC93B80"); }
    }

    [Token(Token = "0x17000027")]
    public TimeSpan Ping
    {
        [Token(Token = "0x60000E8")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "7")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E8 token=0x60000E8 RVA=0x78C440"); }
        [Token(Token = "0x60000E9")]
        [Address(RVA = "0x12244D0", Offset = "0x1222ED0", VA = "0x1812244D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E9 token=0x60000E9 RVA=0x12244D0"); }
    }

    [Token(Token = "0x17000028")]
    private Transceiver Comfort_002ENet_002EIConnection_002EReceiver
    {
        [Token(Token = "0x60000EC")]
        [Address(RVA = "0x277D120", Offset = "0x277BB20", VA = "0x18277D120", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000EC token=0x60000EC RVA=0x277D120"); }
        [Token(Token = "0x60000ED")]
        [Address(RVA = "0x277D140", Offset = "0x277BB40", VA = "0x18277D140", Slot = "20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000ED token=0x60000ED RVA=0x277D140"); }
    }

    [Token(Token = "0x17000029")]
    private ConnectionState Comfort_002ENet_002EIConnection_002EState
    {
        [Token(Token = "0x60000EF")]
        [Address(RVA = "0x277D1E0", Offset = "0x277BBE0", VA = "0x18277D1E0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000EF token=0x60000EF RVA=0x277D1E0"); }
    }

    [Token(Token = "0x1700002A")]
    private DateTime _E000
    {
        [Token(Token = "0x60000F8")]
        [Address(RVA = "0x277D2A0", Offset = "0x277BCA0", VA = "0x18277D2A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F8 token=0x60000F8 RVA=0x277D2A0"); }
        [Token(Token = "0x60000F9")]
        [Address(RVA = "0x277D320", Offset = "0x277BD20", VA = "0x18277D320")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F9 token=0x60000F9 RVA=0x277D320"); }
    }

    [Token(Token = "0x14000007")]
    private event EventHandler<ConnectionLostedEventArgs> Comfort_002ENet_002EIConnection_002ELostedEvent
    {
        [Token(Token = "0x60000F0")]
        [Address(RVA = "0x277D200", Offset = "0x277BC00", VA = "0x18277D200", Slot = "9")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F0 token=0x60000F0 RVA=0x277D200"); }
        [Token(Token = "0x60000F1")]
        [Address(RVA = "0x277D220", Offset = "0x277BC20", VA = "0x18277D220", Slot = "10")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F1 token=0x60000F1 RVA=0x277D220"); }
    }

    [Token(Token = "0x14000008")]
    private event EventHandler<ConnectionRestoredEventArgs> Comfort_002ENet_002EIConnection_002ERestoredEvent
    {
        [Token(Token = "0x60000F2")]
        [Address(RVA = "0x277D240", Offset = "0x277BC40", VA = "0x18277D240", Slot = "11")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F2 token=0x60000F2 RVA=0x277D240"); }
        [Token(Token = "0x60000F3")]
        [Address(RVA = "0x277D220", Offset = "0x277BC20", VA = "0x18277D220", Slot = "12")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F3 token=0x60000F3 RVA=0x277D220"); }
    }

    [Token(Token = "0x14000009")]
    private event EventHandler<ConnectionClosingEventArgs> Comfort_002ENet_002EIConnection_002EClosingEvent
    {
        [Token(Token = "0x60000F4")]
        [Address(RVA = "0x277D260", Offset = "0x277BC60", VA = "0x18277D260", Slot = "13")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F4 token=0x60000F4 RVA=0x277D260"); }
        [Token(Token = "0x60000F5")]
        [Address(RVA = "0x277D220", Offset = "0x277BC20", VA = "0x18277D220", Slot = "14")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F5 token=0x60000F5 RVA=0x277D220"); }
    }

    [Token(Token = "0x1400000A")]
    private event EventHandler<ConnectionClosedEventArgs> Comfort_002ENet_002EIConnection_002EClosedEvent
    {
        [Token(Token = "0x60000F6")]
        [Address(RVA = "0x277D280", Offset = "0x277BC80", VA = "0x18277D280", Slot = "15")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F6 token=0x60000F6 RVA=0x277D280"); }
        [Token(Token = "0x60000F7")]
        [Address(RVA = "0x277D220", Offset = "0x277BC20", VA = "0x18277D220", Slot = "16")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F7 token=0x60000F7 RVA=0x277D220"); }
    }

    [Token(Token = "0x60000E4")]
    [Address(RVA = "0x277CE30", Offset = "0x277B830", VA = "0x18277CE30")]
    private _E01A(_E01B _E000, long _E001, string _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000E4 token=0x60000E4 RVA=0x277CE30");
    }

    [Token(Token = "0x60000EA")]
    [Address(RVA = "0x277D100", Offset = "0x277BB00", VA = "0x18277D100", Slot = "17")]
    private int Comfort_002ENet_002EIConnection_002ESend(ref ArraySegment<byte> segment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000EA token=0x60000EA RVA=0x277D100");
    }

    [Token(Token = "0x60000EB")]
    [Address(RVA = "0x277D100", Offset = "0x277BB00", VA = "0x18277D100", Slot = "18")]
    private int Comfort_002ENet_002EIConnection_002ESendUnreliable(ref ArraySegment<byte> segment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000EB token=0x60000EB RVA=0x277D100");
    }

    [Token(Token = "0x60000EE")]
    [Address(RVA = "0x277D1C0", Offset = "0x277BBC0", VA = "0x18277D1C0", Slot = "21")]
    private void Comfort_002ENet_002EIConnection_002EClose(ErrorCode errorCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000EE token=0x60000EE RVA=0x277D1C0");
    }
}

[Token(Token = "0x2000043")]
internal sealed class _E023 : IDispatchingScheduler
{
    [Token(Token = "0x400009E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly IUnityScheduller m__E000;

    [Token(Token = "0x400009F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly Queue<Action> _E001;

    [Token(Token = "0x40000A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private bool _E002;

    [Token(Token = "0x40000A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Action _E003;

    [Token(Token = "0x40000A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private DateTime _E004;

    [Token(Token = "0x40000A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private ulong _E005;

    [Token(Token = "0x40000A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action _E006;

    [Token(Token = "0x17000035")]
    internal IUnityScheduller _E000
    {
        [Token(Token = "0x600013D")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600013D token=0x600013D RVA=0x747140"); }
    }

    [Token(Token = "0x17000036")]
    public Action ReceiveAction
    {
        [Token(Token = "0x6000141")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000141 token=0x6000141 RVA=0x7397A0"); }
        [Token(Token = "0x6000142")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0", Slot = "7")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000142 token=0x6000142 RVA=0x7397B0"); }
    }

    [Token(Token = "0x17000037")]
    public Action PingAction
    {
        [Token(Token = "0x6000145")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0", Slot = "8")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000145 token=0x6000145 RVA=0x7246B0"); }
    }

    [Token(Token = "0x600013C")]
    [Address(RVA = "0x2780EC0", Offset = "0x277F8C0", VA = "0x182780EC0")]
    public _E023(IUnityScheduller _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600013C token=0x600013C RVA=0x2780EC0");
    }

    [Token(Token = "0x600013E")]
    [Address(RVA = "0x2781050", Offset = "0x277FA50", VA = "0x182781050", Slot = "4")]
    public void Execute(Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600013E token=0x600013E RVA=0x2781050");
    }

    [Token(Token = "0x600013F")]
    [Address(RVA = "0x2781050", Offset = "0x277FA50", VA = "0x182781050", Slot = "5")]
    public void ExecuteOnSchedule(Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600013F token=0x600013F RVA=0x2781050");
    }

    [Token(Token = "0x6000140")]
    [Address(RVA = "0x2781060", Offset = "0x277FA60", VA = "0x182781060", Slot = "6")]
    public void ScheduleExecution(Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000140 token=0x6000140 RVA=0x2781060");
    }

    [Token(Token = "0x6000143")]
    [Address(RVA = "0x27811E0", Offset = "0x277FBE0", VA = "0x1827811E0", Slot = "9")]
    public void TryReceive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000143 token=0x6000143 RVA=0x27811E0");
    }

    [Token(Token = "0x6000144")]
    [Address(RVA = "0x2781240", Offset = "0x277FC40", VA = "0x182781240")]
    private void _E000()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000144 token=0x6000144 RVA=0x2781240");
    }

    [Token(Token = "0x6000146")]
    [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "10")]
    public ulong GetFrameIndex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000146 token=0x6000146 RVA=0x72C150");
    }
}

[Token(Token = "0x2000044")]
internal sealed class _E024 : IFrameIndexer
{
    [Token(Token = "0x2000045")]
    [CompilerGenerated]
    private sealed class _E025
    {
        [Token(Token = "0x40000A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ulong _E000;

        [Token(Token = "0x600014E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E025()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600014E token=0x600014E RVA=0x6C2000");
        }

        [Token(Token = "0x600014F")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        internal ulong _E000()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600014F token=0x600014F RVA=0x747140");
        }
    }

    [Token(Token = "0x40000A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private Func<ulong> m__E000;

    [Token(Token = "0x40000A6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private ulong m__E001;

    [Token(Token = "0x40000A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private ulong _E002;

    [Token(Token = "0x17000038")]
    public ulong LocalIndex
    {
        [Token(Token = "0x6000148")]
        [Address(RVA = "0x7732C0", Offset = "0x771CC0", VA = "0x1807732C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000148 token=0x6000148 RVA=0x7732C0"); }
    }

    [Token(Token = "0x17000039")]
    public ulong EstimatedRemoteIndex
    {
        [Token(Token = "0x6000149")]
        [Address(RVA = "0x27815C0", Offset = "0x277FFC0", VA = "0x1827815C0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000149 token=0x6000149 RVA=0x27815C0"); }
    }

    [Token(Token = "0x1700003A")]
    public ulong RemoteIndex
    {
        [Token(Token = "0x600014A")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "5")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600014A token=0x600014A RVA=0x710A10"); }
        [Token(Token = "0x600014B")]
        [Address(RVA = "0xE4E350", Offset = "0xE4CD50", VA = "0x180E4E350")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600014B token=0x600014B RVA=0xE4E350"); }
    }

    [Token(Token = "0x6000147")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public _E024(Func<ulong> _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000147 token=0x6000147 RVA=0x700780");
    }

    [Token(Token = "0x600014C")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
    public bool _E000(ulong _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600014C token=0x600014C RVA=0x746A10");
    }

    [Token(Token = "0x600014D")]
    [Address(RVA = "0x2781600", Offset = "0x2780000", VA = "0x182781600")]
    public void _E001()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600014D token=0x600014D RVA=0x2781600");
    }
}

[Token(Token = "0x200005B")]
internal enum _E02C : byte
{
    [Token(Token = "0x40000FC")]
    _E000,

    [Token(Token = "0x40000FD")]
    _E001,

    [Token(Token = "0x40000FE")]
    _E002,
}

[Token(Token = "0x200005C")]
internal delegate void _E02D(BinaryWriter _E000, IPipe _E001, object _E002);

[Token(Token = "0x200005D")]
internal delegate object _E02E(BinaryReader _E000, IPipe _E001);

[Token(Token = "0x200005E")]
internal interface _E02F
{
    [Token(Token = "0x6000215")]
    _E02D _E001(Type _E000);

    [Token(Token = "0x6000216")]
    bool _E002(Type _E000);
}

[Token(Token = "0x200005F")]
internal interface _E030 : ICommunicationErrorHandler
{
    [Token(Token = "0x6000217")]
    _E02E _E004(Type _E000);
}

[Token(Token = "0x2000060")]
internal static class _E031
{
    [Token(Token = "0x2000061")]
    internal static class _E032
    {
        [Token(Token = "0x2000062")]
        [CompilerGenerated]
        private sealed class _E033
        {
            [Token(Token = "0x40000FF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Func<BinaryReader, object> _E000;

            [Token(Token = "0x600021A")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _E033()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600021A token=0x600021A RVA=0x6C2000");
            }

            [Token(Token = "0x600021B")]
            [Address(RVA = "0x278A700", Offset = "0x2789100", VA = "0x18278A700")]
            internal object _E000(BinaryReader _E000, IPipe _E001)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600021B token=0x600021B RVA=0x278A700");
            }
        }

        [Token(Token = "0x6000219")]
        [Address(RVA = "0x278A2C0", Offset = "0x2788CC0", VA = "0x18278A2C0")]
        internal static _E02E Create(Type type, _E030 codeFactory)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000219 token=0x6000219 RVA=0x278A2C0");
        }
    }

    [Token(Token = "0x2000063")]
    private static class _E034
    {
        [Token(Token = "0x2000064")]
        [CompilerGenerated]
        private sealed class _E035
        {
            [Token(Token = "0x4000100")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public _E072 _E000;

            [Token(Token = "0x4000101")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public ProxyFactory _E001;

            [Token(Token = "0x600021D")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _E035()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600021D token=0x600021D RVA=0x6C2000");
            }

            [Token(Token = "0x600021E")]
            [Address(RVA = "0x278A8C0", Offset = "0x27892C0", VA = "0x18278A8C0")]
            internal object _E000(BinaryReader _E000, IPipe _E001)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600021E token=0x600021E RVA=0x278A8C0");
            }
        }

        [Token(Token = "0x600021C")]
        [Address(RVA = "0x278A730", Offset = "0x2789130", VA = "0x18278A730")]
        internal static _E02E Create(Type type, _E072 codeFactory)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600021C token=0x600021C RVA=0x278A730");
        }
    }

    [Token(Token = "0x2000065")]
    private static class _E036
    {
        [Token(Token = "0x2000066")]
        [CompilerGenerated]
        private sealed class _E037
        {
            [Token(Token = "0x4000102")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Type _E000;

            [Token(Token = "0x4000103")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public _E02E _E001;

            [Token(Token = "0x6000220")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _E037()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000220 token=0x6000220 RVA=0x6C2000");
            }

            [Token(Token = "0x6000221")]
            [Address(RVA = "0x278ABE0", Offset = "0x27895E0", VA = "0x18278ABE0")]
            internal object _E000(BinaryReader _E000, IPipe _E001)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000221 token=0x6000221 RVA=0x278ABE0");
            }
        }

        [Token(Token = "0x600021F")]
        [Address(RVA = "0x278AA30", Offset = "0x2789430", VA = "0x18278AA30")]
        internal static _E02E Create(Type type, _E030 codeFactory)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600021F token=0x600021F RVA=0x278AA30");
        }
    }

    [Token(Token = "0x2000067")]
    private static class _E038
    {
        [Token(Token = "0x2000068")]
        [CompilerGenerated]
        private sealed class _E039
        {
            [Token(Token = "0x4000104")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Type _E000;

            [Token(Token = "0x4000105")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public _E02E _E001;

            [Token(Token = "0x6000223")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _E039()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000223 token=0x6000223 RVA=0x6C2000");
            }

            [Token(Token = "0x6000224")]
            [Address(RVA = "0x278AEB0", Offset = "0x27898B0", VA = "0x18278AEB0")]
            internal object _E000(BinaryReader _E000, IPipe _E001)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000224 token=0x6000224 RVA=0x278AEB0");
            }
        }

        [Token(Token = "0x6000222")]
        [Address(RVA = "0x278ACC0", Offset = "0x27896C0", VA = "0x18278ACC0")]
        internal static _E02E Create(Type type, _E030 codeFactory)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000222 token=0x6000222 RVA=0x278ACC0");
        }
    }

    [Token(Token = "0x2000069")]
    private static class _E03A
    {
        [Token(Token = "0x200006A")]
        [CompilerGenerated]
        private sealed class _E03B
        {
            [Token(Token = "0x4000106")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Func<BinaryReader, object> _E000;

            [Token(Token = "0x4000107")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public Type _E001;

            [Token(Token = "0x6000226")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _E03B()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000226 token=0x6000226 RVA=0x6C2000");
            }

            [Token(Token = "0x6000227")]
            [Address(RVA = "0x278B2E0", Offset = "0x2789CE0", VA = "0x18278B2E0")]
            internal object _E000(BinaryReader _E000, IPipe _E001)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000227 token=0x6000227 RVA=0x278B2E0");
            }
        }

        [Token(Token = "0x6000225")]
        [Address(RVA = "0x278B0F0", Offset = "0x2789AF0", VA = "0x18278B0F0")]
        internal static _E02E Create(Type type)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000225 token=0x6000225 RVA=0x278B0F0");
        }
    }

    [Token(Token = "0x200006B")]
    private static class _E03C
    {
        [Token(Token = "0x200006C")]
        private delegate void _E03D(ref object _E000, BinaryReader _E001, IPipe _E002);

        [Token(Token = "0x200006D")]
        [CompilerGenerated]
        private sealed class _E03E
        {
            [Token(Token = "0x4000108")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Type _E000;

            [Token(Token = "0x4000109")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public IEnumerable<_E03D> _E001;

            [Token(Token = "0x400010A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _E030 _E002;

            [Token(Token = "0x6000230")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _E03E()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000230 token=0x6000230 RVA=0x6C2000");
            }

            [Token(Token = "0x6000231")]
            [Address(RVA = "0x278C130", Offset = "0x278AB30", VA = "0x18278C130")]
            internal object _E000(BinaryReader _E000, IPipe _E001)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000231 token=0x6000231 RVA=0x278C130");
            }
        }

        [Token(Token = "0x200006E")]
        [CompilerGenerated]
        private sealed class _E03F
        {
            [Token(Token = "0x400010B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public _E030 _E000;

            [Token(Token = "0x400010C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public Func<PropertyInfo, _E03D> _E001;

            [Token(Token = "0x400010D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public Func<FieldInfo, _E03D> _E002;

            [Token(Token = "0x6000232")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _E03F()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000232 token=0x6000232 RVA=0x6C2000");
            }

            [Token(Token = "0x6000233")]
            [Address(RVA = "0x278C3E0", Offset = "0x278ADE0", VA = "0x18278C3E0")]
            internal _E03D _E000(PropertyInfo _E000)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000233 token=0x6000233 RVA=0x278C3E0");
            }

            [Token(Token = "0x6000234")]
            [Address(RVA = "0x278C400", Offset = "0x278AE00", VA = "0x18278C400")]
            internal _E03D _E001(FieldInfo _E000)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000234 token=0x6000234 RVA=0x278C400");
            }
        }

        [Serializable]
        [Token(Token = "0x200006F")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x400010E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x400010F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public static Func<PropertyInfo, bool> _003C_003E9__2_0;

            [Token(Token = "0x4000110")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public static Func<FieldInfo, bool> _003C_003E9__2_2;

            [Token(Token = "0x6000235")]
            [Address(RVA = "0x278C420", Offset = "0x278AE20", VA = "0x18278C420")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000235 token=0x6000235 RVA=0x278C420");
            }

            [Token(Token = "0x6000236")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000236 token=0x6000236 RVA=0x6C2000");
            }

            [Token(Token = "0x6000237")]
            [Address(RVA = "0x278C4C0", Offset = "0x278AEC0", VA = "0x18278C4C0")]
            internal bool _E000(PropertyInfo _E000)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000237 token=0x6000237 RVA=0x278C4C0");
            }

            [Token(Token = "0x6000238")]
            [Address(RVA = "0x278C510", Offset = "0x278AF10", VA = "0x18278C510")]
            internal bool _E001(FieldInfo _E000)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000238 token=0x6000238 RVA=0x278C510");
            }
        }

        [Token(Token = "0x2000070")]
        [CompilerGenerated]
        private sealed class _E040
        {
            [Token(Token = "0x4000111")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public _E02E _E000;

            [Token(Token = "0x4000112")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public PropertyInfo _E001;

            [Token(Token = "0x6000239")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _E040()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000239 token=0x6000239 RVA=0x6C2000");
            }

            [Token(Token = "0x600023A")]
            [Address(RVA = "0x278C570", Offset = "0x278AF70", VA = "0x18278C570")]
            internal void _E000(ref object _E000, BinaryReader _E001, IPipe _E002)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600023A token=0x600023A RVA=0x278C570");
            }
        }

        [Token(Token = "0x2000071")]
        [CompilerGenerated]
        private sealed class _E041
        {
            [Token(Token = "0x4000113")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public _E02E _E000;

            [Token(Token = "0x4000114")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public FieldInfo _E001;

            [Token(Token = "0x600023B")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _E041()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600023B token=0x600023B RVA=0x6C2000");
            }

            [Token(Token = "0x600023C")]
            [Address(RVA = "0x278C5E0", Offset = "0x278AFE0", VA = "0x18278C5E0")]
            internal void _E000(ref object _E000, BinaryReader _E001, IPipe _E002)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600023C token=0x600023C RVA=0x278C5E0");
            }
        }

        [Token(Token = "0x6000228")]
        [Address(RVA = "0x278B370", Offset = "0x2789D70", VA = "0x18278B370")]
        internal static _E02E Create(Type type, _E030 codeFactory)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000228 token=0x6000228 RVA=0x278B370");
        }

        [Token(Token = "0x6000229")]
        [Address(RVA = "0x278B540", Offset = "0x2789F40", VA = "0x18278B540")]
        private static IEnumerable<_E03D> _E000(Type _E000, _E030 _E001)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000229 token=0x6000229 RVA=0x278B540");
        }

        [Token(Token = "0x600022A")]
        [Address(RVA = "0x278BD90", Offset = "0x278A790", VA = "0x18278BD90")]
        private static _E03D _E001(PropertyInfo _E000, _E030 _E001)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600022A token=0x600022A RVA=0x278BD90");
        }

        [Token(Token = "0x600022B")]
        [Address(RVA = "0x278BF40", Offset = "0x278A940", VA = "0x18278BF40")]
        private static _E03D _E002(FieldInfo _E000, _E030 _E001)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600022B token=0x600022B RVA=0x278BF40");
        }
    }

    [Token(Token = "0x6000218")]
    [Address(RVA = "0x2789FD0", Offset = "0x27889D0", VA = "0x182789FD0")]
    internal static _E02E _E000(this Type _E000, _E072 _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000218 token=0x6000218 RVA=0x2789FD0");
    }
}

[Token(Token = "0x200007A")]
internal static class _E043
{
    [Token(Token = "0x200007B")]
    [CompilerGenerated]
    private sealed class _E044
    {
        [Token(Token = "0x4000119")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int _E000;

        [Token(Token = "0x600027C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E044()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600027C token=0x600027C RVA=0x6C2000");
        }

        [Token(Token = "0x600027D")]
        [Address(RVA = "0x278E7E0", Offset = "0x278D1E0", VA = "0x18278E7E0")]
        internal int _E000(MethodBase _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600027D token=0x600027D RVA=0x278E7E0");
        }
    }

    [Serializable]
    [Token(Token = "0x200007C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400011A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400011B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<MethodBase, MethodBase> _003C_003E9__3_0;

        [Token(Token = "0x400011C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<ParameterInfo, Type> _003C_003E9__7_0;

        [Token(Token = "0x600027E")]
        [Address(RVA = "0x278E7F0", Offset = "0x278D1F0", VA = "0x18278E7F0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600027E token=0x600027E RVA=0x278E7F0");
        }

        [Token(Token = "0x600027F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600027F token=0x600027F RVA=0x6C2000");
        }

        [Token(Token = "0x6000280")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal MethodBase _E000(MethodBase _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000280 token=0x6000280 RVA=0x7BF0C0");
        }

        [Token(Token = "0x6000281")]
        [Address(RVA = "0x1DC8830", Offset = "0x1DC7230", VA = "0x181DC8830")]
        internal Type _E001(ParameterInfo _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000281 token=0x6000281 RVA=0x1DC8830");
        }
    }

    [Token(Token = "0x200007D")]
    [CompilerGenerated]
    private sealed class _E045
    {
        [Token(Token = "0x400011D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Type _E000;

        [Token(Token = "0x6000282")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E045()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000282 token=0x6000282 RVA=0x6C2000");
        }

        [Token(Token = "0x6000283")]
        [Address(RVA = "0xB01860", Offset = "0xB00260", VA = "0x180B01860")]
        internal bool _E000(Type _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000283 token=0x6000283 RVA=0xB01860");
        }
    }

    [Token(Token = "0x600026F")]
    [Address(RVA = "0x278CA30", Offset = "0x278B430", VA = "0x18278CA30")]
    public static Type _E000(this MethodInfo _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600026F token=0x600026F RVA=0x278CA30");
    }

    [Token(Token = "0x6000270")]
    [Address(RVA = "0x278D200", Offset = "0x278BC00", VA = "0x18278D200")]
    public static List<MethodInfo> _E001(this Type _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000270 token=0x6000270 RVA=0x278D200");
    }

    [Token(Token = "0x6000271")]
    [Address(RVA = "0x278D280", Offset = "0x278BC80", VA = "0x18278D280")]
    private static void _E002(Type _E000, List<MethodInfo> _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000271 token=0x6000271 RVA=0x278D280");
    }

    [Token(Token = "0x6000272")]
    [Address(RVA = "0x278D390", Offset = "0x278BD90", VA = "0x18278D390")]
    public static Dictionary<MethodBase, int> _E003(this Type _E000, Type _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000272 token=0x6000272 RVA=0x278D390");
    }

    [Token(Token = "0x6000273")]
    [Address(RVA = "0x278D600", Offset = "0x278C000", VA = "0x18278D600")]
    private static void _E004(Type _E000, Type _E001, List<MethodBase> _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000273 token=0x6000273 RVA=0x278D600");
    }

    [Token(Token = "0x6000274")]
    [Address(RVA = "0x278D730", Offset = "0x278C130", VA = "0x18278D730")]
    public static int _E005(this IDictionary<long, Type> _E000, ref int _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000274 token=0x6000274 RVA=0x278D730");
    }

    [Token(Token = "0x6000275")]
    [Address(RVA = "0x278D980", Offset = "0x278C380", VA = "0x18278D980")]
    private static int _E006(this Type _E000, IDictionary<long, Type> _E001, ref int _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000275 token=0x6000275 RVA=0x278D980");
    }

    [Token(Token = "0x6000276")]
    [Address(RVA = "0x278DF00", Offset = "0x278C900", VA = "0x18278DF00")]
    private static int _E007(this MethodInfo _E000, IDictionary<long, Type> _E001, ref int _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000276 token=0x6000276 RVA=0x278DF00");
    }

    [Token(Token = "0x6000277")]
    [Address(RVA = "0x278E270", Offset = "0x278CC70", VA = "0x18278E270")]
    private static int _E008(this string _E000, ref int _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000277 token=0x6000277 RVA=0x278E270");
    }

    [Token(Token = "0x6000278")]
    [Address(RVA = "0x278E2E0", Offset = "0x278CCE0", VA = "0x18278E2E0")]
    public static void _E009(this BinaryWriter _E000, Type _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000278 token=0x6000278 RVA=0x278E2E0");
    }

    [Token(Token = "0x6000279")]
    [Address(RVA = "0x278E3A0", Offset = "0x278CDA0", VA = "0x18278E3A0")]
    public static Type _E00A(this BinaryReader _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000279 token=0x6000279 RVA=0x278E3A0");
    }

    [Token(Token = "0x600027A")]
    [Address(RVA = "0x278E4F0", Offset = "0x278CEF0", VA = "0x18278E4F0")]
    public static Type _E00B(this BinaryReader _E000, Type _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600027A token=0x600027A RVA=0x278E4F0");
    }

    [Token(Token = "0x600027B")]
    [Address(RVA = "0x278E670", Offset = "0x278D070", VA = "0x18278E670")]
    private static Type _E00C(string _E000, Type _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600027B token=0x600027B RVA=0x278E670");
    }
}

[Token(Token = "0x200007E")]
internal sealed class _E046 : ITypesRegistry
{
    [Token(Token = "0x200007F")]
    [CompilerGenerated]
    private sealed class _E047
    {
        [Token(Token = "0x4000123")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public long _E000;

        [Token(Token = "0x600028A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E047()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600028A token=0x600028A RVA=0x6C2000");
        }

        [Token(Token = "0x600028B")]
        [Address(RVA = "0x278F1F0", Offset = "0x278DBF0", VA = "0x18278F1F0")]
        internal long _E000(Type _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600028B token=0x600028B RVA=0x278F1F0");
        }
    }

    [Serializable]
    [Token(Token = "0x2000080")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000124")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000125")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Type, Type> _003C_003E9__5_0;

        [Token(Token = "0x4000126")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<Type, long>, long> _003C_003E9__5_2;

        [Token(Token = "0x4000127")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<KeyValuePair<Type, long>, Type> _003C_003E9__5_3;

        [Token(Token = "0x600028C")]
        [Address(RVA = "0x278F200", Offset = "0x278DC00", VA = "0x18278F200")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600028C token=0x600028C RVA=0x278F200");
        }

        [Token(Token = "0x600028D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600028D token=0x600028D RVA=0x6C2000");
        }

        [Token(Token = "0x600028E")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal Type _E000(Type _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600028E token=0x600028E RVA=0x7BF0C0");
        }

        [Token(Token = "0x600028F")]
        [Address(RVA = "0x278F2A0", Offset = "0x278DCA0", VA = "0x18278F2A0")]
        internal long _E001(KeyValuePair<Type, long> _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600028F token=0x600028F RVA=0x278F2A0");
        }

        [Token(Token = "0x6000290")]
        [Address(RVA = "0x278F2E0", Offset = "0x278DCE0", VA = "0x18278F2E0")]
        internal Type _E002(KeyValuePair<Type, long> _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000290 token=0x6000290 RVA=0x278F2E0");
        }
    }

    [Token(Token = "0x400011E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly Type[] _E000;

    [Token(Token = "0x400011F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly Dictionary<Type, long> _E001;

    [Token(Token = "0x4000120")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly Dictionary<long, Type> _E002;

    [Token(Token = "0x4000121")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly int _E003;

    [Token(Token = "0x4000122")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    private readonly int _E004;

    [Token(Token = "0x17000045")]
    public Type[] Categories
    {
        [Token(Token = "0x6000285")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000285 token=0x6000285 RVA=0x747140"); }
    }

    [Token(Token = "0x17000046")]
    public int ProtocolCrc
    {
        [Token(Token = "0x6000286")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000286 token=0x6000286 RVA=0x75EB90"); }
    }

    [Token(Token = "0x17000047")]
    public int ProtocolCheckSum
    {
        [Token(Token = "0x6000287")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000287 token=0x6000287 RVA=0x871A50"); }
    }

    [Token(Token = "0x6000284")]
    [Address(RVA = "0x278E890", Offset = "0x278D290", VA = "0x18278E890")]
    internal _E046(Type[] _E000, IEnumerable<Type> _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000284 token=0x6000284 RVA=0x278E890");
    }

    [Token(Token = "0x6000288")]
    [Address(RVA = "0x278EF80", Offset = "0x278D980", VA = "0x18278EF80", Slot = "8")]
    public Type GetType(long id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000288 token=0x6000288 RVA=0x278EF80");
    }

    [Token(Token = "0x6000289")]
    [Address(RVA = "0x278EFF0", Offset = "0x278D9F0", VA = "0x18278EFF0", Slot = "7")]
    public long Identifier(Type type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000289 token=0x6000289 RVA=0x278EFF0");
    }
}

[Token(Token = "0x2000084")]
internal interface _E048
{
    [Token(Token = "0x17000048")]
    long _E001
    {
        [Token(Token = "0x60002A3")]
        get;
    }

    [Token(Token = "0x60002A4")]
    void _E000(BinaryReader _E000, IPipe _E001);

    [Token(Token = "0x60002A5")]
    void _E005();
}

[Token(Token = "0x2000085")]
internal sealed class _E049 : _E048
{
    [Token(Token = "0x400012D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private Delegate _E000;

    [Token(Token = "0x400012E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private long m__E001;

    [Token(Token = "0x17000049")]
    public long _E001
    {
        [Token(Token = "0x60002A7")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002A7 token=0x60002A7 RVA=0x765DD0"); }
        [Token(Token = "0x60002A8")]
        [Address(RVA = "0xE105A0", Offset = "0xE0EFA0", VA = "0x180E105A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002A8 token=0x60002A8 RVA=0xE105A0"); }
    }

    [Token(Token = "0x60002A6")]
    [Address(RVA = "0x2791260", Offset = "0x278FC60", VA = "0x182791260")]
    internal _E049(long _E000, Delegate _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002A6 token=0x60002A6 RVA=0x2791260");
    }

    [Token(Token = "0x60002A9")]
    [Address(RVA = "0xDFA340", Offset = "0xDF8D40", VA = "0x180DFA340", Slot = "6")]
    private void Comfort_002ECommunication_002EWrappers_002EIWrapper_002E_E005()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002A9 token=0x60002A9 RVA=0xDFA340");
    }

    [Token(Token = "0x60002AA")]
    [Address(RVA = "0x27912C0", Offset = "0x278FCC0", VA = "0x1827912C0", Slot = "5")]
    private void Comfort_002ECommunication_002EWrappers_002EIWrapper_002E_E000(BinaryReader _E000, IPipe _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002AA token=0x60002AA RVA=0x27912C0");
    }
}

[Token(Token = "0x2000086")]
internal sealed class _E04A : _E048
{
    [Token(Token = "0x400012F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private Delegate _E000;

    [Token(Token = "0x4000130")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private _E02E m__E001;

    [Token(Token = "0x4000131")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private Func<object> _E002;

    [Token(Token = "0x4000132")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private long _E003;

    [Token(Token = "0x1700004A")]
    public long _E001
    {
        [Token(Token = "0x60002AC")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002AC token=0x60002AC RVA=0x7246A0"); }
        [Token(Token = "0x60002AD")]
        [Address(RVA = "0xEBD8D0", Offset = "0xEBC2D0", VA = "0x180EBD8D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002AD token=0x60002AD RVA=0xEBD8D0"); }
    }

    [Token(Token = "0x60002AB")]
    [Address(RVA = "0x2791330", Offset = "0x278FD30", VA = "0x182791330")]
    internal _E04A(long _E000, Delegate _E001, _E02E _E002, Func<object> _E003)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002AB token=0x60002AB RVA=0x2791330");
    }

    [Token(Token = "0x60002AE")]
    [Address(RVA = "0x2791450", Offset = "0x278FE50", VA = "0x182791450", Slot = "6")]
    private void Comfort_002ECommunication_002EWrappers_002EIWrapper_002E_E005()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002AE token=0x60002AE RVA=0x2791450");
    }

    [Token(Token = "0x60002AF")]
    [Address(RVA = "0x27916D0", Offset = "0x27900D0", VA = "0x1827916D0", Slot = "5")]
    private void Comfort_002ECommunication_002EWrappers_002EIWrapper_002E_E000(BinaryReader _E000, IPipe _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002AF token=0x60002AF RVA=0x27916D0");
    }
}

[Token(Token = "0x2000087")]
internal sealed class _E04B : _E048
{
    [Token(Token = "0x4000133")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private Delegate _E000;

    [Token(Token = "0x4000134")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private _E02E m__E001;

    [Token(Token = "0x4000135")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private _E02E _E002;

    [Token(Token = "0x4000136")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private long _E003;

    [Token(Token = "0x1700004B")]
    public long _E001
    {
        [Token(Token = "0x60002B1")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B1 token=0x60002B1 RVA=0x7246A0"); }
        [Token(Token = "0x60002B2")]
        [Address(RVA = "0xEBD8D0", Offset = "0xEBC2D0", VA = "0x180EBD8D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B2 token=0x60002B2 RVA=0xEBD8D0"); }
    }

    [Token(Token = "0x60002B0")]
    [Address(RVA = "0x2791330", Offset = "0x278FD30", VA = "0x182791330")]
    internal _E04B(long _E000, Delegate _E001, _E02E _E002, _E02E _E003)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B0 token=0x60002B0 RVA=0x2791330");
    }

    [Token(Token = "0x60002B3")]
    [Address(RVA = "0x27918D0", Offset = "0x27902D0", VA = "0x1827918D0", Slot = "6")]
    private void Comfort_002ECommunication_002EWrappers_002EIWrapper_002E_E005()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B3 token=0x60002B3 RVA=0x27918D0");
    }

    [Token(Token = "0x60002B4")]
    [Address(RVA = "0x27919F0", Offset = "0x27903F0", VA = "0x1827919F0", Slot = "5")]
    private void Comfort_002ECommunication_002EWrappers_002EIWrapper_002E_E000(BinaryReader _E000, IPipe _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B4 token=0x60002B4 RVA=0x27919F0");
    }
}

[Token(Token = "0x2000088")]
internal sealed class _E04C : _E048
{
    [Token(Token = "0x4000137")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private Delegate _E000;

    [Token(Token = "0x4000138")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private _E02E m__E001;

    [Token(Token = "0x4000139")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private _E02E _E002;

    [Token(Token = "0x400013A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private _E02E _E003;

    [Token(Token = "0x400013B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private long _E004;

    [Token(Token = "0x1700004C")]
    public long _E001
    {
        [Token(Token = "0x60002B6")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B6 token=0x60002B6 RVA=0x78C440"); }
        [Token(Token = "0x60002B7")]
        [Address(RVA = "0x12244D0", Offset = "0x1222ED0", VA = "0x1812244D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B7 token=0x60002B7 RVA=0x12244D0"); }
    }

    [Token(Token = "0x60002B5")]
    [Address(RVA = "0x2791B50", Offset = "0x2790550", VA = "0x182791B50")]
    internal _E04C(long _E000, Delegate _E001, _E02E _E002, _E02E _E003, _E02E _E004)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B5 token=0x60002B5 RVA=0x2791B50");
    }

    [Token(Token = "0x60002B8")]
    [Address(RVA = "0x2791CD0", Offset = "0x27906D0", VA = "0x182791CD0", Slot = "6")]
    private void Comfort_002ECommunication_002EWrappers_002EIWrapper_002E_E005()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B8 token=0x60002B8 RVA=0x2791CD0");
    }

    [Token(Token = "0x60002B9")]
    [Address(RVA = "0x2791E40", Offset = "0x2790840", VA = "0x182791E40", Slot = "5")]
    private void Comfort_002ECommunication_002EWrappers_002EIWrapper_002E_E000(BinaryReader _E000, IPipe _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002B9 token=0x60002B9 RVA=0x2791E40");
    }
}

[Token(Token = "0x2000089")]
internal sealed class _E04D : _E048
{
    [Token(Token = "0x400013C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private Delegate _E000;

    [Token(Token = "0x400013D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private _E02E m__E001;

    [Token(Token = "0x400013E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private _E02E _E002;

    [Token(Token = "0x400013F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private _E02E _E003;

    [Token(Token = "0x4000140")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private _E02E _E004;

    [Token(Token = "0x4000141")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private long _E005;

    [Token(Token = "0x1700004D")]
    public long _E001
    {
        [Token(Token = "0x60002BB")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002BB token=0x60002BB RVA=0x72C150"); }
        [Token(Token = "0x60002BC")]
        [Address(RVA = "0xE83430", Offset = "0xE81E30", VA = "0x180E83430")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002BC token=0x60002BC RVA=0xE83430"); }
    }

    [Token(Token = "0x60002BA")]
    [Address(RVA = "0x2792010", Offset = "0x2790A10", VA = "0x182792010")]
    internal _E04D(long _E000, Delegate _E001, _E02E _E002, _E02E _E003, _E02E _E004, _E02E _E005)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002BA token=0x60002BA RVA=0x2792010");
    }

    [Token(Token = "0x60002BD")]
    [Address(RVA = "0x27921E0", Offset = "0x2790BE0", VA = "0x1827921E0", Slot = "6")]
    private void Comfort_002ECommunication_002EWrappers_002EIWrapper_002E_E005()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002BD token=0x60002BD RVA=0x27921E0");
    }

    [Token(Token = "0x60002BE")]
    [Address(RVA = "0x27923A0", Offset = "0x2790DA0", VA = "0x1827923A0", Slot = "5")]
    private void Comfort_002ECommunication_002EWrappers_002EIWrapper_002E_E000(BinaryReader _E000, IPipe _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002BE token=0x60002BE RVA=0x27923A0");
    }
}

[Token(Token = "0x200008A")]
internal sealed class _E04E : _E048
{
    [Token(Token = "0x4000142")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private _E048[] m__E000;

    [Token(Token = "0x4000143")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private long m__E001;

    [Token(Token = "0x1700004E")]
    public long _E001
    {
        [Token(Token = "0x60002C0")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C0 token=0x60002C0 RVA=0x765DD0"); }
        [Token(Token = "0x60002C1")]
        [Address(RVA = "0xE105A0", Offset = "0xE0EFA0", VA = "0x180E105A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C1 token=0x60002C1 RVA=0xE105A0"); }
    }

    [Token(Token = "0x60002BF")]
    [Address(RVA = "0x2791260", Offset = "0x278FC60", VA = "0x182791260")]
    public _E04E(long _E000, _E048[] _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002BF token=0x60002BF RVA=0x2791260");
    }

    [Token(Token = "0x60002C2")]
    [Address(RVA = "0x27925C0", Offset = "0x2790FC0", VA = "0x1827925C0", Slot = "5")]
    public void _E000(BinaryReader _E000, IPipe _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C2 token=0x60002C2 RVA=0x27925C0");
    }

    [Token(Token = "0x60002C3")]
    [Address(RVA = "0xDFA340", Offset = "0xDF8D40", VA = "0x180DFA340", Slot = "6")]
    public void _E005()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C3 token=0x60002C3 RVA=0xDFA340");
    }
}

[Token(Token = "0x200008B")]
internal sealed class _E04F : _E048
{
    [Token(Token = "0x4000144")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private IRemoteCommunicator _E000;

    [Token(Token = "0x4000145")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private long m__E001;

    [Token(Token = "0x1700004F")]
    public long _E001
    {
        [Token(Token = "0x60002C6")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C6 token=0x60002C6 RVA=0x765DD0"); }
        [Token(Token = "0x60002C7")]
        [Address(RVA = "0xE105A0", Offset = "0xE0EFA0", VA = "0x180E105A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C7 token=0x60002C7 RVA=0xE105A0"); }
    }

    [Token(Token = "0x60002C4")]
    [Address(RVA = "0x2792660", Offset = "0x2791060", VA = "0x182792660")]
    internal static _E048 Create(long registryId, IRemoteCommunicator target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C4 token=0x60002C4 RVA=0x2792660");
    }

    [Token(Token = "0x60002C5")]
    [Address(RVA = "0x2791260", Offset = "0x278FC60", VA = "0x182791260")]
    private _E04F(long _E000, IRemoteCommunicator _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C5 token=0x60002C5 RVA=0x2791260");
    }

    [Token(Token = "0x60002C8")]
    [Address(RVA = "0x2792700", Offset = "0x2791100", VA = "0x182792700", Slot = "5")]
    private void Comfort_002ECommunication_002EWrappers_002EIWrapper_002E_E000(BinaryReader _E000, IPipe _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C8 token=0x60002C8 RVA=0x2792700");
    }

    [Token(Token = "0x60002C9")]
    [Address(RVA = "0xDFA340", Offset = "0xDF8D40", VA = "0x180DFA340", Slot = "6")]
    public void _E005()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002C9 token=0x60002C9 RVA=0xDFA340");
    }
}

[Token(Token = "0x200008C")]
internal static class _E050
{
    [Token(Token = "0x200008D")]
    [CompilerGenerated]
    private sealed class _E051
    {
        [Token(Token = "0x4000146")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public List<MethodInfo> _E000;

        [Token(Token = "0x4000147")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Type[] _E001;

        [Token(Token = "0x4000148")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public _E071[] _E002;

        [Token(Token = "0x4000149")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public long _E003;

        [Token(Token = "0x60002D3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E051()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D3 token=0x60002D3 RVA=0x6C2000");
        }

        [Token(Token = "0x60002D4")]
        [Address(RVA = "0x27944A0", Offset = "0x2792EA0", VA = "0x1827944A0")]
        internal _E048 _E000(object _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D4 token=0x60002D4 RVA=0x27944A0");
        }
    }

    [Token(Token = "0x200008E")]
    [CompilerGenerated]
    private sealed class _E052
    {
        [Token(Token = "0x400014A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int _E000;

        [Token(Token = "0x400014B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public object _E001;

        [Token(Token = "0x400014C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public _E051 _E002;

        [Token(Token = "0x60002D5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E052()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D5 token=0x60002D5 RVA=0x6C2000");
        }

        [Token(Token = "0x60002D6")]
        [Address(RVA = "0x2794740", Offset = "0x2793140", VA = "0x182794740")]
        internal _E048 _E000(MethodInfo _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D6 token=0x60002D6 RVA=0x2794740");
        }
    }

    [Token(Token = "0x200008F")]
    [CompilerGenerated]
    private sealed class _E053
    {
        [Token(Token = "0x400014D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public long _E000;

        [Token(Token = "0x60002D7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E053()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D7 token=0x60002D7 RVA=0x6C2000");
        }

        [Token(Token = "0x60002D8")]
        [Address(RVA = "0x27947E0", Offset = "0x27931E0", VA = "0x1827947E0")]
        internal _E048 _E000(object _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D8 token=0x60002D8 RVA=0x27947E0");
        }
    }

    [Token(Token = "0x2000090")]
    [CompilerGenerated]
    private sealed class _E054
    {
        [Token(Token = "0x400014E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public long _E000;

        [Token(Token = "0x400014F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _E02E _E001;

        [Token(Token = "0x4000150")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Func<object> _E002;

        [Token(Token = "0x60002D9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E054()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D9 token=0x60002D9 RVA=0x6C2000");
        }

        [Token(Token = "0x60002DA")]
        [Address(RVA = "0x27948F0", Offset = "0x27932F0", VA = "0x1827948F0")]
        internal _E048 _E000(object _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002DA token=0x60002DA RVA=0x27948F0");
        }
    }

    [Token(Token = "0x2000091")]
    [CompilerGenerated]
    private sealed class _E055
    {
        [Token(Token = "0x4000151")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public long _E000;

        [Token(Token = "0x4000152")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _E02E _E001;

        [Token(Token = "0x4000153")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public _E02E _E002;

        [Token(Token = "0x60002DB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E055()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002DB token=0x60002DB RVA=0x6C2000");
        }

        [Token(Token = "0x60002DC")]
        [Address(RVA = "0x2794AD0", Offset = "0x27934D0", VA = "0x182794AD0")]
        internal _E048 _E000(object _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002DC token=0x60002DC RVA=0x2794AD0");
        }
    }

    [Token(Token = "0x2000092")]
    [CompilerGenerated]
    private sealed class _E056
    {
        [Token(Token = "0x4000154")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public long _E000;

        [Token(Token = "0x4000155")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _E02E _E001;

        [Token(Token = "0x4000156")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public _E02E _E002;

        [Token(Token = "0x4000157")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public _E02E _E003;

        [Token(Token = "0x60002DD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E056()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002DD token=0x60002DD RVA=0x6C2000");
        }

        [Token(Token = "0x60002DE")]
        [Address(RVA = "0x2794CB0", Offset = "0x27936B0", VA = "0x182794CB0")]
        internal _E048 _E000(object _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002DE token=0x60002DE RVA=0x2794CB0");
        }
    }

    [Token(Token = "0x2000093")]
    [CompilerGenerated]
    private sealed class _E057
    {
        [Token(Token = "0x4000158")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public long _E000;

        [Token(Token = "0x4000159")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _E02E _E001;

        [Token(Token = "0x400015A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public _E02E _E002;

        [Token(Token = "0x400015B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public _E02E _E003;

        [Token(Token = "0x400015C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public _E02E _E004;

        [Token(Token = "0x60002DF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E057()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002DF token=0x60002DF RVA=0x6C2000");
        }

        [Token(Token = "0x60002E0")]
        [Address(RVA = "0x2794F00", Offset = "0x2793900", VA = "0x182794F00")]
        internal _E048 _E000(object _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E0 token=0x60002E0 RVA=0x2794F00");
        }
    }

    [Token(Token = "0x2000094")]
    [CompilerGenerated]
    private sealed class _E058
    {
        [Token(Token = "0x400015D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public object _E000;

        [Token(Token = "0x60002E1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E058()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E1 token=0x60002E1 RVA=0x6C2000");
        }

        [Token(Token = "0x60002E2")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        internal object _E000()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E2 token=0x60002E2 RVA=0x747140");
        }
    }

    [Token(Token = "0x60002CA")]
    [Address(RVA = "0x2792D70", Offset = "0x2791770", VA = "0x182792D70")]
    internal static _E071 _E000(this Type _E000, _E072 _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002CA token=0x60002CA RVA=0x2792D70");
    }

    [Token(Token = "0x60002CB")]
    [Address(RVA = "0x2792F40", Offset = "0x2791940", VA = "0x182792F40")]
    private static _E071 _E001(Type _E000, _E072 _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002CB token=0x60002CB RVA=0x2792F40");
    }

    [Token(Token = "0x60002CC")]
    [Address(RVA = "0x27932F0", Offset = "0x2791CF0", VA = "0x1827932F0")]
    private static _E071 _E002(Type _E000, _E072 _E001, MethodBase _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002CC token=0x60002CC RVA=0x27932F0");
    }

    [Token(Token = "0x60002CD")]
    [Address(RVA = "0x2793730", Offset = "0x2792130", VA = "0x182793730")]
    private static _E071 _E003(Type _E000, _E072 _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002CD token=0x60002CD RVA=0x2793730");
    }

    [Token(Token = "0x60002CE")]
    [Address(RVA = "0x2793840", Offset = "0x2792240", VA = "0x182793840")]
    private static _E071 _E004(Type _E000, _E072 _E001, Type _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002CE token=0x60002CE RVA=0x2793840");
    }

    [Token(Token = "0x60002CF")]
    [Address(RVA = "0x2793A30", Offset = "0x2792430", VA = "0x182793A30")]
    private static _E071 _E005(Type _E000, _E072 _E001, Type _E002, Type _E003)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002CF token=0x60002CF RVA=0x2793A30");
    }

    [Token(Token = "0x60002D0")]
    [Address(RVA = "0x2793C50", Offset = "0x2792650", VA = "0x182793C50")]
    private static _E071 _E006(Type _E000, _E072 _E001, Type _E002, Type _E003, Type _E004)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D0 token=0x60002D0 RVA=0x2793C50");
    }

    [Token(Token = "0x60002D1")]
    [Address(RVA = "0x2793ED0", Offset = "0x27928D0", VA = "0x182793ED0")]
    private static _E071 _E007(Type _E000, _E072 _E001, Type _E002, Type _E003, Type _E004, Type _E005)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D1 token=0x60002D1 RVA=0x2793ED0");
    }

    [Token(Token = "0x60002D2")]
    [Address(RVA = "0x27941C0", Offset = "0x2792BC0", VA = "0x1827941C0")]
    private static Func<object> _E008(Type _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002D2 token=0x60002D2 RVA=0x27941C0");
    }
}

[Token(Token = "0x2000095")]
internal sealed class _E059
{
    [Token(Token = "0x400015E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private CommunicationId _E000;

    [Token(Token = "0x400015F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly bool _E001;

    [Token(Token = "0x4000160")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x21")]
    private readonly byte _E002;

    [Token(Token = "0x4000161")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly IPipe _E003;

    [Token(Token = "0x60002E3")]
    [Address(RVA = "0x2795010", Offset = "0x2793A10", VA = "0x182795010")]
    public _E059(ref CommunicationId _E000, bool _E001, byte _E002, IPipe _E003)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E3 token=0x60002E3 RVA=0x2795010");
    }

    [Token(Token = "0x60002E4")]
    [Address(RVA = "0x2795090", Offset = "0x2793A90", VA = "0x182795090")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E4 token=0x60002E4 RVA=0x2795090");
    }
}

[Token(Token = "0x2000096")]
internal sealed class _E05A<_E000>
{
    [Token(Token = "0x4000162")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private CommunicationId _E000;

    [Token(Token = "0x4000163")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly bool _E001;

    [Token(Token = "0x4000164")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly byte _E002;

    [Token(Token = "0x4000165")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly IPipe _E003;

    [Token(Token = "0x4000166")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly _E02D _E004;

    [Token(Token = "0x60002E5")]
    public static Delegate Create(Type delagateType, ref CommunicationId id, bool unreliable, byte offset, IPipe pipe, _E02D serializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E5 token=0x60002E5 RVA=unavailable");
    }

    [Token(Token = "0x60002E6")]
    internal _E05A()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E6 token=0x60002E6 RVA=unavailable");
    }

    [Token(Token = "0x60002E7")]
    private _E05A(ref CommunicationId _E000, bool _E001, byte _E002, IPipe _E003, _E02D _E004)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E7 token=0x60002E7 RVA=unavailable");
    }

    [Token(Token = "0x60002E8")]
    private void Execute(_E000 param0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E8 token=0x60002E8 RVA=unavailable");
    }
}

[Token(Token = "0x2000097")]
internal sealed class _E05B<_E001, _E002>
{
    [Token(Token = "0x4000167")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private CommunicationId _E000;

    [Token(Token = "0x4000168")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly bool _E001;

    [Token(Token = "0x4000169")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly byte _E002;

    [Token(Token = "0x400016A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly IPipe _E003;

    [Token(Token = "0x400016B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly _E02D _E004;

    [Token(Token = "0x400016C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly _E02D _E005;

    [Token(Token = "0x60002E9")]
    public static Delegate Create(
        Type delagateType,
        ref CommunicationId id,
        bool unreliable,
        byte offset,
        IPipe pipe,
        _E02D serializer0,
        _E02D serializer1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E9 token=0x60002E9 RVA=unavailable");
    }

    [Token(Token = "0x60002EA")]
    internal _E05B()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002EA token=0x60002EA RVA=unavailable");
    }

    [Token(Token = "0x60002EB")]
    private _E05B(ref CommunicationId _E000, bool _E001, byte _E002, IPipe _E003, _E02D _E004, _E02D _E005)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002EB token=0x60002EB RVA=unavailable");
    }

    [Token(Token = "0x60002EC")]
    private void Execute(_E001 param0, _E002 param1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002EC token=0x60002EC RVA=unavailable");
    }
}

[Token(Token = "0x2000098")]
internal sealed class _E05C<_E001, _E002, _E003>
{
    [Token(Token = "0x400016D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private CommunicationId _E000;

    [Token(Token = "0x400016E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly bool _E001;

    [Token(Token = "0x400016F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly byte _E002;

    [Token(Token = "0x4000170")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly IPipe _E003;

    [Token(Token = "0x4000171")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly _E02D _E004;

    [Token(Token = "0x4000172")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly _E02D _E005;

    [Token(Token = "0x4000173")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly _E02D _E006;

    [Token(Token = "0x60002ED")]
    public static Delegate Create(
        Type delagateType,
        ref CommunicationId id,
        bool unreliable,
        byte offset,
        IPipe pipe,
        _E02D serializer0,
        _E02D serializer1,
        _E02D serializer2
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002ED token=0x60002ED RVA=unavailable");
    }

    [Token(Token = "0x60002EE")]
    internal _E05C()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002EE token=0x60002EE RVA=unavailable");
    }

    [Token(Token = "0x60002EF")]
    private _E05C(ref CommunicationId _E000, bool _E001, byte _E002, IPipe _E003, _E02D _E004, _E02D _E005, _E02D _E006)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002EF token=0x60002EF RVA=unavailable");
    }

    [Token(Token = "0x60002F0")]
    private void Execute(_E001 param0, _E002 param1, _E003 param2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F0 token=0x60002F0 RVA=unavailable");
    }
}

[Token(Token = "0x2000099")]
internal sealed class _E05D<_E001, _E002, _E003, _E004>
{
    [Token(Token = "0x4000174")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private CommunicationId _E000;

    [Token(Token = "0x4000175")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly bool _E001;

    [Token(Token = "0x4000176")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly byte _E002;

    [Token(Token = "0x4000177")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly IPipe _E003;

    [Token(Token = "0x4000178")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly _E02D _E004;

    [Token(Token = "0x4000179")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly _E02D _E005;

    [Token(Token = "0x400017A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly _E02D _E006;

    [Token(Token = "0x400017B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly _E02D _E007;

    [Token(Token = "0x60002F1")]
    public static Delegate Create(
        Type delagateType,
        ref CommunicationId id,
        bool unreliable,
        byte offset,
        IPipe pipe,
        _E02D serializer0,
        _E02D serializer1,
        _E02D serializer2,
        _E02D serializer3
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F1 token=0x60002F1 RVA=unavailable");
    }

    [Token(Token = "0x60002F2")]
    internal _E05D()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F2 token=0x60002F2 RVA=unavailable");
    }

    [Token(Token = "0x60002F3")]
    private _E05D(ref CommunicationId _E000, bool _E001, byte _E002, IPipe _E003, _E02D _E004, _E02D _E005, _E02D _E006, _E02D _E007)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F3 token=0x60002F3 RVA=unavailable");
    }

    [Token(Token = "0x60002F4")]
    private void Execute(_E001 param0, _E002 param1, _E003 param2, _E004 param3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F4 token=0x60002F4 RVA=unavailable");
    }
}

[Token(Token = "0x200009A")]
internal sealed class _E05E : IRemoteCommunicator
{
    [Token(Token = "0x400017C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private CommunicationId m__E000;

    [Token(Token = "0x400017D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly IPipe m__E001;

    [Token(Token = "0x60002F5")]
    [Address(RVA = "0x2795290", Offset = "0x2793C90", VA = "0x182795290")]
    internal static _E05E Create(ref CommunicationId id, IPipe pipe)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F5 token=0x60002F5 RVA=0x2795290");
    }

    [Token(Token = "0x60002F6")]
    [Address(RVA = "0x2795330", Offset = "0x2793D30", VA = "0x182795330")]
    private _E05E(ref CommunicationId _E000, IPipe _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F6 token=0x60002F6 RVA=0x2795330");
    }

    [Token(Token = "0x60002F7")]
    [Address(RVA = "0x2795390", Offset = "0x2793D90", VA = "0x182795390", Slot = "4")]
    public void Validate(CommunicatorDefinition definition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F7 token=0x60002F7 RVA=0x2795390");
    }

    [Token(Token = "0x60002F8")]
    [Address(RVA = "0x2795500", Offset = "0x2793F00", VA = "0x182795500", Slot = "5")]
    public void Register(CommunicationId id, bool unreliable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F8 token=0x60002F8 RVA=0x2795500");
    }

    [Token(Token = "0x60002F9")]
    [Address(RVA = "0x2795670", Offset = "0x2794070", VA = "0x182795670", Slot = "6")]
    public void Register(CommunicationId[] reliableIds, CommunicationId[] unreliableIds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F9 token=0x60002F9 RVA=0x2795670");
    }

    [Token(Token = "0x60002FA")]
    [Address(RVA = "0x27957B0", Offset = "0x27941B0", VA = "0x1827957B0")]
    private static void _E000(BinaryWriter _E000, ICollection<CommunicationId> _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002FA token=0x60002FA RVA=0x27957B0");
    }

    [Token(Token = "0x60002FB")]
    [Address(RVA = "0x2795A10", Offset = "0x2794410", VA = "0x182795A10", Slot = "7")]
    public void Unregister(CommunicationId id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002FB token=0x60002FB RVA=0x2795A10");
    }

    [Token(Token = "0x60002FC")]
    [Address(RVA = "0x2795B70", Offset = "0x2794570", VA = "0x182795B70", Slot = "8")]
    public void Unregister(CommunicationId[] ids)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002FC token=0x60002FC RVA=0x2795B70");
    }

    [Token(Token = "0x60002FD")]
    [Address(RVA = "0x2795D40", Offset = "0x2794740", VA = "0x182795D40")]
    private void _E001()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002FD token=0x60002FD RVA=0x2795D40");
    }
}

[Token(Token = "0x200009B")]
internal static class _E05F
{
    [Token(Token = "0x200009C")]
    [CompilerGenerated]
    private sealed class _E060
    {
        [Token(Token = "0x400017E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ProxyFactory[] _E000;

        [Token(Token = "0x400017F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Func<Delegate[], object> _E001;

        [Token(Token = "0x6000306")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E060()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000306 token=0x6000306 RVA=0x6C2000");
        }

        [Token(Token = "0x6000307")]
        [Address(RVA = "0x2797B20", Offset = "0x2796520", VA = "0x182797B20")]
        internal object _E000(ref CommunicationId _E000, bool _E001, byte _E002, IPipe _E003)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000307 token=0x6000307 RVA=0x2797B20");
        }
    }

    [Token(Token = "0x200009D")]
    [CompilerGenerated]
    private sealed class _E061
    {
        [Token(Token = "0x4000180")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CommunicationId _E000;

        [Token(Token = "0x4000181")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool _E001;

        [Token(Token = "0x4000182")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x21")]
        public byte _E002;

        [Token(Token = "0x4000183")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IPipe _E003;

        [Token(Token = "0x6000308")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E061()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000308 token=0x6000308 RVA=0x6C2000");
        }

        [Token(Token = "0x6000309")]
        [Address(RVA = "0x2797D40", Offset = "0x2796740", VA = "0x182797D40")]
        internal object _E000(ProxyFactory _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000309 token=0x6000309 RVA=0x2797D40");
        }
    }

    [Token(Token = "0x200009E")]
    [CompilerGenerated]
    private sealed class _E062
    {
        [Token(Token = "0x4000184")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Type _E000;

        [Token(Token = "0x600030A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E062()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600030A token=0x600030A RVA=0x6C2000");
        }

        [Token(Token = "0x600030B")]
        [Address(RVA = "0x2797D90", Offset = "0x2796790", VA = "0x182797D90")]
        internal object _E000(ref CommunicationId _E000, bool _E001, byte _E002, IPipe _E003)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600030B token=0x600030B RVA=0x2797D90");
        }
    }

    [Token(Token = "0x200009F")]
    [CompilerGenerated]
    private sealed class _E063
    {
        [Token(Token = "0x4000185")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MethodInfo _E000;

        [Token(Token = "0x4000186")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Type _E001;

        [Token(Token = "0x4000187")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public _E02D _E002;

        [Token(Token = "0x600030C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E063()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600030C token=0x600030C RVA=0x6C2000");
        }

        [Token(Token = "0x600030D")]
        [Address(RVA = "0x2797EC0", Offset = "0x27968C0", VA = "0x182797EC0")]
        internal object _E000(ref CommunicationId _E000, bool _E001, byte _E002, IPipe _E003)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600030D token=0x600030D RVA=0x2797EC0");
        }
    }

    [Token(Token = "0x20000A0")]
    [CompilerGenerated]
    private sealed class _E064
    {
        [Token(Token = "0x4000188")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MethodInfo _E000;

        [Token(Token = "0x4000189")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Type _E001;

        [Token(Token = "0x400018A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public _E02D _E002;

        [Token(Token = "0x400018B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public _E02D _E003;

        [Token(Token = "0x600030E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E064()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600030E token=0x600030E RVA=0x6C2000");
        }

        [Token(Token = "0x600030F")]
        [Address(RVA = "0x2798170", Offset = "0x2796B70", VA = "0x182798170")]
        internal object _E000(ref CommunicationId _E000, bool _E001, byte _E002, IPipe _E003)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600030F token=0x600030F RVA=0x2798170");
        }
    }

    [Token(Token = "0x20000A1")]
    [CompilerGenerated]
    private sealed class _E065
    {
        [Token(Token = "0x400018C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MethodInfo _E000;

        [Token(Token = "0x400018D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Type _E001;

        [Token(Token = "0x400018E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public _E02D _E002;

        [Token(Token = "0x400018F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public _E02D _E003;

        [Token(Token = "0x4000190")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public _E02D _E004;

        [Token(Token = "0x6000310")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E065()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000310 token=0x6000310 RVA=0x6C2000");
        }

        [Token(Token = "0x6000311")]
        [Address(RVA = "0x2798460", Offset = "0x2796E60", VA = "0x182798460")]
        internal object _E000(ref CommunicationId _E000, bool _E001, byte _E002, IPipe _E003)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000311 token=0x6000311 RVA=0x2798460");
        }
    }

    [Token(Token = "0x20000A2")]
    [CompilerGenerated]
    private sealed class _E066
    {
        [Token(Token = "0x4000191")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MethodInfo _E000;

        [Token(Token = "0x4000192")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Type _E001;

        [Token(Token = "0x4000193")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public _E02D _E002;

        [Token(Token = "0x4000194")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public _E02D _E003;

        [Token(Token = "0x4000195")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public _E02D _E004;

        [Token(Token = "0x4000196")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public _E02D _E005;

        [Token(Token = "0x6000312")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E066()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000312 token=0x6000312 RVA=0x6C2000");
        }

        [Token(Token = "0x6000313")]
        [Address(RVA = "0x2798790", Offset = "0x2797190", VA = "0x182798790")]
        internal object _E000(ref CommunicationId _E000, bool _E001, byte _E002, IPipe _E003)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000313 token=0x6000313 RVA=0x2798790");
        }
    }

    [Token(Token = "0x60002FE")]
    [Address(RVA = "0x2795E50", Offset = "0x2794850", VA = "0x182795E50")]
    internal static ProxyFactory _E000(this Type _E000, _E072 _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002FE token=0x60002FE RVA=0x2795E50");
    }

    [Token(Token = "0x60002FF")]
    [Address(RVA = "0x2796020", Offset = "0x2794A20", VA = "0x182796020")]
    internal static ProxyFactory _E001(Type _E000, _E072 _E001, Func<Delegate[], object> _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002FF token=0x60002FF RVA=0x2796020");
    }

    [Token(Token = "0x6000300")]
    [Address(RVA = "0x2796380", Offset = "0x2794D80", VA = "0x182796380")]
    private static ProxyFactory _E002(Type _E000, _E072 _E001, MethodBase _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000300 token=0x6000300 RVA=0x2796380");
    }

    [Token(Token = "0x6000301")]
    [Address(RVA = "0x2796730", Offset = "0x2795130", VA = "0x182796730")]
    private static ProxyFactory _E003(Type _E000, _E072 _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000301 token=0x6000301 RVA=0x2796730");
    }

    [Token(Token = "0x6000302")]
    [Address(RVA = "0x2796820", Offset = "0x2795220", VA = "0x182796820")]
    private static ProxyFactory _E004(Type _E000, _E072 _E001, Type _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000302 token=0x6000302 RVA=0x2796820");
    }

    [Token(Token = "0x6000303")]
    [Address(RVA = "0x2796BD0", Offset = "0x27955D0", VA = "0x182796BD0")]
    private static ProxyFactory _E005(Type _E000, _E072 _E001, Type _E002, Type _E003)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000303 token=0x6000303 RVA=0x2796BD0");
    }

    [Token(Token = "0x6000304")]
    [Address(RVA = "0x2797020", Offset = "0x2795A20", VA = "0x182797020")]
    private static ProxyFactory _E006(Type _E000, _E072 _E001, Type _E002, Type _E003, Type _E004)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000304 token=0x6000304 RVA=0x2797020");
    }

    [Token(Token = "0x6000305")]
    [Address(RVA = "0x2797560", Offset = "0x2795F60", VA = "0x182797560")]
    private static ProxyFactory _E007(Type _E000, _E072 _E001, Type _E002, Type _E003, Type _E004, Type _E005)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000305 token=0x6000305 RVA=0x2797560");
    }
}

[Token(Token = "0x20000A3")]
internal static class _E067
{
    [Token(Token = "0x20000A4")]
    [CompilerGenerated]
    private sealed class _E068
    {
        [Token(Token = "0x4000197")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MethodInfo _E000;

        [Token(Token = "0x4000198")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Type _E001;

        [Token(Token = "0x4000199")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MethodInfo _E002;

        [Token(Token = "0x600031D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E068()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600031D token=0x600031D RVA=0x6C2000");
        }

        [Token(Token = "0x600031E")]
        [Address(RVA = "0x2799A40", Offset = "0x2798440", VA = "0x182799A40")]
        internal void _E000(BinaryWriter _E000, object _E001)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600031E token=0x600031E RVA=0x2799A40");
        }

        [Token(Token = "0x600031F")]
        [Address(RVA = "0x2799B50", Offset = "0x2798550", VA = "0x182799B50")]
        internal object _E001(BinaryReader _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600031F token=0x600031F RVA=0x2799B50");
        }
    }

    [Token(Token = "0x6000314")]
    [Address(RVA = "0x2798B00", Offset = "0x2797500", VA = "0x182798B00")]
    static _E067()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000314 token=0x6000314 RVA=0x2798B00");
    }

    [Token(Token = "0x6000315")]
    [Address(RVA = "0x2798B60", Offset = "0x2797560", VA = "0x182798B60")]
    internal static _E072 _E000(ITypesRegistry _E000, [Optional] Action<string> _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000315 token=0x6000315 RVA=0x2798B60");
    }

    [Token(Token = "0x6000316")]
    [Address(RVA = "0x2798BD0", Offset = "0x27975D0", VA = "0x182798BD0")]
    internal static _E02F _E001()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000316 token=0x6000316 RVA=0x2798BD0");
    }

    [Token(Token = "0x6000317")]
    [Address(RVA = "0x2798C10", Offset = "0x2797610", VA = "0x182798C10")]
    internal static _E030 _E002()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000317 token=0x6000317 RVA=0x2798C10");
    }

    [Token(Token = "0x6000318")]
    [Address(RVA = "0x2798C50", Offset = "0x2797650", VA = "0x182798C50")]
    private static void _E003()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000318 token=0x6000318 RVA=0x2798C50");
    }

    [Token(Token = "0x6000319")]
    [Address(RVA = "0x2798EB0", Offset = "0x27978B0", VA = "0x182798EB0")]
    private static void _E004(Type _E000, MethodInfo _E001, MethodInfo _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000319 token=0x6000319 RVA=0x2798EB0");
    }

    [Token(Token = "0x600031A")]
    [Address(RVA = "0x2799330", Offset = "0x2797D30", VA = "0x182799330")]
    private static bool _E005(this Type _E000, out MethodInfo _E001, out MethodInfo _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600031A token=0x600031A RVA=0x2799330");
    }

    [Token(Token = "0x600031B")]
    [Address(RVA = "0x27997C0", Offset = "0x27981C0", VA = "0x1827997C0")]
    private static bool _E006(this MethodInfo _E000, Type _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600031B token=0x600031B RVA=0x27997C0");
    }

    [Token(Token = "0x600031C")]
    [Address(RVA = "0x2799980", Offset = "0x2798380", VA = "0x182799980")]
    private static bool _E007(this MethodInfo _E000, Type _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600031C token=0x600031C RVA=0x2799980");
    }
}

[Token(Token = "0x20000A5")]
internal sealed class _E069 : _E06B, _E072, _E02F, _E030, ICommunicationErrorHandler
{
    [Token(Token = "0x20000A6")]
    [CompilerGenerated]
    private sealed class _E06A
    {
        [Token(Token = "0x40001A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public long _E000;

        [Token(Token = "0x600032B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E06A()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600032B token=0x600032B RVA=0x6C2000");
        }

        [Token(Token = "0x600032C")]
        [Address(RVA = "0x279B430", Offset = "0x2799E30", VA = "0x18279B430")]
        internal _E048 _E000(object _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600032C token=0x600032C RVA=0x279B430");
        }
    }

    [Serializable]
    [Token(Token = "0x20000A7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40001A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40001A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static ProxyFactory _003C_003E9__6_1;

        [Token(Token = "0x600032D")]
        [Address(RVA = "0x279B540", Offset = "0x2799F40", VA = "0x18279B540")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600032D token=0x600032D RVA=0x279B540");
        }

        [Token(Token = "0x600032E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600032E token=0x600032E RVA=0x6C2000");
        }

        [Token(Token = "0x600032F")]
        [Address(RVA = "0x279B5E0", Offset = "0x2799FE0", VA = "0x18279B5E0")]
        internal object _E000(ref CommunicationId _E000, bool _E001, byte _E002, IPipe _E003)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600032F token=0x600032F RVA=0x279B5E0");
        }
    }

    [Token(Token = "0x400019A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private new readonly object m__E000;

    [Token(Token = "0x400019B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly Dictionary<Type, _E02D> m__E001;

    [Token(Token = "0x400019C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly Dictionary<Type, _E02E> m__E002;

    [Token(Token = "0x400019D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly Dictionary<Type, ProxyFactory> _E003;

    [Token(Token = "0x400019E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly Dictionary<Type, _E071> m__E004;

    [Token(Token = "0x400019F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private ITypesRegistry _E005;

    [Token(Token = "0x17000050")]
    public ITypesRegistry _E004
    {
        [Token(Token = "0x6000322")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "9")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000322 token=0x6000322 RVA=0x7397A0"); }
        [Token(Token = "0x6000323")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000323 token=0x6000323 RVA=0x7397B0"); }
    }

    [Token(Token = "0x6000320")]
    [Address(RVA = "0x2799C70", Offset = "0x2798670", VA = "0x182799C70")]
    internal _E069(ITypesRegistry _E000, [Optional] Action<string> _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000320 token=0x6000320 RVA=0x2799C70");
    }

    [Token(Token = "0x6000321")]
    [Address(RVA = "0x2799FF0", Offset = "0x27989F0", VA = "0x182799FF0")]
    private void _E000()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000321 token=0x6000321 RVA=0x2799FF0");
    }

    [Token(Token = "0x6000324")]
    [Address(RVA = "0x279A3A0", Offset = "0x2798DA0", VA = "0x18279A3A0", Slot = "17")]
    public bool _E002(Type _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000324 token=0x6000324 RVA=0x279A3A0");
    }

    [Token(Token = "0x6000325")]
    [Address(RVA = "0x279A420", Offset = "0x2798E20", VA = "0x18279A420", Slot = "16")]
    public _E02D _E001(Type _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000325 token=0x6000325 RVA=0x279A420");
    }

    [Token(Token = "0x6000326")]
    [Address(RVA = "0x279A720", Offset = "0x2799120", VA = "0x18279A720", Slot = "18")]
    public _E02E _E004(Type _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000326 token=0x6000326 RVA=0x279A720");
    }

    [Token(Token = "0x6000327")]
    [Address(RVA = "0x279AA20", Offset = "0x2799420", VA = "0x18279AA20", Slot = "10")]
    public ProxyFactory _E006(Type _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000327 token=0x6000327 RVA=0x279AA20");
    }

    [Token(Token = "0x6000328")]
    [Address(RVA = "0x279AE90", Offset = "0x2799890", VA = "0x18279AE90", Slot = "11")]
    public _E071 _E007(Type _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000328 token=0x6000328 RVA=0x279AE90");
    }

    [Token(Token = "0x6000329")]
    [Address(RVA = "0x279B190", Offset = "0x2799B90", VA = "0x18279B190", Slot = "12")]
    private void Comfort_002ECommunication_002ECore_002EICodeFactory_002E_E009(Type _E000, ProxyFactory _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000329 token=0x6000329 RVA=0x279B190");
    }

    [Token(Token = "0x600032A")]
    [Address(RVA = "0x279B2D0", Offset = "0x2799CD0", VA = "0x18279B2D0", Slot = "13")]
    private void Comfort_002ECommunication_002ECore_002EICodeFactory_002E_E009(Type _E000, Func<Delegate[], object> _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600032A token=0x600032A RVA=0x279B2D0");
    }
}

[Token(Token = "0x20000A8")]
internal class _E06B : ICommunicationErrorHandler
{
    [Token(Token = "0x40001A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly List<Action<string>> m__E000;

    [Token(Token = "0x1400000D")]
    public event Action<string> OnError
    {
        [Token(Token = "0x6000334")]
        [Address(RVA = "0x279BA20", Offset = "0x279A420", VA = "0x18279BA20", Slot = "7")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000334 token=0x6000334 RVA=0x279BA20"); }
        [Token(Token = "0x6000335")]
        [Address(RVA = "0x279BB30", Offset = "0x279A530", VA = "0x18279BB30", Slot = "8")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000335 token=0x6000335 RVA=0x279BB30"); }
    }

    [Token(Token = "0x6000330")]
    [Address(RVA = "0x279B680", Offset = "0x279A080", VA = "0x18279B680")]
    protected _E06B([Optional] Action<string> _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000330 token=0x6000330 RVA=0x279B680");
    }

    [Token(Token = "0x6000331")]
    [Address(RVA = "0x279B770", Offset = "0x279A170", VA = "0x18279B770", Slot = "4")]
    public void Error(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000331 token=0x6000331 RVA=0x279B770");
    }

    [Token(Token = "0x6000332")]
    [Address(RVA = "0x279B810", Offset = "0x279A210", VA = "0x18279B810", Slot = "5")]
    public void Error(Exception e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000332 token=0x6000332 RVA=0x279B810");
    }

    [Token(Token = "0x6000333")]
    [Address(RVA = "0x279B8D0", Offset = "0x279A2D0", VA = "0x18279B8D0", Slot = "6")]
    public void ErrorFormat(string format, params object[] @params)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000333 token=0x6000333 RVA=0x279B8D0");
    }

    [Token(Token = "0x6000336")]
    [Address(RVA = "0x279BC40", Offset = "0x279A640", VA = "0x18279BC40")]
    protected void _E000(string _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000336 token=0x6000336 RVA=0x279BC40");
    }
}

[Token(Token = "0x20000AA")]
internal sealed class _E06C : _E06B, ICommunicator
{
    [Token(Token = "0x20000AB")]
    private sealed class _E06D : IPipe
    {
        [Token(Token = "0x40001AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly _E06C _E000;

        [Token(Token = "0x17000052")]
        public bool Closed
        {
            [Token(Token = "0x6000352")]
            [Address(RVA = "0x279CB50", Offset = "0x279B550", VA = "0x18279CB50", Slot = "8")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000352 token=0x6000352 RVA=0x279CB50"); }
        }

        [Token(Token = "0x17000053")]
        public ICommunicationErrorHandler ErrorHandler
        {
            [Token(Token = "0x6000353")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "6")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000353 token=0x6000353 RVA=0x747140"); }
        }

        [Token(Token = "0x6000350")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        internal _E06D(_E06C _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000350 token=0x6000350 RVA=0x700780");
        }

        [Token(Token = "0x6000351")]
        [Address(RVA = "0x279CAE0", Offset = "0x279B4E0", VA = "0x18279CAE0", Slot = "7")]
        public void Close(ErrorCode errorCode)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000351 token=0x6000351 RVA=0x279CAE0");
        }

        [Token(Token = "0x6000354")]
        [Address(RVA = "0x279CB70", Offset = "0x279B570", VA = "0x18279CB70", Slot = "4")]
        private BinaryWriter Comfort_002ECommunication_002ECore_002EIPipe_002ECreateWriter(bool unreliable)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000354 token=0x6000354 RVA=0x279CB70");
        }

        [Token(Token = "0x6000355")]
        [Address(RVA = "0x279CBB0", Offset = "0x279B5B0", VA = "0x18279CBB0", Slot = "5")]
        private CommunicationId Comfort_002ECommunication_002ECore_002EIPipe_002EAdd(WrappedObject wrappedObject)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000355 token=0x6000355 RVA=0x279CBB0");
        }
    }

    [Token(Token = "0x20000AC")]
    internal sealed class _E06E
    {
        [Token(Token = "0x40001AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly object m__E000;

        [Token(Token = "0x40001AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private DataPacketWriter m__E001;

        [Token(Token = "0x6000356")]
        [Address(RVA = "0x279CC10", Offset = "0x279B610", VA = "0x18279CC10")]
        internal void _E000(Transceiver _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000356 token=0x6000356 RVA=0x279CC10");
        }

        [Token(Token = "0x6000357")]
        [Address(RVA = "0xA46840", Offset = "0xA45240", VA = "0x180A46840")]
        internal void _E001()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000357 token=0x6000357 RVA=0xA46840");
        }

        [Token(Token = "0x6000358")]
        [Address(RVA = "0x279CD10", Offset = "0x279B710", VA = "0x18279CD10")]
        internal BinaryWriter _E002()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000358 token=0x6000358 RVA=0x279CD10");
        }

        [Token(Token = "0x6000359")]
        [Address(RVA = "0x279CD80", Offset = "0x279B780", VA = "0x18279CD80")]
        private void _E003()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000359 token=0x6000359 RVA=0x279CD80");
        }

        [Token(Token = "0x600035A")]
        [Address(RVA = "0x279CDB0", Offset = "0x279B7B0", VA = "0x18279CDB0")]
        public _E06E()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600035A token=0x600035A RVA=0x279CDB0");
        }
    }

    [Token(Token = "0x40001A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private new readonly object m__E000;

    [Token(Token = "0x40001A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly _E074 m__E001;

    [Token(Token = "0x40001A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly _E076 m__E002;

    [Token(Token = "0x40001AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly _E06E m__E003;

    [Token(Token = "0x40001AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly _E06E m__E004;

    [Token(Token = "0x40001AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private IConnection _E005;

    [Token(Token = "0x17000051")]
    public IConnection Connection
    {
        [Token(Token = "0x600034B")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600034B token=0x600034B RVA=0x7397A0"); }
        [Token(Token = "0x600034C")]
        [Address(RVA = "0x279C540", Offset = "0x279AF40", VA = "0x18279C540", Slot = "10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600034C token=0x600034C RVA=0x279C540"); }
    }

    [Token(Token = "0x600033C")]
    [Address(RVA = "0x279BF10", Offset = "0x279A910", VA = "0x18279BF10")]
    internal _E06C(_E072 _E000, [Optional] Action<string> _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600033C token=0x600033C RVA=0x279BF10");
    }

    [Token(Token = "0x600033D")]
    private long Comfort_002ECommunication_002EICommunicator_002EAdd<T>(T obj)
        where T : class
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600033D token=0x600033D RVA=unavailable");
    }

    [Token(Token = "0x600033E")]
    private long Comfort_002ECommunication_002EICommunicator_002EAddUnreliable<T>(T obj)
        where T : class
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600033E token=0x600033E RVA=unavailable");
    }

    [Token(Token = "0x600033F")]
    private bool Comfort_002ECommunication_002EICommunicator_002ERemove<T>()
        where T : class
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600033F token=0x600033F RVA=unavailable");
    }

    [Token(Token = "0x6000340")]
    private bool Comfort_002ECommunication_002EICommunicator_002ERemove<T>(T obj)
        where T : class
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000340 token=0x6000340 RVA=unavailable");
    }

    [Token(Token = "0x6000341")]
    private bool Comfort_002ECommunication_002EICommunicator_002ERemove<T>(long index)
        where T : class
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000341 token=0x6000341 RVA=unavailable");
    }

    [Token(Token = "0x6000342")]
    [Address(RVA = "0x279C3E0", Offset = "0x279ADE0", VA = "0x18279C3E0")]
    private bool _E000(Type _E000, long _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000342 token=0x6000342 RVA=0x279C3E0");
    }

    [Token(Token = "0x6000343")]
    private bool Comfort_002ECommunication_002EICommunicator_002ETryRemove<T>()
        where T : class
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000343 token=0x6000343 RVA=unavailable");
    }

    [Token(Token = "0x6000344")]
    private bool Comfort_002ECommunication_002EICommunicator_002ETryRemove<T>(T obj)
        where T : class
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000344 token=0x6000344 RVA=unavailable");
    }

    [Token(Token = "0x6000345")]
    private bool Comfort_002ECommunication_002EICommunicator_002ETryRemove<T>(long index)
        where T : class
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000345 token=0x6000345 RVA=unavailable");
    }

    [Token(Token = "0x6000346")]
    [Address(RVA = "0x279C510", Offset = "0x279AF10", VA = "0x18279C510")]
    private bool _E001(Type _E000, long _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000346 token=0x6000346 RVA=0x279C510");
    }

    [Token(Token = "0x6000347")]
    public T Get<T>()
        where T : class
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000347 token=0x6000347 RVA=unavailable");
    }

    [Token(Token = "0x6000348")]
    public T Get<T>(long index)
        where T : class
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000348 token=0x6000348 RVA=unavailable");
    }

    [Token(Token = "0x6000349")]
    public T TryGet<T>()
        where T : class
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000349 token=0x6000349 RVA=unavailable");
    }

    [Token(Token = "0x600034A")]
    public T TryGet<T>(long index)
        where T : class
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600034A token=0x600034A RVA=unavailable");
    }

    [Token(Token = "0x600034D")]
    [Address(RVA = "0x279C640", Offset = "0x279B040", VA = "0x18279C640")]
    private void _E002(IConnection _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600034D token=0x600034D RVA=0x279C640");
    }

    [Token(Token = "0x600034E")]
    [Address(RVA = "0x279C850", Offset = "0x279B250", VA = "0x18279C850")]
    private void _E003(object _E000, ConnectionClosedEventArgs _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600034E token=0x600034E RVA=0x279C850");
    }

    [Token(Token = "0x600034F")]
    [Address(RVA = "0x279C880", Offset = "0x279B280", VA = "0x18279C880")]
    private void _E004(ErrorCode _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600034F token=0x600034F RVA=0x279C880");
    }
}

[Token(Token = "0x20000AE")]
internal static class _E06F
{
    [Token(Token = "0x600035C")]
    [Address(RVA = "0x279CE40", Offset = "0x279B840", VA = "0x18279CE40")]
    public static void _E000(this BinaryWriter _E000, CommunicatorDefinition _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600035C token=0x600035C RVA=0x279CE40");
    }

    [Token(Token = "0x600035D")]
    [Address(RVA = "0x279CEC0", Offset = "0x279B8C0", VA = "0x18279CEC0")]
    public static CommunicatorDefinition _E001(this BinaryReader _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600035D token=0x600035D RVA=0x279CEC0");
    }
}

[Token(Token = "0x20000AF")]
internal class _E070 : _E030, ICommunicationErrorHandler
{
    [Token(Token = "0x600035E")]
    [Address(RVA = "0x279CFC0", Offset = "0x279B9C0", VA = "0x18279CFC0", Slot = "4")]
    public _E02E _E004(Type _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600035E token=0x600035E RVA=0x279CFC0");
    }

    [Token(Token = "0x600035F")]
    [Address(RVA = "0x279CFE0", Offset = "0x279B9E0", VA = "0x18279CFE0", Slot = "5")]
    public void Error(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600035F token=0x600035F RVA=0x279CFE0");
    }

    [Token(Token = "0x6000360")]
    [Address(RVA = "0x279D060", Offset = "0x279BA60", VA = "0x18279D060", Slot = "6")]
    public void Error(Exception e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000360 token=0x6000360 RVA=0x279D060");
    }

    [Token(Token = "0x6000361")]
    [Address(RVA = "0x279D110", Offset = "0x279BB10", VA = "0x18279D110", Slot = "7")]
    public void ErrorFormat(string format, params object[] @params)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000361 token=0x6000361 RVA=0x279D110");
    }

    [Token(Token = "0x6000362")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public _E070()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000362 token=0x6000362 RVA=0x6C2000");
    }
}

[Token(Token = "0x20000B1")]
internal delegate _E048 _E071(object _E000);

[Token(Token = "0x20000B2")]
internal interface _E072 : _E02F, _E030, ICommunicationErrorHandler
{
    [Token(Token = "0x17000054")]
    new ITypesRegistry _E004
    {
        [Token(Token = "0x600036B")]
        get;
    }

    [Token(Token = "0x1400000E")]
    event Action<string> OnError;

    [Token(Token = "0x600036C")]
    ProxyFactory _E006(Type _E000);

    [Token(Token = "0x600036D")]
    _E071 _E007(Type _E000);

    [Token(Token = "0x600036E")]
    void _E009(Type _E000, ProxyFactory _E001);

    [Token(Token = "0x600036F")]
    void _E009(Type _E000, Func<Delegate[], object> _E001);
}

[Token(Token = "0x20000B6")]
internal enum _E073 : byte
{
    [Token(Token = "0x40001B5")]
    _E000,

    [Token(Token = "0x40001B6")]
    _E001,

    [Token(Token = "0x40001B7")]
    _E002,

    [Token(Token = "0x40001B8")]
    _E003,

    [Token(Token = "0x40001B9")]
    _E004,

    [Token(Token = "0x40001BA")]
    _E005,
}

[Token(Token = "0x20000B7")]
internal sealed class _E074 : IRemoteCommunicator
{
    [Token(Token = "0x40001BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly IPipe m__E000;

    [Token(Token = "0x40001BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly _E072 m__E001;

    [Token(Token = "0x40001BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly ICommunicationErrorHandler m__E002;

    [Token(Token = "0x40001BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly Dictionary<CommunicationId, object> m__E003;

    [Token(Token = "0x600037F")]
    [Address(RVA = "0x279D2F0", Offset = "0x279BCF0", VA = "0x18279D2F0")]
    internal _E074(IPipe _E000, _E072 _E001, ICommunicationErrorHandler _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600037F token=0x600037F RVA=0x279D2F0");
    }

    [Token(Token = "0x6000380")]
    [Address(RVA = "0x279D4D0", Offset = "0x279BED0", VA = "0x18279D4D0")]
    internal void _E000()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000380 token=0x6000380 RVA=0x279D4D0");
    }

    [Token(Token = "0x6000381")]
    [Address(RVA = "0x279D660", Offset = "0x279C060", VA = "0x18279D660")]
    internal void _E001()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000381 token=0x6000381 RVA=0x279D660");
    }

    [Token(Token = "0x6000382")]
    internal _E000 _E002<_E000>(long _E000, bool _E001)
        where _E000 : class
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000382 token=0x6000382 RVA=unavailable");
    }

    [Token(Token = "0x6000383")]
    [Address(RVA = "0x279D6B0", Offset = "0x279C0B0", VA = "0x18279D6B0")]
    private void _E003(ref CommunicationId _E000, Type _E001, bool _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000383 token=0x6000383 RVA=0x279D6B0");
    }

    [Token(Token = "0x6000384")]
    [Address(RVA = "0x279D9E0", Offset = "0x279C3E0", VA = "0x18279D9E0", Slot = "4")]
    private void Comfort_002ECommunication_002ECore_002EIRemoteCommunicator_002EValidate(CommunicatorDefinition definition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000384 token=0x6000384 RVA=0x279D9E0");
    }

    [Token(Token = "0x6000385")]
    [Address(RVA = "0x279DBD0", Offset = "0x279C5D0", VA = "0x18279DBD0", Slot = "5")]
    private void Comfort_002ECommunication_002ECore_002EIRemoteCommunicator_002ERegister(CommunicationId id, bool unreliable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000385 token=0x6000385 RVA=0x279DBD0");
    }

    [Token(Token = "0x6000386")]
    [Address(RVA = "0x279DE50", Offset = "0x279C850", VA = "0x18279DE50", Slot = "6")]
    private void Comfort_002ECommunication_002ECore_002EIRemoteCommunicator_002ERegister(
        CommunicationId[] reliableIds,
        CommunicationId[] unreliableIds
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000386 token=0x6000386 RVA=0x279DE50");
    }

    [Token(Token = "0x6000387")]
    [Address(RVA = "0x279DFC0", Offset = "0x279C9C0", VA = "0x18279DFC0", Slot = "7")]
    private void Comfort_002ECommunication_002ECore_002EIRemoteCommunicator_002EUnregister(CommunicationId id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000387 token=0x6000387 RVA=0x279DFC0");
    }

    [Token(Token = "0x6000388")]
    [Address(RVA = "0x279E0E0", Offset = "0x279CAE0", VA = "0x18279E0E0", Slot = "8")]
    private void Comfort_002ECommunication_002ECore_002EIRemoteCommunicator_002EUnregister(CommunicationId[] ids)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000388 token=0x6000388 RVA=0x279E0E0");
    }
}

[Token(Token = "0x20000B8")]
internal class _E075 : _E02F
{
    [Token(Token = "0x6000389")]
    [Address(RVA = "0x279E180", Offset = "0x279CB80", VA = "0x18279E180", Slot = "4")]
    public _E02D _E001(Type _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000389 token=0x6000389 RVA=0x279E180");
    }

    [Token(Token = "0x600038A")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "5")]
    public bool _E002(Type _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600038A token=0x600038A RVA=0x6C3680");
    }

    [Token(Token = "0x600038B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public _E075()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600038B token=0x600038B RVA=0x6C2000");
    }
}

[Token(Token = "0x20000BA")]
internal sealed class _E076
{
    [Serializable]
    [Token(Token = "0x20000BB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40001C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40001CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<CommunicationId, WrappedObject>, bool> _003C_003E9__7_0;

        [Token(Token = "0x40001CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<CommunicationId, WrappedObject>, CommunicationId> _003C_003E9__7_1;

        [Token(Token = "0x40001CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<KeyValuePair<CommunicationId, WrappedObject>, bool> _003C_003E9__7_2;

        [Token(Token = "0x40001CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<KeyValuePair<CommunicationId, WrappedObject>, CommunicationId> _003C_003E9__7_3;

        [Token(Token = "0x6000398")]
        [Address(RVA = "0x27A0220", Offset = "0x279EC20", VA = "0x1827A0220")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000398 token=0x6000398 RVA=0x27A0220");
        }

        [Token(Token = "0x6000399")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000399 token=0x6000399 RVA=0x6C2000");
        }

        [Token(Token = "0x600039A")]
        [Address(RVA = "0x27A02C0", Offset = "0x279ECC0", VA = "0x1827A02C0")]
        internal bool _E000(KeyValuePair<CommunicationId, WrappedObject> _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600039A token=0x600039A RVA=0x27A02C0");
        }

        [Token(Token = "0x600039B")]
        [Address(RVA = "0x27A0310", Offset = "0x279ED10", VA = "0x1827A0310")]
        internal CommunicationId _E001(KeyValuePair<CommunicationId, WrappedObject> _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600039B token=0x600039B RVA=0x27A0310");
        }

        [Token(Token = "0x600039C")]
        [Address(RVA = "0x27A0360", Offset = "0x279ED60", VA = "0x1827A0360")]
        internal bool _E002(KeyValuePair<CommunicationId, WrappedObject> _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600039C token=0x600039C RVA=0x27A0360");
        }

        [Token(Token = "0x600039D")]
        [Address(RVA = "0x27A03B0", Offset = "0x279EDB0", VA = "0x1827A03B0")]
        internal CommunicationId _E003(KeyValuePair<CommunicationId, WrappedObject> _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600039D token=0x600039D RVA=0x27A03B0");
        }
    }

    [Token(Token = "0x20000BC")]
    [CompilerGenerated]
    private sealed class _E077
    {
        [Token(Token = "0x40001CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CommunicationId _E000;

        [Token(Token = "0x40001CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public WrappedObject _E001;

        [Token(Token = "0x40001D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public _E076 _E002;

        [Token(Token = "0x600039E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E077()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600039E token=0x600039E RVA=0x6C2000");
        }

        [Token(Token = "0x600039F")]
        [Address(RVA = "0x27A0400", Offset = "0x279EE00", VA = "0x1827A0400")]
        internal void _E000()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600039F token=0x600039F RVA=0x27A0400");
        }
    }

    [Token(Token = "0x20000BD")]
    [CompilerGenerated]
    private sealed class _E078
    {
        [Token(Token = "0x40001D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public object _E000;

        [Token(Token = "0x60003A0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E078()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003A0 token=0x60003A0 RVA=0x6C2000");
        }

        [Token(Token = "0x60003A1")]
        [Address(RVA = "0x27A0440", Offset = "0x279EE40", VA = "0x1827A0440")]
        internal bool _E000(KeyValuePair<CommunicationId, WrappedObject> _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003A1 token=0x60003A1 RVA=0x27A0440");
        }
    }

    [Token(Token = "0x40001C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly IPipe m__E000;

    [Token(Token = "0x40001C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly _E072 m__E001;

    [Token(Token = "0x40001C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly ICommunicationErrorHandler m__E002;

    [Token(Token = "0x40001C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly Dictionary<CommunicationId, WrappedObject> m__E003;

    [Token(Token = "0x40001C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly Indexer m__E004;

    [Token(Token = "0x40001C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private IRemoteCommunicator m__E005;

    [Token(Token = "0x600038D")]
    [Address(RVA = "0x279E1A0", Offset = "0x279CBA0", VA = "0x18279E1A0")]
    internal _E076(IPipe _E000, _E072 _E001, ICommunicationErrorHandler _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600038D token=0x600038D RVA=0x279E1A0");
    }

    [Token(Token = "0x600038E")]
    [Address(RVA = "0x279E3F0", Offset = "0x279CDF0", VA = "0x18279E3F0")]
    internal void _E000(_E074 _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600038E token=0x600038E RVA=0x279E3F0");
    }

    [Token(Token = "0x600038F")]
    [Address(RVA = "0x279EC50", Offset = "0x279D650", VA = "0x18279EC50")]
    internal void _E001()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600038F token=0x600038F RVA=0x279EC50");
    }

    [Token(Token = "0x6000390")]
    internal long _E002<_E000>(_E000 _E000, bool _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000390 token=0x6000390 RVA=unavailable");
    }

    [Token(Token = "0x6000391")]
    [Address(RVA = "0x279F050", Offset = "0x279DA50", VA = "0x18279F050")]
    internal CommunicationId _E003(WrappedObject _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000391 token=0x6000391 RVA=0x279F050");
    }

    [Token(Token = "0x6000392")]
    [Address(RVA = "0x279F0A0", Offset = "0x279DAA0", VA = "0x18279F0A0")]
    private CommunicationId _E004(WrappedObject _E000, long _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000392 token=0x6000392 RVA=0x279F0A0");
    }

    [Token(Token = "0x6000393")]
    [Address(RVA = "0x279F4A0", Offset = "0x279DEA0", VA = "0x18279F4A0")]
    internal bool _E005(Type _E000, long _E001, bool _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000393 token=0x6000393 RVA=0x279F4A0");
    }

    [Token(Token = "0x6000394")]
    [Address(RVA = "0x279F590", Offset = "0x279DF90", VA = "0x18279F590")]
    internal bool _E006(object _E000, bool _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000394 token=0x6000394 RVA=0x279F590");
    }

    [Token(Token = "0x6000395")]
    [Address(RVA = "0x279F7E0", Offset = "0x279E1E0", VA = "0x18279F7E0")]
    private bool _E007(ref CommunicationId _E000, bool _E001, [Optional] WrappedObject _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000395 token=0x6000395 RVA=0x279F7E0");
    }

    [Token(Token = "0x6000396")]
    [Address(RVA = "0x279FC70", Offset = "0x279E670", VA = "0x18279FC70")]
    internal void _E008(BinaryReader _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000396 token=0x6000396 RVA=0x279FC70");
    }

    [Token(Token = "0x6000397")]
    [Address(RVA = "0x279FDB0", Offset = "0x279E7B0", VA = "0x18279FDB0")]
    private bool _E009(BinaryReader _E000, ref CommunicationId _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000397 token=0x6000397 RVA=0x279FDB0");
    }
}

[Token(Token = "0x20000BE")]
internal static class _E079
{
    [Token(Token = "0x20000BF")]
    internal static class _E07A
    {
        [Token(Token = "0x20000C0")]
        [CompilerGenerated]
        private sealed class _E07B
        {
            [Token(Token = "0x40001D2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Action<BinaryWriter, object> _E000;

            [Token(Token = "0x60003A4")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _E07B()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003A4 token=0x60003A4 RVA=0x6C2000");
            }

            [Token(Token = "0x60003A5")]
            [Address(RVA = "0x27A0D10", Offset = "0x279F710", VA = "0x1827A0D10")]
            internal void _E000(BinaryWriter _E000, IPipe _E001, object _E002)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003A5 token=0x60003A5 RVA=0x27A0D10");
            }
        }

        [Token(Token = "0x60003A3")]
        [Address(RVA = "0x27A0790", Offset = "0x279F190", VA = "0x1827A0790")]
        internal static _E02D Create(Type type, _E02F codeFactory)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003A3 token=0x60003A3 RVA=0x27A0790");
        }
    }

    [Token(Token = "0x20000C1")]
    private static class _E07C
    {
        [Token(Token = "0x20000C2")]
        [CompilerGenerated]
        private sealed class _E07D
        {
            [Token(Token = "0x40001D3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public _E071 _E000;

            [Token(Token = "0x40001D4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public bool _E001;

            [Token(Token = "0x40001D5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _E072 _E002;

            [Token(Token = "0x60003A7")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _E07D()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003A7 token=0x60003A7 RVA=0x6C2000");
            }

            [Token(Token = "0x60003A8")]
            [Address(RVA = "0x27A0EE0", Offset = "0x279F8E0", VA = "0x1827A0EE0")]
            internal void _E000(BinaryWriter _E000, IPipe _E001, object _E002)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003A8 token=0x60003A8 RVA=0x27A0EE0");
            }
        }

        [Token(Token = "0x60003A6")]
        [Address(RVA = "0x27A0D40", Offset = "0x279F740", VA = "0x1827A0D40")]
        internal static _E02D Create(Type type, _E072 codeFactory, bool isCallback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003A6 token=0x60003A6 RVA=0x27A0D40");
        }
    }

    [Token(Token = "0x20000C3")]
    private static class _E07E
    {
        [Token(Token = "0x20000C4")]
        [CompilerGenerated]
        private sealed class _E07F
        {
            [Token(Token = "0x40001D6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public _E02D _E000;

            [Token(Token = "0x60003AA")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _E07F()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003AA token=0x60003AA RVA=0x6C2000");
            }

            [Token(Token = "0x60003AB")]
            [Address(RVA = "0x27A1400", Offset = "0x279FE00", VA = "0x1827A1400")]
            internal void _E000(BinaryWriter _E000, IPipe _E001, object _E002)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003AB token=0x60003AB RVA=0x27A1400");
            }
        }

        [Token(Token = "0x60003A9")]
        [Address(RVA = "0x27A1270", Offset = "0x279FC70", VA = "0x1827A1270")]
        internal static _E02D Create(Type type, _E02F codeFactory)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003A9 token=0x60003A9 RVA=0x27A1270");
        }
    }

    [Token(Token = "0x20000C5")]
    private static class _E080
    {
        [Token(Token = "0x20000C6")]
        [CompilerGenerated]
        private sealed class _E081
        {
            [Token(Token = "0x40001D7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Action<BinaryWriter, object> _E000;

            [Token(Token = "0x60003AD")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _E081()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003AD token=0x60003AD RVA=0x6C2000");
            }

            [Token(Token = "0x60003AE")]
            [Address(RVA = "0x27A1810", Offset = "0x27A0210", VA = "0x1827A1810")]
            internal void _E000(BinaryWriter _E000, IPipe _E001, object _E002)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003AE token=0x60003AE RVA=0x27A1810");
            }
        }

        [Token(Token = "0x60003AC")]
        [Address(RVA = "0x27A1690", Offset = "0x27A0090", VA = "0x1827A1690")]
        internal static _E02D Create()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003AC token=0x60003AC RVA=0x27A1690");
        }
    }

    [Token(Token = "0x20000C7")]
    private static class _E082
    {
        [Token(Token = "0x20000C8")]
        [CompilerGenerated]
        private sealed class _E083
        {
            [Token(Token = "0x40001D8")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Type _E000;

            [Token(Token = "0x40001D9")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public _E02D _E001;

            [Token(Token = "0x40001DA")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _E02F _E002;

            [Token(Token = "0x60003B3")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _E083()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B3 token=0x60003B3 RVA=0x6C2000");
            }

            [Token(Token = "0x60003B4")]
            [Address(RVA = "0x27A2790", Offset = "0x27A1190", VA = "0x1827A2790")]
            internal void _E000(BinaryWriter _E000, IPipe _E001, object _E002)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B4 token=0x60003B4 RVA=0x27A2790");
            }
        }

        [Token(Token = "0x20000C9")]
        [CompilerGenerated]
        private sealed class _E084
        {
            [Token(Token = "0x40001DB")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public _E02F _E000;

            [Token(Token = "0x40001DC")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public List<_E02D> _E001;

            [Token(Token = "0x40001DD")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public Func<PropertyInfo, _E02D> _E002;

            [Token(Token = "0x40001DE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public Func<FieldInfo, _E02D> _E003;

            [Token(Token = "0x60003B5")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _E084()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B5 token=0x60003B5 RVA=0x6C2000");
            }

            [Token(Token = "0x60003B6")]
            [Address(RVA = "0x27A28E0", Offset = "0x27A12E0", VA = "0x1827A28E0")]
            internal _E02D _E000(PropertyInfo _E000)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B6 token=0x60003B6 RVA=0x27A28E0");
            }

            [Token(Token = "0x60003B7")]
            [Address(RVA = "0x27A2A80", Offset = "0x27A1480", VA = "0x1827A2A80")]
            internal _E02D _E001(FieldInfo _E000)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B7 token=0x60003B7 RVA=0x27A2A80");
            }

            [Token(Token = "0x60003B8")]
            [Address(RVA = "0x27A2C20", Offset = "0x27A1620", VA = "0x1827A2C20")]
            internal void _E002(BinaryWriter _E000, IPipe _E001, object _E002)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B8 token=0x60003B8 RVA=0x27A2C20");
            }
        }

        [Serializable]
        [Token(Token = "0x20000CA")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x40001DF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x40001E0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public static Func<PropertyInfo, bool> _003C_003E9__1_0;

            [Token(Token = "0x40001E1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public static Func<FieldInfo, bool> _003C_003E9__1_2;

            [Token(Token = "0x60003B9")]
            [Address(RVA = "0x27A2DC0", Offset = "0x27A17C0", VA = "0x1827A2DC0")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B9 token=0x60003B9 RVA=0x27A2DC0");
            }

            [Token(Token = "0x60003BA")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003BA token=0x60003BA RVA=0x6C2000");
            }

            [Token(Token = "0x60003BB")]
            [Address(RVA = "0x278C4C0", Offset = "0x278AEC0", VA = "0x18278C4C0")]
            internal bool _E000(PropertyInfo _E000)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003BB token=0x60003BB RVA=0x278C4C0");
            }

            [Token(Token = "0x60003BC")]
            [Address(RVA = "0x278C510", Offset = "0x278AF10", VA = "0x18278C510")]
            internal bool _E001(FieldInfo _E000)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003BC token=0x60003BC RVA=0x278C510");
            }
        }

        [Token(Token = "0x20000CB")]
        [CompilerGenerated]
        private sealed class _E085
        {
            [Token(Token = "0x40001E2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public PropertyInfo _E000;

            [Token(Token = "0x40001E3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public _E02D _E001;

            [Token(Token = "0x60003BD")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _E085()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003BD token=0x60003BD RVA=0x6C2000");
            }

            [Token(Token = "0x60003BE")]
            [Address(RVA = "0x27A2E60", Offset = "0x27A1860", VA = "0x1827A2E60")]
            internal void _E000(BinaryWriter _E000, IPipe _E001, object _E002)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003BE token=0x60003BE RVA=0x27A2E60");
            }
        }

        [Token(Token = "0x20000CC")]
        [CompilerGenerated]
        private sealed class _E086
        {
            [Token(Token = "0x40001E4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public FieldInfo _E000;

            [Token(Token = "0x40001E5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public _E02D _E001;

            [Token(Token = "0x60003BF")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _E086()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003BF token=0x60003BF RVA=0x6C2000");
            }

            [Token(Token = "0x60003C0")]
            [Address(RVA = "0x27A2EE0", Offset = "0x27A18E0", VA = "0x1827A2EE0")]
            internal void _E000(BinaryWriter _E000, IPipe _E001, object _E002)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003C0 token=0x60003C0 RVA=0x27A2EE0");
            }
        }

        [Token(Token = "0x60003AF")]
        [Address(RVA = "0x27A1990", Offset = "0x27A0390", VA = "0x1827A1990")]
        internal static _E02D Create(Type type, _E02F codeFactory)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003AF token=0x60003AF RVA=0x27A1990");
        }

        [Token(Token = "0x60003B0")]
        [Address(RVA = "0x27A1BB0", Offset = "0x27A05B0", VA = "0x1827A1BB0")]
        private static _E02D _E000(Type _E000, _E02F _E001)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B0 token=0x60003B0 RVA=0x27A1BB0");
        }

        [Token(Token = "0x60003B1")]
        [Address(RVA = "0x27A2450", Offset = "0x27A0E50", VA = "0x1827A2450")]
        private static _E02D _E001(PropertyInfo _E000, _E02F _E001)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B1 token=0x60003B1 RVA=0x27A2450");
        }

        [Token(Token = "0x60003B2")]
        [Address(RVA = "0x27A25F0", Offset = "0x27A0FF0", VA = "0x1827A25F0")]
        private static _E02D _E002(FieldInfo _E000, _E02F _E001)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B2 token=0x60003B2 RVA=0x27A25F0");
        }
    }

    [Token(Token = "0x60003A2")]
    [Address(RVA = "0x27A04A0", Offset = "0x279EEA0", VA = "0x1827A04A0")]
    public static _E02D _E000(this Type _E000, _E072 _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003A2 token=0x60003A2 RVA=0x27A04A0");
    }
}

[Token(Token = "0x20000DF")]
internal sealed class _E088
{
    [Token(Token = "0x20000E0")]
    private delegate string _E089(int _E000);

    [Token(Token = "0x20000E1")]
    private sealed class _E08A
    {
        [Token(Token = "0x6000458")]
        [Address(RVA = "0x27A52C0", Offset = "0x27A3CC0", VA = "0x1827A52C0")]
        public MethodBuilder _E000(TypeBuilder _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000458 token=0x6000458 RVA=0x27A52C0");
        }

        [Token(Token = "0x6000459")]
        [Address(RVA = "0x27A5B90", Offset = "0x27A4590", VA = "0x1827A5B90")]
        public string _E001(Stream _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000459 token=0x6000459 RVA=0x27A5B90");
        }

        [Token(Token = "0x600045A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E08A()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600045A token=0x600045A RVA=0x6C2000");
        }

        [Token(Token = "0x600045B")]
        [Address(RVA = "0x27A5C30", Offset = "0x27A4630", VA = "0x1827A5C30")]
        static _E08A()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600045B token=0x600045B RVA=0x27A5C30");
        }
    }

    [Token(Token = "0x40001F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static string m__E000;

    [Token(Token = "0x40001F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static _E089 m__E001;

    [Token(Token = "0x6000450")]
    [Address(RVA = "0x27A4EC0", Offset = "0x27A38C0", VA = "0x1827A4EC0")]
    static _E088()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000450 token=0x6000450 RVA=0x27A4EC0");
    }

    [Token(Token = "0x6000451")]
    [Address(RVA = "0x27A5000", Offset = "0x27A3A00", VA = "0x1827A5000")]
    public static string _E000(int _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000451 token=0x6000451 RVA=0x27A5000");
    }

    [Token(Token = "0x6000452")]
    [Address(RVA = "0x27A5150", Offset = "0x27A3B50", VA = "0x1827A5150")]
    public static string _E001(int _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000452 token=0x6000452 RVA=0x27A5150");
    }

    [Token(Token = "0x6000453")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public _E088()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000453 token=0x6000453 RVA=0x6C2000");
    }
}

[Token(Token = "0x20000E2")]
[Obfuscation(Feature = "dead code", Exclude = true, StripAfterObfuscation = false)]
internal class _E08B
{
    [Token(Token = "0x40001F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static byte[] m__E000;

    [Token(Token = "0x40001F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static byte[] m__E001;

    [Token(Token = "0x600045C")]
    [Address(RVA = "0x27A5D40", Offset = "0x27A4740", VA = "0x1827A5D40")]
    static _E08B()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600045C token=0x600045C RVA=0x27A5D40");
    }

    [Token(Token = "0x600045D")]
    [Address(RVA = "0x27A6020", Offset = "0x27A4A20", VA = "0x1827A6020")]
    public static MemoryStream _E000(Stream _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600045D token=0x600045D RVA=0x27A6020");
    }

    [Token(Token = "0x600045E")]
    [Address(RVA = "0x27A6CA0", Offset = "0x27A56A0", VA = "0x1827A6CA0")]
    private static byte[] _E001(byte[] _E000, int _E001, int _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600045E token=0x600045E RVA=0x27A6CA0");
    }

    [Token(Token = "0x600045F")]
    [Address(RVA = "0x27A6D50", Offset = "0x27A5750", VA = "0x1827A6D50")]
    private static void _E002(Stream _E000, Stream _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600045F token=0x600045F RVA=0x27A6D50");
    }

    [Token(Token = "0x6000460")]
    [Address(RVA = "0x27A6E10", Offset = "0x27A5810", VA = "0x1827A6E10")]
    private static RSAParameters _E003(byte[] _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000460 token=0x6000460 RVA=0x27A6E10");
    }

    [Token(Token = "0x6000461")]
    [Address(RVA = "0x27A7DB0", Offset = "0x27A67B0", VA = "0x1827A7DB0")]
    private static bool _E004(byte[] _E000, byte[] _E001, int _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000461 token=0x6000461 RVA=0x27A7DB0");
    }

    [Token(Token = "0x6000462")]
    [Address(RVA = "0x27A7E80", Offset = "0x27A6880", VA = "0x1827A7E80")]
    private static bool _E005(RSACryptoServiceProvider _E000, Stream _E001, byte[] _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000462 token=0x6000462 RVA=0x27A7E80");
    }

    [Token(Token = "0x6000463")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public _E08B()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000463 token=0x6000463 RVA=0x6C2000");
    }

    [Token(Token = "0x6000464")]
    [Address(RVA = "0x27A8070", Offset = "0x27A6A70", VA = "0x1827A8070")]
    internal static int _E006(int _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000464 token=0x6000464 RVA=0x27A8070");
    }
}

[Token(Token = "0x20000E3")]
internal sealed class _E08C
{
    [Token(Token = "0x20000E4")]
    private sealed class _E08D
    {
        [Token(Token = "0x6000476")]
        [Address(RVA = "0x27AB220", Offset = "0x27A9C20", VA = "0x1827AB220")]
        internal static int[] _E000(int[] _E000, int _E001)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000476 token=0x6000476 RVA=0x27AB220");
        }

        [Token(Token = "0x6000477")]
        [Address(RVA = "0x27AB690", Offset = "0x27AA090", VA = "0x1827AB690")]
        private static int[] _E001(int[] _E000, int _E001)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000477 token=0x6000477 RVA=0x27AB690");
        }

        [Token(Token = "0x6000478")]
        [Address(RVA = "0x27ABB50", Offset = "0x27AA550", VA = "0x1827ABB50")]
        private static int[] _E002(int[] _E000, int[] _E001)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000478 token=0x6000478 RVA=0x27ABB50");
        }

        [Token(Token = "0x6000479")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _E08D()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000479 token=0x6000479 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20000E5")]
    private struct _E08E
    {
        [Token(Token = "0x40001FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        internal _E090 _E000;

        [Token(Token = "0x40001FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        internal ushort _E001;
    }

    [Token(Token = "0x40001F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    internal static _E090[] _E000;

    [Token(Token = "0x40001F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    internal static _E090[] _E001;

    [Token(Token = "0x40001F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    internal static _E092 _E002;

    [Token(Token = "0x40001F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    internal static readonly int[] _E003;

    [Token(Token = "0x40001FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    internal static readonly int[] _E004;

    [Token(Token = "0x40001FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    internal static readonly int[] _E005;

    [Token(Token = "0x40001FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    internal static readonly int[] _E006;

    [Token(Token = "0x40001FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    internal static readonly int[] _E007;

    [Token(Token = "0x6000465")]
    [Address(RVA = "0x27A80A0", Offset = "0x27A6AA0", VA = "0x1827A80A0")]
    static _E08C()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000465 token=0x6000465 RVA=0x27A80A0");
    }

    [Token(Token = "0x6000466")]
    [Address(RVA = "0x27A9760", Offset = "0x27A8160", VA = "0x1827A9760")]
    internal static int _E000(int[] _E000, int[] _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000466 token=0x6000466 RVA=0x27A9760");
    }

    [Token(Token = "0x6000467")]
    [Address(RVA = "0x27A9860", Offset = "0x27A8260", VA = "0x1827A9860")]
    internal static int _E001(int[] _E000, int[] _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000467 token=0x6000467 RVA=0x27A9860");
    }

    [Token(Token = "0x6000468")]
    [Address(RVA = "0x27A9A60", Offset = "0x27A8460", VA = "0x1827A9A60")]
    internal static _E090[] _E002(int[] _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000468 token=0x6000468 RVA=0x27A9A60");
    }

    [Token(Token = "0x6000469")]
    [Address(RVA = "0x27A9BB0", Offset = "0x27A85B0", VA = "0x1827A9BB0")]
    internal static void _E003(_E090[] _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000469 token=0x6000469 RVA=0x27A9BB0");
    }

    [Token(Token = "0x600046A")]
    [Address(RVA = "0x27A9F60", Offset = "0x27A8960", VA = "0x1827A9F60")]
    internal static _E092 _E004(_E090[] _E000, _E090[] _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600046A token=0x600046A RVA=0x27A9F60");
    }

    [Token(Token = "0x600046B")]
    [Address(RVA = "0x27AA0C0", Offset = "0x27A8AC0", VA = "0x1827AA0C0")]
    internal static _E091 _E005(_E090[] _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600046B token=0x600046B RVA=0x27AA0C0");
    }

    [Token(Token = "0x600046C")]
    [Address(RVA = "0x27AA2E0", Offset = "0x27A8CE0", VA = "0x1827AA2E0")]
    private static _E091 _E006(_E08E[] _E000, int _E001, int _E002, int _E003)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600046C token=0x600046C RVA=0x27AA2E0");
    }

    [Token(Token = "0x600046D")]
    [Address(RVA = "0x27AA7D0", Offset = "0x27A91D0", VA = "0x1827AA7D0")]
    internal static void _E007(int _E000, out int _E001, out int _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600046D token=0x600046D RVA=0x27AA7D0");
    }

    [Token(Token = "0x600046E")]
    [Address(RVA = "0x27AA890", Offset = "0x27A9290", VA = "0x1827AA890")]
    internal static void _E008(int _E000, out int _E001, out int _E002, out int _E003)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600046E token=0x600046E RVA=0x27AA890");
    }

    [Token(Token = "0x600046F")]
    [Address(RVA = "0x27AAAA0", Offset = "0x27A94A0", VA = "0x1827AAAA0")]
    internal static void _E009(int _E000, out int _E001, out int _E002, out int _E003)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600046F token=0x600046F RVA=0x27AAAA0");
    }

    [Token(Token = "0x6000470")]
    [Address(RVA = "0x27AACA0", Offset = "0x27A96A0", VA = "0x1827AACA0")]
    internal static int[] _E00A(int[] _E000, int _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000470 token=0x6000470 RVA=0x27AACA0");
    }

    [Token(Token = "0x6000471")]
    [Address(RVA = "0x27AACB0", Offset = "0x27A96B0", VA = "0x1827AACB0")]
    internal static int[] _E00B(int[] _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000471 token=0x6000471 RVA=0x27AACB0");
    }

    [Token(Token = "0x6000472")]
    [Address(RVA = "0x27AACC0", Offset = "0x27A96C0", VA = "0x1827AACC0")]
    internal static int _E00C(int _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000472 token=0x6000472 RVA=0x27AACC0");
    }

    [Token(Token = "0x6000473")]
    [Address(RVA = "0x27AACF0", Offset = "0x27A96F0", VA = "0x1827AACF0")]
    internal static int[] _E00D(int[] _E000, int _E001, int _E002)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000473 token=0x6000473 RVA=0x27AACF0");
    }

    [Token(Token = "0x6000474")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public _E08C()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000474 token=0x6000474 RVA=0x6C2000");
    }

    [Token(Token = "0x6000475")]
    [Address(RVA = "0x27AB130", Offset = "0x27A9B30", VA = "0x1827AB130")]
    internal static int _E00E(int _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000475 token=0x6000475 RVA=0x27AB130");
    }
}

[Token(Token = "0x20000E6")]
[DefaultMember("Item")]
internal class _E08F
{
    [Token(Token = "0x4000200")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private int[] m__E000;

    [Token(Token = "0x4000201")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private int m__E001;

    [Token(Token = "0x17000082")]
    public int _E000
    {
        [Token(Token = "0x600047A")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600047A token=0x600047A RVA=0x78F5F0"); }
    }

    // C# has no syntax for parameterized property ''.
    // Its 'property:' attributes below are ignored by the compiler (CS0657).
    [property: Token(Token = "0x17000083")]
    [Token(Token = "0x600047B")]
    [Address(RVA = "0x27ABE20", Offset = "0x27AA820", VA = "0x1827ABE20")]
    public int get__E001(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600047B token=0x600047B RVA=0x27ABE20");
    }

    [Token(Token = "0x600047C")]
    [Address(RVA = "0x27ABE50", Offset = "0x27AA850", VA = "0x1827ABE50")]
    public _E08F()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600047C token=0x600047C RVA=0x27ABE50");
    }

    [Token(Token = "0x600047D")]
    [Address(RVA = "0x27ABEE0", Offset = "0x27AA8E0", VA = "0x1827ABEE0")]
    public int _E000(int _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600047D token=0x600047D RVA=0x27ABEE0");
    }

    [Token(Token = "0x600047E")]
    [Address(RVA = "0x27ABFF0", Offset = "0x27AA9F0", VA = "0x1827ABFF0")]
    public int[] _E001()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600047E token=0x600047E RVA=0x27ABFF0");
    }
}

[Token(Token = "0x20000E7")]
internal struct _E090
{
    [Token(Token = "0x4000202")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public int _E000;

    [Token(Token = "0x4000203")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
    public int _E001;
}

[Token(Token = "0x20000E8")]
internal sealed class _E091
{
    [Token(Token = "0x4000204")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    internal bool _E000;

    [Token(Token = "0x4000205")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x12")]
    internal ushort _E001;

    [Token(Token = "0x4000206")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    internal _E091 _E002;

    [Token(Token = "0x4000207")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    internal _E091 _E003;

    [Token(Token = "0x600047F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public _E091()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600047F token=0x600047F RVA=0x6C2000");
    }
}

[Token(Token = "0x20000E9")]
internal sealed class _E092
{
    [Token(Token = "0x4000208")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    internal _E091 _E000;

    [Token(Token = "0x4000209")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    internal _E091 _E001;

    [Token(Token = "0x6000480")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public _E092()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000480 token=0x6000480 RVA=0x6C2000");
    }
}

[Token(Token = "0x20000EA")]
internal sealed class _E093
{
    [Token(Token = "0x20000EB")]
    public sealed class _E094
    {
        [Token(Token = "0x400020A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private _E096 m__E000;

        [Token(Token = "0x400020B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private _E095 m__E001;

        [Token(Token = "0x400020C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private _E092 m__E002;

        [Token(Token = "0x400020D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private int m__E003;

        [Token(Token = "0x400020E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        private int m__E004;

        [Token(Token = "0x400020F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private bool m__E005;

        [Token(Token = "0x4000210")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        private int m__E006;

        [Token(Token = "0x4000211")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private long m__E007;

        [Token(Token = "0x4000212")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private long m__E008;

        [Token(Token = "0x4000213")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private bool m__E009;

        [Token(Token = "0x4000214")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        private int m__E00A;

        [Token(Token = "0x4000215")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private bool _E00B;

        [Token(Token = "0x6000483")]
        [Address(RVA = "0x27AC1C0", Offset = "0x27AABC0", VA = "0x1827AC1C0")]
        public _E094(Stream _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000483 token=0x6000483 RVA=0x27AC1C0");
        }

        [Token(Token = "0x6000484")]
        [Address(RVA = "0x27AC400", Offset = "0x27AAE00", VA = "0x1827AC400")]
        public int _E000(byte[] _E000, int _E001, int _E002)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000484 token=0x6000484 RVA=0x27AC400");
        }

        [Token(Token = "0x6000485")]
        [Address(RVA = "0x27AC540", Offset = "0x27AAF40", VA = "0x1827AC540")]
        private bool _E001()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000485 token=0x6000485 RVA=0x27AC540");
        }

        [Token(Token = "0x6000486")]
        [Address(RVA = "0x27AC980", Offset = "0x27AB380", VA = "0x1827AC980")]
        private int _E002(byte[] _E000, int _E001, int _E002)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000486 token=0x6000486 RVA=0x27AC980");
        }

        [Token(Token = "0x6000487")]
        [Address(RVA = "0x27ACD70", Offset = "0x27AB770", VA = "0x1827ACD70")]
        private void _E003(byte[] _E000, ref int _E001, ref int _E002)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000487 token=0x6000487 RVA=0x27ACD70");
        }

        [Token(Token = "0x6000488")]
        [Address(RVA = "0x27AD0B0", Offset = "0x27ABAB0", VA = "0x1827AD0B0")]
        public bool _E004(int _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000488 token=0x6000488 RVA=0x27AD0B0");
        }

        [Token(Token = "0x6000489")]
        [Address(RVA = "0x27AD180", Offset = "0x27ABB80", VA = "0x1827AD180")]
        public void _E005()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000489 token=0x6000489 RVA=0x27AD180");
        }

        [Token(Token = "0x600048A")]
        [Address(RVA = "0x27AD2D0", Offset = "0x27ABCD0", VA = "0x1827AD2D0")]
        private static int _E006(_E095 _E000, _E091 _E001)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600048A token=0x600048A RVA=0x27AD2D0");
        }

        [Token(Token = "0x600048B")]
        [Address(RVA = "0x27AD340", Offset = "0x27ABD40", VA = "0x1827AD340")]
        private static int _E007(_E095 _E000, int _E001)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600048B token=0x600048B RVA=0x27AD340");
        }

        [Token(Token = "0x600048C")]
        [Address(RVA = "0x27AD450", Offset = "0x27ABE50", VA = "0x1827AD450")]
        private static int _E008(_E095 _E000, _E091 _E001)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600048C token=0x600048C RVA=0x27AD450");
        }

        [Token(Token = "0x600048D")]
        [Address(RVA = "0x27AD640", Offset = "0x27AC040", VA = "0x1827AD640")]
        private void _E009(_E095 _E000, out _E090[] _E001, out _E090[] _E002)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600048D token=0x600048D RVA=0x27AD640");
        }

        [Token(Token = "0x600048E")]
        [Address(RVA = "0x27ADCF0", Offset = "0x27AC6F0", VA = "0x1827ADCF0")]
        private static int[] _E00A(_E095 _E000, _E091 _E001, int _E002)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600048E token=0x600048E RVA=0x27ADCF0");
        }
    }

    [Token(Token = "0x20000EC")]
    private sealed class _E095
    {
        [Token(Token = "0x4000216")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private uint m__E000;

        [Token(Token = "0x4000217")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        private int m__E001;

        [Token(Token = "0x4000218")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private int m__E002;

        [Token(Token = "0x4000219")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private Stream _E003;

        [Token(Token = "0x400021A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        internal long _E004;

        [Token(Token = "0x600048F")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        internal _E095(Stream _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600048F token=0x600048F RVA=0x710A20");
        }

        [Token(Token = "0x6000490")]
        [Address(RVA = "0x27AE070", Offset = "0x27ACA70", VA = "0x1827AE070")]
        internal int _E000(int _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000490 token=0x6000490 RVA=0x27AE070");
        }

        [Token(Token = "0x6000491")]
        [Address(RVA = "0x27AE190", Offset = "0x27ACB90", VA = "0x1827AE190")]
        internal void _E001()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000491 token=0x6000491 RVA=0x27AE190");
        }

        [Token(Token = "0x6000492")]
        [Address(RVA = "0x27AE1C0", Offset = "0x27ACBC0", VA = "0x1827AE1C0")]
        internal void _E002(byte[] _E000, int _E001, int _E002)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000492 token=0x6000492 RVA=0x27AE1C0");
        }
    }

    [Token(Token = "0x20000ED")]
    private sealed class _E096
    {
        [Token(Token = "0x400021B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private byte[] m__E000;

        [Token(Token = "0x400021C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private int m__E001;

        [Token(Token = "0x400021D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        internal int _E002;

        [Token(Token = "0x400021E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        internal long _E003;

        [Token(Token = "0x6000493")]
        [Address(RVA = "0x27AE210", Offset = "0x27ACC10", VA = "0x1827AE210")]
        internal _E096(int _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000493 token=0x6000493 RVA=0x27AE210");
        }

        [Token(Token = "0x6000494")]
        [Address(RVA = "0x27AE2B0", Offset = "0x27ACCB0", VA = "0x1827AE2B0")]
        internal void _E000(byte _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000494 token=0x6000494 RVA=0x27AE2B0");
        }

        [Token(Token = "0x6000495")]
        [Address(RVA = "0x27AE300", Offset = "0x27ACD00", VA = "0x1827AE300")]
        internal void _E001(byte[] _E000, int _E001, int _E002)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000495 token=0x6000495 RVA=0x27AE300");
        }

        [Token(Token = "0x6000496")]
        [Address(RVA = "0x27AE520", Offset = "0x27ACF20", VA = "0x1827AE520")]
        internal byte[] _E002(int _E000, int _E001)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000496 token=0x6000496 RVA=0x27AE520");
        }
    }

    [Token(Token = "0x6000481")]
    [Address(RVA = "0x27AC060", Offset = "0x27AAA60", VA = "0x1827AC060")]
    public static void _E000(Stream _E000, Stream _E001)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000481 token=0x6000481 RVA=0x27AC060");
    }

    [Token(Token = "0x6000482")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public _E093()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000482 token=0x6000482 RVA=0x6C2000");
    }
}
