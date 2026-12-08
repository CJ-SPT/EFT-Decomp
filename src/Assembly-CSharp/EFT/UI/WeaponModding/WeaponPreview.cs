// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Comfort.Common;
using Diz.DependencyManager;
using EFT.InventoryLogic;
using EFT.Settings.Graphics;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.UI.WeaponModding;

[Token(Token = "0x2003E0B")]
public sealed class WeaponPreview : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2003E0C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401409F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40140A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<LightComponent, bool> _003C_003E9__23_2;

        [Token(Token = "0x40140A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Renderer, bool> _003C_003E9__30_0;

        [Token(Token = "0x40140A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<Renderer, Bounds> _003C_003E9__30_1;

        [Token(Token = "0x40140A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<Bounds, bool> _003C_003E9__30_2;

        [Token(Token = "0x40140A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<Bounds, Bounds, Bounds> _003C_003E9__30_3;

        [Token(Token = "0x6017919")]
        [Address(RVA = "0x17EB9A0", Offset = "0x17EA3A0", VA = "0x1817EB9A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017919 token=0x6017919 RVA=0x17EB9A0");
        }

        [Token(Token = "0x601791A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601791A token=0x601791A RVA=0x6C2000");
        }

        [Token(Token = "0x601791B")]
        [Address(RVA = "0x14243F0", Offset = "0x1422DF0", VA = "0x1814243F0")]
        internal bool _003CSetupItemPreview_003Eb__23_2(LightComponent x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601791B token=0x601791B RVA=0x14243F0");
        }

        [Token(Token = "0x601791C")]
        [Address(RVA = "0x17EBA40", Offset = "0x17EA440", VA = "0x1817EBA40")]
        internal bool _003CGetBounds_003Eb__30_0(Renderer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601791C token=0x601791C RVA=0x17EBA40");
        }

        [Token(Token = "0x601791D")]
        [Address(RVA = "0x17EBB20", Offset = "0x17EA520", VA = "0x1817EBB20")]
        internal Bounds _003CGetBounds_003Eb__30_1(Renderer r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601791D token=0x601791D RVA=0x17EBB20");
        }

        [Token(Token = "0x601791E")]
        [Address(RVA = "0x17EBC00", Offset = "0x17EA600", VA = "0x1817EBC00")]
        internal bool _003CGetBounds_003Eb__30_2(Bounds b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601791E token=0x601791E RVA=0x17EBC00");
        }

        [Token(Token = "0x601791F")]
        [Address(RVA = "0x17EBC90", Offset = "0x17EA690", VA = "0x1817EBC90")]
        internal Bounds _003CGetBounds_003Eb__30_3(Bounds current, Bounds next)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601791F token=0x601791F RVA=0x17EBC90");
        }
    }

    [Token(Token = "0x2003E0D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0
    {
        [Token(Token = "0x40140A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public DependencyGraph<Diz.Resources.IEasyBundle>.Token tokensToLoad;

        [Token(Token = "0x40140A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public WeaponPreview _003C_003E4__this;

        [Token(Token = "0x40140A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action onLoadingFinished;

        [Token(Token = "0x40140A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Item item;

        [Token(Token = "0x40140A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool setAsClosest;

        [Token(Token = "0x40140AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Callback onFinished;

        [Token(Token = "0x6017920")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017920 token=0x6017920 RVA=0x6C2000");
        }

        [Token(Token = "0x6017921")]
        [Address(RVA = "0x17EBCE0", Offset = "0x17EA6E0", VA = "0x1817EBCE0")]
        internal void _003CSetupItemPreview_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017921 token=0x6017921 RVA=0x17EBCE0");
        }

        [Token(Token = "0x6017922")]
        [Address(RVA = "0x17EBCF0", Offset = "0x17EA6F0", VA = "0x1817EBCF0")]
        internal void _003CSetupItemPreview_003Eg__ObjectsLoaded_007C1(DependencyGraph<Diz.Resources.IEasyBundle>.Token tokens)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017922 token=0x6017922 RVA=0x17EBCF0");
        }
    }

    [Token(Token = "0x401408C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private GameObject _weaponPreviewLights;

    [Token(Token = "0x401408D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [FormerlySerializedAs("WeaponPreviewCamera")]
    [SerializeField]
    private Camera _cameraTemplate;

    [Token(Token = "0x401408E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private Camera _weaponPreviewCamera;

    [Token(Token = "0x401408F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public Transform Rotator;

    [Token(Token = "0x4014090")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private Transform _rotatorParent;

    [Token(Token = "0x4014091")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private GameObject _originalObject;

    [Token(Token = "0x4014092")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private DependencyGraph<Diz.Resources.IEasyBundle>.Token _objectTokens;

    [Token(Token = "0x4014093")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private DependencyGraph<Diz.Resources.IEasyBundle>.Token _previousTokens;

    [Token(Token = "0x4014094")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private Bounds? _originalBounds;

    [Token(Token = "0x4014095")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly List<LightComponent> _enabledLightMods;

    [Token(Token = "0x4014096")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private readonly List<(Light light, int mask)> _cachedLightMasks;

    [Token(Token = "0x4014097")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private CancellationTokenSource _unsubscribe;

    [Token(Token = "0x4014098")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private Item _currentItem;

    [Token(Token = "0x4014099")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private float _currentYaw;

    [Token(Token = "0x401409A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    private float _currentTilt;

    [Token(Token = "0x401409B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private Action _resolutionBinding;

    [Token(Token = "0x401409C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private Vector3? _initialRotation;

    [Token(Token = "0x401409D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private Transform _positionedObject;

    [Token(Token = "0x401409E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private Transform _previewPivot;

    [Token(Token = "0x17003B90")]
    public Camera WeaponPreviewCamera
    {
        [Token(Token = "0x6017900")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06017900 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._weaponPreviewCamera;
        }
    }

    [Token(Token = "0x6017901")]
    [Address(RVA = "0x1466380", Offset = "0x1464D80", VA = "0x181466380")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017901 token=0x6017901 RVA=0x1466380");
    }

    [Token(Token = "0x6017902")]
    [Address(RVA = "0x17E7470", Offset = "0x17E5E70", VA = "0x1817E7470")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017902 token=0x6017902 RVA=0x17E7470");
    }

    [Token(Token = "0x6017903")]
    [Address(RVA = "0x17E77C0", Offset = "0x17E61C0", VA = "0x1817E77C0")]
    public void SetupItemPreview(
        [CanBeNull] Item item,
        [Optional] Action onLoadingStart,
        [Optional] Action onLoadingFinished,
        [Optional] Callback onFinished,
        [Optional] [DefaultParameterValue(true)] bool setAsClosest,
        [Optional] Vector3? initialRotation,
        bool enableWeaponLights = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017903 token=0x6017903 RVA=0x17E77C0");
    }

    [Token(Token = "0x6017904")]
    [Address(RVA = "0x17E81F0", Offset = "0x17E6BF0", VA = "0x1817E81F0")]
    private void CreateRotator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017904 token=0x6017904 RVA=0x17E81F0");
    }

    [Token(Token = "0x6017905")]
    [Address(RVA = "0x17E8330", Offset = "0x17E6D30", VA = "0x1817E8330")]
    private void CreateRotatorParent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017905 token=0x6017905 RVA=0x17E8330");
    }

    [Token(Token = "0x6017906")]
    [Address(RVA = "0x17E8650", Offset = "0x17E7050", VA = "0x1817E8650")]
    private void CreateWeaponPreviewCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017906 token=0x6017906 RVA=0x17E8650");
    }

    [Token(Token = "0x6017907")]
    [Address(RVA = "0x17E88F0", Offset = "0x17E72F0", VA = "0x1817E88F0")]
    private void DisplaySettingsChangedHandler(EftDisplaySettings _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017907 token=0x6017907 RVA=0x17E88F0");
    }

    [Token(Token = "0x6017908")]
    [Address(RVA = "0x17E89A0", Offset = "0x17E73A0", VA = "0x1817E89A0")]
    private void ReleasePreviousTokensIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017908 token=0x6017908 RVA=0x17E89A0");
    }

    [Token(Token = "0x6017909")]
    [Address(RVA = "0x17E8A40", Offset = "0x17E7440", VA = "0x1817E8A40")]
    private void PositionGameObject(GameObject itemGameObject, [Optional] Vector3? initialRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017909 token=0x6017909 RVA=0x17E8A40");
    }

    [Token(Token = "0x601790A")]
    [Address(RVA = "0x17E96B0", Offset = "0x17E80B0", VA = "0x1817E96B0")]
    public static Bounds GetBounds(GameObject itemGameObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601790A token=0x601790A RVA=0x17E96B0");
    }

    [Token(Token = "0x601790B")]
    [Address(RVA = "0x17E9DB0", Offset = "0x17E87B0", VA = "0x1817E9DB0")]
    public void ResetRotator(float defaultZ)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601790B token=0x601790B RVA=0x17E9DB0");
    }

    [Token(Token = "0x601790C")]
    [Address(RVA = "0x17EA1F0", Offset = "0x17E8BF0", VA = "0x1817EA1F0")]
    public void Rotate(float angle, float tilt = 0f, float minTilt = -30f, float maxTilt = 30f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601790C token=0x601790C RVA=0x17EA1F0");
    }

    [Token(Token = "0x601790D")]
    [Address(RVA = "0x17EA560", Offset = "0x17E8F60", VA = "0x1817EA560")]
    public void Zoom(float zoom)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601790D token=0x601790D RVA=0x17EA560");
    }

    [Token(Token = "0x601790E")]
    [Address(RVA = "0x17EA890", Offset = "0x17E9290", VA = "0x1817EA890")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601790E token=0x601790E RVA=0x17EA890");
    }

    [Token(Token = "0x601790F")]
    [Address(RVA = "0x17EA8A0", Offset = "0x17E92A0", VA = "0x1817EA8A0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601790F token=0x601790F RVA=0x17EA8A0");
    }

    [Token(Token = "0x6017910")]
    [Address(RVA = "0x17EA8B0", Offset = "0x17E92B0", VA = "0x1817EA8B0")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017910 token=0x6017910 RVA=0x17EA8B0");
    }

    [Token(Token = "0x6017911")]
    private void GetRidOfObject<T>([CanBeNull] ref T @object)
        where T : Component
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017911 token=0x6017911 RVA=unavailable");
    }

    [Token(Token = "0x6017912")]
    [Address(RVA = "0x17EAC50", Offset = "0x17E9650", VA = "0x1817EAC50")]
    private void DestroyOriginalObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017912 token=0x6017912 RVA=0x17EAC50");
    }

    [Token(Token = "0x6017913")]
    [Address(RVA = "0x17EADD0", Offset = "0x17E97D0", VA = "0x1817EADD0")]
    private void DestroyObjectIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017913 token=0x6017913 RVA=0x17EADD0");
    }

    [Token(Token = "0x6017914")]
    [Address(RVA = "0x17EAE70", Offset = "0x17E9870", VA = "0x1817EAE70")]
    private void SetPreviewMaskToChildrenLights()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017914 token=0x6017914 RVA=0x17EAE70");
    }

    [Token(Token = "0x6017915")]
    [Address(RVA = "0x17EB180", Offset = "0x17E9B80", VA = "0x1817EB180")]
    private void RestorePreviousObjectLightMasks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017915 token=0x6017915 RVA=0x17EB180");
    }

    [Token(Token = "0x6017916")]
    [Address(RVA = "0x17EB3D0", Offset = "0x17E9DD0", VA = "0x1817EB3D0")]
    public WeaponPreview()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017916 token=0x6017916 RVA=0x17EB3D0");
    }

    [Token(Token = "0x6017917")]
    [Address(RVA = "0x17EB640", Offset = "0x17EA040", VA = "0x1817EB640")]
    [CompilerGenerated]
    private void _003CDisplaySettingsChangedHandler_003Eb__27_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017917 token=0x6017917 RVA=0x17EB640");
    }

    [Token(Token = "0x6017918")]
    [Address(RVA = "0x17EB8F0", Offset = "0x17EA2F0", VA = "0x1817EB8F0")]
    [CompilerGenerated]
    private bool _003CHide_003Eb__36_0(LightComponent x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017918 token=0x6017918 RVA=0x17EB8F0");
    }
}
