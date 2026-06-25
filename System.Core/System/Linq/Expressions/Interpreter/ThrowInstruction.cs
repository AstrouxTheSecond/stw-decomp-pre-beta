using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000F7 RID: 247
	[Token(Token = "0x20000F7")]
	internal sealed class ThrowInstruction : Instruction
	{
		// Token: 0x06000655 RID: 1621 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000655")]
		[Address(RVA = "0xA1D890", Offset = "0xA1CC90", VA = "0x10A1D890")]
		private ThrowInstruction(bool hasResult, bool isRethrow)
		{
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000184")]
		public override string InstructionName
		{
			[Token(Token = "0x6000656")]
			[Address(RVA = "0xA1D8C0", Offset = "0xA1CCC0", VA = "0x10A1D8C0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x000039C0 File Offset: 0x00001BC0
		[Token(Token = "0x17000185")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000657")]
			[Address(RVA = "0x9B8240", Offset = "0x9B7640", VA = "0x109B8240", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x000039D8 File Offset: 0x00001BD8
		[Token(Token = "0x17000186")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000658")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x000039F0 File Offset: 0x00001BF0
		[Token(Token = "0x6000659")]
		[Address(RVA = "0xA1D470", Offset = "0xA1C870", VA = "0x10A1D470", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600065A")]
		[Address(RVA = "0xA1D750", Offset = "0xA1CB50", VA = "0x10A1D750")]
		private static Exception WrapThrownObject(object thrown)
		{
			return null;
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600065B")]
		[Address(RVA = "0xA1D590", Offset = "0xA1C990", VA = "0x10A1D590")]
		private static RuntimeWrappedException RuntimeWrap(object thrown)
		{
			return null;
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600065C")]
		[Address(RVA = "0xA1D7D0", Offset = "0xA1CBD0", VA = "0x10A1D7D0")]
		static ThrowInstruction()
		{
		}

		// Token: 0x04000215 RID: 533
		[Token(Token = "0x4000215")]
		internal static readonly ThrowInstruction Throw;

		// Token: 0x04000216 RID: 534
		[Token(Token = "0x4000216")]
		internal static readonly ThrowInstruction VoidThrow;

		// Token: 0x04000217 RID: 535
		[Token(Token = "0x4000217")]
		internal static readonly ThrowInstruction Rethrow;

		// Token: 0x04000218 RID: 536
		[Token(Token = "0x4000218")]
		internal static readonly ThrowInstruction VoidRethrow;

		// Token: 0x04000219 RID: 537
		[Token(Token = "0x4000219")]
		private static ConstructorInfo _runtimeWrappedExceptionCtor;

		// Token: 0x0400021A RID: 538
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400021A")]
		private readonly bool _hasResult;

		// Token: 0x0400021B RID: 539
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x400021B")]
		private readonly bool _rethrow;
	}
}
