using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.Events
{
	// Token: 0x02000125 RID: 293
	[Token(Token = "0x2000125")]
	internal class InvokableCall<T1, T2, T3, T4> : BaseInvokableCall
	{
		// Token: 0x06000780 RID: 1920 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000780")]
		[Address(RVA = "0xF9E7E0", Offset = "0xF9DBE0", VA = "0x10F9E7E0")]
		public InvokableCall(object target, MethodInfo theFunction)
		{
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000781")]
		[Address(RVA = "0xF9E520", Offset = "0xF9D920", VA = "0x10F9E520", Slot = "4")]
		public override void Invoke(object[] args)
		{
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x000060F0 File Offset: 0x000042F0
		[Token(Token = "0x6000782")]
		[Address(RVA = "0xA942A0", Offset = "0xA936A0", VA = "0x10A942A0", Slot = "5")]
		public override bool Find(object targetObj, MethodInfo method)
		{
			return default(bool);
		}

		// Token: 0x0400044B RID: 1099
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400044B")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private UnityAction<T1, T2, T3, T4> Delegate;
	}
}
