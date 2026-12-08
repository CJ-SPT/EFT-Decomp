// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A0E")]
public abstract class ComponentSystem<T, TS> : MonoBehaviour, IComponentSystem<T>
    where T : IComponent
    where TS : ComponentSystem<T, TS>
{
    [Token(Token = "0x4003C56")]
    [FieldOffset(Offset = "0x0")]
    protected List<T> Components;

    [Token(Token = "0x4003C57")]
    [FieldOffset(Offset = "0x0")]
    protected int registeredComponentsCount;

    [Token(Token = "0x17000B2F")]
    protected abstract bool HasUpdate
    {
        [Token(Token = "0x60047D5")]
        get;
    }

    [Token(Token = "0x17000B30")]
    protected abstract bool HasLateUpdate
    {
        [Token(Token = "0x60047D6")]
        get;
    }

    [Token(Token = "0x60047D7")]
    public static void Register(GameObject globalDotNotDestroy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047D7 token=0x60047D7 RVA=unavailable");
    }

    [Token(Token = "0x60047D8")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047D8 token=0x60047D8 RVA=unavailable");
    }

    [Token(Token = "0x60047D9")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047D9 token=0x60047D9 RVA=unavailable");
    }

    [Token(Token = "0x60047DA")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047DA token=0x60047DA RVA=unavailable");
    }

    [Token(Token = "0x60047DB")]
    protected virtual void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047DB token=0x60047DB RVA=unavailable");
    }

    [Token(Token = "0x60047DC")]
    protected abstract void UpdateComponent(T component);

    [Token(Token = "0x60047DD")]
    protected abstract void LateUpdateComponent(T component);

    [Token(Token = "0x60047DE")]
    public virtual void Register(T component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047DE token=0x60047DE RVA=unavailable");
    }

    [Token(Token = "0x60047DF")]
    public virtual void Unregister(T component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047DF token=0x60047DF RVA=unavailable");
    }

    [Token(Token = "0x60047E0")]
    protected ComponentSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060047E0 token=0x60047E0 RVA=unavailable");
    }
}
