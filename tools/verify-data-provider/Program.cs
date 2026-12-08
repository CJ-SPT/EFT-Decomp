using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text.Json;
using BitPacking;
using EFT.DataProviding;
using Mono.Cecil;
using Mono.Cecil.Cil;
using OpCodes = Mono.Cecil.Cil.OpCodes;

public static class Program
{
    private static int checks;
    public static readonly List<string> Logs = new List<string>();
    private static readonly FieldInfo InstanceField = typeof(DataProvider).GetField(
        "_instance",
        BindingFlags.Static | BindingFlags.NonPublic
    );
    private static readonly MethodInfo Fill = typeof(DataProvider).GetMethod(
        "FillTypeIdDict",
        BindingFlags.Instance | BindingFlags.NonPublic
    );
    private static readonly JsonSerializerOptions Json = new JsonSerializerOptions { WriteIndented = true };

    public static void RecordLog(object message) => Logs.Add(message?.ToString());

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

    private static T Field<T>(DataProvider provider, string name) =>
        (T)typeof(DataProvider).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(provider);

    private static DataProvider Reset()
    {
        InstanceField.SetValue(null, null);
        var value = DataProvider.Instance;
        Check(ReferenceEquals(value, DataProvider.Instance), "Lazy singleton is retained.");
        return value;
    }

    private static IBitWriterStream Writer(out StreamProbe probe)
    {
        var value = DispatchProxy.Create<IBitWriterStream, StreamProbe>();
        probe = (StreamProbe)(object)value;
        return value;
    }

    private static IBitReaderStream Reader(out StreamProbe probe, params object[] values)
    {
        var value = DispatchProxy.Create<IBitReaderStream, StreamProbe>();
        probe = (StreamProbe)(object)value;
        foreach (var item in values)
            probe.Input.Enqueue(item);
        return value;
    }

    public static void Main()
    {
        string root = FindRoot();
        PrepareTestMetadata(root);
        PrepareLoggingSubstitute(root);
        VerifyCreationAndLookup();
        VerifyDiscoveryAndIds();
        VerifySerialization();
        VerifySerializationFailuresAndReplacement();
        VerifyDeserialization();
        VerifyUnknownIds();
        VerifyLifetimesAndDispose();
        VerifyConstructorAndNullFailures();
        VerifyValueContainerEdge();
        VerifyCompilerConstructors();
        VerifyDuplicateNamesLast();
        int behavioralChecks = checks;
        var comparison = VerifyContracts(root);
        var source = Path.Combine(root, "src/NewAssembly");
        var report = new
        {
            schemaVersion = 1,
            assembly = "NewAssembly",
            status = "passed",
            behavioralChecks,
            contractChecks = checks - behavioralChecks,
            totalChecks = checks,
            comparison,
            nativeEvidence = Identity(Path.Combine(root, "evidence/data-provider-native.json")),
            sourceFiles = Directory
                .EnumerateFiles(source, "*.cs", SearchOption.AllDirectories)
                .OrderBy(p => p)
                .Append(Path.Combine(source, "NewAssembly.csproj"))
                .Select(Identity)
                .ToArray(),
            verifierInputs = new[]
            {
                Identity(Path.Combine(root, "tools/verify-data-provider/Program.cs")),
                Identity(Path.Combine(root, "tools/verify-data-provider/VerifyDataProvider.csproj")),
                Identity(typeof(Program).Assembly.Location),
                Identity(typeof(AssemblyDefinition).Assembly.Location),
            },
            externalCompileInputs = new[] { "BitPacking", "UnityEngine.CoreModule", "Newtonsoft.Json", "Il2CppDummyDll" }
                .Select(n => Identity(Path.GetFullPath(Path.Combine(root, "../../IL2CPP Dump/DummyDll", n + ".dll"))))
                .ToArray(),
            testOnlyApiSubsets = new[]
            {
                Identity(Path.Combine(AppContext.BaseDirectory, "BitPacking.dll")),
                Identity(Path.Combine(AppContext.BaseDirectory, "UnityEngine.CoreModule.dll")),
            },
            limitations = new[]
            {
                "Original game/Unity native code is never executed. All managed behavior runs rebuilt NewAssembly.",
                "Managed execution uses explicit test-only API subsets: BitPacking retains only the six stream signatures exercised here, implemented by DispatchProxy recordings; Unity retains Debug.LogError and CanBeNullAttribute metadata, with logging replaced by a callback. These out fixtures avoid malformed/unloadable DummyDll records and are not recovered external implementations. Production compilation and declaration comparison use full original DLL inputs.",
                "Type.Name.GetHashCode is deliberately delegated to the host BCL, as in the original call. Numeric IDs/assembly discovery ordering/protocol interoperability across runtimes are not certified.",
                "Original unnamed RefSafetyRulesAttribute constructor parameter uses C# spelling P_0; build/debug assembly attributes are excluded from contract comparison.",
            },
        };
        File.WriteAllText(Path.Combine(root, "evidence/data-provider-validation.json"), JsonSerializer.Serialize(report, Json) + "\n");
        Console.WriteLine(
            "DATA_PROVIDER_OK businessMethods=14 compilerConstructors=2 behavioralChecks="
                + behavioralChecks
                + " contractChecks="
                + (checks - behavioralChecks)
        );
    }

