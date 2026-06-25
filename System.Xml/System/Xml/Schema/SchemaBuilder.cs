using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001E9 RID: 489
	[Token(Token = "0x20001E9")]
	internal abstract class SchemaBuilder
	{
		// Token: 0x060012AF RID: 4783
		[Token(Token = "0x60012AF")]
		[Address(Slot = "4")]
		internal abstract bool ProcessElement(string prefix, string name, string ns);

		// Token: 0x060012B0 RID: 4784
		[Token(Token = "0x60012B0")]
		[Address(Slot = "5")]
		internal abstract void ProcessAttribute(string prefix, string name, string ns, string value);

		// Token: 0x060012B1 RID: 4785
		[Token(Token = "0x60012B1")]
		[Address(Slot = "6")]
		internal abstract bool IsContentParsed();

		// Token: 0x060012B2 RID: 4786
		[Token(Token = "0x60012B2")]
		[Address(Slot = "7")]
		internal abstract void ProcessMarkup(XmlNode[] markup);

		// Token: 0x060012B3 RID: 4787
		[Token(Token = "0x60012B3")]
		[Address(Slot = "8")]
		internal abstract void ProcessCData(string value);

		// Token: 0x060012B4 RID: 4788
		[Token(Token = "0x60012B4")]
		[Address(Slot = "9")]
		internal abstract void StartChildren();

		// Token: 0x060012B5 RID: 4789
		[Token(Token = "0x60012B5")]
		[Address(Slot = "10")]
		internal abstract void EndChildren();

		// Token: 0x060012B6 RID: 4790 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012B6")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected SchemaBuilder()
		{
		}
	}
}
