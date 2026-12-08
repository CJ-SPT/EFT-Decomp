// RECOVERED GAME SOURCE. Original native-backed image-effect and profiler orchestration.
// Evidence: evidence/renderstack-image-effects-recovery.json.
// Original Token/Address/FieldOffset attributes and reviewed leaf comments are retained.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Unity.Profiling;

namespace RenderStackStructure.Utils;

[Token(Token = "0x20002C1")]
public static class ProfilerMarkers
{
    [Token(Token = "0x4001267")]
    [FieldOffset(Offset = "0x0")]
    // Reimplemented token=0x06001293; implicit field initializer preserves BeforeFieldInit.
    // Evidence: evidence/renderstack-image-effects-recovery.json.
    private static readonly Dictionary<Type, (string Name, ProfilerMarker Marker)> Markers =
        new Dictionary<Type, (string Name, ProfilerMarker Marker)>();

    [Token(Token = "0x6001292")]
    [Address(RVA = "0x4B76580", Offset = "0x4B74F80", VA = "0x184B76580")]
    public static (string, ProfilerMarker) Get(Type type)
    {
        // Reimplemented token=0x06001292; native variants in evidence/renderstack-image-effects-native.json.
        // Evidence: evidence/renderstack-image-effects-recovery.json.
        if (!Markers.TryGetValue(type, out (string Name, ProfilerMarker Marker) result))
        {
            string name = "[rs] " + type.FullName;
            result = (name, new ProfilerMarker(name));
            Markers.Add(type, result);
        }
        return result;
    }
}
