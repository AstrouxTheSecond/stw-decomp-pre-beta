using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000DF RID: 223
	[Token(Token = "0x20000DF")]
	internal sealed class ArrayLengthInstruction : Instruction
	{
		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x000034C8 File Offset: 0x000016C8
		[Token(Token = "0x1700014E")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60005CD")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x000034E0 File Offset: 0x000016E0
		[Token(Token = "0x1700014F")]
		public override int ProducedStack
		{
			[Token(Token = "0x60005CE")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000150")]
		public override string InstructionName
		{
			[Token(Token = "0x60005CF")]
			[Address(RVA = "0x9B38C0", Offset = "0x9B2CC0", VA = "0x109B38C0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005D0")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private ArrayLengthInstruction()
		{
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x000034F8 File Offset: 0x000016F8
		[Token(Token = "0x60005D1")]
		[Address(RVA = "0x9B37E0", Offset = "0x9B2BE0", VA = "0x109B37E0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60005D2")]
		[Address(RVA = "0x9B3870", Offset = "0x9B2C70", VA = "0x109B3870")]
		static ArrayLengthInstruction()
		{
		}

		// Token: 0x040001EF RID: 495
		[Token(Token = "0x40001EF")]
		public static readonly ArrayLengthInstruction Instance;
	}
}
