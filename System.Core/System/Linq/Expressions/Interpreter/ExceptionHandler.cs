using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000185 RID: 389
	[Token(Token = "0x2000185")]
	internal sealed class ExceptionHandler
	{
		// Token: 0x06000848 RID: 2120 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000848")]
		[Address(RVA = "0x9BAA80", Offset = "0x9B9E80", VA = "0x109BAA80")]
		internal ExceptionHandler(int labelIndex, int handlerStartIndex, int handlerEndIndex, Type exceptionType, ExceptionFilter filter)
		{
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x000049F8 File Offset: 0x00002BF8
		[Token(Token = "0x6000849")]
		[Address(RVA = "0x9BA990", Offset = "0x9B9D90", VA = "0x109BA990")]
		public bool Matches(Type exceptionType)
		{
			return default(bool);
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600084A")]
		[Address(RVA = "0x9BA9C0", Offset = "0x9B9DC0", VA = "0x109BA9C0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400030D RID: 781
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400030D")]
		private readonly Type _exceptionType;

		// Token: 0x0400030E RID: 782
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400030E")]
		public readonly int LabelIndex;

		// Token: 0x0400030F RID: 783
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400030F")]
		public readonly int HandlerStartIndex;

		// Token: 0x04000310 RID: 784
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000310")]
		public readonly int HandlerEndIndex;

		// Token: 0x04000311 RID: 785
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000311")]
		public readonly ExceptionFilter Filter;
	}
}