    private static void VerifyCreationAndLookup()
    {
        var provider = Reset();
        var live = provider.AllInitedData;
        Check(live.Count == 0 && !provider.HasDataToTransfer, "Initial stores empty.");
        Check(
            DataProvider.GetData<BasicData>() == null && !DataProvider.TryGetData<BasicData>(out var missing) && missing == null,
            "Missing generic lookups return null/false."
        );
        Check(!DataProvider.TryGetData(typeof(BasicData), out var explicitMissing) && explicitMissing == null, "Missing explicit lookup.");
        Check(DataProvider.CreateData<BasicData>(EDataLifeTime.ApplicationLifecycle), "Create non-sync data.");
        var basic = DataProvider.GetData<BasicData>();
        Check(basic != null && ReferenceEquals(basic, DataProvider.GetData<BasicData>()), "Lookup preserves identity.");
        Check(DataProvider.TryGetData<BasicData>(out var found) && ReferenceEquals(found, basic), "Generic TryGet.");
        Check(
            DataProvider.TryGetData(typeof(BasicData), out var explicitFound) && ReferenceEquals(explicitFound, basic),
            "Explicit TryGet."
        );
        Check(live.Count == 1 && ReferenceEquals(live, provider.AllInitedData), "Values collection remains live.");
        Check(!DataProvider.CreateData<BasicData>(EDataLifeTime.Raid), "Duplicate type is rejected without lifetime migration.");
        Check(
            Field<Dictionary<Type, EDataLifeTime>>(provider, "_typeToLifeTime")[typeof(BasicData)] == EDataLifeTime.ApplicationLifecycle,
            "Duplicate preserves lifetime."
        );
        Throws<ArgumentNullException>(() => DataProvider.TryGetData(null, out _), "Null explicit key retains Dictionary guard.");
        Check(!provider.HasDataToTransfer, "Non-sync data does not trigger transfer.");
    }

    private static void VerifyDiscoveryAndIds()
    {
        var provider = Reset();
        var ids = Field<Dictionary<int, Type>>(provider, "_idToType");
        var reverse = Field<Dictionary<Type, int>>(provider, "_typeToId");
        Check(
            ids.ContainsKey(typeof(SyncA).Name.GetHashCode()) && reverse[typeof(SyncA)] == typeof(SyncA).Name.GetHashCode(),
            "IDs use short Name.GetHashCode."
        );
        Check(
            !reverse.ContainsKey(typeof(BasicData)) && !reverse.ContainsKey(typeof(SyncBase)) && !reverse.ContainsKey(typeof(ValueSync)),
            "Only nonabstract sync classes are discovered."
        );
        Check(reverse.ContainsKey(typeof(OpenSync<>)), "Open generic classes are not filtered from discovery.");
        var getTypes = typeof(DataProvider).GetMethod("GetDataContainersTypes", BindingFlags.Instance | BindingFlags.NonPublic);
        var all = (List<Type>)getTypes.MakeGenericMethod(typeof(IDataContainer)).Invoke(provider, null);
        Check(
            all.Contains(typeof(BasicData)) && all.Contains(typeof(SyncA)) && !all.Contains(typeof(ValueSync)),
            "Generic interface scan returns classes implementing T."
        );
        reverse[typeof(BasicData)] = 44;
        ids[44] = typeof(BasicData);
        Fill.Invoke(provider, null);
        Check(!reverse.ContainsKey(typeof(BasicData)) && !ids.ContainsKey(44), "Refill clears both maps before scanning.");
        Check(ReferenceEquals(reverse, Field<Dictionary<Type, int>>(provider, "_typeToId")), "Refill reuses dictionaries.");
    }

