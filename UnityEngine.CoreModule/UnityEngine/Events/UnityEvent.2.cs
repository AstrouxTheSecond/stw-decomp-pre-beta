using System;
using System.Reflection;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Events
{
	// Token: 0x0200012F RID: 303
	[Token(Token = "0x200012F")]
	[Serializable]
	public abstract class UnityEvent<T0> : UnityEventBase
	{
		// Token: 0x060007B3 RID: 1971 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007B3")]
		[Address(RVA = "0xFA6E80", Offset = "0xFA6280", VA = "0x10FA6E80")]
		[RequiredByNativeCode]
		public UnityEvent()
		{
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007B4")]
		[Address(RVA = "0xFA57C0", Offset = "0xFA4BC0", VA = "0x10FA57C0")]
		public void AddListener(UnityAction<T0> call)
		{
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007B5")]
		[Address(RVA = "0xFA6E40", Offset = "0xFA6240", VA = "0x10FA6E40")]
		public void RemoveListener(UnityAction<T0> call)
		{
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007B6")]
		[Address(RVA = "0xFA5DB0", Offset = "0xFA51B0", VA = "0x10FA5DB0", Slot = "6")]
		protected override MethodInfo FindMethod_Impl(string name, object targetObj)
		{
			return null;
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007B7")]
		[Address(RVA = "0xFA5E80", Offset = "0xFA5280", VA = "0x10FA5E80", Slot = "7")]
		internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction)
		{
			return null;
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007B8")]
		[Address(RVA = "0xFA5ED0", Offset = "0xFA52D0", VA = "0x10FA5ED0")]
		private static BaseInvokableCall GetDelegate(UnityAction<T0> action)
		{
			return null;
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007B9")]
		[Address(RVA = "0xFA6120", Offset = "0xFA5520", VA = "0x10FA6120")]
		public void Invoke(T0 arg0)
		{
		}

		// Token: 0x0400045F RID: 1119
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400045F")]
		private object[] m_InvokeArray;
	}
}
