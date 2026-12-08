// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003C9E")]
public class UISpawner<T> : UIElement
    where T : MonoBehaviour
{
    [Token(Token = "0x401392D")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected T _object;

    [Token(Token = "0x401392E")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected string _headerCaption;

    [Token(Token = "0x401392F")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected int _headerFontSize;

    [Token(Token = "0x4013930")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected List<Transform> _preservedChildren;

    [Token(Token = "0x4013931")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected float _minWidth;

    [Token(Token = "0x4013932")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected bool _useEllipsis;

    [Token(Token = "0x4013933")]
    [FieldOffset(Offset = "0x0")]
    private Action _localizationSubscription;

    [Token(Token = "0x4013934")]
    [FieldOffset(Offset = "0x0")]
    private T _spawnedObject;

    [Token(Token = "0x17003A90")]
    public T SpawnedObject
    {
        [Token(Token = "0x60170BB")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170BB token=0x60170BB RVA=unavailable"); }
    }

    [Token(Token = "0x60170BC")]
    protected virtual T SpawnObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170BC token=0x60170BC RVA=unavailable");
    }

    [Token(Token = "0x60170BD")]
    internal virtual void SetHeaderText(string caption, int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170BD token=0x60170BD RVA=unavailable");
    }

    [Token(Token = "0x60170BE")]
    protected virtual void SetMinWidth(float minWidth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170BE token=0x60170BE RVA=unavailable");
    }

    [Token(Token = "0x60170BF")]
    protected virtual void SetEllipsis(bool useEllipsis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170BF token=0x60170BF RVA=unavailable");
    }

    [Token(Token = "0x60170C0")]
    private void UpdateSpawnerLocale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170C0 token=0x60170C0 RVA=unavailable");
    }

    [Token(Token = "0x60170C1")]
    private void Cleanup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170C1 token=0x60170C1 RVA=unavailable");
    }

    [Token(Token = "0x60170C2")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170C2 token=0x60170C2 RVA=unavailable");
    }

    [Token(Token = "0x60170C3")]
    public UISpawner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170C3 token=0x60170C3 RVA=unavailable");
    }
}
