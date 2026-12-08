// Native-backed managed reconstruction; external NativeArray allocation/copy/disposal remains a dependency.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using Unity.Collections;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003ED")]
internal static class NativeArrayUtils
{
    [Token(Token = "0x6001A7C")]
    [Address(RVA = "0x4A8E950", Offset = "0x4A8D350", VA = "0x184A8E950")]
    public static int NextCapacity(int current, int required, int minCapacity = 16)
    {
        // Reimplemented token=0x06001A7C; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        int capacity = current > minCapacity ? current : minCapacity;
        while (capacity < required)
        {
            capacity = unchecked(capacity * 2);
        }
        return capacity;
    }

    [Token(Token = "0x6001A7D")]
    public static void EnsureCapacity<T>(
        ref NativeArray<T> array,
        int required,
        Allocator allocator,
        [MetadataOffset(Offset = "0x1C378F")] NativeArrayOptions options = NativeArrayOptions.UninitializedMemory
    )
        where T : struct
    {
        // Reimplemented token=0x06001A7D; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        if (array.IsCreated && array.Length >= required)
        {
            return;
        }
        Resize(ref array, required, array.IsCreated ? array.Length : 0, allocator, options);
    }

    [Token(Token = "0x6001A7E")]
    public static void Resize<T>(
        ref NativeArray<T> array,
        int capacity,
        int copyCount,
        Allocator allocator,
        [MetadataOffset(Offset = "0x1C3790")] NativeArrayOptions options = NativeArrayOptions.UninitializedMemory
    )
        where T : struct
    {
        // Reimplemented token=0x06001A7E; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        NativeArray<T> replacement = new NativeArray<T>(capacity, allocator, options);
        if (array.IsCreated)
        {
            if (copyCount > 0)
            {
                int count = Math.Min(Math.Min(copyCount, array.Length), replacement.Length);
                NativeArray<T>.Copy(array, replacement, count);
            }
            array.Dispose();
        }
        array = replacement;
    }

    [Token(Token = "0x6001A7F")]
    public static void Dispose<T>(ref NativeArray<T> array)
        where T : struct
    {
        // Reimplemented token=0x06001A7F; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        if (array.IsCreated)
        {
            array.Dispose();
        }
        array = default;
    }
}
