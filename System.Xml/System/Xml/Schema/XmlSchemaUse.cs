using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Indicator of how the attribute is used.</summary>
	// Token: 0x0200025F RID: 607
	[Token(Token = "0x200025F")]
	public enum XmlSchemaUse
	{
		/// <summary>Attribute use not specified.</summary>
		// Token: 0x04000CA3 RID: 3235
		[Token(Token = "0x4000CA3")]
		[XmlIgnore]
		None,
		/// <summary>Attribute is optional.</summary>
		// Token: 0x04000CA4 RID: 3236
		[Token(Token = "0x4000CA4")]
		[Attribute(Name = "XmlEnumAttribute", RVA = "0x4140", Offset = "0x3540")]
		Optional,
		/// <summary>Attribute cannot be used.</summary>
		// Token: 0x04000CA5 RID: 3237
		[Token(Token = "0x4000CA5")]
		[Attribute(Name = "XmlEnumAttribute", RVA = "0x41D0", Offset = "0x35D0")]
		Prohibited,
		/// <summary>Attribute must appear once.</summary>
		// Token: 0x04000CA6 RID: 3238
		[Token(Token = "0x4000CA6")]
		[Attribute(Name = "XmlEnumAttribute", RVA = "0x42B0", Offset = "0x36B0")]
		Required
	}
}
