// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace GPUInstancer;

[Token(Token = "0x2001317")]
public static class GPUInstancerAPI
{
    [Token(Token = "0x2001318")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass2_0
    {
        [Token(Token = "0x400744D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Camera camera;

        [Token(Token = "0x6007C11")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C11 token=0x6007C11 RVA=0x6C2000");
        }

        [Token(Token = "0x6007C12")]
        [Address(RVA = "0x228B980", Offset = "0x228A380", VA = "0x18228B980")]
        internal void _003CSetCamera_003Eb__0(GPUInstancerManager m)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C12 token=0x6007C12 RVA=0x228B980");
        }
    }

    [Token(Token = "0x6007BE7")]
    [Address(RVA = "0x228A2E0", Offset = "0x2288CE0", VA = "0x18228A2E0")]
    public static void InitializeGPUInstancer(GPUInstancerManager manager, bool forceNew = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BE7 token=0x6007BE7 RVA=0x228A2E0");
    }

    [Token(Token = "0x6007BE8")]
    [Address(RVA = "0x228A310", Offset = "0x2288D10", VA = "0x18228A310")]
    public static void SetCamera(GPUInstancerManager manager, Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BE8 token=0x6007BE8 RVA=0x228A310");
    }

    [Token(Token = "0x6007BE9")]
    [Address(RVA = "0x228A330", Offset = "0x2288D30", VA = "0x18228A330")]
    public static void SetCamera(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BE9 token=0x6007BE9 RVA=0x228A330");
    }

    [Token(Token = "0x6007BEA")]
    [Address(RVA = "0x228A4B0", Offset = "0x2288EB0", VA = "0x18228A4B0")]
    public static List<GPUInstancerManager> GetActiveManagers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BEA token=0x6007BEA RVA=0x228A4B0");
    }

    [Token(Token = "0x6007BEB")]
    [Address(RVA = "0x228A5C0", Offset = "0x2288FC0", VA = "0x18228A5C0")]
    public static void StartListeningGPUIEvent(GPUInstancerEventType eventType, UnityAction callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BEB token=0x6007BEB RVA=0x228A5C0");
    }

    [Token(Token = "0x6007BEC")]
    [Address(RVA = "0x228A620", Offset = "0x2289020", VA = "0x18228A620")]
    public static void StopListeningGPUIEvent(GPUInstancerEventType eventType, UnityAction callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BEC token=0x6007BEC RVA=0x228A620");
    }

    [Token(Token = "0x6007BED")]
    [Address(RVA = "0x228A780", Offset = "0x2289180", VA = "0x18228A780")]
    public static void SetGlobalPositionOffset(GPUInstancerManager manager, Vector3 offsetPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BED token=0x6007BED RVA=0x228A780");
    }

    [Token(Token = "0x6007BEE")]
    [Address(RVA = "0x228A800", Offset = "0x2289200", VA = "0x18228A800")]
    public static void RemoveInstancesInsideBounds(
        GPUInstancerManager manager,
        Bounds bounds,
        [Optional] [DefaultParameterValue(0f)] float offset,
        [Optional] List<GPUInstancerPrototype> prototypeFilter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BEE token=0x6007BEE RVA=0x228A800");
    }

    [Token(Token = "0x6007BEF")]
    [Address(RVA = "0x228A850", Offset = "0x2289250", VA = "0x18228A850")]
    public static void RemoveInstancesInsideCollider(
        GPUInstancerManager manager,
        Collider collider,
        [Optional] [DefaultParameterValue(0f)] float offset,
        [Optional] List<GPUInstancerPrototype> prototypeFilter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BEF token=0x6007BEF RVA=0x228A850");
    }

    [Token(Token = "0x6007BF0")]
    [Address(RVA = "0x228A880", Offset = "0x2289280", VA = "0x18228A880")]
    public static ComputeBuffer GetTransformDataBuffer(GPUInstancerManager manager, GPUInstancerPrototype prototype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BF0 token=0x6007BF0 RVA=0x228A880");
    }

    [Token(Token = "0x6007BF1")]
    [Address(RVA = "0x228A8B0", Offset = "0x22892B0", VA = "0x18228A8B0")]
    public static void SetLODBias(GPUInstancerManager manager, float newLODBias, [Optional] List<GPUInstancerPrototype> prototypeFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BF1 token=0x6007BF1 RVA=0x228A8B0");
    }

    [Token(Token = "0x6007BF2")]
    [Address(RVA = "0x228A8D0", Offset = "0x22892D0", VA = "0x18228A8D0")]
    public static void ChangeMaterial(
        GPUInstancerManager manager,
        GPUInstancerPrototype prototype,
        Material material,
        int lodLevel = 0,
        int rendererIndex = 0,
        int subMeshIndex = 0
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BF2 token=0x6007BF2 RVA=0x228A8D0");
    }

    [Token(Token = "0x6007BF3")]
    [Address(RVA = "0x228ACC0", Offset = "0x22896C0", VA = "0x18228ACC0")]
    public static void ChangeMesh(
        GPUInstancerManager manager,
        GPUInstancerPrototype prototype,
        Mesh mesh,
        int lodLevel = 0,
        int rendererIndex = 0,
        int subMeshIndex = 0
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BF3 token=0x6007BF3 RVA=0x228ACC0");
    }

    [Token(Token = "0x6007BF4")]
    [Address(RVA = "0x228B130", Offset = "0x2289B30", VA = "0x18228B130")]
    public static void SetInstanceCount(GPUInstancerManager manager, GPUInstancerPrototype prototype, int instanceCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BF4 token=0x6007BF4 RVA=0x228B130");
    }

    [Token(Token = "0x6007BF5")]
    [Address(RVA = "0x228B1F0", Offset = "0x2289BF0", VA = "0x18228B1F0")]
    public static Matrix4x4[] GetInstanceDataArray(GPUInstancerManager manager, GPUInstancerPrototype prototype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BF5 token=0x6007BF5 RVA=0x228B1F0");
    }

    [Token(Token = "0x6007BF6")]
    [Address(RVA = "0x228B220", Offset = "0x2289C20", VA = "0x18228B220")]
    public static List<GPUInstancerPrototype> GetPrototypeList(GPUInstancerManager manager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BF6 token=0x6007BF6 RVA=0x228B220");
    }

    [Token(Token = "0x6007BF7")]
    [Address(RVA = "0x228B2E0", Offset = "0x2289CE0", VA = "0x18228B2E0")]
    public static void RegisterPrefabInstanceList(GPUInstancerPrefabManager manager, IEnumerable<GPUInstancerPrefab> prefabInstanceList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BF7 token=0x6007BF7 RVA=0x228B2E0");
    }

    [Token(Token = "0x6007BF8")]
    [Address(RVA = "0x228B300", Offset = "0x2289D00", VA = "0x18228B300")]
    public static void UnregisterPrefabInstanceList(GPUInstancerPrefabManager manager, IEnumerable<GPUInstancerPrefab> prefabInstanceList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BF8 token=0x6007BF8 RVA=0x228B300");
    }

    [Token(Token = "0x6007BF9")]
    [Address(RVA = "0x228B320", Offset = "0x2289D20", VA = "0x18228B320")]
    public static void ClearRegisteredPrefabInstances(GPUInstancerPrefabManager manager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BF9 token=0x6007BF9 RVA=0x228B320");
    }

    [Token(Token = "0x6007BFA")]
    [Address(RVA = "0x228B340", Offset = "0x2289D40", VA = "0x18228B340")]
    public static void ClearRegisteredPrefabInstances(GPUInstancerPrefabManager manager, GPUInstancerPrototype prototype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BFA token=0x6007BFA RVA=0x228B340");
    }

    [Token(Token = "0x6007BFB")]
    [Address(RVA = "0x228B420", Offset = "0x2289E20", VA = "0x18228B420")]
    public static void AddPrefabInstance(GPUInstancerPrefabManager manager, GPUInstancerPrefab prefabInstance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BFB token=0x6007BFB RVA=0x228B420");
    }

    [Token(Token = "0x6007BFC")]
    [Address(RVA = "0x228B440", Offset = "0x2289E40", VA = "0x18228B440")]
    public static void RemovePrefabInstance(
        GPUInstancerPrefabManager manager,
        GPUInstancerPrefab prefabInstance,
        bool setRenderersEnabled = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BFC token=0x6007BFC RVA=0x228B440");
    }

    [Token(Token = "0x6007BFD")]
    [Address(RVA = "0x228B460", Offset = "0x2289E60", VA = "0x18228B460")]
    public static void DisableIntancingForInstance(
        GPUInstancerPrefabManager manager,
        GPUInstancerPrefab prefabInstance,
        bool setRenderersEnabled = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BFD token=0x6007BFD RVA=0x228B460");
    }

    [Token(Token = "0x6007BFE")]
    [Address(RVA = "0x228B480", Offset = "0x2289E80", VA = "0x18228B480")]
    public static void EnableInstancingForInstance(
        GPUInstancerPrefabManager manager,
        GPUInstancerPrefab prefabInstance,
        bool setRenderersDisabled = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BFE token=0x6007BFE RVA=0x228B480");
    }

    [Token(Token = "0x6007BFF")]
    [Address(RVA = "0x228B4A0", Offset = "0x2289EA0", VA = "0x18228B4A0")]
    public static void UpdateTransformDataForInstance(GPUInstancerPrefabManager manager, GPUInstancerPrefab prefabInstance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BFF token=0x6007BFF RVA=0x228B4A0");
    }

    [Token(Token = "0x6007C00")]
    public static void DefinePrototypeVariationBuffer<T>(
        GPUInstancerPrefabManager manager,
        GPUInstancerPrefabPrototype prototype,
        string bufferName
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C00 token=0x6007C00 RVA=unavailable");
    }

    [Token(Token = "0x6007C01")]
    public static void AddVariation<T>(GPUInstancerPrefab prefabInstance, string bufferName, T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C01 token=0x6007C01 RVA=unavailable");
    }

    [Token(Token = "0x6007C02")]
    public static void UpdateVariation<T>(GPUInstancerPrefabManager manager, GPUInstancerPrefab prefabInstance, string bufferName, T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C02 token=0x6007C02 RVA=unavailable");
    }

    [Token(Token = "0x6007C03")]
    public static void DefineAndAddVariationFromArray<T>(
        GPUInstancerPrefabManager manager,
        GPUInstancerPrefabPrototype prototype,
        string bufferName,
        T[] variationArray
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C03 token=0x6007C03 RVA=unavailable");
    }

    [Token(Token = "0x6007C04")]
    public static void UpdateVariationFromArray<T>(
        GPUInstancerPrefabManager manager,
        GPUInstancerPrefabPrototype prototype,
        string bufferName,
        T[] variationArray,
        int arrayStartIndex = 0,
        int bufferStartIndex = 0,
        int count = 0
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C04 token=0x6007C04 RVA=unavailable");
    }

    [Token(Token = "0x6007C05")]
    [Address(RVA = "0x228B4C0", Offset = "0x2289EC0", VA = "0x18228B4C0")]
    public static void InitializeWithMatrix4x4Array(
        GPUInstancerPrefabManager prefabManager,
        GPUInstancerPrefabPrototype prototype,
        Matrix4x4[] matrix4x4Array
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C05 token=0x6007C05 RVA=0x228B4C0");
    }

    [Token(Token = "0x6007C06")]
    [Address(RVA = "0x228B530", Offset = "0x2289F30", VA = "0x18228B530")]
    public static void UpdateVisibilityBufferWithMatrix4x4Array(
        GPUInstancerPrefabManager prefabManager,
        GPUInstancerPrefabPrototype prototype,
        Matrix4x4[] matrix4x4Array,
        int arrayStartIndex = 0,
        int bufferStartIndex = 0,
        int count = 0
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C06 token=0x6007C06 RVA=0x228B530");
    }

    [Token(Token = "0x6007C07")]
    [Address(RVA = "0x228B6B0", Offset = "0x228A0B0", VA = "0x18228B6B0")]
    public static GPUInstancerPrefabPrototype DefineGameObjectAsPrefabPrototypeAtRuntime(
        GPUInstancerPrefabManager prefabManager,
        GameObject prototypeGameObject
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C07 token=0x6007C07 RVA=0x228B6B0");
    }

    [Token(Token = "0x6007C08")]
    [Address(RVA = "0x228B6D0", Offset = "0x228A0D0", VA = "0x18228B6D0")]
    public static GPUInstancerRuntimeData InitializeGPUInstancer(
        GPUInstancerPrefabManager prefabManager,
        GPUInstancerPrefabPrototype prototype
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C08 token=0x6007C08 RVA=0x228B6D0");
    }

    [Token(Token = "0x6007C09")]
    [Address(RVA = "0x228B730", Offset = "0x228A130", VA = "0x18228B730")]
    public static void AddInstancesToPrefabPrototypeAtRuntime(
        GPUInstancerPrefabManager prefabManager,
        GPUInstancerPrefabPrototype prefabPrototype,
        IEnumerable<GameObject> instances
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C09 token=0x6007C09 RVA=0x228B730");
    }

    [Token(Token = "0x6007C0A")]
    [Address(RVA = "0x228B750", Offset = "0x228A150", VA = "0x18228B750")]
    public static void RemovePrototypeAtRuntime(GPUInstancerPrefabManager prefabManager, GPUInstancerPrefabPrototype prefabPrototype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C0A token=0x6007C0A RVA=0x228B750");
    }

    [Token(Token = "0x6007C0B")]
    [Address(RVA = "0x228B770", Offset = "0x228A170", VA = "0x18228B770")]
    public static void SetupManagerWithTerrain(GPUInstancerTerrainManager manager, Terrain terrain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C0B token=0x6007C0B RVA=0x228B770");
    }

    [Token(Token = "0x6007C0C")]
    [Address(RVA = "0x228B7A0", Offset = "0x228A1A0", VA = "0x18228B7A0")]
    public static void UpdateDetailInstances(GPUInstancerDetailManager manager, bool updateMeshes = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C0C token=0x6007C0C RVA=0x228B7A0");
    }

    [Token(Token = "0x6007C0D")]
    [Address(RVA = "0x228B850", Offset = "0x228A250", VA = "0x18228B850")]
    public static void UpdateTerrainNormalMapDetailInstance(GPUInstancerDetailManager manager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C0D token=0x6007C0D RVA=0x228B850");
    }

    [Token(Token = "0x6007C0E")]
    [Address(RVA = "0x228B8D0", Offset = "0x228A2D0", VA = "0x18228B8D0")]
    public static List<int[,]> GetDetailMapData(GPUInstancerDetailManager manager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C0E token=0x6007C0E RVA=0x228B8D0");
    }

    [Token(Token = "0x6007C0F")]
    [Address(RVA = "0x228B8F0", Offset = "0x228A2F0", VA = "0x18228B8F0")]
    public static int[,] GetDetailLayer(GPUInstancerDetailManager manager, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C0F token=0x6007C0F RVA=0x228B8F0");
    }

    [Token(Token = "0x6007C10")]
    [Address(RVA = "0x228B910", Offset = "0x228A310", VA = "0x18228B910")]
    public static void SetDetailMapData(GPUInstancerDetailManager manager, List<int[,]> detailMapData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C10 token=0x6007C10 RVA=0x228B910");
    }
}
