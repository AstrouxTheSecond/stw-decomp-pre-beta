using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	// Token: 0x02000400 RID: 1024
	[Token(Token = "0x2000400")]
	internal class TypeLoadExceptionHolder
	{
		// Token: 0x06002153 RID: 8531 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002153")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		internal TypeLoadExceptionHolder(string typeName)
		{
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06002154 RID: 8532 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000489")]
		internal string TypeName
		{
			[Token(Token = "0x6002154")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x040012B6 RID: 4790
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012B6")]
		private string m_typeName;
	}
}