    private static void VerifySerialization()
    {
        var provider = Reset();
        DataProvider.CreateData<SyncA>(EDataLifeTime.ApplicationLifecycle);
        DataProvider.CreateData<SyncB>(EDataLifeTime.Raid);
        DataProvider.CreateData<BasicData>(EDataLifeTime.Raid);
        var a = DataProvider.GetData<SyncA>();
        var b = DataProvider.GetData<SyncB>();
        a.IsUpdated = false;
        b.IsUpdated = true;
        Check(provider.HasDataToTransfer, "Any updated container across lifetime groups triggers transfer.");
        var writer = Writer(out var probe);
        provider.Serialize(ref writer);
        Check(
            probe.Trace.SequenceEqual(
                new[]
                {
                    "Write<Int32>:1",
                    "Write<Boolean>:True",
                    "Write<Int32>:" + typeof(SyncB).Name.GetHashCode(),
                    "Write<EDataLifeTime>:Raid",
                    "payload:SyncB:False",
                    "Write<Boolean>:False",
                }
            ),
            "Delta framing, lifetime and payload order."
        );
        Check(a.Serializes == 0 && b.Serializes == 1 && !b.IsUpdated, "Only updated sync container is written and reset.");
        Check(!provider.HasDataToTransfer, "Updated flag cleared after payload.");
        probe.Trace.Clear();
        int gets = a.Gets;
        provider.Serialize(ref writer, true);
        Check(a.Serializes == 1 && b.Serializes == 2 && a.Gets > gets, "Full update still evaluates IsUpdated getter, includes both.");
        Check(probe.Trace.First() == "Write<Int32>:2" && probe.Trace.Last() == "Write<Boolean>:False", "Packet increments and terminator.");
        Check(probe.Trace.Count(s => s == "Write<Boolean>:True") == 2, "One true marker per payload.");
        Reset();
        provider = DataProvider.Instance;
        writer = Writer(out probe);
        provider.Serialize(ref writer);
        Check(probe.Trace.SequenceEqual(new[] { "Write<Int32>:1", "Write<Boolean>:False" }), "Empty packet still has id and false marker.");
        typeof(DataProvider).GetField("_packetId", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(provider, int.MaxValue);
        probe.Trace.Clear();
        provider.Serialize(ref writer);
        Check(probe.Trace[0] == "Write<Int32>:" + int.MinValue, "Packet id wraps without overflow guard.");
    }

    private static void VerifySerializationFailuresAndReplacement()
    {
        var provider = Reset();
        DataProvider.CreateData<SyncA>(EDataLifeTime.Raid);
        var a = DataProvider.GetData<SyncA>();
        a.IsUpdated = true;
        a.ThrowSerialize = true;
        var writer = Writer(out var probe);
        Throws<ApplicationException>(() => provider.Serialize(ref writer), "Payload exception propagates.");
        Check(a.IsUpdated && probe.Trace.Last() != "Write<Boolean>:False", "Failed payload does not reset or write terminator.");
        a.ThrowSerialize = false;
        a.ThrowGet = true;
        Throws<ApplicationException>(() => provider.Serialize(ref writer, true), "Full update cannot skip a throwing IsUpdated getter.");
        a.ThrowGet = false;
        var replacement = Writer(out var replacementProbe);
        a.WriterReplacement = replacement;
        writer = Writer(out probe);
        provider.Serialize(ref writer);
        Check(
            ReferenceEquals(writer, replacement) && replacementProbe.Trace.SequenceEqual(new[] { "Write<Boolean>:False" }),
            "Container can replace caller's writer by ref; final marker uses replacement."
        );
        IBitWriterStream nullWriter = null;
        int packet = Field<int>(provider, "_packetId");
        Throws<NullReferenceException>(() => provider.Serialize(ref nullWriter), "Null writer is not eagerly checked.");
        Check(Field<int>(provider, "_packetId") == unchecked(packet + 1), "Packet increments before null writer call.");
    }

    private static void VerifyDeserialization()
    {
        var provider = Reset();
        int id = typeof(SyncA).Name.GetHashCode();
        var reader = Reader(out var probe, 42, true, id, EDataLifeTime.Raid, false);
        provider.Deserialize(reader, 77);
        var a = DataProvider.GetData<SyncA>();
        Check(a != null && a.Deserializes == 1 && a.Source == 77, "Decode creates then dispatches with source id.");
        Check(Field<int>(provider, "_packetId") == 42 && probe.Input.Count == 0, "Read packet id stored and framing consumed.");
        reader = Reader(out probe, 43, true, id, EDataLifeTime.ApplicationLifecycle, false);
        provider.Deserialize(reader, -7);
        Check(ReferenceEquals(a, DataProvider.GetData<SyncA>()) && a.Deserializes == 2 && a.Source == -7, "Existing instance reused.");
        Check(
            Field<Dictionary<Type, EDataLifeTime>>(provider, "_typeToLifeTime")[typeof(SyncA)] == EDataLifeTime.Raid,
            "Incoming lifetime does not migrate existing data."
        );
        var replacement = Reader(out var other, false);
        a.ReaderReplacement = replacement;
        reader = Reader(out probe, 44, true, id, EDataLifeTime.Raid);
        provider.Deserialize(reader, 2);
        Check(other.Input.Count == 0 && probe.Input.Count == 0, "Ref reader replacement governs subsequent marker read.");
        a.ReaderReplacement = null;
        a.ThrowDeserialize = true;
        reader = Reader(out probe, 45, true, id, EDataLifeTime.Raid, false);
        Throws<ApplicationException>(() => provider.Deserialize(reader, 0), "Decode callback exception propagates.");
        Check(
            probe.Input.Count == 1 && Field<int>(provider, "_packetId") == 45,
            "Failed decode leaves remaining framing and new packet id."
        );
    }

    private static void VerifyUnknownIds()
    {
        var provider = Reset();
        int id = typeof(SyncB).Name.GetHashCode();
        Field<Dictionary<int, Type>>(provider, "_idToType").Clear();
        Logs.Clear();
        var reader = Reader(out var probe, 9, true, id, EDataLifeTime.Raid, false);
        provider.Deserialize(reader, 1);
        Check(
            Logs.SequenceEqual(new[] { "Failed to get type of event " + id }) && DataProvider.GetData<SyncB>() != null,
            "Unknown id logs/refills then retries."
        );
        int missing = 0;
        var ids = Field<Dictionary<int, Type>>(provider, "_idToType");
        while (ids.ContainsKey(missing))
            missing++;
        Logs.Clear();
        reader = Reader(out probe, 10, true, missing, EDataLifeTime.Raid, false);
        provider.Deserialize(reader, 1);
        Check(Logs.Count == 1 && probe.Input.Count == 2, "Still unknown aborts before reading lifetime or remaining framing.");
    }

    private static void VerifyLifetimesAndDispose()
    {
        var provider = Reset();
        DataProvider.CreateData<SyncA>(EDataLifeTime.ApplicationLifecycle);
        DataProvider.CreateData<SyncB>(EDataLifeTime.Raid);
        DataProvider.CreateData<BasicData>(EDataLifeTime.Raid);
        var a = DataProvider.GetData<SyncA>();
        var b = DataProvider.GetData<SyncB>();
        var basic = DataProvider.GetData<BasicData>();
        var types = Field<Dictionary<Type, EDataLifeTime>>(provider, "_typeToLifeTime");
        var raidList = Field<Dictionary<EDataLifeTime, List<IDataContainer>>>(provider, "_dataByLifeTime")[EDataLifeTime.Raid];
        var raidSync = Field<Dictionary<EDataLifeTime, List<ISyncDataContainer>>>(provider, "_syncDataContainers")[EDataLifeTime.Raid];
        provider.Dispose();
        Check(a.Disposes == 1 && b.Disposes == 1 && basic.Disposes == 1, "Dispose visits application and raid IDisposable values.");
        Check(
            ReferenceEquals(a, DataProvider.GetData<SyncA>())
                && DataProvider.GetData<SyncB>() == null
                && DataProvider.GetData<BasicData>() == null,
            "Only Raid values removed."
        );
        Check(
            raidList.Count == 0
                && raidSync.Count == 0
                && !Field<Dictionary<EDataLifeTime, List<IDataContainer>>>(provider, "_dataByLifeTime").ContainsKey(EDataLifeTime.Raid),
            "Removed lists cleared before removing groups."
        );
        Check(
            types.ContainsKey(typeof(SyncB)) && ReferenceEquals(provider, DataProvider.Instance),
            "Lifetime records and singleton retained."
        );
        provider.Dispose();
        Check(a.Disposes == 2 && b.Disposes == 1, "Retained application data is disposed again.");
        Check(DataProvider.CreateData<SyncB>((EDataLifeTime)42), "Unrecognized lifetime values accepted.");
        var odd = DataProvider.GetData<SyncB>();
        provider.Dispose();
        Check(ReferenceEquals(odd, DataProvider.GetData<SyncB>()) && odd.Disposes == 1, "Unknown lifetimes retained, still disposed.");
        provider = Reset();
        DataProvider.CreateData<SyncA>(EDataLifeTime.Raid);
        a = DataProvider.GetData<SyncA>();
        a.ThrowDispose = true;
        Throws<ApplicationException>(() => provider.Dispose(), "Dispose failure propagates before raid removal.");
        Check(ReferenceEquals(a, DataProvider.GetData<SyncA>()), "Failed disposal leaves stores untouched.");
    }

    private static void VerifyConstructorAndNullFailures()
    {
        var provider = Reset();
        Throws<InvalidCastException>(
            () => DataProvider.CreateData<NotAContainer>(EDataLifeTime.Raid),
            "Noncontainer is checked cast, not ignored."
        );
        Check(provider.AllInitedData.Count == 0, "Bad cast causes no insertion.");
        Throws<MissingMethodException>(
            () => DataProvider.CreateData<PrivateConstructorSync>(EDataLifeTime.Raid),
            "Only public constructors accepted."
        );
        Throws<TargetInvocationException>(
            () => DataProvider.CreateData<ThrowingConstructorSync>(EDataLifeTime.Raid),
            "Activation retains constructor exception wrapping."
        );
        Throws<NullReferenceException>(() => provider.Deserialize(null, 0), "Null reader call is not converted to a successful packet.");
        Check(DataProvider.CreateData<int?>(EDataLifeTime.Raid), "Unconstrained CreateData permits nullable activation yielding null.");
        Check(
            provider.AllInitedData.Count == 1 && !DataProvider.TryGetData(typeof(int?), out _),
            "Null stored value exists but TryGet is false."
        );
        Throws<NullReferenceException>(() => provider.Dispose(), "Raid removal of null follows original element.GetType failure.");
    }

    private static void VerifyDuplicateNamesLast()
    {
        var provider = Reset();
        var assembly = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("DataProviderCollisionFixture"), AssemblyBuilderAccess.Run);
        var module = assembly.DefineDynamicModule("main");
        foreach (string ns in new[] { "One", "Two" })
        {
            var type = module.DefineType(
                ns + ".DuplicateSync",
                System.Reflection.TypeAttributes.Public | System.Reflection.TypeAttributes.Class,
                typeof(SyncBase)
            );
            type.DefineDefaultConstructor(System.Reflection.MethodAttributes.Public);
            type.CreateType();
        }
        try
        {
            Fill.Invoke(provider, null);
            throw new InvalidOperationException("Duplicate short type name must fail.");
        }
        catch (TargetInvocationException e) when (e.InnerException is ArgumentException)
        {
            checks++;
        }
        Check(
            Field<Dictionary<int, Type>>(provider, "_idToType").ContainsKey("DuplicateSync".GetHashCode()),
            "Collision failure preserves earlier partial map writes."
        );
    }

