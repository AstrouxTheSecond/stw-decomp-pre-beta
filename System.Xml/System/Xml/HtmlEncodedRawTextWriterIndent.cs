using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x0200003A RID: 58
	[Token(Token = "0x200003A")]
	internal class HtmlEncodedRawTextWriterIndent : HtmlEncodedRawTextWriter
	{
		// Token: 0x060001A3 RID: 419 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001A3")]
		[Address(RVA = "0x656430", Offset = "0x655830", VA = "0x10656430")]
		public HtmlEncodedRawTextWriterIndent(TextWriter writer, XmlWriterSettings settings)
		{
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001A4")]
		[Address(RVA = "0x6563E0", Offset = "0x6557E0", VA = "0x106563E0")]
		public HtmlEncodedRawTextWriterIndent(Stream stream, XmlWriterSettings settings)
		{
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001A5")]
		[Address(RVA = "0x6560A0", Offset = "0x6554A0", VA = "0x106560A0", Slot = "8")]
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001A6")]
		[Address(RVA = "0x656220", Offset = "0x655620", VA = "0x10656220", Slot = "9")]
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001A7")]
		[Address(RVA = "0x655FF0", Offset = "0x6553F0", VA = "0x10655FF0", Slot = "38")]
		internal override void StartElementContent()
		{
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001A8")]
		[Address(RVA = "0x6560D0", Offset = "0x6554D0", VA = "0x106560D0", Slot = "40")]
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001A9")]
		[Address(RVA = "0x6561A0", Offset = "0x6555A0", VA = "0x106561A0", Slot = "12")]
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001AA")]
		[Address(RVA = "0x655F90", Offset = "0x655390", VA = "0x10655F90", Slot = "48")]
		protected override void FlushBuffer()
		{
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001AB")]
		[Address(RVA = "0x655FC0", Offset = "0x6553C0", VA = "0x10655FC0")]
		private void Init(XmlWriterSettings settings)
		{
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001AC")]
		[Address(RVA = "0x656160", Offset = "0x655560", VA = "0x10656160")]
		private void WriteIndent()
		{
		}

		// Token: 0x040001A4 RID: 420
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x40001A4")]
		private int indentLevel;

		// Token: 0x040001A5 RID: 421
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40001A5")]
		private int endBlockPos;

		// Token: 0x040001A6 RID: 422
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x40001A6")]
		private string indentChars;

		// Token: 0x040001A7 RID: 423
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x40001A7")]
		private bool newLineOnAttributes;
	}
}
