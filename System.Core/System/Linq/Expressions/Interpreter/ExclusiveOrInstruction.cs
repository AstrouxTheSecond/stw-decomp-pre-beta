using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000127 RID: 295
	[Token(Token = "0x2000127")]
	internal abstract class ExclusiveOrInstruction : Instruction
	{
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x00003F00 File Offset: 0x00002100
		[Token(Token = "0x17000196")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60006CB")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x00003F18 File Offset: 0x00002118
		[Token(Token = "0x17000197")]
		public override int ProducedStack
		{
			[Token(Token = "0x60006CC")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000198")]
		public override string InstructionName
		{
			[Token(Token = "0x60006CD")]
			[Address(RVA = "0x9BAF40", Offset = "0x9BA340", VA = "0x109BAF40", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006CE")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private ExclusiveOrInstruction()
		{
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006CF")]
		[Address(RVA = "0x9BAC80", Offset = "0x9BA080", VA = "0x109BAC80")]
		public static Instruction Create(Type type)
		{
			return null;
		}

		// Token: 0x04000249 RID: 585
		[Token(Token = "0x4000249")]
		private static Instruction s_SByte;

		// Token: 0x0400024A RID: 586
		[Token(Token = "0x400024A")]
		private static Instruction s_Int16;

		// Token: 0x0400024B RID: 587
		[Token(Token = "0x400024B")]
		private static Instruction s_Int32;

		// Token: 0x0400024C RID: 588
		[Token(Token = "0x400024C")]
		private static Instruction s_Int64;

		// Token: 0x0400024D RID: 589
		[Token(Token = "0x400024D")]
		private static Instruction s_Byte;

		// Token: 0x0400024E RID: 590
		[Token(Token = "0x400024E")]
		private static Instruction s_UInt16;

		// Token: 0x0400024F RID: 591
		[Token(Token = "0x400024F")]
		private static Instruction s_UInt32;

		// Token: 0x04000250 RID: 592
		[Token(Token = "0x4000250")]
		private static Instruction s_UInt64;

		// Token: 0x04000251 RID: 593
		[Token(Token = "0x4000251")]
		private static Instruction s_Boolean;

		// Token: 0x02000128 RID: 296
		[Token(Token = "0x2000128")]
		private sealed class ExclusiveOrSByte : ExclusiveOrInstruction
		{
			// Token: 0x060006D0 RID: 1744 RVA: 0x00003F30 File Offset: 0x00002130
			[Token(Token = "0x60006D0")]
			[Address(RVA = "0x9BB200", Offset = "0x9BA600", VA = "0x109BB200", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006D1 RID: 1745 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006D1")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public ExclusiveOrSByte()
			{
			}
		}

		// Token: 0x02000129 RID: 297
		[Token(Token = "0x2000129")]
		private sealed class ExclusiveOrInt16 : ExclusiveOrInstruction
		{
			// Token: 0x060006D2 RID: 1746 RVA: 0x00003F48 File Offset: 0x00002148
			[Token(Token = "0x60006D2")]
			[Address(RVA = "0x9BAF70", Offset = "0x9BA370", VA = "0x109BAF70", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006D3 RID: 1747 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006D3")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public ExclusiveOrInt16()
			{
			}
		}

		// Token: 0x0200012A RID: 298
		[Token(Token = "0x200012A")]
		private sealed class ExclusiveOrInt32 : ExclusiveOrInstruction
		{
			// Token: 0x060006D4 RID: 1748 RVA: 0x00003F60 File Offset: 0x00002160
			[Token(Token = "0x60006D4")]
			[Address(RVA = "0x9BB040", Offset = "0x9BA440", VA = "0x109BB040", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006D5 RID: 1749 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006D5")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public ExclusiveOrInt32()
			{
			}
		}

		// Token: 0x0200012B RID: 299
		[Token(Token = "0x200012B")]
		private sealed class ExclusiveOrInt64 : ExclusiveOrInstruction
		{
			// Token: 0x060006D6 RID: 1750 RVA: 0x00003F78 File Offset: 0x00002178
			[Token(Token = "0x60006D6")]
			[Address(RVA = "0x9BB110", Offset = "0x9BA510", VA = "0x109BB110", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006D7 RID: 1751 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006D7")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public ExclusiveOrInt64()
			{
			}
		}

		// Token: 0x0200012C RID: 300
		[Token(Token = "0x200012C")]
		private sealed class ExclusiveOrByte : ExclusiveOrInstruction
		{
			// Token: 0x060006D8 RID: 1752 RVA: 0x00003F90 File Offset: 0x00002190
			[Token(Token = "0x60006D8")]
			[Address(RVA = "0x9BABB0", Offset = "0x9B9FB0", VA = "0x109BABB0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006D9 RID: 1753 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006D9")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public ExclusiveOrByte()
			{
			}
		}

		// Token: 0x0200012D RID: 301
		[Token(Token = "0x200012D")]
		private sealed class ExclusiveOrUInt16 : ExclusiveOrInstruction
		{
			// Token: 0x060006DA RID: 1754 RVA: 0x00003FA8 File Offset: 0x000021A8
			[Token(Token = "0x60006DA")]
			[Address(RVA = "0x9BB2D0", Offset = "0x9BA6D0", VA = "0x109BB2D0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006DB RID: 1755 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006DB")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public ExclusiveOrUInt16()
			{
			}
		}

		// Token: 0x0200012E RID: 302
		[Token(Token = "0x200012E")]
		private sealed class ExclusiveOrUInt32 : ExclusiveOrInstruction
		{
			// Token: 0x060006DC RID: 1756 RVA: 0x00003FC0 File Offset: 0x000021C0
			[Token(Token = "0x60006DC")]
			[Address(RVA = "0x9BB3A0", Offset = "0x9BA7A0", VA = "0x109BB3A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006DD RID: 1757 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006DD")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public ExclusiveOrUInt32()
			{
			}
		}

		// Token: 0x0200012F RID: 303
		[Token(Token = "0x200012F")]
		private sealed class ExclusiveOrUInt64 : ExclusiveOrInstruction
		{
			// Token: 0x060006DE RID: 1758 RVA: 0x00003FD8 File Offset: 0x000021D8
			[Token(Token = "0x60006DE")]
			[Address(RVA = "0x9BB480", Offset = "0x9BA880", VA = "0x109BB480", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006DF RID: 1759 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006DF")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public ExclusiveOrUInt64()
			{
			}
		}

		// Token: 0x02000130 RID: 304
		[Token(Token = "0x2000130")]
		private sealed class ExclusiveOrBoolean : ExclusiveOrInstruction
		{
			// Token: 0x060006E0 RID: 1760 RVA: 0x00003FF0 File Offset: 0x000021F0
			[Token(Token = "0x60006E0")]
			[Address(RVA = "0x9BAAE0", Offset = "0x9B9EE0", VA = "0x109BAAE0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060006E1 RID: 1761 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006E1")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public ExclusiveOrBoolean()
			{
			}
		}
	}
}
