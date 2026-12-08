// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x200256D")]
public abstract class ProduceViewBase<TItemsProducer, TProductionScheme> : UIElement, IProduceView
    where TItemsProducer : ItemsProducerBase
    where TProductionScheme : BaseHideoutScheme
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200256E")]
    [CompilerGenerated]
    private struct _003CCancelProducing_003Ed__45 : IAsyncStateMachine
    {
        [Token(Token = "0x400D2E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D2E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D2E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ProduceViewBase<TItemsProducer, TProductionScheme> _003C_003E4__this;

        [Token(Token = "0x400D2E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600EB95")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB95 token=0x600EB95 RVA=unavailable");
        }

        [Token(Token = "0x600EB96")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB96 token=0x600EB96 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200256F")]
    [CompilerGenerated]
    private struct _003CGetProducedItemsAsync_003Ed__46 : IAsyncStateMachine
    {
        [Token(Token = "0x400D2EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D2EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D2EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ProduceViewBase<TItemsProducer, TProductionScheme> _003C_003E4__this;

        [Token(Token = "0x400D2ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600EB97")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB97 token=0x600EB97 RVA=unavailable");
        }

        [Token(Token = "0x600EB98")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB98 token=0x600EB98 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002570")]
    [CompilerGenerated]
    private struct _003CRestartProducing_003Ed__44 : IAsyncStateMachine
    {
        [Token(Token = "0x400D2EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D2EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D2F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ProduceViewBase<TItemsProducer, TProductionScheme> _003C_003E4__this;

        [Token(Token = "0x400D2F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600EB99")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB99 token=0x600EB99 RVA=unavailable");
        }

        [Token(Token = "0x600EB9A")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB9A token=0x600EB9A RVA=unavailable");
        }
    }

    [Token(Token = "0x400D2D5")]
    protected const string REQUIREMENTS_NOT_FULFILLED = "hideout/Requirements are not fulfilled";

    [Token(Token = "0x400D2D6")]
    protected const string OUT_OF_FUEL = "hideout/Cannot start production without the fuel in Generator";

    [Token(Token = "0x400D2D7")]
    protected const string OTHER_ITEMS_READY = "hideout/Take crafted items";

    [Token(Token = "0x400D2D8")]
    protected const string RAGFAIR_UNAVAILABLE = "ragfair/Flea market is not available now";

    [Token(Token = "0x400D2D9")]
    protected const string HAVE_ALL_ITEMS = "Hideout/Craft/HaveAllCraftItems";

    [Token(Token = "0x400D2DA")]
    protected const string CANT_BUY_FIR_ITEMS = "Hideout/Craft/CantBuyFIRItems";

    [Token(Token = "0x400D2DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected Dictionary<EProductionState, List<GameObject>> _stateActiveObjects;

    [Token(Token = "0x400D2DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected DefaultUIButton _restartButton;

    [Token(Token = "0x400D2DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected DefaultUIButton _cancelButton;

    [Token(Token = "0x400D2DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private InteractableElement _electricityNeededIcon;

    [Token(Token = "0x400D2DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool GettingItems__BackingField;

    [Token(Token = "0x400D2E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private InventoryController InventoryController__BackingField;

    [Token(Token = "0x400D2E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private ItemUiContext ItemUiContext__BackingField;

    [Token(Token = "0x400D2E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private TItemsProducer Producer__BackingField;

    [Token(Token = "0x400D2E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private TProductionScheme Scheme__BackingField;

    [Token(Token = "0x400D2E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<string> OnStartProducing__BackingField;

    [Token(Token = "0x400D2E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<string> OnGetProducedItems__BackingField;

    [Token(Token = "0x170021FC")]
    protected bool GettingItems
    {
        [Token(Token = "0x600EB7E")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB7E token=0x600EB7E RVA=unavailable"); }
        [Token(Token = "0x600EB7F")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB7F token=0x600EB7F RVA=unavailable"); }
    }

    [Token(Token = "0x170021FD")]
    protected InventoryController InventoryController
    {
        [Token(Token = "0x600EB80")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB80 token=0x600EB80 RVA=unavailable"); }
        [Token(Token = "0x600EB81")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB81 token=0x600EB81 RVA=unavailable"); }
    }

    [Token(Token = "0x170021FE")]
    protected ItemUiContext ItemUiContext
    {
        [Token(Token = "0x600EB82")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB82 token=0x600EB82 RVA=unavailable"); }
        [Token(Token = "0x600EB83")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB83 token=0x600EB83 RVA=unavailable"); }
    }

    [Token(Token = "0x170021FF")]
    protected TItemsProducer Producer
    {
        [Token(Token = "0x600EB84")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB84 token=0x600EB84 RVA=unavailable"); }
        [Token(Token = "0x600EB85")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB85 token=0x600EB85 RVA=unavailable"); }
    }

    [Token(Token = "0x17002200")]
    protected TProductionScheme Scheme
    {
        [Token(Token = "0x600EB86")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB86 token=0x600EB86 RVA=unavailable"); }
        [Token(Token = "0x600EB87")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB87 token=0x600EB87 RVA=unavailable"); }
    }

    [Token(Token = "0x17002201")]
    protected Action<string> OnStartProducing
    {
        [Token(Token = "0x600EB88")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB88 token=0x600EB88 RVA=unavailable"); }
        [Token(Token = "0x600EB89")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB89 token=0x600EB89 RVA=unavailable"); }
    }

    [Token(Token = "0x17002202")]
    protected Action<string> OnGetProducedItems
    {
        [Token(Token = "0x600EB8A")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB8A token=0x600EB8A RVA=unavailable"); }
        [Token(Token = "0x600EB8B")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB8B token=0x600EB8B RVA=unavailable"); }
    }

    [Token(Token = "0x17002203")]
    protected abstract bool ShowItemsListWindow
    {
        [Token(Token = "0x600EB8C")]
        get;
    }

    [Token(Token = "0x600EB8D")]
    public virtual void UpdateView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB8D token=0x600EB8D RVA=unavailable");
    }

    [Token(Token = "0x600EB8E")]
    protected void Show(
        ItemUiContext itemUiContext,
        InventoryController inventoryController,
        TProductionScheme scheme,
        TItemsProducer producer,
        Action<string> onStartProducing,
        Action<string> getProducedItems
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB8E token=0x600EB8E RVA=unavailable");
    }

    [Token(Token = "0x600EB8F")]
    protected void GetProducedItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB8F token=0x600EB8F RVA=unavailable");
    }

    [Token(Token = "0x600EB90")]
    protected void ApplyState(EProductionState state, Dictionary<EProductionState, List<GameObject>> _stateActiveObjects)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB90 token=0x600EB90 RVA=unavailable");
    }

    [Token(Token = "0x600EB91")]
    [AsyncStateMachine(typeof(ProduceViewBase<,>._003CRestartProducing_003Ed__44))]
    protected Task RestartProducing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB91 token=0x600EB91 RVA=unavailable");
    }

    [Token(Token = "0x600EB92")]
    [AsyncStateMachine(typeof(ProduceViewBase<,>._003CCancelProducing_003Ed__45))]
    protected Task CancelProducing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB92 token=0x600EB92 RVA=unavailable");
    }

    [Token(Token = "0x600EB93")]
    [AsyncStateMachine(typeof(ProduceViewBase<,>._003CGetProducedItemsAsync_003Ed__46))]
    private Task GetProducedItemsAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB93 token=0x600EB93 RVA=unavailable");
    }

    [Token(Token = "0x600EB94")]
    protected ProduceViewBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EB94 token=0x600EB94 RVA=unavailable");
    }
}
