using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200014E RID: 334
	[Token(Token = "0x200014E")]
	internal abstract class IncrementInstruction : Instruction
	{
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x00004350 File Offset: 0x00002550
		[Token(Token = "0x170001A8")]
		public override int ConsumedStack
		{
			[Token(Token = "0x600072B")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x00004368 File Offset: 0x00002568
		[Token(Token = "0x170001A9")]
		public override int ProducedStack
		{
			[Token(Token = "0x600072C")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001AA")]
		public override string InstructionName
		{
			[Token(Token = "0x600072D")]
			[Address(RVA = "0x9C1470", Offset = "0x9C0870", VA = "0x109C1470", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600072E")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private IncrementInstruction()
		{
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600072F")]
		[Address(RVA = "0x9C11F0", Offset = "0x9C05F0", VA = "0x109C11F0")]
		public static Instruction Create(Type type)
		{
			return null;
		}

		// Token: 0x04000281 RID: 641
		[Token(Token = "0x4000281")]
		private static Instruction s_Int16;

		// Token: 0x04000282 RID: 642
		[Token(Token = "0x4000282")]
		private static Instruction s_Int32;

		// Token: 0x04000283 RID: 643
		[Token(Token = "0x4000283")]
		private static Instruction s_Int64;

		// Token: 0x04000284 RID: 644
		[Token(Token = "0x4000284")]
		private static Instruction s_UInt16;

		// Token: 0x04000285 RID: 645
		[Token(Token = "0x4000285")]
		private static Instruction s_UInt32;

		// Token: 0x04000286 RID: 646
		[Token(Token = "0x4000286")]
		private static Instruction s_UInt64;

		// Token: 0x04000287 RID: 647
		[Token(Token = "0x4000287")]
		private static Instruction s_Single;

		// Token: 0x04000288 RID: 648
		[Token(Token = "0x4000288")]
		private static Instruction s_Double;

		// Token: 0x0200014F RID: 335
		[Token(Token = "0x200014F")]
		private sealed class IncrementInt16 : IncrementInstruction
		{
			// Token: 0x06000730 RID: 1840 RVA: 0x00004380 File Offset: 0x00002580
			[Token(Token = "0x6000730")]
			[Address(RVA = "0x9C14A0", Offset = "0x9C08A0", VA = "0x109C14A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000731 RID: 1841 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000731")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public IncrementInt16()
			{
			}
		}

		// Token: 0x02000150 RID: 336
		[Token(Token = "0x2000150")]
		private sealed class IncrementInt32 : IncrementInstruction
		{
			// Token: 0x06000732 RID: 1842 RVA: 0x00004398 File Offset: 0x00002598
			[Token(Token = "0x6000732")]
			[Address(RVA = "0x9C1530", Offset = "0x9C0930", VA = "0x109C1530", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000733 RID: 1843 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000733")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public IncrementInt32()
			{
			}
		}

		// Token: 0x02000151 RID: 337
		[Token(Token = "0x2000151")]
		private sealed class IncrementInt64 : IncrementInstruction
		{
			// Token: 0x06000734 RID: 1844 RVA: 0x000043B0 File Offset: 0x000025B0
			[Token(Token = "0x6000734")]
			[Address(RVA = "0x9C15C0", Offset = "0x9C09C0", VA = "0x109C15C0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000735 RID: 1845 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000735")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public IncrementInt64()
			{
			}
		}

		// Token: 0x02000152 RID: 338
		[Token(Token = "0x2000152")]
		private sealed class IncrementUInt16 : IncrementInstruction
		{
			// Token: 0x06000736 RID: 1846 RVA: 0x000043C8 File Offset: 0x000025C8
			[Token(Token = "0x6000736")]
			[Address(RVA = "0x9C1720", Offset = "0x9C0B20", VA = "0x109C1720", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000737 RID: 1847 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000737")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public IncrementUInt16()
			{
			}
		}

		// Token: 0x02000153 RID: 339
		[Token(Token = "0x2000153")]
		private sealed class IncrementUInt32 : IncrementInstruction
		{
			// Token: 0x06000738 RID: 1848 RVA: 0x000043E0 File Offset: 0x000025E0
			[Token(Token = "0x6000738")]
			[Address(RVA = "0x9C17B0", Offset = "0x9C0BB0", VA = "0x109C17B0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000739 RID: 1849 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000739")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public IncrementUInt32()
			{
			}
		}

		// Token: 0x02000154 RID: 340
		[Token(Token = "0x2000154")]
		private sealed class IncrementUInt64 : IncrementInstruction
		{
			// Token: 0x0600073A RID: 1850 RVA: 0x000043F8 File Offset: 0x000025F8
			[Token(Token = "0x600073A")]
			[Address(RVA = "0x9C1850", Offset = "0x9C0C50", VA = "0x109C1850", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600073B RID: 1851 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600073B")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public IncrementUInt64()
			{
			}
		}

		// Token: 0x02000155 RID: 341
		[Token(Token = "0x2000155")]
		private sealed class IncrementSingle : IncrementInstruction
		{
			// Token: 0x0600073C RID: 1852 RVA: 0x00004410 File Offset: 0x00002610
			[Token(Token = "0x600073C")]
			[Address(RVA = "0x9C1670", Offset = "0x9C0A70", VA = "0x109C1670", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600073D RID: 1853 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600073D")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public IncrementSingle()
			{
			}
		}

		// Token: 0x02000156 RID: 342
		[Token(Token = "0x2000156")]
		private sealed class IncrementDouble : IncrementInstruction
		{
			// Token: 0x0600073E RID: 1854 RVA: 0x00004428 File Offset: 0x00002628
			[Token(Token = "0x600073E")]
			[Address(RVA = "0x9C1140", Offset = "0x9C0540", VA = "0x109C1140", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600073F RID: 1855 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600073F")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public IncrementDouble()
			{
			}
		}
	}
}
