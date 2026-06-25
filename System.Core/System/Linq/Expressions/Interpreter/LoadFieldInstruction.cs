using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000133 RID: 307
	[Token(Token = "0x2000133")]
	internal sealed class LoadFieldInstruction : FieldInstruction
	{
		// Token: 0x060006E8 RID: 1768 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006E8")]
		[Address(RVA = "0x6D0FF0", Offset = "0x6D03F0", VA = "0x106D0FF0")]
		public LoadFieldInstruction(FieldInfo field)
		{
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700019B")]
		public override string InstructionName
		{
			[Token(Token = "0x60006E9")]
			[Address(RVA = "0xA10420", Offset = "0xA0F820", VA = "0x10A10420", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x00004038 File Offset: 0x00002238
		[Token(Token = "0x1700019C")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60006EA")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x00004050 File Offset: 0x00002250
		[Token(Token = "0x1700019D")]
		public override int ProducedStack
		{
			[Token(Token = "0x60006EB")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00004068 File Offset: 0x00002268
		[Token(Token = "0x60006EC")]
		[Address(RVA = "0xA103C0", Offset = "0xA0F7C0", VA = "0x10A103C0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}
	}
}
