using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000135 RID: 309
	[Token(Token = "0x2000135")]
	internal sealed class StoreStaticFieldInstruction : FieldInstruction
	{
		// Token: 0x060006F1 RID: 1777 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006F1")]
		[Address(RVA = "0x6D0FF0", Offset = "0x6D03F0", VA = "0x106D0FF0")]
		public StoreStaticFieldInstruction(FieldInfo field)
		{
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001A0")]
		public override string InstructionName
		{
			[Token(Token = "0x60006F2")]
			[Address(RVA = "0xA1B6B0", Offset = "0xA1AAB0", VA = "0x10A1B6B0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x000040B0 File Offset: 0x000022B0
		[Token(Token = "0x170001A1")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60006F3")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x000040C8 File Offset: 0x000022C8
		[Token(Token = "0x60006F4")]
		[Address(RVA = "0xA1B670", Offset = "0xA1AA70", VA = "0x10A1B670", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}
	}
}
