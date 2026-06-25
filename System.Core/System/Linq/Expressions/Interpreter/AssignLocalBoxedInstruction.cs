using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001A0 RID: 416
	[Token(Token = "0x20001A0")]
	internal sealed class AssignLocalBoxedInstruction : LocalAccessInstruction
	{
		// Token: 0x06000904 RID: 2308 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000904")]
		[Address(RVA = "0x6D0FF0", Offset = "0x6D03F0", VA = "0x106D0FF0")]
		internal AssignLocalBoxedInstruction(int index)
		{
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x00004C38 File Offset: 0x00002E38
		[Token(Token = "0x170001D9")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000905")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x00004C50 File Offset: 0x00002E50
		[Token(Token = "0x170001DA")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000906")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000907 RID: 2311 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001DB")]
		public override string InstructionName
		{
			[Token(Token = "0x6000907")]
			[Address(RVA = "0x9B39A0", Offset = "0x9B2DA0", VA = "0x109B39A0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x00004C68 File Offset: 0x00002E68
		[Token(Token = "0x6000908")]
		[Address(RVA = "0x9B38F0", Offset = "0x9B2CF0", VA = "0x109B38F0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}
	}
}
