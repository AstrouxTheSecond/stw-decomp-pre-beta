using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.Events
{
	// Token: 0x02000121 RID: 289
	[Token(Token = "0x2000121")]
	internal class InvokableCall : BaseInvokableCall
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600076B RID: 1899 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x0600076C RID: 1900 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000004")]
		private event UnityAction Delegate
		{
			[Token(Token = "0x600076B")]
			[Address(RVA = "0xA944B0", Offset = "0xA938B0", VA = "0x10A944B0")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x600076C")]
			[Address(RVA = "0xA94530", Offset = "0xA93930", VA = "0x10A94530")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600076D")]
		[Address(RVA = "0xA94380", Offset = "0xA93780", VA = "0x10A94380")]
		public InvokableCall(object target, MethodInfo theFunction)
		{
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600076E")]
		[Address(RVA = "0xA94490", Offset = "0xA93890", VA = "0x10A94490")]
		public InvokableCall(UnityAction action)
		{
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600076F")]
		[Address(RVA = "0xA94340", Offset = "0xA93740", VA = "0x10A94340", Slot = "4")]
		public override void Invoke(object[] args)
		{
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000770")]
		[Address(RVA = "0xA94300", Offset = "0xA93700", VA = "0x10A94300")]
		public void Invoke()
		{
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00006090 File Offset: 0x00004290
		[Token(Token = "0x6000771")]
		[Address(RVA = "0xA942A0", Offset = "0xA936A0", VA = "0x10A942A0", Slot = "5")]
		public override bool Find(object targetObj, MethodInfo method)
		{
			return default(bool);
		}

		// Token: 0x04000447 RID: 1095
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000447")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private UnityAction Delegate;
	}
}
