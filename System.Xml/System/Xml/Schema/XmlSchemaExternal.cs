using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>An abstract class. Provides information about the included schema.</summary>
	// Token: 0x02000228 RID: 552
	[Token(Token = "0x2000228")]
	public abstract class XmlSchemaExternal : XmlSchemaObject
	{
		/// <summary>Gets or sets the Uniform Resource Identifier (URI) location for the schema, which tells the schema processor where the schema physically resides.</summary>
		/// <returns>The URI location for the schema.Optional for imported schemas.</returns>
		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001610 RID: 5648 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001611 RID: 5649 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700062A")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x50ED0", Offset = "0x502D0")]
		public string SchemaLocation
		{
			[Token(Token = "0x6001610")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001611")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see langword="XmlSchema" /> for the referenced schema.</summary>
		/// <returns>The <see langword="XmlSchema" /> for the referenced schema.</returns>
		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001612 RID: 5650 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001613 RID: 5651 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700062B")]
		[XmlIgnore]
		public XmlSchema Schema
		{
			[Token(Token = "0x6001612")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001613")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			set
			{
			}
		}

		/// <summary>Gets or sets the string id.</summary>
		/// <returns>The string id. The default is <see langword="String.Empty" />.Optional.</returns>
		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001614 RID: 5652 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001615 RID: 5653 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700062C")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x48710", Offset = "0x47B10")]
		public string Id
		{
			[Token(Token = "0x6001614")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001615")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06001616 RID: 5654 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001617 RID: 5655 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700062D")]
		[XmlIgnore]
		internal Uri BaseUri
		{
			[Token(Token = "0x6001616")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001617")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001618 RID: 5656 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001619 RID: 5657 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700062E")]
		[XmlIgnore]
		internal override string IdAttribute
		{
			[Token(Token = "0x6001618")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0", Slot = "7")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001619")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0", Slot = "8")]
			set
			{
			}
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600161A")]
		[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0", Slot = "9")]
		internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x0600161B RID: 5659 RVA: 0x00009990 File Offset: 0x00007B90
		// (set) Token: 0x0600161C RID: 5660 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700062F")]
		internal Compositor Compositor
		{
			[Token(Token = "0x600161B")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return Compositor.Root;
			}
			[Token(Token = "0x600161C")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0")]
			set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaExternal" /> class.</summary>
		// Token: 0x0600161D RID: 5661 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600161D")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected XmlSchemaExternal()
		{
		}

		// Token: 0x04000C0F RID: 3087
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C0F")]
		private string location;

		// Token: 0x04000C10 RID: 3088
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000C10")]
		private Uri baseUri;

		// Token: 0x04000C11 RID: 3089
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000C11")]
		private XmlSchema schema;

		// Token: 0x04000C12 RID: 3090
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000C12")]
		private string id;

		// Token: 0x04000C13 RID: 3091
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C13")]
		private XmlAttribute[] moreAttributes;

		// Token: 0x04000C14 RID: 3092
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000C14")]
		private Compositor compositor;
	}
}
