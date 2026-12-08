// Reconstructed game type-keyed store. Native generic bodies reviewed for each member.
// Evidence: evidence/types-dictionary-recovery.json. Other NewAssembly types remain unresolved.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000004")]
public class TypesDictionary<T>
{
    [Token(Token = "0x4000002")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<Type, T> _permanentData;

    [Token(Token = "0x17000001")]
    public Dictionary<Type, T>.ValueCollection Values
    {
        [Token(Token = "0x6000003")]
        get
        {
            // Reimplemented token=0x06000003; native generic registration identifies Dictionary.Values.
            return _permanentData.Values;
        }
    }

    [Token(Token = "0x6000004")]
    public bool ContainsType(Type type)
    {
        // Reimplemented token=0x06000004; native FindEntry result is tested for a nonnegative index.
        return _permanentData.ContainsKey(type);
    }

    [Token(Token = "0x6000005")]
    public void Add<GT>(Type type, GT t)
        where GT : T
    {
        // Reimplemented token=0x06000005; native insertion mode throws on an existing key.
        _permanentData.Add(type, t);
    }

    [Token(Token = "0x6000006")]
    public void Add<GT>(GT t)
        where GT : T
    {
        // Reimplemented token=0x06000006; the key comes from GT's type handle, not t.GetType().
        _permanentData.Add(typeof(GT), t);
    }

    [Token(Token = "0x6000007")]
    public GT Get<GT>()
        where GT : T
    {
        // Reimplemented token=0x06000007; missing entries return default(GT), found entries are cast.
        return _permanentData.TryGetValue(typeof(GT), out T value) ? (GT)value : default(GT);
    }

    [Token(Token = "0x6000008")]
    public GT Get<GT>(Type type)
        where GT : T
    {
        // Reimplemented token=0x06000008; the explicit key and requested return type are independent.
        return _permanentData.TryGetValue(type, out T value) ? (GT)value : default(GT);
    }

    [Token(Token = "0x6000009")]
    public bool Remove(Type t)
    {
        // Reimplemented token=0x06000009; delegates to Dictionary.Remove(Type).
        return _permanentData.Remove(t);
    }

    [Token(Token = "0x600000A")]
    public bool Remove(T element)
    {
        // Reimplemented token=0x0600000A; removes by runtime type, without comparing stored values.
        return _permanentData.Remove(element.GetType());
    }

    [Token(Token = "0x600000B")]
    public void Clear()
    {
        // Reimplemented token=0x0600000B; delegates to Dictionary.Clear.
        _permanentData.Clear();
    }

    [Token(Token = "0x600000C")]
    public TypesDictionary()
    {
        // Reimplemented token=0x0600000C; allocate one default Dictionary<Type,T>.
        _permanentData = new Dictionary<Type, T>();
    }
}
