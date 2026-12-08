// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20038AF")]
public abstract class ContextInteractions<T> : BaseContextInteractions
    where T : struct, Enum
{
    [Token(Token = "0x40123E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_OnRedrawRequired;

    [Token(Token = "0x40123E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_OnCloseRequired;

    [Token(Token = "0x40123E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly IEnumerable<T> SubInteractions__BackingField;

    [Token(Token = "0x40123E7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected readonly ItemUiContext UIContext;

    [Token(Token = "0x40123E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly Dictionary<string, DynamicContextInteraction> _dynamicInteractions;

    [Token(Token = "0x40123E9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly IEnumerable<T> _allInteractions;

    [Token(Token = "0x17003843")]
    protected virtual IEnumerable<T> SubInteractions
    {
        [Token(Token = "0x6015B19")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B19 token=0x6015B19 RVA=unavailable"); }
    }

    [Token(Token = "0x17003844")]
    public virtual IEnumerable<T> AllInteractions
    {
        [Token(Token = "0x6015B1A")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B1A token=0x6015B1A RVA=unavailable"); }
    }

    [Token(Token = "0x17003845")]
    public virtual bool ExaminationRequired
    {
        [Token(Token = "0x6015B1B")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B1B token=0x6015B1B RVA=unavailable"); }
    }

    [Token(Token = "0x17003846")]
    public virtual Dictionary<T, string> CustomNames
    {
        [Token(Token = "0x6015B1C")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B1C token=0x6015B1C RVA=unavailable"); }
    }

    [Token(Token = "0x17003847")]
    public IEnumerable<DynamicContextInteraction> DynamicInteractions
    {
        [Token(Token = "0x6015B1D")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B1D token=0x6015B1D RVA=unavailable"); }
    }

    [Token(Token = "0x17003848")]
    public virtual bool HasIcons
    {
        [Token(Token = "0x6015B1E")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B1E token=0x6015B1E RVA=unavailable"); }
    }

    [Token(Token = "0x17003849")]
    public virtual bool HasInteractions
    {
        [Token(Token = "0x6015B1F")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B1F token=0x6015B1F RVA=unavailable"); }
    }

    [Token(Token = "0x14000458")]
    public event Action OnRedrawRequired
    {
        [Token(Token = "0x6015B15")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B15 token=0x6015B15 RVA=unavailable"); }
        [Token(Token = "0x6015B16")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B16 token=0x6015B16 RVA=unavailable"); }
    }

    [Token(Token = "0x14000459")]
    public event Action OnCloseRequired
    {
        [Token(Token = "0x6015B17")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B17 token=0x6015B17 RVA=unavailable"); }
        [Token(Token = "0x6015B18")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B18 token=0x6015B18 RVA=unavailable"); }
    }

    [Token(Token = "0x6015B20")]
    protected ContextInteractions(ItemUiContext uiContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B20 token=0x6015B20 RVA=unavailable");
    }

    [Token(Token = "0x6015B21")]
    protected abstract void ExecuteInteractionInternal(T interaction);

    [Token(Token = "0x6015B22")]
    public abstract bool IsActive(T button);

    [Token(Token = "0x6015B23")]
    public abstract IResult IsInteractive(T button);

    [Token(Token = "0x6015B24")]
    protected void RequestRedraw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B24 token=0x6015B24 RVA=unavailable");
    }

    [Token(Token = "0x6015B25")]
    protected void RequestClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B25 token=0x6015B25 RVA=unavailable");
    }

    [Token(Token = "0x6015B26")]
    public virtual Action SubscribeOnRedraw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B26 token=0x6015B26 RVA=unavailable");
    }

    [Token(Token = "0x6015B27")]
    public virtual bool TryGetCustomIcon(T key, out Sprite icon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B27 token=0x6015B27 RVA=unavailable");
    }

    [Token(Token = "0x6015B28")]
    public virtual Action SubscribeOnClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B28 token=0x6015B28 RVA=unavailable");
    }

    [Token(Token = "0x6015B29")]
    protected void AddDynamicInteraction(
        string id,
        string key,
        Action callback,
        [Optional] Sprite icon,
        [Optional] Enum buttonType,
        [Optional] string error
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B29 token=0x6015B29 RVA=unavailable");
    }

    [Token(Token = "0x6015B2A")]
    protected void RemoveDynamicInteraction(string key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B2A token=0x6015B2A RVA=unavailable");
    }

    [Token(Token = "0x6015B2B")]
    public virtual void CreateSubInteractions(T parentInteraction, ISubInteractionsWrapper subInteractionsWrapper)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B2B token=0x6015B2B RVA=unavailable");
    }

    [Token(Token = "0x6015B2C")]
    public bool HasSubInteractions(T interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B2C token=0x6015B2C RVA=unavailable");
    }

    [Token(Token = "0x6015B2D")]
    public IResult IsInteractionAvailable(T interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B2D token=0x6015B2D RVA=unavailable");
    }

    [Token(Token = "0x6015B2E")]
    public bool ExecuteDynamicInteraction(string dynamicInteraction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B2E token=0x6015B2E RVA=unavailable");
    }

    [Token(Token = "0x6015B2F")]
    public bool ExecuteInteraction(T interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B2F token=0x6015B2F RVA=unavailable");
    }

    [Token(Token = "0x6015B30")]
    static ContextInteractions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B30 token=0x6015B30 RVA=unavailable");
    }

    [Token(Token = "0x6015B31")]
    [CompilerGenerated]
    private void _003CSubscribeOnRedraw_003Eb__30_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B31 token=0x6015B31 RVA=unavailable");
    }

    [Token(Token = "0x6015B32")]
    [CompilerGenerated]
    private void _003CSubscribeOnClose_003Eb__32_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015B32 token=0x6015B32 RVA=unavailable");
    }
}
