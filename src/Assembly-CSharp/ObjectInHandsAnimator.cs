// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using AnimationEventSystem;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x20008DC")]
[Obfuscation(Exclude = true)]
public abstract class ObjectInHandsAnimator
{
    [Token(Token = "0x20008DD")]
    public enum PlayerState
    {
        [Token(Token = "0x4003376")]
        None,

        [Token(Token = "0x4003377")]
        Idle,

        [Token(Token = "0x4003378")]
        Jump,

        [Token(Token = "0x4003379")]
        Sprint,

        [Token(Token = "0x400337A")]
        Prone,
    }

    [Token(Token = "0x400336E")]
    [FieldOffset(Offset = "0x10")]
    private bool _inventoryLocked;

    [Token(Token = "0x400336F")]
    public const int LACTION_DROP_BACKPACK_INDEX = 300;

    [Token(Token = "0x4003370")]
    public const int LACTION_PICKUP_INDEX = 1;

    [Token(Token = "0x4003371")]
    [FieldOffset(Offset = "0x18")]
    protected Func<IAnimator> _animatorGetter;

    [Token(Token = "0x4003372")]
    [FieldOffset(Offset = "0x20")]
    protected int _animatorLayersCount;

    [Token(Token = "0x4003373")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<IEventsConsumer> _eventsConsumers;

    [Token(Token = "0x4003374")]
    [FieldOffset(Offset = "0x30")]
    private readonly HashSet<int> _existedParameters;

    [Token(Token = "0x17000A09")]
    public IAnimator Animator
    {
        [Token(Token = "0x6003E69")]
        [Address(RVA = "0xF938D0", Offset = "0xF922D0", VA = "0x180F938D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E69 token=0x6003E69 RVA=0xF938D0"); }
    }

    [Token(Token = "0x17000A0A")]
    public bool IsInInteraction
    {
        [Token(Token = "0x6003E6A")]
        [Address(RVA = "0x1D14440", Offset = "0x1D12E40", VA = "0x181D14440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E6A token=0x6003E6A RVA=0x1D14440"); }
    }

    [Token(Token = "0x17000A0B")]
    public bool IsInInventory
    {
        [Token(Token = "0x6003E6B")]
        [Address(RVA = "0x1D14520", Offset = "0x1D12F20", VA = "0x181D14520")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E6B token=0x6003E6B RVA=0x1D14520"); }
    }

    [Token(Token = "0x17000A0C")]
    public bool IsInventoryLocked
    {
        [Token(Token = "0x6003E6C")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        get
        {
            // Reimplemented token=0x06003E6C nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._inventoryLocked;
        }
    }

    [Token(Token = "0x17000A0D")]
    public virtual Action FireEventAction
    {
        [Token(Token = "0x6003E6D")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get
        {
            // Reimplemented token=0x06003E6D nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x6003E6E")]
    [Address(RVA = "0x1D14600", Offset = "0x1D13000", VA = "0x181D14600")]
    public void AnimatorEventHandler(int functionNameHash, AnimationEventParameter parameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E6E token=0x6003E6E RVA=0x1D14600");
    }

    [Token(Token = "0x6003E6F")]
    [Address(RVA = "0x1D14670", Offset = "0x1D13070", VA = "0x181D14670")]
    public void Gesture(EInteraction index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E6F token=0x6003E6F RVA=0x1D14670");
    }

    [Token(Token = "0x6003E70")]
    [Address(RVA = "0x1D14960", Offset = "0x1D13360", VA = "0x181D14960")]
    public void ShowCompass(bool show)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E70 token=0x6003E70 RVA=0x1D14960");
    }

    [Token(Token = "0x6003E71")]
    [Address(RVA = "0x1D14B20", Offset = "0x1D13520", VA = "0x181D14B20")]
    public void ShowRadioTransmitter(bool show)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E71 token=0x6003E71 RVA=0x1D14B20");
    }

    [Token(Token = "0x6003E72")]
    [Address(RVA = "0x1D14CE0", Offset = "0x1D136E0", VA = "0x181D14CE0")]
    public void AddEventsConsumer([NotNull] IEventsConsumer eventsConsumer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E72 token=0x6003E72 RVA=0x1D14CE0");
    }

    [Token(Token = "0x6003E73")]
    [Address(RVA = "0x1D14DA0", Offset = "0x1D137A0", VA = "0x181D14DA0")]
    public void RemoveEventsConsumer([NotNull] IEventsConsumer eventsConsumer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E73 token=0x6003E73 RVA=0x1D14DA0");
    }

    [Token(Token = "0x6003E74")]
    [Address(RVA = "0x1D14E00", Offset = "0x1D13800", VA = "0x181D14E00", Slot = "5")]
    public virtual void SetAnimatorGetter(Func<IAnimator> getter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E74 token=0x6003E74 RVA=0x1D14E00");
    }

    [Token(Token = "0x6003E75")]
    [Address(RVA = "0x1D15110", Offset = "0x1D13B10", VA = "0x181D15110")]
    protected bool HasParameter(int parameterHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E75 token=0x6003E75 RVA=0x1D15110");
    }

    [Token(Token = "0x6003E76")]
    [Address(RVA = "0x1D15170", Offset = "0x1D13B70", VA = "0x181D15170")]
    public void SetPlayerState(PlayerState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E76 token=0x6003E76 RVA=0x1D15170");
    }

    [Token(Token = "0x6003E77")]
    [Address(RVA = "0x1D152E0", Offset = "0x1D13CE0", VA = "0x181D152E0")]
    public void SetPatrol(bool b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E77 token=0x6003E77 RVA=0x1D152E0");
    }

    [Token(Token = "0x6003E78")]
    [Address(RVA = "0x1D153D0", Offset = "0x1D13DD0", VA = "0x181D153D0")]
    public void SkipTime(float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E78 token=0x6003E78 RVA=0x1D153D0");
    }

    [Token(Token = "0x6003E79")]
    [Address(RVA = "0x1D15450", Offset = "0x1D13E50", VA = "0x181D15450")]
    public bool CurrentStateNameIs(int layer, string sname)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E79 token=0x6003E79 RVA=0x1D15450");
    }

    [Token(Token = "0x6003E7A")]
    [Address(RVA = "0x1D15520", Offset = "0x1D13F20", VA = "0x181D15520")]
    public void SetLayerWeight(int layerid, int p2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E7A token=0x6003E7A RVA=0x1D15520");
    }

    [Token(Token = "0x6003E7B")]
    [Address(RVA = "0x1D155B0", Offset = "0x1D13FB0", VA = "0x181D155B0")]
    public void SetLayerWeight(int layerId, float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E7B token=0x6003E7B RVA=0x1D155B0");
    }

    [Token(Token = "0x6003E7C")]
    [Address(RVA = "0x1D15640", Offset = "0x1D14040", VA = "0x181D15640")]
    public void SetLayerWeight(string layerName, int p2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E7C token=0x6003E7C RVA=0x1D15640");
    }

    [Token(Token = "0x6003E7D")]
    [Address(RVA = "0x1D15720", Offset = "0x1D14120", VA = "0x181D15720")]
    public void ResetLeftHand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E7D token=0x6003E7D RVA=0x1D15720");
    }

    [Token(Token = "0x6003E7E")]
    [Address(RVA = "0x1D15810", Offset = "0x1D14210", VA = "0x181D15810")]
    public void SetInventory(bool open)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E7E token=0x6003E7E RVA=0x1D15810");
    }

    [Token(Token = "0x6003E7F")]
    [Address(RVA = "0x93BD00", Offset = "0x93A700", VA = "0x18093BD00")]
    public void LockInventory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E7F token=0x6003E7F RVA=0x93BD00");
    }

