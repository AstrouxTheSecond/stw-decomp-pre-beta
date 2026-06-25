using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000217 RID: 535
	[Token(Token = "0x2000217")]
	internal abstract class SubInstruction : Instruction
	{
		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000A58 RID: 2648 RVA: 0x000059E8 File Offset: 0x00003BE8
		[Token(Token = "0x17000225")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000A58")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x00005A00 File Offset: 0x00003C00
		[Token(Token = "0x17000226")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000A59")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000A5A RID: 2650 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000227")]
		public override string InstructionName
		{
			[Token(Token = "0x6000A5A")]
			[Address(RVA = "0xA1BB90", Offset = "0xA1AF90", VA = "0x10A1BB90", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A5B")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private SubInstruction()
		{
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A5C")]
		[Address(RVA = "0xA1B910", Offset = "0xA1AD10", VA = "0x10A1B910")]
		public static Instruction Create(Type type)
		{
			return null;
		}

		// Token: 0x040003B6 RID: 950
		[Token(Token = "0x40003B6")]
		private static Instruction s_Int16;

		// Token: 0x040003B7 RID: 951
		[Token(Token = "0x40003B7")]
		private static Instruction s_Int32;

		// Token: 0x040003B8 RID: 952
		[Token(Token = "0x40003B8")]
		private static Instruction s_Int64;

		// Token: 0x040003B9 RID: 953
		[Token(Token = "0x40003B9")]
		private static Instruction s_UInt16;

		// Token: 0x040003BA RID: 954
		[Token(Token = "0x40003BA")]
		private static Instruction s_UInt32;

		// Token: 0x040003BB RID: 955
		[Token(Token = "0x40003BB")]
		private static Instruction s_UInt64;

		// Token: 0x040003BC RID: 956
		[Token(Token = "0x40003BC")]
		private static Instruction s_Single;

		// Token: 0x040003BD RID: 957
		[Token(Token = "0x40003BD")]
		private static Instruction s_Double;

		// Token: 0x02000218 RID: 536
		[Token(Token = "0x2000218")]
		private sealed class SubInt16 : SubInstruction
		{
			// Token: 0x06000A5D RID: 2653 RVA: 0x00005A18 File Offset: 0x00003C18
			[Token(Token = "0x6000A5D")]
			[Address(RVA = "0xA1BBC0", Offset = "0xA1AFC0", VA = "0x10A1BBC0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A5E RID: 2654 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A5E")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public SubInt16()
			{
			}
		}

		// Token: 0x02000219 RID: 537
		[Token(Token = "0x2000219")]
		private sealed class SubInt32 : SubInstruction
		{
			// Token: 0x06000A5F RID: 2655 RVA: 0x00005A30 File Offset: 0x00003C30
			[Token(Token = "0x6000A5F")]
			[Address(RVA = "0xA1BD20", Offset = "0xA1B120", VA = "0x10A1BD20", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A60 RID: 2656 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A60")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public SubInt32()
			{
			}
		}

		// Token: 0x0200021A RID: 538
		[Token(Token = "0x200021A")]
		private sealed class SubInt64 : SubInstruction
		{
			// Token: 0x06000A61 RID: 2657 RVA: 0x00005A48 File Offset: 0x00003C48
			[Token(Token = "0x6000A61")]
			[Address(RVA = "0xA1BE70", Offset = "0xA1B270", VA = "0x10A1BE70", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A62 RID: 2658 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A62")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public SubInt64()
			{
			}
		}

		// Token: 0x0200021B RID: 539
		[Token(Token = "0x200021B")]
		private sealed class SubUInt16 : SubInstruction
		{
			// Token: 0x06000A63 RID: 2659 RVA: 0x00005A60 File Offset: 0x00003C60
			[Token(Token = "0x6000A63")]
			[Address(RVA = "0xA1D050", Offset = "0xA1C450", VA = "0x10A1D050", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A64 RID: 2660 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A64")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public SubUInt16()
			{
			}
		}

		// Token: 0x0200021C RID: 540
		[Token(Token = "0x200021C")]
		private sealed class SubUInt32 : SubInstruction
		{
			// Token: 0x06000A65 RID: 2661 RVA: 0x00005A78 File Offset: 0x00003C78
			[Token(Token = "0x6000A65")]
			[Address(RVA = "0xA1D1B0", Offset = "0xA1C5B0", VA = "0x10A1D1B0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A66 RID: 2662 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A66")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public SubUInt32()
			{
			}
		}

		// Token: 0x0200021D RID: 541
		[Token(Token = "0x200021D")]
		private sealed class SubUInt64 : SubInstruction
		{
			// Token: 0x06000A67 RID: 2663 RVA: 0x00005A90 File Offset: 0x00003C90
			[Token(Token = "0x6000A67")]
			[Address(RVA = "0xA1D310", Offset = "0xA1C710", VA = "0x10A1D310", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A68 RID: 2664 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A68")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public SubUInt64()
			{
			}
		}

		// Token: 0x0200021E RID: 542
		[Token(Token = "0x200021E")]
		private sealed class SubSingle : SubInstruction
		{
			// Token: 0x06000A69 RID: 2665 RVA: 0x00005AA8 File Offset: 0x00003CA8
			[Token(Token = "0x6000A69")]
			[Address(RVA = "0xA1CEF0", Offset = "0xA1C2F0", VA = "0x10A1CEF0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A6A RID: 2666 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A6A")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public SubSingle()
			{
			}
		}

		// Token: 0x0200021F RID: 543
		[Token(Token = "0x200021F")]
		private sealed class SubDouble : SubInstruction
		{
			// Token: 0x06000A6B RID: 2667 RVA: 0x00005AC0 File Offset: 0x00003CC0
			[Token(Token = "0x6000A6B")]
			[Address(RVA = "0xA1B7B0", Offset = "0xA1ABB0", VA = "0x10A1B7B0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A6C RID: 2668 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A6C")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public SubDouble()
			{
			}
		}
	}
}
