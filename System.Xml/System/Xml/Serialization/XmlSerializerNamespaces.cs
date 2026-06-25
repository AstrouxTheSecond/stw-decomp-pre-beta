using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Contains the XML namespaces and prefixes that the <see cref="T:System.Xml.Serialization.XmlSerializer" /> uses to generate qualified names in an XML-document instance.</summary>
	// Token: 0x02000107 RID: 263
	[Token(Token = "0x2000107")]
	public class XmlSerializerNamespaces
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSerializerNamespaces" /> class.</summary>
		// Token: 0x06000C6B RID: 3179 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C6B")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public XmlSerializerNamespaces()
		{
		}

		/// <summary>Adds a prefix and namespace pair to an <see cref="T:System.Xml.Serialization.XmlSerializerNamespaces" /> object.</summary>
		/// <param name="prefix">The prefix associated with an XML namespace. </param>
		/// <param name="ns">An XML namespace. </param>
		// Token: 0x06000C6C RID: 3180 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C6C")]
		[Address(RVA = "0x3909A0", Offset = "0x38FDA0", VA = "0x103909A0")]
		public void Add(string prefix, string ns)
		{
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C6D")]
		[Address(RVA = "0x390930", Offset = "0x38FD30", VA = "0x10390930")]
		internal void AddInternal(string prefix, string ns)
		{
		}

		/// <summary>Gets the array of prefix and namespace pairs in an <see cref="T:System.Xml.Serialization.XmlSerializerNamespaces" /> object.</summary>
		/// <returns>An array of <see cref="T:System.Xml.XmlQualifiedName" /> objects that are used as qualified names in an XML document.</returns>
		// Token: 0x06000C6E RID: 3182 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C6E")]
		[Address(RVA = "0x390BB0", Offset = "0x38FFB0", VA = "0x10390BB0")]
		public XmlQualifiedName[] ToArray()
		{
			return null;
		}

		/// <summary>Gets the number of prefix and namespace pairs in the collection.</summary>
		/// <returns>The number of prefix and namespace pairs in the collection.</returns>
		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x000069F0 File Offset: 0x00004BF0
		[Token(Token = "0x17000345")]
		public int Count
		{
			[Token(Token = "0x6000C6F")]
			[Address(RVA = "0x390C80", Offset = "0x390080", VA = "0x10390C80")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000C70 RID: 3184 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000346")]
		internal ArrayList NamespaceList
		{
			[Token(Token = "0x6000C70")]
			[Address(RVA = "0x390CF0", Offset = "0x3900F0", VA = "0x10390CF0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000C71 RID: 3185 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000C72 RID: 3186 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000347")]
		internal Hashtable Namespaces
		{
			[Token(Token = "0x6000C71")]
			[Address(RVA = "0x390FE0", Offset = "0x3903E0", VA = "0x10390FE0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000C72")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x04000681 RID: 1665
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000681")]
		private Hashtable namespaces;
	}
}
