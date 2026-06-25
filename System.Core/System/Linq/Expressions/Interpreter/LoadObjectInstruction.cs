using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000213 RID: 531
	[Token(Token = "0x2000213")]
	internal sealed class LoadObjectInstruction : Instruction
	{
		// Token: 0x06000A44 RID: 2628 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A44")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		internal LoadObjectInstruction(object value)
		{
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x00005928 File Offset: 0x00003B28
		[Token(Token = "0x1700021D")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000A45")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700021E")]
		public override string InstructionName
		{
			[Token(Token = "0x6000A46")]
			[Address(RVA = "0xA10900", Offset = "0xA0FD00", VA = "0x10A10900", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x00005940 File Offset: 0x00003B40
		[Token(Token = "0x6000A47")]
		[Address(RVA = "0xA10840", Offset = "0xA0FC40", VA = "0x10A10840", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A48")]
		[Address(RVA = "0xA108B0", Offset = "0xA0FCB0", VA = "0x10A108B0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040003B2 RID: 946
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003B2")]
		private readonly object _value;
	}
}
