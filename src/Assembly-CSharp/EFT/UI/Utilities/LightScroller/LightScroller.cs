// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InputSystem;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Utilities.LightScroller;

[Token(Token = "0x2003D09")]
public sealed class LightScroller : UIElement, IScrollHandler, IEventSystemHandler
{
    [Token(Token = "0x2003D0A")]
    public enum EScrollDirection
    {
        [Token(Token = "0x4013B78")]
        Vertical,

        [Token(Token = "0x4013B79")]
        Horizontal,
    }

    [Token(Token = "0x2003D0B")]
    public enum EScrollOrder
    {
        [Token(Token = "0x4013B7B")]
        Straight,

        [Token(Token = "0x4013B7C")]
        Reversed,
    }

    [Token(Token = "0x2003D0C")]
    public enum EScrollbarVisibilityEnum
    {
        [Token(Token = "0x4013B7E")]
        Always,

        [Token(Token = "0x4013B7F")]
        IfNecessary,

        [Token(Token = "0x4013B80")]
        Never,
    }

    [Token(Token = "0x2003D0D")]
    private interface ICollectionCache : IDisposable
    {
        [Token(Token = "0x601734C")]
        void MarkAsDeprecated();

        [Token(Token = "0x601734D")]
        void CleanDeprecated();
    }

    [Token(Token = "0x2003D0E")]
    private sealed class CollectionCache<TItemType, TViewType> : ICollectionCache, IDisposable
        where TViewType : UIElement
    {
        [Token(Token = "0x2003D0F")]
        private sealed class ItemCache : IDisposable
        {
            [Token(Token = "0x4013B8A")]
            [FieldOffset(Offset = "0x0")]
            public readonly TItemType Item;

            [Token(Token = "0x4013B8B")]
            [FieldOffset(Offset = "0x0")]
            public readonly TViewType ItemView;

            [Token(Token = "0x4013B8C")]
            [FieldOffset(Offset = "0x0")]
            public bool Deprecated;

            [Token(Token = "0x6017356")]
            public ItemCache(TItemType item, TViewType itemView)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017356 token=0x6017356 RVA=unavailable");
            }

            [Token(Token = "0x6017357")]
            public void Recycle()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017357 token=0x6017357 RVA=unavailable");
            }

