using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000134 RID: 308
	[Token(Token = "0x2000134")]
	internal sealed class StoreFieldInstruction : FieldInstruction
	{
		// Token: 0x060006ED RID: 1773 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006ED")]
		[Address(RVA = "0x6D0FF0", Offset = "0x6D03F0", VA = "0x106D0FF0")]
		public StoreFieldInstruction(FieldInfo field)
		{
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700019E")]
		public override string InstructionName
		{
			[Token(Token = "0x60006EE")]
			[Address(RVA = "0xA1B450", Offset = "0xA1A850", VA = "0x10A1B450", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x00004080 File Offset: 0x00002280
		[Token(Token = "0x1700019F")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60006EF")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00004098 File Offset: 0x00002298
		[Token(Token = "0x60006F0")]
		[Address(RVA = "0xA1B3F0", Offset = "0xA1A7F0", VA = "0x10A1B3F0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}
	}
}
