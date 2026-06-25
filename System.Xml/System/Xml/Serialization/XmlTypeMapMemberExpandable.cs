using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	// Token: 0x02000153 RID: 339
	[Token(Token = "0x2000153")]
	internal class XmlTypeMapMemberExpandable : XmlTypeMapMemberElement
	{
		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000E96 RID: 3734 RVA: 0x00007098 File Offset: 0x00005298
		// (set) Token: 0x06000E97 RID: 3735 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003D1")]
		public int FlatArrayIndex
		{
			[Token(Token = "0x6000E96")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000E97")]
			[Address(RVA = "0x1DD470", Offset = "0x1DC870", VA = "0x101DD470")]
			set
			{
			}
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E98")]
		[Address(RVA = "0x392470", Offset = "0x391870", VA = "0x10392470")]
		public XmlTypeMapMemberExpandable()
		{
		}

		// Token: 0x0400077D RID: 1917
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400077D")]
		private int _flatArrayIndex;
	}
}
