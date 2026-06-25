using System;
using System.Collections;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Represents a collection of <see cref="T:System.Xml.Serialization.XmlArrayItemAttribute" /> objects.</summary>
	// Token: 0x02000120 RID: 288
	[Token(Token = "0x2000120")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public class XmlArrayItemAttributes : CollectionBase
	{
		/// <summary>Gets or sets the item at the specified index.</summary>
		/// <param name="index">The zero-based index of the collection member to get or set. </param>
		/// <returns>The <see cref="T:System.Xml.Serialization.XmlArrayItemAttribute" /> at the specified index.</returns>
		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000CDE RID: 3294 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000369")]
		public XmlArrayItemAttribute Item
		{
			[Token(Token = "0x6000CDE")]
			[Address(RVA = "0x5120F0", Offset = "0x5114F0", VA = "0x105120F0")]
			get
			{
				return null;
			}
		}

		/// <summary>Adds an <see cref="T:System.Xml.Serialization.XmlArrayItemAttribute" /> to the collection.</summary>
		/// <param name="attribute">The <see cref="T:System.Xml.Serialization.XmlArrayItemAttribute" /> to add to the collection. </param>
		/// <returns>The index of the added item.</returns>
		// Token: 0x06000CDF RID: 3295 RVA: 0x00006C30 File Offset: 0x00004E30
		[Token(Token = "0x6000CDF")]
		[Address(RVA = "0x5120A0", Offset = "0x5114A0", VA = "0x105120A0")]
		public int Add(XmlArrayItemAttribute attribute)
		{
			return 0;
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CE0")]
		[Address(RVA = "0x511F90", Offset = "0x511390", VA = "0x10511F90")]
		internal void AddKeyHash(StringBuilder sb)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlArrayItemAttributes" /> class. </summary>
		// Token: 0x06000CE1 RID: 3297 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CE1")]
		[Address(RVA = "0x4B18C0", Offset = "0x4B0CC0", VA = "0x104B18C0")]
		public XmlArrayItemAttributes()
		{
		}
	}
}
