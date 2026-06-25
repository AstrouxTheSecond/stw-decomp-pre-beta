using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="group" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class defines groups at the <see langword="schema" /> level that are referenced from the complex types. It groups a set of element declarations so that they can be incorporated as a group into complex type definitions.</summary>
	// Token: 0x02000239 RID: 569
	[Token(Token = "0x2000239")]
	public class XmlSchemaGroup : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the name of the schema group.</summary>
		/// <returns>The name of the schema group.</returns>
		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001632 RID: 5682 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001633 RID: 5683 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000633")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x27F0", Offset = "0x1BF0")]
		public string Name
		{
			[Token(Token = "0x6001632")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001633")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		/// <summary>Gets or sets one of the <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, <see cref="T:System.Xml.Schema.XmlSchemaAll" />, or <see cref="T:System.Xml.Schema.XmlSchemaSequence" /> classes.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, <see cref="T:System.Xml.Schema.XmlSchemaAll" />, or <see cref="T:System.Xml.Schema.XmlSchemaSequence" /> classes.</returns>
		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001634 RID: 5684 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001635 RID: 5685 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000634")]
		public XmlSchemaGroupBase Particle
		{
			[Token(Token = "0x6001634")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001635")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			set
			{
			}
		}

		/// <summary>Gets the qualified name of the schema group.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlQualifiedName" /> object representing the qualified name of the schema group.</returns>
		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001636 RID: 5686 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000635")]
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			[Token(Token = "0x6001636")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001637 RID: 5687 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001638 RID: 5688 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000636")]
		[XmlIgnore]
		internal XmlSchemaParticle CanonicalParticle
		{
			[Token(Token = "0x6001637")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001638")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0")]
			set
			{
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001639 RID: 5689 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600163A RID: 5690 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000637")]
		[XmlIgnore]
		internal XmlSchemaGroup Redefined
		{
			[Token(Token = "0x6001639")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return null;
			}
			[Token(Token = "0x600163A")]
			[Address(RVA = "0x1CE990", Offset = "0x1CDD90", VA = "0x101CE990")]
			set
			{
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x0600163B RID: 5691 RVA: 0x000099D8 File Offset: 0x00007BD8
		// (set) Token: 0x0600163C RID: 5692 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000638")]
		[XmlIgnore]
		internal int SelfReferenceCount
		{
			[Token(Token = "0x600163B")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600163C")]
			[Address(RVA = "0x1DD470", Offset = "0x1DC870", VA = "0x101DD470")]
			set
			{
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x0600163D RID: 5693 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600163E RID: 5694 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000639")]
		[XmlIgnore]
		internal override string NameAttribute
		{
			[Token(Token = "0x600163D")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0", Slot = "11")]
			get
			{
				return null;
			}
			[Token(Token = "0x600163E")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0", Slot = "12")]
			set
			{
			}
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600163F")]
		[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50")]
		internal void SetQualifiedName(XmlQualifiedName value)
		{
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001640")]
		[Address(RVA = "0x4A83D0", Offset = "0x4A77D0", VA = "0x104A83D0", Slot = "13")]
		internal override XmlSchemaObject Clone()
		{
			return null;
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001641")]
		[Address(RVA = "0x4A8520", Offset = "0x4A7920", VA = "0x104A8520")]
		internal XmlSchemaObject Clone(XmlSchema parentSchema)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaGroup" /> class.</summary>
		// Token: 0x06001642 RID: 5698 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001642")]
		[Address(RVA = "0x4A8670", Offset = "0x4A7A70", VA = "0x104A8670")]
		public XmlSchemaGroup()
		{
		}

		// Token: 0x04000C2A RID: 3114
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000C2A")]
		private string name;

		// Token: 0x04000C2B RID: 3115
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C2B")]
		private XmlSchemaGroupBase particle;

		// Token: 0x04000C2C RID: 3116
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000C2C")]
		private XmlSchemaParticle canonicalParticle;

		// Token: 0x04000C2D RID: 3117
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C2D")]
		private XmlQualifiedName qname;

		// Token: 0x04000C2E RID: 3118
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000C2E")]
		private XmlSchemaGroup redefined;

		// Token: 0x04000C2F RID: 3119
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000C2F")]
		private int selfReferenceCount;
	}
}
