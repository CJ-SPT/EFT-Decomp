using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

internal static class Program
{
    private static int checks;

    private interface IValue { }

    private class Base : IValue { }

    private sealed class Derived : Base { }

    private sealed class Other : IValue { }

    private struct Value : IValue
    {
        public int Number;
    }

    private static void Main()
    {
        VerifyDeclaredAndRuntimeKeys();
        VerifyExplicitKeysAndCasts();
        VerifyValuesAndMutation();
        VerifyValueTypes();
        VerifyNullInputs();
        VerifyContract();
        Console.WriteLine("TYPES_DICTIONARY_OK methods=10 checks=" + checks);
    }

    private static void VerifyDeclaredAndRuntimeKeys()
    {
        var store = new TypesDictionary<object>();
        var derived = new Derived();
        store.Add<Base>(derived);
        Check(store.ContainsType(typeof(Base)), "Implicit Add keys by the generic argument.");
        Check(!store.ContainsType(typeof(Derived)), "The object's derived runtime type is not the insertion key.");
        Check(ReferenceEquals(store.Get<Base>(), derived), "Get uses the requested declared type.");
        Check(store.Get<Derived>() == null, "A missing implicit key returns default rather than searching assignable types.");
        Check(ReferenceEquals(store.Get<Derived>(typeof(Base)), derived), "Explicit Get casts the stored value.");
        Check(!store.Remove((object)derived), "Element removal uses runtime type, independently of insertion's declared type.");
        Check(store.Remove(typeof(Base)), "Explicit removal uses the supplied key.");
        Check(!store.Remove(typeof(Base)), "Removing an absent key returns false.");
        store.Add(derived);
        Check(store.Remove((object)new Derived()), "Element removal does not compare stored value identity.");
        store.Add<Base>(null);
        Check(store.ContainsType(typeof(Base)) && store.Get<Base>() == null, "Null is retained under the declared type key.");
    }

    private static void VerifyExplicitKeysAndCasts()
    {
        var store = new TypesDictionary<object>();
        store.Add(typeof(string), 42);
        Check(store.Get<int>(typeof(string)) == 42, "An explicit key need not describe its value.");
        Throws<InvalidCastException>(() => store.Get<string>(typeof(string)), "Found values use a checked cast.");
        Throws<ArgumentException>(() => store.Add(typeof(string), 99), "Duplicate insertion throws rather than overwriting.");
        Check(store.Get<int>(typeof(string)) == 42, "Failed duplicate insertion preserves the original value.");
        store.Add<string>(typeof(decimal), null);
        Check(store.Get<string>(typeof(decimal)) == null, "A null reference can be retrieved.");
        Throws<NullReferenceException>(() => store.Get<int>(typeof(decimal)), "Unboxing a stored null is different from a missing value.");
        Check(store.Get<int>(typeof(Guid)) == 0, "An absent value-type lookup returns its zero default.");
        Check(store.Get<Value>(typeof(Guid)).Number == 0, "Missing struct lookup returns default(GT).");
        Check(store.Get<int?>(typeof(Guid)) == null, "Missing nullable lookup returns null.");
        store.Add<int?>(typeof(Uri), null);
        Check(store.Get<int?>(typeof(Uri)) == null, "A found null unboxes to an empty nullable.");
        store.Add(typeof(DateTime), 4);
        Check(store.Get<int?>(typeof(DateTime)) == 4, "A boxed underlying value can unbox to its nullable type.");
        store.Add(typeof(Version), 4L);
        Throws<InvalidCastException>(() => store.Get<int?>(typeof(Version)), "Nullable unboxing retains the underlying type check.");
        var interfaces = new TypesDictionary<IValue>();
        interfaces.Add<IValue>(new Other());
        Check(interfaces.Get<IValue>() is Other, "Interface type keys and values are supported.");
        Throws<InvalidCastException>(() => interfaces.Get<Base>(typeof(IValue)), "Incompatible reference casts throw.");
    }

