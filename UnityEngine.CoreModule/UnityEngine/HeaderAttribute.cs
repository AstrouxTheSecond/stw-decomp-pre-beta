using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000099 RID: 153
	[Token(Token = "0x2000099")]
	[AttributeUsage(AttributeTargets.Field)]
	public class HeaderAttribute : PropertyAttribute
	{
		// Token: 0x060004B9 RID: 1209 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004B9")]
		[Address(RVA = "0x8B5A60", Offset = "0x8B4E60", VA = "0x108B5A60")]
		public HeaderAttribute(string header)
		{
		}

		// Token: 0x04000351 RID: 849
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000351")]
		public readonly string header;
	}
}