    private static void VerifyValueContainerEdge()
    {
        var provider = Reset();
        Check(DataProvider.CreateData<ValueSync>(EDataLifeTime.Raid), "GetData's interface constraint permits a struct container.");
        Check(DataProvider.TryGetData(typeof(ValueSync), out var boxed) && boxed is ValueSync, "Value container stored boxed.");
        ((ISyncDataContainer)boxed).IsUpdated = true;
        Check(
            DataProvider.GetData<ValueSync>().IsUpdated && provider.HasDataToTransfer,
            "Generic retrieval unboxes a copy; transfer query sees stored box."
        );
        Check(DataProvider.GetData<IDataContainer>() == null, "GetData keys by requested type, without assignability search.");
        var writer = Writer(out var probe);
        Throws<KeyNotFoundException>(
            () => provider.Serialize(ref writer),
            "Struct sync types are not assigned IDs by the class-only scan."
        );
        Check(
            probe.Trace.SequenceEqual(new[] { "Write<Int32>:1", "Write<Boolean>:True" }) && ((ISyncDataContainer)boxed).IsUpdated,
            "Missing ID leaves true marker without payload/reset/terminator."
        );
        provider.Dispose();
        Check(!DataProvider.TryGetData(typeof(ValueSync), out _), "Raid struct removal uses boxed runtime type.");
    }

