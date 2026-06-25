using System;
using System.Reflection;
using Cpp2IlInjected;

namespace UnityEngine.Events
{
	// Token: 0x02000126 RID: 294
	[Token(Token = "0x2000126")]
	internal class CachedInvokableCall<T> : InvokableCall<T>
	{
		// Token: 0x06000783 RID: 1923 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000783")]
		[Address(RVA = "0xF9B410", Offset = "0xF9A810", VA = "0x10F9B410")]
		public CachedInvokableCall(Object target, MethodInfo theFunction, T argument)
		{
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000784")]
		[Address(RVA = "0xF9B360", Offset = "0xF9A760", VA = "0x10F9B360", Slot = "4")]
		public override void Invoke(object[] args)
		{
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000785")]
		[Address(RVA = "0xF9B360", Offset = "0xF9A760", VA = "0x10F9B360", Slot = "6")]
		public override void Invoke(T arg0)
		{
		}

		// Token: 0x0400044C RID: 1100
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400044C")]
		private readonly T m_Arg1;
	}
}
