using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.Events
{
	// Token: 0x02000122 RID: 290
	[Token(Token = "0x2000122")]
	internal class InvokableCall<T1> : BaseInvokableCall
	{
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000772 RID: 1906 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x06000773 RID: 1907 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000005")]
		protected event UnityAction<T1> Delegate
		{
			[Token(Token = "0x6000772")]
			[Address(RVA = "0xF9DB20", Offset = "0xF9CF20", VA = "0x10F9DB20")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000773")]
			[Address(RVA = "0xF9DBA0", Offset = "0xF9CFA0", VA = "0x10F9DBA0")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000774")]
		[Address(RVA = "0xF9D5A0", Offset = "0xF9C9A0", VA = "0x10F9D5A0")]
		public InvokableCall(object target, MethodInfo theFunction)
		{
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000775")]
		[Address(RVA = "0xF9D680", Offset = "0xF9CA80", VA = "0x10F9D680")]
		public InvokableCall(UnityAction<T1> action)
		{
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000776")]
		[Address(RVA = "0xF9D060", Offset = "0xF9C460", VA = "0x10F9D060", Slot = "4")]
		public override void Invoke(object[] args)
		{
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000777")]
		[Address(RVA = "0xF9CF00", Offset = "0xF9C300", VA = "0x10F9CF00", Slot = "6")]
		public virtual void Invoke(T1 args0)
		{
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x000060A8 File Offset: 0x000042A8
		[Token(Token = "0x6000778")]
		[Address(RVA = "0xA942A0", Offset = "0xA936A0", VA = "0x10A942A0", Slot = "5")]
		public override bool Find(object targetObj, MethodInfo method)
		{
			return default(bool);
		}

		// Token: 0x04000448 RID: 1096
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000448")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private UnityAction<T1> Delegate;
	}
}
