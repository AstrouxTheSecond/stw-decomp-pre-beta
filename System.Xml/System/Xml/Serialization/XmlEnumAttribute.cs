using System;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Controls how the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes an enumeration member.</summary>
	// Token: 0x02000128 RID: 296
	[Token(Token = "0x2000128")]
	public class XmlEnumAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlEnumAttribute" /> class, and specifies the XML value that the <see cref="T:System.Xml.Serialization.XmlSerializer" /> generates or recognizes (when it serializes or deserializes the enumeration, respectively).</summary>
		/// <param name="name">The overriding name of the enumeration member. </param>
		// Token: 0x06000D17 RID: 3351 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D17")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public XmlEnumAttribute(string name)
		{
		}

		/// <summary>Gets or sets the value generated in an XML-document instance when the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes an enumeration, or the value recognized when it deserializes the enumeration member.</summary>
		/// <returns>The value generated in an XML-document instance when the <see cref="T:System.Xml.Serialization.XmlSerializer" /> serializes the enumeration, or the value recognized when it is deserializes the enumeration member.</returns>
		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000D18 RID: 3352 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000389")]
		public string Name
		{
			[Token(Token = "0x6000D18")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D19")]
		[Address(RVA = "0x973A60", Offset = "0x972E60", VA = "0x10973A60")]
		internal void AddKeyHash(StringBuilder sb)
		{
		}

		// Token: 0x040006E5 RID: 1765
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40006E5")]
		private string name;
	}
}
