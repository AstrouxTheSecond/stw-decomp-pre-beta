using System;
using System.Reflection;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Events
{
	// Token: 0x02000133 RID: 307
	[Token(Token = "0x2000133")]
	[Serializable]
	public abstract class UnityEvent<T0, T1, T2> : UnityEventBase
	{
		// Token: 0x060007C5 RID: 1989 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007C5")]
		[Address(RVA = "0xFA6E80", Offset = "0xFA6280", VA = "0x10FA6E80")]
		[RequiredByNativeCode]
		public UnityEvent()
		{
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007C6")]
		[Address(RVA = "0xFA7000", Offset = "0xFA6400", VA = "0x10FA7000", Slot = "6")]
		protected override MethodInfo FindMethod_Impl(string name, object targetObj)
		{
			return null;
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007C7")]
		[Address(RVA = "0xFA5E80", Offset = "0xFA5280", VA = "0x10FA5E80", Slot = "7")]
		internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction)
		{
			return null;
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007C8")]
		[Address(RVA = "0xFA7520", Offset = "0xFA6920", VA = "0x10FA7520")]
		public void Invoke(T0 arg0, T1 arg1, T2 arg2)
		{
		}

		// Token: 0x04000461 RID: 1121
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000461")]
		private object[] m_InvokeArray;
	}
}
