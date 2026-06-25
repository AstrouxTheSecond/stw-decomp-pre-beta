using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;

namespace UnityEngine.Events
{
	// Token: 0x0200012A RID: 298
	[Token(Token = "0x200012A")]
	internal class InvokableCallList
	{
		// Token: 0x06000790 RID: 1936 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000790")]
		[Address(RVA = "0xA93F90", Offset = "0xA93390", VA = "0x10A93F90")]
		public void AddPersistentInvokableCall(BaseInvokableCall call)
		{
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000791")]
		[Address(RVA = "0xA93F40", Offset = "0xA93340", VA = "0x10A93F40")]
		public void AddListener(BaseInvokableCall call)
		{
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000792")]
		[Address(RVA = "0xA940C0", Offset = "0xA934C0", VA = "0x10A940C0")]
		public void RemoveListener(object targetObj, MethodInfo method)
		{
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000793")]
		[Address(RVA = "0xA93FE0", Offset = "0xA933E0", VA = "0x10A93FE0")]
		public void ClearPersistent()
		{
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000794")]
		[Address(RVA = "0xA94030", Offset = "0xA93430", VA = "0x10A94030")]
		public List<BaseInvokableCall> PrepareInvoke()
		{
			return null;
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000795")]
		[Address(RVA = "0xA94210", Offset = "0xA93610", VA = "0x10A94210")]
		public InvokableCallList()
		{
		}

		// Token: 0x04000457 RID: 1111
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000457")]
		private readonly List<BaseInvokableCall> m_PersistentCalls;

		// Token: 0x04000458 RID: 1112
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000458")]
		private readonly List<BaseInvokableCall> m_RuntimeCalls;

		// Token: 0x04000459 RID: 1113
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000459")]
		private readonly List<BaseInvokableCall> m_ExecutingCalls;

		// Token: 0x0400045A RID: 1114
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400045A")]
		private bool m_NeedsUpdate;
	}
}
