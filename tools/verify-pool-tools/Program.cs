using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;

internal static class Program
{
    private static int checks;
    private static int scenarios;

    private static int Main(string[] args)
    {
        try
        {
            string root = args.Length > 0 ? Path.GetFullPath(args[0]) : FindRoot();
            VerifyContracts(Path.Combine(root, "evidence", "pool-tools-contract.json"));
            Scenario("list prefill/FIFO/capacity/fallback", ListPrefill);
            Scenario("list clearing, identity and duplicate returns", ListReturns);
            Scenario("list invalid capacities and null return", ListErrors);
            Scenario("list reference-containing value clearing", ListStructs);
            Scenario("object prefill/FIFO/factory ordering", ObjectPrefill);
            Scenario("object null factory is deferred", NullFactory);
            Scenario("object negative capacity precedes factory", NegativeObjectCapacity);
            Scenario("object constructor propagates factory failure", FactoryFailure);
            Scenario("object return callback precedes enqueue", ReturnOrder);
            Scenario("object return failure prevents enqueue", ReturnFailure);
            Scenario("object null and duplicate values", NullAndDuplicateValues);
            Scenario("object disposal visits queued values only", QueuedDisposal);
            Scenario("object destructor failure preserves queue", DestructorFailure);
            Scenario("object destructor mutation invalidates enumeration", DestructorMutation);
            Scenario("object disposal without destructor clears", NoDestructor);
            Scenario("object value-type pooling", ValueTypePooling);
            Console.WriteLine("POOL_TOOLS_MANAGED_OK scenarios=" + scenarios + " checks=" + checks + " methods=9");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine("POOL_TOOLS_MANAGED_FAILED " + error);
            return 1;
        }
    }

    private static string FindRoot()
    {
        foreach (string start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            for (var current = new DirectoryInfo(start); current != null; current = current.Parent)
                if (File.Exists(Path.Combine(current.FullName, "evidence", "pool-tools-contract.json")))
                    return current.FullName;
        }
        throw new FileNotFoundException("Pass the GameAssembly source root to locate pool-tools-contract.json.");
    }

    private static void Scenario(string name, Action action)
    {
        try
        {
            action();
            scenarios++;
        }
        catch (Exception error)
        {
            throw new InvalidOperationException("Scenario: " + name, error);
        }
    }