    private static void VerifyCompilerConstructors()
    {
        var assembly = typeof(DataProvider).Assembly;
        Check(
            Activator.CreateInstance(assembly.GetType("Microsoft.CodeAnalysis.EmbeddedAttribute", true)) != null,
            "EmbeddedAttribute empty constructor."
        );
        var type = assembly.GetType("System.Runtime.CompilerServices.RefSafetyRulesAttribute", true);
        foreach (int version in new[] { int.MinValue, 0, 11, int.MaxValue })
            Check(
                (int)type.GetField("Version").GetValue(Activator.CreateInstance(type, version)) == version,
                "Compiler attribute Version direct store."
            );
    }

    private static string FindRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null && !File.Exists(Path.Combine(directory.FullName, "config/source-scope.json")))
            directory = directory.Parent;
        return directory?.FullName ?? throw new InvalidOperationException("Cannot locate workspace root.");
    }

    private static object Identity(string path) =>
        new
        {
            path = Path.GetFullPath(path),
            sha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant(),
            sizeBytes = new FileInfo(path).Length,
        };

    private static void PrepareLoggingSubstitute(string root)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "UnityEngine.CoreModule.dll");
        Check(
            Path.GetFullPath(path).StartsWith(Path.Combine(root, "out") + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase),
            "Only an out dependency copy may be patched."
        );
        using var assembly = AssemblyDefinition.ReadAssembly(
            Path.GetFullPath(Path.Combine(root, "../../IL2CPP Dump/DummyDll/UnityEngine.CoreModule.dll")),
            new ReaderParameters { InMemory = true }
        );
        var retained = new HashSet<string> { "UnityEngine.Debug", "JetBrains.Annotations.CanBeNullAttribute" };
        var debug = assembly.MainModule.Types.Single(t => t.FullName == "UnityEngine.Debug");
        var method = debug.Methods.Single(m => m.Name == "LogError" && m.Parameters.Count == 1);
        foreach (var type in assembly.MainModule.Types.ToArray())
            if (type.Name != "<Module>" && !retained.Contains(type.FullName))
                assembly.MainModule.Types.Remove(type);
        foreach (var other in debug.Methods.ToArray())
            if (other != method)
                debug.Methods.Remove(other);
        debug.Fields.Clear();
        debug.Properties.Clear();
        debug.Events.Clear();
        debug.NestedTypes.Clear();
        foreach (var type in assembly.MainModule.Types)
        {
            type.CustomAttributes.Clear();
            foreach (var member in type.Methods)
                member.CustomAttributes.Clear();
        }
        method.Body = new Mono.Cecil.Cil.MethodBody(method);
        var il = method.Body.GetILProcessor();
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Call, assembly.MainModule.ImportReference(typeof(Program).GetMethod(nameof(RecordLog))));
        il.Emit(OpCodes.Ret);
        assembly.Write(path);
    }

    private static void PrepareTestMetadata(string root)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "BitPacking.dll");
        Check(
            Path.GetFullPath(path).StartsWith(Path.Combine(root, "out") + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase),
            "Only an out metadata copy may be repaired."
        );
        using var assembly = AssemblyDefinition.ReadAssembly(
            Path.GetFullPath(Path.Combine(root, "../../IL2CPP Dump/DummyDll/BitPacking.dll")),
            new ReaderParameters { InMemory = true }
        );
        foreach (var type in assembly.MainModule.Types.ToArray())
            if (type.Name != "<Module>" && type.Name != "IBitWriterStream" && type.Name != "IBitReaderStream")
                assembly.MainModule.Types.Remove(type);
        foreach (var type in assembly.MainModule.Types.Where(t => t.Name != "<Module>"))
        {
            type.Interfaces.Clear();
            type.Properties.Clear();
            type.Events.Clear();
            type.Fields.Clear();
            type.CustomAttributes.Clear();
            foreach (var method in type.Methods.ToArray())
            {
                bool retain =
                    type.Name == "IBitReaderStream"
                        ? new[] { "ReadInt32", "ReadBool", "ReadEnum" }.Contains(method.Name)
                        : method.Name == "Write"
                            && method.Parameters.Count == 1
                            && (
                                method.HasGenericParameters
                                || new[] { "System.Int32", "System.Boolean" }.Contains(method.Parameters[0].ParameterType.FullName)
                            );
                if (!retain)
                    type.Methods.Remove(method);
                else
                    method.CustomAttributes.Clear();
            }
            Check(type.Methods.Count == 3, "Test stream API subset must contain exactly three original signatures.");
        }
        assembly.Write(path);
    }

    private static object VerifyContracts(string root)
    {
        string original = Path.GetFullPath(Path.Combine(root, "../../IL2CPP Dump/DummyDll/NewAssembly.dll"));
        using var a = AssemblyDefinition.ReadAssembly(original);
        using var b = AssemblyDefinition.ReadAssembly(typeof(DataProvider).Assembly.Location);
        var expected = Contract(a);
        var actual = Contract(b);
        Check(expected.Count == actual.Count, "Original assembly declaration count.");
        foreach (var row in expected)
            Check(
                actual.TryGetValue(row.Key, out var value) && value == row.Value,
                "Contract mismatch " + row.Key + "\noriginal=" + row.Value + "\nrebuilt=" + value
            );
        using var native = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "evidence/data-provider-native.json")));
        var nativeModule = native
            .RootElement.GetProperty("assembly")
            .GetProperty("customAttributes")
            .EnumerateArray()
            .Single(r => r.GetProperty("ownerToken").GetString() == "0x00000001")
            .GetProperty("attributes");
        Check(
            nativeModule.GetArrayLength() == 1
                && nativeModule[0].GetProperty("attributeName").GetString() == "RefSafetyRulesAttribute"
                && nativeModule[0].GetProperty("constructorArguments")[0].GetProperty("value").GetInt32() == 11,
            "Original native module RefSafetyRules(11)."
        );
        var moduleAttrs = b.MainModule.CustomAttributes;
        Check(
            moduleAttrs.Count == 1
                && moduleAttrs[0].AttributeType.FullName == "System.Runtime.CompilerServices.RefSafetyRulesAttribute"
                && (int)moduleAttrs[0].ConstructorArguments.Single().Value == 11,
            "Rebuilt module preserves exact RefSafetyRules version without extra module attributes."
        );
        Check(
            !b
                .MainModule.Types.SelectMany(t => t.Methods)
                .Where(m => m.HasBody)
                .SelectMany(m => m.Body.Instructions)
                .Any(i => i.OpCode == OpCodes.Ldstr && i.Operand is string text && text.Contains("UNRECOVERED")),
            "All concrete NewAssembly methods have reviewed bodies."
        );
        return new
        {
            original = Identity(original),
            rebuilt = Identity(typeof(DataProvider).Assembly.Location),
            records = expected.Count,
            types = a.MainModule.Types.Count,
            methods = a.MainModule.Types.Sum(t => t.Methods.Count),
            fields = a.MainModule.Types.Sum(t => t.Fields.Count),
            comparison = "Names, type/member flags, bases/interfaces, field types/layout/constants, method signatures and generic constraints, parameter names/flags/defaults, property/event accessors and original attribute blobs (except navigation/build attributes). Framework assembly scopes normalize across compiler targets.",
        };
    }

    private static string TypeName(TypeReference type) => type?.FullName ?? "";

    private static string Attr(Mono.Cecil.ICustomAttributeProvider provider) =>
        string.Join(
            "|",
            provider
                .CustomAttributes.Where(a =>
                    a.AttributeType.Namespace != "Il2CppDummyDll"
                    && !new[]
                    {
                        "System.Diagnostics.DebuggableAttribute",
                        "System.Runtime.CompilerServices.CompilationRelaxationsAttribute",
                        "System.Runtime.CompilerServices.RuntimeCompatibilityAttribute",
                    }.Contains(a.AttributeType.FullName)
                )
                .Select(a => a.Constructor.FullName + ":" + Convert.ToHexString(a.GetBlob()))
                .OrderBy(s => s)
        );

    private static string Generic(IEnumerable<GenericParameter> parameters) =>
        string.Join(
            "|",
            parameters.Select(p =>
                p.Name
                + ":"
                + (int)p.Attributes
                + ":"
                + string.Join(",", p.Constraints.Select(c => TypeName(c.ConstraintType)).OrderBy(s => s))
            )
        );

    private static string Signature(MethodReference m) =>
        m == null
            ? ""
            : m.Name
                + "`"
                + m.GenericParameters.Count
                + "("
                + string.Join(",", m.Parameters.Select(p => TypeName(p.ParameterType)))
                + ")->"
                + TypeName(m.ReturnType);

    private static SortedDictionary<string, string> Contract(AssemblyDefinition a)
    {
        var rows = new SortedDictionary<string, string>();
        rows["assembly"] = a.Name.Name + ":" + a.Name.Version + ":" + Attr(a);
        foreach (var t in a.MainModule.Types)
        {
            rows["type:" + t.FullName] =
                (int)t.Attributes
                + ":"
                + TypeName(t.BaseType)
                + ":"
                + t.PackingSize
                + ":"
                + t.ClassSize
                + ":"
                + string.Join(",", t.Interfaces.Select(i => TypeName(i.InterfaceType)).OrderBy(s => s))
                + ":"
                + Generic(t.GenericParameters)
                + ":"
                + Attr(t);
            foreach (var f in t.Fields)
                rows["field:" + t.FullName + ":" + f.Name] =
                    TypeName(f.FieldType)
                    + ":"
                    + (int)f.Attributes
                    + ":"
                    + f.Offset
                    + ":"
                    + f.HasConstant
                    + ":"
                    + f.Constant
                    + ":"
                    + Attr(f);
            foreach (var m in t.Methods)
                rows["method:" + t.FullName + ":" + Signature(m)] =
                    (int)m.Attributes
                    + ":"
                    + (int)m.ImplAttributes
                    + ":"
                    + Generic(m.GenericParameters)
                    + ":"
                    + string.Join(
                        "|",
                        m.Parameters.Select(p =>
                            (p.Name.Length == 0 ? "P_" + p.Index : p.Name)
                            + ":"
                            + (int)p.Attributes
                            + ":"
                            + p.HasConstant
                            + ":"
                            + p.Constant
                            + ":"
                            + Attr(p)
                        )
                    )
                    + ":"
                    + Attr(m)
                    + ":"
                    + Attr(m.MethodReturnType);
            foreach (var p in t.Properties)
                rows["property:" + t.FullName + ":" + p.Name] =
                    TypeName(p.PropertyType)
                    + ":"
                    + (int)p.Attributes
                    + ":"
                    + Signature(p.GetMethod)
                    + ":"
                    + Signature(p.SetMethod)
                    + ":"
                    + Attr(p);
            foreach (var e in t.Events)
                rows["event:" + t.FullName + ":" + e.Name] =
                    TypeName(e.EventType) + ":" + Signature(e.AddMethod) + ":" + Signature(e.RemoveMethod) + ":" + Attr(e);
        }
        return rows;
    }
}

