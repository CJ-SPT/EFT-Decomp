// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000ED5")]
[ExecuteInEditMode]
public class DisablerCullingObject : DisablerCullingObjectBase
{
    [Serializable]
    [Token(Token = "0x2000ED6")]
    public class ComponentState
    {
        [Token(Token = "0x4005C31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Component component;

        [Token(Token = "0x4005C32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool isEnabled;

        [Token(Token = "0x60064E1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ComponentState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064E1 token=0x60064E1 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000ED7")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4005C33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Comparison<Component> _003C0_003E__Comparison;
    }

    [Token(Token = "0x4005C19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    protected List<Component> _componentsToTurnOff;

    [Token(Token = "0x4005C1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    protected List<Component> _compsToTurnOffWhoIgnoreInversedColliders;

    [Token(Token = "0x4005C1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [HideInInspector]
    [SerializeField]
    private List<ComponentState> _componentsToTurnOffDefaultState;

    [Token(Token = "0x4005C1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    protected List<GameObject> _gameObjectsToTurnOff;

    [Token(Token = "0x4005C1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    protected Bounds _componentsBounds;

    [Token(Token = "0x4005C1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    public bool AllowLootCulling;

    [Token(Token = "0x4005C1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    [Header("Performance:")]
    [SerializeField]
    private int _componentsSwitchPerFrameOnEnable;

    [Token(Token = "0x4005C20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private int _objectsSwitchPerFrameOnEnable;

    [Token(Token = "0x4005C21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
    [SerializeField]
    private int _componentsSwitchPerFrameOnDisable;

    [Token(Token = "0x4005C22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private int _objectsSwitchPerFrameOnDisable;

    [Token(Token = "0x4005C23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    [HideInInspector]
    public bool ExcludeLowPolyColliderLayer;

    [Token(Token = "0x4005C24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA5")]
    [HideInInspector]
    public bool ExcludeDefaultLayerWithCollider;

    [Token(Token = "0x4005C25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA6")]
    [HideInInspector]
    public bool ExcludeBallisticCollider;

    [Token(Token = "0x4005C26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA7")]
    [HideInInspector]
    public bool IncludeInactive;

    [Token(Token = "0x4005C27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [Header("View:")]
    public Color GizmosColor;

    [Token(Token = "0x4005C28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    public Color GizmosInverseColor;

    [Token(Token = "0x4005C29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Color _unselectedGizmosColor;

    [Token(Token = "0x4005C2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private Stopwatch _stopwatch;

    [Token(Token = "0x4005C2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private IEnumerator _setComponentsEnabledWorker;

    [Token(Token = "0x4005C2C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private IEnumerator _setComponentsEnabledWorker2;

    [Token(Token = "0x4005C2D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static Dictionary<Renderer, Bounds> _cachedComponents;

    [Token(Token = "0x4005C2E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private bool _lockState;

    [Token(Token = "0x4005C2F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static Type[] _sortOrder;

    [Token(Token = "0x4005C30")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static Dictionary<Renderer, Bounds> _boundsCacheTemp;

    [Token(Token = "0x17000F8F")]
    public int ComponentsSwitchPerFrameOnEnable
    {
        [Token(Token = "0x60064C9")]
        [Address(RVA = "0x13E9B80", Offset = "0x13E8580", VA = "0x1813E9B80")]
        get
        {
            // Reimplemented token=0x060064C9 nativeRVA=0x13E9B80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._componentsSwitchPerFrameOnEnable;
        }
        [Token(Token = "0x60064CA")]
        [Address(RVA = "0x13EA870", Offset = "0x13E9270", VA = "0x1813EA870")]
        set
        {
            // Reimplemented token=0x060064CA nativeRVA=0x13EA870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._componentsSwitchPerFrameOnEnable = value;
        }
    }

    [Token(Token = "0x17000F90")]
    public int ComponentsSwitchPerFrameOnDisable
    {
        [Token(Token = "0x60064CB")]
        [Address(RVA = "0x906230", Offset = "0x904C30", VA = "0x180906230")]
        get
        {
            // Reimplemented token=0x060064CB nativeRVA=0x906230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._componentsSwitchPerFrameOnDisable;
        }
        [Token(Token = "0x60064CC")]
        [Address(RVA = "0x2086140", Offset = "0x2084B40", VA = "0x182086140")]
        set
        {
            // Reimplemented token=0x060064CC nativeRVA=0x2086140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._componentsSwitchPerFrameOnDisable = value;
        }
    }

    [Token(Token = "0x17000F91")]
    public List<Component> ComponentsToTurnOff
    {
        [Token(Token = "0x60064CD")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x060064CD nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._componentsToTurnOff;
        }
    }

    [Token(Token = "0x60064CE")]
    [Address(RVA = "0x2086150", Offset = "0x2084B50", VA = "0x182086150")]
    public static void NullClean(List<Component> componentsToTurnOff, List<GameObject> gameObjectsToTurnOff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064CE token=0x60064CE RVA=0x2086150");
    }

    [Token(Token = "0x60064CF")]
    [Address(RVA = "0x2086420", Offset = "0x2084E20", VA = "0x182086420", Slot = "19")]
    public virtual void NullClean()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064CF token=0x60064CF RVA=0x2086420");
    }

    [Token(Token = "0x60064D0")]
    [Address(RVA = "0x2086490", Offset = "0x2084E90", VA = "0x182086490", Slot = "12")]
    public override void PrepareCullingObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064D0 token=0x60064D0 RVA=0x2086490");
    }

    [Token(Token = "0x60064D1")]
    [Address(RVA = "0x2086990", Offset = "0x2085390", VA = "0x182086990", Slot = "6")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064D1 token=0x60064D1 RVA=0x2086990");
    }

    [Token(Token = "0x60064D2")]
    [Address(RVA = "0x20869A0", Offset = "0x20853A0", VA = "0x1820869A0")]
    private void CalculateComponentsBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064D2 token=0x60064D2 RVA=0x20869A0");
    }

    [Token(Token = "0x60064D3")]
    [Address(RVA = "0x2086BE0", Offset = "0x20855E0", VA = "0x182086BE0", Slot = "13")]
    protected override void SetComponentsEnabled(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064D3 token=0x60064D3 RVA=0x2086BE0");
    }

    [Token(Token = "0x60064D4")]
    [Address(RVA = "0x2086D20", Offset = "0x2085720", VA = "0x182086D20")]
    public void ForceEnable(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064D4 token=0x60064D4 RVA=0x2086D20");
    }

    [Token(Token = "0x60064D5")]
    [Address(RVA = "0xD7C1A0", Offset = "0xD7ABA0", VA = "0x180D7C1A0")]
    public void ForceUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064D5 token=0x60064D5 RVA=0xD7C1A0");
    }

    [Token(Token = "0x60064D6")]
    [Address(RVA = "0x2086D60", Offset = "0x2085760", VA = "0x182086D60")]
    public void LockState(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064D6 token=0x60064D6 RVA=0x2086D60");
    }

    [Token(Token = "0x60064D7")]
    [Address(RVA = "0x2086D70", Offset = "0x2085770", VA = "0x182086D70", Slot = "7")]
    public override void ManualUpdate(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064D7 token=0x60064D7 RVA=0x2086D70");
    }

    [Token(Token = "0x60064D8")]
    public void RegisterComponents<T>(IEnumerable<T> components, bool ignoreInverseColliders = false)
        where T : Component
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064D8 token=0x60064D8 RVA=unavailable");
    }

    [Token(Token = "0x60064D9")]
    public void UnregisterComponents<T>(IEnumerable<T> components, bool ignoreInverseColliders = false)
        where T : Component
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064D9 token=0x60064D9 RVA=unavailable");
    }

    [Token(Token = "0x60064DA")]
    [Address(RVA = "0x2086E80", Offset = "0x2085880", VA = "0x182086E80")]
    public static void SortComponentsToTurnOff(List<Component> componentsToTurnOff, [Optional] Dictionary<Renderer, Bounds> cache)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064DA token=0x60064DA RVA=0x2086E80");
    }

    [Token(Token = "0x60064DB")]
    [Address(RVA = "0x2087150", Offset = "0x2085B50", VA = "0x182087150")]
    private static int GetComponentSortIndex(Component component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064DB token=0x60064DB RVA=0x2087150");
    }

    [Token(Token = "0x60064DC")]
    [Address(RVA = "0x2087290", Offset = "0x2085C90", VA = "0x182087290")]
    private static int Comparison(Component x, Component y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064DC token=0x60064DC RVA=0x2087290");
    }

    [Token(Token = "0x60064DD")]
    [Address(RVA = "0x2087710", Offset = "0x2086110", VA = "0x182087710")]
    public void SortComponentsToTurnOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064DD token=0x60064DD RVA=0x2087710");
    }

    [Token(Token = "0x60064DE")]
    [Address(RVA = "0x12B6FA0", Offset = "0x12B59A0", VA = "0x1812B6FA0")]
    public Bounds GetBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064DE token=0x60064DE RVA=0x12B6FA0");
    }

    [Token(Token = "0x60064DF")]
    [Address(RVA = "0x2087780", Offset = "0x2086180", VA = "0x182087780")]
    public DisablerCullingObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064DF token=0x60064DF RVA=0x2087780");
    }

    [Token(Token = "0x60064E0")]
    [Address(RVA = "0x20879A0", Offset = "0x20863A0", VA = "0x1820879A0")]
    static DisablerCullingObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064E0 token=0x60064E0 RVA=0x20879A0");
    }
}
