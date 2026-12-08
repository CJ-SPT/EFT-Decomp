// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using Microsoft.Extensions.ObjectPool;
using UnityEngine;

namespace EFT.AssetsManager;

[Token(Token = "0x2004124")]
[DisallowMultipleComponent]
public class AssetPoolObject : MonoBehaviour
{
    [Token(Token = "0x2004125")]
    private sealed class AssetsPoolObjectComponentPoolPolicy : PooledObjectPolicy<List<AssetPoolObject>>
    {
        [Token(Token = "0x6018D39")]
        [Address(RVA = "0x19BAC70", Offset = "0x19B9670", VA = "0x1819BAC70", Slot = "6")]
        public override List<AssetPoolObject> Create()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D39 token=0x6018D39 RVA=0x19BAC70");
        }

        [Token(Token = "0x6018D3A")]
        [Address(RVA = "0x19BAD30", Offset = "0x19B9730", VA = "0x1819BAD30", Slot = "7")]
        public override bool Return(List<AssetPoolObject> obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D3A token=0x6018D3A RVA=0x19BAD30");
        }

        [Token(Token = "0x6018D3B")]
        [Address(RVA = "0x19BAD90", Offset = "0x19B9790", VA = "0x1819BAD90")]
        public AssetsPoolObjectComponentPoolPolicy()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D3B token=0x6018D3B RVA=0x19BAD90");
        }
    }

    [Token(Token = "0x2004126")]
    public class ColliderLayer
    {
        [Token(Token = "0x40152FB")]
        [FieldOffset(Offset = "0x10")]
        public Collider Collider;

        [Token(Token = "0x40152FC")]
        [FieldOffset(Offset = "0x18")]
        public int Layer;

        [Token(Token = "0x40152FD")]
        [FieldOffset(Offset = "0x1C")]
        public bool WasEnabled;

        [Token(Token = "0x6018D3C")]
        [Address(RVA = "0x19BADC0", Offset = "0x19B97C0", VA = "0x1819BADC0")]
        public void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D3C token=0x6018D3C RVA=0x19BADC0");
        }

        [Token(Token = "0x6018D3D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ColliderLayer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D3D token=0x6018D3D RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40152ED")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Microsoft.Extensions.ObjectPool.ObjectPool<List<AssetPoolObject>> _assetPoolObjectComponentsPool;

    [Token(Token = "0x40152EE")]
    [FieldOffset(Offset = "0x20")]
    public List<string> PoolHistory;

    [Token(Token = "0x40152EF")]
    [FieldOffset(Offset = "0x28")]
    public List<Collider> Colliders;

    [Token(Token = "0x40152F0")]
    [FieldOffset(Offset = "0x30")]
    public List<IPoolComponent> Components;

    [Token(Token = "0x40152F1")]
    [FieldOffset(Offset = "0x38")]
    public List<Renderer> Renderers;

    [Token(Token = "0x40152F2")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private List<Component> _originallyEnabledComponents;

    [Token(Token = "0x40152F3")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool IsStub__BackingField;

    [Token(Token = "0x40152F4")]
    [FieldOffset(Offset = "0x50")]
    [CanBeNull]
    public ContainerCollectionView ContainerCollectionView;

    [Token(Token = "0x40152F5")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private bool IsInPool__BackingField;

    [Token(Token = "0x40152F6")]
    [FieldOffset(Offset = "0x60")]
    protected ResourceTypeInfo ResourceType;

    [Token(Token = "0x40152F7")]
    [FieldOffset(Offset = "0x70")]
    private IAssetPool _assetsPoolParent;

    [Token(Token = "0x40152F8")]
    [FieldOffset(Offset = "0x78")]
    private bool _isDestroyedByAssetPool;

    [Token(Token = "0x40152F9")]
    [FieldOffset(Offset = "0x80")]
    public List<Component> RegisteredComponentsToClean;

    [Token(Token = "0x40152FA")]
    [FieldOffset(Offset = "0x88")]
    public List<ColliderLayer> RegisteredCollidersToDisable;

    [Token(Token = "0x17003DCA")]
    public bool IsStub
    {
        [Token(Token = "0x6018D1D")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018D1D nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsStub__BackingField;
        }
        [Token(Token = "0x6018D1E")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06018D1E nativeRVA=0x751BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsStub__BackingField = value;
        }
    }

    [Token(Token = "0x17003DCB")]
    public bool IsInPool
    {
        [Token(Token = "0x6018D1F")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018D1F nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInPool__BackingField;
        }
        [Token(Token = "0x6018D20")]
        [Address(RVA = "0xC20920", Offset = "0xC1F320", VA = "0x180C20920")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06018D20 nativeRVA=0xC20920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInPool__BackingField = value;
        }
    }

    [Token(Token = "0x17003DCC")]
    public string Name
    {
        [Token(Token = "0x6018D26")]
        [Address(RVA = "0x19B8640", Offset = "0x19B7040", VA = "0x1819B8640")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D26 token=0x6018D26 RVA=0x19B8640"); }
    }

    [Token(Token = "0x6018D1C")]
    [Address(RVA = "0x19B7350", Offset = "0x19B5D50", VA = "0x1819B7350")]
    static AssetPoolObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D1C token=0x6018D1C RVA=0x19B7350");
    }

    [Token(Token = "0x6018D21")]
    [Address(RVA = "0x19B74E0", Offset = "0x19B5EE0", VA = "0x1819B74E0")]
    public static void ReturnToPool(GameObject gameObject, bool immediate = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D21 token=0x6018D21 RVA=0x19B74E0");
    }

    [Token(Token = "0x6018D22")]
    [Address(RVA = "0x19B76E0", Offset = "0x19B60E0", VA = "0x1819B76E0")]
    public static void ReturnToPool(AssetPoolObject assetPoolObject, bool immediate = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D22 token=0x6018D22 RVA=0x19B76E0");
    }

    [Token(Token = "0x6018D23")]
    [Address(RVA = "0x19B7850", Offset = "0x19B6250", VA = "0x1819B7850")]
    private static void ClearChildren(GameObject gameObject, AssetPoolObject parentAssetPoolObject, bool immediate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D23 token=0x6018D23 RVA=0x19B7850");
    }

    [Token(Token = "0x6018D24")]
    [Address(RVA = "0x19B7C40", Offset = "0x19B6640", VA = "0x1819B7C40")]
    private static void ReturnToPool(AssetPoolObject assetPoolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D24 token=0x6018D24 RVA=0x19B7C40");
    }

    [Token(Token = "0x6018D25")]
    [Address(RVA = "0x19B82D0", Offset = "0x19B6CD0", VA = "0x1819B82D0")]
    private static void DestroyGameObject(GameObject gameObject, bool immediate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D25 token=0x6018D25 RVA=0x19B82D0");
    }

    [Token(Token = "0x6018D27")]
    [Address(RVA = "0x19B86A0", Offset = "0x19B70A0", VA = "0x1819B86A0")]
    public void StoreCollider(Collider coll)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D27 token=0x6018D27 RVA=0x19B86A0");
    }

    [Token(Token = "0x6018D28")]
    [Address(RVA = "0x19B88F0", Offset = "0x19B72F0", VA = "0x1819B88F0", Slot = "4")]
    public virtual void OnGetFromPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D28 token=0x6018D28 RVA=0x19B88F0");
    }

    [Token(Token = "0x6018D29")]
    [Address(RVA = "0x19B8D10", Offset = "0x19B7710", VA = "0x1819B8D10", Slot = "5")]
    protected virtual void ReturnToPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D29 token=0x6018D29 RVA=0x19B8D10");
    }

    [Token(Token = "0x6018D2A")]
    [Address(RVA = "0x19B9950", Offset = "0x19B8350", VA = "0x1819B9950")]
    private void CollectObjectComponents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D2A token=0x6018D2A RVA=0x19B9950");
    }

    [Token(Token = "0x6018D2B")]
    [Address(RVA = "0x19B9AA0", Offset = "0x19B84A0", VA = "0x1819B9AA0")]
    public void RegisterComponent(IPoolComponent component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D2B token=0x6018D2B RVA=0x19B9AA0");
    }

    [Token(Token = "0x6018D2C")]
    [Address(RVA = "0x19B9B40", Offset = "0x19B8540", VA = "0x1819B9B40")]
    public void UnregisterComponent(IPoolComponent component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D2C token=0x6018D2C RVA=0x19B9B40");
    }

    [Token(Token = "0x6018D2D")]
    [Address(RVA = "0x19B9BA0", Offset = "0x19B85A0", VA = "0x1819B9BA0", Slot = "6")]
    public virtual void Init(ResourceTypeInfo resourceType, bool isStub = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D2D token=0x6018D2D RVA=0x19B9BA0");
    }

    [Token(Token = "0x6018D2E")]
    [Address(RVA = "0x19B9C00", Offset = "0x19B8600", VA = "0x1819B9C00", Slot = "7")]
    public virtual void OnCreatePoolRoleModel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D2E token=0x6018D2E RVA=0x19B9C00");
    }

    [Token(Token = "0x6018D2F")]
    public virtual void InheritRoleModelData<TAssetPoolObject>(TAssetPoolObject roleModel)
        where TAssetPoolObject : AssetPoolObject
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D2F token=0x6018D2F RVA=unavailable");
    }

    [Token(Token = "0x6018D30")]
    public virtual void OnCreatePoolObject<TAssetPoolObject>([CanBeNull] AbstractAssetsPool<TAssetPoolObject> assetsPoolParent)
        where TAssetPoolObject : AssetPoolObject
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D30 token=0x6018D30 RVA=unavailable");
    }

    [Token(Token = "0x6018D31")]
    public void Destroy<TAssetPoolObject>(AbstractAssetsPool<TAssetPoolObject> ownerAssetsPool)
        where TAssetPoolObject : AssetPoolObject
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D31 token=0x6018D31 RVA=unavailable");
    }

    [Token(Token = "0x6018D32")]
    [Address(RVA = "0x19BA230", Offset = "0x19B8C30", VA = "0x1819BA230", Slot = "10")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D32 token=0x6018D32 RVA=0x19BA230");
    }

    [Token(Token = "0x6018D33")]
    [Address(RVA = "0x19BA2A0", Offset = "0x19B8CA0", VA = "0x1819BA2A0")]
    public List<Collider> GetColliders(bool includeNestedAssetPoolObjects)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D33 token=0x6018D33 RVA=0x19BA2A0");
    }

    [Token(Token = "0x6018D34")]
    [Address(RVA = "0x19BA420", Offset = "0x19B8E20", VA = "0x1819BA420")]
    public void DisposeContainerCollectionView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D34 token=0x6018D34 RVA=0x19BA420");
    }

    [Token(Token = "0x6018D35")]
    [Address(RVA = "0x19BA4A0", Offset = "0x19B8EA0", VA = "0x1819BA4A0")]
    public void CollectOriginallyEnabledComponents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D35 token=0x6018D35 RVA=0x19BA4A0");
    }

    [Token(Token = "0x6018D36")]
    [Address(RVA = "0x19BA5D0", Offset = "0x19B8FD0", VA = "0x1819BA5D0")]
    public void SetOriginalComponentsEnabled(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D36 token=0x6018D36 RVA=0x19BA5D0");
    }

    [Token(Token = "0x6018D37")]
    [Address(RVA = "0x19BA770", Offset = "0x19B9170", VA = "0x1819BA770")]
    public AssetPoolObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D37 token=0x6018D37 RVA=0x19BA770");
    }

    [Token(Token = "0x6018D38")]
    [Address(RVA = "0x19BABC0", Offset = "0x19B95C0", VA = "0x1819BABC0")]
    [CompilerGenerated]
    private void _003CReturnToPool_003Eg__DestroyObject_007C32_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018D38 token=0x6018D38 RVA=0x19BABC0");
    }
}
