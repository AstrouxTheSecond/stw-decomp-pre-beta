using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	// Token: 0x02000154 RID: 340
	[Token(Token = "0x2000154")]
	internal class XmlTypeMapMemberFlatList : XmlTypeMapMemberExpandable
	{
		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000E99 RID: 3737 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000E9A RID: 3738 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003D2")]
		public ListMap ListMap
		{
			[Token(Token = "0x6000E99")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000E9A")]
			[Address(RVA = "0x1DBE70", Offset = "0x1DB270", VA = "0x101DBE70")]
			set
			{
			}
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E9B")]
		[Address(RVA = "0x392470", Offset = "0x391870", VA = "0x10392470")]
		public XmlTypeMapMemberFlatList()
		{
		}

		// Token: 0x0400077E RID: 1918
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400077E")]
		private ListMap _listMap;
	}
}
