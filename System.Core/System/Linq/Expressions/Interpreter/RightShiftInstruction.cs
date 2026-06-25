using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000209 RID: 521
	[Token(Token = "0x2000209")]
	internal abstract class RightShiftInstruction : Instruction
	{
		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x00005838 File Offset: 0x00003A38
		[Token(Token = "0x1700021A")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000A2D")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x00005850 File Offset: 0x00003A50
		[Token(Token = "0x1700021B")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000A2E")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000A2F RID: 2607 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700021C")]
		public override string InstructionName
		{
			[Token(Token = "0x6000A2F")]
			[Address(RVA = "0xA1A510", Offset = "0xA19910", VA = "0x10A1A510", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A30")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private RightShiftInstruction()
		{
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A31")]
		[Address(RVA = "0xA1A290", Offset = "0xA19690", VA = "0x10A1A290")]
		public static Instruction Create(Type type)
		{
			return null;
		}

		// Token: 0x040003A9 RID: 937
		[Token(Token = "0x40003A9")]
		private static Instruction s_SByte;

		// Token: 0x040003AA RID: 938
		[Token(Token = "0x40003AA")]
		private static Instruction s_Int16;

		// Token: 0x040003AB RID: 939
		[Token(Token = "0x40003AB")]
		private static Instruction s_Int32;

		// Token: 0x040003AC RID: 940
		[Token(Token = "0x40003AC")]
		private static Instruction s_Int64;

		// Token: 0x040003AD RID: 941
		[Token(Token = "0x40003AD")]
		private static Instruction s_Byte;

		// Token: 0x040003AE RID: 942
		[Token(Token = "0x40003AE")]
		private static Instruction s_UInt16;

		// Token: 0x040003AF RID: 943
		[Token(Token = "0x40003AF")]
		private static Instruction s_UInt32;

		// Token: 0x040003B0 RID: 944
		[Token(Token = "0x40003B0")]
		private static Instruction s_UInt64;

		// Token: 0x0200020A RID: 522
		[Token(Token = "0x200020A")]
		private sealed class RightShiftSByte : RightShiftInstruction
		{
			// Token: 0x06000A32 RID: 2610 RVA: 0x00005868 File Offset: 0x00003A68
			[Token(Token = "0x6000A32")]
			[Address(RVA = "0xA1A7E0", Offset = "0xA19BE0", VA = "0x10A1A7E0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A33 RID: 2611 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A33")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public RightShiftSByte()
			{
			}
		}

		// Token: 0x0200020B RID: 523
		[Token(Token = "0x200020B")]
		private sealed class RightShiftInt16 : RightShiftInstruction
		{
			// Token: 0x06000A34 RID: 2612 RVA: 0x00005880 File Offset: 0x00003A80
			[Token(Token = "0x6000A34")]
			[Address(RVA = "0xA1A540", Offset = "0xA19940", VA = "0x10A1A540", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A35 RID: 2613 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A35")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public RightShiftInt16()
			{
			}
		}

		// Token: 0x0200020C RID: 524
		[Token(Token = "0x200020C")]
		private sealed class RightShiftInt32 : RightShiftInstruction
		{
			// Token: 0x06000A36 RID: 2614 RVA: 0x00005898 File Offset: 0x00003A98
			[Token(Token = "0x6000A36")]
			[Address(RVA = "0xA1A610", Offset = "0xA19A10", VA = "0x10A1A610", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A37 RID: 2615 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A37")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public RightShiftInt32()
			{
			}
		}

		// Token: 0x0200020D RID: 525
		[Token(Token = "0x200020D")]
		private sealed class RightShiftInt64 : RightShiftInstruction
		{
			// Token: 0x06000A38 RID: 2616 RVA: 0x000058B0 File Offset: 0x00003AB0
			[Token(Token = "0x6000A38")]
			[Address(RVA = "0xA1A6E0", Offset = "0xA19AE0", VA = "0x10A1A6E0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A39 RID: 2617 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A39")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public RightShiftInt64()
			{
			}
		}

		// Token: 0x0200020E RID: 526
		[Token(Token = "0x200020E")]
		private sealed class RightShiftByte : RightShiftInstruction
		{
			// Token: 0x06000A3A RID: 2618 RVA: 0x000058C8 File Offset: 0x00003AC8
			[Token(Token = "0x6000A3A")]
			[Address(RVA = "0xA1A1C0", Offset = "0xA195C0", VA = "0x10A1A1C0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A3B RID: 2619 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A3B")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public RightShiftByte()
			{
			}
		}

		// Token: 0x0200020F RID: 527
		[Token(Token = "0x200020F")]
		private sealed class RightShiftUInt16 : RightShiftInstruction
		{
			// Token: 0x06000A3C RID: 2620 RVA: 0x000058E0 File Offset: 0x00003AE0
			[Token(Token = "0x6000A3C")]
			[Address(RVA = "0xA1A8B0", Offset = "0xA19CB0", VA = "0x10A1A8B0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A3D RID: 2621 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A3D")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public RightShiftUInt16()
			{
			}
		}

		// Token: 0x02000210 RID: 528
		[Token(Token = "0x2000210")]
		private sealed class RightShiftUInt32 : RightShiftInstruction
		{
			// Token: 0x06000A3E RID: 2622 RVA: 0x000058F8 File Offset: 0x00003AF8
			[Token(Token = "0x6000A3E")]
			[Address(RVA = "0xA1A980", Offset = "0xA19D80", VA = "0x10A1A980", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A3F RID: 2623 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A3F")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public RightShiftUInt32()
			{
			}
		}

		// Token: 0x02000211 RID: 529
		[Token(Token = "0x2000211")]
		private sealed class RightShiftUInt64 : RightShiftInstruction
		{
			// Token: 0x06000A40 RID: 2624 RVA: 0x00005910 File Offset: 0x00003B10
			[Token(Token = "0x6000A40")]
			[Address(RVA = "0xA1AA60", Offset = "0xA19E60", VA = "0x10A1AA60", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A41 RID: 2625 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A41")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public RightShiftUInt64()
			{
			}
		}
	}
}
