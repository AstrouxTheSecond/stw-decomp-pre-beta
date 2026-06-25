using System;
using System.Reflection;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Events
{
	// Token: 0x0200012D RID: 301
	[Token(Token = "0x200012D")]
	[Serializable]
	public class UnityEvent : UnityEventBase
	{
		// Token: 0x060007A8 RID: 1960 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007A8")]
		[Address(RVA = "0xA9D450", Offset = "0xA9C850", VA = "0x10A9D450")]
		[RequiredByNativeCode]
		public UnityEvent()
		{
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007A9")]
		[Address(RVA = "0xA9CF60", Offset = "0xA9C360", VA = "0x10A9CF60")]
		public void AddListener(UnityAction call)
		{
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007AA")]
		[Address(RVA = "0xA9D2D0", Offset = "0xA9C6D0", VA = "0x10A9D2D0")]
		public void RemoveListener(UnityAction call)
		{
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007AB")]
		[Address(RVA = "0xA9D000", Offset = "0xA9C400", VA = "0x10A9D000", Slot = "6")]
		protected override MethodInfo FindMethod_Impl(string name, object targetObj)
		{
			return null;
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007AC")]
		[Address(RVA = "0xA9D050", Offset = "0xA9C450", VA = "0x10A9D050", Slot = "7")]
		internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction)
		{
			return null;
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007AD")]
		[Address(RVA = "0xA9D0A0", Offset = "0xA9C4A0", VA = "0x10A9D0A0")]
		private static BaseInvokableCall GetDelegate(UnityAction action)
		{
			return null;
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007AE")]
		[Address(RVA = "0xA9D0F0", Offset = "0xA9C4F0", VA = "0x10A9D0F0")]
		public void Invoke()
		{
		}

		// Token: 0x0400045E RID: 1118
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400045E")]
		private object[] m_InvokeArray;
	}
}
