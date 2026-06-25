using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000C7 RID: 199
	[Token(Token = "0x20000C7")]
	internal class XmlUnspecifiedAttribute : XmlAttribute
	{
		// Token: 0x06000A4D RID: 2637 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A4D")]
		[Address(RVA = "0x67CD60", Offset = "0x67C160", VA = "0x1067CD60")]
		protected internal XmlUnspecifiedAttribute(string prefix, string localName, string namespaceURI, XmlDocument doc)
		{
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x00005A18 File Offset: 0x00003C18
		[Token(Token = "0x170002F5")]
		public override bool Specified
		{
			[Token(Token = "0x6000A4E")]
			[Address(RVA = "0x29FC70", Offset = "0x29F070", VA = "0x1029FC70", Slot = "55")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A4F")]
		[Address(RVA = "0x67CBF0", Offset = "0x67BFF0", VA = "0x1067CBF0", Slot = "31")]
		public override XmlNode CloneNode(bool deep)
		{
			return null;
		}

		// Token: 0x170002F6 RID: 758
		// (set) Token: 0x06000A50 RID: 2640 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002F6")]
		public override string InnerText
		{
			[Token(Token = "0x6000A50")]
			[Address(RVA = "0x67CD70", Offset = "0x67C170", VA = "0x1067CD70", Slot = "39")]
			set
			{
			}
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A51")]
		[Address(RVA = "0x67CD00", Offset = "0x67C100", VA = "0x1067CD00", Slot = "21")]
		public override XmlNode InsertBefore(XmlNode newChild, XmlNode refChild)
		{
			return null;
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A52")]
		[Address(RVA = "0x67CCE0", Offset = "0x67C0E0", VA = "0x1067CCE0", Slot = "22")]
		public override XmlNode InsertAfter(XmlNode newChild, XmlNode refChild)
		{
			return null;
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A53")]
		[Address(RVA = "0x67CD20", Offset = "0x67C120", VA = "0x1067CD20", Slot = "23")]
		public override XmlNode RemoveChild(XmlNode oldChild)
		{
			return null;
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A54")]
		[Address(RVA = "0x67CBD0", Offset = "0x67BFD0", VA = "0x1067CBD0", Slot = "25")]
		public override XmlNode AppendChild(XmlNode newChild)
		{
			return null;
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A55")]
		[Address(RVA = "0x67CD40", Offset = "0x67C140", VA = "0x1067CD40", Slot = "43")]
		public override void WriteTo(XmlWriter w)
		{
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A56")]
		[Address(RVA = "0x366740", Offset = "0x365B40", VA = "0x10366740")]
		internal void SetSpecified(bool f)
		{
		}

		// Token: 0x04000561 RID: 1377
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000561")]
		private bool fSpecified;
	}
}
