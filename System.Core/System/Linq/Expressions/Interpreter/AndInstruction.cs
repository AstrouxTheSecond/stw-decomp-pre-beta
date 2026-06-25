using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000D0 RID: 208
	[Token(Token = "0x20000D0")]
	internal abstract class AndInstruction : Instruction
	{
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x00003270 File Offset: 0x00001470
		[Token(Token = "0x1700013D")]
		public override int ConsumedStack
		{
			[Token(Token = "0x600059C")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x00003288 File Offset: 0x00001488
		[Token(Token = "0x1700013E")]
		public override int ProducedStack
		{
			[Token(Token = "0x600059D")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700013F")]
		public override string InstructionName
		{
			[Token(Token = "0x600059E")]
			[Address(RVA = "0x9B2FF0", Offset = "0x9B23F0", VA = "0x109B2FF0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600059F")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private AndInstruction()
		{
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A0")]
		[Address(RVA = "0x9B2D30", Offset = "0x9B2130", VA = "0x109B2D30")]
		public static Instruction Create(Type type)
		{
			return null;
		}

		// Token: 0x040001DF RID: 479
		[Token(Token = "0x40001DF")]
		private static Instruction s_SByte;

		// Token: 0x040001E0 RID: 480
		[Token(Token = "0x40001E0")]
		private static Instruction s_Int16;

		// Token: 0x040001E1 RID: 481
		[Token(Token = "0x40001E1")]
		private static Instruction s_Int32;

		// Token: 0x040001E2 RID: 482
		[Token(Token = "0x40001E2")]
		private static Instruction s_Int64;

		// Token: 0x040001E3 RID: 483
		[Token(Token = "0x40001E3")]
		private static Instruction s_Byte;

		// Token: 0x040001E4 RID: 484
		[Token(Token = "0x40001E4")]
		private static Instruction s_UInt16;

		// Token: 0x040001E5 RID: 485
		[Token(Token = "0x40001E5")]
		private static Instruction s_UInt32;

		// Token: 0x040001E6 RID: 486
		[Token(Token = "0x40001E6")]
		private static Instruction s_UInt64;

		// Token: 0x040001E7 RID: 487
		[Token(Token = "0x40001E7")]
		private static Instruction s_Boolean;

		// Token: 0x020000D1 RID: 209
		[Token(Token = "0x20000D1")]
		private sealed class AndSByte : AndInstruction
		{
			// Token: 0x060005A1 RID: 1441 RVA: 0x000032A0 File Offset: 0x000014A0
			[Token(Token = "0x60005A1")]
			[Address(RVA = "0x9B32B0", Offset = "0x9B26B0", VA = "0x109B32B0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060005A2 RID: 1442 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60005A2")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AndSByte()
			{
			}
		}

		// Token: 0x020000D2 RID: 210
		[Token(Token = "0x20000D2")]
		private sealed class AndInt16 : AndInstruction
		{
			// Token: 0x060005A3 RID: 1443 RVA: 0x000032B8 File Offset: 0x000014B8
			[Token(Token = "0x60005A3")]
			[Address(RVA = "0x9B3020", Offset = "0x9B2420", VA = "0x109B3020", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060005A4 RID: 1444 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60005A4")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AndInt16()
			{
			}
		}

		// Token: 0x020000D3 RID: 211
		[Token(Token = "0x20000D3")]
		private sealed class AndInt32 : AndInstruction
		{
			// Token: 0x060005A5 RID: 1445 RVA: 0x000032D0 File Offset: 0x000014D0
			[Token(Token = "0x60005A5")]
			[Address(RVA = "0x9B30F0", Offset = "0x9B24F0", VA = "0x109B30F0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060005A6 RID: 1446 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60005A6")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AndInt32()
			{
			}
		}

		// Token: 0x020000D4 RID: 212
		[Token(Token = "0x20000D4")]
		private sealed class AndInt64 : AndInstruction
		{
			// Token: 0x060005A7 RID: 1447 RVA: 0x000032E8 File Offset: 0x000014E8
			[Token(Token = "0x60005A7")]
			[Address(RVA = "0x9B31C0", Offset = "0x9B25C0", VA = "0x109B31C0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060005A8 RID: 1448 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60005A8")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AndInt64()
			{
			}
		}

		// Token: 0x020000D5 RID: 213
		[Token(Token = "0x20000D5")]
		private sealed class AndByte : AndInstruction
		{
			// Token: 0x060005A9 RID: 1449 RVA: 0x00003300 File Offset: 0x00001500
			[Token(Token = "0x60005A9")]
			[Address(RVA = "0x9B2C60", Offset = "0x9B2060", VA = "0x109B2C60", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060005AA RID: 1450 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60005AA")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AndByte()
			{
			}
		}

		// Token: 0x020000D6 RID: 214
		[Token(Token = "0x20000D6")]
		private sealed class AndUInt16 : AndInstruction
		{
			// Token: 0x060005AB RID: 1451 RVA: 0x00003318 File Offset: 0x00001518
			[Token(Token = "0x60005AB")]
			[Address(RVA = "0x9B3380", Offset = "0x9B2780", VA = "0x109B3380", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060005AC RID: 1452 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60005AC")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AndUInt16()
			{
			}
		}

		// Token: 0x020000D7 RID: 215
		[Token(Token = "0x20000D7")]
		private sealed class AndUInt32 : AndInstruction
		{
			// Token: 0x060005AD RID: 1453 RVA: 0x00003330 File Offset: 0x00001530
			[Token(Token = "0x60005AD")]
			[Address(RVA = "0x9B3450", Offset = "0x9B2850", VA = "0x109B3450", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060005AE RID: 1454 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60005AE")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AndUInt32()
			{
			}
		}

		// Token: 0x020000D8 RID: 216
		[Token(Token = "0x20000D8")]
		private sealed class AndUInt64 : AndInstruction
		{
			// Token: 0x060005AF RID: 1455 RVA: 0x00003348 File Offset: 0x00001548
			[Token(Token = "0x60005AF")]
			[Address(RVA = "0x9B3530", Offset = "0x9B2930", VA = "0x109B3530", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060005B0 RID: 1456 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60005B0")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AndUInt64()
			{
			}
		}

		// Token: 0x020000D9 RID: 217
		[Token(Token = "0x20000D9")]
		private sealed class AndBoolean : AndInstruction
		{
			// Token: 0x060005B1 RID: 1457 RVA: 0x00003360 File Offset: 0x00001560
			[Token(Token = "0x60005B1")]
			[Address(RVA = "0x9B2B30", Offset = "0x9B1F30", VA = "0x109B2B30", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060005B2 RID: 1458 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60005B2")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AndBoolean()
			{
			}
		}
	}
}