    private static void VerifyValuesAndMutation()
    {
        var store = new TypesDictionary<object>();
        Dictionary<Type, object>.ValueCollection values = store.Values;
        Check(values.Count == 0 && ReferenceEquals(values, store.Values), "Values exposes the dictionary's cached collection.");
        store.Add<int>(8);
        store.Add<string>("text");
        Check(values.Count == 2 && values.Contains(8) && values.Contains("text"), "The returned value collection remains live.");
        using (var iterator = values.GetEnumerator())
        {
            Check(iterator.MoveNext(), "Values enumerates stored entries.");
            store.Add<decimal>(1m);
            Throws<InvalidOperationException>(() => iterator.MoveNext(), "Insertion invalidates an existing dictionary enumerator.");
        }
        var field = typeof(TypesDictionary<object>).GetField("_permanentData", BindingFlags.NonPublic | BindingFlags.Instance);
        object dictionary = field.GetValue(store);
        store.Clear();
        Check(values.Count == 0 && ReferenceEquals(dictionary, field.GetValue(store)), "Clear empties the original dictionary.");
        store.Clear();
        store.Add<int>(3);
        Check(values.Count == 1 && store.Get<int>() == 3, "The store remains reusable after repeated Clear.");
    }

    private static void VerifyValueTypes()
    {
        var store = new TypesDictionary<Value>();
        Value original = new Value { Number = 7 };
        store.Add(original);
        original.Number = 9;
        Value retrieved = store.Get<Value>();
        Check(retrieved.Number == 7, "Struct insertion copies its value.");
        retrieved.Number = 11;
        Check(store.Get<Value>().Number == 7, "Struct retrieval also returns a value copy.");
        Check(store.Remove(new Value { Number = 999 }), "Struct removal keys by type rather than equality.");
        Check(store.Get<Value>().Number == 0, "Missing struct values are zero-initialized.");
        var iface = new TypesDictionary<IValue>();
        iface.Add(new Value { Number = 14 });
        Check(iface.Get<Value>().Number == 14, "A struct can be stored through an interface-constrained method.");
        var nullable = new TypesDictionary<int?>();
        nullable.Add<int?>(null);
        Check(nullable.ContainsType(typeof(int?)), "A null nullable can still be stored under its declared key.");
        Throws<NullReferenceException>(() => nullable.Remove((int?)null), "Removing a null nullable uses boxing/GetType semantics.");
        nullable.Clear();
        nullable.Add<int?>((int?)4);
        Check(!nullable.Remove((int?)4), "A nonempty nullable's runtime type is its boxed underlying type.");
        Check(nullable.Remove(typeof(int?)), "The original declared nullable key remains present.");
    }

    private static void VerifyNullInputs()
    {
        var store = new TypesDictionary<object>();
        Throws<ArgumentNullException>(() => store.ContainsType(null), "Null ContainsType key delegates to Dictionary.");
        Throws<ArgumentNullException>(() => store.Add<object>(null, null), "Null Add key delegates to Dictionary.");
        Throws<ArgumentNullException>(() => store.Get<object>(null), "Null Get key delegates to Dictionary.");
        Throws<ArgumentNullException>(() => store.Remove((Type)null), "Null explicit removal key delegates to Dictionary.");
        Throws<NullReferenceException>(() => store.Remove((object)null), "Null element removal dereferences the element.");
        Check(store.Values.Count == 0, "Failed operations leave an empty store unchanged.");
    }

    private static void VerifyContract()
    {
        Type type = typeof(TypesDictionary<>);
        Check(type.IsPublic && !type.IsSealed && type.BaseType == typeof(object), "Original public, unsealed generic class.");
        Type argument = type.GetGenericArguments()[0];
        Check(
            argument.GenericParameterAttributes == GenericParameterAttributes.None && argument.GetGenericParameterConstraints().Length == 0,
            "T has no class/value-type or interface constraint."
        );
        var fields = type.GetFields(
            BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static
        );
        Check(
            fields.Length == 1 && fields[0].Name == "_permanentData" && fields[0].IsPrivate && fields[0].IsInitOnly,
            "Original single readonly dictionary field."
        );
        var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        Check(methods.Length == 9 && type.GetConstructors().Length == 1, "Original nine instance methods/accessors and one constructor.");
        foreach (var method in methods.Where(method => method.IsGenericMethodDefinition))
        {
            Type generic = method.GetGenericArguments().Single();
            Check(
                generic.Name == "GT" && generic.GenericParameterAttributes == GenericParameterAttributes.None,
                "Original unconstrained GT parameter flags."
            );
            Check(generic.GetGenericParameterConstraints().SequenceEqual(new[] { argument }), "Each GT retains the GT:T constraint.");
        }
    }

    private static void Check(bool condition, string message)
    {
        checks++;
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static void Throws<T>(Action action, string message)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T)
        {
            checks++;
            return;
        }
        throw new InvalidOperationException(message);
    }
}
