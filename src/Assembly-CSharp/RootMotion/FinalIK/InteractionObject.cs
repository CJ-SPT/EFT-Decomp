// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x2001513")]
[HelpURL("https://www.youtube.com/watch?v=r5jiZnsDH3M")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Interaction System/Interaction Object")]
public class InteractionObject : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2001514")]
    public class InteractionEvent
    {
        [Token(Token = "0x4008097")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("The time of the event since interaction start.")]
        public float time;

        [Token(Token = "0x4008098")]
        [FieldOffset(Offset = "0x14")]
        [Tooltip(
            "If true, the interaction will be paused on this event. The interaction can be resumed by InteractionSystem.ResumeInteraction() or InteractionSystem.ResumeAll;"
        )]
        public bool pause;

        [Token(Token = "0x4008099")]
        [FieldOffset(Offset = "0x15")]
        [Tooltip(
            "If true, the object will be parented to the effector bone on this event. Note that picking up like this can be done by only a single effector at a time. If you wish to pick up an object with both hands, see the Interaction PickUp2Handed demo scene."
        )]
        public bool pickUp;

        [Token(Token = "0x400809A")]
        [FieldOffset(Offset = "0x18")]
        [Tooltip("The animations called on this event.")]
        public AnimatorEvent[] animations;

        [Token(Token = "0x400809B")]
        [FieldOffset(Offset = "0x20")]
        [Tooltip("The messages sent on this event using GameObject.SendMessage().")]
        public Message[] messages;

        [Token(Token = "0x60088CE")]
        [Address(RVA = "0x23F5140", Offset = "0x23F3B40", VA = "0x1823F5140")]
        public void Activate(Transform t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088CE token=0x60088CE RVA=0x23F5140");
        }

        [Token(Token = "0x60088CF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public InteractionEvent()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088CF token=0x60088CF RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2001515")]
    public class Message
    {
        [Token(Token = "0x400809C")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("The name of the function called.")]
        public string function;

        [Token(Token = "0x400809D")]
        [FieldOffset(Offset = "0x18")]
        [Tooltip("The recipient game object.")]
        public GameObject recipient;

        [Token(Token = "0x400809E")]
        private const string empty = "";

        [Token(Token = "0x60088D0")]
        [Address(RVA = "0x23F5200", Offset = "0x23F3C00", VA = "0x1823F5200")]
        public void Send(Transform t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088D0 token=0x60088D0 RVA=0x23F5200");
        }

        [Token(Token = "0x60088D1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Message()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088D1 token=0x60088D1 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2001516")]
    public class AnimatorEvent
    {
        [Token(Token = "0x400809F")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("The Animator component that will receive the AnimatorEvents.")]
        public Animator animator;

        [Token(Token = "0x40080A0")]
        [FieldOffset(Offset = "0x18")]
        [Tooltip("The Animation component that will receive the AnimatorEvents (Legacy).")]
        public Animation animation;

        [Token(Token = "0x40080A1")]
        [FieldOffset(Offset = "0x20")]
        [Tooltip("The name of the animation state.")]
        public string animationState;

        [Token(Token = "0x40080A2")]
        [FieldOffset(Offset = "0x28")]
        [Tooltip("The crossfading time.")]
        public float crossfadeTime;

        [Token(Token = "0x40080A3")]
        [FieldOffset(Offset = "0x2C")]
        [Tooltip("The layer of the animation state (if using Legacy, the animation state will be forced to this layer).")]
        public int layer;

        [Token(Token = "0x40080A4")]
        [FieldOffset(Offset = "0x30")]
        [Tooltip("Should the animation always start from 0 normalized time?")]
        public bool resetNormalizedTime;

        [Token(Token = "0x40080A5")]
        private const string empty = "";

        [Token(Token = "0x60088D2")]
        [Address(RVA = "0x23F53A0", Offset = "0x23F3DA0", VA = "0x1823F53A0")]
        public void Activate(bool pickUp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088D2 token=0x60088D2 RVA=0x23F53A0");
        }

        [Token(Token = "0x60088D3")]
        [Address(RVA = "0x23F5670", Offset = "0x23F4070", VA = "0x1823F5670")]
        private void Activate(Animator animator)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088D3 token=0x60088D3 RVA=0x23F5670");
        }

        [Token(Token = "0x60088D4")]
        [Address(RVA = "0x23F5750", Offset = "0x23F4150", VA = "0x1823F5750")]
        private void Activate(Animation animation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088D4 token=0x60088D4 RVA=0x23F5750");
        }

        [Token(Token = "0x60088D5")]
        [Address(RVA = "0x2214E70", Offset = "0x2213870", VA = "0x182214E70")]
        public AnimatorEvent()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088D5 token=0x60088D5 RVA=0x2214E70");
        }
    }

    [Serializable]
    [Token(Token = "0x2001517")]
    public class WeightCurve
    {
        [Serializable]
        [Token(Token = "0x2001518")]
        public enum Type
        {
            [Token(Token = "0x40080A9")]
            PositionWeight,

            [Token(Token = "0x40080AA")]
            RotationWeight,

            [Token(Token = "0x40080AB")]
            PositionOffsetX,

            [Token(Token = "0x40080AC")]
            PositionOffsetY,

            [Token(Token = "0x40080AD")]
            PositionOffsetZ,

            [Token(Token = "0x40080AE")]
            Pull,

            [Token(Token = "0x40080AF")]
            Reach,

            [Token(Token = "0x40080B0")]
            RotateBoneWeight,

            [Token(Token = "0x40080B1")]
            Push,

            [Token(Token = "0x40080B2")]
            PushParent,

            [Token(Token = "0x40080B3")]
            PoserWeight,
        }

        [Token(Token = "0x40080A6")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("The type of the curve (InteractionObject.WeightCurve.Type).")]
        public Type type;

        [Token(Token = "0x40080A7")]
        [FieldOffset(Offset = "0x18")]
        [Tooltip("The weight curve.")]
        public AnimationCurve curve;

        [Token(Token = "0x60088D6")]
        [Address(RVA = "0x23F5900", Offset = "0x23F4300", VA = "0x1823F5900")]
        public float GetValue(float timer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088D6 token=0x60088D6 RVA=0x23F5900");
        }

        [Token(Token = "0x60088D7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public WeightCurve()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088D7 token=0x60088D7 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2001519")]
    public class Multiplier
    {
        [Token(Token = "0x40080B4")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("The curve type to multiply.")]
        public WeightCurve.Type curve;

        [Token(Token = "0x40080B5")]
        [FieldOffset(Offset = "0x14")]
        [Tooltip("The multiplier of the curve's value.")]
        public float multiplier;

        [Token(Token = "0x40080B6")]
        [FieldOffset(Offset = "0x18")]
        [Tooltip("The resulting value will be applied to this channel.")]
        public WeightCurve.Type result;

        [Token(Token = "0x60088D8")]
        [Address(RVA = "0x23F5990", Offset = "0x23F4390", VA = "0x1823F5990")]
        public float GetValue(WeightCurve weightCurve, float timer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088D8 token=0x60088D8 RVA=0x23F5990");
        }

        [Token(Token = "0x60088D9")]
        [Address(RVA = "0xEDE9F0", Offset = "0xEDD3F0", VA = "0x180EDE9F0")]
        public Multiplier()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088D9 token=0x60088D9 RVA=0xEDE9F0");
        }
    }

    [Token(Token = "0x400808E")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip(
        "If the Interaction System has a 'Look At' LookAtIK component assigned, will use it to make the character look at the specified Transform. If unassigned, will look at this GameObject."
    )]
    public Transform otherLookAtTarget;

    [Token(Token = "0x400808F")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip(
        "The root Transform of the InteractionTargets. If null, will use this GameObject. GetComponentsInChildren<InteractionTarget>() will be used at initiation to find all InteractionTargets associated with this InteractionObject."
    )]
    public Transform otherTargetsRoot;

    [Token(Token = "0x4008090")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip(
        "If assigned, all PositionOffset channels will be applied in the rotation space of this Transform. If not, they will be in the rotation space of the character."
    )]
    public Transform positionOffsetSpace;

    [Token(Token = "0x4008091")]
    [FieldOffset(Offset = "0x38")]
    public WeightCurve[] weightCurves;

    [Token(Token = "0x4008092")]
    [FieldOffset(Offset = "0x40")]
    public Multiplier[] multipliers;

    [Token(Token = "0x4008093")]
    [FieldOffset(Offset = "0x48")]
    public InteractionEvent[] events;

    [Token(Token = "0x4008094")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private float length__BackingField;

    [Token(Token = "0x4008095")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private InteractionSystem lastUsedInteractionSystem__BackingField;

    [Token(Token = "0x4008096")]
    [FieldOffset(Offset = "0x60")]
    private InteractionTarget[] targets;

    [Token(Token = "0x17001407")]
    public float length
    {
        [Token(Token = "0x60088B8")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060088B8 nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.length__BackingField;
        }
        [Token(Token = "0x60088B9")]
        [Address(RVA = "0x8A9140", Offset = "0x8A7B40", VA = "0x1808A9140")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060088B9 nativeRVA=0x8A9140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.length__BackingField = value;
        }
    }

    [Token(Token = "0x17001408")]
    public InteractionSystem lastUsedInteractionSystem
    {
        [Token(Token = "0x60088BA")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060088BA nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.lastUsedInteractionSystem__BackingField;
        }
        [Token(Token = "0x60088BB")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088BB token=0x60088BB RVA=0x722760"); }
    }

    [Token(Token = "0x17001409")]
    public Transform lookAtTarget
    {
        [Token(Token = "0x60088BD")]
        [Address(RVA = "0x23F3720", Offset = "0x23F2120", VA = "0x1823F3720")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088BD token=0x60088BD RVA=0x23F3720"); }
    }

    [Token(Token = "0x1700140A")]
    public Transform targetsRoot
    {
        [Token(Token = "0x60088C5")]
        [Address(RVA = "0x23F4640", Offset = "0x23F3040", VA = "0x1823F4640")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088C5 token=0x60088C5 RVA=0x23F4640"); }
    }

    [Token(Token = "0x60088B2")]
    [Address(RVA = "0x23F3230", Offset = "0x23F1C30", VA = "0x1823F3230")]
    [ContextMenu("TUTORIAL VIDEO (PART 1: BASICS)")]
    private void OpenTutorial1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088B2 token=0x60088B2 RVA=0x23F3230");
    }

    [Token(Token = "0x60088B3")]
    [Address(RVA = "0x23F3290", Offset = "0x23F1C90", VA = "0x1823F3290")]
    [ContextMenu("TUTORIAL VIDEO (PART 2: PICKING UP...)")]
    private void OpenTutorial2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088B3 token=0x60088B3 RVA=0x23F3290");
    }

    [Token(Token = "0x60088B4")]
    [Address(RVA = "0x23F32F0", Offset = "0x23F1CF0", VA = "0x1823F32F0")]
    [ContextMenu("TUTORIAL VIDEO (PART 3: ANIMATION)")]
    private void OpenTutorial3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088B4 token=0x60088B4 RVA=0x23F32F0");
    }

    [Token(Token = "0x60088B5")]
    [Address(RVA = "0x23F3350", Offset = "0x23F1D50", VA = "0x1823F3350")]
    [ContextMenu("TUTORIAL VIDEO (PART 4: TRIGGERS)")]
    private void OpenTutorial4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088B5 token=0x60088B5 RVA=0x23F3350");
    }

    [Token(Token = "0x60088B6")]
    [Address(RVA = "0x23F33B0", Offset = "0x23F1DB0", VA = "0x1823F33B0")]
    [ContextMenu("Support Group")]
    private void SupportGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088B6 token=0x60088B6 RVA=0x23F33B0");
    }

    [Token(Token = "0x60088B7")]
    [Address(RVA = "0x23F3410", Offset = "0x23F1E10", VA = "0x1823F3410")]
    [ContextMenu("Asset Store Thread")]
    private void ASThread()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088B7 token=0x60088B7 RVA=0x23F3410");
    }

    [Token(Token = "0x60088BC")]
    [Address(RVA = "0x23F3470", Offset = "0x23F1E70", VA = "0x1823F3470")]
    public void Initiate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088BC token=0x60088BC RVA=0x23F3470");
    }

    [Token(Token = "0x60088BE")]
    [Address(RVA = "0x23F3810", Offset = "0x23F2210", VA = "0x1823F3810")]
    public InteractionTarget GetTarget(FullBodyBipedEffector effectorType, InteractionSystem interactionSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088BE token=0x60088BE RVA=0x23F3810");
    }

    [Token(Token = "0x60088BF")]
    [Address(RVA = "0x23F3A50", Offset = "0x23F2450", VA = "0x1823F3A50")]
    public bool CurveUsed(WeightCurve.Type type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088BF token=0x60088BF RVA=0x23F3A50");
    }

    [Token(Token = "0x60088C0")]
    [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
    public InteractionTarget[] GetTargets()
    {
        // Reimplemented token=0x060088C0 nativeRVA=0x7227C0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.targets;
    }

    [Token(Token = "0x60088C1")]
    [Address(RVA = "0x23F3B00", Offset = "0x23F2500", VA = "0x1823F3B00")]
    public Transform GetTarget(FullBodyBipedEffector effectorType, string tag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088C1 token=0x60088C1 RVA=0x23F3B00");
    }

    [Token(Token = "0x60088C2")]
    [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
    public void OnStartInteraction(InteractionSystem interactionSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088C2 token=0x60088C2 RVA=0x722760");
    }

    [Token(Token = "0x60088C3")]
    [Address(RVA = "0x23F3D20", Offset = "0x23F2720", VA = "0x1823F3D20")]
    public void Apply(IKSolverFullBodyBiped solver, FullBodyBipedEffector effector, InteractionTarget target, float timer, float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088C3 token=0x60088C3 RVA=0x23F3D20");
    }

    [Token(Token = "0x60088C4")]
    [Address(RVA = "0x23F4300", Offset = "0x23F2D00", VA = "0x1823F4300")]
    public float GetValue(WeightCurve.Type weightCurveType, InteractionTarget target, float timer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088C4 token=0x60088C4 RVA=0x23F4300");
    }

    [Token(Token = "0x60088C6")]
    [Address(RVA = "0x23F4730", Offset = "0x23F3130", VA = "0x1823F4730")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088C6 token=0x60088C6 RVA=0x23F4730");
    }

    [Token(Token = "0x60088C7")]
    [Address(RVA = "0x23F4740", Offset = "0x23F3140", VA = "0x1823F4740")]
    private void Apply(IKSolverFullBodyBiped solver, FullBodyBipedEffector effector, WeightCurve.Type type, float value, float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088C7 token=0x60088C7 RVA=0x23F4740");
    }

    [Token(Token = "0x60088C8")]
    [Address(RVA = "0x23F4E70", Offset = "0x23F3870", VA = "0x1823F4E70")]
    private Transform GetTarget(FullBodyBipedEffector effectorType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088C8 token=0x60088C8 RVA=0x23F4E70");
    }

    [Token(Token = "0x60088C9")]
    [Address(RVA = "0x23F4EF0", Offset = "0x23F38F0", VA = "0x1823F4EF0")]
    private int GetWeightCurveIndex(WeightCurve.Type weightCurveType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088C9 token=0x60088C9 RVA=0x23F4EF0");
    }

    [Token(Token = "0x60088CA")]
    [Address(RVA = "0x23F4F50", Offset = "0x23F3950", VA = "0x1823F4F50")]
    private int GetMultiplierIndex(WeightCurve.Type weightCurveType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088CA token=0x60088CA RVA=0x23F4F50");
    }

    [Token(Token = "0x60088CB")]
    [Address(RVA = "0x23F4FB0", Offset = "0x23F39B0", VA = "0x1823F4FB0")]
    [ContextMenu("User Manual")]
    private void OpenUserManual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088CB token=0x60088CB RVA=0x23F4FB0");
    }

    [Token(Token = "0x60088CC")]
    [Address(RVA = "0x23F5010", Offset = "0x23F3A10", VA = "0x1823F5010")]
    [ContextMenu("Scrpt Reference")]
    private void OpenScriptReference()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088CC token=0x60088CC RVA=0x23F5010");
    }

    [Token(Token = "0x60088CD")]
    [Address(RVA = "0x23F5070", Offset = "0x23F3A70", VA = "0x1823F5070")]
    public InteractionObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088CD token=0x60088CD RVA=0x23F5070");
    }
}
