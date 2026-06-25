using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000AC RID: 172
	[Token(Token = "0x20000AC")]
	[UsedByNativeCode]
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class HelpURLAttribute : Attribute
	{
		// Token: 0x060004EC RID: 1260 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004EC")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public HelpURLAttribute(string url)
		{
		}

		// Token: 0x0400036C RID: 876
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400036C")]
		internal readonly string m_Url;
	}
}
