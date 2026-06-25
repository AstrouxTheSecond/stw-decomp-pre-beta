using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000A5 RID: 165
	[Token(Token = "0x20000A5")]
	[RequiredByNativeCode]
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class RequireComponent : Attribute
	{
		// Token: 0x060004E2 RID: 1250 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E2")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public RequireComponent(Type requiredComponent)
		{
		}

		// Token: 0x04000364 RID: 868
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000364")]
		public Type m_Type0;

		// Token: 0x04000365 RID: 869
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000365")]
		public Type m_Type1;

		// Token: 0x04000366 RID: 870
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000366")]
		public Type m_Type2;
	}
}
