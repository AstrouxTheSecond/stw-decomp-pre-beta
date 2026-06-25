using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Abstract class for all facets that are used when simple types are derived by restriction.</summary>
	// Token: 0x0200022A RID: 554
	[Token(Token = "0x200022A")]
	public abstract class XmlSchemaFacet : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the <see langword="value" /> attribute of the facet.</summary>
		/// <returns>The value attribute.</returns>
		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x0600161E RID: 5662 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600161F RID: 5663 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000630")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x511A0", Offset = "0x505A0")]
		public string Value
		{
			[Token(Token = "0x600161E")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600161F")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		/// <summary>Gets or sets information that indicates that this facet is fixed.</summary>
		/// <returns>If <see langword="true" />, value is fixed; otherwise, <see langword="false" />. The default is <see langword="false" />.Optional.</returns>
		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001620 RID: 5664 RVA: 0x000099A8 File Offset: 0x00007BA8
		// (set) Token: 0x06001621 RID: 5665 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000631")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x51200", Offset = "0x50600")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x51200", Offset = "0x50600")]
		public virtual bool IsFixed
		{
			[Token(Token = "0x6001620")]
			[Address(RVA = "0x4262E0", Offset = "0x4256E0", VA = "0x104262E0", Slot = "14")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6001621")]
			[Address(RVA = "0x4A81D0", Offset = "0x4A75D0", VA = "0x104A81D0", Slot = "15")]
			set
			{
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001622 RID: 5666 RVA: 0x000099C0 File Offset: 0x00007BC0
		// (set) Token: 0x06001623 RID: 5667 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000632")]
		internal FacetType FacetType
		{
			[Token(Token = "0x6001622")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return FacetType.None;
			}
			[Token(Token = "0x6001623")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0")]
			set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaFacet" /> class.</summary>
		// Token: 0x06001624 RID: 5668 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001624")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected XmlSchemaFacet()
		{
		}

		// Token: 0x04000C23 RID: 3107
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000C23")]
		private string value;

		// Token: 0x04000C24 RID: 3108
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C24")]
		private bool isFixed;

		// Token: 0x04000C25 RID: 3109
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000C25")]
		private FacetType facetType;
	}
}
