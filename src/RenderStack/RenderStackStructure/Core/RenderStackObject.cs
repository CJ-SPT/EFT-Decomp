// REIMPLEMENTED GAME SOURCE. Original object/observer declarations and native-backed managed bodies.
// Evidence: evidence/renderstack-object-observer-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003C5")]
public abstract class RenderStackObject : MonoBehaviour
{
    [Token(Token = "0x17000935")]
    public bool IsEnabled
    {
        [Token(Token = "0x6001968")]
        [Address(RVA = "0x4A82BB0", Offset = "0x4A815B0", VA = "0x184A82BB0")]
        get
        {
            // Reimplemented token=0x06001968; native variants in evidence/renderstack-object-observer-native.json.
            // Evidence: evidence/renderstack-object-observer-recovery.json.
            return enabled && gameObject.activeInHierarchy;
        }
    }

    [Token(Token = "0x6001969")]
    public abstract void Refresh();

    [Token(Token = "0x600196A")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
    internal static bool IsSceneInstance(Component component)
    {
        // Reimplemented token=0x0600196A; native variants in evidence/renderstack-object-observer-native.json.
        // Evidence: evidence/renderstack-object-observer-recovery.json.
        return true;
    }

    [Token(Token = "0x600196B")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected RenderStackObject()
    {
        // Reimplemented token=0x0600196B; native variants in evidence/renderstack-object-observer-native.json.
        // Evidence: evidence/renderstack-object-observer-recovery.json.
    }
}

[Token(Token = "0x20003C6")]
public abstract class RenderStackObject<TSelf, THost> : RenderStackObject
    where TSelf : RenderStackObject<TSelf, THost>
    where THost : class, IRenderStackObjectHost<TSelf>
{
    [Token(Token = "0x17000936")]
    protected static THost Host
    {
        [Token(Token = "0x600196C")]
        get
        {
            // Reimplemented token=0x0600196C; native variants in evidence/renderstack-object-observer-native.json.
            // Evidence: evidence/renderstack-object-observer-recovery.json.
            return RenderStackInstance.GetFeature<THost>();
        }
    }

    [Token(Token = "0x600196D")]
    public override void Refresh()
    {
        // Reimplemented token=0x0600196D; native variants in evidence/renderstack-object-observer-native.json.
        // Evidence: evidence/renderstack-object-observer-recovery.json.
        Host?.Changed((TSelf)this);
    }

    [Token(Token = "0x600196E")]
    protected virtual void OnEnable()
    {
        // Reimplemented token=0x0600196E; native variants in evidence/renderstack-object-observer-native.json.
        // Evidence: evidence/renderstack-object-observer-recovery.json.
        Host?.Register((TSelf)this);
    }

    [Token(Token = "0x600196F")]
    protected virtual void OnDisable()
    {
        // Reimplemented token=0x0600196F; native variants in evidence/renderstack-object-observer-native.json.
        // Evidence: evidence/renderstack-object-observer-recovery.json.
        Host?.Unregister((TSelf)this);
    }

    [Token(Token = "0x6001970")]
    protected RenderStackObject()
    {
        // Reimplemented token=0x06001970; native variants in evidence/renderstack-object-observer-native.json.
        // Evidence: evidence/renderstack-object-observer-recovery.json.
    }
}
