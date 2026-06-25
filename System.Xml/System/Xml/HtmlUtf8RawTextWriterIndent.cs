using System;
using System.IO;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x0200003D RID: 61
	[Token(Token = "0x200003D")]
	internal class HtmlUtf8RawTextWriterIndent : HtmlUtf8RawTextWriter
	{
		// Token: 0x060001C5 RID: 453 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001C5")]
		[Address(RVA = "0x3D0FC0", Offset = "0x3D03C0", VA = "0x103D0FC0")]
		public HtmlUtf8RawTextWriterIndent(Stream stream, XmlWriterSettings settings)
		{
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001C6")]
		[Address(RVA = "0x3D0CD0", Offset = "0x3D00D0", VA = "0x103D0CD0", Slot = "8")]
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001C7")]
		[Address(RVA = "0x3D0E40", Offset = "0x3D0240", VA = "0x103D0E40", Slot = "9")]
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001C8")]
		[Address(RVA = "0x3D0C30", Offset = "0x3D0030", VA = "0x103D0C30", Slot = "38")]
		internal override void StartElementContent()
		{
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001C9")]
		[Address(RVA = "0x3D0D00", Offset = "0x3D0100", VA = "0x103D0D00", Slot = "40")]
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001CA")]
		[Address(RVA = "0x3D0DD0", Offset = "0x3D01D0", VA = "0x103D0DD0", Slot = "12")]
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001CB")]
		[Address(RVA = "0x3D0BD0", Offset = "0x3CFFD0", VA = "0x103D0BD0", Slot = "48")]
		protected override void FlushBuffer()
		{
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001CC")]
		[Address(RVA = "0x3D0C00", Offset = "0x3D0000", VA = "0x103D0C00")]
		private void Init(XmlWriterSettings settings)
		{
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001CD")]
		[Address(RVA = "0x3D0D90", Offset = "0x3D0190", VA = "0x103D0D90")]
		private void WriteIndent()
		{
		}

		// Token: 0x040001B3 RID: 435
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x40001B3")]
		private int indentLevel;

		// Token: 0x040001B4 RID: 436
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40001B4")]
		private int endBlockPos;

		// Token: 0x040001B5 RID: 437
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x40001B5")]
		private string indentChars;

		// Token: 0x040001B6 RID: 438
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x40001B6")]
		private bool newLineOnAttributes;
	}
}
