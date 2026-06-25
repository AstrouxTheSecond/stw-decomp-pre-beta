using System;
using System.Diagnostics.CodeAnalysis;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000F5 RID: 245
	[Token(Token = "0x20000F5")]
	internal sealed class EnterExceptionHandlerInstruction : Instruction
	{
		// Token: 0x06000648 RID: 1608 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000648")]
		[Address(RVA = "0x6902F0", Offset = "0x68F6F0", VA = "0x106902F0")]
		private EnterExceptionHandlerInstruction(bool hasValue)
		{
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700017E")]
		public override string InstructionName
		{
			[Token(Token = "0x6000649")]
			[Address(RVA = "0x9B8250", Offset = "0x9B7650", VA = "0x109B8250", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x00003930 File Offset: 0x00001B30
		[Token(Token = "0x1700017F")]
		public override int ConsumedStack
		{
			[Token(Token = "0x600064A")]
			[Address(RVA = "0x9B8240", Offset = "0x9B7640", VA = "0x109B8240", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x00003948 File Offset: 0x00001B48
		[Token(Token = "0x17000180")]
		public override int ProducedStack
		{
			[Token(Token = "0x600064B")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00003960 File Offset: 0x00001B60
		[Token(Token = "0x600064C")]
		[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "8")]
		[ExcludeFromCodeCoverage]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600064D")]
		[Address(RVA = "0x9B81D0", Offset = "0x9B75D0", VA = "0x109B81D0")]
		static EnterExceptionHandlerInstruction()
		{
		}

		// Token: 0x04000210 RID: 528
		[Token(Token = "0x4000210")]
		internal static readonly EnterExceptionHandlerInstruction Void;

		// Token: 0x04000211 RID: 529
		[Token(Token = "0x4000211")]
		internal static readonly EnterExceptionHandlerInstruction NonVoid;

		// Token: 0x04000212 RID: 530
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000212")]
		private readonly bool _hasValue;
	}
}
