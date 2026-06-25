using System;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Controls XML serialization of the attribute target as an XML root element.</summary>
	// Token: 0x02000134 RID: 308
	[Token(Token = "0x2000134")]
	public class XmlRootAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> class.</summary>
		// Token: 0x06000D4F RID: 3407 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D4F")]
		[Address(RVA = "0x9797D0", Offset = "0x978BD0", VA = "0x109797D0")]
		public XmlRootAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlRootAttribute" /> class and specifies the name of the XML root element.</summary>
		/// <param name="elementName">The name of the XML root element. </param>
		// Token: 0x06000D50 RID: 3408 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D50")]
		[Address(RVA = "0x9797F0", Offset = "0x978BF0", VA = "0x109797F0")]
		public XmlRootAttribute(string elementName)
		{
		}

		/// <summary>Gets or sets the XSD data type of the XML root element.</summary>
		/// <returns>An XSD (XML Schema Document) data type, as defined by the World Wide Web Consortium (www.w3.org) document named "XML Schema: DataTypes".</returns>
		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000D51 RID: 3409 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000D52 RID: 3410 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000398")]
		public string DataType
		{
			[Token(Token = "0x6000D51")]
			[Address(RVA = "0x979810", Offset = "0x978C10", VA = "0x10979810")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000D52")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the name of the XML element that is generated and recognized by the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class's <see cref="M:System.Xml.Serialization.XmlSerializer.Serialize(System.IO.TextWriter,System.Object)" /> and <see cref="M:System.Xml.Serialization.XmlSerializer.Deserialize(System.IO.Stream)" /> methods, respectively.</summary>
		/// <returns>The name of the XML root element that is generated and recognized in an XML-document instance. The default is the name of the serialized class.</returns>
		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000D53 RID: 3411 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000D54 RID: 3412 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000399")]
		public string ElementName
		{
			[Token(Token = "0x6000D53")]
			[Address(RVA = "0x979850", Offset = "0x978C50", VA = "0x10979850")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000D54")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Xml.Serialization.XmlSerializer" /> must serialize a member that is set to <see langword="null" /> into the <see langword="xsi:nil" /> attribute set to <see langword="true" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Xml.Serialization.XmlSerializer" /> generates the <see langword="xsi:nil" /> attribute; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000D55 RID: 3413 RVA: 0x00006DC8 File Offset: 0x00004FC8
		// (set) Token: 0x06000D56 RID: 3414 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700039A")]
		public bool IsNullable
		{
			[Token(Token = "0x6000D55")]
			[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000D56")]
			[Address(RVA = "0x2B08A0", Offset = "0x2AFCA0", VA = "0x102B08A0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the namespace for the XML root element.</summary>
		/// <returns>The namespace for the XML element.</returns>
		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000D58 RID: 3416 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700039B")]
		public string Namespace
		{
			[Token(Token = "0x6000D57")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000D58")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			set
			{
			}
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D59")]
		[Address(RVA = "0x979740", Offset = "0x978B40", VA = "0x10979740")]
		internal void AddKeyHash(StringBuilder sb)
		{
		}

		// Token: 0x04000703 RID: 1795
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000703")]
		private string dataType;

		// Token: 0x04000704 RID: 1796
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000704")]
		private string elementName;

		// Token: 0x04000705 RID: 1797
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000705")]
		private bool isNullable;

		// Token: 0x04000706 RID: 1798
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000706")]
		private string ns;
	}
}
