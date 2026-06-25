using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000C9 RID: 201
	[Token(Token = "0x20000C9")]
	internal abstract class AddOvfInstruction : Instruction
	{
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x000031B0 File Offset: 0x000013B0
		[Token(Token = "0x1700013A")]
		public override int ConsumedStack
		{
			[Token(Token = "0x600058B")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x000031C8 File Offset: 0x000013C8
		[Token(Token = "0x1700013B")]
		public override int ProducedStack
		{
			[Token(Token = "0x600058C")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700013C")]
		public override string InstructionName
		{
			[Token(Token = "0x600058D")]
			[Address(RVA = "0x9B1890", Offset = "0x9B0C90", VA = "0x109B1890", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600058E")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private AddOvfInstruction()
		{
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600058F")]
		[Address(RVA = "0x9B16A0", Offset = "0x9B0AA0", VA = "0x109B16A0")]
		public static Instruction Create(Type type)
		{
			return null;
		}

		// Token: 0x040001D9 RID: 473
		[Token(Token = "0x40001D9")]
		private static Instruction s_Int16;

		// Token: 0x040001DA RID: 474
		[Token(Token = "0x40001DA")]
		private static Instruction s_Int32;

		// Token: 0x040001DB RID: 475
		[Token(Token = "0x40001DB")]
		private static Instruction s_Int64;

		// Token: 0x040001DC RID: 476
		[Token(Token = "0x40001DC")]
		private static Instruction s_UInt16;

		// Token: 0x040001DD RID: 477
		[Token(Token = "0x40001DD")]
		private static Instruction s_UInt32;

		// Token: 0x040001DE RID: 478
		[Token(Token = "0x40001DE")]
		private static Instruction s_UInt64;

		// Token: 0x020000CA RID: 202
		[Token(Token = "0x20000CA")]
		private sealed class AddOvfInt16 : AddOvfInstruction
		{
			// Token: 0x06000590 RID: 1424 RVA: 0x000031E0 File Offset: 0x000013E0
			[Token(Token = "0x6000590")]
			[Address(RVA = "0x9B18C0", Offset = "0x9B0CC0", VA = "0x109B18C0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000591 RID: 1425 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000591")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AddOvfInt16()
			{
			}
		}

		// Token: 0x020000CB RID: 203
		[Token(Token = "0x20000CB")]
		private sealed class AddOvfInt32 : AddOvfInstruction
		{
			// Token: 0x06000592 RID: 1426 RVA: 0x000031F8 File Offset: 0x000013F8
			[Token(Token = "0x6000592")]
			[Address(RVA = "0x9B1B60", Offset = "0x9B0F60", VA = "0x109B1B60", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000593 RID: 1427 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000593")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AddOvfInt32()
			{
			}
		}

		// Token: 0x020000CC RID: 204
		[Token(Token = "0x20000CC")]
		private sealed class AddOvfInt64 : AddOvfInstruction
		{
			// Token: 0x06000594 RID: 1428 RVA: 0x00003210 File Offset: 0x00001410
			[Token(Token = "0x6000594")]
			[Address(RVA = "0x9B1DA0", Offset = "0x9B11A0", VA = "0x109B1DA0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000595 RID: 1429 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000595")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AddOvfInt64()
			{
			}
		}

		// Token: 0x020000CD RID: 205
		[Token(Token = "0x20000CD")]
		private sealed class AddOvfUInt16 : AddOvfInstruction
		{
			// Token: 0x06000596 RID: 1430 RVA: 0x00003228 File Offset: 0x00001428
			[Token(Token = "0x6000596")]
			[Address(RVA = "0x9B1FC0", Offset = "0x9B13C0", VA = "0x109B1FC0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000597 RID: 1431 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000597")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AddOvfUInt16()
			{
			}
		}

		// Token: 0x020000CE RID: 206
		[Token(Token = "0x20000CE")]
		private sealed class AddOvfUInt32 : AddOvfInstruction
		{
			// Token: 0x06000598 RID: 1432 RVA: 0x00003240 File Offset: 0x00001440
			[Token(Token = "0x6000598")]
			[Address(RVA = "0x9B2200", Offset = "0x9B1600", VA = "0x109B2200", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000599 RID: 1433 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000599")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AddOvfUInt32()
			{
			}
		}

		// Token: 0x020000CF RID: 207
		[Token(Token = "0x20000CF")]
		private sealed class AddOvfUInt64 : AddOvfInstruction
		{
			// Token: 0x0600059A RID: 1434 RVA: 0x00003258 File Offset: 0x00001458
			[Token(Token = "0x600059A")]
			[Address(RVA = "0x9B23D0", Offset = "0x9B17D0", VA = "0x109B23D0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600059B RID: 1435 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600059B")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public AddOvfUInt64()
			{
			}
		}
	}
}
