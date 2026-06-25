using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000C0 RID: 192
	[Token(Token = "0x20000C0")]
	internal abstract class AddInstruction : Instruction
	{
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x000030C0 File Offset: 0x000012C0
		[Token(Token = "0x17000137")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000576")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x000030D8 File Offset: 0x000012D8
		[Token(Token = "0x17000138")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000577")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000139")]
		public override string InstructionName
		{
			[Token(Token = "0x6000578")]
			[Address(RVA = "0x9B1260", Offset = "0x9B0660", VA = "0x109B1260", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000579")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private AddInstruction()
		{
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600057A")]
		[Address(RVA = "0x9B0FE0", Offset = "0x9B03E0", VA = "0x109B0FE0")]
		public static Instruction Create(Type type)
		{
			return null;
		}

		// Token: 0x040001D1 RID: 465
		[Token(Token = "0x40001D1")]
		private static Instruction s_Int16;

		// Token: 0x040001D2 RID: 466
		[Token(Token = "0x40001D2")]
		private static Instruction s_Int32;

		// Token: 0x040001D3 RID: 467
		[Token(Token = "0x40001D3")]
		private static Instruction s_Int64;

		// Token: 0x040001D4 RID: 468
		[Token(Token = "0x40001D4")]
		private static Instruction s_UInt16;

		// Token: 0x040001D5 RID: 469
		[Token(Token = "0x40001D5")]
		private static Instruction s_UInt32;

		// Token: 0x040001D6 RID: 470
		[Token(Token = "0x40001D6")]
		private static Instruction s_UInt64;

		// Token: 0x040001D7 RID: 471
		[Token(Token = "0x40001D7")]
		private static Instruction s_Single;

		// Token: 0x040001D8 RID: 472
		[Token(Token = "0x40001D8")]
		private static Instruction s_Double;

		// Token: 0x020000C1 RID: 193
		[Token(Token = "0x20000C1")]
		private sealed class AddInt16 : AddInstruction
		{
			// Token: 0x0600057B RID: 1403 RVA: 0x000030F0 File Offset: 0x000012F0
			[Token(Token = "0x600057B")]
			[Address(RVA = "0x9B1290", Offset = "0x9B0690", VA = "0x109B1290", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600057C RID: 1404 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600057C")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AddInt16()
			{
			}
		}

		// Token: 0x020000C2 RID: 194
		[Token(Token = "0x20000C2")]
		private sealed class AddInt32 : AddInstruction
		{
			// Token: 0x0600057D RID: 1405 RVA: 0x00003108 File Offset: 0x00001308
			[Token(Token = "0x600057D")]
			[Address(RVA = "0x9B13F0", Offset = "0x9B07F0", VA = "0x109B13F0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600057E RID: 1406 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600057E")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AddInt32()
			{
			}
		}

		// Token: 0x020000C3 RID: 195
		[Token(Token = "0x20000C3")]
		private sealed class AddInt64 : AddInstruction
		{
			// Token: 0x0600057F RID: 1407 RVA: 0x00003120 File Offset: 0x00001320
			[Token(Token = "0x600057F")]
			[Address(RVA = "0x9B1540", Offset = "0x9B0940", VA = "0x109B1540", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000580 RID: 1408 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000580")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AddInt64()
			{
			}
		}

		// Token: 0x020000C4 RID: 196
		[Token(Token = "0x20000C4")]
		private sealed class AddUInt16 : AddInstruction
		{
			// Token: 0x06000581 RID: 1409 RVA: 0x00003138 File Offset: 0x00001338
			[Token(Token = "0x6000581")]
			[Address(RVA = "0x9B2710", Offset = "0x9B1B10", VA = "0x109B2710", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000582 RID: 1410 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000582")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AddUInt16()
			{
			}
		}

		// Token: 0x020000C5 RID: 197
		[Token(Token = "0x20000C5")]
		private sealed class AddUInt32 : AddInstruction
		{
			// Token: 0x06000583 RID: 1411 RVA: 0x00003150 File Offset: 0x00001350
			[Token(Token = "0x6000583")]
			[Address(RVA = "0x9B2870", Offset = "0x9B1C70", VA = "0x109B2870", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000584 RID: 1412 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000584")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AddUInt32()
			{
			}
		}

		// Token: 0x020000C6 RID: 198
		[Token(Token = "0x20000C6")]
		private sealed class AddUInt64 : AddInstruction
		{
			// Token: 0x06000585 RID: 1413 RVA: 0x00003168 File Offset: 0x00001368
			[Token(Token = "0x6000585")]
			[Address(RVA = "0x9B29D0", Offset = "0x9B1DD0", VA = "0x109B29D0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000586 RID: 1414 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000586")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AddUInt64()
			{
			}
		}

		// Token: 0x020000C7 RID: 199
		[Token(Token = "0x20000C7")]
		private sealed class AddSingle : AddInstruction
		{
			// Token: 0x06000587 RID: 1415 RVA: 0x00003180 File Offset: 0x00001380
			[Token(Token = "0x6000587")]
			[Address(RVA = "0x9B25B0", Offset = "0x9B19B0", VA = "0x109B25B0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000588 RID: 1416 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000588")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AddSingle()
			{
			}
		}

		// Token: 0x020000C8 RID: 200
		[Token(Token = "0x20000C8")]
		private sealed class AddDouble : AddInstruction
		{
			// Token: 0x06000589 RID: 1417 RVA: 0x00003198 File Offset: 0x00001398
			[Token(Token = "0x6000589")]
			[Address(RVA = "0x9B0E80", Offset = "0x9B0280", VA = "0x109B0E80", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600058A RID: 1418 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600058A")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AddDouble()
			{
			}
		}
	}
}
