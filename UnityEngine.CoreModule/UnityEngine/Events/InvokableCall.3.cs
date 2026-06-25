using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.Events
{
	// Token: 0x02000123 RID: 291
	[Token(Token = "0x2000123")]
	internal class InvokableCall<T1, T2> : BaseInvokableCall
	{
		// Token: 0x06000779 RID: 1913 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000779")]
		[Address(RVA = "0xF9DDD0", Offset = "0xF9D1D0", VA = "0x10F9DDD0")]
		public InvokableCall(object target, MethodInfo theFunction)
		{
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600077A")]
		[Address(RVA = "0xF9DC20", Offset = "0xF9D020", VA = "0x10F9DC20", Slot = "4")]
		public override void Invoke(object[] args)
		{
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x000060C0 File Offset: 0x000042C0
		[Token(Token = "0x600077B")]
		[Address(RVA = "0xA942A0", Offset = "0xA936A0", VA = "0x10A942A0", Slot = "5")]
		public override bool Find(object targetObj, MethodInfo method)
		{
			return default(bool);
		}

		// Token: 0x04000449 RID: 1097
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000449")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private UnityAction<T1, T2> Delegate;
	}
}
