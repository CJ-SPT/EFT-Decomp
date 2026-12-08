// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003C5")]
public abstract class RenderStackObject : MonoBehaviour
{
    [Token(Token = "0x17000935")]
    public bool IsEnabled
    {
        [Token(Token = "0x6001968")]
        [Address(RVA = "0x4A82BB0", Offset = "0x4A815B0", VA = "0x184A82BB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001968 token=0x6001968 RVA=0x4A82BB0"); }
    }

    [Token(Token = "0x6001969")]
    public abstract void Refresh();

    [Token(Token = "0x600196A")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
    internal static bool IsSceneInstance(Component component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600196A token=0x600196A RVA=0x746A10");
    }

    [Token(Token = "0x600196B")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected RenderStackObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600196B token=0x600196B RVA=0x6C3700");
    }
}

[Token(Token = "0x20003C6")]
public abstract class RenderStackObject<TSelf, THost> : RenderStackObject
    where TSelf : RenderStackObject<TSelf, THost>
    where THost : class, IRenderStackObjectHost<TSelf>
{
    [Token(Token = "0x17000936")]
    protected static THost Host
    {
        [Token(Token = "0x600196C")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600196C token=0x600196C RVA=unavailable"); }
    }

    [Token(Token = "0x600196D")]
    public override void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600196D token=0x600196D RVA=unavailable");
    }

    [Token(Token = "0x600196E")]
    protected virtual void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600196E token=0x600196E RVA=unavailable");
    }

    [Token(Token = "0x600196F")]
    protected virtual void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600196F token=0x600196F RVA=unavailable");
    }

    [Token(Token = "0x6001970")]
    protected RenderStackObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001970 token=0x6001970 RVA=unavailable");
    }
}
