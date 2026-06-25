using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.Events
{
	// Token: 0x02000124 RID: 292
	[Token(Token = "0x2000124")]
	internal class InvokableCall<T1, T2, T3> : BaseInvokableCall
	{
		// Token: 0x0600077C RID: 1916 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600077C")]
		[Address(RVA = "0xF9E360", Offset = "0xF9D760", VA = "0x10F9E360")]
		public InvokableCall(object target, MethodInfo theFunction)
		{
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600077D")]
		[Address(RVA = "0xF9E120", Offset = "0xF9D520", VA = "0x10F9E120", Slot = "4")]
		public override void Invoke(object[] args)
		{
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600077E")]
		[Address(RVA = "0xF9E0E0", Offset = "0xF9D4E0", VA = "0x10F9E0E0")]
		public void Invoke(T1 args0, T2 args1, T3 args2)
		{
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x000060D8 File Offset: 0x000042D8
		[Token(Token = "0x600077F")]
		[Address(RVA = "0xA942A0", Offset = "0xA936A0", VA = "0x10A942A0", Slot = "5")]
		public override bool Find(object targetObj, MethodInfo method)
		{
			return default(bool);
		}

		// Token: 0x0400044A RID: 1098
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400044A")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private UnityAction<T1, T2, T3> Delegate;
	}
}
