using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x02000176 RID: 374
	[Token(Token = "0x2000176")]
	internal class WebRequestPrefixElement
	{
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060007F5 RID: 2037 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000151")]
		public IWebRequestCreate Creator
		{
			[Token(Token = "0x60007F4")]
			[Address(RVA = "0x5589D0", Offset = "0x557DD0", VA = "0x105589D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60007F5")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007F6")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		public WebRequestPrefixElement(string P, IWebRequestCreate C)
		{
		}

		// Token: 0x04000583 RID: 1411
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000583")]
		public string Prefix;

		// Token: 0x04000584 RID: 1412
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000584")]
		internal IWebRequestCreate creator;

		// Token: 0x04000585 RID: 1413
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000585")]
		internal Type creatorType;
	}
}
