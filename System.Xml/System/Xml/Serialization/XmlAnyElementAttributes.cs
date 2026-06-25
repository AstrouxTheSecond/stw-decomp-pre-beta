using System;
using System.Collections;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Represents a collection of <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> objects.</summary>
	// Token: 0x0200011D RID: 285
	[Token(Token = "0x200011D")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public class XmlAnyElementAttributes : CollectionBase
	{
		/// <summary>Gets or sets the <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> at the specified index.</summary>
		/// <param name="index">The index of the <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" />. </param>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> at the specified index.</returns>
		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700035A")]
		public XmlAnyElementAttribute Item
		{
			[Token(Token = "0x6000CCA")]
			[Address(RVA = "0x511970", Offset = "0x510D70", VA = "0x10511970")]
			get
			{
				return null;
			}
		}

		/// <summary>Adds an <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> to the collection.</summary>
		/// <param name="attribute">The <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> to add. </param>
		/// <returns>The index of the newly added <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" />.</returns>
		// Token: 0x06000CCB RID: 3275 RVA: 0x00006B58 File Offset: 0x00004D58
		[Token(Token = "0x6000CCB")]
		[Address(RVA = "0x511920", Offset = "0x510D20", VA = "0x10511920")]
		public int Add(XmlAnyElementAttribute attribute)
		{
			return 0;
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CCC")]
		[Address(RVA = "0x511660", Offset = "0x510A60", VA = "0x10511660")]
		internal void AddKeyHash(StringBuilder sb)
		{
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000CCD RID: 3277 RVA: 0x00006B70 File Offset: 0x00004D70
		[Token(Token = "0x1700035B")]
		internal int Order
		{
			[Token(Token = "0x6000CCD")]
			[Address(RVA = "0x511A00", Offset = "0x510E00", VA = "0x10511A00")]
			get
			{
				return 0;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlAnyElementAttributes" /> class. </summary>
		// Token: 0x06000CCE RID: 3278 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CCE")]
		[Address(RVA = "0x4B18C0", Offset = "0x4B0CC0", VA = "0x104B18C0")]
		public XmlAnyElementAttributes()
		{
		}
	}
}
