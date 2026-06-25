using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000163 RID: 355
	[Token(Token = "0x2000163")]
	internal abstract class LeftShiftInstruction : Instruction
	{
		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x00004698 File Offset: 0x00002898
		[Token(Token = "0x170001BF")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60007FC")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x000046B0 File Offset: 0x000028B0
		[Token(Token = "0x170001C0")]
		public override int ProducedStack
		{
			[Token(Token = "0x60007FD")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060007FE RID: 2046 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001C1")]
		public override string InstructionName
		{
			[Token(Token = "0x60007FE")]
			[Address(RVA = "0x6D78C0", Offset = "0x6D6CC0", VA = "0x106D78C0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007FF")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		private LeftShiftInstruction()
		{
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000800")]
		[Address(RVA = "0x6D7640", Offset = "0x6D6A40", VA = "0x106D7640")]
		public static Instruction Create(Type type)
		{
			return null;
		}

		// Token: 0x040002D4 RID: 724
		[Token(Token = "0x40002D4")]
		private static Instruction s_SByte;

		// Token: 0x040002D5 RID: 725
		[Token(Token = "0x40002D5")]
		private static Instruction s_Int16;

		// Token: 0x040002D6 RID: 726
		[Token(Token = "0x40002D6")]
		private static Instruction s_Int32;

		// Token: 0x040002D7 RID: 727
		[Token(Token = "0x40002D7")]
		private static Instruction s_Int64;

		// Token: 0x040002D8 RID: 728
		[Token(Token = "0x40002D8")]
		private static Instruction s_Byte;

		// Token: 0x040002D9 RID: 729
		[Token(Token = "0x40002D9")]
		private static Instruction s_UInt16;

		// Token: 0x040002DA RID: 730
		[Token(Token = "0x40002DA")]
		private static Instruction s_UInt32;

		// Token: 0x040002DB RID: 731
		[Token(Token = "0x40002DB")]
		private static Instruction s_UInt64;

		// Token: 0x02000164 RID: 356
		[Token(Token = "0x2000164")]
		private sealed class LeftShiftSByte : LeftShiftInstruction
		{
			// Token: 0x06000801 RID: 2049 RVA: 0x000046C8 File Offset: 0x000028C8
			[Token(Token = "0x6000801")]
			[Address(RVA = "0x6D7D50", Offset = "0x6D7150", VA = "0x106D7D50", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000802 RID: 2050 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000802")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public LeftShiftSByte()
			{
			}
		}

		// Token: 0x02000165 RID: 357
		[Token(Token = "0x2000165")]
		private sealed class LeftShiftInt16 : LeftShiftInstruction
		{
			// Token: 0x06000803 RID: 2051 RVA: 0x000046E0 File Offset: 0x000028E0
			[Token(Token = "0x6000803")]
			[Address(RVA = "0x6D78F0", Offset = "0x6D6CF0", VA = "0x106D78F0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000804 RID: 2052 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000804")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public LeftShiftInt16()
			{
			}
		}

		// Token: 0x02000166 RID: 358
		[Token(Token = "0x2000166")]
		private sealed class LeftShiftInt32 : LeftShiftInstruction
		{
			// Token: 0x06000805 RID: 2053 RVA: 0x000046F8 File Offset: 0x000028F8
			[Token(Token = "0x6000805")]
			[Address(RVA = "0x6D7AA0", Offset = "0x6D6EA0", VA = "0x106D7AA0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000806 RID: 2054 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000806")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public LeftShiftInt32()
			{
			}
		}

		// Token: 0x02000167 RID: 359
		[Token(Token = "0x2000167")]
		private sealed class LeftShiftInt64 : LeftShiftInstruction
		{
			// Token: 0x06000807 RID: 2055 RVA: 0x00004710 File Offset: 0x00002910
			[Token(Token = "0x6000807")]
			[Address(RVA = "0x6D7BC0", Offset = "0x6D6FC0", VA = "0x106D7BC0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000808 RID: 2056 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000808")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public LeftShiftInt64()
			{
			}
		}

		// Token: 0x02000168 RID: 360
		[Token(Token = "0x2000168")]
		private sealed class LeftShiftByte : LeftShiftInstruction
		{
			// Token: 0x06000809 RID: 2057 RVA: 0x00004728 File Offset: 0x00002928
			[Token(Token = "0x6000809")]
			[Address(RVA = "0x6D74A0", Offset = "0x6D68A0", VA = "0x106D74A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600080A RID: 2058 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600080A")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public LeftShiftByte()
			{
			}
		}

		// Token: 0x02000169 RID: 361
		[Token(Token = "0x2000169")]
		private sealed class LeftShiftUInt16 : LeftShiftInstruction
		{
			// Token: 0x0600080B RID: 2059 RVA: 0x00004740 File Offset: 0x00002940
			[Token(Token = "0x600080B")]
			[Address(RVA = "0x6D7EF0", Offset = "0x6D72F0", VA = "0x106D7EF0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600080C RID: 2060 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600080C")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public LeftShiftUInt16()
			{
			}
		}

		// Token: 0x0200016A RID: 362
		[Token(Token = "0x200016A")]
		private sealed class LeftShiftUInt32 : LeftShiftInstruction
		{
			// Token: 0x0600080D RID: 2061 RVA: 0x00004758 File Offset: 0x00002958
			[Token(Token = "0x600080D")]
			[Address(RVA = "0x6D80A0", Offset = "0x6D74A0", VA = "0x106D80A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600080E RID: 2062 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600080E")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public LeftShiftUInt32()
			{
			}
		}

		// Token: 0x0200016B RID: 363
		[Token(Token = "0x200016B")]
		private sealed class LeftShiftUInt64 : LeftShiftInstruction
		{
			// Token: 0x0600080F RID: 2063 RVA: 0x00004770 File Offset: 0x00002970
			[Token(Token = "0x600080F")]
			[Address(RVA = "0x6D8220", Offset = "0x6D7620", VA = "0x106D8220", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000810 RID: 2064 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000810")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public LeftShiftUInt64()
			{
			}
		}
	}
}
