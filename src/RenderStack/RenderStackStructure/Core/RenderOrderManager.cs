// REIMPLEMENTED GAME SOURCE. Original render-order bodies and declarations reviewed.
// Evidence: evidence/renderstack-render-order-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003B8")]
public class RenderOrderManager
{
    [Token(Token = "0x40018AD")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<InjectionPoint, OrderedBufferCollection> _map = new();

    [Token(Token = "0x60018E6")]
    [Address(RVA = "0x4A7AE00", Offset = "0x4A79800", VA = "0x184A7AE00")]
    public RenderOrderManager(ICameraHandle camera, RenderOrderProfile orderProfile)
    {
        // Reimplemented token=0x060018E6 nativeRVA=0x4A7AE00.
        // Evidence: evidence/renderstack-render-order-native.json.
        int order = 0;
        foreach (InjectionEventData data in orderProfile.Collections)
        {
            var collection = new OrderedBufferCollection(camera, data, unchecked(order * 100));
            order++;
            foreach (InjectionPoint point in data.Points)
            {
                _map[point] = collection;
            }
        }
    }

    [Token(Token = "0x60018E7")]
    [Address(RVA = "0x4A7B250", Offset = "0x4A79C50", VA = "0x184A7B250")]
    public void Clear()
    {
        // Reimplemented token=0x060018E7 nativeRVA=0x4A7B250.
        // Evidence: evidence/renderstack-render-order-native.json.
        foreach (KeyValuePair<InjectionPoint, OrderedBufferCollection> pair in _map)
        {
            pair.Value.Clear();
        }
        _map.Clear();
    }

    [Token(Token = "0x60018E8")]
    [Address(RVA = "0x4A7B4C0", Offset = "0x4A79EC0", VA = "0x184A7B4C0")]
    public void AddCommandBuffer(InjectionPoint point, CommandBuffer buffer)
    {
        // Reimplemented token=0x060018E8 nativeRVA=0x4A7B4C0.
        // Evidence: evidence/renderstack-render-order-native.json.
        _map[point].AddCommandBuffer(point, buffer);
    }

    [Token(Token = "0x60018E9")]
    [Address(RVA = "0x4A7B540", Offset = "0x4A79F40", VA = "0x184A7B540")]
    public void RemoveCommandBuffer(InjectionPoint point, CommandBuffer buffer)
    {
        // Reimplemented token=0x060018E9 nativeRVA=0x4A7B540.
        // Evidence: evidence/renderstack-render-order-native.json.
        if (_map.TryGetValue(point, out OrderedBufferCollection collection))
        {
            collection.RemoveCommandBuffer(point, buffer);
        }
    }

    [Token(Token = "0x60018EA")]
    [Address(RVA = "0x4A7B5E0", Offset = "0x4A79FE0", VA = "0x184A7B5E0")]
    public int GetOrder(InjectionPoint point)
    {
        // Reimplemented token=0x060018EA nativeRVA=0x4A7B5E0.
        // Evidence: evidence/renderstack-render-order-native.json.
        if (point == null)
        {
            return int.MaxValue;
        }
        OrderedBufferCollection collection = _map[point];
        int weight = collection.GetWeight(point);
        return unchecked(collection.Order + weight);
    }
}
