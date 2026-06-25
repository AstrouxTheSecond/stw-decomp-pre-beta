using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000076 RID: 118
	[Token(Token = "0x2000076")]
	public abstract class PointerEventBase<T> : EventBase<T>, IPointerEvent, IPointerEventInternal where T : PointerEventBase<T>, new()
	{
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600022F RID: 559 RVA: 0x00002C70 File Offset: 0x00000E70
		// (set) Token: 0x06000230 RID: 560 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AB")]
		public int pointerId
		{
			[Token(Token = "0x600022F")]
			[Address(RVA = "0x2A2E40", Offset = "0x2A2240", VA = "0x102A2E40", Slot = "15")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000230")]
			[Address(RVA = "0x1DBE60", Offset = "0x1DB260", VA = "0x101DBE60")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000231 RID: 561 RVA: 0x0000218A File Offset: 0x0000038A
		// (set) Token: 0x06000232 RID: 562 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AC")]
		public string pointerType
		{
			[Token(Token = "0x6000231")]
			[Address(RVA = "0x1DD430", Offset = "0x1DC830", VA = "0x101DD430", Slot = "16")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000232")]
			[Address(RVA = "0x1DD490", Offset = "0x1DC890", VA = "0x101DD490")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000233 RID: 563 RVA: 0x00002C88 File Offset: 0x00000E88
		// (set) Token: 0x06000234 RID: 564 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AD")]
		public bool isPrimary
		{
			[Token(Token = "0x6000233")]
			[Address(RVA = "0x2FF840", Offset = "0x2FEC40", VA = "0x102FF840", Slot = "17")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000234")]
			[Address(RVA = "0xFA3380", Offset = "0xFA2780", VA = "0x10FA3380")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000235 RID: 565 RVA: 0x00002CA0 File Offset: 0x00000EA0
		// (set) Token: 0x06000236 RID: 566 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AE")]
		public int button
		{
			[Token(Token = "0x6000235")]
			[Address(RVA = "0x2A2E50", Offset = "0x2A2250", VA = "0x102A2E50", Slot = "18")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000236")]
			[Address(RVA = "0x1DBE80", Offset = "0x1DB280", VA = "0x101DBE80")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000237 RID: 567 RVA: 0x00002CB8 File Offset: 0x00000EB8
		// (set) Token: 0x06000238 RID: 568 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AF")]
		public int pressedButtons
		{
			[Token(Token = "0x6000237")]
			[Address(RVA = "0x1FDED0", Offset = "0x1FD2D0", VA = "0x101FDED0", Slot = "19")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000238")]
			[Address(RVA = "0x4A5ED0", Offset = "0x4A52D0", VA = "0x104A5ED0")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000239 RID: 569 RVA: 0x00002CD0 File Offset: 0x00000ED0
		// (set) Token: 0x0600023A RID: 570 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B0")]
		public Vector3 position
		{
			[Token(Token = "0x6000239")]
			[Address(RVA = "0x2F7780", Offset = "0x2F6B80", VA = "0x102F7780", Slot = "20")]
			[CompilerGenerated]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x600023A")]
			[Address(RVA = "0xFA33B0", Offset = "0xFA27B0", VA = "0x10FA33B0")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600023B RID: 571 RVA: 0x00002CE8 File Offset: 0x00000EE8
		// (set) Token: 0x0600023C RID: 572 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B1")]
		public Vector3 localPosition
		{
			[Token(Token = "0x600023B")]
			[Address(RVA = "0xFA3170", Offset = "0xFA2570", VA = "0x10FA3170", Slot = "21")]
			[CompilerGenerated]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x600023C")]
			[Address(RVA = "0xFA3390", Offset = "0xFA2790", VA = "0x10FA3390")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600023D RID: 573 RVA: 0x00002D00 File Offset: 0x00000F00
		// (set) Token: 0x0600023E RID: 574 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B2")]
		public Vector3 deltaPosition
		{
			[Token(Token = "0x600023D")]
			[Address(RVA = "0xFA3150", Offset = "0xFA2550", VA = "0x10FA3150", Slot = "22")]
			[CompilerGenerated]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x600023E")]
			[Address(RVA = "0xFA3360", Offset = "0xFA2760", VA = "0x10FA3360")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600023F RID: 575 RVA: 0x00002D18 File Offset: 0x00000F18
		// (set) Token: 0x06000240 RID: 576 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B3")]
		public float deltaTime
		{
			[Token(Token = "0x600023F")]
			[Address(RVA = "0x80A280", Offset = "0x809680", VA = "0x1080A280", Slot = "23")]
			[CompilerGenerated]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000240")]
			[Address(RVA = "0x80AB20", Offset = "0x809F20", VA = "0x1080AB20")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000241 RID: 577 RVA: 0x00002D30 File Offset: 0x00000F30
		// (set) Token: 0x06000242 RID: 578 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B4")]
		public int clickCount
		{
			[Token(Token = "0x6000241")]
			[Address(RVA = "0x220190", Offset = "0x21F590", VA = "0x10220190", Slot = "24")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000242")]
			[Address(RVA = "0x442170", Offset = "0x441570", VA = "0x10442170")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000243 RID: 579 RVA: 0x00002D48 File Offset: 0x00000F48
		// (set) Token: 0x06000244 RID: 580 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B5")]
		public float pressure
		{
			[Token(Token = "0x6000243")]
			[Address(RVA = "0x80A820", Offset = "0x809C20", VA = "0x1080A820", Slot = "25")]
			[CompilerGenerated]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000244")]
			[Address(RVA = "0xFA33D0", Offset = "0xFA27D0", VA = "0x10FA33D0")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000245 RID: 581 RVA: 0x00002D60 File Offset: 0x00000F60
		// (set) Token: 0x06000246 RID: 582 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B6")]
		public float tangentialPressure
		{
			[Token(Token = "0x6000245")]
			[Address(RVA = "0xFA31F0", Offset = "0xFA25F0", VA = "0x10FA31F0", Slot = "26")]
			[CompilerGenerated]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000246")]
			[Address(RVA = "0xFA3430", Offset = "0xFA2830", VA = "0x10FA3430")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000247 RID: 583 RVA: 0x00002D78 File Offset: 0x00000F78
		// (set) Token: 0x06000248 RID: 584 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B7")]
		public float altitudeAngle
		{
			[Token(Token = "0x6000247")]
			[Address(RVA = "0xFA3130", Offset = "0xFA2530", VA = "0x10FA3130", Slot = "27")]
			[CompilerGenerated]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000248")]
			[Address(RVA = "0xFA3200", Offset = "0xFA2600", VA = "0x10FA3200")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000249 RID: 585 RVA: 0x00002D90 File Offset: 0x00000F90
		// (set) Token: 0x0600024A RID: 586 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B8")]
		public float azimuthAngle
		{
			[Token(Token = "0x6000249")]
			[Address(RVA = "0xFA3140", Offset = "0xFA2540", VA = "0x10FA3140", Slot = "28")]
			[CompilerGenerated]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600024A")]
			[Address(RVA = "0xFA3220", Offset = "0xFA2620", VA = "0x10FA3220")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600024B RID: 587 RVA: 0x00002DA8 File Offset: 0x00000FA8
		// (set) Token: 0x0600024C RID: 588 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B9")]
		public float twist
		{
			[Token(Token = "0x600024B")]
			[Address(RVA = "0xE899D0", Offset = "0xE88DD0", VA = "0x10E899D0", Slot = "29")]
			[CompilerGenerated]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600024C")]
			[Address(RVA = "0xFA3450", Offset = "0xFA2850", VA = "0x10FA3450")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600024D RID: 589 RVA: 0x00002DC0 File Offset: 0x00000FC0
		// (set) Token: 0x0600024E RID: 590 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BA")]
		public Vector2 radius
		{
			[Token(Token = "0x600024D")]
			[Address(RVA = "0xFA31C0", Offset = "0xFA25C0", VA = "0x10FA31C0", Slot = "30")]
			[CompilerGenerated]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x600024E")]
			[Address(RVA = "0xFA3410", Offset = "0xFA2810", VA = "0x10FA3410")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600024F RID: 591 RVA: 0x00002DD8 File Offset: 0x00000FD8
		// (set) Token: 0x06000250 RID: 592 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BB")]
		public Vector2 radiusVariance
		{
			[Token(Token = "0x600024F")]
			[Address(RVA = "0xFA3190", Offset = "0xFA2590", VA = "0x10FA3190", Slot = "31")]
			[CompilerGenerated]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x6000250")]
			[Address(RVA = "0xFA33F0", Offset = "0xFA27F0", VA = "0x10FA33F0")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000251 RID: 593 RVA: 0x00002DF0 File Offset: 0x00000FF0
		// (set) Token: 0x06000252 RID: 594 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BC")]
		public EventModifiers modifiers
		{
			[Token(Token = "0x6000251")]
			[Address(RVA = "0x2A3110", Offset = "0x2A2510", VA = "0x102A3110", Slot = "32")]
			[CompilerGenerated]
			get
			{
				return EventModifiers.None;
			}
			[Token(Token = "0x6000252")]
			[Address(RVA = "0x290AC0", Offset = "0x28FEC0", VA = "0x10290AC0")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000253 RID: 595 RVA: 0x00002E08 File Offset: 0x00001008
		// (set) Token: 0x06000254 RID: 596 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BD")]
		bool IPointerEventInternal.triggeredByOS
		{
			[Token(Token = "0x6000253")]
			[Address(RVA = "0x615880", Offset = "0x614C80", VA = "0x10615880", Slot = "33")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000254")]
			[Address(RVA = "0x615A40", Offset = "0x614E40", VA = "0x10615A40", Slot = "34")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000255 RID: 597 RVA: 0x00002E20 File Offset: 0x00001020
		// (set) Token: 0x06000256 RID: 598 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BE")]
		bool IPointerEventInternal.recomputeTopElementUnderPointer
		{
			[Token(Token = "0x6000255")]
			[Address(RVA = "0xFA3050", Offset = "0xFA2450", VA = "0x10FA3050", Slot = "35")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000256")]
			[Address(RVA = "0xFA3060", Offset = "0xFA2460", VA = "0x10FA3060", Slot = "36")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000257")]
		[Address(RVA = "0xF9B560", Offset = "0xF9A960", VA = "0x10F9B560", Slot = "12")]
		protected override void Init()
		{
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000258")]
		[Address(RVA = "0xFA2BB0", Offset = "0xFA1FB0", VA = "0x10FA2BB0")]
		private void LocalInit()
		{
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000218A File Offset: 0x0000038A
		// (set) Token: 0x0600025A RID: 602 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BF")]
		public override IEventHandler currentTarget
		{
			[Token(Token = "0x6000259")]
			[Address(RVA = "0xFA0630", Offset = "0xF9FA30", VA = "0x10FA0630", Slot = "10")]
			get
			{
				return null;
			}
			[Token(Token = "0x600025A")]
			[Address(RVA = "0xFA3240", Offset = "0xFA2640", VA = "0x10FA3240", Slot = "11")]
			internal set
			{
			}
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00002E38 File Offset: 0x00001038
		[Token(Token = "0x600025B")]
		[Address(RVA = "0xFA2B60", Offset = "0xFA1F60", VA = "0x10FA2B60")]
		private static bool IsMouse(Event systemEvent)
		{
			return default(bool);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x600025C")]
		[Address(RVA = "0xFA1000", Offset = "0xFA0400", VA = "0x10FA1000")]
		public static T GetPooled(Event systemEvent)
		{
			return null;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x600025D")]
		[Address(RVA = "0xFA2810", Offset = "0xFA1C10", VA = "0x10FA2810")]
		internal static T GetPooled(IPointerEvent triggerEvent, Vector2 position, int pointerId)
		{
			return null;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x600025E")]
		[Address(RVA = "0xFA1EB0", Offset = "0xFA12B0", VA = "0x10FA1EB0")]
		public static T GetPooled(IPointerEvent triggerEvent)
		{
			return null;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600025F")]
		[Address(RVA = "0xFA2F40", Offset = "0xFA2340", VA = "0x10FA2F40", Slot = "7")]
		protected internal override void PreDispatch(IPanel panel)
		{
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000260")]
		[Address(RVA = "0xFA2E70", Offset = "0xFA2270", VA = "0x10FA2E70", Slot = "9")]
		protected internal override void PostDispatch(IPanel panel)
		{
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000261")]
		[Address(RVA = "0xFA3080", Offset = "0xFA2480", VA = "0x10FA3080")]
		protected PointerEventBase()
		{
		}

		// Token: 0x0400011A RID: 282
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400011A")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private int <pointerId>k__BackingField;

		// Token: 0x0400011B RID: 283
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400011B")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private string <pointerType>k__BackingField;

		// Token: 0x0400011C RID: 284
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400011C")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <isPrimary>k__BackingField;

		// Token: 0x0400011D RID: 285
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400011D")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private int <button>k__BackingField;

		// Token: 0x0400011E RID: 286
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400011E")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private int <pressedButtons>k__BackingField;

		// Token: 0x0400011F RID: 287
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400011F")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private Vector3 <position>k__BackingField;

		// Token: 0x04000120 RID: 288
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000120")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private Vector3 <localPosition>k__BackingField;

		// Token: 0x04000121 RID: 289
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000121")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private Vector3 <deltaPosition>k__BackingField;

		// Token: 0x04000122 RID: 290
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000122")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private float <deltaTime>k__BackingField;

		// Token: 0x04000123 RID: 291
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000123")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private int <clickCount>k__BackingField;

		// Token: 0x04000124 RID: 292
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000124")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private float <pressure>k__BackingField;

		// Token: 0x04000125 RID: 293
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000125")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private float <tangentialPressure>k__BackingField;

		// Token: 0x04000126 RID: 294
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000126")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private float <altitudeAngle>k__BackingField;

		// Token: 0x04000127 RID: 295
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000127")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private float <azimuthAngle>k__BackingField;

		// Token: 0x04000128 RID: 296
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000128")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private float <twist>k__BackingField;

		// Token: 0x04000129 RID: 297
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000129")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private Vector2 <radius>k__BackingField;

		// Token: 0x0400012A RID: 298
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400012A")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private Vector2 <radiusVariance>k__BackingField;

		// Token: 0x0400012B RID: 299
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400012B")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private EventModifiers <modifiers>k__BackingField;

		// Token: 0x0400012C RID: 300
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400012C")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private bool <UnityEngine.UIElements.IPointerEventInternal.triggeredByOS>k__BackingField;

		// Token: 0x0400012D RID: 301
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400012D")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <UnityEngine.UIElements.IPointerEventInternal.recomputeTopElementUnderPointer>k__BackingField;
	}
}
