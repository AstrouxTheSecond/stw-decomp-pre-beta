using System;
using Cpp2IlInjected;

namespace UnityEngine.Scripting.APIUpdating
{
	// Token: 0x02000139 RID: 313
	[Token(Token = "0x2000139")]
	public class MovedFromAttribute : Attribute
	{
		// Token: 0x060007D3 RID: 2003 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007D3")]
		[Address(RVA = "0xCA09D0", Offset = "0xC9FDD0", VA = "0x10CA09D0")]
		public MovedFromAttribute(string sourceNamespace)
		{
		}

		// Token: 0x0400046B RID: 1131
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400046B")]
		internal MovedFromAttributeData data;
	}
}
