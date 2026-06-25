using System;
using System.Collections.Generic;
using System.Xml;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200008C RID: 140
	[Token(Token = "0x200008C")]
	internal sealed class XmlIgnoreNamespaceReader : XmlNodeReader
	{
		// Token: 0x06000769 RID: 1897 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000769")]
		[Address(RVA = "0xCD2100", Offset = "0xCD1500", VA = "0x10CD2100")]
		internal XmlIgnoreNamespaceReader(XmlDocument xdoc, string[] namespacesToIgnore)
		{
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00004784 File Offset: 0x00002984
		[Token(Token = "0x600076A")]
		[Address(RVA = "0xCD1F50", Offset = "0xCD1350", VA = "0x10CD1F50", Slot = "27")]
		public override bool MoveToFirstAttribute()
		{
			return default(bool);
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0000479C File Offset: 0x0000299C
		[Token(Token = "0x600076B")]
		[Address(RVA = "0xCD2030", Offset = "0xCD1430", VA = "0x10CD2030", Slot = "28")]
		public override bool MoveToNextAttribute()
		{
			return default(bool);
		}

		// Token: 0x040002D0 RID: 720
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002D0")]
		private List<string> _namespacesToIgnore;
	}
}
