using System;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	internal class ClientHandshake
	{
		// Token: 0x06000011 RID: 17 RVA: 0x00002070 File Offset: 0x00000270
		[Token(Token = "0x6000011")]
		[Address(RVA = "0xFEA090", Offset = "0xFE9490", VA = "0x10FEA090")]
		public bool TryHandshake(Connection conn, Uri uri)
		{
			return default(bool);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public ClientHandshake()
		{
		}
	}
}
