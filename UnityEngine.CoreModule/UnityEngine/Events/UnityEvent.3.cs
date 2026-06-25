using System;
using System.Reflection;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Events
{
	// Token: 0x02000131 RID: 305
	[Token(Token = "0x2000131")]
	[Serializable]
	public abstract class UnityEvent<T0, T1> : UnityEventBase
	{
		// Token: 0x060007BE RID: 1982 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007BE")]
		[Address(RVA = "0xFA6E80", Offset = "0xFA6280", VA = "0x10FA6E80")]
		[RequiredByNativeCode]
		public UnityEvent()
		{
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007BF")]
		[Address(RVA = "0xFA6EA0", Offset = "0xFA62A0", VA = "0x10FA6EA0", Slot = "6")]
		protected override MethodInfo FindMethod_Impl(string name, object targetObj)
		{
			return null;
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007C0")]
		[Address(RVA = "0xFA6FB0", Offset = "0xFA63B0", VA = "0x10FA6FB0", Slot = "7")]
		internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction)
		{
			return null;
		}

		// Token: 0x04000460 RID: 1120
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000460")]
		private object[] m_InvokeArray;
	}
}
