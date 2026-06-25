using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001A3 RID: 419
	[Token(Token = "0x20001A3")]
	internal sealed class ValueTypeCopyInstruction : Instruction
	{
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x00004CF8 File Offset: 0x00002EF8
		[Token(Token = "0x170001E1")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000912")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x00004D10 File Offset: 0x00002F10
		[Token(Token = "0x170001E2")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000913")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001E3")]
		public override string InstructionName
		{
			[Token(Token = "0x6000914")]
			[Address(RVA = "0xA1F460", Offset = "0xA1E860", VA = "0x10A1F460", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x00004D28 File Offset: 0x00002F28
		[Token(Token = "0x6000915")]
		[Address(RVA = "0xA1F3B0", Offset = "0xA1E7B0", VA = "0x10A1F3B0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000916")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public ValueTypeCopyInstruction()
		{
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000917")]
		[Address(RVA = "0xA1F410", Offset = "0xA1E810", VA = "0x10A1F410")]
		static ValueTypeCopyInstruction()
		{
		}

		// Token: 0x04000347 RID: 839
		[Token(Token = "0x4000347")]
		public static readonly ValueTypeCopyInstruction Instruction;
	}
}
