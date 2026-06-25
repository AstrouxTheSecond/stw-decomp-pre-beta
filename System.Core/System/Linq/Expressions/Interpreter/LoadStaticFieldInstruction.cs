using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000132 RID: 306
	[Token(Token = "0x2000132")]
	internal sealed class LoadStaticFieldInstruction : FieldInstruction
	{
		// Token: 0x060006E4 RID: 1764 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006E4")]
		[Address(RVA = "0x6D0FF0", Offset = "0x6D03F0", VA = "0x106D0FF0")]
		public LoadStaticFieldInstruction(FieldInfo field)
		{
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000199")]
		public override string InstructionName
		{
			[Token(Token = "0x60006E5")]
			[Address(RVA = "0xA10980", Offset = "0xA0FD80", VA = "0x10A10980", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x00004008 File Offset: 0x00002208
		[Token(Token = "0x1700019A")]
		public override int ProducedStack
		{
			[Token(Token = "0x60006E6")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00004020 File Offset: 0x00002220
		[Token(Token = "0x60006E7")]
		[Address(RVA = "0xA10930", Offset = "0xA0FD30", VA = "0x10A10930", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}
	}
}
