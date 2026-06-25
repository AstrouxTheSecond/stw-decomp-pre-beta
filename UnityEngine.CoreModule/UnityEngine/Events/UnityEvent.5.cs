using System;
using System.Reflection;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Events
{
	// Token: 0x02000135 RID: 309
	[Token(Token = "0x2000135")]
	[Serializable]
	public abstract class UnityEvent<T0, T1, T2, T3> : UnityEventBase
	{
		// Token: 0x060007CD RID: 1997 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007CD")]
		[Address(RVA = "0xFA6E80", Offset = "0xFA6280", VA = "0x10FA6E80")]
		[RequiredByNativeCode]
		public UnityEvent()
		{
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007CE")]
		[Address(RVA = "0xFA77B0", Offset = "0xFA6BB0", VA = "0x10FA77B0", Slot = "6")]
		protected override MethodInfo FindMethod_Impl(string name, object targetObj)
		{
			return null;
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007CF")]
		[Address(RVA = "0xFA7980", Offset = "0xFA6D80", VA = "0x10FA7980", Slot = "7")]
		internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction)
		{
			return null;
		}

		// Token: 0x04000462 RID: 1122
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000462")]
		private object[] m_InvokeArray;
	}
}