public class StreamProbe : DispatchProxy
{
    public readonly List<string> Trace = new List<string>();
    public readonly Queue<object> Input = new Queue<object>();

    protected override object Invoke(MethodInfo method, object[] args)
    {
        if (method.Name == "Write")
        {
            string type = method.IsGenericMethod ? method.GetGenericArguments()[0].Name : method.GetParameters()[0].ParameterType.Name;
            Trace.Add("Write<" + type + ">:" + args[0]);
            return null;
        }
        if (method.Name is "ReadInt32" or "ReadBool" or "ReadEnum")
        {
            Trace.Add(method.Name);
            return Input.Dequeue();
        }
        throw new NotSupportedException("Unexpected stream call " + method);
    }
}

public class BasicData : IDataContainer, IDisposable
{
    public int Disposes;

    public void Dispose()
    {
        Disposes++;
    }

    public override string ToString() => nameof(BasicData);
}

public abstract class SyncBase : ISyncDataContainer, IDisposable
{
    private bool updated;
    public int Gets,
        Serializes,
        Deserializes,
        Source,
        Disposes;
    public bool ThrowGet,
        ThrowSerialize,
        ThrowDeserialize,
        ThrowDispose;
    public IBitWriterStream WriterReplacement;
    public IBitReaderStream ReaderReplacement;
    public bool IsUpdated
    {
        get
        {
            Gets++;
            if (ThrowGet)
                throw new ApplicationException("getter");
            return updated;
        }
        set { updated = value; }
    }

