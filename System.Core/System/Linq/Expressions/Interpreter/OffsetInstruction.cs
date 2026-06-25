using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000E6 RID: 230
	[Token(Token = "0x20000E6")]
	internal abstract class OffsetInstruction : Instruction
	{
		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060005F4 RID: 1524
		[Token(Token = "0x1700015A")]
		public abstract Instruction[] Cache { [Token(Token = "0x60005F4")] [Address(Slot = "10")] get; }

		// Token: 0x060005F5 RID: 1525 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005F5")]
		[Address(RVA = "0xA18980", Offset = "0xA17D80", VA = "0x10A18980")]
		public Instruction Fixup(int offset)
		{
			return null;
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005F6")]
		[Address(RVA = "0xA18A10", Offset = "0xA17E10", VA = "0x10A18A10", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005F7")]
		[Address(RVA = "0xA18AB0", Offset = "0xA17EB0", VA = "0x10A18AB0")]
		protected OffsetInstruction()
		{
		}

		// Token: 0x040001FB RID: 507
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001FB")]
		protected int _offset;
	}
}
