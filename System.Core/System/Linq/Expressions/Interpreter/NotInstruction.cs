using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001F0 RID: 496
	[Token(Token = "0x20001F0")]
	internal abstract class NotInstruction : Instruction
	{
		// Token: 0x060009E1 RID: 2529 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009E1")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private NotInstruction()
		{
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060009E2 RID: 2530 RVA: 0x00005598 File Offset: 0x00003798
		[Token(Token = "0x1700020B")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60009E2")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060009E3 RID: 2531 RVA: 0x000055B0 File Offset: 0x000037B0
		[Token(Token = "0x1700020C")]
		public override int ProducedStack
		{
			[Token(Token = "0x60009E3")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060009E4 RID: 2532 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700020D")]
		public override string InstructionName
		{
			[Token(Token = "0x60009E4")]
			[Address(RVA = "0xA17DD0", Offset = "0xA171D0", VA = "0x10A17DD0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009E5")]
		[Address(RVA = "0xA17B10", Offset = "0xA16F10", VA = "0x10A17B10")]
		public static Instruction Create(Type type)
		{
			return null;
		}

		// Token: 0x04000393 RID: 915
		[Token(Token = "0x4000393")]
		public static Instruction s_Boolean;

		// Token: 0x04000394 RID: 916
		[Token(Token = "0x4000394")]
		public static Instruction s_Int64;

		// Token: 0x04000395 RID: 917
		[Token(Token = "0x4000395")]
		public static Instruction s_Int32;

		// Token: 0x04000396 RID: 918
		[Token(Token = "0x4000396")]
		public static Instruction s_Int16;

		// Token: 0x04000397 RID: 919
		[Token(Token = "0x4000397")]
		public static Instruction s_UInt64;

		// Token: 0x04000398 RID: 920
		[Token(Token = "0x4000398")]
		public static Instruction s_UInt32;

		// Token: 0x04000399 RID: 921
		[Token(Token = "0x4000399")]
		public static Instruction s_UInt16;

		// Token: 0x0400039A RID: 922
		[Token(Token = "0x400039A")]
		public static Instruction s_Byte;

		// Token: 0x0400039B RID: 923
		[Token(Token = "0x400039B")]
		public static Instruction s_SByte;

		// Token: 0x020001F1 RID: 497
		[Token(Token = "0x20001F1")]
		private sealed class NotBoolean : NotInstruction
		{
			// Token: 0x060009E6 RID: 2534 RVA: 0x000055C8 File Offset: 0x000037C8
			[Token(Token = "0x60009E6")]
			[Address(RVA = "0xA15FC0", Offset = "0xA153C0", VA = "0x10A15FC0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009E7 RID: 2535 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009E7")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotBoolean()
			{
			}
		}

		// Token: 0x020001F2 RID: 498
		[Token(Token = "0x20001F2")]
		private sealed class NotInt64 : NotInstruction
		{
			// Token: 0x060009E8 RID: 2536 RVA: 0x000055E0 File Offset: 0x000037E0
			[Token(Token = "0x60009E8")]
			[Address(RVA = "0xA17F20", Offset = "0xA17320", VA = "0x10A17F20", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009E9 RID: 2537 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009E9")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotInt64()
			{
			}
		}

		// Token: 0x020001F3 RID: 499
		[Token(Token = "0x20001F3")]
		private sealed class NotInt32 : NotInstruction
		{
			// Token: 0x060009EA RID: 2538 RVA: 0x000055F8 File Offset: 0x000037F8
			[Token(Token = "0x60009EA")]
			[Address(RVA = "0xA17E90", Offset = "0xA17290", VA = "0x10A17E90", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009EB RID: 2539 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009EB")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotInt32()
			{
			}
		}

		// Token: 0x020001F4 RID: 500
		[Token(Token = "0x20001F4")]
		private sealed class NotInt16 : NotInstruction
		{
			// Token: 0x060009EC RID: 2540 RVA: 0x00005610 File Offset: 0x00003810
			[Token(Token = "0x60009EC")]
			[Address(RVA = "0xA17E00", Offset = "0xA17200", VA = "0x10A17E00", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009ED RID: 2541 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009ED")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotInt16()
			{
			}
		}

		// Token: 0x020001F5 RID: 501
		[Token(Token = "0x20001F5")]
		private sealed class NotUInt64 : NotInstruction
		{
			// Token: 0x060009EE RID: 2542 RVA: 0x00005628 File Offset: 0x00003828
			[Token(Token = "0x60009EE")]
			[Address(RVA = "0xA18190", Offset = "0xA17590", VA = "0x10A18190", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009EF RID: 2543 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009EF")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotUInt64()
			{
			}
		}

		// Token: 0x020001F6 RID: 502
		[Token(Token = "0x20001F6")]
		private sealed class NotUInt32 : NotInstruction
		{
			// Token: 0x060009F0 RID: 2544 RVA: 0x00005640 File Offset: 0x00003840
			[Token(Token = "0x60009F0")]
			[Address(RVA = "0xA180F0", Offset = "0xA174F0", VA = "0x10A180F0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009F1 RID: 2545 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009F1")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotUInt32()
			{
			}
		}

		// Token: 0x020001F7 RID: 503
		[Token(Token = "0x20001F7")]
		private sealed class NotUInt16 : NotInstruction
		{
			// Token: 0x060009F2 RID: 2546 RVA: 0x00005658 File Offset: 0x00003858
			[Token(Token = "0x60009F2")]
			[Address(RVA = "0xA18060", Offset = "0xA17460", VA = "0x10A18060", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009F3 RID: 2547 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009F3")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotUInt16()
			{
			}
		}

		// Token: 0x020001F8 RID: 504
		[Token(Token = "0x20001F8")]
		private sealed class NotByte : NotInstruction
		{
			// Token: 0x060009F4 RID: 2548 RVA: 0x00005670 File Offset: 0x00003870
			[Token(Token = "0x60009F4")]
			[Address(RVA = "0xA16050", Offset = "0xA15450", VA = "0x10A16050", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009F5 RID: 2549 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009F5")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotByte()
			{
			}
		}

		// Token: 0x020001F9 RID: 505
		[Token(Token = "0x20001F9")]
		private sealed class NotSByte : NotInstruction
		{
			// Token: 0x060009F6 RID: 2550 RVA: 0x00005688 File Offset: 0x00003888
			[Token(Token = "0x60009F6")]
			[Address(RVA = "0xA17FD0", Offset = "0xA173D0", VA = "0x10A17FD0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009F7 RID: 2551 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009F7")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotSByte()
			{
			}
		}
	}
}
