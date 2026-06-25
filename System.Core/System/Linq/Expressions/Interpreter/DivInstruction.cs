using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000104 RID: 260
	[Token(Token = "0x2000104")]
	internal abstract class DivInstruction : Instruction
	{
		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x00003B88 File Offset: 0x00001D88
		[Token(Token = "0x17000190")]
		public override int ConsumedStack
		{
			[Token(Token = "0x600067F")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x00003BA0 File Offset: 0x00001DA0
		[Token(Token = "0x17000191")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000680")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000192")]
		public override string InstructionName
		{
			[Token(Token = "0x6000681")]
			[Address(RVA = "0x9B76C0", Offset = "0x9B6AC0", VA = "0x109B76C0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000682")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private DivInstruction()
		{
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000683")]
		[Address(RVA = "0x9B7440", Offset = "0x9B6840", VA = "0x109B7440")]
		public static Instruction Create(Type type)
		{
			return null;
		}

		// Token: 0x04000228 RID: 552
		[Token(Token = "0x4000228")]
		private static Instruction s_Int16;

		// Token: 0x04000229 RID: 553
		[Token(Token = "0x4000229")]
		private static Instruction s_Int32;

		// Token: 0x0400022A RID: 554
		[Token(Token = "0x400022A")]
		private static Instruction s_Int64;

		// Token: 0x0400022B RID: 555
		[Token(Token = "0x400022B")]
		private static Instruction s_UInt16;

		// Token: 0x0400022C RID: 556
		[Token(Token = "0x400022C")]
		private static Instruction s_UInt32;

		// Token: 0x0400022D RID: 557
		[Token(Token = "0x400022D")]
		private static Instruction s_UInt64;

		// Token: 0x0400022E RID: 558
		[Token(Token = "0x400022E")]
		private static Instruction s_Single;

		// Token: 0x0400022F RID: 559
		[Token(Token = "0x400022F")]
		private static Instruction s_Double;

		// Token: 0x02000105 RID: 261
		[Token(Token = "0x2000105")]
		private sealed class DivInt16 : DivInstruction
		{
			// Token: 0x06000684 RID: 1668 RVA: 0x00003BB8 File Offset: 0x00001DB8
			[Token(Token = "0x6000684")]
			[Address(RVA = "0x9B76F0", Offset = "0x9B6AF0", VA = "0x109B76F0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000685 RID: 1669 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000685")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public DivInt16()
			{
			}
		}

		// Token: 0x02000106 RID: 262
		[Token(Token = "0x2000106")]
		private sealed class DivInt32 : DivInstruction
		{
			// Token: 0x06000686 RID: 1670 RVA: 0x00003BD0 File Offset: 0x00001DD0
			[Token(Token = "0x6000686")]
			[Address(RVA = "0x9B7850", Offset = "0x9B6C50", VA = "0x109B7850", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000687 RID: 1671 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000687")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public DivInt32()
			{
			}
		}

		// Token: 0x02000107 RID: 263
		[Token(Token = "0x2000107")]
		private sealed class DivInt64 : DivInstruction
		{
			// Token: 0x06000688 RID: 1672 RVA: 0x00003BE8 File Offset: 0x00001DE8
			[Token(Token = "0x6000688")]
			[Address(RVA = "0x9B79A0", Offset = "0x9B6DA0", VA = "0x109B79A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000689 RID: 1673 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000689")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public DivInt64()
			{
			}
		}

		// Token: 0x02000108 RID: 264
		[Token(Token = "0x2000108")]
		private sealed class DivUInt16 : DivInstruction
		{
			// Token: 0x0600068A RID: 1674 RVA: 0x00003C00 File Offset: 0x00001E00
			[Token(Token = "0x600068A")]
			[Address(RVA = "0x9B7C70", Offset = "0x9B7070", VA = "0x109B7C70", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600068B RID: 1675 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600068B")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public DivUInt16()
			{
			}
		}

		// Token: 0x02000109 RID: 265
		[Token(Token = "0x2000109")]
		private sealed class DivUInt32 : DivInstruction
		{
			// Token: 0x0600068C RID: 1676 RVA: 0x00003C18 File Offset: 0x00001E18
			[Token(Token = "0x600068C")]
			[Address(RVA = "0x9B7DD0", Offset = "0x9B71D0", VA = "0x109B7DD0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600068D RID: 1677 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600068D")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public DivUInt32()
			{
			}
		}

		// Token: 0x0200010A RID: 266
		[Token(Token = "0x200010A")]
		private sealed class DivUInt64 : DivInstruction
		{
			// Token: 0x0600068E RID: 1678 RVA: 0x00003C30 File Offset: 0x00001E30
			[Token(Token = "0x600068E")]
			[Address(RVA = "0x9B7F30", Offset = "0x9B7330", VA = "0x109B7F30", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600068F RID: 1679 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600068F")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public DivUInt64()
			{
			}
		}

		// Token: 0x0200010B RID: 267
		[Token(Token = "0x200010B")]
		private sealed class DivSingle : DivInstruction
		{
			// Token: 0x06000690 RID: 1680 RVA: 0x00003C48 File Offset: 0x00001E48
			[Token(Token = "0x6000690")]
			[Address(RVA = "0x9B7B10", Offset = "0x9B6F10", VA = "0x109B7B10", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000691 RID: 1681 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000691")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public DivSingle()
			{
			}
		}

		// Token: 0x0200010C RID: 268
		[Token(Token = "0x200010C")]
		private sealed class DivDouble : DivInstruction
		{
			// Token: 0x06000692 RID: 1682 RVA: 0x00003C60 File Offset: 0x00001E60
			[Token(Token = "0x6000692")]
			[Address(RVA = "0x9B72E0", Offset = "0x9B66E0", VA = "0x109B72E0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000693 RID: 1683 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000693")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public DivDouble()
			{
			}
		}
	}
}
