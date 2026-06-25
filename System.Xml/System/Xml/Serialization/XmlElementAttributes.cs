using System;
using System.Collections;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Represents a collection of <see cref="T:System.Xml.Serialization.XmlElementAttribute" /> objects used by the <see cref="T:System.Xml.Serialization.XmlSerializer" /> to override the default way it serializes a class.</summary>
	// Token: 0x02000127 RID: 295
	[Token(Token = "0x2000127")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public class XmlElementAttributes : CollectionBase
	{
		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to get or set. </param>
		/// <returns>The element at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is not a valid index in the <see cref="T:System.Xml.Serialization.XmlElementAttributes" />. </exception>
		/// <exception cref="T:System.NotSupportedException">The property is set and the <see cref="T:System.Xml.Serialization.XmlElementAttributes" /> is read-only. </exception>
		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000D12 RID: 3346 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000387")]
		public XmlElementAttribute Item
		{
			[Token(Token = "0x6000D12")]
			[Address(RVA = "0x515EA0", Offset = "0x5152A0", VA = "0x10515EA0")]
			get
			{
				return null;
			}
		}

		/// <summary>Adds an <see cref="T:System.Xml.Serialization.XmlElementAttribute" /> to the collection.</summary>
		/// <param name="attribute">The <see cref="T:System.Xml.Serialization.XmlElementAttribute" /> to add. </param>
		/// <returns>The zero-based index of the newly added item.</returns>
		// Token: 0x06000D13 RID: 3347 RVA: 0x00006D08 File Offset: 0x00004F08
		[Token(Token = "0x6000D13")]
		[Address(RVA = "0x515E50", Offset = "0x515250", VA = "0x10515E50")]
		public int Add(XmlElementAttribute attribute)
		{
			return 0;
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D14")]
		[Address(RVA = "0x5158D0", Offset = "0x514CD0", VA = "0x105158D0")]
		internal void AddKeyHash(StringBuilder sb)
		{
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000D15 RID: 3349 RVA: 0x00006D20 File Offset: 0x00004F20
		[Token(Token = "0x17000388")]
		internal int Order
		{
			[Token(Token = "0x6000D15")]
			[Address(RVA = "0x515F30", Offset = "0x515330", VA = "0x10515F30")]
			get
			{
				return 0;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlElementAttributes" /> class. </summary>
		// Token: 0x06000D16 RID: 3350 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D16")]
		[Address(RVA = "0x4B18C0", Offset = "0x4B0CC0", VA = "0x104B18C0")]
		public XmlElementAttributes()
		{
		}
	}
}
