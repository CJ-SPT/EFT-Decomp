using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Mono.Cecil;
using Mono.Cecil.Cil;

internal static class Program
{
    private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions { WriteIndented = true };

    private static int Main(string[] args)
    {
        try
        {
            var options = Parse(args);
            string root = ResolveExisting(options.TryGetValue("project-root", out var roots) ? roots.Single() : FindProjectRoot());
            string allowed = ResolveExisting(Path.Combine(root, "out"));
            if (!IsInside(allowed, Path.Combine(root, "out")))
                throw new InvalidOperationException("The project's out directory resolves outside its permitted boundary.");
            if (options.ContainsKey("batch-export-request"))
                return BatchExport(options, root, allowed);
            if (options.ContainsKey("map-rewritten-dir"))
                return MapRewritten(options, root, allowed);
            string input = ResolveExisting(Required(options, "input-dir"));
            string output = ResolveOutput(Required(options, "output-dir"));
            string manifest = ResolveOutput(Required(options, "manifest"));
            RequireInside(output, allowed);
            RequireInside(manifest, allowed);
            if (IsInside(output, input) || IsInside(input, output))
                throw new InvalidOperationException("Input and output directory trees must not overlap.");
            if (File.Exists(manifest))
                throw new InvalidOperationException("Refusing to replace an existing manifest; use a fresh run directory.");
            var requested = options.TryGetValue("assembly", out var selections)
                ? selections.SelectMany(v => v.Split(',')).ToHashSet(StringComparer.OrdinalIgnoreCase)
                : null;
            var files = Directory
                .GetFiles(input)
                .Where(p => p.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) || Path.GetFileName(p) == "__Generated")
                .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase)
                .ToList();
            var selected = files
                .Where(p =>
                    requested == null
                    || requested.Contains(Path.GetFileName(p))
                    || requested.Contains(Path.GetFileNameWithoutExtension(p))
                    || Path.GetFileName(p) == "Il2CppDummyDll.dll"
                )
                .ToList();
            if (selected.Count == 0 || (requested != null && selected.All(p => Path.GetFileName(p) == "Il2CppDummyDll.dll")))
                throw new InvalidOperationException("No requested original assembly was found.");
            foreach (var file in selected)
            {
                if (Path.Combine(output, Path.GetFileName(file)).Equals(manifest, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Manifest cannot replace an output assembly.");
                if (File.Exists(Path.Combine(output, Path.GetFileName(file))))
                    throw new InvalidOperationException("Refusing to replace an existing output assembly; use a fresh run directory.");
            }
            Directory.CreateDirectory(output);
            Directory.CreateDirectory(Path.GetDirectoryName(manifest));
            var resolver = new DefaultAssemblyResolver();
            resolver.AddSearchDirectory(input);
            var results = new List<object>();
            foreach (var file in selected)
                results.Add(Rewrite(file, output, resolver));
            var report = new
            {
                schemaVersion = 1,
                generatedAtUtc = DateTimeOffset.UtcNow,
                scope = "Metadata-only rewrite of dummy assemblies into explicit declaration references. No target assembly executes.",
                projectRoot = root,
                inputDirectory = input,
                outputDirectory = output,
                markerPrefix = "UNRECOVERED IL2CPP BODY",
                cecil = Fingerprint(typeof(AssemblyDefinition).Assembly.Location),
                cecilVersion = typeof(AssemblyDefinition).Assembly.GetName().Version.ToString(),
                tool = Fingerprint(Assembly.GetExecutingAssembly().Location),
                assemblies = results,
            };
            File.WriteAllText(manifest, JsonSerializer.Serialize(report, JsonOptions) + Environment.NewLine);
            Console.WriteLine(
                JsonSerializer.Serialize(
                    new
                    {
                        manifest,
                        outputDirectory = output,
                        assemblies = results.Count,
                    },
                    JsonOptions
                )
            );
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine("reference-source-rewriter: " + error);
            return 1;
        }
    }

