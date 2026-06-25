using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000136 RID: 310
	[Token(Token = "0x2000136")]
	internal abstract class GreaterThanInstruction : Instruction
	{
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x000040E0 File Offset: 0x000022E0
		[Token(Token = "0x170001A2")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60006F5")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x000040F8 File Offset: 0x000022F8
		[Token(Token = "0x170001A3")]
		public override int ProducedStack
		{
			[Token(Token = "0x60006F6")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001A4")]
		public override string InstructionName
		{
			[Token(Token = "0x60006F7")]
			[Address(RVA = "0x9BF830", Offset = "0x9BEC30", VA = "0x109BF830", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006F8")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		private GreaterThanInstruction(object nullValue)
		{
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006F9")]
		[Address(RVA = "0x9BF000", Offset = "0x9BE400", VA = "0x109BF000")]
		public static Instruction Create(Type type, bool liftedToNull = false)
		{
			return null;
		}

		// Token: 0x04000253 RID: 595
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000253")]
		private readonly object _nullValue;

		// Token: 0x04000254 RID: 596
		[Token(Token = "0x4000254")]
		private static Instruction s_SByte;

		// Token: 0x04000255 RID: 597
		[Token(Token = "0x4000255")]
		private static Instruction s_Int16;

		// Token: 0x04000256 RID: 598
		[Token(Token = "0x4000256")]
		private static Instruction s_Char;

		// Token: 0x04000257 RID: 599
		[Token(Token = "0x4000257")]
		private static Instruction s_Int32;

		// Token: 0x04000258 RID: 600
		[Token(Token = "0x4000258")]
		private static Instruction s_Int64;

		// Token: 0x04000259 RID: 601
		[Token(Token = "0x4000259")]
		private static Instruction s_Byte;

		// Token: 0x0400025A RID: 602
		[Token(Token = "0x400025A")]
		private static Instruction s_UInt16;

		// Token: 0x0400025B RID: 603
		[Token(Token = "0x400025B")]
		private static Instruction s_UInt32;

		// Token: 0x0400025C RID: 604
		[Token(Token = "0x400025C")]
		private static Instruction s_UInt64;

		// Token: 0x0400025D RID: 605
		[Token(Token = "0x400025D")]
		private static Instruction s_Single;

		// Token: 0x0400025E RID: 606
		[Token(Token = "0x400025E")]
		private static Instruction s_Double;

		// Token: 0x0400025F RID: 607
		[Token(Token = "0x400025F")]
		private static Instruction s_liftedToNullSByte;

		// Token: 0x04000260 RID: 608
		[Token(Token = "0x4000260")]
		private static Instruction s_liftedToNullInt16;

		// Token: 0x04000261 RID: 609
		[Token(Token = "0x4000261")]
		private static Instruction s_liftedToNullChar;

		// Token: 0x04000262 RID: 610
		[Token(Token = "0x4000262")]
		private static Instruction s_liftedToNullInt32;

		// Token: 0x04000263 RID: 611
		[Token(Token = "0x4000263")]
		private static Instruction s_liftedToNullInt64;

		// Token: 0x04000264 RID: 612
		[Token(Token = "0x4000264")]
		private static Instruction s_liftedToNullByte;

		// Token: 0x04000265 RID: 613
		[Token(Token = "0x4000265")]
		private static Instruction s_liftedToNullUInt16;

		// Token: 0x04000266 RID: 614
		[Token(Token = "0x4000266")]
		private static Instruction s_liftedToNullUInt32;

		// Token: 0x04000267 RID: 615
		[Token(Token = "0x4000267")]
		private static Instruction s_liftedToNullUInt64;

		// Token: 0x04000268 RID: 616
		[Token(Token = "0x4000268")]
		private static Instruction s_liftedToNullSingle;

		// Token: 0x04000269 RID: 617
		[Token(Token = "0x4000269")]
		private static Instruction s_liftedToNullDouble;

		// Token: 0x02000137 RID: 311
		[Token(Token = "0x2000137")]
		private sealed class GreaterThanSByte : GreaterThanInstruction
		{
			// Token: 0x060006FA RID: 1786 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006FA")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanSByte(object nullValue)
			{
			}

			// Token: 0x060006FB RID: 1787 RVA: 0x00004110 File Offset: 0x00002310
			[Token(Token = "0x60006FB")]
			[Address(RVA = "0x9C0CF0", Offset = "0x9C00F0", VA = "0x109C0CF0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000138 RID: 312
		[Token(Token = "0x2000138")]
		private sealed class GreaterThanInt16 : GreaterThanInstruction
		{
			// Token: 0x060006FC RID: 1788 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006FC")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanInt16(object nullValue)
			{
			}

			// Token: 0x060006FD RID: 1789 RVA: 0x00004128 File Offset: 0x00002328
			[Token(Token = "0x60006FD")]
			[Address(RVA = "0x9BF860", Offset = "0x9BEC60", VA = "0x109BF860", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000139 RID: 313
		[Token(Token = "0x2000139")]
		private sealed class GreaterThanChar : GreaterThanInstruction
		{
			// Token: 0x060006FE RID: 1790 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006FE")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanChar(object nullValue)
			{
			}

			// Token: 0x060006FF RID: 1791 RVA: 0x00004140 File Offset: 0x00002340
			[Token(Token = "0x60006FF")]
			[Address(RVA = "0x9BEE40", Offset = "0x9BE240", VA = "0x109BEE40", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x0200013A RID: 314
		[Token(Token = "0x200013A")]
		private sealed class GreaterThanInt32 : GreaterThanInstruction
		{
			// Token: 0x06000700 RID: 1792 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000700")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanInt32(object nullValue)
			{
			}

			// Token: 0x06000701 RID: 1793 RVA: 0x00004158 File Offset: 0x00002358
			[Token(Token = "0x6000701")]
			[Address(RVA = "0x9BF930", Offset = "0x9BED30", VA = "0x109BF930", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x0200013B RID: 315
		[Token(Token = "0x200013B")]
		private sealed class GreaterThanInt64 : GreaterThanInstruction
		{
			// Token: 0x06000702 RID: 1794 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000702")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanInt64(object nullValue)
			{
			}

			// Token: 0x06000703 RID: 1795 RVA: 0x00004170 File Offset: 0x00002370
			[Token(Token = "0x6000703")]
			[Address(RVA = "0x9BFA00", Offset = "0x9BEE00", VA = "0x109BFA00", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x0200013C RID: 316
		[Token(Token = "0x200013C")]
		private sealed class GreaterThanByte : GreaterThanInstruction
		{
			// Token: 0x06000704 RID: 1796 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000704")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanByte(object nullValue)
			{
			}

			// Token: 0x06000705 RID: 1797 RVA: 0x00004188 File Offset: 0x00002388
			[Token(Token = "0x6000705")]
			[Address(RVA = "0x9BED70", Offset = "0x9BE170", VA = "0x109BED70", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x0200013D RID: 317
		[Token(Token = "0x200013D")]
		private sealed class GreaterThanUInt16 : GreaterThanInstruction
		{
			// Token: 0x06000706 RID: 1798 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000706")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanUInt16(object nullValue)
			{
			}

			// Token: 0x06000707 RID: 1799 RVA: 0x000041A0 File Offset: 0x000023A0
			[Token(Token = "0x6000707")]
			[Address(RVA = "0x9C0E90", Offset = "0x9C0290", VA = "0x109C0E90", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x0200013E RID: 318
		[Token(Token = "0x200013E")]
		private sealed class GreaterThanUInt32 : GreaterThanInstruction
		{
			// Token: 0x06000708 RID: 1800 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000708")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanUInt32(object nullValue)
			{
			}

			// Token: 0x06000709 RID: 1801 RVA: 0x000041B8 File Offset: 0x000023B8
			[Token(Token = "0x6000709")]
			[Address(RVA = "0x9C0F60", Offset = "0x9C0360", VA = "0x109C0F60", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x0200013F RID: 319
		[Token(Token = "0x200013F")]
		private sealed class GreaterThanUInt64 : GreaterThanInstruction
		{
			// Token: 0x0600070A RID: 1802 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600070A")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanUInt64(object nullValue)
			{
			}

			// Token: 0x0600070B RID: 1803 RVA: 0x000041D0 File Offset: 0x000023D0
			[Token(Token = "0x600070B")]
			[Address(RVA = "0x9C1030", Offset = "0x9C0430", VA = "0x109C1030", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000140 RID: 320
		[Token(Token = "0x2000140")]
		private sealed class GreaterThanSingle : GreaterThanInstruction
		{
			// Token: 0x0600070C RID: 1804 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600070C")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanSingle(object nullValue)
			{
			}

			// Token: 0x0600070D RID: 1805 RVA: 0x000041E8 File Offset: 0x000023E8
			[Token(Token = "0x600070D")]
			[Address(RVA = "0x9C0DC0", Offset = "0x9C01C0", VA = "0x109C0DC0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000141 RID: 321
		[Token(Token = "0x2000141")]
		private sealed class GreaterThanDouble : GreaterThanInstruction
		{
			// Token: 0x0600070E RID: 1806 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600070E")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanDouble(object nullValue)
			{
			}

			// Token: 0x0600070F RID: 1807 RVA: 0x00004200 File Offset: 0x00002400
			[Token(Token = "0x600070F")]
			[Address(RVA = "0x9BEF10", Offset = "0x9BE310", VA = "0x109BEF10", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}
	}
}
