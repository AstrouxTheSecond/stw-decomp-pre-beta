using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000DC RID: 220
	[Token(Token = "0x20000DC")]
	internal sealed class NewArrayBoundsInstruction : Instruction
	{
		// Token: 0x060005BD RID: 1469 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005BD")]
		[Address(RVA = "0x1CA790", Offset = "0x1C9B90", VA = "0x101CA790")]
		internal NewArrayBoundsInstruction(Type elementType, int rank)
		{
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x00003408 File Offset: 0x00001608
		[Token(Token = "0x17000146")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60005BE")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x00003420 File Offset: 0x00001620
		[Token(Token = "0x17000147")]
		public override int ProducedStack
		{
			[Token(Token = "0x60005BF")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000148")]
		public override string InstructionName
		{
			[Token(Token = "0x60005C0")]
			[Address(RVA = "0xA158F0", Offset = "0xA14CF0", VA = "0x10A158F0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00003438 File Offset: 0x00001638
		[Token(Token = "0x60005C1")]
		[Address(RVA = "0xA15810", Offset = "0xA14C10", VA = "0x10A15810", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x040001EB RID: 491
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001EB")]
		private readonly Type _elementType;

		// Token: 0x040001EC RID: 492
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001EC")]
		private readonly int _rank;
	}
}
