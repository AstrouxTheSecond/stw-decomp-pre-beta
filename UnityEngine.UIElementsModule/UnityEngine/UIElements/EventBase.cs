using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000043 RID: 67
	[Token(Token = "0x2000043")]
	public abstract class EventBase : IDisposable
	{
		// Token: 0x06000122 RID: 290 RVA: 0x000027F0 File Offset: 0x000009F0
		[Token(Token = "0x6000122")]
		[Address(RVA = "0x368C80", Offset = "0x368080", VA = "0x10368C80")]
		protected static long RegisterEventType()
		{
			return 0L;
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00002808 File Offset: 0x00000A08
		[Token(Token = "0x1700005C")]
		public virtual long eventTypeId
		{
			[Token(Token = "0x6000123")]
			[Address(RVA = "0x368E70", Offset = "0x368270", VA = "0x10368E70", Slot = "5")]
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700005D RID: 93
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005D")]
		private long timestamp
		{
			[Token(Token = "0x6000124")]
			[Address(RVA = "0x3694E0", Offset = "0x3688E0", VA = "0x103694E0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00002820 File Offset: 0x00000A20
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005E")]
		internal ulong eventId
		{
			[Token(Token = "0x6000125")]
			[Address(RVA = "0x368E60", Offset = "0x368260", VA = "0x10368E60")]
			[CompilerGenerated]
			get
			{
				return 0UL;
			}
			[Token(Token = "0x6000126")]
			[Address(RVA = "0x3691C0", Offset = "0x3685C0", VA = "0x103691C0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x1700005F RID: 95
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005F")]
		private ulong triggerEventId
		{
			[Token(Token = "0x6000127")]
			[Address(RVA = "0x368CE0", Offset = "0x3680E0", VA = "0x10368CE0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000128")]
		[Address(RVA = "0x368CE0", Offset = "0x3680E0", VA = "0x10368CE0")]
		internal void SetTriggerEventId(ulong id)
		{
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00002838 File Offset: 0x00000A38
		// (set) Token: 0x0600012A RID: 298 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000060")]
		internal EventBase.EventPropagation propagation
		{
			[Token(Token = "0x6000129")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			[CompilerGenerated]
			get
			{
				return EventBase.EventPropagation.None;
			}
			[Token(Token = "0x600012A")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600012B RID: 299 RVA: 0x0000218A File Offset: 0x0000038A
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000061")]
		internal PropagationPaths path
		{
			[Token(Token = "0x600012B")]
			[Address(RVA = "0x368F10", Offset = "0x368310", VA = "0x10368F10")]
			get
			{
				return null;
			}
			[Token(Token = "0x600012C")]
			[Address(RVA = "0x369310", Offset = "0x368710", VA = "0x10369310")]
			set
			{
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00002850 File Offset: 0x00000A50
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000062")]
		private EventBase.LifeCycleStatus lifeCycleStatus
		{
			[Token(Token = "0x600012D")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			[CompilerGenerated]
			get
			{
				return EventBase.LifeCycleStatus.None;
			}
			[Token(Token = "0x600012E")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "6")]
		[Obsolete]
		protected virtual void PreDispatch()
		{
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000130")]
		[Address(RVA = "0x1F0360", Offset = "0x1EF760", VA = "0x101F0360", Slot = "7")]
		protected internal virtual void PreDispatch(IPanel panel)
		{
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000131")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "8")]
		[Obsolete]
		protected virtual void PostDispatch()
		{
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000132")]
		[Address(RVA = "0x368C30", Offset = "0x368030", VA = "0x10368C30", Slot = "9")]
		protected internal virtual void PostDispatch(IPanel panel)
		{
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00002868 File Offset: 0x00000A68
		[Token(Token = "0x17000063")]
		public bool bubbles
		{
			[Token(Token = "0x6000133")]
			[Address(RVA = "0x368E20", Offset = "0x368220", VA = "0x10368E20")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00002880 File Offset: 0x00000A80
		[Token(Token = "0x17000064")]
		public bool tricklesDown
		{
			[Token(Token = "0x6000134")]
			[Address(RVA = "0x369040", Offset = "0x368440", VA = "0x10369040")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000135 RID: 309 RVA: 0x0000218A File Offset: 0x0000038A
		// (set) Token: 0x06000136 RID: 310 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000065")]
		internal IEventHandler leafTarget
		{
			[Token(Token = "0x6000135")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000136")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000137 RID: 311 RVA: 0x0000218A File Offset: 0x0000038A
		// (set) Token: 0x06000138 RID: 312 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000066")]
		public IEventHandler target
		{
			[Token(Token = "0x6000137")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000138")]
			[Address(RVA = "0x3694C0", Offset = "0x3688C0", VA = "0x103694C0")]
			set
			{
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000139 RID: 313 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x17000067")]
		internal List<IEventHandler> skipElements
		{
			[Token(Token = "0x6000139")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00002898 File Offset: 0x00000A98
		[Token(Token = "0x600013A")]
		[Address(RVA = "0x368D00", Offset = "0x368100", VA = "0x10368D00")]
		internal bool Skip(IEventHandler h)
		{
			return default(bool);
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600013B RID: 315 RVA: 0x000028B0 File Offset: 0x00000AB0
		// (set) Token: 0x0600013C RID: 316 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000068")]
		public bool isPropagationStopped
		{
			[Token(Token = "0x600013B")]
			[Address(RVA = "0x368ED0", Offset = "0x3682D0", VA = "0x10368ED0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600013C")]
			[Address(RVA = "0x3692F0", Offset = "0x3686F0", VA = "0x103692F0")]
			private set
			{
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600013D")]
		[Address(RVA = "0x368D60", Offset = "0x368160", VA = "0x10368D60")]
		public void StopPropagation()
		{
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600013E RID: 318 RVA: 0x000028C8 File Offset: 0x00000AC8
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000069")]
		public bool isImmediatePropagationStopped
		{
			[Token(Token = "0x600013E")]
			[Address(RVA = "0x368EC0", Offset = "0x3682C0", VA = "0x10368EC0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600013F")]
			[Address(RVA = "0x3692D0", Offset = "0x3686D0", VA = "0x103692D0")]
			private set
			{
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000140")]
		[Address(RVA = "0x368D50", Offset = "0x368150", VA = "0x10368D50")]
		public void StopImmediatePropagation()
		{
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000141 RID: 321 RVA: 0x000028E0 File Offset: 0x00000AE0
		// (set) Token: 0x06000142 RID: 322 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006A")]
		public bool isDefaultPrevented
		{
			[Token(Token = "0x6000141")]
			[Address(RVA = "0x368EB0", Offset = "0x3682B0", VA = "0x10368EB0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000142")]
			[Address(RVA = "0x3692B0", Offset = "0x3686B0", VA = "0x103692B0")]
			private set
			{
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000143")]
		[Address(RVA = "0x368C60", Offset = "0x368060", VA = "0x10368C60")]
		public void PreventDefault()
		{
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000144 RID: 324 RVA: 0x000028F8 File Offset: 0x00000AF8
		// (set) Token: 0x06000145 RID: 325 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006B")]
		public PropagationPhase propagationPhase
		{
			[Token(Token = "0x6000144")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			[CompilerGenerated]
			get
			{
				return PropagationPhase.None;
			}
			[Token(Token = "0x6000145")]
			[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50")]
			[CompilerGenerated]
			internal set
			{
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000146 RID: 326 RVA: 0x0000218A File Offset: 0x0000038A
		// (set) Token: 0x06000147 RID: 327 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006C")]
		public virtual IEventHandler currentTarget
		{
			[Token(Token = "0x6000146")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00", Slot = "10")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000147")]
			[Address(RVA = "0x369050", Offset = "0x368450", VA = "0x10369050", Slot = "11")]
			internal set
			{
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00002910 File Offset: 0x00000B10
		// (set) Token: 0x06000149 RID: 329 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006D")]
		public bool dispatch
		{
			[Token(Token = "0x6000148")]
			[Address(RVA = "0x368E30", Offset = "0x368230", VA = "0x10368E30")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000149")]
			[Address(RVA = "0x369160", Offset = "0x368560", VA = "0x10369160")]
			internal set
			{
			}
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014A")]
		[Address(RVA = "0x368BC0", Offset = "0x367FC0", VA = "0x10368BC0")]
		internal void MarkReceivedByDispatcher()
		{
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00002928 File Offset: 0x00000B28
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006E")]
		private bool dispatched
		{
			[Token(Token = "0x600014B")]
			[Address(RVA = "0x368E40", Offset = "0x368240", VA = "0x10368E40")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600014C")]
			[Address(RVA = "0x369190", Offset = "0x368590", VA = "0x10369190")]
			set
			{
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00002940 File Offset: 0x00000B40
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006F")]
		internal bool processed
		{
			[Token(Token = "0x600014D")]
			[Address(RVA = "0x368FF0", Offset = "0x3683F0", VA = "0x10368FF0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600014E")]
			[Address(RVA = "0x369440", Offset = "0x368840", VA = "0x10369440")]
			private set
			{
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00002958 File Offset: 0x00000B58
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000070")]
		internal bool stopDispatch
		{
			[Token(Token = "0x600014F")]
			[Address(RVA = "0x369030", Offset = "0x368430", VA = "0x10369030")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000150")]
			[Address(RVA = "0x3694A0", Offset = "0x3688A0", VA = "0x103694A0")]
			set
			{
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00002970 File Offset: 0x00000B70
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000071")]
		internal bool propagateToIMGUI
		{
			[Token(Token = "0x6000151")]
			[Address(RVA = "0x369010", Offset = "0x368410", VA = "0x10369010")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000152")]
			[Address(RVA = "0x369470", Offset = "0x368870", VA = "0x10369470")]
			set
			{
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00002988 File Offset: 0x00000B88
		// (set) Token: 0x06000154 RID: 340 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000072")]
		private bool imguiEventIsValid
		{
			[Token(Token = "0x6000153")]
			[Address(RVA = "0x368E80", Offset = "0x368280", VA = "0x10368E80")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000154")]
			[Address(RVA = "0x3691E0", Offset = "0x3685E0", VA = "0x103691E0")]
			set
			{
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0000218A File Offset: 0x0000038A
		// (set) Token: 0x06000156 RID: 342 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000073")]
		public Event imguiEvent
		{
			[Token(Token = "0x6000155")]
			[Address(RVA = "0x368E90", Offset = "0x368290", VA = "0x10368E90")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000156")]
			[Address(RVA = "0x369200", Offset = "0x368600", VA = "0x10369200")]
			protected set
			{
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000157 RID: 343 RVA: 0x000029A0 File Offset: 0x00000BA0
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000074")]
		public Vector2 originalMousePosition
		{
			[Token(Token = "0x6000157")]
			[Address(RVA = "0x368EE0", Offset = "0x3682E0", VA = "0x10368EE0")]
			[CompilerGenerated]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x6000158")]
			[Address(RVA = "0x2A4940", Offset = "0x2A3D40", VA = "0x102A4940")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000159")]
		[Address(RVA = "0x3689B0", Offset = "0x367DB0", VA = "0x103689B0", Slot = "12")]
		protected virtual void Init()
		{
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015A")]
		[Address(RVA = "0x3689C0", Offset = "0x367DC0", VA = "0x103689C0")]
		private void LocalInit()
		{
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015B")]
		[Address(RVA = "0x368DC0", Offset = "0x3681C0", VA = "0x10368DC0")]
		protected EventBase()
		{
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600015C RID: 348 RVA: 0x000029B8 File Offset: 0x00000BB8
		// (set) Token: 0x0600015D RID: 349 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000075")]
		protected bool pooled
		{
			[Token(Token = "0x600015C")]
			[Address(RVA = "0x368FE0", Offset = "0x3683E0", VA = "0x10368FE0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600015D")]
			[Address(RVA = "0x369420", Offset = "0x368820", VA = "0x10369420")]
			set
			{
			}
		}

		// Token: 0x0600015E RID: 350
		[Token(Token = "0x600015E")]
		[Address(Slot = "13")]
		internal abstract void Acquire();

		// Token: 0x0600015F RID: 351
		[Token(Token = "0x600015F")]
		[Address(Slot = "14")]
		public abstract void Dispose();

		// Token: 0x06000160 RID: 352 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000160")]
		[Address(RVA = "0x368D70", Offset = "0x368170", VA = "0x10368D70")]
		static EventBase()
		{
		}

		// Token: 0x040000C0 RID: 192
		[Token(Token = "0x40000C0")]
		private static long s_LastTypeId;

		// Token: 0x040000C1 RID: 193
		[Token(Token = "0x40000C1")]
		private static ulong s_NextEventId;

		// Token: 0x040000C2 RID: 194
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000C2")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private long <timestamp>k__BackingField;

		// Token: 0x040000C3 RID: 195
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000C3")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private ulong <eventId>k__BackingField;

		// Token: 0x040000C4 RID: 196
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000C4")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private ulong <triggerEventId>k__BackingField;

		// Token: 0x040000C5 RID: 197
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000C5")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private EventBase.EventPropagation <propagation>k__BackingField;

		// Token: 0x040000C6 RID: 198
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000C6")]
		private PropagationPaths m_Path;

		// Token: 0x040000C7 RID: 199
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000C7")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private EventBase.LifeCycleStatus <lifeCycleStatus>k__BackingField;

		// Token: 0x040000C8 RID: 200
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000C8")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private IEventHandler <leafTarget>k__BackingField;

		// Token: 0x040000C9 RID: 201
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000C9")]
		private IEventHandler m_Target;

		// Token: 0x040000CA RID: 202
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000CA")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private readonly List<IEventHandler> <skipElements>k__BackingField;

		// Token: 0x040000CB RID: 203
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000CB")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private PropagationPhase <propagationPhase>k__BackingField;

		// Token: 0x040000CC RID: 204
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000CC")]
		private IEventHandler m_CurrentTarget;

		// Token: 0x040000CD RID: 205
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000CD")]
		private Event m_ImguiEvent;

		// Token: 0x040000CE RID: 206
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40000CE")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private Vector2 <originalMousePosition>k__BackingField;

		// Token: 0x02000044 RID: 68
		[Token(Token = "0x2000044")]
		[Flags]
		internal enum EventPropagation
		{
			// Token: 0x040000D0 RID: 208
			[Token(Token = "0x40000D0")]
			None = 0,
			// Token: 0x040000D1 RID: 209
			[Token(Token = "0x40000D1")]
			Bubbles = 1,
			// Token: 0x040000D2 RID: 210
			[Token(Token = "0x40000D2")]
			TricklesDown = 2,
			// Token: 0x040000D3 RID: 211
			[Token(Token = "0x40000D3")]
			Cancellable = 4
		}

		// Token: 0x02000045 RID: 69
		[Token(Token = "0x2000045")]
		[Flags]
		private enum LifeCycleStatus
		{
			// Token: 0x040000D5 RID: 213
			[Token(Token = "0x40000D5")]
			None = 0,
			// Token: 0x040000D6 RID: 214
			[Token(Token = "0x40000D6")]
			PropagationStopped = 1,
			// Token: 0x040000D7 RID: 215
			[Token(Token = "0x40000D7")]
			ImmediatePropagationStopped = 2,
			// Token: 0x040000D8 RID: 216
			[Token(Token = "0x40000D8")]
			DefaultPrevented = 4,
			// Token: 0x040000D9 RID: 217
			[Token(Token = "0x40000D9")]
			Dispatching = 8,
			// Token: 0x040000DA RID: 218
			[Token(Token = "0x40000DA")]
			Pooled = 16,
			// Token: 0x040000DB RID: 219
			[Token(Token = "0x40000DB")]
			IMGUIEventIsValid = 32,
			// Token: 0x040000DC RID: 220
			[Token(Token = "0x40000DC")]
			StopDispatch = 64,
			// Token: 0x040000DD RID: 221
			[Token(Token = "0x40000DD")]
			PropagateToIMGUI = 128,
			// Token: 0x040000DE RID: 222
			[Token(Token = "0x40000DE")]
			Dispatched = 512,
			// Token: 0x040000DF RID: 223
			[Token(Token = "0x40000DF")]
			Processed = 1024
		}
	}
}
