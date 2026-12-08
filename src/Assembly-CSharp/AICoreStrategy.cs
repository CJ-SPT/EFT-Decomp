// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x200010B")]
public abstract class AICoreStrategy<T>
{
    [Token(Token = "0x400068B")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<int, AICoreLayer<T>> _layers;

    [Token(Token = "0x400068C")]
    [FieldOffset(Offset = "0x0")]
    private readonly List<AICoreLayer<T>> _activeLayers;

    [Token(Token = "0x400068D")]
    [FieldOffset(Offset = "0x0")]
    private readonly HashSet<int> _activeLayersHash;

    [Token(Token = "0x400068E")]
    [FieldOffset(Offset = "0x0")]
    private AICoreAgentBase _coreAgent;

    [Token(Token = "0x400068F")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<AICoreLayer<T>> m_OnLayerChangedTo;

    [Token(Token = "0x4000690")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private AICoreLayer<T> CurLayer__BackingField;

    [Token(Token = "0x170001EB")]
    protected AICoreLayer<T> CurLayer
    {
        [Token(Token = "0x60006CD")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006CD token=0x60006CD RVA=unavailable"); }
        [Token(Token = "0x60006CE")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006CE token=0x60006CE RVA=unavailable"); }
    }

    [Token(Token = "0x1400000B")]
    public event Action<AICoreLayer<T>> OnLayerChangedTo
    {
        [Token(Token = "0x60006CB")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006CB token=0x60006CB RVA=unavailable"); }
        [Token(Token = "0x60006CC")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006CC token=0x60006CC RVA=unavailable"); }
    }

    [Token(Token = "0x60006CF")]
    public void Activate(AICoreAgentBase coreAgent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006CF token=0x60006CF RVA=unavailable");
    }

    [Token(Token = "0x60006D0")]
    public AICoreActionResult<T, CoreActionResultParams>? Update(AICoreActionResult<T, CoreActionResultParams> prevResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006D0 token=0x60006D0 RVA=unavailable");
    }

    [Token(Token = "0x60006D1")]
    public void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006D1 token=0x60006D1 RVA=unavailable");
    }

    [Token(Token = "0x60006D2")]
    public string GetActiveLayerDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006D2 token=0x60006D2 RVA=unavailable");
    }

    [Token(Token = "0x60006D3")]
    public virtual void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006D3 token=0x60006D3 RVA=unavailable");
    }

    [Token(Token = "0x60006D4")]
    protected bool TryAddLayer(int index, AICoreLayer<T> layer, bool activeOnStart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006D4 token=0x60006D4 RVA=unavailable");
    }

    [Token(Token = "0x60006D5")]
    public void ActivateLayer(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006D5 token=0x60006D5 RVA=unavailable");
    }

    [Token(Token = "0x60006D6")]
    protected bool IsLayerActive(AICoreLayer<T> index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006D6 token=0x60006D6 RVA=unavailable");
    }

    [Token(Token = "0x60006D7")]
    public void DeactivateLayer(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006D7 token=0x60006D7 RVA=unavailable");
    }

    [Token(Token = "0x60006D8")]
    private void InsertLayerToActive(AICoreLayer<T> layer, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006D8 token=0x60006D8 RVA=unavailable");
    }

    [Token(Token = "0x60006D9")]
    public bool HaveLayer<TLayer>()
        where TLayer : AICoreLayer<T>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006D9 token=0x60006D9 RVA=unavailable");
    }

    [Token(Token = "0x60006DA")]
    public bool HaveLayer<TLayer>(out TLayer layerTarget)
        where TLayer : AICoreLayer<T>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006DA token=0x60006DA RVA=unavailable");
    }

    [Token(Token = "0x60006DB")]
    public bool IsLayerActive<TLayer>()
        where TLayer : AICoreLayer<T>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006DB token=0x60006DB RVA=unavailable");
    }

    [Token(Token = "0x60006DC")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006DC token=0x60006DC RVA=unavailable");
    }

    [Token(Token = "0x60006DD")]
    protected AICoreStrategy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006DD token=0x60006DD RVA=unavailable");
    }
}
