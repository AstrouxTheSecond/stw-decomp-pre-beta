using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000DB RID: 219
	[Token(Token = "0x20000DB")]
	internal sealed class NewArrayInstruction : Instruction
	{
		// Token: 0x060005B8 RID: 1464 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005B8")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		internal NewArrayInstruction(Type elementType)
		{
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x000033C0 File Offset: 0x000015C0
		[Token(Token = "0x17000143")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60005B9")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x000033D8 File Offset: 0x000015D8
		[Token(Token = "0x17000144")]
		public override int ProducedStack
		{
			[Token(Token = "0x60005BA")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000145")]
		public override string InstructionName
		{
			[Token(Token = "0x60005BB")]
			[Address(RVA = "0xA15A50", Offset = "0xA14E50", VA = "0x10A15A50", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x000033F0 File Offset: 0x000015F0
		[Token(Token = "0x60005BC")]
		[Address(RVA = "0xA159C0", Offset = "0xA14DC0", VA = "0x10A159C0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x040001EA RID: 490
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001EA")]
		private readonly Type _elementType;
	}
}
