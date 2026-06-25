using System;
using System.Xml;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000099 RID: 153
	[Token(Token = "0x2000099")]
	internal sealed class DataTextReader : XmlReader
	{
		// Token: 0x06000808 RID: 2056 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000808")]
		[Address(RVA = "0x76F4C0", Offset = "0x76E8C0", VA = "0x1076F4C0")]
		internal static XmlReader CreateReader(XmlReader xr)
		{
			return null;
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000809")]
		[Address(RVA = "0x76F550", Offset = "0x76E950", VA = "0x1076F550")]
		private DataTextReader(XmlReader input)
		{
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000117")]
		public override XmlReaderSettings Settings
		{
			[Token(Token = "0x600080A")]
			[Address(RVA = "0x452670", Offset = "0x451A70", VA = "0x10452670", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x00004A3C File Offset: 0x00002C3C
		[Token(Token = "0x17000118")]
		public override XmlNodeType NodeType
		{
			[Token(Token = "0x600080B")]
			[Address(RVA = "0x1D0730", Offset = "0x1CFB30", VA = "0x101D0730", Slot = "6")]
			get
			{
				return XmlNodeType.None;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000119")]
		public override string Name
		{
			[Token(Token = "0x600080C")]
			[Address(RVA = "0x212160", Offset = "0x211560", VA = "0x10212160", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700011A")]
		public override string LocalName
		{
			[Token(Token = "0x600080D")]
			[Address(RVA = "0x212100", Offset = "0x211500", VA = "0x10212100", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700011B")]
		public override string NamespaceURI
		{
			[Token(Token = "0x600080E")]
			[Address(RVA = "0x2121C0", Offset = "0x2115C0", VA = "0x102121C0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700011C")]
		public override string Prefix
		{
			[Token(Token = "0x600080F")]
			[Address(RVA = "0x212230", Offset = "0x211630", VA = "0x10212230", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700011D")]
		public override string Value
		{
			[Token(Token = "0x6000810")]
			[Address(RVA = "0x212290", Offset = "0x211690", VA = "0x10212290", Slot = "11")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x00004A54 File Offset: 0x00002C54
		[Token(Token = "0x1700011E")]
		public override int Depth
		{
			[Token(Token = "0x6000811")]
			[Address(RVA = "0x211FE0", Offset = "0x2113E0", VA = "0x10211FE0", Slot = "12")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700011F")]
		public override string BaseURI
		{
			[Token(Token = "0x6000812")]
			[Address(RVA = "0x211FB0", Offset = "0x2113B0", VA = "0x10211FB0", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x00004A6C File Offset: 0x00002C6C
		[Token(Token = "0x17000120")]
		public override bool IsEmptyElement
		{
			[Token(Token = "0x6000813")]
			[Address(RVA = "0x212070", Offset = "0x211470", VA = "0x10212070", Slot = "14")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000814 RID: 2068 RVA: 0x00004A84 File Offset: 0x00002C84
		[Token(Token = "0x17000121")]
		public override bool IsDefault
		{
			[Token(Token = "0x6000814")]
			[Address(RVA = "0x212040", Offset = "0x211440", VA = "0x10212040", Slot = "15")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x00004A9C File Offset: 0x00002C9C
		[Token(Token = "0x17000122")]
		public override char QuoteChar
		{
			[Token(Token = "0x6000815")]
			[Address(RVA = "0x212260", Offset = "0x211660", VA = "0x10212260", Slot = "16")]
			get
			{
				return '\0';
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000816 RID: 2070 RVA: 0x00004AB4 File Offset: 0x00002CB4
		[Token(Token = "0x17000123")]
		public override XmlSpace XmlSpace
		{
			[Token(Token = "0x6000816")]
			[Address(RVA = "0x2122F0", Offset = "0x2116F0", VA = "0x102122F0", Slot = "17")]
			get
			{
				return XmlSpace.None;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000124")]
		public override string XmlLang
		{
			[Token(Token = "0x6000817")]
			[Address(RVA = "0x2122C0", Offset = "0x2116C0", VA = "0x102122C0", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x00004ACC File Offset: 0x00002CCC
		[Token(Token = "0x17000125")]
		public override int AttributeCount
		{
			[Token(Token = "0x6000818")]
			[Address(RVA = "0x1D0850", Offset = "0x1CFC50", VA = "0x101D0850", Slot = "21")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000819")]
		[Address(RVA = "0x2118A0", Offset = "0x210CA0", VA = "0x102118A0", Slot = "22")]
		public override string GetAttribute(string name)
		{
			return null;
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600081A")]
		[Address(RVA = "0x2118D0", Offset = "0x210CD0", VA = "0x102118D0", Slot = "23")]
		public override string GetAttribute(string localName, string namespaceURI)
		{
			return null;
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600081B")]
		[Address(RVA = "0x211900", Offset = "0x210D00", VA = "0x10211900", Slot = "24")]
		public override string GetAttribute(int i)
		{
			return null;
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00004AE4 File Offset: 0x00002CE4
		[Token(Token = "0x600081C")]
		[Address(RVA = "0x2119A0", Offset = "0x210DA0", VA = "0x102119A0", Slot = "25")]
		public override bool MoveToAttribute(string name)
		{
			return default(bool);
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600081D")]
		[Address(RVA = "0x211970", Offset = "0x210D70", VA = "0x10211970", Slot = "26")]
		public override void MoveToAttribute(int i)
		{
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00004AFC File Offset: 0x00002CFC
		[Token(Token = "0x600081E")]
		[Address(RVA = "0x211A00", Offset = "0x210E00", VA = "0x10211A00", Slot = "27")]
		public override bool MoveToFirstAttribute()
		{
			return default(bool);
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00004B14 File Offset: 0x00002D14
		[Token(Token = "0x600081F")]
		[Address(RVA = "0x211A30", Offset = "0x210E30", VA = "0x10211A30", Slot = "28")]
		public override bool MoveToNextAttribute()
		{
			return default(bool);
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00004B2C File Offset: 0x00002D2C
		[Token(Token = "0x6000820")]
		[Address(RVA = "0x2119D0", Offset = "0x210DD0", VA = "0x102119D0", Slot = "29")]
		public override bool MoveToElement()
		{
			return default(bool);
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00004B44 File Offset: 0x00002D44
		[Token(Token = "0x6000821")]
		[Address(RVA = "0x211A60", Offset = "0x210E60", VA = "0x10211A60", Slot = "30")]
		public override bool ReadAttributeValue()
		{
			return default(bool);
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x00004B5C File Offset: 0x00002D5C
		[Token(Token = "0x6000822")]
		[Address(RVA = "0x211AC0", Offset = "0x210EC0", VA = "0x10211AC0", Slot = "31")]
		public override bool Read()
		{
			return default(bool);
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000823 RID: 2083 RVA: 0x00004B74 File Offset: 0x00002D74
		[Token(Token = "0x17000126")]
		public override bool EOF
		{
			[Token(Token = "0x6000823")]
			[Address(RVA = "0x212010", Offset = "0x211410", VA = "0x10212010", Slot = "32")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000824")]
		[Address(RVA = "0x1EF920", Offset = "0x1EED20", VA = "0x101EF920", Slot = "33")]
		public override void Close()
		{
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x00004B8C File Offset: 0x00002D8C
		[Token(Token = "0x17000127")]
		public override ReadState ReadState
		{
			[Token(Token = "0x6000825")]
			[Address(RVA = "0x1EF990", Offset = "0x1EED90", VA = "0x101EF990", Slot = "34")]
			get
			{
				return ReadState.Initial;
			}
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000826")]
		[Address(RVA = "0x211B20", Offset = "0x210F20", VA = "0x10211B20", Slot = "35")]
		public override void Skip()
		{
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000827 RID: 2087 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000128")]
		public override XmlNameTable NameTable
		{
			[Token(Token = "0x6000827")]
			[Address(RVA = "0x212130", Offset = "0x211530", VA = "0x10212130", Slot = "36")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000828")]
		[Address(RVA = "0x211B90", Offset = "0x210F90", VA = "0x10211B90", Slot = "37")]
		public override string LookupNamespace(string prefix)
		{
			return null;
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x00004BA4 File Offset: 0x00002DA4
		[Token(Token = "0x17000129")]
		public override bool CanResolveEntity
		{
			[Token(Token = "0x6000829")]
			[Address(RVA = "0x76F5E0", Offset = "0x76E9E0", VA = "0x1076F5E0", Slot = "38")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600082A")]
		[Address(RVA = "0x211AF0", Offset = "0x210EF0", VA = "0x10211AF0", Slot = "39")]
		public override void ResolveEntity()
		{
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600082B RID: 2091 RVA: 0x00004BBC File Offset: 0x00002DBC
		[Token(Token = "0x1700012A")]
		public override bool CanReadValueChunk
		{
			[Token(Token = "0x600082B")]
			[Address(RVA = "0x76F5B0", Offset = "0x76E9B0", VA = "0x1076F5B0", Slot = "40")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600082C")]
		[Address(RVA = "0x1EF490", Offset = "0x1EE890", VA = "0x101EF490", Slot = "42")]
		public override string ReadString()
		{
			return null;
		}

		// Token: 0x04000327 RID: 807
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000327")]
		private XmlReader _xmlreader;
	}
}