            [Token(Token = "0x6017358")]
            public void Dispose()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017358 token=0x6017358 RVA=unavailable");
            }
        }

        [Serializable]
        [Token(Token = "0x2003D10")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x4013B8D")]
            [FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x4013B8E")]
            [FieldOffset(Offset = "0x0")]
            public static Action<ItemCache> _003C_003E9__15_0;

            [Token(Token = "0x4013B8F")]
            [FieldOffset(Offset = "0x0")]
            public static Action<ItemCache> _003C_003E9__17_0;

            [Token(Token = "0x6017359")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017359 token=0x6017359 RVA=unavailable");
            }

            [Token(Token = "0x601735A")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601735A token=0x601735A RVA=unavailable");
            }

            [Token(Token = "0x601735B")]
            internal void _003CMarkAsDeprecated_003Eb__15_0(ItemCache cachedItem)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601735B token=0x601735B RVA=unavailable");
            }

            [Token(Token = "0x601735C")]
            internal void _003CDispose_003Eb__17_0(ItemCache cachedItem)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601735C token=0x601735C RVA=unavailable");
            }
        }

        [Token(Token = "0x4013B81")]
        [FieldOffset(Offset = "0x0")]
        private readonly LightScrollerViewFactory<TItemType, TViewType> _viewTemplateFactory;

        [Token(Token = "0x4013B82")]
        [FieldOffset(Offset = "0x0")]
        private readonly LightScrollerDataTypeGetter<TItemType, Enum> _dataTypeGetter;

        [Token(Token = "0x4013B83")]
        [FieldOffset(Offset = "0x0")]
        private readonly RectTransform _container;

        [Token(Token = "0x4013B84")]
        [FieldOffset(Offset = "0x0")]
        private readonly RectTransform _rebuildContainer;

        [Token(Token = "0x4013B85")]
        [FieldOffset(Offset = "0x0")]
        private readonly RectTransform _storage;

        [Token(Token = "0x4013B86")]
        [FieldOffset(Offset = "0x0")]
        private readonly List<ItemCache> _viewCache;

        [Token(Token = "0x4013B87")]
        [FieldOffset(Offset = "0x0")]
        private readonly Dictionary<Enum, List<TViewType>> _recycledCache;

        [Token(Token = "0x4013B88")]
        [FieldOffset(Offset = "0x0")]
        private readonly Action<TItemType, TViewType> _showAction;

        [Token(Token = "0x4013B89")]
        [FieldOffset(Offset = "0x0")]
        private readonly bool _recycle;

        [Token(Token = "0x601734E")]
        public CollectionCache(
            LightScrollerViewFactory<TItemType, TViewType> viewTemplateFactory,
            LightScrollerDataTypeGetter<TItemType, Enum> dataTypeGetter,
            RectTransform container,
            RectTransform rebuildContainer,
            RectTransform storage,
            Action<TItemType, TViewType> showAction
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601734E token=0x601734E RVA=unavailable");
        }

        [Token(Token = "0x601734F")]
        public CollectionCache(
            LightScrollerViewFactory<TItemType, TViewType> viewTemplateFactory,
            RectTransform container,
            RectTransform rebuildContainer,
            Action<TItemType, TViewType> showAction
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601734F token=0x601734F RVA=unavailable");
        }

        [Token(Token = "0x6017350")]
        public Vector2? GetViewSize(TItemType item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017350 token=0x6017350 RVA=unavailable");
        }

        [Token(Token = "0x6017351")]
        public TViewType GetItemView(TItemType item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017351 token=0x6017351 RVA=unavailable");
        }

        [Token(Token = "0x6017352")]
        private ItemCache FindCache(TItemType item, bool deprecated)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017352 token=0x6017352 RVA=unavailable");
        }

        [Token(Token = "0x6017353")]
        public void MarkAsDeprecated()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017353 token=0x6017353 RVA=unavailable");
        }

        [Token(Token = "0x6017354")]
        public void CleanDeprecated()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017354 token=0x6017354 RVA=unavailable");
        }

        [Token(Token = "0x6017355")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017355 token=0x6017355 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003D11")]
    public delegate TViewType LightScrollerViewFactory<in TDataType, out TViewType>(TDataType data);

    [Token(Token = "0x2003D12")]
    public delegate TDataTypeEnum LightScrollerDataTypeGetter<in TDataType, out TDataTypeEnum>(TDataType data);

    [Token(Token = "0x2003D13")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass49_0<TItemType, TViewType>
        where TViewType : UIElement
    {
        [Token(Token = "0x4013B90")]
        [FieldOffset(Offset = "0x0")]
        public LightScrollerViewFactory<TItemType, TViewType> viewTemplateFactory;

        [Token(Token = "0x4013B91")]
        [FieldOffset(Offset = "0x0")]
        public LightScrollerDataTypeGetter<TItemType, Enum> dataTypeGetter;

        [Token(Token = "0x4013B92")]
        [FieldOffset(Offset = "0x0")]
        public LightScroller _003C_003E4__this;

        [Token(Token = "0x4013B93")]
        [FieldOffset(Offset = "0x0")]
        public RectTransform cacheStorage;

        [Token(Token = "0x4013B94")]
        [FieldOffset(Offset = "0x0")]
        public Action<TItemType, TViewType> showAction;

        [Token(Token = "0x4013B95")]
        [FieldOffset(Offset = "0x0")]
        public BindableList<TItemType> data;

        [Token(Token = "0x6017365")]
        public _003C_003Ec__DisplayClass49_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017365 token=0x6017365 RVA=unavailable");
        }

        [Token(Token = "0x6017366")]
        internal ICollectionCache _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017366 token=0x6017366 RVA=unavailable");
        }

        [Token(Token = "0x6017367")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017367 token=0x6017367 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003D14")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass49_1<TItemType, TViewType>
        where TViewType : UIElement
    {
        [Token(Token = "0x4013B96")]
        [FieldOffset(Offset = "0x0")]
        public CollectionCache<TItemType, TViewType> cache;

        [Token(Token = "0x4013B97")]
        [FieldOffset(Offset = "0x0")]
        public _003C_003Ec__DisplayClass49_0<TItemType, TViewType> CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6017368")]
        public _003C_003Ec__DisplayClass49_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017368 token=0x6017368 RVA=unavailable");
        }

        [Token(Token = "0x6017369")]
        internal UIElement _003CShow_003Eb__2(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017369 token=0x6017369 RVA=unavailable");
        }

        [Token(Token = "0x601736A")]
        internal Vector2? _003CShow_003Eb__3(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601736A token=0x601736A RVA=unavailable");
        }
    }

    [Token(Token = "0x2003D15")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass50_0<TItemType, TViewType>
        where TViewType : UIElement
    {
        [Token(Token = "0x4013B98")]
        [FieldOffset(Offset = "0x0")]
        public LightScrollerViewFactory<TItemType, TViewType> viewTemplateFactory;

        [Token(Token = "0x4013B99")]
        [FieldOffset(Offset = "0x0")]
        public LightScroller _003C_003E4__this;

        [Token(Token = "0x4013B9A")]
        [FieldOffset(Offset = "0x0")]
        public Action<TItemType, TViewType> showAction;

        [Token(Token = "0x4013B9B")]
        [FieldOffset(Offset = "0x0")]
        public BindableList<TItemType> data;

        [Token(Token = "0x601736B")]
        public _003C_003Ec__DisplayClass50_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601736B token=0x601736B RVA=unavailable");
        }

        [Token(Token = "0x601736C")]
        internal ICollectionCache _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601736C token=0x601736C RVA=unavailable");
        }
    }

    [Token(Token = "0x2003D16")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass50_1<TItemType, TViewType>
        where TViewType : UIElement
    {
        [Token(Token = "0x4013B9C")]
        [FieldOffset(Offset = "0x0")]
        public CollectionCache<TItemType, TViewType> cache;

        [Token(Token = "0x4013B9D")]
        [FieldOffset(Offset = "0x0")]
        public _003C_003Ec__DisplayClass50_0<TItemType, TViewType> CS_0024_003C_003E8__locals1;

        [Token(Token = "0x601736D")]
        public _003C_003Ec__DisplayClass50_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601736D token=0x601736D RVA=unavailable");
        }

        [Token(Token = "0x601736E")]
        internal UIElement _003CShow_003Eb__1(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601736E token=0x601736E RVA=unavailable");
        }

        [Token(Token = "0x601736F")]
        internal Vector2? _003CShow_003Eb__2(int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601736F token=0x601736F RVA=unavailable");
        }
    }

    [Token(Token = "0x2003D17")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass51_0<TItemType>
    {
        [Token(Token = "0x4013B9E")]
        [FieldOffset(Offset = "0x0")]
        public LightScroller _003C_003E4__this;

        [Token(Token = "0x4013B9F")]
        [FieldOffset(Offset = "0x0")]
        public BindableList<TItemType> data;

        [Token(Token = "0x6017370")]
        public _003C_003Ec__DisplayClass51_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017370 token=0x6017370 RVA=unavailable");
        }

        [Token(Token = "0x6017371")]
        internal void _003CShow_003Eg__ItemChangedHandler_007C0(TItemType _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017371 token=0x6017371 RVA=unavailable");
        }

        [Token(Token = "0x6017372")]
        internal void _003CShow_003Eg__ItemsAddedHandler_007C1(IEnumerable<TItemType> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017372 token=0x6017372 RVA=unavailable");
        }

        [Token(Token = "0x6017373")]
        internal void _003CShow_003Eg__UpdateItems_007C2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017373 token=0x6017373 RVA=unavailable");
        }

        [Token(Token = "0x6017374")]
        internal void _003CShow_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017374 token=0x6017374 RVA=unavailable");
        }
    }

    [Token(Token = "0x4013B58")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private EScrollDirection _direction;

    [Token(Token = "0x4013B59")]
    [FieldOffset(Offset = "0x74")]
    [SerializeField]
    private EScrollOrder _order;

    [Token(Token = "0x4013B5A")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private EScrollbarVisibilityEnum _scrollBarVisibility;

    [Token(Token = "0x4013B5B")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RectTransform _targetArea;

    [Token(Token = "0x4013B5C")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Scrollbar _scrollbar;

    [Token(Token = "0x4013B5D")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private RectOffset _padding;

    [Token(Token = "0x4013B5E")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private float _spacing;

    [Token(Token = "0x4013B5F")]
    [FieldOffset(Offset = "0x9C")]
    [SerializeField]
    private TextAnchor _childAlignment;

    [Token(Token = "0x4013B60")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    [Range(1f, 500f)]
    private float _scrollSpeedPixels;

    [Token(Token = "0x4013B61")]
    [FieldOffset(Offset = "0xA4")]
    [SerializeField]
    [Range(1f, 500f)]
    private float _defaultViewSize;

    [Token(Token = "0x4013B62")]
    [FieldOffset(Offset = "0xA8")]
    private bool _initialized;

    [Token(Token = "0x4013B63")]
    [FieldOffset(Offset = "0xA9")]
    private bool _active;

    [Token(Token = "0x4013B64")]
    [FieldOffset(Offset = "0xB0")]
    private RectTransform _content;

    [Token(Token = "0x4013B65")]
    [FieldOffset(Offset = "0xB8")]
    private RectTransform _rebuildContainer;

    [Token(Token = "0x4013B66")]
    [FieldOffset(Offset = "0xC0")]
    private ICollectionCache _cache;

    [Token(Token = "0x4013B67")]
    [FieldOffset(Offset = "0xC8")]
    private bool _hasScrollBar;

    [Token(Token = "0x4013B68")]
    [FieldOffset(Offset = "0xCC")]
    private int _currentItemIndex;

    [Token(Token = "0x4013B69")]
    [FieldOffset(Offset = "0xD0")]
    private Vector2 _targetSize;

    [Token(Token = "0x4013B6A")]
    [FieldOffset(Offset = "0xD8")]
    private float _scrollPosition;

    [Token(Token = "0x4013B6B")]
    [FieldOffset(Offset = "0xDC")]
    private int _itemsCount;

    [Token(Token = "0x4013B6C")]
    [FieldOffset(Offset = "0xE0")]
    private readonly List<float> _viewSizes;

    [Token(Token = "0x4013B6D")]
    [FieldOffset(Offset = "0xE8")]
    private float _totalSize;

    [Token(Token = "0x4013B6E")]
    [FieldOffset(Offset = "0xEC")]
    private float _contentSize;

    [Token(Token = "0x4013B6F")]
    [FieldOffset(Offset = "0xF0")]
    private float _paddedContentSize;

    [Token(Token = "0x4013B70")]
    [FieldOffset(Offset = "0xF4")]
    private bool _justUpdated;

    [Token(Token = "0x4013B71")]
    [FieldOffset(Offset = "0xF8")]
    private (float FirstPadding, float SecondPadding) _paddings;

    [Token(Token = "0x4013B72")]
    [FieldOffset(Offset = "0x100")]
    private bool _updateRequired;

    [Token(Token = "0x4013B73")]
    [FieldOffset(Offset = "0x101")]
    private bool _scrollBarActive;

    [Token(Token = "0x4013B74")]
    [FieldOffset(Offset = "0x108")]
    private Func<int, UIElement> _viewGetter;

    [Token(Token = "0x4013B75")]
    [FieldOffset(Offset = "0x110")]
    private Func<int, Vector2?> _viewSizeGetter;

    [Token(Token = "0x4013B76")]
    [FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private float NormalizedScrollPosition__BackingField;

    [Token(Token = "0x17003ACF")]
    public float NormalizedScrollPosition
    {
        [Token(Token = "0x6017335")]
        [Address(RVA = "0x17873A0", Offset = "0x1785DA0", VA = "0x1817873A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06017335 nativeRVA=0x17873A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NormalizedScrollPosition__BackingField;
        }
        [Token(Token = "0x6017336")]
        [Address(RVA = "0x17873B0", Offset = "0x1785DB0", VA = "0x1817873B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06017336 nativeRVA=0x17873B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.NormalizedScrollPosition__BackingField = value;
        }
    }

    [Token(Token = "0x17003AD0")]
    private float ScrollPosition
    {
        [Token(Token = "0x6017337")]
        [Address(RVA = "0x12BED50", Offset = "0x12BD750", VA = "0x1812BED50")]
        get
        {
            // Reimplemented token=0x06017337 nativeRVA=0x12BED50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._scrollPosition;
        }
        [Token(Token = "0x6017338")]
        [Address(RVA = "0x17873C0", Offset = "0x1785DC0", VA = "0x1817873C0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017338 token=0x6017338 RVA=0x17873C0"); }
    }

    [Token(Token = "0x6017339")]
    [Address(RVA = "0x1787490", Offset = "0x1785E90", VA = "0x181787490")]
    private void UpdateScrollBar()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017339 token=0x6017339 RVA=0x1787490");
    }

    [Token(Token = "0x601733A")]
    [Address(RVA = "0x1787580", Offset = "0x1785F80", VA = "0x181787580")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601733A token=0x601733A RVA=0x1787580");
    }

    [Token(Token = "0x601733B")]
    [Address(RVA = "0x1787610", Offset = "0x1786010", VA = "0x181787610", Slot = "19")]
    public void OnScroll(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601733B token=0x601733B RVA=0x1787610");
    }

    [Token(Token = "0x601733C")]
    [Address(RVA = "0x1787660", Offset = "0x1786060", VA = "0x181787660")]
    public void ApplyScrollCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601733C token=0x601733C RVA=0x1787660");
    }

    [Token(Token = "0x601733D")]
    [Address(RVA = "0x1787900", Offset = "0x1786300", VA = "0x181787900")]
    private void Scroll(float deltaPixels)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601733D token=0x601733D RVA=0x1787900");
    }

    [Token(Token = "0x601733E")]
    public void Show<TItemType, TViewType>(
        BindableList<TItemType> data,
        LightScrollerViewFactory<TItemType, TViewType> viewTemplateFactory,
        LightScrollerDataTypeGetter<TItemType, Enum> dataTypeGetter,
        Action<TItemType, TViewType> showAction
    )
        where TViewType : UIElement
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601733E token=0x601733E RVA=unavailable");
    }

    [Token(Token = "0x601733F")]
    public void Show<TItemType, TViewType>(
        BindableList<TItemType> data,
        LightScrollerViewFactory<TItemType, TViewType> viewTemplateFactory,
        Action<TItemType, TViewType> showAction
    )
        where TViewType : UIElement
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601733F token=0x601733F RVA=unavailable");
    }

    [Token(Token = "0x6017340")]
    private void Show<TItemType>(BindableList<TItemType> data, Func<ICollectionCache> cacheFactory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017340 token=0x6017340 RVA=unavailable");
    }

    [Token(Token = "0x6017341")]
    [Address(RVA = "0x1787BC0", Offset = "0x17865C0", VA = "0x181787BC0")]
    public void SetScrollPosition(float position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017341 token=0x6017341 RVA=0x1787BC0");
    }

    [Token(Token = "0x6017342")]
    [Address(RVA = "0x1787D10", Offset = "0x1786710", VA = "0x181787D10")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017342 token=0x6017342 RVA=0x1787D10");
    }

    [Token(Token = "0x6017343")]
    [Address(RVA = "0x1788E90", Offset = "0x1787890", VA = "0x181788E90")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017343 token=0x6017343 RVA=0x1788E90");
    }

    [Token(Token = "0x6017344")]
    [Address(RVA = "0x1789310", Offset = "0x1787D10", VA = "0x181789310")]
    private float GetPaddedViewSize(int itemIndex, float transformSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017344 token=0x6017344 RVA=0x1789310");
    }

    [Token(Token = "0x6017345")]
    [Address(RVA = "0x17893E0", Offset = "0x1787DE0", VA = "0x1817893E0")]
    private void UpdateContent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017345 token=0x6017345 RVA=0x17893E0");
    }

    [Token(Token = "0x6017346")]
    [Address(RVA = "0x1789C30", Offset = "0x1788630", VA = "0x181789C30", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017346 token=0x6017346 RVA=0x1789C30");
    }

    [Token(Token = "0x6017347")]
    [Address(RVA = "0x1789CE0", Offset = "0x17886E0", VA = "0x181789CE0")]
    private float GetSize(RectTransform rectTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017347 token=0x6017347 RVA=0x1789CE0");
    }

    [Token(Token = "0x6017348")]
    [Address(RVA = "0x1789E90", Offset = "0x1788890", VA = "0x181789E90")]
    private float GetValue(Vector2 vector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017348 token=0x6017348 RVA=0x1789E90");
    }

    [Token(Token = "0x6017349")]
    [Address(RVA = "0x1789EC0", Offset = "0x17888C0", VA = "0x181789EC0")]
    public LightScroller()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017349 token=0x6017349 RVA=0x1789EC0");
    }

    [Token(Token = "0x601734A")]
    [Address(RVA = "0x1789FA0", Offset = "0x17889A0", VA = "0x181789FA0")]
    [CompilerGenerated]
    private bool _003CUpdateContent_003Eg__CheckItemIndex_007C56_0(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601734A token=0x601734A RVA=0x1789FA0");
    }

    [Token(Token = "0x601734B")]
    [Address(RVA = "0x1789FC0", Offset = "0x17889C0", VA = "0x181789FC0")]
    [CompilerGenerated]
    private float _003CUpdateContent_003Eg__AddView_007C56_1(int itemIndex, bool putFirst)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601734B token=0x601734B RVA=0x1789FC0");
    }
}