    public void Serialize(ref IBitWriterStream writerStream, bool isFullUpdate = false)
    {
        Serializes++;
        if (ThrowSerialize)
            throw new ApplicationException("serialize");
        ((StreamProbe)(object)writerStream).Trace.Add("payload:" + GetType().Name + ":" + isFullUpdate);
        if (WriterReplacement != null)
            writerStream = WriterReplacement;
    }

    public void Deserialize(ref IBitReaderStream readerStream, int sourcePlayerRaideId)
    {
        Deserializes++;
        Source = sourcePlayerRaideId;
        if (ThrowDeserialize)
            throw new ApplicationException("deserialize");
        if (ReaderReplacement != null)
            readerStream = ReaderReplacement;
    }

    public void Dispose()
    {
        Disposes++;
        if (ThrowDispose)
            throw new ApplicationException("dispose");
    }

    public override string ToString() => GetType().Name;
}

public sealed class SyncA : SyncBase { }

public sealed class SyncB : SyncBase { }

public sealed class OpenSync<T> : SyncBase { }

public sealed class PrivateConstructorSync : SyncBase
{
    private PrivateConstructorSync() { }
}

public sealed class ThrowingConstructorSync : SyncBase
{
    public ThrowingConstructorSync()
    {
        throw new ApplicationException("construction");
    }
}

public sealed class NotAContainer { }

public struct ValueSync : ISyncDataContainer
{
    public bool IsUpdated { get; set; }

    public void Serialize(ref IBitWriterStream writerStream, bool isFullUpdate = false) { }

    public void Deserialize(ref IBitReaderStream readerStream, int sourcePlayerRaideId) { }
}
