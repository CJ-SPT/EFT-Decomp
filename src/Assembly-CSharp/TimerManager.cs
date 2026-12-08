// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x20006EE")]
public class TimerManager
{
    [Token(Token = "0x20006EF")]
    public interface ITimer
    {
        [Token(Token = "0x17000890")]
        float Duration
        {
            [Token(Token = "0x6003370")]
            get;
        }

        [Token(Token = "0x17000891")]
        float StartTime
        {
            [Token(Token = "0x6003371")]
            get;
        }

        [Token(Token = "0x17000892")]
        float EndTime
        {
            [Token(Token = "0x6003372")]
            get;
        }

        [Token(Token = "0x17000893")]
        float TimeLeft
        {
            [Token(Token = "0x6003373")]
            get;
        }

        [Token(Token = "0x17000894")]
        bool IsLoopped
        {
            [Token(Token = "0x6003374")]
            get;
        }

        [Token(Token = "0x17000895")]
        bool IsActive
        {
            [Token(Token = "0x6003375")]
            get;
        }

        [Token(Token = "0x14000073")]
        event Action OnTimer;

        [Token(Token = "0x6003376")]
        void Stop(bool shallFire = false);

        [Token(Token = "0x6003377")]
        void Restart(float endTime);
    }

    [Token(Token = "0x20006F0")]
    private class Timer : ITimer
    {
        [Token(Token = "0x400297A")]
        [FieldOffset(Offset = "0x10")]
        private Action onStop;

        [Token(Token = "0x400297B")]
        [FieldOffset(Offset = "0x18")]
        private Action onStart;

