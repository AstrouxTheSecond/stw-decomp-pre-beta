using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000028 RID: 40
	[Token(Token = "0x2000028")]
	internal sealed class XmlSqlBinaryReader : XmlReader, IXmlNamespaceResolver
	{
		// Token: 0x060000DE RID: 222 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000DE")]
		[Address(RVA = "0x1FD9B0", Offset = "0x1FCDB0", VA = "0x101FD9B0")]
		public XmlSqlBinaryReader(Stream stream, byte[] data, int len, string baseUri, bool closeInput, XmlReaderSettings settings)
		{
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004E")]
		public override XmlReaderSettings Settings
		{
			[Token(Token = "0x60000DF")]
			[Address(RVA = "0x1FDF60", Offset = "0x1FD360", VA = "0x101FDF60", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00002880 File Offset: 0x00000A80
		[Token(Token = "0x1700004F")]
		public override XmlNodeType NodeType
		{
			[Token(Token = "0x60000E0")]
			[Address(RVA = "0x1DD430", Offset = "0x1DC830", VA = "0x101DD430", Slot = "6")]
			get
			{
				return XmlNodeType.None;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000050")]
		public override string LocalName
		{
			[Token(Token = "0x60000E1")]
			[Address(RVA = "0x1EC120", Offset = "0x1EB520", VA = "0x101EC120", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000051")]
		public override string NamespaceURI
		{
			[Token(Token = "0x60000E2")]
			[Address(RVA = "0x1AAB40", Offset = "0x1A9F40", VA = "0x101AAB40", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000052")]
		public override string Prefix
		{
			[Token(Token = "0x60000E3")]
			[Address(RVA = "0x1FDED0", Offset = "0x1FD2D0", VA = "0x101FDED0", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000053")]
		public override string Value
		{
			[Token(Token = "0x60000E4")]
			[Address(RVA = "0x1FE1F0", Offset = "0x1FD5F0", VA = "0x101FE1F0", Slot = "11")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00002898 File Offset: 0x00000A98
		[Token(Token = "0x17000054")]
		public override int Depth
		{
			[Token(Token = "0x60000E5")]
			[Address(RVA = "0x1FDDF0", Offset = "0x1FD1F0", VA = "0x101FDDF0", Slot = "12")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000055")]
		public override string BaseURI
		{
			[Token(Token = "0x60000E6")]
			[Address(RVA = "0x1DD420", Offset = "0x1DC820", VA = "0x101DD420", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x000028B0 File Offset: 0x00000AB0
		[Token(Token = "0x17000056")]
		public override bool IsEmptyElement
		{
			[Token(Token = "0x60000E7")]
			[Address(RVA = "0x1FDEB0", Offset = "0x1FD2B0", VA = "0x101FDEB0", Slot = "14")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x000028C8 File Offset: 0x00000AC8
		[Token(Token = "0x17000057")]
		public override XmlSpace XmlSpace
		{
			[Token(Token = "0x60000E8")]
			[Address(RVA = "0x1FE5F0", Offset = "0x1FD9F0", VA = "0x101FE5F0", Slot = "17")]
			get
			{
				return XmlSpace.None;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000058")]
		public override string XmlLang
		{
			[Token(Token = "0x60000E9")]
			[Address(RVA = "0x1FE540", Offset = "0x1FD940", VA = "0x101FE540", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000059")]
		public override Type ValueType
		{
			[Token(Token = "0x60000EA")]
			[Address(RVA = "0x1FE1E0", Offset = "0x1FD5E0", VA = "0x101FE1E0", Slot = "20")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000EB RID: 235 RVA: 0x000028E0 File Offset: 0x00000AE0
		[Token(Token = "0x1700005A")]
		public override int AttributeCount
		{
			[Token(Token = "0x60000EB")]
			[Address(RVA = "0x1FDD90", Offset = "0x1FD190", VA = "0x101FDD90", Slot = "21")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EC")]
		[Address(RVA = "0x1F6D90", Offset = "0x1F6190", VA = "0x101F6D90", Slot = "23")]
		public override string GetAttribute(string name, string ns)
		{
			return null;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000ED")]
		[Address(RVA = "0x1F6C70", Offset = "0x1F6070", VA = "0x101F6C70", Slot = "22")]
		public override string GetAttribute(string name)
		{
			return null;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EE")]
		[Address(RVA = "0x1F6CE0", Offset = "0x1F60E0", VA = "0x101F6CE0", Slot = "24")]
		public override string GetAttribute(int i)
		{
			return null;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000028F8 File Offset: 0x00000AF8
		[Token(Token = "0x60000EF")]
		[Address(RVA = "0x1F8A70", Offset = "0x1F7E70", VA = "0x101F8A70", Slot = "25")]
		public override bool MoveToAttribute(string name)
		{
			return default(bool);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000F0")]
		[Address(RVA = "0x1F8AF0", Offset = "0x1F7EF0", VA = "0x101F8AF0", Slot = "26")]
		public override void MoveToAttribute(int i)
		{
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00002910 File Offset: 0x00000B10
		[Token(Token = "0x60000F1")]
		[Address(RVA = "0x1F8C70", Offset = "0x1F8070", VA = "0x101F8C70", Slot = "27")]
		public override bool MoveToFirstAttribute()
		{
			return default(bool);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00002928 File Offset: 0x00000B28
		[Token(Token = "0x60000F2")]
		[Address(RVA = "0x1F8CE0", Offset = "0x1F80E0", VA = "0x101F8CE0", Slot = "28")]
		public override bool MoveToNextAttribute()
		{
			return default(bool);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00002940 File Offset: 0x00000B40
		[Token(Token = "0x60000F3")]
		[Address(RVA = "0x1F8BA0", Offset = "0x1F7FA0", VA = "0x101F8BA0", Slot = "29")]
		public override bool MoveToElement()
		{
			return default(bool);
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00002958 File Offset: 0x00000B58
		[Token(Token = "0x1700005B")]
		public override bool EOF
		{
			[Token(Token = "0x60000F4")]
			[Address(RVA = "0x1FDEA0", Offset = "0x1FD2A0", VA = "0x101FDEA0", Slot = "32")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00002970 File Offset: 0x00000B70
		[Token(Token = "0x60000F5")]
		[Address(RVA = "0x1F9960", Offset = "0x1F8D60", VA = "0x101F9960", Slot = "30")]
		public override bool ReadAttributeValue()
		{
			return default(bool);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000F6")]
		[Address(RVA = "0x1F5720", Offset = "0x1F4B20", VA = "0x101F5720", Slot = "33")]
		public override void Close()
		{
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005C")]
		public override XmlNameTable NameTable
		{
			[Token(Token = "0x60000F7")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0", Slot = "36")]
			get
			{
				return null;
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F8")]
		[Address(RVA = "0x1F89D0", Offset = "0x1F7DD0", VA = "0x101F89D0", Slot = "37")]
		public override string LookupNamespace(string prefix)
		{
			return null;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000F9")]
		[Address(RVA = "0x1FAD40", Offset = "0x1FA140", VA = "0x101FAD40", Slot = "39")]
		public override void ResolveEntity()
		{
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00002988 File Offset: 0x00000B88
		[Token(Token = "0x1700005D")]
		public override ReadState ReadState
		{
			[Token(Token = "0x60000FA")]
			[Address(RVA = "0x1FDEE0", Offset = "0x1FD2E0", VA = "0x101FDEE0", Slot = "34")]
			get
			{
				return ReadState.Initial;
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000029A0 File Offset: 0x00000BA0
		[Token(Token = "0x60000FB")]
		[Address(RVA = "0x1FA830", Offset = "0x1F9C30", VA = "0x101FA830", Slot = "31")]
		public override bool Read()
		{
			return default(bool);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FC")]
		[Address(RVA = "0x1FBC60", Offset = "0x1FB060", VA = "0x101FBC60", Slot = "53")]
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return null;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FD")]
		[Address(RVA = "0x1FBF60", Offset = "0x1FB360", VA = "0x101FBF60", Slot = "55")]
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return null;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000FE")]
		[Address(RVA = "0x1FD6E0", Offset = "0x1FCAE0", VA = "0x101FD6E0")]
		private void VerifyVersion(int requiredVersion, BinXmlToken token)
		{
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000FF")]
		[Address(RVA = "0x1F4E40", Offset = "0x1F4240", VA = "0x101F4E40")]
		private void AddInitNamespace(string prefix, string uri)
		{
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000100")]
		[Address(RVA = "0x1F4F10", Offset = "0x1F4310", VA = "0x101F4F10")]
		private void AddName()
		{
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000101")]
		[Address(RVA = "0x1F5040", Offset = "0x1F4440", VA = "0x101F5040")]
		private void AddQName()
		{
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000102")]
		[Address(RVA = "0x1F8D70", Offset = "0x1F8170", VA = "0x101F8D70")]
		private void NameFlush()
		{
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000103")]
		[Address(RVA = "0x1FBBE0", Offset = "0x1FAFE0", VA = "0x101FBBE0")]
		private void SkipExtn()
		{
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000029B8 File Offset: 0x00000BB8
		[Token(Token = "0x6000104")]
		[Address(RVA = "0x1FA6C0", Offset = "0x1F9AC0", VA = "0x101FA6C0")]
		private int ReadQNameRef()
		{
			return 0;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x000029D0 File Offset: 0x00000BD0
		[Token(Token = "0x6000105")]
		[Address(RVA = "0x1FA630", Offset = "0x1F9A30", VA = "0x101FA630")]
		private int ReadNameRef()
		{
			return 0;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000029E8 File Offset: 0x00000BE8
		[Token(Token = "0x6000106")]
		[Address(RVA = "0x1F57B0", Offset = "0x1F4BB0", VA = "0x101F57B0")]
		private bool FillAllowEOF()
		{
			return default(bool);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000107")]
		[Address(RVA = "0x1F59B0", Offset = "0x1F4DB0", VA = "0x101F59B0")]
		private void Fill_(int require)
		{
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000108")]
		[Address(RVA = "0x1F5A30", Offset = "0x1F4E30", VA = "0x101F5A30")]
		private void Fill(int require)
		{
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00002A00 File Offset: 0x00000C00
		[Token(Token = "0x6000109")]
		[Address(RVA = "0x1F9B00", Offset = "0x1F8F00", VA = "0x101F9B00")]
		private byte ReadByte()
		{
			return 0;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00002A18 File Offset: 0x00000C18
		[Token(Token = "0x600010A")]
		[Address(RVA = "0x1FA7B0", Offset = "0x1F9BB0", VA = "0x101FA7B0")]
		private ushort ReadUShort()
		{
			return 0;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00002A30 File Offset: 0x00000C30
		[Token(Token = "0x600010B")]
		[Address(RVA = "0x1F92F0", Offset = "0x1F86F0", VA = "0x101F92F0")]
		private int ParseMB32()
		{
			return 0;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00002A48 File Offset: 0x00000C48
		[Token(Token = "0x600010C")]
		[Address(RVA = "0x1F91D0", Offset = "0x1F85D0", VA = "0x101F91D0")]
		private int ParseMB32_(byte b)
		{
			return 0;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00002A60 File Offset: 0x00000C60
		[Token(Token = "0x600010D")]
		[Address(RVA = "0x1F9350", Offset = "0x1F8750", VA = "0x101F9350")]
		private int ParseMB32(int pos)
		{
			return 0;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00002A78 File Offset: 0x00000C78
		[Token(Token = "0x600010E")]
		[Address(RVA = "0x1F92F0", Offset = "0x1F86F0", VA = "0x101F92F0")]
		private int ParseMB64()
		{
			return 0;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00002A90 File Offset: 0x00000C90
		[Token(Token = "0x600010F")]
		[Address(RVA = "0x1F9560", Offset = "0x1F8960", VA = "0x101F9560")]
		private BinXmlToken PeekToken()
		{
			return BinXmlToken.Error;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00002AA8 File Offset: 0x00000CA8
		[Token(Token = "0x6000110")]
		[Address(RVA = "0x1FA750", Offset = "0x1F9B50", VA = "0x101FA750")]
		private BinXmlToken ReadToken()
		{
			return BinXmlToken.Error;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00002AC0 File Offset: 0x00000CC0
		[Token(Token = "0x6000111")]
		[Address(RVA = "0x1F8E30", Offset = "0x1F8230", VA = "0x101F8E30")]
		private BinXmlToken NextToken2(BinXmlToken token)
		{
			return BinXmlToken.Error;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00002AD8 File Offset: 0x00000CD8
		[Token(Token = "0x6000112")]
		[Address(RVA = "0x1F8DC0", Offset = "0x1F81C0", VA = "0x101F8DC0")]
		private BinXmlToken NextToken1()
		{
			return BinXmlToken.Error;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00002AF0 File Offset: 0x00000CF0
		[Token(Token = "0x6000113")]
		[Address(RVA = "0x1F9120", Offset = "0x1F8520", VA = "0x101F9120")]
		private BinXmlToken NextToken()
		{
			return BinXmlToken.Error;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00002B08 File Offset: 0x00000D08
		[Token(Token = "0x6000114")]
		[Address(RVA = "0x1F9540", Offset = "0x1F8940", VA = "0x101F9540")]
		private BinXmlToken PeekNextToken()
		{
			return BinXmlToken.Error;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00002B20 File Offset: 0x00000D20
		[Token(Token = "0x6000115")]
		[Address(RVA = "0x1FAA60", Offset = "0x1F9E60", VA = "0x101FAA60")]
		private BinXmlToken RescanNextToken()
		{
			return BinXmlToken.Error;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000116")]
		[Address(RVA = "0x1F9470", Offset = "0x1F8870", VA = "0x101F9470")]
		private string ParseText()
		{
			return null;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00002B38 File Offset: 0x00000D38
		[Token(Token = "0x6000117")]
		[Address(RVA = "0x1FB9D0", Offset = "0x1FADD0", VA = "0x101FB9D0")]
		private int ScanText(out int start)
		{
			return 0;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000118")]
		[Address(RVA = "0x1F73F0", Offset = "0x1F67F0", VA = "0x101F73F0")]
		private string GetString(int pos, int cch)
		{
			return null;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000119")]
		[Address(RVA = "0x1F73B0", Offset = "0x1F67B0", VA = "0x101F73B0")]
		private string GetStringAligned(byte[] data, int offset, int cch)
		{
			return null;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011A")]
		[Address(RVA = "0x1F6AF0", Offset = "0x1F5EF0", VA = "0x101F6AF0")]
		private string GetAttributeText(int i)
		{
			return null;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00002B50 File Offset: 0x00000D50
		[Token(Token = "0x600011B")]
		[Address(RVA = "0x1F8850", Offset = "0x1F7C50", VA = "0x101F8850")]
		private int LocateAttribute(string name, string ns)
		{
			return 0;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00002B68 File Offset: 0x00000D68
		[Token(Token = "0x600011C")]
		[Address(RVA = "0x1F88E0", Offset = "0x1F7CE0", VA = "0x101F88E0")]
		private int LocateAttribute(string name)
		{
			return 0;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600011D")]
		[Address(RVA = "0x1F9650", Offset = "0x1F8A50", VA = "0x101F9650")]
		private void PositionOnAttribute(int i)
		{
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600011E")]
		[Address(RVA = "0x1F7780", Offset = "0x1F6B80", VA = "0x101F7780")]
		private void GrowElements()
		{
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600011F")]
		[Address(RVA = "0x1F7710", Offset = "0x1F6B10", VA = "0x101F7710")]
		private void GrowAttributes()
		{
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000120")]
		[Address(RVA = "0x1F5700", Offset = "0x1F4B00", VA = "0x101F5700")]
		private void ClearAttributes()
		{
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000121")]
		[Address(RVA = "0x1F9720", Offset = "0x1F8B20", VA = "0x101F9720")]
		private void PushNamespace(string prefix, string ns, bool implied)
		{
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000122")]
		[Address(RVA = "0x1F95C0", Offset = "0x1F89C0", VA = "0x101F95C0")]
		private void PopNamespaces(XmlSqlBinaryReader.NamespaceDecl firstInScopeChain)
		{
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000123")]
		[Address(RVA = "0x1F5C60", Offset = "0x1F5060", VA = "0x101F5C60")]
		private void GenerateImpliedXmlnsAttrs()
		{
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00002B80 File Offset: 0x00000D80
		[Token(Token = "0x6000124")]
		[Address(RVA = "0x1FA270", Offset = "0x1F9670", VA = "0x101FA270")]
		private bool ReadInit(bool skipXmlDecl)
		{
			return default(bool);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000125")]
		[Address(RVA = "0x1FAD90", Offset = "0x1FA190", VA = "0x101FAD90")]
		private void ScanAttributes()
		{
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000126")]
		[Address(RVA = "0x1FBAB0", Offset = "0x1FAEB0", VA = "0x101FBAB0")]
		private void SimpleCheckForDuplicateAttributes()
		{
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000127")]
		[Address(RVA = "0x1F7800", Offset = "0x1F6C00", VA = "0x101F7800")]
		private void HashCheckForDuplicateAttributes()
		{
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000128")]
		[Address(RVA = "0x1FD730", Offset = "0x1FCB30", VA = "0x101FD730")]
		private string XmlDeclValue()
		{
			return null;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000129")]
		[Address(RVA = "0x1F5290", Offset = "0x1F4690", VA = "0x101F5290")]
		private string CDATAValue()
		{
			return null;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600012A")]
		[Address(RVA = "0x1F5AB0", Offset = "0x1F4EB0", VA = "0x101F5AB0")]
		private void FinishCDATA()
		{
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600012B")]
		[Address(RVA = "0x1F5B80", Offset = "0x1F4F80", VA = "0x101F5B80")]
		private void FinishEndElement()
		{
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00002B98 File Offset: 0x00000D98
		[Token(Token = "0x600012C")]
		[Address(RVA = "0x1F9B50", Offset = "0x1F8F50", VA = "0x101F9B50")]
		private bool ReadDoc()
		{
			return default(bool);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600012D")]
		[Address(RVA = "0x1F7AE0", Offset = "0x1F6EE0", VA = "0x101F7AE0")]
		private void ImplReadData(BinXmlToken tokenType)
		{
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600012E")]
		[Address(RVA = "0x1F7EB0", Offset = "0x1F72B0", VA = "0x101F7EB0")]
		private void ImplReadElement()
		{
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600012F")]
		[Address(RVA = "0x1F82A0", Offset = "0x1F76A0", VA = "0x101F82A0")]
		private void ImplReadEndElement()
		{
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000130")]
		[Address(RVA = "0x1F7C20", Offset = "0x1F7020", VA = "0x101F7C20")]
		private void ImplReadDoctype()
		{
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000131")]
		[Address(RVA = "0x1F8430", Offset = "0x1F7830", VA = "0x101F8430")]
		private void ImplReadPI()
		{
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000132")]
		[Address(RVA = "0x1F7AB0", Offset = "0x1F6EB0", VA = "0x101F7AB0")]
		private void ImplReadComment()
		{
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000133")]
		[Address(RVA = "0x1F7A70", Offset = "0x1F6E70", VA = "0x101F7A70")]
		private void ImplReadCDATA()
		{
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000134")]
		[Address(RVA = "0x1F83A0", Offset = "0x1F77A0", VA = "0x101F83A0")]
		private void ImplReadNest()
		{
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000135")]
		[Address(RVA = "0x1F8370", Offset = "0x1F7770", VA = "0x101F8370")]
		private void ImplReadEndNest()
		{
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000136")]
		[Address(RVA = "0x1F8490", Offset = "0x1F7890", VA = "0x101F8490")]
		private void ImplReadXmlText()
		{
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000137")]
		[Address(RVA = "0x1FC2C0", Offset = "0x1FB6C0", VA = "0x101FC2C0")]
		private void UpdateFromTextReader()
		{
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00002BB0 File Offset: 0x00000DB0
		[Token(Token = "0x6000138")]
		[Address(RVA = "0x1FC2A0", Offset = "0x1FB6A0", VA = "0x101FC2A0")]
		private bool UpdateFromTextReader(bool needUpdate)
		{
			return default(bool);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000139")]
		[Address(RVA = "0x1F53D0", Offset = "0x1F47D0", VA = "0x101F53D0")]
		private void CheckAllowContent()
		{
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600013A")]
		[Address(RVA = "0x1F5DD0", Offset = "0x1F51D0", VA = "0x101F5DD0")]
		private void GenerateTokenTypeMap()
		{
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600013B")]
		[Address(RVA = "0x1F7530", Offset = "0x1F6930", VA = "0x101F7530")]
		private Type GetValueType(BinXmlToken token)
		{
			return null;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600013C")]
		[Address(RVA = "0x1F9940", Offset = "0x1F8D40", VA = "0x101F9940")]
		private void ReScanOverValue(BinXmlToken token)
		{
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00002BC8 File Offset: 0x00000DC8
		[Token(Token = "0x600013D")]
		[Address(RVA = "0x1FB830", Offset = "0x1FAC30", VA = "0x101FB830")]
		private XmlNodeType ScanOverValue(BinXmlToken token, bool attr, bool checkChars)
		{
			return XmlNodeType.None;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00002BE0 File Offset: 0x00000DE0
		[Token(Token = "0x600013E")]
		[Address(RVA = "0x1FB2E0", Offset = "0x1FA6E0", VA = "0x101FB2E0")]
		private XmlNodeType ScanOverAnyValue(BinXmlToken token, bool attr, bool checkChars)
		{
			return XmlNodeType.None;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00002BF8 File Offset: 0x00000DF8
		[Token(Token = "0x600013F")]
		[Address(RVA = "0x1F54C0", Offset = "0x1F48C0", VA = "0x101F54C0")]
		private XmlNodeType CheckText(bool attr)
		{
			return XmlNodeType.None;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00002C10 File Offset: 0x00000E10
		[Token(Token = "0x6000140")]
		[Address(RVA = "0x1F5430", Offset = "0x1F4830", VA = "0x101F5430")]
		private XmlNodeType CheckTextIsWS()
		{
			return XmlNodeType.None;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000141")]
		[Address(RVA = "0x1F56A0", Offset = "0x1F4AA0", VA = "0x101F56A0")]
		private void CheckValueTokenBounds()
		{
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00002C28 File Offset: 0x00000E28
		[Token(Token = "0x6000142")]
		[Address(RVA = "0x1F7600", Offset = "0x1F6A00", VA = "0x101F7600")]
		private int GetXsdKatmaiTokenLength(BinXmlToken token)
		{
			return 0;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00002C40 File Offset: 0x00000E40
		[Token(Token = "0x6000143")]
		[Address(RVA = "0x1FD820", Offset = "0x1FCC20", VA = "0x101FD820")]
		private int XsdKatmaiTimeScaleToValueLength(byte scale)
		{
			return 0;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00002C58 File Offset: 0x00000E58
		[Token(Token = "0x6000144")]
		[Address(RVA = "0x1FCB00", Offset = "0x1FBF00", VA = "0x101FCB00")]
		private long ValueAsLong()
		{
			return 0L;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00002C70 File Offset: 0x00000E70
		[Token(Token = "0x6000145")]
		[Address(RVA = "0x1FD670", Offset = "0x1FCA70", VA = "0x101FD670")]
		private ulong ValueAsULong()
		{
			return 0UL;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00002C88 File Offset: 0x00000E88
		[Token(Token = "0x6000146")]
		[Address(RVA = "0x1FC6C0", Offset = "0x1FBAC0", VA = "0x101FC6C0")]
		private decimal ValueAsDecimal()
		{
			return 0m;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00002CA0 File Offset: 0x00000EA0
		[Token(Token = "0x6000147")]
		[Address(RVA = "0x1FC940", Offset = "0x1FBD40", VA = "0x101FC940")]
		private double ValueAsDouble()
		{
			return 0.0;
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000148")]
		[Address(RVA = "0x1FC360", Offset = "0x1FB760", VA = "0x101FC360")]
		private string ValueAsDateTimeString()
		{
			return null;
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000149")]
		[Address(RVA = "0x1FCEF0", Offset = "0x1FC2F0", VA = "0x101FCEF0")]
		private string ValueAsString(BinXmlToken token)
		{
			return null;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00002CB8 File Offset: 0x00000EB8
		[Token(Token = "0x600014A")]
		[Address(RVA = "0x1F7080", Offset = "0x1F6480", VA = "0x101F7080")]
		private short GetInt16(int pos)
		{
			return 0;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00002CD0 File Offset: 0x00000ED0
		[Token(Token = "0x600014B")]
		[Address(RVA = "0x1F7080", Offset = "0x1F6480", VA = "0x101F7080")]
		private ushort GetUInt16(int pos)
		{
			return 0;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00002CE8 File Offset: 0x00000EE8
		[Token(Token = "0x600014C")]
		[Address(RVA = "0x1F70E0", Offset = "0x1F64E0", VA = "0x101F70E0")]
		private int GetInt32(int pos)
		{
			return 0;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00002D00 File Offset: 0x00000F00
		[Token(Token = "0x600014D")]
		[Address(RVA = "0x1F70E0", Offset = "0x1F64E0", VA = "0x101F70E0")]
		private uint GetUInt32(int pos)
		{
			return 0U;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00002D18 File Offset: 0x00000F18
		[Token(Token = "0x600014E")]
		[Address(RVA = "0x1F7180", Offset = "0x1F6580", VA = "0x101F7180")]
		private long GetInt64(int pos)
		{
			return 0L;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00002D30 File Offset: 0x00000F30
		[Token(Token = "0x600014F")]
		[Address(RVA = "0x1F7180", Offset = "0x1F6580", VA = "0x101F7180")]
		private ulong GetUInt64(int pos)
		{
			return 0UL;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00002D48 File Offset: 0x00000F48
		[Token(Token = "0x6000150")]
		[Address(RVA = "0x1F7310", Offset = "0x1F6710", VA = "0x101F7310")]
		private float GetSingle(int offset)
		{
			return 0f;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00002D60 File Offset: 0x00000F60
		[Token(Token = "0x6000151")]
		[Address(RVA = "0x1F6EE0", Offset = "0x1F62E0", VA = "0x101F6EE0")]
		private double GetDouble(int offset)
		{
			return 0.0;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000152")]
		[Address(RVA = "0x1FC0E0", Offset = "0x1FB4E0", VA = "0x101FC0E0")]
		private Exception ThrowUnexpectedToken(BinXmlToken token)
		{
			return null;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000153")]
		[Address(RVA = "0x1FC250", Offset = "0x1FB650", VA = "0x101FC250")]
		private Exception ThrowXmlException(string res)
		{
			return null;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000154")]
		[Address(RVA = "0x1FC160", Offset = "0x1FB560", VA = "0x101FC160")]
		private Exception ThrowXmlException(string res, string arg1, string arg2)
		{
			return null;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000155")]
		[Address(RVA = "0x1FC080", Offset = "0x1FB480", VA = "0x101FC080")]
		private Exception ThrowNotSupported(string res)
		{
			return null;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000156")]
		[Address(RVA = "0x1FD8D0", Offset = "0x1FCCD0", VA = "0x101FD8D0")]
		static XmlSqlBinaryReader()
		{
		}

		// Token: 0x04000121 RID: 289
		[Token(Token = "0x4000121")]
		internal static readonly Type TypeOfObject;

		// Token: 0x04000122 RID: 290
		[Token(Token = "0x4000122")]
		internal static readonly Type TypeOfString;

		// Token: 0x04000123 RID: 291
		[Token(Token = "0x4000123")]
		private static Type[] TokenTypeMap;

		// Token: 0x04000124 RID: 292
		[Token(Token = "0x4000124")]
		private static byte[] XsdKatmaiTimeScaleToValueLengthMap;

		// Token: 0x04000125 RID: 293
		[Token(Token = "0x4000125")]
		private static ReadState[] ScanState2ReadState;

		// Token: 0x04000126 RID: 294
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000126")]
		private Stream inStrm;

		// Token: 0x04000127 RID: 295
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000127")]
		private byte[] data;

		// Token: 0x04000128 RID: 296
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000128")]
		private int pos;

		// Token: 0x04000129 RID: 297
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000129")]
		private int mark;

		// Token: 0x0400012A RID: 298
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400012A")]
		private int end;

		// Token: 0x0400012B RID: 299
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400012B")]
		private long offset;

		// Token: 0x0400012C RID: 300
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400012C")]
		private bool eof;

		// Token: 0x0400012D RID: 301
		[FieldOffset(Offset = "0x29")]
		[Token(Token = "0x400012D")]
		private bool sniffed;

		// Token: 0x0400012E RID: 302
		[FieldOffset(Offset = "0x2A")]
		[Token(Token = "0x400012E")]
		private bool isEmpty;

		// Token: 0x0400012F RID: 303
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400012F")]
		private int docState;

		// Token: 0x04000130 RID: 304
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000130")]
		private XmlSqlBinaryReader.SymbolTables symbolTables;

		// Token: 0x04000131 RID: 305
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000131")]
		private XmlNameTable xnt;

		// Token: 0x04000132 RID: 306
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000132")]
		private bool xntFromSettings;

		// Token: 0x04000133 RID: 307
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000133")]
		private string xml;

		// Token: 0x04000134 RID: 308
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000134")]
		private string xmlns;

		// Token: 0x04000135 RID: 309
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000135")]
		private string nsxmlns;

		// Token: 0x04000136 RID: 310
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000136")]
		private string baseUri;

		// Token: 0x04000137 RID: 311
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000137")]
		private XmlSqlBinaryReader.ScanState state;

		// Token: 0x04000138 RID: 312
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000138")]
		private XmlNodeType nodetype;

		// Token: 0x04000139 RID: 313
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000139")]
		private BinXmlToken token;

		// Token: 0x0400013A RID: 314
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400013A")]
		private int attrIndex;

		// Token: 0x0400013B RID: 315
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400013B")]
		private XmlSqlBinaryReader.QName qnameOther;

		// Token: 0x0400013C RID: 316
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x400013C")]
		private XmlSqlBinaryReader.QName qnameElement;

		// Token: 0x0400013D RID: 317
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x400013D")]
		private XmlNodeType parentNodeType;

		// Token: 0x0400013E RID: 318
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x400013E")]
		private XmlSqlBinaryReader.ElemInfo[] elementStack;

		// Token: 0x0400013F RID: 319
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x400013F")]
		private int elemDepth;

		// Token: 0x04000140 RID: 320
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000140")]
		private XmlSqlBinaryReader.AttrInfo[] attributes;

		// Token: 0x04000141 RID: 321
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000141")]
		private int[] attrHashTbl;

		// Token: 0x04000142 RID: 322
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000142")]
		private int attrCount;

		// Token: 0x04000143 RID: 323
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000143")]
		private int posAfterAttrs;

		// Token: 0x04000144 RID: 324
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x4000144")]
		private bool xmlspacePreserve;

		// Token: 0x04000145 RID: 325
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000145")]
		private int tokLen;

		// Token: 0x04000146 RID: 326
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x4000146")]
		private int tokDataPos;

		// Token: 0x04000147 RID: 327
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000147")]
		private bool hasTypedValue;

		// Token: 0x04000148 RID: 328
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x4000148")]
		private Type valueType;

		// Token: 0x04000149 RID: 329
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000149")]
		private string stringValue;

		// Token: 0x0400014A RID: 330
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x400014A")]
		private Dictionary<string, XmlSqlBinaryReader.NamespaceDecl> namespaces;

		// Token: 0x0400014B RID: 331
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x400014B")]
		private XmlSqlBinaryReader.NestedBinXml prevNameInfo;

		// Token: 0x0400014C RID: 332
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x400014C")]
		private XmlReader textXmlReader;

		// Token: 0x0400014D RID: 333
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x400014D")]
		private bool closeInput;

		// Token: 0x0400014E RID: 334
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400014E")]
		private bool checkCharacters;

		// Token: 0x0400014F RID: 335
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400014F")]
		private bool ignoreWhitespace;

		// Token: 0x04000150 RID: 336
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000150")]
		private bool ignorePIs;

		// Token: 0x04000151 RID: 337
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000151")]
		private bool ignoreComments;

		// Token: 0x04000152 RID: 338
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x4000152")]
		private DtdProcessing dtdProcessing;

		// Token: 0x04000153 RID: 339
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x4000153")]
		private SecureStringHasher hasher;

		// Token: 0x04000154 RID: 340
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x4000154")]
		private XmlCharType xmlCharType;

		// Token: 0x04000155 RID: 341
		[FieldOffset(Offset = "0xD4")]
		[Token(Token = "0x4000155")]
		private Encoding unicode;

		// Token: 0x04000156 RID: 342
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x4000156")]
		private byte version;

		// Token: 0x02000029 RID: 41
		[Token(Token = "0x2000029")]
		private enum ScanState
		{
			// Token: 0x04000158 RID: 344
			[Token(Token = "0x4000158")]
			Doc,
			// Token: 0x04000159 RID: 345
			[Token(Token = "0x4000159")]
			XmlText,
			// Token: 0x0400015A RID: 346
			[Token(Token = "0x400015A")]
			Attr,
			// Token: 0x0400015B RID: 347
			[Token(Token = "0x400015B")]
			AttrVal,
			// Token: 0x0400015C RID: 348
			[Token(Token = "0x400015C")]
			AttrValPseudoValue,
			// Token: 0x0400015D RID: 349
			[Token(Token = "0x400015D")]
			Init,
			// Token: 0x0400015E RID: 350
			[Token(Token = "0x400015E")]
			Error,
			// Token: 0x0400015F RID: 351
			[Token(Token = "0x400015F")]
			EOF,
			// Token: 0x04000160 RID: 352
			[Token(Token = "0x4000160")]
			Closed
		}

		// Token: 0x0200002A RID: 42
		[Token(Token = "0x200002A")]
		internal struct QName
		{
			// Token: 0x06000157 RID: 343 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000157")]
			[Address(RVA = "0x1ECBE0", Offset = "0x1EBFE0", VA = "0x101ECBE0")]
			public QName(string prefix, string lname, string nsUri)
			{
			}

			// Token: 0x06000158 RID: 344 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000158")]
			[Address(RVA = "0x1ECBE0", Offset = "0x1EBFE0", VA = "0x101ECBE0")]
			public void Set(string prefix, string lname, string nsUri)
			{
			}

			// Token: 0x06000159 RID: 345 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000159")]
			[Address(RVA = "0x1ECA20", Offset = "0x1EBE20", VA = "0x101ECA20")]
			public void Clear()
			{
			}

			// Token: 0x0600015A RID: 346 RVA: 0x00002D78 File Offset: 0x00000F78
			[Token(Token = "0x600015A")]
			[Address(RVA = "0x1EC210", Offset = "0x1EB610", VA = "0x101EC210")]
			public bool MatchNs(string lname, string nsUri)
			{
				return default(bool);
			}

			// Token: 0x0600015B RID: 347 RVA: 0x00002D90 File Offset: 0x00000F90
			[Token(Token = "0x600015B")]
			[Address(RVA = "0x1ECBB0", Offset = "0x1EBFB0", VA = "0x101ECBB0")]
			public bool MatchPrefix(string prefix, string lname)
			{
				return default(bool);
			}

			// Token: 0x0600015C RID: 348 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600015C")]
			[Address(RVA = "0x1EC930", Offset = "0x1EBD30", VA = "0x101EC930")]
			public void CheckPrefixNS(string prefix, string namespaceUri)
			{
			}

			// Token: 0x0600015D RID: 349 RVA: 0x00002DA8 File Offset: 0x00000FA8
			[Token(Token = "0x600015D")]
			[Address(RVA = "0x1ECB20", Offset = "0x1EBF20", VA = "0x101ECB20", Slot = "2")]
			public override int GetHashCode()
			{
				return 0;
			}

			// Token: 0x0600015E RID: 350 RVA: 0x00002DC0 File Offset: 0x00000FC0
			[Token(Token = "0x600015E")]
			[Address(RVA = "0x1ECB70", Offset = "0x1EBF70", VA = "0x101ECB70")]
			public int GetNSHashCode(SecureStringHasher hasher)
			{
				return 0;
			}

			// Token: 0x0600015F RID: 351 RVA: 0x00002DD8 File Offset: 0x00000FD8
			[Token(Token = "0x600015F")]
			[Address(RVA = "0x1ECA60", Offset = "0x1EBE60", VA = "0x101ECA60", Slot = "0")]
			public override bool Equals(object other)
			{
				return default(bool);
			}

			// Token: 0x06000160 RID: 352 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000160")]
			[Address(RVA = "0x1ECC00", Offset = "0x1EC000", VA = "0x101ECC00", Slot = "3")]
			public override string ToString()
			{
				return null;
			}

			// Token: 0x06000161 RID: 353 RVA: 0x00002DF0 File Offset: 0x00000FF0
			[Token(Token = "0x6000161")]
			[Address(RVA = "0x1ECC50", Offset = "0x1EC050", VA = "0x101ECC50")]
			public static bool operator ==(XmlSqlBinaryReader.QName a, XmlSqlBinaryReader.QName b)
			{
				return default(bool);
			}

			// Token: 0x04000161 RID: 353
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000161")]
			public string prefix;

			// Token: 0x04000162 RID: 354
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000162")]
			public string localname;

			// Token: 0x04000163 RID: 355
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000163")]
			public string namespaceUri;
		}

		// Token: 0x0200002B RID: 43
		[Token(Token = "0x200002B")]
		private struct ElemInfo
		{
			// Token: 0x06000162 RID: 354 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000162")]
			[Address(RVA = "0x1EC340", Offset = "0x1EB740", VA = "0x101EC340")]
			public void Set(XmlSqlBinaryReader.QName name, bool xmlspacePreserve)
			{
			}

			// Token: 0x06000163 RID: 355 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000163")]
			[Address(RVA = "0x1EC320", Offset = "0x1EB720", VA = "0x101EC320")]
			public XmlSqlBinaryReader.NamespaceDecl Clear()
			{
				return null;
			}

			// Token: 0x04000164 RID: 356
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000164")]
			public XmlSqlBinaryReader.QName name;

			// Token: 0x04000165 RID: 357
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000165")]
			public string xmlLang;

			// Token: 0x04000166 RID: 358
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000166")]
			public XmlSpace xmlSpace;

			// Token: 0x04000167 RID: 359
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000167")]
			public bool xmlspacePreserve;

			// Token: 0x04000168 RID: 360
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000168")]
			public XmlSqlBinaryReader.NamespaceDecl nsdecls;
		}

		// Token: 0x0200002C RID: 44
		[Token(Token = "0x200002C")]
		private struct AttrInfo
		{
			// Token: 0x06000164 RID: 356 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000164")]
			[Address(RVA = "0x1EC250", Offset = "0x1EB650", VA = "0x101EC250")]
			public void Set(XmlSqlBinaryReader.QName n, string v)
			{
			}

			// Token: 0x06000165 RID: 357 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000165")]
			[Address(RVA = "0x1EC290", Offset = "0x1EB690", VA = "0x101EC290")]
			public void Set(XmlSqlBinaryReader.QName n, int pos)
			{
			}

			// Token: 0x06000166 RID: 358 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000166")]
			[Address(RVA = "0x1EC1B0", Offset = "0x1EB5B0", VA = "0x101EC1B0")]
			public void GetLocalnameAndNamespaceUri(out string localname, out string namespaceUri)
			{
			}

			// Token: 0x06000167 RID: 359 RVA: 0x00002E08 File Offset: 0x00001008
			[Token(Token = "0x6000167")]
			[Address(RVA = "0x1EC160", Offset = "0x1EB560", VA = "0x101EC160")]
			public int GetLocalnameAndNamespaceUriAndHash(SecureStringHasher hasher, out string localname, out string namespaceUri)
			{
				return 0;
			}

			// Token: 0x06000168 RID: 360 RVA: 0x00002E20 File Offset: 0x00001020
			[Token(Token = "0x6000168")]
			[Address(RVA = "0x1EC210", Offset = "0x1EB610", VA = "0x101EC210")]
			public bool MatchNS(string localname, string namespaceUri)
			{
				return default(bool);
			}

			// Token: 0x06000169 RID: 361 RVA: 0x00002E38 File Offset: 0x00001038
			[Token(Token = "0x6000169")]
			[Address(RVA = "0x1EC1D0", Offset = "0x1EB5D0", VA = "0x101EC1D0")]
			public bool MatchHashNS(int hash, string localname, string namespaceUri)
			{
				return default(bool);
			}

			// Token: 0x0600016A RID: 362 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600016A")]
			[Address(RVA = "0x1EC140", Offset = "0x1EB540", VA = "0x101EC140")]
			public void AdjustPosition(int adj)
			{
			}

			// Token: 0x04000169 RID: 361
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000169")]
			public XmlSqlBinaryReader.QName name;

			// Token: 0x0400016A RID: 362
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400016A")]
			public string val;

			// Token: 0x0400016B RID: 363
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400016B")]
			public int contentPos;

			// Token: 0x0400016C RID: 364
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400016C")]
			public int hashCode;

			// Token: 0x0400016D RID: 365
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400016D")]
			public int prevHash;
		}

		// Token: 0x0200002D RID: 45
		[Token(Token = "0x200002D")]
		private class NamespaceDecl
		{
			// Token: 0x0600016B RID: 363 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600016B")]
			[Address(RVA = "0x1EC8C0", Offset = "0x1EBCC0", VA = "0x101EC8C0")]
			public NamespaceDecl(string prefix, string nsuri, XmlSqlBinaryReader.NamespaceDecl nextInScope, XmlSqlBinaryReader.NamespaceDecl prevDecl, int scope, bool implied)
			{
			}

			// Token: 0x0400016E RID: 366
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400016E")]
			public string prefix;

			// Token: 0x0400016F RID: 367
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400016F")]
			public string uri;

			// Token: 0x04000170 RID: 368
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000170")]
			public XmlSqlBinaryReader.NamespaceDecl scopeLink;

			// Token: 0x04000171 RID: 369
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000171")]
			public XmlSqlBinaryReader.NamespaceDecl prevLink;

			// Token: 0x04000172 RID: 370
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000172")]
			public int scope;

			// Token: 0x04000173 RID: 371
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000173")]
			public bool implied;
		}

		// Token: 0x0200002E RID: 46
		[Token(Token = "0x200002E")]
		private struct SymbolTables
		{
			// Token: 0x0600016C RID: 364 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600016C")]
			[Address(RVA = "0x1ECCA0", Offset = "0x1EC0A0", VA = "0x101ECCA0")]
			public void Init()
			{
			}

			// Token: 0x04000174 RID: 372
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000174")]
			public string[] symtable;

			// Token: 0x04000175 RID: 373
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000175")]
			public int symCount;

			// Token: 0x04000176 RID: 374
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000176")]
			public XmlSqlBinaryReader.QName[] qnametable;

			// Token: 0x04000177 RID: 375
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000177")]
			public int qnameCount;
		}

		// Token: 0x0200002F RID: 47
		[Token(Token = "0x200002F")]
		private class NestedBinXml
		{
			// Token: 0x0600016D RID: 365 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600016D")]
			[Address(RVA = "0x1EC900", Offset = "0x1EBD00", VA = "0x101EC900")]
			public NestedBinXml(XmlSqlBinaryReader.SymbolTables symbolTables, int docState, XmlSqlBinaryReader.NestedBinXml next)
			{
			}

			// Token: 0x04000178 RID: 376
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000178")]
			public XmlSqlBinaryReader.SymbolTables symbolTables;

			// Token: 0x04000179 RID: 377
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000179")]
			public int docState;

			// Token: 0x0400017A RID: 378
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x400017A")]
			public XmlSqlBinaryReader.NestedBinXml next;
		}
	}
}
