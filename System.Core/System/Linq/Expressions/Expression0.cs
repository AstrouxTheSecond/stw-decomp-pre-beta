using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x0200008D RID: 141
	[Token(Token = "0x200008D")]
	internal sealed class Expression0<TDelegate> : Expression<TDelegate>
	{
		// Token: 0x0600042C RID: 1068 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600042C")]
		[Address(RVA = "0xAF0FA0", Offset = "0xAF03A0", VA = "0x10AF0FA0")]
		public Expression0(Expression body)
		{
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x00002D18 File Offset: 0x00000F18
		[Token(Token = "0x170000A3")]
		internal override int ParameterCount
		{
			[Token(Token = "0x600042D")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "17")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600042E")]
		[Address(RVA = "0xAF0F00", Offset = "0xAF0300", VA = "0x10AF0F00", Slot = "16")]
		internal override ParameterExpression GetParameter(int index)
		{
			return null;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600042F")]
		[Address(RVA = "0xAF0F40", Offset = "0xAF0340", VA = "0x10AF0F40", Slot = "18")]
		internal override Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters)
		{
			return null;
		}
	}
}
