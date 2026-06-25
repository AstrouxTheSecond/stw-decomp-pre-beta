using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200010D RID: 269
	[Token(Token = "0x200010D")]
	internal abstract class EqualInstruction : Instruction
	{
		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x00003C78 File Offset: 0x00001E78
		[Token(Token = "0x17000193")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000694")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000695 RID: 1685 RVA: 0x00003C90 File Offset: 0x00001E90
		[Token(Token = "0x17000194")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000695")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000195")]
		public override string InstructionName
		{
			[Token(Token = "0x6000696")]
			[Address(RVA = "0x9B9BE0", Offset = "0x9B8FE0", VA = "0x109B9BE0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000697")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private EqualInstruction()
		{
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000698")]
		[Address(RVA = "0x9B9500", Offset = "0x9B8900", VA = "0x109B9500")]
		public static Instruction Create(Type type, bool liftedToNull)
		{
			return null;
		}

		// Token: 0x04000230 RID: 560
		[Token(Token = "0x4000230")]
		private static Instruction s_reference;

		// Token: 0x04000231 RID: 561
		[Token(Token = "0x4000231")]
		private static Instruction s_Boolean;

		// Token: 0x04000232 RID: 562
		[Token(Token = "0x4000232")]
		private static Instruction s_SByte;

		// Token: 0x04000233 RID: 563
		[Token(Token = "0x4000233")]
		private static Instruction s_Int16;

		// Token: 0x04000234 RID: 564
		[Token(Token = "0x4000234")]
		private static Instruction s_Char;

		// Token: 0x04000235 RID: 565
		[Token(Token = "0x4000235")]
		private static Instruction s_Int32;

		// Token: 0x04000236 RID: 566
		[Token(Token = "0x4000236")]
		private static Instruction s_Int64;

		// Token: 0x04000237 RID: 567
		[Token(Token = "0x4000237")]
		private static Instruction s_Byte;

		// Token: 0x04000238 RID: 568
		[Token(Token = "0x4000238")]
		private static Instruction s_UInt16;

		// Token: 0x04000239 RID: 569
		[Token(Token = "0x4000239")]
		private static Instruction s_UInt32;

		// Token: 0x0400023A RID: 570
		[Token(Token = "0x400023A")]
		private static Instruction s_UInt64;

		// Token: 0x0400023B RID: 571
		[Token(Token = "0x400023B")]
		private static Instruction s_Single;

		// Token: 0x0400023C RID: 572
		[Token(Token = "0x400023C")]
		private static Instruction s_Double;

		// Token: 0x0400023D RID: 573
		[Token(Token = "0x400023D")]
		private static Instruction s_BooleanLiftedToNull;

		// Token: 0x0400023E RID: 574
		[Token(Token = "0x400023E")]
		private static Instruction s_SByteLiftedToNull;

		// Token: 0x0400023F RID: 575
		[Token(Token = "0x400023F")]
		private static Instruction s_Int16LiftedToNull;

		// Token: 0x04000240 RID: 576
		[Token(Token = "0x4000240")]
		private static Instruction s_CharLiftedToNull;

		// Token: 0x04000241 RID: 577
		[Token(Token = "0x4000241")]
		private static Instruction s_Int32LiftedToNull;

		// Token: 0x04000242 RID: 578
		[Token(Token = "0x4000242")]
		private static Instruction s_Int64LiftedToNull;

		// Token: 0x04000243 RID: 579
		[Token(Token = "0x4000243")]
		private static Instruction s_ByteLiftedToNull;

		// Token: 0x04000244 RID: 580
		[Token(Token = "0x4000244")]
		private static Instruction s_UInt16LiftedToNull;

		// Token: 0x04000245 RID: 581
		[Token(Token = "0x4000245")]
		private static Instruction s_UInt32LiftedToNull;

		// Token: 0x04000246 RID: 582
		[Token(Token = "0x4000246")]
		private static Instruction s_UInt64LiftedToNull;

		// Token: 0x04000247 RID: 583
		[Token(Token = "0x4000247")]
		private static Instruction s_SingleLiftedToNull;

		// Token: 0x04000248 RID: 584
		[Token(Token = "0x4000248")]
		private static Instruction s_DoubleLiftedToNull;

		// Token: 0x0200010E RID: 270
		[Token(Token = "0x200010E")]
		private sealed class EqualBoolean : EqualInstruction
		{
			// Token: 0x06000699 RID: 1689 RVA: 0x00003CA8 File Offset: 0x00001EA8
			[Token(Token = "0x6000699")]
			[Address(RVA = "0x9B8F50", Offset = "0x9B8350", VA = "0x109B8F50", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600069A RID: 1690 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600069A")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualBoolean()
			{
			}
		}

		// Token: 0x0200010F RID: 271
		[Token(Token = "0x200010F")]
		private sealed class EqualSByte : EqualInstruction
		{
			// Token: 0x0600069B RID: 1691 RVA: 0x00003CC0 File Offset: 0x00001EC0
			[Token(Token = "0x600069B")]
			[Address(RVA = "0x9BA220", Offset = "0x9B9620", VA = "0x109BA220", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600069C RID: 1692 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600069C")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualSByte()
			{
			}
		}

		// Token: 0x02000110 RID: 272
		[Token(Token = "0x2000110")]
		private sealed class EqualInt16 : EqualInstruction
		{
			// Token: 0x0600069D RID: 1693 RVA: 0x00003CD8 File Offset: 0x00001ED8
			[Token(Token = "0x600069D")]
			[Address(RVA = "0x9B9CE0", Offset = "0x9B90E0", VA = "0x109B9CE0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600069E RID: 1694 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600069E")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualInt16()
			{
			}
		}

		// Token: 0x02000111 RID: 273
		[Token(Token = "0x2000111")]
		private sealed class EqualChar : EqualInstruction
		{
			// Token: 0x0600069F RID: 1695 RVA: 0x00003CF0 File Offset: 0x00001EF0
			[Token(Token = "0x600069F")]
			[Address(RVA = "0x9B9270", Offset = "0x9B8670", VA = "0x109B9270", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006A0 RID: 1696 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006A0")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualChar()
			{
			}
		}

		// Token: 0x02000112 RID: 274
		[Token(Token = "0x2000112")]
		private sealed class EqualInt32 : EqualInstruction
		{
			// Token: 0x060006A1 RID: 1697 RVA: 0x00003D08 File Offset: 0x00001F08
			[Token(Token = "0x60006A1")]
			[Address(RVA = "0x9B9E80", Offset = "0x9B9280", VA = "0x109B9E80", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006A2 RID: 1698 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006A2")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualInt32()
			{
			}
		}

		// Token: 0x02000113 RID: 275
		[Token(Token = "0x2000113")]
		private sealed class EqualInt64 : EqualInstruction
		{
			// Token: 0x060006A3 RID: 1699 RVA: 0x00003D20 File Offset: 0x00001F20
			[Token(Token = "0x60006A3")]
			[Address(RVA = "0x9BA020", Offset = "0x9B9420", VA = "0x109BA020", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006A4 RID: 1700 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006A4")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualInt64()
			{
			}
		}

		// Token: 0x02000114 RID: 276
		[Token(Token = "0x2000114")]
		private sealed class EqualByte : EqualInstruction
		{
			// Token: 0x060006A5 RID: 1701 RVA: 0x00003D38 File Offset: 0x00001F38
			[Token(Token = "0x60006A5")]
			[Address(RVA = "0x9B90E0", Offset = "0x9B84E0", VA = "0x109B90E0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006A6 RID: 1702 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006A6")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualByte()
			{
			}
		}

		// Token: 0x02000115 RID: 277
		[Token(Token = "0x2000115")]
		private sealed class EqualUInt16 : EqualInstruction
		{
			// Token: 0x060006A7 RID: 1703 RVA: 0x00003D50 File Offset: 0x00001F50
			[Token(Token = "0x60006A7")]
			[Address(RVA = "0x9BA570", Offset = "0x9B9970", VA = "0x109BA570", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006A8 RID: 1704 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006A8")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualUInt16()
			{
			}
		}

		// Token: 0x02000116 RID: 278
		[Token(Token = "0x2000116")]
		private sealed class EqualUInt32 : EqualInstruction
		{
			// Token: 0x060006A9 RID: 1705 RVA: 0x00003D68 File Offset: 0x00001F68
			[Token(Token = "0x60006A9")]
			[Address(RVA = "0x9BA710", Offset = "0x9B9B10", VA = "0x109BA710", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006AA RID: 1706 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006AA")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualUInt32()
			{
			}
		}

		// Token: 0x02000117 RID: 279
		[Token(Token = "0x2000117")]
		private sealed class EqualUInt64 : EqualInstruction
		{
			// Token: 0x060006AB RID: 1707 RVA: 0x00003D80 File Offset: 0x00001F80
			[Token(Token = "0x60006AB")]
			[Address(RVA = "0x9BA8B0", Offset = "0x9B9CB0", VA = "0x109BA8B0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006AC RID: 1708 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006AC")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualUInt64()
			{
			}
		}

		// Token: 0x02000118 RID: 280
		[Token(Token = "0x2000118")]
		private sealed class EqualSingle : EqualInstruction
		{
			// Token: 0x060006AD RID: 1709 RVA: 0x00003D98 File Offset: 0x00001F98
			[Token(Token = "0x60006AD")]
			[Address(RVA = "0x9BA3C0", Offset = "0x9B97C0", VA = "0x109BA3C0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006AE RID: 1710 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006AE")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualSingle()
			{
			}
		}

		// Token: 0x02000119 RID: 281
		[Token(Token = "0x2000119")]
		private sealed class EqualDouble : EqualInstruction
		{
			// Token: 0x060006AF RID: 1711 RVA: 0x00003DB0 File Offset: 0x00001FB0
			[Token(Token = "0x60006AF")]
			[Address(RVA = "0x9B9420", Offset = "0x9B8820", VA = "0x109B9420", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006B0 RID: 1712 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006B0")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualDouble()
			{
			}
		}

		// Token: 0x0200011A RID: 282
		[Token(Token = "0x200011A")]
		private sealed class EqualReference : EqualInstruction
		{
			// Token: 0x060006B1 RID: 1713 RVA: 0x00003DC8 File Offset: 0x00001FC8
			[Token(Token = "0x60006B1")]
			[Address(RVA = "0x9BA100", Offset = "0x9B9500", VA = "0x109BA100", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006B2 RID: 1714 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006B2")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualReference()
			{
			}
		}

		// Token: 0x0200011B RID: 283
		[Token(Token = "0x200011B")]
		private sealed class EqualBooleanLiftedToNull : EqualInstruction
		{
			// Token: 0x060006B3 RID: 1715 RVA: 0x00003DE0 File Offset: 0x00001FE0
			[Token(Token = "0x60006B3")]
			[Address(RVA = "0x9B8E80", Offset = "0x9B8280", VA = "0x109B8E80", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006B4 RID: 1716 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006B4")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualBooleanLiftedToNull()
			{
			}
		}

		// Token: 0x0200011C RID: 284
		[Token(Token = "0x200011C")]
		private sealed class EqualSByteLiftedToNull : EqualInstruction
		{
			// Token: 0x060006B5 RID: 1717 RVA: 0x00003DF8 File Offset: 0x00001FF8
			[Token(Token = "0x60006B5")]
			[Address(RVA = "0x9BA150", Offset = "0x9B9550", VA = "0x109BA150", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006B6 RID: 1718 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006B6")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualSByteLiftedToNull()
			{
			}
		}

		// Token: 0x0200011D RID: 285
		[Token(Token = "0x200011D")]
		private sealed class EqualInt16LiftedToNull : EqualInstruction
		{
			// Token: 0x060006B7 RID: 1719 RVA: 0x00003E10 File Offset: 0x00002010
			[Token(Token = "0x60006B7")]
			[Address(RVA = "0x9B9C10", Offset = "0x9B9010", VA = "0x109B9C10", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006B8 RID: 1720 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006B8")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualInt16LiftedToNull()
			{
			}
		}

		// Token: 0x0200011E RID: 286
		[Token(Token = "0x200011E")]
		private sealed class EqualCharLiftedToNull : EqualInstruction
		{
			// Token: 0x060006B9 RID: 1721 RVA: 0x00003E28 File Offset: 0x00002028
			[Token(Token = "0x60006B9")]
			[Address(RVA = "0x9B91A0", Offset = "0x9B85A0", VA = "0x109B91A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006BA RID: 1722 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006BA")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualCharLiftedToNull()
			{
			}
		}

		// Token: 0x0200011F RID: 287
		[Token(Token = "0x200011F")]
		private sealed class EqualInt32LiftedToNull : EqualInstruction
		{
			// Token: 0x060006BB RID: 1723 RVA: 0x00003E40 File Offset: 0x00002040
			[Token(Token = "0x60006BB")]
			[Address(RVA = "0x9B9DB0", Offset = "0x9B91B0", VA = "0x109B9DB0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006BC RID: 1724 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006BC")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualInt32LiftedToNull()
			{
			}
		}

		// Token: 0x02000120 RID: 288
		[Token(Token = "0x2000120")]
		private sealed class EqualInt64LiftedToNull : EqualInstruction
		{
			// Token: 0x060006BD RID: 1725 RVA: 0x00003E58 File Offset: 0x00002058
			[Token(Token = "0x60006BD")]
			[Address(RVA = "0x9B9F40", Offset = "0x9B9340", VA = "0x109B9F40", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006BE RID: 1726 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006BE")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualInt64LiftedToNull()
			{
			}
		}

		// Token: 0x02000121 RID: 289
		[Token(Token = "0x2000121")]
		private sealed class EqualByteLiftedToNull : EqualInstruction
		{
			// Token: 0x060006BF RID: 1727 RVA: 0x00003E70 File Offset: 0x00002070
			[Token(Token = "0x60006BF")]
			[Address(RVA = "0x9B9010", Offset = "0x9B8410", VA = "0x109B9010", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006C0 RID: 1728 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006C0")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualByteLiftedToNull()
			{
			}
		}

		// Token: 0x02000122 RID: 290
		[Token(Token = "0x2000122")]
		private sealed class EqualUInt16LiftedToNull : EqualInstruction
		{
			// Token: 0x060006C1 RID: 1729 RVA: 0x00003E88 File Offset: 0x00002088
			[Token(Token = "0x60006C1")]
			[Address(RVA = "0x9BA4A0", Offset = "0x9B98A0", VA = "0x109BA4A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006C2 RID: 1730 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006C2")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualUInt16LiftedToNull()
			{
			}
		}

		// Token: 0x02000123 RID: 291
		[Token(Token = "0x2000123")]
		private sealed class EqualUInt32LiftedToNull : EqualInstruction
		{
			// Token: 0x060006C3 RID: 1731 RVA: 0x00003EA0 File Offset: 0x000020A0
			[Token(Token = "0x60006C3")]
			[Address(RVA = "0x9BA640", Offset = "0x9B9A40", VA = "0x109BA640", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006C4 RID: 1732 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006C4")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualUInt32LiftedToNull()
			{
			}
		}

		// Token: 0x02000124 RID: 292
		[Token(Token = "0x2000124")]
		private sealed class EqualUInt64LiftedToNull : EqualInstruction
		{
			// Token: 0x060006C5 RID: 1733 RVA: 0x00003EB8 File Offset: 0x000020B8
			[Token(Token = "0x60006C5")]
			[Address(RVA = "0x9BA7D0", Offset = "0x9B9BD0", VA = "0x109BA7D0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006C6 RID: 1734 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006C6")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualUInt64LiftedToNull()
			{
			}
		}

		// Token: 0x02000125 RID: 293
		[Token(Token = "0x2000125")]
		private sealed class EqualSingleLiftedToNull : EqualInstruction
		{
			// Token: 0x060006C7 RID: 1735 RVA: 0x00003ED0 File Offset: 0x000020D0
			[Token(Token = "0x60006C7")]
			[Address(RVA = "0x9BA2E0", Offset = "0x9B96E0", VA = "0x109BA2E0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006C8 RID: 1736 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006C8")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualSingleLiftedToNull()
			{
			}
		}

		// Token: 0x02000126 RID: 294
		[Token(Token = "0x2000126")]
		private sealed class EqualDoubleLiftedToNull : EqualInstruction
		{
			// Token: 0x060006C9 RID: 1737 RVA: 0x00003EE8 File Offset: 0x000020E8
			[Token(Token = "0x60006C9")]
			[Address(RVA = "0x9B9340", Offset = "0x9B8740", VA = "0x109B9340", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006CA RID: 1738 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006CA")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualDoubleLiftedToNull()
			{
			}
		}
	}
}