    [Token(Token = "0x6003E80")]
    [Address(RVA = "0xF0B7E0", Offset = "0xF0A1E0", VA = "0x180F0B7E0")]
    public void UnlockInventory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E80 token=0x6003E80 RVA=0xF0B7E0");
    }

    [Token(Token = "0x6003E81")]
    [Address(RVA = "0x1D15920", Offset = "0x1D14320", VA = "0x181D15920")]
    public void SetActiveParam(bool active, bool resetLeftHand = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E81 token=0x6003E81 RVA=0x1D15920");
    }

    [Token(Token = "0x6003E82")]
    [Address(RVA = "0x1D15A40", Offset = "0x1D14440", VA = "0x181D15A40")]
    public void SetFastHide(bool fastHide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E82 token=0x6003E82 RVA=0x1D15A40");
    }

    [Token(Token = "0x6003E83")]
    [Address(RVA = "0x1D15B30", Offset = "0x1D14530", VA = "0x181D15B30")]
    public void SetQuickFire(bool quickFire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E83 token=0x6003E83 RVA=0x1D15B30");
    }

    [Token(Token = "0x6003E84")]
    [Address(RVA = "0x1D15C20", Offset = "0x1D14620", VA = "0x181D15C20")]
    public void SetPointOfViewOnSpawn(EPointOfView pointOfView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E84 token=0x6003E84 RVA=0x1D15C20");
    }

    [Token(Token = "0x6003E85")]
    [Address(RVA = "0x1D15D30", Offset = "0x1D14730", VA = "0x181D15D30")]
    public void SetAnimationSpeed(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E85 token=0x6003E85 RVA=0x1D15D30");
    }

    [Token(Token = "0x6003E86")]
    [Address(RVA = "0x1D15DB0", Offset = "0x1D147B0", VA = "0x181D15DB0")]
    public void SetLActionIndex(int actionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E86 token=0x6003E86 RVA=0x1D15DB0");
    }

    [Token(Token = "0x6003E87")]
    [Address(RVA = "0x1D15EA0", Offset = "0x1D148A0", VA = "0x181D15EA0")]
    public void SetDeflected(bool b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E87 token=0x6003E87 RVA=0x1D15EA0");
    }

    [Token(Token = "0x6003E88")]
    [Address(RVA = "0x1D15FB0", Offset = "0x1D149B0", VA = "0x181D15FB0")]
    public void SetMeleeSpeed(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E88 token=0x6003E88 RVA=0x1D15FB0");
    }

    [Token(Token = "0x6003E89")]
    [Address(RVA = "0x1D160B0", Offset = "0x1D14AB0", VA = "0x181D160B0")]
    public float GetAnimatorParameter(int hash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E89 token=0x6003E89 RVA=0x1D160B0");
    }

    [Token(Token = "0x6003E8A")]
    [Address(RVA = "0x1D16130", Offset = "0x1D14B30", VA = "0x181D16130")]
    public float GetLeftHandProgress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E8A token=0x6003E8A RVA=0x1D16130");
    }

    [Token(Token = "0x6003E8B")]
    [Address(RVA = "0x1D161E0", Offset = "0x1D14BE0", VA = "0x181D161E0")]
    public float GetLayerWeight(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E8B token=0x6003E8B RVA=0x1D161E0");
    }

    [Token(Token = "0x6003E8C")]
    [Address(RVA = "0x1D16270", Offset = "0x1D14C70", VA = "0x181D16270")]
    protected ObjectInHandsAnimator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E8C token=0x6003E8C RVA=0x1D16270");
    }
}
