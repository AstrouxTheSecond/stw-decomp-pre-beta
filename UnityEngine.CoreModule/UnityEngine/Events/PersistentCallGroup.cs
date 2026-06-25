using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.Events
{
	// Token: 0x02000129 RID: 297
	[Token(Token = "0x2000129")]
	[Serializable]
	internal class PersistentCallGroup
	{
		// Token: 0x0600078E RID: 1934 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600078E")]
		[Address(RVA = "0xA9AC70", Offset = "0xA9A070", VA = "0x10A9AC70")]
		public PersistentCallGroup()
		{
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600078F")]
		[Address(RVA = "0xA9AAB0", Offset = "0xA99EB0", VA = "0x10A9AAB0")]
		public void Initialize(InvokableCallList invokableList, UnityEventBase unityEventBase)
		{
		}

		// Token: 0x04000456 RID: 1110
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000456")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x24B20", Offset = "0x23F20")]
		private List<PersistentCall> m_Calls;
	}
}
