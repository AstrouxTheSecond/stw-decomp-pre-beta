using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000220 RID: 544
	[Token(Token = "0x2000220")]
	internal abstract class SubOvfInstruction : Instruction
	{
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x00005AD8 File Offset: 0x00003CD8
		[Token(Token = "0x17000228")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000A6D")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x00005AF0 File Offset: 0x00003CF0
		[Token(Token = "0x17000229")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000A6E")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700022A")]
		public override string InstructionName
		{
			[Token(Token = "0x6000A6F")]
			[Address(RVA = "0xA1C1C0", Offset = "0xA1B5C0", VA = "0x10A1C1C0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A70")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private SubOvfInstruction()
		{
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A71")]
		[Address(RVA = "0xA1BFD0", Offset = "0xA1B3D0", VA = "0x10A1BFD0")]
		public static Instruction Create(Type type)
		{
			return null;
		}

		// Token: 0x040003BE RID: 958
		[Token(Token = "0x40003BE")]
		private static Instruction s_Int16;

		// Token: 0x040003BF RID: 959
		[Token(Token = "0x40003BF")]
		private static Instruction s_Int32;

		// Token: 0x040003C0 RID: 960
		[Token(Token = "0x40003C0")]
		private static Instruction s_Int64;

		// Token: 0x040003C1 RID: 961
		[Token(Token = "0x40003C1")]
		private static Instruction s_UInt16;

		// Token: 0x040003C2 RID: 962
		[Token(Token = "0x40003C2")]
		private static Instruction s_UInt32;

		// Token: 0x040003C3 RID: 963
		[Token(Token = "0x40003C3")]
		private static Instruction s_UInt64;

		// Token: 0x02000221 RID: 545
		[Token(Token = "0x2000221")]
		private sealed class SubOvfInt16 : SubOvfInstruction
		{
			// Token: 0x06000A72 RID: 2674 RVA: 0x00005B08 File Offset: 0x00003D08
			[Token(Token = "0x6000A72")]
			[Address(RVA = "0xA1C1F0", Offset = "0xA1B5F0", VA = "0x10A1C1F0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A73 RID: 2675 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A73")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public SubOvfInt16()
			{
			}
		}

		// Token: 0x02000222 RID: 546
		[Token(Token = "0x2000222")]
		private sealed class SubOvfInt32 : SubOvfInstruction
		{
			// Token: 0x06000A74 RID: 2676 RVA: 0x00005B20 File Offset: 0x00003D20
			[Token(Token = "0x6000A74")]
			[Address(RVA = "0xA1C490", Offset = "0xA1B890", VA = "0x10A1C490", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A75 RID: 2677 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A75")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public SubOvfInt32()
			{
			}
		}

		// Token: 0x02000223 RID: 547
		[Token(Token = "0x2000223")]
		private sealed class SubOvfInt64 : SubOvfInstruction
		{
			// Token: 0x06000A76 RID: 2678 RVA: 0x00005B38 File Offset: 0x00003D38
			[Token(Token = "0x6000A76")]
			[Address(RVA = "0xA1C6D0", Offset = "0xA1BAD0", VA = "0x10A1C6D0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A77 RID: 2679 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A77")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public SubOvfInt64()
			{
			}
		}

		// Token: 0x02000224 RID: 548
		[Token(Token = "0x2000224")]
		private sealed class SubOvfUInt16 : SubOvfInstruction
		{
			// Token: 0x06000A78 RID: 2680 RVA: 0x00005B50 File Offset: 0x00003D50
			[Token(Token = "0x6000A78")]
			[Address(RVA = "0xA1C8A0", Offset = "0xA1BCA0", VA = "0x10A1C8A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A79 RID: 2681 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A79")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public SubOvfUInt16()
			{
			}
		}

		// Token: 0x02000225 RID: 549
		[Token(Token = "0x2000225")]
		private sealed class SubOvfUInt32 : SubOvfInstruction
		{
			// Token: 0x06000A7A RID: 2682 RVA: 0x00005B68 File Offset: 0x00003D68
			[Token(Token = "0x6000A7A")]
			[Address(RVA = "0xA1CB40", Offset = "0xA1BF40", VA = "0x10A1CB40", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A7B RID: 2683 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A7B")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public SubOvfUInt32()
			{
			}
		}

		// Token: 0x02000226 RID: 550
		[Token(Token = "0x2000226")]
		private sealed class SubOvfUInt64 : SubOvfInstruction
		{
			// Token: 0x06000A7C RID: 2684 RVA: 0x00005B80 File Offset: 0x00003D80
			[Token(Token = "0x6000A7C")]
			[Address(RVA = "0xA1CD10", Offset = "0xA1C110", VA = "0x10A1CD10", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A7D RID: 2685 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A7D")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public SubOvfUInt64()
			{
			}
		}
	}
}
