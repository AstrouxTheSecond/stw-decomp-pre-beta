using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000195 RID: 405
	[Token(Token = "0x2000195")]
	internal sealed class LightDelegateCreator
	{
		// Token: 0x060008D5 RID: 2261 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008D5")]
		[Address(RVA = "0x5F80F0", Offset = "0x5F74F0", VA = "0x105F80F0")]
		internal LightDelegateCreator(Interpreter interpreter, LambdaExpression lambda)
		{
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060008D6 RID: 2262 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001CB")]
		internal Interpreter Interpreter
		{
			[Token(Token = "0x60008D6")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008D7")]
		[Address(RVA = "0xA0EA40", Offset = "0xA0DE40", VA = "0x10A0EA40")]
		public Delegate CreateDelegate()
		{
			return null;
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008D8")]
		[Address(RVA = "0xA0EB20", Offset = "0xA0DF20", VA = "0x10A0EB20")]
		internal Delegate CreateDelegate(IStrongBox[] closure)
		{
			return null;
		}

		// Token: 0x0400033E RID: 830
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400033E")]
		private readonly LambdaExpression _lambda;

		// Token: 0x0400033F RID: 831
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400033F")]
		[CompilerGenerated]
		private readonly Interpreter <Interpreter>k__BackingField;
	}
}
