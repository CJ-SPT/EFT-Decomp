// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DG.Tweening;
using EFT.Interactive;
using EFT.Utilities;
using EFT.Visual;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20024BD")]
public sealed class MultiObjectAmbiance : InteractiveAmbianceObject<MultiObjectAmbiance.AmbianceAffectedObjects>
{
    [Serializable]
    [Token(Token = "0x20024BE")]
    public sealed class AmbianceAffectedObjects
    {
        [Token(Token = "0x400CF81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public List<ControlledObject> ControlledObjects;

        [Token(Token = "0x400CF82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float TransitionTime;

        [Token(Token = "0x400CF83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float RandomRange;

        [Token(Token = "0x400CF84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Ease TransitionType;

        [Token(Token = "0x400CF85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        private float _currentTransitionTime;

        [Token(Token = "0x600E744")]
        [Address(RVA = "0xCE01C0", Offset = "0xCDEBC0", VA = "0x180CE01C0")]
        public void PerformTransition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E744 token=0x600E744 RVA=0xCE01C0");
        }

        [Token(Token = "0x600E745")]
        [Address(RVA = "0xCE0470", Offset = "0xCDEE70", VA = "0x180CE0470")]
        public float GetTime(bool update)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E745 token=0x600E745 RVA=0xCE0470");
        }

        [Token(Token = "0x600E746")]
        [Address(RVA = "0xCE04E0", Offset = "0xCDEEE0", VA = "0x180CE04E0")]
        public void Disable()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E746 token=0x600E746 RVA=0xCE04E0");
        }

        [Token(Token = "0x600E747")]
        [Address(RVA = "0xCE0650", Offset = "0xCDF050", VA = "0x180CE0650")]
        public void Destroy()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E747 token=0x600E747 RVA=0xCE0650");
        }

        [Token(Token = "0x600E748")]
        [Address(RVA = "0xCE07C0", Offset = "0xCDF1C0", VA = "0x180CE07C0")]
        public AmbianceAffectedObjects()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E748 token=0x600E748 RVA=0xCE07C0");
        }
    }

    [Serializable]
    [Token(Token = "0x20024BF")]
    public abstract class AnimatedAmbianceAffectedObject : ControlledObject
    {
        [Token(Token = "0x400CF86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        protected string TweenId;

        [Token(Token = "0x400CF87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private string _propertyId;

        [Token(Token = "0x1700216A")]
        protected string PropertyId
        {
            [Token(Token = "0x600E749")]
            [Address(RVA = "0xCE0890", Offset = "0xCDF290", VA = "0x180CE0890")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E749 token=0x600E749 RVA=0xCE0890"); }
            [Token(Token = "0x600E74A")]
            [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E74A token=0x600E74A RVA=0x7246B0"); }
        }

        [Token(Token = "0x600E74B")]
        [Address(RVA = "0xCE0930", Offset = "0xCDF330", VA = "0x180CE0930")]
        protected string GetObjectId(UnityEngine.Object obj, [Optional] string propertyId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E74B token=0x600E74B RVA=0xCE0930");
        }

        [Token(Token = "0x600E74C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        protected AnimatedAmbianceAffectedObject()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E74C token=0x600E74C RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20024C0")]
    public abstract class LoopedAmbianceAffectedObject<TUnityObject, TLoopedAmbiance> : AnimatedAmbianceAffectedObject
        where TUnityObject : UnityEngine.Object
        where TLoopedAmbiance : LoopedAmbianceAffectedObject<TUnityObject, TLoopedAmbiance>
    {
        [Token(Token = "0x400CF88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool Loop;

        [Token(Token = "0x400CF89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TLoopedAmbiance LoopEffect;

        [Token(Token = "0x400CF8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TUnityObject AffectedObject;

        [Token(Token = "0x400CF8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [SerializeField]
        [HideInInspector]
        private bool _secondaryAction;

        [Token(Token = "0x600E74D")]
        public void LoopTween(Tween tween, TUnityObject target, [Optional] string propertyName, params Tween[] extraTweens)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E74D token=0x600E74D RVA=unavailable");
        }

        [Token(Token = "0x600E74E")]
        public override void Disable()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E74E token=0x600E74E RVA=unavailable");
        }

        [Token(Token = "0x600E74F")]
        public override void Destroy()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E74F token=0x600E74F RVA=unavailable");
        }

        [Token(Token = "0x600E750")]
        protected virtual void InitTween(Tween tween)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E750 token=0x600E750 RVA=unavailable");
        }

        [Token(Token = "0x600E751")]
        protected virtual void InitLoopEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E751 token=0x600E751 RVA=unavailable");
        }

        [Token(Token = "0x600E752")]
        private void LoopEffectChanged()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E752 token=0x600E752 RVA=unavailable");
        }

        [Token(Token = "0x600E753")]
        protected bool SecondaryAction()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E753 token=0x600E753 RVA=unavailable");
        }

        [Token(Token = "0x600E754")]
        protected LoopedAmbianceAffectedObject()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E754 token=0x600E754 RVA=unavailable");
        }

        [Token(Token = "0x600E755")]
        [CompilerGenerated]
        private void _003CLoopTween_003Eb__4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E755 token=0x600E755 RVA=unavailable");
        }
    }

    [Serializable]
    [Token(Token = "0x20024C1")]
    public class AffectedMultiShaders : AmbianceAffectedShader
    {
        [Token(Token = "0x400CF8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public List<GameObject> ExtraShaders;

        [Token(Token = "0x400CF8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private Material[] _extraMaterials;

        [Token(Token = "0x600E756")]
        [Address(RVA = "0xCE0AB0", Offset = "0xCDF4B0", VA = "0x180CE0AB0", Slot = "8")]
        protected override void InitLoopEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E756 token=0x600E756 RVA=0xCE0AB0");
        }

        [Token(Token = "0x600E757")]
        [Address(RVA = "0xCE0C90", Offset = "0xCDF690", VA = "0x180CE0C90", Slot = "7")]
        protected override void InitTween(Tween tween)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E757 token=0x600E757 RVA=0xCE0C90");
        }

        [Token(Token = "0x600E758")]
        [Address(RVA = "0xCE0D80", Offset = "0xCDF780", VA = "0x180CE0D80")]
        private void EnsureExtraMaterialsCached()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E758 token=0x600E758 RVA=0xCE0D80");
        }

        [Token(Token = "0x600E759")]
        [Address(RVA = "0xCE10D0", Offset = "0xCDFAD0", VA = "0x180CE10D0")]
        private void SyncExtraMaterialsFromMain()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E759 token=0x600E759 RVA=0xCE10D0");
        }

        [Token(Token = "0x600E75A")]
        [Address(RVA = "0xCE1450", Offset = "0xCDFE50", VA = "0x180CE1450")]
        public AffectedMultiShaders()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E75A token=0x600E75A RVA=0xCE1450");
        }
    }

    [Serializable]
    [Token(Token = "0x20024C2")]
    public class AmbianceAffectedShader : LoopedAmbianceAffectedObject<GameObject, AmbianceAffectedShader>
    {
        [Token(Token = "0x400CF8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public string PropertyName;

        [Token(Token = "0x400CF8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public int MaterialNumber;

        [Token(Token = "0x400CF90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
        public bool Float;

        [Token(Token = "0x400CF91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5D")]
        public bool Color;

        [Token(Token = "0x400CF92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5E")]
        public bool Random;

        [Token(Token = "0x400CF93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public float PropertyValue;

        [Token(Token = "0x400CF94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
        public Color PropertyColor;

        [Token(Token = "0x400CF95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public RandomBetweenFloats PropertyRandom;

        [Token(Token = "0x400CF96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        protected Material Material;

        [Token(Token = "0x600E75B")]
        [Address(RVA = "0xCE1540", Offset = "0xCDFF40", VA = "0x180CE1540", Slot = "4")]
        public override void PerformTransition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E75B token=0x600E75B RVA=0xCE1540");
        }

        [Token(Token = "0x600E75C")]
        [Address(RVA = "0xCE1A40", Offset = "0xCE0440", VA = "0x180CE1A40", Slot = "8")]
        protected override void InitLoopEffect()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E75C token=0x600E75C RVA=0xCE1A40");
        }

        [Token(Token = "0x600E75D")]
        [Address(RVA = "0xCE1AE0", Offset = "0xCE04E0", VA = "0x180CE1AE0")]
        public void SetColor()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E75D token=0x600E75D RVA=0xCE1AE0");
        }

        [Token(Token = "0x600E75E")]
        [Address(RVA = "0xCE1AF0", Offset = "0xCE04F0", VA = "0x180CE1AF0")]
        public void SetFloat()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E75E token=0x600E75E RVA=0xCE1AF0");
        }

        [Token(Token = "0x600E75F")]
        [Address(RVA = "0xCE1B00", Offset = "0xCE0500", VA = "0x180CE1B00")]
        public void SetRandom()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E75F token=0x600E75F RVA=0xCE1B00");
        }

        [Token(Token = "0x600E760")]
        [Address(RVA = "0xCE1B10", Offset = "0xCE0510", VA = "0x180CE1B10")]
        private void Clear()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E760 token=0x600E760 RVA=0xCE1B10");
        }

        [Token(Token = "0x600E761")]
        [Address(RVA = "0xCE1B20", Offset = "0xCE0520", VA = "0x180CE1B20")]
        public AmbianceAffectedShader()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E761 token=0x600E761 RVA=0xCE1B20");
        }
    }

    [Serializable]
    [Token(Token = "0x20024C3")]
    public sealed class AmbianceAffectedLight : LoopedAmbianceAffectedObject<Light, AmbianceAffectedLight>
    {
        [Token(Token = "0x400CF97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public float Intensity;

        [Token(Token = "0x400CF98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
        public bool ChangeColor;

        [Token(Token = "0x400CF99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public Color Color;

        [Token(Token = "0x600E762")]
        [Address(RVA = "0xCE1B60", Offset = "0xCE0560", VA = "0x180CE1B60", Slot = "4")]
        public override void PerformTransition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E762 token=0x600E762 RVA=0xCE1B60");
        }

        [Token(Token = "0x600E763")]
        [Address(RVA = "0xCE1D70", Offset = "0xCE0770", VA = "0x180CE1D70")]
        public AmbianceAffectedLight()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E763 token=0x600E763 RVA=0xCE1D70");
        }
    }

    [Serializable]
    [Token(Token = "0x20024C4")]
    public sealed class AmbianceAffectedFlicker : ControlledObject
    {
        [Token(Token = "0x400CF9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LightFlicker AffectedFlicker;

        [Token(Token = "0x400CF9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool IsActive;

        [Token(Token = "0x600E764")]
        [Address(RVA = "0xCE1DA0", Offset = "0xCE07A0", VA = "0x180CE1DA0", Slot = "4")]
        public override void PerformTransition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E764 token=0x600E764 RVA=0xCE1DA0");
        }

        [Token(Token = "0x600E765")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
        public override void Disable()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E765 token=0x600E765 RVA=0x6C2000");
        }

        [Token(Token = "0x600E766")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        public override void Destroy()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E766 token=0x600E766 RVA=0x6C2000");
        }

        [Token(Token = "0x600E767")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public AmbianceAffectedFlicker()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E767 token=0x600E767 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20024C5")]
    public sealed class AmbianceAffectedGameObject : ControlledObject
    {
        [Token(Token = "0x400CF9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GameObject AffectedObject;

        [Token(Token = "0x400CF9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool IsActive;

        [Token(Token = "0x600E768")]
        [Address(RVA = "0xCE1DD0", Offset = "0xCE07D0", VA = "0x180CE1DD0", Slot = "4")]
        public override void PerformTransition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E768 token=0x600E768 RVA=0xCE1DD0");
        }

        [Token(Token = "0x600E769")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
        public override void Disable()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E769 token=0x600E769 RVA=0x6C2000");
        }

        [Token(Token = "0x600E76A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        public override void Destroy()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E76A token=0x600E76A RVA=0x6C2000");
        }

        [Token(Token = "0x600E76B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public AmbianceAffectedGameObject()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E76B token=0x600E76B RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20024C6")]
    public sealed class AmbianceAffectedLamp : ControlledObject
    {
        [Token(Token = "0x400CF9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LampController AffectedObject;

        [Token(Token = "0x400CF9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool Active;

        [Token(Token = "0x400CFA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public RandomBetweenFloats Flickering;

        [Token(Token = "0x400CFA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [Range(0f, 100f)]
        public float FlickeringChance;

        [Token(Token = "0x600E76C")]
        [Address(RVA = "0xCE1E00", Offset = "0xCE0800", VA = "0x180CE1E00", Slot = "4")]
        public override void PerformTransition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E76C token=0x600E76C RVA=0xCE1E00");
        }

        [Token(Token = "0x600E76D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
        public override void Disable()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E76D token=0x600E76D RVA=0x6C2000");
        }

        [Token(Token = "0x600E76E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        public override void Destroy()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E76E token=0x600E76E RVA=0x6C2000");
        }

        [Token(Token = "0x600E76F")]
        [Address(RVA = "0x8D1B40", Offset = "0x8D0540", VA = "0x1808D1B40")]
        public AmbianceAffectedLamp()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E76F token=0x600E76F RVA=0x8D1B40");
        }
    }

    [Serializable]
    [Token(Token = "0x20024C7")]
    public sealed class AmbianceAffectedComponent : ControlledObject
    {
        [Token(Token = "0x400CFA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MonoBehaviour AffectedComponent;

        [Token(Token = "0x400CFA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string MethodName;

        [Token(Token = "0x600E770")]
        [Address(RVA = "0xCE1F30", Offset = "0xCE0930", VA = "0x180CE1F30", Slot = "4")]
        public override void PerformTransition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E770 token=0x600E770 RVA=0xCE1F30");
        }

        [Token(Token = "0x600E771")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
        public override void Disable()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E771 token=0x600E771 RVA=0x6C2000");
        }

        [Token(Token = "0x600E772")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        public override void Destroy()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E772 token=0x600E772 RVA=0x6C2000");
        }

        [Token(Token = "0x600E773")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public AmbianceAffectedComponent()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E773 token=0x600E773 RVA=0x6C2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024C8")]
    [CompilerGenerated]
    private struct _003CPerformInteraction_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x400CFA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CFA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400CFA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MultiObjectAmbiance _003C_003E4__this;

        [Token(Token = "0x400CFA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ELightStatus status;

        [Token(Token = "0x400CFA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600E774")]
        [Address(RVA = "0xCE1F70", Offset = "0xCE0970", VA = "0x180CE1F70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E774 token=0x600E774 RVA=0xCE1F70");
        }

        [Token(Token = "0x600E775")]
        [Address(RVA = "0xCE2310", Offset = "0xCE0D10", VA = "0x180CE2310", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E775 token=0x600E775 RVA=0xCE2310");
        }
    }

    [Token(Token = "0x600E73F")]
    [Address(RVA = "0xCDFA60", Offset = "0xCDE460", VA = "0x180CDFA60", Slot = "14")]
    [AsyncStateMachine(typeof(_003CPerformInteraction_003Ed__10))]
    public override Task<bool> PerformInteraction(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E73F token=0x600E73F RVA=0xCDFA60");
    }

    [Token(Token = "0x600E740")]
    [Address(RVA = "0xCDFBF0", Offset = "0xCDE5F0", VA = "0x180CDFBF0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E740 token=0x600E740 RVA=0xCDFBF0");
    }

    [Token(Token = "0x600E741")]
    [Address(RVA = "0xCDFE60", Offset = "0xCDE860", VA = "0x180CDFE60", Slot = "18")]
    protected override void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E741 token=0x600E741 RVA=0xCDFE60");
    }

    [Token(Token = "0x600E742")]
    [Address(RVA = "0xCE0110", Offset = "0xCDEB10", VA = "0x180CE0110")]
    public MultiObjectAmbiance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E742 token=0x600E742 RVA=0xCE0110");
    }

    [Token(Token = "0x600E743")]
    [Address(RVA = "0xCE0170", Offset = "0xCDEB70", VA = "0x180CE0170")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task<bool> _003C_003En__0(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E743 token=0x600E743 RVA=0xCE0170");
    }
}
