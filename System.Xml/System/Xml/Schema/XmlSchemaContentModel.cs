using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Specifies the order and structure of the child elements of a type.</summary>
	// Token: 0x02000220 RID: 544
	[Token(Token = "0x2000220")]
	public abstract class XmlSchemaContentModel : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the content of the type.</summary>
		/// <returns>Provides the content of the type.</returns>
		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x060015A2 RID: 5538
		// (set) Token: 0x060015A3 RID: 5539
		[Token(Token = "0x170005FC")]
		[XmlIgnore]
		public abstract XmlSchemaContent Content { [Token(Token = "0x60015A2")] [Address(Slot = "14")] get; [Token(Token = "0x60015A3")] [Address(Slot = "15")] set; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaContentModel" /> class.</summary>
		// Token: 0x060015A4 RID: 5540 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60015A4")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected XmlSchemaContentModel()
		{
		}
	}
}
