using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001E2 RID: 482
	[Token(Token = "0x20001E2")]
	internal class NamespaceListV1Compat : NamespaceList
	{
		// Token: 0x0600124C RID: 4684 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600124C")]
		[Address(RVA = "0x1CA8A0", Offset = "0x1C9CA0", VA = "0x101CA8A0")]
		public NamespaceListV1Compat(string namespaces, string targetNamespace)
		{
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x00008970 File Offset: 0x00006B70
		[Token(Token = "0x600124D")]
		[Address(RVA = "0x1CA810", Offset = "0x1C9C10", VA = "0x101CA810", Slot = "4")]
		public override bool Allows(string ns)
		{
			return default(bool);
		}
	}
}
