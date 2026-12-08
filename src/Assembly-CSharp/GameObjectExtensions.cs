// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20000DC")]
public static class GameObjectExtensions
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20000DD")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x40005C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public List<Transform> objectsChildren;

        [Token(Token = "0x40005CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public Action<Transform> onTick;
    }

    [Token(Token = "0x20000DE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x40005CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string part;

        [Token(Token = "0x40005CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Func<GameObject, bool> _003C_003E9__0;

        [Token(Token = "0x60005A1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005A1 token=0x60005A1 RVA=0x6C2000");
        }

        [Token(Token = "0x60005A2")]
        [Address(RVA = "0x1507A10", Offset = "0x1506410", VA = "0x181507A10")]
        internal bool _003CFindObjectByFullPath_003Eb__0(GameObject o)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005A2 token=0x60005A2 RVA=0x1507A10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20000DF")]
    [CompilerGenerated]
    private struct _003CSetHierarchyActiveAsync_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x40005CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40005CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40005CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action<Transform> onTick;

        [Token(Token = "0x40005D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public GameObject @object;

        [Token(Token = "0x40005D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float delay;

        [Token(Token = "0x40005D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private _003C_003Ec__DisplayClass15_0 _003C_003E8__1;

        [Token(Token = "0x40005D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private float _003CstartTime_003E5__2;

        [Token(Token = "0x40005D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        private float _003CendTime_003E5__3;

        [Token(Token = "0x40005D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private int _003CpreviousIndex_003E5__4;

        [Token(Token = "0x40005D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x60005A3")]
        [Address(RVA = "0x16F9FE0", Offset = "0x16F89E0", VA = "0x1816F9FE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005A3 token=0x60005A3 RVA=0x16F9FE0");
        }

        [Token(Token = "0x60005A4")]
        [Address(RVA = "0x16FA770", Offset = "0x16F9170", VA = "0x1816FA770", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005A4 token=0x60005A4 RVA=0x16FA770");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20000E0")]
    [CompilerGenerated]
    private struct _003CSmartEnableAsync_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x40005D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40005D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40005D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GameObject @object;

        [Token(Token = "0x40005DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float delay;

        [Token(Token = "0x40005DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action<Transform> onTick;

        [Token(Token = "0x40005DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60005A5")]
        [Address(RVA = "0x16FA7D0", Offset = "0x16F91D0", VA = "0x1816FA7D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005A5 token=0x60005A5 RVA=0x16FA7D0");
        }

        [Token(Token = "0x60005A6")]
        [Address(RVA = "0x16FAAB0", Offset = "0x16F94B0", VA = "0x1816FAAB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005A6 token=0x60005A6 RVA=0x16FAAB0");
        }
    }

    [Token(Token = "0x6000583")]
    [Address(RVA = "0x16F7C70", Offset = "0x16F6670", VA = "0x1816F7C70")]
    public static GameObject InstantiatePrefab(this Transform parent, GameObject prefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000583 token=0x6000583 RVA=0x16F7C70");
    }

    [Token(Token = "0x6000584")]
    public static T InstantiatePrefab<T>(this Transform parent, GameObject prefab)
        where T : MonoBehaviour
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000584 token=0x6000584 RVA=unavailable");
    }

    [Token(Token = "0x6000585")]
    public static T InstantiatePrefab<T>(this GameObject parent, GameObject prefab)
        where T : MonoBehaviour
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000585 token=0x6000585 RVA=unavailable");
    }

    [Token(Token = "0x6000586")]
    [Address(RVA = "0x16F7D10", Offset = "0x16F6710", VA = "0x1816F7D10")]
    private static void DestroyAllChildren(this Transform parent, bool onlyActive = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000586 token=0x6000586 RVA=0x16F7D10");
    }

    [Token(Token = "0x6000587")]
    [Address(RVA = "0x16F7F60", Offset = "0x16F6960", VA = "0x1816F7F60")]
    public static void DestroyAllChildren(this GameObject parent, bool onlyActive = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000587 token=0x6000587 RVA=0x16F7F60");
    }

    [Token(Token = "0x6000588")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public static void ParentFake(this Transform child, Transform parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000588 token=0x6000588 RVA=0x6C2000");
    }

    [Token(Token = "0x6000589")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public static void PreventMaterialChangeInEditor(this Renderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000589 token=0x6000589 RVA=0x6C2000");
    }

    [Token(Token = "0x600058A")]
    [Address(RVA = "0xCE87D0", Offset = "0xCE71D0", VA = "0x180CE87D0")]
    public static Material CopyToPreventMaterialChangeInEditor(this Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600058A token=0x600058A RVA=0xCE87D0");
    }

    [Token(Token = "0x600058B")]
    [Address(RVA = "0x16F7F90", Offset = "0x16F6990", VA = "0x1816F7F90")]
    public static void SmartEnable(this GameObject @object)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600058B token=0x600058B RVA=0x16F7F90");
    }

    [Token(Token = "0x600058C")]
    [Address(RVA = "0x16F7FC0", Offset = "0x16F69C0", VA = "0x1816F7FC0")]
    public static void SmartEnableWithoutHierarchy(this GameObject @object)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600058C token=0x600058C RVA=0x16F7FC0");
    }

    [Token(Token = "0x600058D")]
    [Address(RVA = "0x16F7FF0", Offset = "0x16F69F0", VA = "0x1816F7FF0")]
    [AsyncStateMachine(typeof(_003CSmartEnableAsync_003Ed__10))]
    public static Task SmartEnableAsync(this GameObject @object, float delay, [Optional] Action<Transform> onTick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600058D token=0x600058D RVA=0x16F7FF0");
    }

    [Token(Token = "0x600058E")]
    [Address(RVA = "0x16F8220", Offset = "0x16F6C20", VA = "0x1816F8220")]
    public static void SmartDisable(this GameObject @object)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600058E token=0x600058E RVA=0x16F8220");
    }

    [Token(Token = "0x600058F")]
    [Address(RVA = "0x16F8250", Offset = "0x16F6C50", VA = "0x1816F8250")]
    public static void SmartDisableWithoutHierarchy(this GameObject @object)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600058F token=0x600058F RVA=0x16F8250");
    }

    [Token(Token = "0x6000590")]
    [Address(RVA = "0x16F8280", Offset = "0x16F6C80", VA = "0x1816F8280")]
    private static void SetFlaresActive(GameObject @object, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000590 token=0x6000590 RVA=0x16F8280");
    }

    [Token(Token = "0x6000591")]
    [Address(RVA = "0x16F83D0", Offset = "0x16F6DD0", VA = "0x1816F83D0")]
    private static void SetHierarchyActive(GameObject @object, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000591 token=0x6000591 RVA=0x16F83D0");
    }

    [Token(Token = "0x6000592")]
    [Address(RVA = "0x16F87B0", Offset = "0x16F71B0", VA = "0x1816F87B0")]
    [AsyncStateMachine(typeof(_003CSetHierarchyActiveAsync_003Ed__15))]
    private static Task SetHierarchyActiveAsync(float delay, GameObject @object, Action<Transform> onTick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000592 token=0x6000592 RVA=0x16F87B0");
    }

    [Token(Token = "0x6000593")]
    public static T GetOrAddComponent<T>(this GameObject gameObject)
        where T : Component
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000593 token=0x6000593 RVA=unavailable");
    }

    [Token(Token = "0x6000594")]
    [Address(RVA = "0x16F89F0", Offset = "0x16F73F0", VA = "0x1816F89F0")]
    public static Component GetOrAddComponent(this GameObject gameObject, Type type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000594 token=0x6000594 RVA=0x16F89F0");
    }

    [Token(Token = "0x6000595")]
    public static T GetOrAddComponent<T>(this MonoBehaviour component)
        where T : Component
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000595 token=0x6000595 RVA=unavailable");
    }

    [Token(Token = "0x6000596")]
    [Address(RVA = "0x16F8B00", Offset = "0x16F7500", VA = "0x1816F8B00")]
    public static string GetFullPath(this Transform transform, bool withSceneName = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000596 token=0x6000596 RVA=0x16F8B00");
    }

    [Token(Token = "0x6000597")]
    [Address(RVA = "0x16F8F50", Offset = "0x16F7950", VA = "0x1816F8F50")]
    public static Transform FindObjectByFullPath(string path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000597 token=0x6000597 RVA=0x16F8F50");
    }

    [Token(Token = "0x6000598")]
    public static List<T> GetComponentsInChildrenActiveIgnoreFirstLevel<T>(this Transform transform)
        where T : Component
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000598 token=0x6000598 RVA=unavailable");
    }

    [Token(Token = "0x6000599")]
    public static T GetComponentInChildrenActiveIgnoreFirstLevel<T>(this Transform transform)
        where T : Component
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000599 token=0x6000599 RVA=unavailable");
    }

    [Token(Token = "0x600059A")]
    [Address(RVA = "0x16F96D0", Offset = "0x16F80D0", VA = "0x1816F96D0")]
    private static bool IsComponentActiveIgnoreFirstLevel(Component component, Transform firstLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600059A token=0x600059A RVA=0x16F96D0");
    }

    [Token(Token = "0x600059B")]
    public static T AddComponentCopy<T>(this GameObject go, T source)
        where T : Component
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600059B token=0x600059B RVA=unavailable");
    }

    [Token(Token = "0x600059C")]
    [Address(RVA = "0x16F9AD0", Offset = "0x16F84D0", VA = "0x1816F9AD0")]
    public static List<Transform> GetChildren(this Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600059C token=0x600059C RVA=0x16F9AD0");
    }

    [Token(Token = "0x600059D")]
    [Address(RVA = "0x16F9D70", Offset = "0x16F8770", VA = "0x1816F9D70")]
    public static void SetActiveWithCheck(this GameObject go, bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600059D token=0x600059D RVA=0x16F9D70");
    }

    [Token(Token = "0x600059E")]
    public static bool TryGetComponentsInChildren<T>(this GameObject go, bool includeInactive, out T[] components)
        where T : Component
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600059E token=0x600059E RVA=unavailable");
    }

    [Token(Token = "0x600059F")]
    [Address(RVA = "0x16F9E30", Offset = "0x16F8830", VA = "0x1816F9E30")]
    [CompilerGenerated]
    private static void _003CSetHierarchyActiveAsync_003Eg__ImmediateEnable_007C15_0(ref _003C_003Ec__DisplayClass15_0 P_0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600059F token=0x600059F RVA=0x16F9E30");
    }

    [Token(Token = "0x60005A0")]
    [Address(RVA = "0x16F9F60", Offset = "0x16F8960", VA = "0x1816F9F60")]
    [CompilerGenerated]
    private static void _003CSetHierarchyActiveAsync_003Eg__TickChild_007C15_1(Transform transform, ref _003C_003Ec__DisplayClass15_0 P_1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005A0 token=0x60005A0 RVA=0x16F9F60");
    }
}