    private static int BatchExport(Dictionary<string, List<string>> options, string root, string allowed)
    {
        string requestPath = ResolveExisting(Required(options, "batch-export-request"));
        RequireInside(requestPath, allowed);
        using var request = JsonDocument.Parse(File.ReadAllText(requestPath));
        var spec = request.RootElement;
        string input = ResolveExisting(spec.GetProperty("inputAssembly").GetString());
        string references = ResolveExisting(spec.GetProperty("referenceDirectory").GetString());
        string output = ResolveOutput(spec.GetProperty("outputDirectory").GetString());
        RequireInside(input, allowed);
        RequireInside(output, allowed);
        string reportPath = ResolveOutput(Path.Combine(output, "batch-export-report.json"));
        if (reportPath.Equals(requestPath, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Batch report cannot replace its request.");
        var resolver = new DefaultAssemblyResolver();
        resolver.AddSearchDirectory(Path.GetDirectoryName(input));
        resolver.AddSearchDirectory(references);
        using var assembly = AssemblyDefinition.ReadAssembly(
            input,
            new ReaderParameters
            {
                AssemblyResolver = resolver,
                InMemory = true,
                ReadingMode = ReadingMode.Immediate,
                ReadSymbols = false,
            }
        );
        var methodMap = new Dictionary<string, uint>(StringComparer.OrdinalIgnoreCase);
        foreach (var type in AllTypes(assembly.MainModule.Types))
        foreach (var method in type.Methods)
        {
            if (
                method.IsAbstract
                || method.IsPInvokeImpl
                || method.IsInternalCall
                || method.IsRuntime
                || method.IsNative
                || method.IsUnmanaged
            )
                continue;
            string marker = VerifyMarker(method);
            const string prefix = "UNRECOVERED IL2CPP BODY dummyToken=";
            if (!marker.StartsWith(prefix, StringComparison.Ordinal) || marker.Length < prefix.Length + 10)
                throw new InvalidDataException("Marker lacks original dummy token: " + method.FullName);
            if (!methodMap.TryAdd(marker.Substring(prefix.Length, 10), method.MetadataToken.ToUInt32()))
                throw new InvalidDataException("Duplicate original dummy method token in batch assembly.");
        }
        var settings = new ICSharpCode.Decompiler.DecompilerSettings(ICSharpCode.Decompiler.CSharp.LanguageVersion.CSharp11_0)
        {
            AnonymousMethods = false,
            AnonymousTypes = false,
            LocalFunctions = false,
            RecordClasses = false,
            RecordStructs = false,
            UsePrimaryConstructorSyntax = false,
            UsePrimaryConstructorSyntaxForNonRecordTypes = false,
            AutomaticProperties = false,
            GetterOnlyAutomaticProperties = false,
            AutomaticEvents = false,
            AsyncAwait = false,
            YieldReturn = false,
        };
        var decompilerResolver = new ICSharpCode.Decompiler.Metadata.UniversalAssemblyResolver(input, false, null);
        decompilerResolver.AddSearchDirectory(Path.GetDirectoryName(input));
        decompilerResolver.AddSearchDirectory(references);
        var decompiler = new ICSharpCode.Decompiler.CSharp.CSharpDecompiler(input, decompilerResolver, settings);
        Directory.CreateDirectory(output);
        var results = new List<object>();
        int failures = 0;
        string Destination(JsonElement item, string extension = ".cs")
        {
            string requested = item.GetProperty("output").GetString();
            string destination = ResolveOutput(Path.IsPathRooted(requested) ? requested : Path.Combine(output, requested));
            RequireInside(destination, output);
            RequireInside(destination, allowed);
            if (!destination.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Batch export destination has the wrong extension: " + extension);
            return destination;
        }
        if (spec.TryGetProperty("types", out var requestedTypes))
            foreach (var item in requestedTypes.EnumerateArray())
            {
                string typeName = item.GetProperty("name").GetString();
                string destination = Destination(item);
                try
                {
                    string source = decompiler.DecompileTypeAsString(new ICSharpCode.Decompiler.TypeSystem.FullTypeName(typeName));
                    Directory.CreateDirectory(Path.GetDirectoryName(destination));
                    File.WriteAllText(
                        destination,
                        "// Declaration-only reference; bodies are explicit UNRECOVERED IL2CPP BODY placeholders.\n" + source
                    );
                    results.Add(
                        new
                        {
                            kind = "type",
                            name = typeName,
                            status = "exported",
                            output = Fingerprint(destination),
                        }
                    );
                }
                catch (Exception error)
                {
                    failures++;
                    results.Add(
                        new
                        {
                            kind = "type",
                            name = typeName,
                            status = "failed",
                            error = error.ToString(),
                        }
                    );
                }
            }
        if (spec.TryGetProperty("members", out var requestedMembers))
            foreach (var item in requestedMembers.EnumerateArray())
            {
                string originalToken = item.GetProperty("originalDummyToken").GetString();
                string destination = Destination(item);
                try
                {
                    if (!methodMap.TryGetValue(originalToken, out uint actualToken))
                        throw new KeyNotFoundException("Original dummy token is not a rewritten concrete body: " + originalToken);
                    var handle = (System.Reflection.Metadata.EntityHandle)
                        System.Reflection.Metadata.Ecma335.MetadataTokens.Handle(unchecked((int)actualToken));
                    string source = decompiler.DecompileAsString(handle);
                    string marker = "UNRECOVERED IL2CPP BODY dummyToken=" + originalToken;
                    bool markerPresent = source.Contains(marker, StringComparison.OrdinalIgnoreCase);
                    Directory.CreateDirectory(Path.GetDirectoryName(destination));
                    File.WriteAllText(
                        destination,
                        "// Declaration-only member fragment; this is not recovered game logic.\n"
                            + "// originalDummyToken="
                            + originalToken
                            + " rewrittenDummyToken=0x"
                            + actualToken.ToString("X8")
                            + "\n"
                            + source
                    );
                    if (!markerPresent)
                        failures++;
                    results.Add(
                        new
                        {
                            kind = "member",
                            originalDummyToken = originalToken,
                            rewrittenDummyToken = "0x" + actualToken.ToString("X8"),
                            markerPresent,
                            status = markerPresent ? "exported" : "marker-missing",
                            output = Fingerprint(destination),
                        }
                    );
                }
                catch (Exception error)
                {
                    failures++;
                    results.Add(
                        new
                        {
                            kind = "member",
                            originalDummyToken = originalToken,
                            status = "failed",
                            error = error.ToString(),
                        }
                    );
                }
            }
        if (spec.TryGetProperty("ilTypes", out var requestedIlTypes))
        {
            using var peFile = new ICSharpCode.Decompiler.Metadata.PEFile(input);
            var typeMap = new Dictionary<string, TypeDefinition>(StringComparer.Ordinal);
            foreach (var type in AllTypes(assembly.MainModule.Types))
            {
                typeMap.TryAdd(type.FullName, type);
                typeMap.TryAdd(type.FullName.Replace('/', '+'), type);
            }
            foreach (var item in requestedIlTypes.EnumerateArray())
            {
                string typeName = item.GetProperty("name").GetString();
                string destination = Destination(item, ".il");
                try
                {
                    if (!typeMap.TryGetValue(typeName, out var type))
                        throw new KeyNotFoundException("IL type was not found: " + typeName);
                    using var writer = new StringWriter(System.Globalization.CultureInfo.InvariantCulture);
                    writer.WriteLine("// Declaration-only compiler/data type reference; method bodies remain explicit unrecovered throws.");
                    var textOutput = new ICSharpCode.Decompiler.PlainTextOutput(writer);
                    var disassembler = new ICSharpCode.Decompiler.Disassembler.ReflectionDisassembler(textOutput, default);
                    var handle = System.Reflection.Metadata.Ecma335.MetadataTokens.TypeDefinitionHandle(
                        unchecked((int)(type.MetadataToken.ToUInt32() & 0xFFFFFF))
                    );
                    disassembler.DisassembleType(peFile, handle);
                    Directory.CreateDirectory(Path.GetDirectoryName(destination));
                    File.WriteAllText(destination, writer.ToString());
                    results.Add(
                        new
                        {
                            kind = "il-type",
                            name = typeName,
                            rewrittenTypeToken = Token(type.MetadataToken),
                            status = "exported",
                            output = Fingerprint(destination),
                        }
                    );
                }
                catch (Exception error)
                {
                    failures++;
                    results.Add(
                        new
                        {
                            kind = "il-type",
                            name = typeName,
                            status = "failed",
                            error = error.ToString(),
                        }
                    );
                }
            }
        }
        File.WriteAllText(
            reportPath,
            JsonSerializer.Serialize(
                new
                {
                    schemaVersion = 1,
                    generatedAtUtc = DateTimeOffset.UtcNow,
                    scope = "One owned decompiler instance for explicit declaration-only forced exports; no target assembly executes.",
                    request = Fingerprint(requestPath),
                    input = Fingerprint(input),
                    tool = Fingerprint(Assembly.GetExecutingAssembly().Location),
                    decompiler = Fingerprint(typeof(ICSharpCode.Decompiler.CSharp.CSharpDecompiler).Assembly.Location),
                    decompilerVersion = typeof(ICSharpCode.Decompiler.CSharp.CSharpDecompiler).Assembly.GetName().Version.ToString(),
                    settings = new
                    {
                        language = "CSharp11",
                        anonymousMethods = false,
                        anonymousTypes = false,
                        localFunctions = false,
                        recordClasses = false,
                        recordStructs = false,
                        usePrimaryConstructorSyntax = false,
                        usePrimaryConstructorSyntaxForNonRecordTypes = false,
                        automaticProperties = false,
                        getterOnlyAutomaticProperties = false,
                        automaticEvents = false,
                        asyncAwait = false,
                        yieldReturn = false,
                    },
                    counts = new { exports = results.Count, failures },
                    exports = results,
                },
                JsonOptions
            ) + Environment.NewLine
        );
        Console.WriteLine(
            JsonSerializer.Serialize(
                new
                {
                    report = reportPath,
                    exports = results.Count,
                    failures,
                },
                JsonOptions
            )
        );
        return failures == 0 ? 0 : 2;
    }

    private static int MapRewritten(Dictionary<string, List<string>> options, string root, string allowed)
    {
        string input = ResolveExisting(Required(options, "map-rewritten-dir"));
        string manifest = ResolveOutput(Required(options, "mapping-manifest"));
        RequireInside(input, allowed);
        RequireInside(manifest, allowed);
        if (File.Exists(manifest))
            throw new InvalidOperationException("Refusing to replace an existing mapping manifest.");
        var requested = options.TryGetValue("assembly", out var selections)
            ? selections.SelectMany(v => v.Split(',')).ToHashSet(StringComparer.OrdinalIgnoreCase)
            : null;
        var resolver = new DefaultAssemblyResolver();
        resolver.AddSearchDirectory(input);
        if (options.TryGetValue("input-dir", out var dependencies))
            resolver.AddSearchDirectory(ResolveExisting(dependencies.Single()));
        var reports = new List<object>();
        foreach (
            var file in Directory
                .GetFiles(input)
                .Where(p => p.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) || Path.GetFileName(p) == "__Generated")
                .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase)
        )
        {
            if (
                Path.GetFileName(file) == "Il2CppDummyDll.dll"
                || (
                    requested != null
                    && !requested.Contains(Path.GetFileName(file))
                    && !requested.Contains(Path.GetFileNameWithoutExtension(file))
                )
            )
                continue;
            using var assembly = AssemblyDefinition.ReadAssembly(
                file,
                new ReaderParameters
                {
                    AssemblyResolver = resolver,
                    InMemory = true,
                    ReadingMode = ReadingMode.Immediate,
                    ReadSymbols = false,
                }
            );
            var methods = new Dictionary<string, string>(StringComparer.Ordinal);
            var types = new Dictionary<string, string>(StringComparer.Ordinal);
            var nativeTypes = new Dictionary<string, string>(StringComparer.Ordinal);
            int declarations = 0;
            foreach (var type in AllTypes(assembly.MainModule.Types))
            {
                types.Add(type.FullName, Token(type.MetadataToken));
                string nativeTypeToken = AttributeValue(type.CustomAttributes, "TokenAttribute", "Token");
                if (nativeTypeToken != null)
                    nativeTypes[type.FullName] = nativeTypeToken;
                foreach (var method in type.Methods)
                {
                    if (
                        method.IsAbstract
                        || method.IsPInvokeImpl
                        || method.IsInternalCall
                        || method.IsRuntime
                        || method.IsNative
                        || method.IsUnmanaged
                    )
                    {
                        declarations++;
                        continue;
                    }
                    string marker = VerifyMarker(method);
                    const string prefix = "UNRECOVERED IL2CPP BODY dummyToken=";
                    if (!marker.StartsWith(prefix, StringComparison.Ordinal) || marker.Length < prefix.Length + 10)
                        throw new InvalidDataException("Marker lacks original dummy token: " + method.FullName);
                    string original = marker.Substring(prefix.Length, 10);
                    if (
                        !uint.TryParse(
                            original.Substring(2),
                            System.Globalization.NumberStyles.HexNumber,
                            System.Globalization.CultureInfo.InvariantCulture,
                            out _
                        ) || !original.StartsWith("0x", StringComparison.Ordinal)
                    )
                        throw new InvalidDataException("Marker has invalid original dummy token: " + method.FullName);
                    if (!methods.TryAdd(original, Token(method.MetadataToken)))
                        throw new InvalidDataException("Duplicate original dummy method token: " + original);
                }
            }
            reports.Add(
                new
                {
                    name = assembly.Name.Name,
                    rewritten = Fingerprint(file),
                    counts = new
                    {
                        types = types.Count,
                        mappedConcreteBodies = methods.Count,
                        preservedDeclarations = declarations,
                    },
                    methodTokenMap = methods,
                    rewrittenTypeTokenByFullName = types,
                    originalNativeTypeTokenByFullName = nativeTypes,
                }
            );
        }
        if (reports.Count == 0)
            throw new InvalidOperationException("No rewritten original assemblies were selected.");
        Directory.CreateDirectory(Path.GetDirectoryName(manifest));
        File.WriteAllText(
            manifest,
            JsonSerializer.Serialize(
                new
                {
                    schemaVersion = 1,
                    generatedAtUtc = DateTimeOffset.UtcNow,
                    scope = "Read-only Cecil verification of rewritten assemblies and original-dummy to rewritten MethodDef token mapping.",
                    projectRoot = root,
                    rewrittenDirectory = input,
                    tool = Fingerprint(Assembly.GetExecutingAssembly().Location),
                    assemblies = reports,
                },
                JsonOptions
            ) + Environment.NewLine
        );
        Console.WriteLine(JsonSerializer.Serialize(new { mappingManifest = manifest, assemblies = reports.Count }, JsonOptions));
        return 0;
    }

    private static object Rewrite(string input, string output, IAssemblyResolver resolver)
    {
        string destination = Path.Combine(output, Path.GetFileName(input));
        if (Path.GetFileName(input) == "Il2CppDummyDll.dll")
        {
            File.Copy(input, destination);
            return new
            {
                role = "metadata-helper",
                input = Fingerprint(input),
                rewritten = Fingerprint(destination),
            };
        }
        using var assembly = AssemblyDefinition.ReadAssembly(
            input,
            new ReaderParameters
            {
                AssemblyResolver = resolver,
                InMemory = true,
                ReadingMode = ReadingMode.Immediate,
                ReadSymbols = false,
            }
        );
        var module = assembly.MainModule;
        var types = AllTypes(module.Types).ToList();
        var typeManifest = types
            .Select(type => new
            {
                fullName = type.FullName,
                ilspyTypeName = type.FullName.Replace('/', '+'),
                @namespace = type.Namespace,
                name = type.Name,
                originalDummyToken = Token(type.MetadataToken),
                originalToken = AttributeValue(type.CustomAttributes, "TokenAttribute", "Token") ?? Token(type.MetadataToken),
                declaringType = type.DeclaringType?.FullName,
                methodCount = type.Methods.Count,
                fieldCount = type.Fields.Count,
                propertyCount = type.Properties.Count,
                eventCount = type.Events.Count,
                isAbstract = type.IsAbstract,
                isInterface = type.IsInterface,
                isEnum = type.IsEnum,
            })
            .ToList();
        var methods = new List<object>();
        var skipped = new Dictionary<string, int>();
        int changed = 0;
        var exception = new TypeReference("System", "NotImplementedException", module, module.TypeSystem.CoreLibrary, false);
        var exceptionCtor = new MethodReference(".ctor", module.TypeSystem.Void, exception) { HasThis = true };
        exceptionCtor.Parameters.Add(new ParameterDefinition(module.TypeSystem.String));
        foreach (var type in types)
        foreach (var method in type.Methods)
        {
            string originalToken = AttributeValue(method.CustomAttributes, "TokenAttribute", "Token") ?? Token(method.MetadataToken);
            string rva = AttributeValue(method.CustomAttributes, "AddressAttribute", "RVA");
            string offset = AttributeValue(method.CustomAttributes, "AddressAttribute", "Offset");
            string va = AttributeValue(method.CustomAttributes, "AddressAttribute", "VA");
            string skip =
                method.IsAbstract ? "abstract-or-interface"
                : method.IsPInvokeImpl ? "pinvoke"
                : method.IsInternalCall ? "internal-call"
                : method.IsRuntime ? "runtime-or-delegate"
                : method.IsNative ? "native-declaration"
                : method.IsUnmanaged ? "unmanaged-declaration"
                : null;
            bool hadBody = method.HasBody;
            string marker =
                "UNRECOVERED IL2CPP BODY dummyToken="
                + Token(method.MetadataToken)
                + " token="
                + originalToken
                + " RVA="
                + (rva ?? "unavailable");
            if (skip == null)
            {
                method.Body = new Mono.Cecil.Cil.MethodBody(method) { InitLocals = false, MaxStackSize = 1 };
                var il = method.Body.GetILProcessor();
                il.Append(il.Create(OpCodes.Ldstr, marker));
                il.Append(il.Create(OpCodes.Newobj, exceptionCtor));
                il.Append(il.Create(OpCodes.Throw));
                changed++;
            }
            else
            {
                skipped.TryGetValue(skip, out int count);
                skipped[skip] = count + 1;
            }
            methods.Add(
                new
                {
                    declaringType = type.FullName,
                    method = method.FullName,
                    originalDummyToken = Token(method.MetadataToken),
                    originalToken,
                    originalRva = rva,
                    originalOffset = offset,
                    originalVa = va,
                    originalHadBody = hadBody,
                    status = skip == null ? "unrecovered-explicit-throw" : "declaration-preserved",
                    exclusionReason = skip,
                    marker = skip == null ? marker : null,
                }
            );
        }
        long estimatedUserStringHeapBytes = EstimateUserStringHeap(types);
        if (estimatedUserStringHeapBytes >= 0x1000000)
            throw new InvalidDataException(
                "Explicit marker #US heap would exceed 24-bit ldstr token addressing: "
                    + estimatedUserStringHeapBytes
                    + " bytes. No output assembly was written."
            );
        assembly.Write(destination, new WriterParameters { WriteSymbols = false });
        int verifiedMarkers = VerifyRewritten(destination, resolver);
        if (verifiedMarkers != changed)
            throw new InvalidDataException("Read-back explicit body marker count differs from the rewrite count.");
        return new
        {
            role = "original-image",
            name = assembly.Name.Name,
            fullName = assembly.Name.FullName,
            input = Fingerprint(input),
            rewritten = Fingerprint(destination),
            counts = new
            {
                types = types.Count,
                fields = types.Sum(t => t.Fields.Count),
                methods = types.Sum(t => t.Methods.Count),
                properties = types.Sum(t => t.Properties.Count),
                events = types.Sum(t => t.Events.Count),
                rewrittenBodies = changed,
                preservedDeclarations = methods.Count - changed,
                verifiedMarkerBodies = verifiedMarkers,
                estimatedUserStringHeapBytes,
            },
            preservedReasons = skipped,
            types = typeManifest,
            methods,
        };
    }

    private static long EstimateUserStringHeap(IEnumerable<TypeDefinition> types)
    {
        var strings = new HashSet<string>(StringComparer.Ordinal);
        foreach (var type in types)
        foreach (var method in type.Methods)
            if (method.HasBody)
                foreach (var instruction in method.Body.Instructions)
                    if (instruction.OpCode == OpCodes.Ldstr && instruction.Operand is string value)
                        strings.Add(value);
        long bytes = 1; // Reserved zero entry.
        foreach (var value in strings)
        {
            long payload = value.Length * 2L + 1; // UTF-16 plus terminal flag.
            long prefix =
                payload <= 0x7F ? 1
                : payload <= 0x3FFF ? 2
                : 4;
            bytes += prefix + payload;
        }
        return bytes;
    }

    private static int VerifyRewritten(string path, IAssemblyResolver resolver)
    {
        using var rewritten = AssemblyDefinition.ReadAssembly(
            path,
            new ReaderParameters
            {
                AssemblyResolver = resolver,
                InMemory = true,
                ReadingMode = ReadingMode.Immediate,
                ReadSymbols = false,
            }
        );
        int marked = 0;
        foreach (var type in AllTypes(rewritten.MainModule.Types))
        foreach (var method in type.Methods)
        {
            if (
                method.IsAbstract
                || method.IsPInvokeImpl
                || method.IsInternalCall
                || method.IsRuntime
                || method.IsNative
                || method.IsUnmanaged
            )
                continue;
            VerifyMarker(method);
            marked++;
        }
        return marked;
    }

    private static string VerifyMarker(MethodDefinition method)
    {
        if (!method.HasBody)
            throw new InvalidDataException(
                "A concrete managed declaration still lacks an explicit unrecovered body: "
                    + method.FullName
                    + " "
                    + Token(method.MetadataToken)
            );
        var il = method.Body.Instructions;
        if (
            il.Count != 3
            || il[0].OpCode != OpCodes.Ldstr
            || !(il[0].Operand is string marker)
            || !marker.StartsWith("UNRECOVERED IL2CPP BODY ", StringComparison.Ordinal)
            || il[1].OpCode != OpCodes.Newobj
            || il[2].OpCode != OpCodes.Throw
            || !(il[1].Operand is MethodReference ctor)
            || ctor.DeclaringType.FullName != "System.NotImplementedException"
        )
            throw new InvalidDataException(
                "A concrete managed declaration does not contain exactly the expected marker/exception/throw: "
                    + method.FullName
                    + " "
                    + Token(method.MetadataToken)
                    + " attributes="
                    + method.Attributes
                    + " implAttributes="
                    + method.ImplAttributes
                    + " IL=["
                    + string.Join("; ", il.Select(i => i.ToString()))
                    + "]"
            );
        return marker;
    }

    private static IEnumerable<TypeDefinition> AllTypes(IEnumerable<TypeDefinition> types)
    {
        foreach (var type in types)
        {
            yield return type;
            foreach (var nested in AllTypes(type.NestedTypes))
                yield return nested;
        }
    }

    private static string AttributeValue(IEnumerable<CustomAttribute> attributes, string typeName, string field)
    {
        foreach (var attribute in attributes)
        {
            if (attribute.AttributeType.Namespace != "Il2CppDummyDll" || attribute.AttributeType.Name != typeName)
                continue;
            foreach (var value in attribute.Fields)
                if (value.Name == field)
                    return value.Argument.Value?.ToString();
            foreach (var value in attribute.Properties)
                if (value.Name == field)
                    return value.Argument.Value?.ToString();
        }
        return null;
    }

    private static string Token(MetadataToken token) => "0x" + token.ToUInt32().ToString("X8");

    private static object Fingerprint(string path) =>
        new
        {
            path = Path.GetFullPath(path),
            size = new FileInfo(path).Length,
            sha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant(),
        };

    private static Dictionary<string, List<string>> Parse(string[] args)
    {
        var result = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        for (int i = 0; i < args.Length; i += 2)
        {
            if (!args[i].StartsWith("--", StringComparison.Ordinal) || i + 1 == args.Length)
                throw new ArgumentException("Arguments must be --name value pairs.");
            string name = args[i].Substring(2);
            if (
                name != "input-dir"
                && name != "output-dir"
                && name != "manifest"
                && name != "assembly"
                && name != "project-root"
                && name != "map-rewritten-dir"
                && name != "mapping-manifest"
                && name != "batch-export-request"
            )
                throw new ArgumentException("Unknown argument: " + args[i]);
            if (!result.TryGetValue(name, out var values))
                result[name] = values = new List<string>();
            values.Add(args[i + 1]);
        }
        return result;
    }

    private static string Required(Dictionary<string, List<string>> options, string name) =>
        options.TryGetValue(name, out var values) && values.Count == 1
            ? values[0]
            : throw new ArgumentException("Supply --" + name + " exactly once.");

    private static string FindProjectRoot()
    {
        for (var directory = new DirectoryInfo(Directory.GetCurrentDirectory()); directory != null; directory = directory.Parent)
            if (
                Directory.Exists(Path.Combine(directory.FullName, "tools"))
                && Directory.Exists(Path.Combine(directory.FullName, "evidence"))
                && File.Exists(Path.Combine(directory.FullName, "README.md"))
            )
                return directory.FullName;
        throw new DirectoryNotFoundException("Run within the GameAssembly project or supply --project-root.");
    }

    private static bool IsInside(string path, string root) =>
        path.Equals(root, StringComparison.OrdinalIgnoreCase)
        || path.StartsWith(root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);

    private static void RequireInside(string path, string root)
    {
        if (!IsInside(path, root) || path.Equals(root, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Outputs must resolve beneath this GameAssembly project's out directory.");
    }

    private static string ResolveExisting(string path)
    {
        string full = Path.GetFullPath(path);
        if (!Directory.Exists(full) && !File.Exists(full))
            throw new FileNotFoundException("Input path does not exist.", full);
        return ResolveOutput(full);
    }

    private static string ResolveOutput(string path)
    {
        string full = Path.GetFullPath(path);
        string root = Path.GetPathRoot(full);
        string current = root;
        foreach (string component in full.Substring(root.Length).Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries))
        {
            current = Path.Combine(current, component);
            FileSystemInfo entry = Directory.Exists(current) ? new DirectoryInfo(current) : new FileInfo(current);
            if (entry.Exists && entry.LinkTarget != null)
                current = entry.ResolveLinkTarget(true)?.FullName ?? throw new IOException("Cannot resolve path link.");
        }
        return Path.GetFullPath(current);
    }
}
