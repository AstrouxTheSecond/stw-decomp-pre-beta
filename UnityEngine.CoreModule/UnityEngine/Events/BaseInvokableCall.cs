using System;
using System.Reflection;
using Cpp2IlInjected;

namespace UnityEngine.Events
{
	// Token: 0x02000120 RID: 288
	[Token(Token = "0x2000120")]
	internal abstract class BaseInvokableCall
	{
		// Token: 0x06000765 RID: 1893 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000765")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected BaseInvokableCall()
		{
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000766")]
		[Address(RVA = "0xA8C1B0", Offset = "0xA8B5B0", VA = "0x10A8C1B0")]
		protected BaseInvokableCall(object target, MethodInfo function)
		{
		}

		// Token: 0x06000767 RID: 1895
		[Token(Token = "0x6000767")]
		[Address(Slot = "4")]
		public abstract void Invoke(object[] args);

		// Token: 0x06000768 RID: 1896 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000768")]
		[Address(RVA = "0x26FC80", Offset = "0x26F080", VA = "0x1026FC80")]
		protected static void ThrowOnInvalidArg<T>(object arg)
		{
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00006078 File Offset: 0x00004278
		[Token(Token = "0x6000769")]
		[Address(RVA = "0xA8C120", Offset = "0xA8B520", VA = "0x10A8C120")]
		protected static bool AllowInvoke(Delegate @delegate)
		{
			return default(bool);
		}

		// Token: 0x0600076A RID: 1898
		[Token(Token = "0x600076A")]
		[Address(Slot = "5")]
		public abstract bool Find(object targetObj, MethodInfo method);
	}
}
