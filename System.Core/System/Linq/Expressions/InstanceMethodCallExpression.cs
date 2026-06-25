using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x0200009F RID: 159
	[Token(Token = "0x200009F")]
	internal class InstanceMethodCallExpression : MethodCallExpression, IArgumentProvider
	{
		// Token: 0x0600046D RID: 1133 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600046D")]
		[Address(RVA = "0x9C1F80", Offset = "0x9C1380", VA = "0x109C1F80")]
		public InstanceMethodCallExpression(MethodInfo method, Expression instance)
		{
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600046E")]
		[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "12")]
		internal override Expression GetInstance()
		{
			return null;
		}

		// Token: 0x0400017D RID: 381
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400017D")]
		private readonly Expression _instance;
	}
}
