using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000229 RID: 553
	[Token(Token = "0x2000229")]
	internal sealed class TypeAsInstruction : Instruction
	{
		// Token: 0x06000A89 RID: 2697 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A89")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		internal TypeAsInstruction(Type type)
		{
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000A8A RID: 2698 RVA: 0x00005C28 File Offset: 0x00003E28
		[Token(Token = "0x17000231")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000A8A")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x00005C40 File Offset: 0x00003E40
		[Token(Token = "0x17000232")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000A8B")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000A8C RID: 2700 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000233")]
		public override string InstructionName
		{
			[Token(Token = "0x6000A8C")]
			[Address(RVA = "0xA1E160", Offset = "0xA1D560", VA = "0x10A1E160", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00005C58 File Offset: 0x00003E58
		[Token(Token = "0x6000A8D")]
		[Address(RVA = "0xA1E0A0", Offset = "0xA1D4A0", VA = "0x10A1E0A0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A8E")]
		[Address(RVA = "0xA1E100", Offset = "0xA1D500", VA = "0x10A1E100", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040003C6 RID: 966
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003C6")]
		private readonly Type _type;
	}
}
