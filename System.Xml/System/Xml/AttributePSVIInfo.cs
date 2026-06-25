using System;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000A1 RID: 161
	[Token(Token = "0x20000A1")]
	internal class AttributePSVIInfo
	{
		// Token: 0x06000796 RID: 1942 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000796")]
		[Address(RVA = "0x645BF0", Offset = "0x644FF0", VA = "0x10645BF0")]
		internal AttributePSVIInfo()
		{
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000797")]
		[Address(RVA = "0x645B80", Offset = "0x644F80", VA = "0x10645B80")]
		internal void Reset()
		{
		}

		// Token: 0x04000496 RID: 1174
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000496")]
		internal string localName;

		// Token: 0x04000497 RID: 1175
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000497")]
		internal string namespaceUri;

		// Token: 0x04000498 RID: 1176
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000498")]
		internal object typedAttributeValue;

		// Token: 0x04000499 RID: 1177
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000499")]
		internal XmlSchemaInfo attributeSchemaInfo;
	}
}
