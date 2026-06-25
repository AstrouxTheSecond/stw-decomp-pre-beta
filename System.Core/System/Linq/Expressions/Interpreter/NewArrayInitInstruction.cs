using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000DA RID: 218
	[Token(Token = "0x20000DA")]
	internal sealed class NewArrayInitInstruction : Instruction
	{
		// Token: 0x060005B3 RID: 1459 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005B3")]
		[Address(RVA = "0x1CA790", Offset = "0x1C9B90", VA = "0x101CA790")]
		internal NewArrayInitInstruction(Type elementType, int elementCount)
		{
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x00003378 File Offset: 0x00001578
		[Token(Token = "0x17000140")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60005B4")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00003390 File Offset: 0x00001590
		[Token(Token = "0x17000141")]
		public override int ProducedStack
		{
			[Token(Token = "0x60005B5")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000142")]
		public override string InstructionName
		{
			[Token(Token = "0x60005B6")]
			[Address(RVA = "0xA15990", Offset = "0xA14D90", VA = "0x10A15990", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x000033A8 File Offset: 0x000015A8
		[Token(Token = "0x60005B7")]
		[Address(RVA = "0xA15920", Offset = "0xA14D20", VA = "0x10A15920", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x040001E8 RID: 488
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001E8")]
		private readonly Type _elementType;

		// Token: 0x040001E9 RID: 489
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001E9")]
		private readonly int _elementCount;
	}
}
