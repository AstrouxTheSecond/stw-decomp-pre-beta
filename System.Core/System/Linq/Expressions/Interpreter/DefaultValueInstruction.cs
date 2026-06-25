using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000103 RID: 259
	[Token(Token = "0x2000103")]
	internal sealed class DefaultValueInstruction : Instruction
	{
		// Token: 0x0600067A RID: 1658 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600067A")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		internal DefaultValueInstruction(Type type)
		{
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x00003B58 File Offset: 0x00001D58
		[Token(Token = "0x1700018E")]
		public override int ProducedStack
		{
			[Token(Token = "0x600067B")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700018F")]
		public override string InstructionName
		{
			[Token(Token = "0x600067C")]
			[Address(RVA = "0x9B6EB0", Offset = "0x9B62B0", VA = "0x109B6EB0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00003B70 File Offset: 0x00001D70
		[Token(Token = "0x600067D")]
		[Address(RVA = "0x9B6E30", Offset = "0x9B6230", VA = "0x109B6E30", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600067E")]
		[Address(RVA = "0x9B6E70", Offset = "0x9B6270", VA = "0x109B6E70", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000227 RID: 551
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000227")]
		private readonly Type _type;
	}
}
