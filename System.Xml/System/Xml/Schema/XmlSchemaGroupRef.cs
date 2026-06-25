using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="group" /> element with <see langword="ref" /> attribute from the XML Schema as specified by the World Wide Web Consortium (W3C). This class is used within complex types that reference a <see langword="group" /> defined at the <see langword="schema" /> level.</summary>
	// Token: 0x0200023B RID: 571
	[Token(Token = "0x200023B")]
	public class XmlSchemaGroupRef : XmlSchemaParticle
	{
		/// <summary>Gets or sets the name of a group defined in this schema (or another schema indicated by the specified namespace).</summary>
		/// <returns>The name of a group defined in this schema.</returns>
		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06001646 RID: 5702 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001647 RID: 5703 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700063B")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4C0C0", Offset = "0x4B4C0")]
		public XmlQualifiedName RefName
		{
			[Token(Token = "0x6001646")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001647")]
			[Address(RVA = "0x4A8340", Offset = "0x4A7740", VA = "0x104A8340")]
			set
			{
			}
		}

		/// <summary>Gets one of the <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, <see cref="T:System.Xml.Schema.XmlSchemaAll" />, or <see cref="T:System.Xml.Schema.XmlSchemaSequence" /> classes, which holds the post-compilation value of the <see langword="Particle" /> property.</summary>
		/// <returns>The post-compilation value of the <see langword="Particle" /> property, which is one of the <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, <see cref="T:System.Xml.Schema.XmlSchemaAll" />, or <see cref="T:System.Xml.Schema.XmlSchemaSequence" /> classes.</returns>
		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001648 RID: 5704 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700063C")]
		[XmlIgnore]
		public XmlSchemaGroupBase Particle
		{
			[Token(Token = "0x6001648")]
			[Address(RVA = "0x1DD420", Offset = "0x1DC820", VA = "0x101DD420")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001649")]
		[Address(RVA = "0x1DD480", Offset = "0x1DC880", VA = "0x101DD480")]
		internal void SetParticle(XmlSchemaGroupBase value)
		{
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x0600164A RID: 5706 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600164B RID: 5707 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700063D")]
		[XmlIgnore]
		internal XmlSchemaGroup Redefined
		{
			[Token(Token = "0x600164A")]
			[Address(RVA = "0x2A2E40", Offset = "0x2A2240", VA = "0x102A2E40")]
			get
			{
				return null;
			}
			[Token(Token = "0x600164B")]
			[Address(RVA = "0x1DBE60", Offset = "0x1DB260", VA = "0x101DBE60")]
			set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaGroupRef" /> class.</summary>
		// Token: 0x0600164C RID: 5708 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600164C")]
		[Address(RVA = "0x4A82C0", Offset = "0x4A76C0", VA = "0x104A82C0")]
		public XmlSchemaGroupRef()
		{
		}

		// Token: 0x04000C30 RID: 3120
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000C30")]
		private XmlQualifiedName refName;

		// Token: 0x04000C31 RID: 3121
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000C31")]
		private XmlSchemaGroupBase particle;

		// Token: 0x04000C32 RID: 3122
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000C32")]
		private XmlSchemaGroup refined;
	}
}
