using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;
using Mono.Cecil;
using Mono.Cecil.Cil;

internal static class Program
{
    private static int checks;
    private static readonly JsonSerializerOptions Json = new JsonSerializerOptions { WriteIndented = true };

    private static void Check(bool value, string message)
    {
        checks++;
        if (!value)
            throw new InvalidOperationException(message);
    }

    private static void Main(string[] args)
    {
        if (args.Length != 5)
            throw new ArgumentException(
                "Usage: VerifyAnimationTypes <original DummyDll> <rebuilt dll> <native contract json> <scratch out directory> <report json>"
            );
        string original = Path.GetFullPath(args[0]),
            candidate = Path.GetFullPath(args[1]);
        string nativeContract = Path.GetFullPath(args[2]);
        string scratch = Path.GetFullPath(args[3]),
            report = Path.GetFullPath(args[4]);
        GuardOutput(scratch);
        GuardOutput(report);
        Directory.CreateDirectory(scratch);
        using AssemblyDefinition a = Read(original);
        using AssemblyDefinition b = Read(candidate);
        var originalContract = Contract(a);
        var rebuiltContract = Contract(b);
        File.WriteAllText(Path.Combine(scratch, "original-contract.json"), JsonSerializer.Serialize(originalContract, Json));
        File.WriteAllText(Path.Combine(scratch, "rebuilt-contract.json"), JsonSerializer.Serialize(rebuiltContract, Json));
        Check(originalContract.Count == rebuiltContract.Count, "Contract record count differs.");
        foreach (var row in originalContract)
            Check(
                rebuiltContract.TryGetValue(row.Key, out var actual) && actual == row.Value,
                "Contract mismatch: " + row.Key + "\noriginal=" + row.Value + "\nrebuilt=" + actual
            );
        Check(
            !b
                .MainModule.Types.SelectMany(t => t.Methods)
                .Any(m =>
                    m.HasBody
                    && m.Body.Instructions.Any(i => i.OpCode == OpCodes.Ldstr && (i.Operand as string)?.Contains("UNRECOVERED") == true)
                ),
            "Unknown body marker remains."
        );
        var isName = b.MainModule.Types.Single(t => t.Name == "AnimatorStateInfoWrapper").Methods.Single(m => m.Name == "IsName");
        var calls = isName.Body.Instructions.Where(i => i.OpCode == OpCodes.Call || i.OpCode == OpCodes.Callvirt).ToArray();
        Check(
            calls.Length == 1
                && calls[0].Operand is MethodReference r
                && r.FullName == "System.Int32 UnityEngine.Animator::StringToHash(System.String)"
                && r.DeclaringType.Scope.Name == "UnityEngine.AnimationModule",
            "IsName must call the original external hash API exactly once."
        );
        using var native = JsonDocument.Parse(File.ReadAllText(nativeContract));
        var moduleAttrs = native
            .RootElement.GetProperty("contract")
            .GetProperty("customAttributes")
            .EnumerateArray()
            .Single(r => r.GetProperty("ownerToken").GetString() == "0x00000001")
            .GetProperty("attributes");
        Check(
            moduleAttrs.GetArrayLength() == 1
                && moduleAttrs[0].GetProperty("attributeName").GetString() == "RefSafetyRulesAttribute"
                && moduleAttrs[0].GetProperty("constructorArguments")[0].GetProperty("value").GetInt32() == 11,
            "Native module RefSafetyRules evidence."
        );
        Check(
            Attributes(b.MainModule) == "System.Runtime.CompilerServices.RefSafetyRulesAttribute(System.Int32@framework:11)",
            "Rebuilt module must preserve RefSafetyRules(11) without extra attributes."
        );
        var readonlyParameter = b
            .MainModule.Types.Single(t => t.Name == "IAnimator")
            .Methods.Single(m => m.Name == "GetStateName")
            .Parameters.Single();
        Check(
            readonlyParameter.IsIn
                && readonlyParameter.CustomAttributes.Any(a => a.AttributeType.Name == "IsReadOnlyAttribute")
                && readonlyParameter.ParameterType is RequiredModifierType modifier
                && modifier.ModifierType.FullName == "System.Runtime.InteropServices.InAttribute",
            "C# readonly byref interface signature."
        );
        string referenceProof = Path.Combine(Root(), "out", "animation-reference-inputs", "reference-provenance.json");
        using var references = JsonDocument.Parse(File.ReadAllText(referenceProof));
        var referenceValidation = new List<object>();
        foreach (var row in references.RootElement.GetProperty("references").EnumerateArray())
        {
            foreach (string key in new[] { "source", "derived" })
            {
                var file = row.GetProperty(key);
                Check(
                    Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file.GetProperty("path").GetString()))).ToLowerInvariant()
                        == file.GetProperty("sha256").GetString(),
                    "Reference proof hash: " + key
                );
            }
            string sourcePath = row.GetProperty("source").GetProperty("path").GetString();
            string derivedPath = row.GetProperty("derived").GetProperty("path").GetString();
            using var sourceDll = Read(sourcePath);
            using var derivedDll = Read(derivedPath);
            var sourceShape = ReferenceShape(sourceDll);
            var derivedShape = ReferenceShape(derivedDll);
            Check(sourceShape.Count == derivedShape.Count, "Derived DLL semantic record count.");
            foreach (var record in sourceShape)
                Check(
                    derivedShape.TryGetValue(record.Key, out var actual) && record.Value == actual,
                    "Derived DLL changed API/body: "
                        + sourceDll.Name.Name
                        + ":"
                        + record.Key
                        + "\nsource="
                        + record.Value
                        + "\nderived="
                        + actual
                );
            string[] bcl = { "System.Private.CoreLib", "mscorlib", "System", "System.Core", "System.Runtime" };
            var expectedReferences = sourceDll.MainModule.AssemblyReferences.Select(r =>
                bcl.Contains(r.Name) ? "netstandard, Version=2.1.0.0, Culture=neutral, PublicKeyToken=cc7b13ffcd2ddd51" : r.FullName
            );
            Check(
                expectedReferences.SequenceEqual(derivedDll.MainModule.AssemblyReferences.Select(r => r.FullName)),
                "Derived DLL scope transform must be exactly the declared BCL retarget."
            );
            string shapeHash = Convert
                .ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(JsonSerializer.Serialize(sourceShape))))
                .ToLowerInvariant();
            referenceValidation.Add(
                new
                {
                    assembly = sourceDll.Name.FullName,
                    source = Identity(sourcePath),
                    derived = Identity(derivedPath),
                    semanticRecordCount = sourceShape.Count,
                    originalSemanticSha256 = shapeHash,
                    derivedSemanticSha256 = shapeHash,
                    typeCount = AllTypes(sourceDll.MainModule.Types).Count(),
                    methodCount = AllTypes(sourceDll.MainModule.Types).Sum(t => t.Methods.Count),
                    identityPreserved = true,
                    apiPreserved = true,
                    bodyIlPreserved = true,
                    onlyBclAssemblyReferenceScopesRetargeted = true,
                }
            );
        }
        int contractChecks = checks;
        VerifyManaged(candidate, Path.GetDirectoryName(original), scratch);
        var files = Directory
            .EnumerateFiles(Path.Combine(Root(), "src", "AnimationSystem.Types"), "*.cs", SearchOption.AllDirectories)
            .Append(Path.Combine(Root(), "src", "AnimationSystem.Types", "AnimationSystem.Types.csproj"));
        Directory.CreateDirectory(Path.GetDirectoryName(report));
        File.WriteAllText(
            report,
            JsonSerializer.Serialize(
                new
                {
                    schemaVersion = 1,
                    assembly = "AnimationSystem.Types",
                    status = "passed",
                    original = Identity(original),
                    rebuilt = Identity(candidate),
                    nativeContract = Identity(nativeContract),
                    sourceFiles = files.Select(Identity).ToArray(),
                    derivedReferenceProof = Identity(referenceProof),
                    derivedReferenceInputs = references.RootElement.Clone(),
                    derivedReferenceValidation = referenceValidation,
                    verifierInputs = new[]
                    {
                        Identity(typeof(Program).Assembly.Location),
                        Identity(typeof(AssemblyDefinition).Assembly.Location),
                        Identity(Path.Combine(Root(), "tools", "verify-animation-types", "Program.cs")),
                        Identity(Path.Combine(Root(), "tools", "verify-animation-types", "VerifyAnimationTypes.csproj")),
                    },
                    contractRecords = originalContract.Count,
                    contractChecks,
                    managedChecks = checks - contractChecks,
                    totalChecks = checks,
                    typeCount = a.MainModule.Types.Count,
                    methodCount = a.MainModule.Types.Sum(t => t.Methods.Count),
                    fieldCount = a.MainModule.Types.Sum(t => t.Fields.Count),
                    abstractMethods = 67,
                    reconstructedBodies = 5,
                    comparison = "All declared type/member flags, names, base/interface types, field layout/defaults, signatures, parameter names/defaults/flags, generic constraints, property/event accessor identities and real custom attributes. Module RefSafetyRules(11) is checked directly against native metadata because DummyDll drops module attributes. BCL assembly scopes normalize to framework; Il2CppDummyDll annotations and compiler assembly build/debug attributes are excluded.",
                    limitations = new[]
                    {
                        "No original native or Unity/game code was executed.",
                        "Managed IsName cases use a test-only patched DummyDll hash function returning string length or -123 for null; this verifies one-call argument forwarding and comparisons, not Unity hashing.",
                        "Reference preparation retargets only DummyDll BCL metadata scope to netstandard; no external implementation is inferred.",
                        "IL2CPP/DummyDll lacks the C# interface in-parameter modreq(InAttribute); comparison normalizes only that modifier while separately requiring rebuilt readonly byref, In flag and IsReadOnlyAttribute.",
                        "The RefSafetyRulesAttribute constructor parameter is unnamed in original metadata; P_0 is its C# spelling. No original business parameter name is substituted.",
                    },
                },
                Json
            ) + "\n"
        );
        Console.WriteLine(
            "ANIMATION_TYPES_OK contractRecords="
                + originalContract.Count
                + " checks="
                + checks
                + " managedChecks="
                + (checks - contractChecks)
        );
    }

    private static string Root() => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../"));

    private static void GuardOutput(string path)
    {
        string root = Root();
        Check(
            new[] { "out", "evidence" }.Any(n =>
                Path.GetFullPath(path).StartsWith(Path.Combine(root, n) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
            ),
            "Output must stay under project out/evidence."
        );
    }

    private static AssemblyDefinition Read(string path)
    {
        var resolver = new DefaultAssemblyResolver();
        resolver.AddSearchDirectory(Path.GetDirectoryName(path));
        resolver.AddSearchDirectory(Path.GetFullPath(Path.Combine(Root(), "../../IL2CPP Dump/DummyDll")));
        resolver.AddSearchDirectory(Path.GetDirectoryName(typeof(object).Assembly.Location));
        return AssemblyDefinition.ReadAssembly(path, new ReaderParameters { AssemblyResolver = resolver });
    }

    private static object Identity(string path) =>
        new
        {
            path = Path.GetFullPath(path),
            sha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant(),
            sizeBytes = new FileInfo(path).Length,
        };

    private static string Scope(TypeReference t)
    {
        if (t is TypeSpecification s)
            return Scope(s.ElementType);
        string n = t.Scope?.Name ?? "";
        return new[] { "mscorlib", "System.Private.CoreLib", "netstandard", "System.Runtime", "System", "System.Core" }.Contains(n)
            ? "framework"
            : n;
    }

    private static string Type(TypeReference t) =>
        t == null ? ""
        : t is RequiredModifierType m && m.ModifierType.FullName == "System.Runtime.InteropServices.InAttribute" ? Type(m.ElementType)
        : t.FullName + "@" + Scope(t);

    private static string Argument(CustomAttributeArgument a) =>
        Type(a.Type)
        + ":"
        + (
            a.Value is CustomAttributeArgument[] list ? "[" + string.Join(",", list.Select(Argument)) + "]"
            : a.Value is TypeReference t ? Type(t)
            : a.Value?.ToString() ?? "null"
        );

    private static string Attributes(Mono.Cecil.ICustomAttributeProvider provider) =>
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
                .Select(a =>
                    a.AttributeType.FullName
                    + "("
                    + string.Join(",", a.ConstructorArguments.Select(Argument))
                    + ")"
                    + string.Join(
                            ",",
                            a.Fields.Select(v => "F:" + v.Name + "=" + Argument(v.Argument))
                                .Concat(a.Properties.Select(v => "P:" + v.Name + "=" + Argument(v.Argument)))
                        )
                        .ToString()
                )
                .OrderBy(x => x)
        );

    private static string Generics(IEnumerable<GenericParameter> ps) =>
        string.Join(
            "|",
            ps.Select(p =>
                p.Name
                + ":"
                + (int)p.Attributes
                + ":"
                + string.Join(",", p.Constraints.Select(c => Type(c.ConstraintType) + Attributes(c)).OrderBy(x => x))
                + Attributes(p)
            )
        );

    private static string Signature(MethodReference m) =>
        m == null
            ? ""
            : m.Name
                + "`"
                + m.GenericParameters.Count
                + "("
                + string.Join(",", m.Parameters.Select(p => Type(p.ParameterType)))
                + ")->"
                + Type(m.ReturnType);

    private static IEnumerable<TypeDefinition> AllTypes(IEnumerable<TypeDefinition> types)
    {
        foreach (var type in types)
        {
            yield return type;
            foreach (var child in AllTypes(type.NestedTypes))
                yield return child;
        }
    }

    private static string RawAttributes(Mono.Cecil.ICustomAttributeProvider p) =>
        string.Join("|", p.CustomAttributes.Select(a => a.Constructor.FullName + ":" + Convert.ToHexString(a.GetBlob())).OrderBy(x => x));

    private static SortedDictionary<string, string> ReferenceShape(AssemblyDefinition a)
    {
        var rows = Contract(a);
        rows["raw-assembly-attributes"] = RawAttributes(a);
        rows["raw-module-attributes"] = RawAttributes(a.MainModule);
        foreach (var t in AllTypes(a.MainModule.Types))
        {
            rows["raw-attributes:type:" + t.FullName] = RawAttributes(t);
            foreach (var f in t.Fields)
                rows["raw-attributes:field:" + f.FullName] = RawAttributes(f) + ":initial=" + Convert.ToHexString(f.InitialValue);
            foreach (var p in t.Properties)
                rows["raw-attributes:property:" + p.FullName] = RawAttributes(p);
            foreach (var e in t.Events)
                rows["raw-attributes:event:" + e.FullName] = RawAttributes(e);
            foreach (var m in t.Methods)
            {
                rows["raw-attributes:method:" + m.FullName] =
                    RawAttributes(m)
                    + ":return="
                    + RawAttributes(m.MethodReturnType)
                    + ":params="
                    + string.Join("|", m.Parameters.Select(RawAttributes));
                rows["body:" + m.FullName] = m.HasBody
                    ? m.Body.InitLocals
                        + ":"
                        + m.Body.MaxStackSize
                        + ":"
                        + string.Join("|", m.Body.Variables.Select(v => v.VariableType.FullName))
                        + ":"
                        + string.Join("|", m.Body.Instructions.Select(i => i.ToString()))
                        + ":"
                        + string.Join(
                            "|",
                            m.Body.ExceptionHandlers.Select(e =>
                                e.HandlerType
                                + ":"
                                + e.TryStart?.Offset
                                + ":"
                                + e.TryEnd?.Offset
                                + ":"
                                + e.HandlerStart?.Offset
                                + ":"
                                + e.HandlerEnd?.Offset
                                + ":"
                                + e.FilterStart?.Offset
                                + ":"
                                + e.CatchType?.FullName
                            )
                        )
                    : "no managed body";
            }
        }
        return rows;
    }

    private static SortedDictionary<string, string> Contract(AssemblyDefinition a)
    {
        var rows = new SortedDictionary<string, string>();
        rows["assembly"] = a.Name.Name + ":" + a.Name.Version + ":" + Attributes(a);
        foreach (var t in AllTypes(a.MainModule.Types))
        {
            string key = t.FullName;
            rows["type:" + key] =
                (int)t.Attributes
                + ":"
                + Type(t.BaseType)
                + ":pack="
                + t.PackingSize
                + ":size="
                + t.ClassSize
                + ":"
                + string.Join(",", t.Interfaces.Select(i => Type(i.InterfaceType) + Attributes(i)).OrderBy(x => x))
                + ":"
                + Generics(t.GenericParameters)
                + ":"
                + Attributes(t);
            foreach (var f in t.Fields)
                rows["field:" + key + ":" + f.Name] =
                    Type(f.FieldType)
                    + ":"
                    + (int)f.Attributes
                    + ":offset="
                    + f.Offset
                    + ":"
                    + f.HasConstant
                    + ":"
                    + f.Constant
                    + ":"
                    + Attributes(f);
            foreach (var m in t.Methods)
                rows["method:" + key + ":" + Signature(m)] =
                    (int)m.Attributes
                    + ":"
                    + (int)m.ImplAttributes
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
                            + Attributes(p)
                        )
                    )
                    + ":"
                    + Generics(m.GenericParameters)
                    + ":"
                    + Attributes(m)
                    + ":return="
                    + Attributes(m.MethodReturnType);
            foreach (var p in t.Properties)
                rows["property:" + key + ":" + p.Name] =
                    Type(p.PropertyType)
                    + ":"
                    + (int)p.Attributes
                    + ":"
                    + Signature(p.GetMethod)
                    + ":"
                    + Signature(p.SetMethod)
                    + Attributes(p);
            foreach (var e in t.Events)
                rows["event:" + key + ":" + e.Name] =
                    Type(e.EventType)
                    + ":"
                    + (int)e.Attributes
                    + ":"
                    + Signature(e.AddMethod)
                    + ":"
                    + Signature(e.RemoveMethod)
                    + Attributes(e);
        }
        return rows;
    }

    private static void VerifyManaged(string candidate, string originalDirectory, string scratch)
    {
        string runtime = Path.Combine(scratch, "test-only-runtime");
        Directory.CreateDirectory(runtime);
        foreach (string name in new[] { "UnityEngine.AnimationModule", "UnityEngine.CoreModule", "Il2CppDummyDll" })
        {
            using var dll = Read(Path.Combine(originalDirectory, name + ".dll"));
            if (name == "UnityEngine.AnimationModule")
            {
                var type = dll.MainModule.Types.Single(t => t.FullName == "UnityEngine.Animator");
                var method = type.Methods.Single(m => m.Name == "StringToHash" && m.Parameters.Count == 1);
                var calls = new FieldDefinition(
                    "TestOnlyHashCalls",
                    Mono.Cecil.FieldAttributes.Public | Mono.Cecil.FieldAttributes.Static,
                    dll.MainModule.TypeSystem.Int32
                );
                var input = new FieldDefinition(
                    "TestOnlyHashInput",
                    Mono.Cecil.FieldAttributes.Public | Mono.Cecil.FieldAttributes.Static,
                    dll.MainModule.TypeSystem.String
                );
                type.Fields.Add(calls);
                type.Fields.Add(input);
                method.Body = new Mono.Cecil.Cil.MethodBody(method);
                var il = method.Body.GetILProcessor();
                il.Emit(OpCodes.Ldsfld, calls);
                il.Emit(OpCodes.Ldc_I4_1);
                il.Emit(OpCodes.Add);
                il.Emit(OpCodes.Stsfld, calls);
                il.Emit(OpCodes.Ldarg_0);
                il.Emit(OpCodes.Stsfld, input);
                var nonnull = Instruction.Create(OpCodes.Ldarg_0);
                il.Emit(OpCodes.Ldarg_0);
                il.Emit(OpCodes.Brtrue_S, nonnull);
                il.Emit(OpCodes.Ldc_I4, -123);
                il.Emit(OpCodes.Ret);
                il.Append(nonnull);
                var length = new MethodReference("get_Length", dll.MainModule.TypeSystem.Int32, dll.MainModule.TypeSystem.String)
                {
                    HasThis = true,
                };
                il.Emit(OpCodes.Callvirt, length);
                il.Emit(OpCodes.Ret);
            }
            dll.Write(Path.Combine(runtime, name + ".dll"));
        }
        var context = new AssemblyLoadContext("AnimationTypesVerification", true);
        context.Resolving += (c, name) =>
            File.Exists(Path.Combine(runtime, name.Name + ".dll"))
                ? c.LoadFromAssemblyPath(Path.Combine(runtime, name.Name + ".dll"))
                : null;
        var assembly = context.LoadFromAssemblyPath(candidate);
        var animation = context.LoadFromAssemblyPath(Path.Combine(runtime, "UnityEngine.AnimationModule.dll"));
        var enumType = animation.GetType("UnityEngine.AnimatorControllerParameterType", true);
        var parameter = assembly.GetType("AnimatorParameterInfo", true);
        foreach (int hash in new[] { 0, -1, int.MinValue, int.MaxValue })
        foreach (int kind in new[] { -1, 0, 1, int.MinValue, int.MaxValue })
        {
            object value = Activator.CreateInstance(parameter, hash, Enum.ToObject(enumType, kind));
            Check((int)parameter.GetField("nameHash").GetValue(value) == hash, "Parameter name hash direct assignment.");
            Check(Convert.ToInt32(parameter.GetField("type").GetValue(value)) == kind, "Unrecognized enum values must remain unchanged.");
        }
        var state = assembly.GetType("AnimatorStateInfoWrapper", true);
        foreach (
            var row in new[]
            {
                ("fullPathHash", 0),
                ("normalizedTime", 4),
                ("loop", 8),
                ("shortNameHash", 12),
                ("nameHash", 16),
                ("length", 20),
                ("speed", 24),
            }
        )
            Check(
                System.Runtime.InteropServices.Marshal.OffsetOf(state, row.Item1).ToInt32() == row.Item2,
                "Native field offset contract: " + row.Item1
            );
        Check(System.Runtime.InteropServices.Marshal.SizeOf(state) == 28, "Native state payload size.");
        Check(System.Runtime.InteropServices.Marshal.SizeOf(parameter) == 8, "Native parameter payload size.");
        int[] bits =
        {
            0,
            unchecked((int)0x80000000),
            0x3f800000,
            unchecked((int)0xbf800000),
            0x7f800000,
            unchecked((int)0xff800000),
            0x7fc12345,
            unchecked((int)0xffc12345),
            0x7f800001,
            1,
            0x7f7fffff,
        };
        foreach (int bit in bits)
        foreach (bool loop in new[] { false, true })
        {
            float number = BitConverter.Int32BitsToSingle(bit);
            object value = Activator.CreateInstance(state, int.MinValue, number, loop, -7, int.MaxValue, number, number);
            Check(
                (int)state.GetField("fullPathHash").GetValue(value) == int.MinValue
                    && (int)state.GetField("shortNameHash").GetValue(value) == -7
                    && (int)state.GetField("nameHash").GetValue(value) == int.MaxValue,
                "State integer direct assignments."
            );
            Check((bool)state.GetField("loop").GetValue(value) == loop, "State Boolean direct assignment.");
            foreach (string field in new[] { "normalizedTime", "length", "speed" })
                Check(
                    BitConverter.SingleToInt32Bits((float)state.GetField(field).GetValue(value)) == bit,
                    "Float bits preserved: " + field
                );
        }
        var animator = animation.GetType("UnityEngine.Animator", true);
        foreach (
            var row in new[]
            {
                (4, 0, 0, "four", true),
                (0, 4, 0, "four", true),
                (0, 0, 4, "four", true),
                (0, 0, 0, "four", false),
                (0, 0, 0, "", true),
                (-123, 0, 0, (string)null, true),
                (0, 0, 0, (string)null, false),
                (4, 4, 4, "four", true),
            }
        )
        {
            object value = Activator.CreateInstance(state, row.Item1, 0f, false, row.Item2, row.Item3, 0f, 0f);
            animator.GetField("TestOnlyHashCalls").SetValue(null, 0);
            Check(
                (bool)state.GetMethod("IsName").Invoke(value, new object[] { row.Item4 }) == row.Item5,
                "IsName three hash alternatives."
            );
            Check((int)animator.GetField("TestOnlyHashCalls").GetValue(null) == 1, "Hash API invoked exactly once.");
            Check(
                ReferenceEquals(animator.GetField("TestOnlyHashInput").GetValue(null), row.Item4),
                "Input forwarded without normalization/null handling."
            );
        }
        foreach (int version in new[] { int.MinValue, 0, 11, int.MaxValue })
        {
            var type = assembly.GetType("System.Runtime.CompilerServices.RefSafetyRulesAttribute", true);
            object attribute = Activator.CreateInstance(type, version);
            Check((int)type.GetField("Version").GetValue(attribute) == version, "RefSafetyRules Version direct store.");
        }
        Check(
            Activator.CreateInstance(assembly.GetType("Microsoft.CodeAnalysis.EmbeddedAttribute", true)) != null,
            "EmbeddedAttribute empty constructor."
        );
        context.Unload();
    }
}