    private static void Check(bool condition, string message)
    {
        checks++;
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static TException Throws<TException>(Action action)
        where TException : Exception
    {
        checks++;
        try
        {
            action();
        }
        catch (TException exception)
        {
            return exception;
        }
        throw new InvalidOperationException("Expected " + typeof(TException).Name);
    }

    private static void ListPrefill()
    {
        var pool = new ListPool<object>(2, 7);
        var a = pool.Withdraw();
        var b = pool.Withdraw();
        var fallback = pool.Withdraw();
        Check(!ReferenceEquals(a, b) && !ReferenceEquals(a, fallback), "Each allocation must be distinct.");
        Check(a.Capacity == 7 && b.Capacity == 7 && fallback.Capacity == 0, "Configured list capacity applies only to prefill.");
        pool.Return(a);
        pool.Return(b);
        Check(ReferenceEquals(pool.Withdraw(), a) && ReferenceEquals(pool.Withdraw(), b), "Returned lists must be FIFO.");
    }

    private static void ListReturns()
    {
        var pool = new ListPool<string>(0);
        var list = new List<string>(9) { "discard" };
        pool.Return(list);
        Check(list.Count == 0 && list.Capacity == 9, "Return clears while preserving capacity.");
        Check(ReferenceEquals(list, pool.Withdraw()), "Return must preserve identity.");
        pool.Return(list);
        pool.Return(list);
        Check(ReferenceEquals(list, pool.Withdraw()) && ReferenceEquals(list, pool.Withdraw()), "Duplicate returns remain accepted.");
    }

    private static void ListErrors()
    {
        Check(
            Throws<ArgumentOutOfRangeException>(() => new ListPool<int>(-1)).ParamName == "capacity",
            "Negative size reaches Queue capacity validation."
        );
        Throws<ArgumentOutOfRangeException>(() => new ListPool<int>(1, -1));
        var empty = new ListPool<int>(0, -1);
        Check(empty.Withdraw().Capacity == 0, "Unused negative prefill capacity must not be eagerly rejected.");
        Throws<NullReferenceException>(() => empty.Return(null));
        Check(empty.Withdraw() != null, "A null return must not enter the queue.");
    }

    private struct WithReference
    {
        public object Value;
    }

    private static void ListStructs()
    {
        var pool = new ListPool<WithReference>(1, 1);
        var list = pool.Withdraw();
        list.Add(new WithReference { Value = new object() });
        pool.Return(list);
        var backing = (WithReference[])
            typeof(List<WithReference>).GetField("_items", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(list);
        Check(backing[0].Value == null, "Clear must release references nested in value types.");
        Check(pool.Withdraw().Count == 0, "Value-type list must be empty on reuse.");
    }

    private sealed class Item
    {
        public readonly int Id;

        public Item(int id)
        {
            Id = id;
        }
    }

    private static void ObjectPrefill()
    {
        var events = new List<string>();
        int id = 0;
        var pool = new ObjectPool<Item>(
            2,
            () =>
            {
                events.Add("new" + (++id));
                return new Item(id);
            },
            x => events.Add("return" + x.Id)
        );
        Check(events.SequenceEqual(new[] { "new1", "new2" }), "Prefill calls only the factory, in order.");
        Item a = pool.Withdraw(),
            b = pool.Withdraw(),
            c = pool.Withdraw();
        Check(a.Id == 1 && b.Id == 2 && c.Id == 3 && id == 3, "Withdraw uses FIFO then factory.");
        pool.Return(a);
        Check(events.Last() == "return1" && ReferenceEquals(pool.Withdraw(), a) && id == 3, "Return invokes callback and reuses the item.");
    }

    private static void NullFactory()
    {
        var pool = new ObjectPool<int>(0, null);
        pool.Return(42);
        Check(pool.Withdraw() == 42, "A null factory does not prevent using returned values.");
        Throws<NullReferenceException>(() => pool.Withdraw());
        Throws<NullReferenceException>(() => new ObjectPool<int>(1, null));
    }

    private static void NegativeObjectCapacity()
    {
        int calls = 0;
        Check(
            Throws<ArgumentOutOfRangeException>(() => new ObjectPool<int>(-1, () => ++calls)).ParamName == "capacity",
            "Queue validates initial size."
        );
        Check(calls == 0, "Negative capacity must fail before factory invocation.");
    }

    private static void FactoryFailure()
    {
        int calls = 0;
        var failure = new ApplicationException("factory");
        Exception result = Throws<ApplicationException>(() => new ObjectPool<int>(3, () => ++calls == 2 ? throw failure : calls));
        Check(ReferenceEquals(result, failure) && calls == 2, "Prefill must stop at the original factory exception.");
    }

    private static void ReturnOrder()
    {
        Item observed = null;
        int calls = 0;
        ObjectPool<Item> pool = null;
        pool = new ObjectPool<Item>(0, () => new Item(++calls), x => observed = pool.Withdraw());
        var item = new Item(99);
        pool.Return(item);
        Check(observed.Id == 1 && !ReferenceEquals(observed, item), "Callback reentry must happen before the item is queued.");
        Check(ReferenceEquals(pool.Withdraw(), item), "The item must be queued after its callback completes.");
    }

    private static void ReturnFailure()
    {
        int calls = 0;
        var failure = new ApplicationException("return");
        var pool = new ObjectPool<Item>(0, () => new Item(++calls), x => throw failure);
        var item = new Item(99);
        Check(ReferenceEquals(Throws<ApplicationException>(() => pool.Return(item)), failure), "Return propagates the same exception.");
        Check(pool.Withdraw().Id == 1 && calls == 1, "Throwing return callback must prevent enqueue.");
    }

    private static void NullAndDuplicateValues()
    {
        string callbackValue = "unset";
        int calls = 0;
        var pool = new ObjectPool<string>(
            0,
            () =>
            {
                calls++;
                return "new";
            },
            x => callbackValue = x
        );
        pool.Return(null);
        Check(callbackValue == null && pool.Withdraw() == null && calls == 0, "Null values pass through callback and queue.");
        pool.Return("same");
        pool.Return("same");
        Check(pool.Withdraw() == "same" && pool.Withdraw() == "same" && calls == 0, "Duplicate values remain accepted.");
    }

    private static void QueuedDisposal()
    {
        int id = 0;
        var destroyed = new List<int>();
        var pool = new ObjectPool<Item>(3, () => new Item(++id), destructor: x => destroyed.Add(x.Id));
        Item outstanding = pool.Withdraw();
        pool.Dispose();
        Check(destroyed.SequenceEqual(new[] { 2, 3 }), "Dispose visits only queued items, in FIFO order.");
        pool.Dispose();
        Check(destroyed.Count == 2, "Second disposal of an empty queue has no callbacks.");
        pool.Return(outstanding);
        Check(ReferenceEquals(pool.Withdraw(), outstanding), "Pool remains usable after Dispose.");
        Check(pool.Withdraw().Id == 4, "Empty pool still invokes its constructor after Dispose.");
    }

    private static void DestructorFailure()
    {
        int id = 0;
        bool fail = true;
        var destroyed = new List<int>();
        var failure = new ApplicationException("destructor");
        var pool = new ObjectPool<Item>(
            3,
            () => new Item(++id),
            destructor: x =>
            {
                destroyed.Add(x.Id);
                if (fail && x.Id == 2)
                    throw failure;
            }
        );
        Check(ReferenceEquals(Throws<ApplicationException>(() => pool.Dispose()), failure), "Dispose propagates destructor failure.");
        Check(destroyed.SequenceEqual(new[] { 1, 2 }), "Destruction stops immediately at the failure.");
        Item a = pool.Withdraw(),
            b = pool.Withdraw(),
            c = pool.Withdraw();
        Check(a.Id == 1 && b.Id == 2 && c.Id == 3, "Destructor failure must leave the queue uncleared.");
        pool.Return(a);
        pool.Return(b);
        pool.Return(c);
        fail = false;
        destroyed.Clear();
        pool.Dispose();
        Check(destroyed.SequenceEqual(new[] { 1, 2, 3 }), "Retry can enumerate the same queued objects.");
    }

    private static void DestructorMutation()
    {
        int id = 0;
        ObjectPool<Item> pool = null;
        pool = new ObjectPool<Item>(2, () => new Item(++id), destructor: x => pool.Return(new Item(99)));
        Throws<InvalidOperationException>(() => pool.Dispose());
        Check(
            pool.Withdraw().Id == 1 && pool.Withdraw().Id == 2 && pool.Withdraw().Id == 99,
            "Reentrant modification invalidates enumeration and prevents final Clear."
        );
    }

    private static void NoDestructor()
    {
        int id = 0;
        var pool = new ObjectPool<int>(2, () => ++id);
        pool.Dispose();
        Check(pool.Withdraw() == 3, "Dispose clears even without a destructor.");
    }

    private static void ValueTypePooling()
    {
        int count = 0;
        var observed = new List<(int Id, string Name)>();
        var pool = new ObjectPool<(int Id, string Name)>(1, () => (++count, "value"), destructor: observed.Add);
        var value = pool.Withdraw();
        pool.Return(value);
        pool.Dispose();
        Check(
            observed.Count == 1 && observed[0].Id == 1 && observed[0].Name == "value",
            "Unconstrained value types retain their values through callbacks."
        );
    }

    private static void VerifyContracts(string path)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        JsonElement root = document.RootElement;
        Assembly assembly = typeof(ListPool<>).Assembly;
        Check(
            assembly.GetName().Name == "PoolTools" && assembly.GetName().Version == new Version("0.0.0.0"),
            "Original assembly name/version."
        );
        Check(assembly.GetTypes().Length == 4, "Four named types plus compiler-owned Module.");
        var tokenTypes = new Dictionary<string, Type>();
        foreach (JsonElement type in root.GetProperty("types").EnumerateArray())
        {
            string name = type.GetProperty("name").GetString();
            if (name == "<Module>")
                continue;
            string ns = type.GetProperty("namespace").GetString();
            Type actual = assembly.GetType(string.IsNullOrEmpty(ns) ? name : ns + "." + name, true);
            tokenTypes["0x" + type.GetProperty("token").GetInt32().ToString("X8")] = actual;
            Check((int)actual.Attributes == type.GetProperty("flags").GetInt32(), "Type flags: " + name);
            JsonElement generic = type.GetProperty("genericParameters");
            Check(actual.GetGenericArguments().Length == generic.GetArrayLength(), "Generic arity: " + name);
            int index = 0;
            foreach (JsonElement parameter in generic.EnumerateArray())
            {
                Type argument = actual.GetGenericArguments()[index++];
                Check(
                    argument.Name == parameter.GetProperty("name").GetString()
                        && (int)argument.GenericParameterAttributes == parameter.GetProperty("flags").GetInt32()
                        && argument.GetGenericParameterConstraints().Length == parameter.GetProperty("constraints").GetArrayLength(),
                    "Generic parameter constraints: " + name
                );
            }
            FieldInfo[] fields = actual.GetFields(
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly
            );
            Check(fields.Length == type.GetProperty("fields").GetArrayLength(), "Declared field count: " + name);
            foreach (JsonElement field in type.GetProperty("fields").EnumerateArray())
            {
                FieldInfo found = fields.Single(f => f.Name == field.GetProperty("name").GetString());
                Check(found.FieldType == Resolve(field.GetProperty("type"), actual), "Field type: " + found.Name);
                Check(
                    (int)found.Attributes == Convert.ToInt32(field.GetProperty("type").GetProperty("attrs").GetString(), 16),
                    "Field flags: " + found.Name
                );
            }
            MethodBase[] methods = actual
                .GetMethods(
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly
                )
                .Cast<MethodBase>()
                .Concat(
                    actual.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                )
                .ToArray();
            Check(methods.Length == type.GetProperty("methods").GetArrayLength(), "Declared method count: " + name);
            foreach (JsonElement method in type.GetProperty("methods").EnumerateArray())
            {
                MethodBase found = methods.Single(m => m.Name == method.GetProperty("name").GetString());
                Check((int)found.Attributes == method.GetProperty("flags").GetInt32(), "Method flags: " + name + "." + found.Name);
                ParameterInfo[] parameters = found.GetParameters();
                Check(parameters.Length == method.GetProperty("parameters").GetArrayLength(), "Parameter count: " + found.Name);
                index = 0;
                foreach (JsonElement parameter in method.GetProperty("parameters").EnumerateArray())
                {
                    ParameterInfo actualParameter = parameters[index++];
                    Check(
                        (actualParameter.Name ?? "") == parameter.GetProperty("name").GetString()
                            && actualParameter.ParameterType == Resolve(parameter.GetProperty("type"), actual),
                        "Parameter identity: " + found.Name
                    );
                    bool hasDefault = parameter.TryGetProperty("default", out JsonElement expectedDefault);
                    Check(actualParameter.HasDefaultValue == hasDefault, "Optional/default parameter: " + actualParameter.Name);
                    if (hasDefault)
                        Check(
                            Scalar(actualParameter.DefaultValue) == Scalar(expectedDefault.GetProperty("value")),
                            "Default value: " + actualParameter.Name
                        );
                }
                if (found is MethodInfo info)
                    Check(info.ReturnType == Resolve(method.GetProperty("return"), actual), "Return type: " + found.Name);
            }
        }
        Check(
            typeof(ObjectPool<>).GetInterfaces().SequenceEqual(new[] { typeof(IDisposable) })
                && typeof(ListPool<>).GetInterfaces().Length == 0,
            "Original interface contracts."
        );
        foreach (JsonElement owner in root.GetProperty("customAttributes").EnumerateArray())
        {
            string token = owner.GetProperty("ownerToken").GetString();
            IList<CustomAttributeData> attributes =
                token == "0x00000001" ? assembly.ManifestModule.GetCustomAttributesData()
                : token == "0x20000001" ? assembly.GetCustomAttributesData()
                : tokenTypes[token].GetCustomAttributesData();
            Check(attributes.Count == owner.GetProperty("attributes").GetArrayLength(), "Custom attribute count: " + token);
            foreach (JsonElement expected in owner.GetProperty("attributes").EnumerateArray())
            {
                string fullName =
                    expected.GetProperty("attributeNamespace").GetString() + "." + expected.GetProperty("attributeName").GetString();
                CustomAttributeData attribute = attributes.Single(a => a.AttributeType.FullName == fullName);
                Check(
                    attribute.ConstructorArguments.Count == expected.GetProperty("constructorArguments").GetArrayLength(),
                    "Attribute constructor arguments: " + fullName
                );
                int argumentIndex = 0;
                foreach (JsonElement argument in expected.GetProperty("constructorArguments").EnumerateArray())
                    Check(
                        Scalar(attribute.ConstructorArguments[argumentIndex++].Value) == Scalar(argument.GetProperty("value")),
                        "Attribute constructor value: " + fullName
                    );
                JsonElement properties = expected.GetProperty("properties");
                Check(
                    attribute.NamedArguments.Count == properties.GetArrayLength() + expected.GetProperty("fields").GetArrayLength(),
                    "Attribute named count: " + fullName
                );
                foreach (JsonElement property in properties.EnumerateArray())
                    Check(
                        Scalar(
                            attribute
                                .NamedArguments.Single(a => a.MemberName == property.GetProperty("memberName").GetString())
                                .TypedValue.Value
                        ) == Scalar(property.GetProperty("value")),
                        "Attribute named value: " + fullName
                    );
            }
        }
    }

    private static Type Resolve(JsonElement description, Type owner)
    {
        switch (description.GetProperty("kind").GetString())
        {
            case "VOID":
                return typeof(void);
            case "I4":
                return typeof(int);
            case "VAR":
                return owner.GetGenericArguments()[description.GetProperty("genericParameter").GetProperty("ordinal").GetInt32()];
            case "GENERICINST":
                JsonElement definition = description.GetProperty("definition");
                Type type = Type.GetType(
                    definition.GetProperty("namespace").GetString() + "." + definition.GetProperty("name").GetString(),
                    true
                );
                return type.MakeGenericType(description.GetProperty("arguments").EnumerateArray().Select(a => Resolve(a, owner)).ToArray());
            default:
                throw new NotSupportedException("Contract field type: " + description);
        }
    }

    private static string Scalar(object value) =>
        value == null ? "null"
        : value is bool boolean ? (boolean ? "1" : "0")
        : Convert.ToInt64(value).ToString();

    private static string Scalar(JsonElement value) => value.ValueKind == JsonValueKind.Null ? "null" : value.GetInt64().ToString();
}
