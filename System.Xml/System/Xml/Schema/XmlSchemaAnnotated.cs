using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>The base class for any element that can contain annotation elements.</summary>
	// Token: 0x0200020E RID: 526
	[Token(Token = "0x200020E")]
	public class XmlSchemaAnnotated : XmlSchemaObject
	{
		/// <summary>Gets or sets the string id.</summary>
		/// <returns>The string id. The default is <see langword="String.Empty" />.Optional.</returns>
		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x060014DF RID: 5343 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060014E0 RID: 5344 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005A5")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x48710", Offset = "0x47B10")]
		public string Id
		{
			[Token(Token = "0x60014DF")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
			[Token(Token = "0x60014E0")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see langword="annotation" /> property.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaAnnotation" /> representing the <see langword="annotation" /> property.</returns>
		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x060014E1 RID: 5345 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060014E2 RID: 5346 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005A6")]
		public XmlSchemaAnnotation Annotation
		{
			[Token(Token = "0x60014E1")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60014E2")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		/// <summary>Gets or sets the qualified attributes that do not belong to the current schema's target namespace.</summary>
		/// <returns>An array of qualified <see cref="T:System.Xml.XmlAttribute" /> objects that do not belong to the schema's target namespace.</returns>
		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x060014E3 RID: 5347 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060014E4 RID: 5348 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005A7")]
		[XmlAnyAttribute]
		public XmlAttribute[] UnhandledAttributes
		{
			[Token(Token = "0x60014E3")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return null;
			}
			[Token(Token = "0x60014E4")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			set
			{
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x060014E5 RID: 5349 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060014E6 RID: 5350 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005A8")]
		[XmlIgnore]
		internal override string IdAttribute
		{
			[Token(Token = "0x60014E5")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270", Slot = "7")]
			get
			{
				return null;
			}
			[Token(Token = "0x60014E6")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420", Slot = "8")]
			set
			{
			}
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60014E7")]
		[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10", Slot = "9")]
		internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60014E8")]
		[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160", Slot = "10")]
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaAnnotated" /> class.</summary>
		// Token: 0x060014E9 RID: 5353 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60014E9")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public XmlSchemaAnnotated()
		{
		}

		// Token: 0x04000B93 RID: 2963
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B93")]
		private string id;

		// Token: 0x04000B94 RID: 2964
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000B94")]
		private XmlSchemaAnnotation annotation;

		// Token: 0x04000B95 RID: 2965
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000B95")]
		private XmlAttribute[] moreAttributes;
	}
}
