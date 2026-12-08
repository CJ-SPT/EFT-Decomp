// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003CBC")]
public abstract class BaseWindowContext<TContextType> : WindowContext
{
    [Token(Token = "0x40139CA")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_OnAccept;

    [Token(Token = "0x40139CB")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_OnDecline;

    [Token(Token = "0x40139CC")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_OnCloseSilent;

    [Token(Token = "0x40139CD")]
    [FieldOffset(Offset = "0x0")]
    private TaskCompletionSource<TContextType> _windowResultCompletionSource;

    [Token(Token = "0x40139CE")]
    [FieldOffset(Offset = "0x0")]
    private bool _open;

    [Token(Token = "0x40139CF")]
    [FieldOffset(Offset = "0x0")]
    private TContextType _result;

    [Token(Token = "0x40139D0")]
    [FieldOffset(Offset = "0x0")]
    private TaskCompletionSource<TContextType> _acceptCompletionSource;

    [Token(Token = "0x17003A9B")]
    public Task<TContextType> AcceptResult
    {
        [Token(Token = "0x6017151")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017151 token=0x6017151 RVA=unavailable"); }
    }

    [Token(Token = "0x17003A9C")]
    public Task<TContextType> WindowResult
    {
        [Token(Token = "0x6017152")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017152 token=0x6017152 RVA=unavailable"); }
    }

    [Token(Token = "0x17003A9D")]
    private TaskCompletionSource<TContextType> WindowResultCompletionSource
    {
        [Token(Token = "0x6017153")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017153 token=0x6017153 RVA=unavailable"); }
    }

    [Token(Token = "0x17003A9E")]
    private TaskCompletionSource<TContextType> AcceptCompletionSource
    {
        [Token(Token = "0x6017154")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017154 token=0x6017154 RVA=unavailable"); }
    }

    [Token(Token = "0x140004A0")]
    public event Action OnAccept
    {
        [Token(Token = "0x601714B")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601714B token=0x601714B RVA=unavailable"); }
        [Token(Token = "0x601714C")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601714C token=0x601714C RVA=unavailable"); }
    }

    [Token(Token = "0x140004A1")]
    public event Action OnDecline
    {
        [Token(Token = "0x601714D")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601714D token=0x601714D RVA=unavailable"); }
        [Token(Token = "0x601714E")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601714E token=0x601714E RVA=unavailable"); }
    }

    [Token(Token = "0x140004A2")]
    public event Action OnCloseSilent
    {
        [Token(Token = "0x601714F")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601714F token=0x601714F RVA=unavailable"); }
        [Token(Token = "0x6017150")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017150 token=0x6017150 RVA=unavailable"); }
    }

    [Token(Token = "0x6017155")]
    protected void Accept(TContextType value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017155 token=0x6017155 RVA=unavailable");
    }

    [Token(Token = "0x6017156")]
    protected void AcceptAndClose(TContextType value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017156 token=0x6017156 RVA=unavailable");
    }

    [Token(Token = "0x6017157")]
    public void Decline()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017157 token=0x6017157 RVA=unavailable");
    }

    [Token(Token = "0x6017158")]
    public void CloseSilent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017158 token=0x6017158 RVA=unavailable");
    }

    [Token(Token = "0x6017159")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017159 token=0x6017159 RVA=unavailable");
    }

    [Token(Token = "0x601715A")]
    private void SetResult(TContextType result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601715A token=0x601715A RVA=unavailable");
    }

    [Token(Token = "0x601715B")]
    protected BaseWindowContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601715B token=0x601715B RVA=unavailable");
    }
}
