using System;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Specifies that the member (a field that returns an array of <see cref="T:System.Xml.XmlElement" /> or <see cref="T:System.Xml.XmlNode" /> objects) contains objects that represent any XML element that has no corresponding member in the object being serialized or deserialized.</summary>
	// Token: 0x0200011C RID: 284
	[Token(Token = "0x200011C")]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue)]
	public class XmlAnyElementAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> class.</summary>
		// Token: 0x06000CC5 RID: 3269 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CC5")]
		[Address(RVA = "0x511600", Offset = "0x510A00", VA = "0x10511600")]
		public XmlAnyElementAttribute()
		{
		}

		/// <summary>Gets or sets the XML element name.</summary>
		/// <returns>The name of the XML element.</returns>
		/// <exception cref="T:System.InvalidOperationException">The element name of an array member does not match the element name specified by the <see cref="P:System.Xml.Serialization.XmlAnyElementAttribute.Name" /> property. </exception>
		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000357")]
		public string Name
		{
			[Token(Token = "0x6000CC6")]
			[Address(RVA = "0x511620", Offset = "0x510A20", VA = "0x10511620")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the XML namespace generated in the XML document.</summary>
		/// <returns>An XML namespace.</returns>
		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000358")]
		public string Namespace
		{
			[Token(Token = "0x6000CC7")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the explicit order in which the elements are serialized or deserialized.</summary>
		/// <returns>The order of the code generation.</returns>
		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x00006B40 File Offset: 0x00004D40
		[Token(Token = "0x17000359")]
		public int Order
		{
			[Token(Token = "0x6000CC8")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CC9")]
		[Address(RVA = "0x511590", Offset = "0x510990", VA = "0x10511590")]
		internal void AddKeyHash(StringBuilder sb)
		{
		}

		// Token: 0x040006B8 RID: 1720
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40006B8")]
		private string elementName;

		// Token: 0x040006B9 RID: 1721
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40006B9")]
		private string ns;

		// Token: 0x040006BA RID: 1722
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006BA")]
		private int order;
	}
}