        [Token(Token = "0x400297C")]
        [FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private Action m_OnTimer;

        [Token(Token = "0x400297D")]
        [FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private float EndTime__BackingField;

        [Token(Token = "0x400297E")]
        [FieldOffset(Offset = "0x2C")]
        [CompilerGenerated]
        private float Duration__BackingField;

        [Token(Token = "0x400297F")]
        [FieldOffset(Offset = "0x30")]
        [CompilerGenerated]
        private bool IsLoopped__BackingField;

        [Token(Token = "0x4002980")]
        [FieldOffset(Offset = "0x31")]
        [CompilerGenerated]
        private bool IsActive__BackingField;

        [Token(Token = "0x17000896")]
        public float EndTime
        {
            [Token(Token = "0x600337A")]
            [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50", Slot = "8")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600337A nativeRVA=0x8BCB50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.EndTime__BackingField;
            }
            [Token(Token = "0x600337B")]
            [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600337B nativeRVA=0x8BCB60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.EndTime__BackingField = value;
            }
        }

        [Token(Token = "0x17000897")]
        public float Duration
        {
            [Token(Token = "0x600337C")]
            [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200", Slot = "6")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600337C nativeRVA=0x8E9200.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Duration__BackingField;
            }
            [Token(Token = "0x600337D")]
            [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600337D nativeRVA=0x8E9210.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Duration__BackingField = value;
            }
        }

        [Token(Token = "0x17000898")]
        public float TimeLeft
        {
            [Token(Token = "0x600337E")]
            [Address(RVA = "0x1C071D0", Offset = "0x1C05BD0", VA = "0x181C071D0", Slot = "9")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600337E token=0x600337E RVA=0x1C071D0"); }
        }

        [Token(Token = "0x17000899")]
        public float StartTime
        {
            [Token(Token = "0x600337F")]
            [Address(RVA = "0x1C07230", Offset = "0x1C05C30", VA = "0x181C07230", Slot = "7")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600337F token=0x600337F RVA=0x1C07230"); }
        }

        [Token(Token = "0x1700089A")]
        public bool IsLoopped
        {
            [Token(Token = "0x6003380")]
            [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0", Slot = "10")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06003380 nativeRVA=0x70EAC0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.IsLoopped__BackingField;
            }
            [Token(Token = "0x6003381")]
            [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x06003381 nativeRVA=0x75CC60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.IsLoopped__BackingField = value;
            }
        }

        [Token(Token = "0x1700089B")]
        public bool IsActive
        {
            [Token(Token = "0x6003382")]
            [Address(RVA = "0xC814D0", Offset = "0xC7FED0", VA = "0x180C814D0", Slot = "11")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06003382 nativeRVA=0xC814D0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.IsActive__BackingField;
            }
            [Token(Token = "0x6003383")]
            [Address(RVA = "0xC814E0", Offset = "0xC7FEE0", VA = "0x180C814E0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x06003383 nativeRVA=0xC814E0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.IsActive__BackingField = value;
            }
        }

        [Token(Token = "0x14000074")]
        public event Action OnTimer
        {
            [Token(Token = "0x6003378")]
            [Address(RVA = "0x1C06FF0", Offset = "0x1C059F0", VA = "0x181C06FF0", Slot = "4")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003378 token=0x6003378 RVA=0x1C06FF0"); }
            [Token(Token = "0x6003379")]
            [Address(RVA = "0x1C070E0", Offset = "0x1C05AE0", VA = "0x181C070E0", Slot = "5")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003379 token=0x6003379 RVA=0x1C070E0"); }
        }

        [Token(Token = "0x6003384")]
        [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
        public void Init(Action onStop, Action onStart)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003384 token=0x6003384 RVA=0x6FF8D0");
        }

        [Token(Token = "0x6003385")]
        [Address(RVA = "0x1C07240", Offset = "0x1C05C40", VA = "0x181C07240")]
        public void Start(float endTime, float duration, bool isLopped = false)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003385 token=0x6003385 RVA=0x1C07240");
        }

        [Token(Token = "0x6003386")]
        [Address(RVA = "0x1C07280", Offset = "0x1C05C80", VA = "0x181C07280", Slot = "12")]
        public void Stop(bool shallFire = false)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003386 token=0x6003386 RVA=0x1C07280");
        }

        [Token(Token = "0x6003387")]
        [Address(RVA = "0x1C072E0", Offset = "0x1C05CE0", VA = "0x181C072E0")]
        public void Fire()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003387 token=0x6003387 RVA=0x1C072E0");
        }

        [Token(Token = "0x6003388")]
        [Address(RVA = "0x1C07350", Offset = "0x1C05D50", VA = "0x181C07350", Slot = "13")]
        public void Restart(float endTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003388 token=0x6003388 RVA=0x1C07350");
        }

        [Token(Token = "0x6003389")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Timer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003389 token=0x6003389 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20006F1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_0
    {
        [Token(Token = "0x4002981")]
        [FieldOffset(Offset = "0x10")]
        public TimerManager _003C_003E4__this;

        [Token(Token = "0x4002982")]
        [FieldOffset(Offset = "0x18")]
        public Timer timer;

        [Token(Token = "0x600338A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600338A token=0x600338A RVA=0x6C2000");
        }

        [Token(Token = "0x600338B")]
        [Address(RVA = "0x1C073B0", Offset = "0x1C05DB0", VA = "0x181C073B0")]
        internal void _003CMakeTimer_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600338B token=0x600338B RVA=0x1C073B0");
        }

        [Token(Token = "0x600338C")]
        [Address(RVA = "0x1C07410", Offset = "0x1C05E10", VA = "0x181C07410")]
        internal void _003CMakeTimer_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600338C token=0x600338C RVA=0x1C07410");
        }
    }

    [Token(Token = "0x4002979")]
    [FieldOffset(Offset = "0x10")]
    private LinkedList<Timer> timers;

    [Token(Token = "0x6003368")]
    [Address(RVA = "0x1C066C0", Offset = "0x1C050C0", VA = "0x181C066C0")]
    public ITimer MakeTimer(float endTime, float duration, bool isLopped = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003368 token=0x6003368 RVA=0x1C066C0");
    }

    [Token(Token = "0x6003369")]
    [Address(RVA = "0x1C06980", Offset = "0x1C05380", VA = "0x181C06980")]
    public ITimer MakeTimer(TimeSpan duration, bool isLopped = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003369 token=0x6003369 RVA=0x1C06980");
    }

    [Token(Token = "0x600336A")]
    [Address(RVA = "0x1C06A60", Offset = "0x1C05460", VA = "0x181C06A60")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600336A token=0x600336A RVA=0x1C06A60");
    }

    [Token(Token = "0x600336B")]
    [Address(RVA = "0x1C06BB0", Offset = "0x1C055B0", VA = "0x181C06BB0")]
    private void AddTimer(Timer timer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600336B token=0x600336B RVA=0x1C06BB0");
    }

    [Token(Token = "0x600336C")]
    [Address(RVA = "0x1C06D00", Offset = "0x1C05700", VA = "0x181C06D00")]
    public void StopAllTimers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600336C token=0x600336C RVA=0x1C06D00");
    }

    [Token(Token = "0x600336D")]
    [Address(RVA = "0x1C06F50", Offset = "0x1C05950", VA = "0x181C06F50")]
    public TimerManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600336D token=0x600336D RVA=0x1C06F50");
    }
}
