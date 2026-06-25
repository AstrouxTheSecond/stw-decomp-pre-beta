using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000090 RID: 144
	[Token(Token = "0x2000090")]
	internal sealed class Expression3<TDelegate> : Expression<TDelegate>
	{
		// Token: 0x06000438 RID: 1080 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000438")]
		[Address(RVA = "0xAF14F0", Offset = "0xAF08F0", VA = "0x10AF14F0")]
		public Expression3(Expression body, ParameterExpression par0, ParameterExpression par1, ParameterExpression par2)
		{
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x00002D60 File Offset: 0x00000F60
		[Token(Token = "0x170000A6")]
		internal override int ParameterCount
		{
			[Token(Token = "0x6000439")]
			[Address(RVA = "0x212720", Offset = "0x211B20", VA = "0x10212720", Slot = "17")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600043A")]
		[Address(RVA = "0xAF1300", Offset = "0xAF0700", VA = "0x10AF1300", Slot = "16")]
		internal override ParameterExpression GetParameter(int index)
		{
			return null;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600043B")]
		[Address(RVA = "0xAF1380", Offset = "0xAF0780", VA = "0x10AF1380", Slot = "18")]
		internal override Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters)
		{
			return null;
		}

		// Token: 0x04000163 RID: 355
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000163")]
		private object _par0;

		// Token: 0x04000164 RID: 356
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000164")]
		private readonly ParameterExpression _par1;

		// Token: 0x04000165 RID: 357
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000165")]
		private readonly ParameterExpression _par2;
	}
}
