using System;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Represents the XML type for the string. This allows the string to be read as a particular XML type, for example a CDATA section type.</summary>
	// Token: 0x020000D9 RID: 217
	[Token(Token = "0x20000D9")]
	public enum XmlTokenizedType
	{
		/// <summary>CDATA type.</summary>
		// Token: 0x040005F1 RID: 1521
		[Token(Token = "0x40005F1")]
		CDATA,
		/// <summary>ID type.</summary>
		// Token: 0x040005F2 RID: 1522
		[Token(Token = "0x40005F2")]
		ID,
		/// <summary>IDREF type.</summary>
		// Token: 0x040005F3 RID: 1523
		[Token(Token = "0x40005F3")]
		IDREF,
		/// <summary>IDREFS type.</summary>
		// Token: 0x040005F4 RID: 1524
		[Token(Token = "0x40005F4")]
		IDREFS,
		/// <summary>ENTITY type.</summary>
		// Token: 0x040005F5 RID: 1525
		[Token(Token = "0x40005F5")]
		ENTITY,
		/// <summary>ENTITIES type.</summary>
		// Token: 0x040005F6 RID: 1526
		[Token(Token = "0x40005F6")]
		ENTITIES,
		/// <summary>NMTOKEN type.</summary>
		// Token: 0x040005F7 RID: 1527
		[Token(Token = "0x40005F7")]
		NMTOKEN,
		/// <summary>NMTOKENS type.</summary>
		// Token: 0x040005F8 RID: 1528
		[Token(Token = "0x40005F8")]
		NMTOKENS,
		/// <summary>NOTATION type.</summary>
		// Token: 0x040005F9 RID: 1529
		[Token(Token = "0x40005F9")]
		NOTATION,
		/// <summary>ENUMERATION type.</summary>
		// Token: 0x040005FA RID: 1530
		[Token(Token = "0x40005FA")]
		ENUMERATION,
		/// <summary>QName type.</summary>
		// Token: 0x040005FB RID: 1531
		[Token(Token = "0x40005FB")]
		QName,
		/// <summary>NCName type.</summary>
		// Token: 0x040005FC RID: 1532
		[Token(Token = "0x40005FC")]
		NCName,
		/// <summary>No type.</summary>
		// Token: 0x040005FD RID: 1533
		[Token(Token = "0x40005FD")]
		None
	}
}
