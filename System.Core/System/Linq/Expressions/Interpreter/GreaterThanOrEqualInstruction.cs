using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000142 RID: 322
	[Token(Token = "0x2000142")]
	internal abstract class GreaterThanOrEqualInstruction : Instruction
	{
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x00004218 File Offset: 0x00002418
		[Token(Token = "0x170001A5")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000710")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x00004230 File Offset: 0x00002430
		[Token(Token = "0x170001A6")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000711")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001A7")]
		public override string InstructionName
		{
			[Token(Token = "0x6000712")]
			[Address(RVA = "0x9C05C0", Offset = "0x9BF9C0", VA = "0x109C05C0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000713")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		private GreaterThanOrEqualInstruction(object nullValue)
		{
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000714")]
		[Address(RVA = "0x9BFD90", Offset = "0x9BF190", VA = "0x109BFD90")]
		public static Instruction Create(Type type, bool liftedToNull = false)
		{
			return null;
		}

		// Token: 0x0400026A RID: 618
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400026A")]
		private readonly object _nullValue;

		// Token: 0x0400026B RID: 619
		[Token(Token = "0x400026B")]
		private static Instruction s_SByte;

		// Token: 0x0400026C RID: 620
		[Token(Token = "0x400026C")]
		private static Instruction s_Int16;

		// Token: 0x0400026D RID: 621
		[Token(Token = "0x400026D")]
		private static Instruction s_Char;

		// Token: 0x0400026E RID: 622
		[Token(Token = "0x400026E")]
		private static Instruction s_Int32;

		// Token: 0x0400026F RID: 623
		[Token(Token = "0x400026F")]
		private static Instruction s_Int64;

		// Token: 0x04000270 RID: 624
		[Token(Token = "0x4000270")]
		private static Instruction s_Byte;

		// Token: 0x04000271 RID: 625
		[Token(Token = "0x4000271")]
		private static Instruction s_UInt16;

		// Token: 0x04000272 RID: 626
		[Token(Token = "0x4000272")]
		private static Instruction s_UInt32;

		// Token: 0x04000273 RID: 627
		[Token(Token = "0x4000273")]
		private static Instruction s_UInt64;

		// Token: 0x04000274 RID: 628
		[Token(Token = "0x4000274")]
		private static Instruction s_Single;

		// Token: 0x04000275 RID: 629
		[Token(Token = "0x4000275")]
		private static Instruction s_Double;

		// Token: 0x04000276 RID: 630
		[Token(Token = "0x4000276")]
		private static Instruction s_liftedToNullSByte;

		// Token: 0x04000277 RID: 631
		[Token(Token = "0x4000277")]
		private static Instruction s_liftedToNullInt16;

		// Token: 0x04000278 RID: 632
		[Token(Token = "0x4000278")]
		private static Instruction s_liftedToNullChar;

		// Token: 0x04000279 RID: 633
		[Token(Token = "0x4000279")]
		private static Instruction s_liftedToNullInt32;

		// Token: 0x0400027A RID: 634
		[Token(Token = "0x400027A")]
		private static Instruction s_liftedToNullInt64;

		// Token: 0x0400027B RID: 635
		[Token(Token = "0x400027B")]
		private static Instruction s_liftedToNullByte;

		// Token: 0x0400027C RID: 636
		[Token(Token = "0x400027C")]
		private static Instruction s_liftedToNullUInt16;

		// Token: 0x0400027D RID: 637
		[Token(Token = "0x400027D")]
		private static Instruction s_liftedToNullUInt32;

		// Token: 0x0400027E RID: 638
		[Token(Token = "0x400027E")]
		private static Instruction s_liftedToNullUInt64;

		// Token: 0x0400027F RID: 639
		[Token(Token = "0x400027F")]
		private static Instruction s_liftedToNullSingle;

		// Token: 0x04000280 RID: 640
		[Token(Token = "0x4000280")]
		private static Instruction s_liftedToNullDouble;

		// Token: 0x02000143 RID: 323
		[Token(Token = "0x2000143")]
		private sealed class GreaterThanOrEqualSByte : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000715 RID: 1813 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000715")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanOrEqualSByte(object nullValue)
			{
			}

			// Token: 0x06000716 RID: 1814 RVA: 0x00004248 File Offset: 0x00002448
			[Token(Token = "0x6000716")]
			[Address(RVA = "0x9C08A0", Offset = "0x9BFCA0", VA = "0x109C08A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000144 RID: 324
		[Token(Token = "0x2000144")]
		private sealed class GreaterThanOrEqualInt16 : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000717 RID: 1815 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000717")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanOrEqualInt16(object nullValue)
			{
			}

			// Token: 0x06000718 RID: 1816 RVA: 0x00004260 File Offset: 0x00002460
			[Token(Token = "0x6000718")]
			[Address(RVA = "0x9C05F0", Offset = "0x9BF9F0", VA = "0x109C05F0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000145 RID: 325
		[Token(Token = "0x2000145")]
		private sealed class GreaterThanOrEqualChar : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000719 RID: 1817 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000719")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanOrEqualChar(object nullValue)
			{
			}

			// Token: 0x0600071A RID: 1818 RVA: 0x00004278 File Offset: 0x00002478
			[Token(Token = "0x600071A")]
			[Address(RVA = "0x9BFBE0", Offset = "0x9BEFE0", VA = "0x109BFBE0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000146 RID: 326
		[Token(Token = "0x2000146")]
		private sealed class GreaterThanOrEqualInt32 : GreaterThanOrEqualInstruction
		{
			// Token: 0x0600071B RID: 1819 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600071B")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanOrEqualInt32(object nullValue)
			{
			}

			// Token: 0x0600071C RID: 1820 RVA: 0x00004290 File Offset: 0x00002490
			[Token(Token = "0x600071C")]
			[Address(RVA = "0x9C06C0", Offset = "0x9BFAC0", VA = "0x109C06C0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000147 RID: 327
		[Token(Token = "0x2000147")]
		private sealed class GreaterThanOrEqualInt64 : GreaterThanOrEqualInstruction
		{
			// Token: 0x0600071D RID: 1821 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600071D")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanOrEqualInt64(object nullValue)
			{
			}

			// Token: 0x0600071E RID: 1822 RVA: 0x000042A8 File Offset: 0x000024A8
			[Token(Token = "0x600071E")]
			[Address(RVA = "0x9C0790", Offset = "0x9BFB90", VA = "0x109C0790", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000148 RID: 328
		[Token(Token = "0x2000148")]
		private sealed class GreaterThanOrEqualByte : GreaterThanOrEqualInstruction
		{
			// Token: 0x0600071F RID: 1823 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600071F")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanOrEqualByte(object nullValue)
			{
			}

			// Token: 0x06000720 RID: 1824 RVA: 0x000042C0 File Offset: 0x000024C0
			[Token(Token = "0x6000720")]
			[Address(RVA = "0x9BFB10", Offset = "0x9BEF10", VA = "0x109BFB10", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000149 RID: 329
		[Token(Token = "0x2000149")]
		private sealed class GreaterThanOrEqualUInt16 : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000721 RID: 1825 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000721")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanOrEqualUInt16(object nullValue)
			{
			}

			// Token: 0x06000722 RID: 1826 RVA: 0x000042D8 File Offset: 0x000024D8
			[Token(Token = "0x6000722")]
			[Address(RVA = "0x9C0A40", Offset = "0x9BFE40", VA = "0x109C0A40", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x0200014A RID: 330
		[Token(Token = "0x200014A")]
		private sealed class GreaterThanOrEqualUInt32 : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000723 RID: 1827 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000723")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanOrEqualUInt32(object nullValue)
			{
			}

			// Token: 0x06000724 RID: 1828 RVA: 0x000042F0 File Offset: 0x000024F0
			[Token(Token = "0x6000724")]
			[Address(RVA = "0x9C0B10", Offset = "0x9BFF10", VA = "0x109C0B10", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x0200014B RID: 331
		[Token(Token = "0x200014B")]
		private sealed class GreaterThanOrEqualUInt64 : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000725 RID: 1829 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000725")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanOrEqualUInt64(object nullValue)
			{
			}

			// Token: 0x06000726 RID: 1830 RVA: 0x00004308 File Offset: 0x00002508
			[Token(Token = "0x6000726")]
			[Address(RVA = "0x9C0BE0", Offset = "0x9BFFE0", VA = "0x109C0BE0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x0200014C RID: 332
		[Token(Token = "0x200014C")]
		private sealed class GreaterThanOrEqualSingle : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000727 RID: 1831 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000727")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanOrEqualSingle(object nullValue)
			{
			}

			// Token: 0x06000728 RID: 1832 RVA: 0x00004320 File Offset: 0x00002520
			[Token(Token = "0x6000728")]
			[Address(RVA = "0x9C0970", Offset = "0x9BFD70", VA = "0x109C0970", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x0200014D RID: 333
		[Token(Token = "0x200014D")]
		private sealed class GreaterThanOrEqualDouble : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000729 RID: 1833 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000729")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			public GreaterThanOrEqualDouble(object nullValue)
			{
			}

			// Token: 0x0600072A RID: 1834 RVA: 0x00004338 File Offset: 0x00002538
			[Token(Token = "0x600072A")]
			[Address(RVA = "0x9BFCB0", Offset = "0x9BF0B0", VA = "0x109BFCB0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}
	}
}
