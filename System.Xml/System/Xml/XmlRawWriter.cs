using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000068 RID: 104
	[Token(Token = "0x2000068")]
	internal abstract class XmlRawWriter : XmlWriter
	{
		// Token: 0x060003AA RID: 938 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003AA")]
		[Address(RVA = "0x1F1490", Offset = "0x1F0890", VA = "0x101F1490", Slot = "5")]
		public override void WriteStartDocument()
		{
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003AB")]
		[Address(RVA = "0x1F1430", Offset = "0x1F0830", VA = "0x101F1430", Slot = "6")]
		public override void WriteStartDocument(bool standalone)
		{
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003AC")]
		[Address(RVA = "0x1F1230", Offset = "0x1F0630", VA = "0x101F1230", Slot = "7")]
		public override void WriteEndDocument()
		{
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003AD")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "8")]
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003AE")]
		[Address(RVA = "0x1F1290", Offset = "0x1F0690", VA = "0x101F1290", Slot = "10")]
		public override void WriteEndElement()
		{
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003AF")]
		[Address(RVA = "0x1F1340", Offset = "0x1F0740", VA = "0x101F1340", Slot = "11")]
		public override void WriteFullEndElement()
		{
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003B0")]
		[Address(RVA = "0x1F10C0", Offset = "0x1F04C0", VA = "0x101F10C0", Slot = "25")]
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B1")]
		[Address(RVA = "0x1F1000", Offset = "0x1F0400", VA = "0x101F1000", Slot = "30")]
		public override string LookupPrefix(string ns)
		{
			return null;
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x00003468 File Offset: 0x00001668
		[Token(Token = "0x170000D6")]
		public override WriteState WriteState
		{
			[Token(Token = "0x60003B2")]
			[Address(RVA = "0x1F15E0", Offset = "0x1F09E0", VA = "0x101F15E0", Slot = "27")]
			get
			{
				return WriteState.Start;
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003B3")]
		[Address(RVA = "0x1F1130", Offset = "0x1F0530", VA = "0x101F1130", Slot = "14")]
		public override void WriteCData(string text)
		{
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003B4")]
		[Address(RVA = "0x1F1150", Offset = "0x1F0550", VA = "0x101F1150", Slot = "18")]
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003B5")]
		[Address(RVA = "0x1F1540", Offset = "0x1F0940", VA = "0x101F1540", Slot = "21")]
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003B6")]
		[Address(RVA = "0x1F1130", Offset = "0x1F0530", VA = "0x101F1130", Slot = "19")]
		public override void WriteWhitespace(string ws)
		{
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003B7")]
		[Address(RVA = "0x1F11D0", Offset = "0x1F05D0", VA = "0x101F11D0", Slot = "22")]
		public override void WriteChars(char[] buffer, int index, int count)
		{
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003B8")]
		[Address(RVA = "0x1F11D0", Offset = "0x1F05D0", VA = "0x101F11D0", Slot = "23")]
		public override void WriteRaw(char[] buffer, int index, int count)
		{
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003B9")]
		[Address(RVA = "0x1F1130", Offset = "0x1F0530", VA = "0x101F1130", Slot = "24")]
		public override void WriteRaw(string data)
		{
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003BA")]
		[Address(RVA = "0x1F1130", Offset = "0x1F0530", VA = "0x101F1130", Slot = "31")]
		public override void WriteValue(string value)
		{
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003BB")]
		[Address(RVA = "0x1F1060", Offset = "0x1F0460", VA = "0x101F1060", Slot = "32")]
		public override void WriteAttributes(XmlReader reader, bool defattr)
		{
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003BC")]
		[Address(RVA = "0x1F13D0", Offset = "0x1F07D0", VA = "0x101F13D0", Slot = "33")]
		public override void WriteNode(XmlReader reader, bool defattr)
		{
		}

		// Token: 0x170000D7 RID: 215
		// (set) Token: 0x060003BD RID: 957 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000D7")]
		internal virtual IXmlNamespaceResolver NamespaceResolver
		{
			[Token(Token = "0x60003BD")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0", Slot = "35")]
			set
			{
			}
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003BE")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "36")]
		internal virtual void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003BF")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "37")]
		internal virtual void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x060003C0 RID: 960
		[Token(Token = "0x60003C0")]
		[Address(Slot = "38")]
		internal abstract void StartElementContent();

		// Token: 0x060003C1 RID: 961 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003C1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "39")]
		internal virtual void OnRootElement(ConformanceLevel conformanceLevel)
		{
		}

		// Token: 0x060003C2 RID: 962
		[Token(Token = "0x60003C2")]
		[Address(Slot = "40")]
		internal abstract void WriteEndElement(string prefix, string localName, string ns);

		// Token: 0x060003C3 RID: 963 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003C3")]
		[Address(RVA = "0x1F13A0", Offset = "0x1F07A0", VA = "0x101F13A0", Slot = "41")]
		internal virtual void WriteFullEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060003C4 RID: 964
		[Token(Token = "0x60003C4")]
		[Address(Slot = "42")]
		internal abstract void WriteNamespaceDeclaration(string prefix, string ns);

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x00003480 File Offset: 0x00001680
		[Token(Token = "0x170000D8")]
		internal virtual bool SupportsNamespaceDeclarationInChunks
		{
			[Token(Token = "0x60003C5")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "43")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003C6")]
		[Address(RVA = "0x1F14F0", Offset = "0x1F08F0", VA = "0x101F14F0", Slot = "44")]
		internal virtual void WriteStartNamespaceDeclaration(string prefix)
		{
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003C7")]
		[Address(RVA = "0x1F12F0", Offset = "0x1F06F0", VA = "0x101F12F0", Slot = "45")]
		internal virtual void WriteEndNamespaceDeclaration()
		{
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003C8")]
		[Address(RVA = "0x1F1200", Offset = "0x1F0600", VA = "0x101F1200", Slot = "46")]
		internal virtual void WriteEndBase64()
		{
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003C9")]
		[Address(RVA = "0x1F0FD0", Offset = "0x1F03D0", VA = "0x101F0FD0", Slot = "47")]
		internal virtual void Close(WriteState currentState)
		{
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003CA")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		protected XmlRawWriter()
		{
		}

		// Token: 0x04000263 RID: 611
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000263")]
		protected XmlRawWriterBase64Encoder base64Encoder;

		// Token: 0x04000264 RID: 612
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000264")]
		protected IXmlNamespaceResolver resolver;
	}
}
