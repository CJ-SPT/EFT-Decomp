// REIMPLEMENTED GAME SOURCE. Original render-order bodies and declarations reviewed.
// Evidence: evidence/renderstack-render-order-recovery.json; existing leaves retain their separate evidence.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003B4")]
public class OrderedBufferCollection
{
    [Token(Token = "0x20003B5")]
    private class Container : IComparable<Container>
    {
        [Token(Token = "0x40018A6")]
        [FieldOffset(Offset = "0x10")]
        private readonly int _order;

        [Token(Token = "0x40018A7")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private readonly InjectionPoint Point__BackingField;

        [Token(Token = "0x40018A8")]
        [FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private readonly CommandBuffer Buffer__BackingField;

        [Token(Token = "0x17000924")]
        public InjectionPoint Point
        {
            [Token(Token = "0x60018DE")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060018DE nativeRVA=0x765DD0.
                // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
                return this.Point__BackingField;
            }
        }

        [Token(Token = "0x17000925")]
        public CommandBuffer Buffer
        {
            [Token(Token = "0x60018DF")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060018DF nativeRVA=0x710A10.
                // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
                return this.Buffer__BackingField;
            }
        }

        [Token(Token = "0x60018E0")]
        [Address(RVA = "0x4A7AA70", Offset = "0x4A79470", VA = "0x184A7AA70")]
        public Container(InjectionPoint point, CommandBuffer buffer, int order)
        {
            // Reimplemented token=0x060018E0 nativeRVA=0x4A7AA70.
            // Evidence: evidence/renderstack-render-order-native.json.
            Point__BackingField = point;
            Buffer__BackingField = buffer;
            _order = order;
        }

        [Token(Token = "0x60018E1")]
        [Address(RVA = "0x4A7AB30", Offset = "0x4A79530", VA = "0x184A7AB30", Slot = "4")]
        public int CompareTo(Container other)
        {
            // Reimplemented token=0x060018E1 nativeRVA=0x4A7AB30.
            // Evidence: evidence/renderstack-render-order-native.json.
            return other == null ? 1 : _order.CompareTo(other._order);
        }
    }

    [Token(Token = "0x20003B6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x40018A9")]
        [FieldOffset(Offset = "0x10")]
        public InjectionPoint point;

        [Token(Token = "0x40018AA")]
        [FieldOffset(Offset = "0x18")]
        public CommandBuffer buffer;

        [Token(Token = "0x60018E2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            // Reimplemented token=0x060018E2 nativeRVA=0x6C2000.
            // Evidence: evidence/renderstack-render-order-native.json.
        }

        [Token(Token = "0x60018E3")]
        [Address(RVA = "0x4A7AB60", Offset = "0x4A79560", VA = "0x184A7AB60")]
        internal bool _003CRemoveCommandBuffer_003Eb__0(Container container)
        {
            // Reimplemented token=0x060018E3 nativeRVA=0x4A7AB60.
            // Evidence: evidence/renderstack-render-order-native.json.
            return container.Point == point && container.Buffer == buffer;
        }
    }

    [Token(Token = "0x20003B7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x40018AB")]
        [FieldOffset(Offset = "0x10")]
        public InjectionPoint point;

        [Token(Token = "0x40018AC")]
        [FieldOffset(Offset = "0x18")]
        public CommandBuffer buffer;

        [Token(Token = "0x60018E4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            // Reimplemented token=0x060018E4 nativeRVA=0x6C2000.
            // Evidence: evidence/renderstack-render-order-native.json.
        }

        [Token(Token = "0x60018E5")]
        [Address(RVA = "0x4A7ACB0", Offset = "0x4A796B0", VA = "0x184A7ACB0")]
        internal bool _003CAddCommandBuffer_003Eb__0(Container container)
        {
            // Reimplemented token=0x060018E5 nativeRVA=0x4A7ACB0.
            // Evidence: evidence/renderstack-render-order-native.json.
            return container.Point == point && container.Buffer == buffer;
        }
    }

    [Token(Token = "0x40018A1")]
    [FieldOffset(Offset = "0x10")]
    private readonly ICameraHandle _camera;

    [Token(Token = "0x40018A2")]
    [FieldOffset(Offset = "0x18")]
    private readonly CameraEvent _cameraEvent;

    [Token(Token = "0x40018A3")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<InjectionPoint, int> _pointWeights = new();

    [Token(Token = "0x40018A4")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<Container> _containers = new();

    [Token(Token = "0x40018A5")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private int Order__BackingField;

    [Token(Token = "0x17000923")]
    public int Order
    {
        [Token(Token = "0x60018D5")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060018D5 nativeRVA=0x7C63F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Order__BackingField;
        }
        [Token(Token = "0x60018D6")]
        [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060018D6 nativeRVA=0x7C6400.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Order__BackingField = value;
        }
    }

    [Token(Token = "0x60018D7")]
    [Address(RVA = "0x4A79BF0", Offset = "0x4A785F0", VA = "0x184A79BF0")]
    public OrderedBufferCollection(ICameraHandle camera, InjectionEventData data, int order)
    {
        // Reimplemented token=0x060018D7 nativeRVA=0x4A79BF0.
        // Evidence: evidence/renderstack-render-order-native.json.
        Order = order;
        _camera = camera;
        _cameraEvent = data.CameraEvent;
        int weight = 0;
        foreach (InjectionPoint point in data.Points)
        {
            _pointWeights[point] = weight++;
        }
    }

    [Token(Token = "0x60018D8")]
    [Address(RVA = "0x4A79FD0", Offset = "0x4A789D0", VA = "0x184A79FD0")]
    public void AddCommandBuffer(InjectionPoint point, CommandBuffer buffer)
    {
        // Reimplemented token=0x060018D8 nativeRVA=0x4A79FD0.
        // Evidence: evidence/renderstack-render-order-native.json.
        var state = new _003C_003Ec__DisplayClass9_0 { point = point, buffer = buffer };
        _containers.FirstOrDefault(state._003CAddCommandBuffer_003Eb__0);
        RemoveBuffers();
        _containers.Add(new Container(state.point, state.buffer, _pointWeights[state.point]));
        _containers.Sort();
        AddBuffers();
    }

    [Token(Token = "0x60018D9")]
    [Address(RVA = "0x4A7A300", Offset = "0x4A78D00", VA = "0x184A7A300")]
    public void RemoveCommandBuffer(InjectionPoint point, CommandBuffer buffer)
    {
        // Reimplemented token=0x060018D9 nativeRVA=0x4A7A300.
        // Evidence: evidence/renderstack-render-order-native.json.
        var state = new _003C_003Ec__DisplayClass10_0 { point = point, buffer = buffer };
        Container container = _containers.FirstOrDefault(state._003CRemoveCommandBuffer_003Eb__0);
        if (container != null)
        {
            _containers.Remove(container);
            _camera.RemoveCommandBuffer(_cameraEvent, state.buffer);
        }
    }

    [Token(Token = "0x60018DA")]
    [Address(RVA = "0x4A7A4F0", Offset = "0x4A78EF0", VA = "0x184A7A4F0")]
    public void Clear()
    {
        // Reimplemented token=0x060018DA nativeRVA=0x4A7A4F0.
        // Evidence: evidence/renderstack-render-order-native.json.
        RemoveBuffers();
        _pointWeights.Clear();
        _containers.Clear();
    }

    [Token(Token = "0x60018DB")]
    [Address(RVA = "0x4A7A590", Offset = "0x4A78F90", VA = "0x184A7A590")]
    public int GetWeight(InjectionPoint point)
    {
        // Reimplemented token=0x060018DB nativeRVA=0x4A7A590.
        // Evidence: evidence/renderstack-render-order-native.json.
        return _pointWeights[point];
    }

    [Token(Token = "0x60018DC")]
    [Address(RVA = "0x4A7A5F0", Offset = "0x4A78FF0", VA = "0x184A7A5F0")]
    private void RemoveBuffers()
    {
        // Reimplemented token=0x060018DC nativeRVA=0x4A7A5F0.
        // Evidence: evidence/renderstack-render-order-native.json.
        if (_camera == null)
        {
            return;
        }
        foreach (Container container in _containers)
        {
            _camera.RemoveCommandBuffer(_cameraEvent, container.Buffer);
        }
    }

    [Token(Token = "0x60018DD")]
    [Address(RVA = "0x4A7A830", Offset = "0x4A79230", VA = "0x184A7A830")]
    private void AddBuffers()
    {
        // Reimplemented token=0x060018DD nativeRVA=0x4A7A830.
        // Evidence: evidence/renderstack-render-order-native.json.
        if (_camera == null)
        {
            return;
        }
        foreach (Container container in _containers)
        {
            _camera.AddCommandBuffer(_cameraEvent, container.Buffer);
        }
    }
}
