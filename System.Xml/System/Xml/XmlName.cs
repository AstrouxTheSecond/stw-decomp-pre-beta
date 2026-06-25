using System;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000B7 RID: 183
	[Token(Token = "0x20000B7")]
	internal class XmlName : IXmlSchemaInfo
	{
		// Token: 0x06000941 RID: 2369 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000941")]
		[Address(RVA = "0x5BB2C0", Offset = "0x5BA6C0", VA = "0x105BB2C0")]
		public static XmlName Create(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next, IXmlSchemaInfo schemaInfo)
		{
			return null;
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000942")]
		[Address(RVA = "0x5BB4D0", Offset = "0x5BA8D0", VA = "0x105BB4D0")]
		internal XmlName(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next)
		{
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000943 RID: 2371 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000285")]
		public string LocalName
		{
			[Token(Token = "0x6000943")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000944 RID: 2372 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000286")]
		public string NamespaceURI
		{
			[Token(Token = "0x6000944")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000945 RID: 2373 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000287")]
		public string Prefix
		{
			[Token(Token = "0x6000945")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x00005328 File Offset: 0x00003528
		[Token(Token = "0x17000288")]
		public int HashCode
		{
			[Token(Token = "0x6000946")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000289")]
		public XmlDocument OwnerDocument
		{
			[Token(Token = "0x6000947")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700028A")]
		public string Name
		{
			[Token(Token = "0x6000948")]
			[Address(RVA = "0x5BB510", Offset = "0x5BA910", VA = "0x105BB510")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x00005340 File Offset: 0x00003540
		[Token(Token = "0x1700028B")]
		public virtual XmlSchemaValidity Validity
		{
			[Token(Token = "0x6000949")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "11")]
			get
			{
				return XmlSchemaValidity.NotKnown;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x00005358 File Offset: 0x00003558
		[Token(Token = "0x1700028C")]
		public virtual bool IsDefault
		{
			[Token(Token = "0x600094A")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "12")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x00005370 File Offset: 0x00003570
		[Token(Token = "0x1700028D")]
		public virtual bool IsNil
		{
			[Token(Token = "0x600094B")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "13")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700028E")]
		public virtual XmlSchemaSimpleType MemberType
		{
			[Token(Token = "0x600094C")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "14")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x0600094D RID: 2381 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700028F")]
		public virtual XmlSchemaType SchemaType
		{
			[Token(Token = "0x600094D")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "15")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000290")]
		public virtual XmlSchemaElement SchemaElement
		{
			[Token(Token = "0x600094E")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000291")]
		public virtual XmlSchemaAttribute SchemaAttribute
		{
			[Token(Token = "0x600094F")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "17")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x00005388 File Offset: 0x00003588
		[Token(Token = "0x6000950")]
		[Address(RVA = "0x5BB460", Offset = "0x5BA860", VA = "0x105BB460", Slot = "18")]
		public virtual bool Equals(IXmlSchemaInfo schemaInfo)
		{
			return default(bool);
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x000053A0 File Offset: 0x000035A0
		[Token(Token = "0x6000951")]
		[Address(RVA = "0x5BB470", Offset = "0x5BA870", VA = "0x105BB470")]
		public static int GetHashCode(string name)
		{
			return 0;
		}

		// Token: 0x04000529 RID: 1321
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000529")]
		private string prefix;

		// Token: 0x0400052A RID: 1322
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400052A")]
		private string localName;

		// Token: 0x0400052B RID: 1323
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400052B")]
		private string ns;

		// Token: 0x0400052C RID: 1324
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400052C")]
		private string name;

		// Token: 0x0400052D RID: 1325
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400052D")]
		private int hashCode;

		// Token: 0x0400052E RID: 1326
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400052E")]
		internal XmlDocument ownerDoc;

		// Token: 0x0400052F RID: 1327
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400052F")]
		internal XmlName next;
	}
}
