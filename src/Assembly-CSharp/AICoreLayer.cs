// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x2000108")]
public abstract class AICoreLayer<T>
{
    [Token(Token = "0x4000687")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<AICoreActionEnd> m_OnEndCurDecision;

    [Token(Token = "0x4000688")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<AICoreActionResult<T, CoreActionResultParams>> m_OnStartCurDecision;

    [Token(Token = "0x4000689")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool IsActive__BackingField;

    [Token(Token = "0x400068A")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private float LastChangeDecision__BackingField;

    [Token(Token = "0x170001E8")]
    public abstract int Priority
    {
        [Token(Token = "0x60006B2")]
        get;
    }

    [Token(Token = "0x170001E9")]
    public bool IsActive
    {
        [Token(Token = "0x60006B3")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006B3 token=0x60006B3 RVA=unavailable"); }
        [Token(Token = "0x60006B4")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006B4 token=0x60006B4 RVA=unavailable"); }
    }

    [Token(Token = "0x170001EA")]
    public float LastChangeDecision
    {
        [Token(Token = "0x60006B9")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006B9 token=0x60006B9 RVA=unavailable"); }
        [Token(Token = "0x60006BA")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006BA token=0x60006BA RVA=unavailable"); }
    }

    [Token(Token = "0x14000009")]
    public event Action<AICoreActionEnd> OnEndCurDecision
    {
        [Token(Token = "0x60006AE")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006AE token=0x60006AE RVA=unavailable"); }
        [Token(Token = "0x60006AF")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006AF token=0x60006AF RVA=unavailable"); }
    }

    [Token(Token = "0x1400000A")]
    public event Action<AICoreActionResult<T, CoreActionResultParams>> OnStartCurDecision
    {
        [Token(Token = "0x60006B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006B0 token=0x60006B0 RVA=unavailable"); }
        [Token(Token = "0x60006B1")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006B1 token=0x60006B1 RVA=unavailable"); }
    }

    [Token(Token = "0x60006B5")]
    public abstract AICoreActionResult<T, CoreActionResultParams> GetDecision();

    [Token(Token = "0x60006B6")]
    public abstract AICoreActionEnd ShallEndCurrentDecision(AICoreActionResult<T, CoreActionResultParams> curDecision);

    [Token(Token = "0x60006B7")]
    public abstract bool ShallUseNow();

    [Token(Token = "0x60006B8")]
    public virtual string GetCustomData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006B8 token=0x60006B8 RVA=unavailable");
    }

    [Token(Token = "0x60006BB")]
    public AICoreActionResult<T, CoreActionResultParams>? Update(AICoreActionResult<T, CoreActionResultParams>? prevDecision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006BB token=0x60006BB RVA=unavailable");
    }

    [Token(Token = "0x60006BC")]
    protected virtual void DecisionChanged(
        AICoreActionResult<T, CoreActionResultParams>? prevDecision,
        AICoreActionResult<T, CoreActionResultParams> nextDecision
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006BC token=0x60006BC RVA=unavailable");
    }

    [Token(Token = "0x60006BD")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006BD token=0x60006BD RVA=unavailable");
    }

    [Token(Token = "0x60006BE")]
    protected virtual void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006BE token=0x60006BE RVA=unavailable");
    }

    [Token(Token = "0x60006BF")]
    public virtual void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006BF token=0x60006BF RVA=unavailable");
    }

    [Token(Token = "0x60006C0")]
    public abstract string Name();

    [Token(Token = "0x60006C1")]
    protected virtual void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006C1 token=0x60006C1 RVA=unavailable");
    }

    [Token(Token = "0x60006C2")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006C2 token=0x60006C2 RVA=unavailable");
    }

    [Token(Token = "0x60006C3")]
    protected AICoreLayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006C3 token=0x60006C3 RVA=unavailable");
    }
}
