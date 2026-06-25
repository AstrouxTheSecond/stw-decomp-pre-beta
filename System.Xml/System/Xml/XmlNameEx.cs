using System;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000B8 RID: 184
	[Token(Token = "0x20000B8")]
	internal sealed class XmlNameEx : XmlName
	{
		// Token: 0x06000952 RID: 2386 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000952")]
		[Address(RVA = "0x5BB060", Offset = "0x5BA460", VA = "0x105BB060")]
		internal XmlNameEx(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next, IXmlSchemaInfo schemaInfo)
		{
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000953 RID: 2387 RVA: 0x000053B8 File Offset: 0x000035B8
		[Token(Token = "0x17000292")]
		public override XmlSchemaValidity Validity
		{
			[Token(Token = "0x6000953")]
			[Address(RVA = "0x5BB290", Offset = "0x5BA690", VA = "0x105BB290", Slot = "11")]
			get
			{
				return XmlSchemaValidity.NotKnown;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x000053D0 File Offset: 0x000035D0
		[Token(Token = "0x17000293")]
		public override bool IsDefault
		{
			[Token(Token = "0x6000954")]
			[Address(RVA = "0x5BB190", Offset = "0x5BA590", VA = "0x105BB190", Slot = "12")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x000053E8 File Offset: 0x000035E8
		[Token(Token = "0x17000294")]
		public override bool IsNil
		{
			[Token(Token = "0x6000955")]
			[Address(RVA = "0x5BB1A0", Offset = "0x5BA5A0", VA = "0x105BB1A0", Slot = "13")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000295")]
		public override XmlSchemaSimpleType MemberType
		{
			[Token(Token = "0x6000956")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220", Slot = "14")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000296")]
		public override XmlSchemaType SchemaType
		{
			[Token(Token = "0x6000957")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0", Slot = "15")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000297")]
		public override XmlSchemaElement SchemaElement
		{
			[Token(Token = "0x6000958")]
			[Address(RVA = "0x5BB220", Offset = "0x5BA620", VA = "0x105BB220", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000298")]
		public override XmlSchemaAttribute SchemaAttribute
		{
			[Token(Token = "0x6000959")]
			[Address(RVA = "0x5BB1B0", Offset = "0x5BA5B0", VA = "0x105BB1B0", Slot = "17")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600095A")]
		[Address(RVA = "0x5BB040", Offset = "0x5BA440", VA = "0x105BB040")]
		public void SetValidity(XmlSchemaValidity value)
		{
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600095B")]
		[Address(RVA = "0x5BAFE0", Offset = "0x5BA3E0", VA = "0x105BAFE0")]
		public void SetIsDefault(bool value)
		{
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600095C")]
		[Address(RVA = "0x5BB010", Offset = "0x5BA410", VA = "0x105BB010")]
		public void SetIsNil(bool value)
		{
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x00005400 File Offset: 0x00003600
		[Token(Token = "0x600095D")]
		[Address(RVA = "0x5BAEB0", Offset = "0x5BA2B0", VA = "0x105BAEB0", Slot = "18")]
		public override bool Equals(IXmlSchemaInfo schemaInfo)
		{
			return default(bool);
		}

		// Token: 0x04000530 RID: 1328
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000530")]
		private byte flags;

		// Token: 0x04000531 RID: 1329
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000531")]
		private XmlSchemaSimpleType memberType;

		// Token: 0x04000532 RID: 1330
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000532")]
		private XmlSchemaType schemaType;

		// Token: 0x04000533 RID: 1331
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000533")]
		private object decl;
	}
}
