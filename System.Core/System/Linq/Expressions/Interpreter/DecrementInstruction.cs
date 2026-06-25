using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000FA RID: 250
	[Token(Token = "0x20000FA")]
	internal abstract class DecrementInstruction : Instruction
	{
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x00003A68 File Offset: 0x00001C68
		[Token(Token = "0x1700018B")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000665")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x00003A80 File Offset: 0x00001C80
		[Token(Token = "0x1700018C")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000666")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700018D")]
		public override string InstructionName
		{
			[Token(Token = "0x6000667")]
			[Address(RVA = "0x9B69A0", Offset = "0x9B5DA0", VA = "0x109B69A0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000668")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private DecrementInstruction()
		{
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000669")]
		[Address(RVA = "0x9B6720", Offset = "0x9B5B20", VA = "0x109B6720")]
		public static Instruction Create(Type type)
		{
			return null;
		}

		// Token: 0x0400021F RID: 543
		[Token(Token = "0x400021F")]
		private static Instruction s_Int16;

		// Token: 0x04000220 RID: 544
		[Token(Token = "0x4000220")]
		private static Instruction s_Int32;

		// Token: 0x04000221 RID: 545
		[Token(Token = "0x4000221")]
		private static Instruction s_Int64;

		// Token: 0x04000222 RID: 546
		[Token(Token = "0x4000222")]
		private static Instruction s_UInt16;

		// Token: 0x04000223 RID: 547
		[Token(Token = "0x4000223")]
		private static Instruction s_UInt32;

		// Token: 0x04000224 RID: 548
		[Token(Token = "0x4000224")]
		private static Instruction s_UInt64;

		// Token: 0x04000225 RID: 549
		[Token(Token = "0x4000225")]
		private static Instruction s_Single;

		// Token: 0x04000226 RID: 550
		[Token(Token = "0x4000226")]
		private static Instruction s_Double;

		// Token: 0x020000FB RID: 251
		[Token(Token = "0x20000FB")]
		private sealed class DecrementInt16 : DecrementInstruction
		{
			// Token: 0x0600066A RID: 1642 RVA: 0x00003A98 File Offset: 0x00001C98
			[Token(Token = "0x600066A")]
			[Address(RVA = "0x9B69D0", Offset = "0x9B5DD0", VA = "0x109B69D0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600066B RID: 1643 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600066B")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public DecrementInt16()
			{
			}
		}

		// Token: 0x020000FC RID: 252
		[Token(Token = "0x20000FC")]
		private sealed class DecrementInt32 : DecrementInstruction
		{
			// Token: 0x0600066C RID: 1644 RVA: 0x00003AB0 File Offset: 0x00001CB0
			[Token(Token = "0x600066C")]
			[Address(RVA = "0x9B6A60", Offset = "0x9B5E60", VA = "0x109B6A60", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600066D RID: 1645 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600066D")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public DecrementInt32()
			{
			}
		}

		// Token: 0x020000FD RID: 253
		[Token(Token = "0x20000FD")]
		private sealed class DecrementInt64 : DecrementInstruction
		{
			// Token: 0x0600066E RID: 1646 RVA: 0x00003AC8 File Offset: 0x00001CC8
			[Token(Token = "0x600066E")]
			[Address(RVA = "0x9B6AF0", Offset = "0x9B5EF0", VA = "0x109B6AF0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600066F RID: 1647 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600066F")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public DecrementInt64()
			{
			}
		}

		// Token: 0x020000FE RID: 254
		[Token(Token = "0x20000FE")]
		private sealed class DecrementUInt16 : DecrementInstruction
		{
			// Token: 0x06000670 RID: 1648 RVA: 0x00003AE0 File Offset: 0x00001CE0
			[Token(Token = "0x6000670")]
			[Address(RVA = "0x9B6C50", Offset = "0x9B6050", VA = "0x109B6C50", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000671 RID: 1649 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000671")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public DecrementUInt16()
			{
			}
		}

		// Token: 0x020000FF RID: 255
		[Token(Token = "0x20000FF")]
		private sealed class DecrementUInt32 : DecrementInstruction
		{
			// Token: 0x06000672 RID: 1650 RVA: 0x00003AF8 File Offset: 0x00001CF8
			[Token(Token = "0x6000672")]
			[Address(RVA = "0x9B6CE0", Offset = "0x9B60E0", VA = "0x109B6CE0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000673 RID: 1651 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000673")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public DecrementUInt32()
			{
			}
		}

		// Token: 0x02000100 RID: 256
		[Token(Token = "0x2000100")]
		private sealed class DecrementUInt64 : DecrementInstruction
		{
			// Token: 0x06000674 RID: 1652 RVA: 0x00003B10 File Offset: 0x00001D10
			[Token(Token = "0x6000674")]
			[Address(RVA = "0x9B6D80", Offset = "0x9B6180", VA = "0x109B6D80", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000675 RID: 1653 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000675")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public DecrementUInt64()
			{
			}
		}

		// Token: 0x02000101 RID: 257
		[Token(Token = "0x2000101")]
		private sealed class DecrementSingle : DecrementInstruction
		{
			// Token: 0x06000676 RID: 1654 RVA: 0x00003B28 File Offset: 0x00001D28
			[Token(Token = "0x6000676")]
			[Address(RVA = "0x9B6BA0", Offset = "0x9B5FA0", VA = "0x109B6BA0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000677 RID: 1655 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000677")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public DecrementSingle()
			{
			}
		}

		// Token: 0x02000102 RID: 258
		[Token(Token = "0x2000102")]
		private sealed class DecrementDouble : DecrementInstruction
		{
			// Token: 0x06000678 RID: 1656 RVA: 0x00003B40 File Offset: 0x00001D40
			[Token(Token = "0x6000678")]
			[Address(RVA = "0x9B6670", Offset = "0x9B5A70", VA = "0x109B6670", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000679 RID: 1657 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000679")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public DecrementDouble()
			{
			}
		}
	}
}
