using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001FF RID: 511
	[Token(Token = "0x20001FF")]
	internal abstract class OrInstruction : Instruction
	{
		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000A16 RID: 2582 RVA: 0x00005730 File Offset: 0x00003930
		[Token(Token = "0x17000217")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000A16")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x00005748 File Offset: 0x00003948
		[Token(Token = "0x17000218")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000A17")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000A18 RID: 2584 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000219")]
		public override string InstructionName
		{
			[Token(Token = "0x6000A18")]
			[Address(RVA = "0xA18F90", Offset = "0xA18390", VA = "0x10A18F90", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A19")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private OrInstruction()
		{
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A1A")]
		[Address(RVA = "0xA18CD0", Offset = "0xA180D0", VA = "0x10A18CD0")]
		public static Instruction Create(Type type)
		{
			return null;
		}

		// Token: 0x040003A0 RID: 928
		[Token(Token = "0x40003A0")]
		private static Instruction s_SByte;

		// Token: 0x040003A1 RID: 929
		[Token(Token = "0x40003A1")]
		private static Instruction s_Int16;

		// Token: 0x040003A2 RID: 930
		[Token(Token = "0x40003A2")]
		private static Instruction s_Int32;

		// Token: 0x040003A3 RID: 931
		[Token(Token = "0x40003A3")]
		private static Instruction s_Int64;

		// Token: 0x040003A4 RID: 932
		[Token(Token = "0x40003A4")]
		private static Instruction s_Byte;

		// Token: 0x040003A5 RID: 933
		[Token(Token = "0x40003A5")]
		private static Instruction s_UInt16;

		// Token: 0x040003A6 RID: 934
		[Token(Token = "0x40003A6")]
		private static Instruction s_UInt32;

		// Token: 0x040003A7 RID: 935
		[Token(Token = "0x40003A7")]
		private static Instruction s_UInt64;

		// Token: 0x040003A8 RID: 936
		[Token(Token = "0x40003A8")]
		private static Instruction s_Boolean;

		// Token: 0x02000200 RID: 512
		[Token(Token = "0x2000200")]
		private sealed class OrSByte : OrInstruction
		{
			// Token: 0x06000A1B RID: 2587 RVA: 0x00005760 File Offset: 0x00003960
			[Token(Token = "0x6000A1B")]
			[Address(RVA = "0xA19250", Offset = "0xA18650", VA = "0x10A19250", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A1C RID: 2588 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A1C")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public OrSByte()
			{
			}
		}

		// Token: 0x02000201 RID: 513
		[Token(Token = "0x2000201")]
		private sealed class OrInt16 : OrInstruction
		{
			// Token: 0x06000A1D RID: 2589 RVA: 0x00005778 File Offset: 0x00003978
			[Token(Token = "0x6000A1D")]
			[Address(RVA = "0xA18FC0", Offset = "0xA183C0", VA = "0x10A18FC0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A1E RID: 2590 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A1E")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public OrInt16()
			{
			}
		}

		// Token: 0x02000202 RID: 514
		[Token(Token = "0x2000202")]
		private sealed class OrInt32 : OrInstruction
		{
			// Token: 0x06000A1F RID: 2591 RVA: 0x00005790 File Offset: 0x00003990
			[Token(Token = "0x6000A1F")]
			[Address(RVA = "0xA19090", Offset = "0xA18490", VA = "0x10A19090", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A20 RID: 2592 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A20")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public OrInt32()
			{
			}
		}

		// Token: 0x02000203 RID: 515
		[Token(Token = "0x2000203")]
		private sealed class OrInt64 : OrInstruction
		{
			// Token: 0x06000A21 RID: 2593 RVA: 0x000057A8 File Offset: 0x000039A8
			[Token(Token = "0x6000A21")]
			[Address(RVA = "0xA19160", Offset = "0xA18560", VA = "0x10A19160", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A22 RID: 2594 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A22")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public OrInt64()
			{
			}
		}

		// Token: 0x02000204 RID: 516
		[Token(Token = "0x2000204")]
		private sealed class OrByte : OrInstruction
		{
			// Token: 0x06000A23 RID: 2595 RVA: 0x000057C0 File Offset: 0x000039C0
			[Token(Token = "0x6000A23")]
			[Address(RVA = "0xA18C00", Offset = "0xA18000", VA = "0x10A18C00", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A24 RID: 2596 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A24")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public OrByte()
			{
			}
		}

		// Token: 0x02000205 RID: 517
		[Token(Token = "0x2000205")]
		private sealed class OrUInt16 : OrInstruction
		{
			// Token: 0x06000A25 RID: 2597 RVA: 0x000057D8 File Offset: 0x000039D8
			[Token(Token = "0x6000A25")]
			[Address(RVA = "0xA19320", Offset = "0xA18720", VA = "0x10A19320", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A26 RID: 2598 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A26")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public OrUInt16()
			{
			}
		}

		// Token: 0x02000206 RID: 518
		[Token(Token = "0x2000206")]
		private sealed class OrUInt32 : OrInstruction
		{
			// Token: 0x06000A27 RID: 2599 RVA: 0x000057F0 File Offset: 0x000039F0
			[Token(Token = "0x6000A27")]
			[Address(RVA = "0xA193F0", Offset = "0xA187F0", VA = "0x10A193F0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A28 RID: 2600 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A28")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public OrUInt32()
			{
			}
		}

		// Token: 0x02000207 RID: 519
		[Token(Token = "0x2000207")]
		private sealed class OrUInt64 : OrInstruction
		{
			// Token: 0x06000A29 RID: 2601 RVA: 0x00005808 File Offset: 0x00003A08
			[Token(Token = "0x6000A29")]
			[Address(RVA = "0xA194D0", Offset = "0xA188D0", VA = "0x10A194D0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A2A RID: 2602 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A2A")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public OrUInt64()
			{
			}
		}

		// Token: 0x02000208 RID: 520
		[Token(Token = "0x2000208")]
		private sealed class OrBoolean : OrInstruction
		{
			// Token: 0x06000A2B RID: 2603 RVA: 0x00005820 File Offset: 0x00003A20
			[Token(Token = "0x6000A2B")]
			[Address(RVA = "0xA18AD0", Offset = "0xA17ED0", VA = "0x10A18AD0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A2C RID: 2604 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A2C")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public OrBoolean()
			{
			}
		}
	}
}
