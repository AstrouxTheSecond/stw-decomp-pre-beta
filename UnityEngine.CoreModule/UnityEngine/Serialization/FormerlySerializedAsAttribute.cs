using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Serialization
{
	// Token: 0x02000136 RID: 310
	[Token(Token = "0x2000136")]
	[RequiredByNativeCode]
	[AttributeUsage(AttributeTargets.Field)]
	public class FormerlySerializedAsAttribute : Attribute
	{
		// Token: 0x060007D0 RID: 2000 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007D0")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public FormerlySerializedAsAttribute(string oldName)
		{
		}

		// Token: 0x04000463 RID: 1123
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000463")]
		private string m_oldName;
	}
}
