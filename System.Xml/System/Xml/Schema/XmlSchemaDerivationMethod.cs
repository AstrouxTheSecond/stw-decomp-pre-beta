using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Provides different methods for preventing derivation.</summary>
	// Token: 0x02000224 RID: 548
	[Token(Token = "0x2000224")]
	[Flags]
	public enum XmlSchemaDerivationMethod
	{
		/// <summary>Override default derivation method to allow any derivation.</summary>
		// Token: 0x04000BE7 RID: 3047
		[Token(Token = "0x4000BE7")]
		[Attribute(Name = "XmlEnumAttribute", RVA = "0x6B20", Offset = "0x5F20")]
		Empty = 0,
		/// <summary>Refers to derivations by <see langword="Substitution" />.</summary>
		// Token: 0x04000BE8 RID: 3048
		[Token(Token = "0x4000BE8")]
		[Attribute(Name = "XmlEnumAttribute", RVA = "0x4F1C0", Offset = "0x4E5C0")]
		Substitution = 1,
		/// <summary>Refers to derivations by <see langword="Extension" />.</summary>
		// Token: 0x04000BE9 RID: 3049
		[Token(Token = "0x4000BE9")]
		[Attribute(Name = "XmlEnumAttribute", RVA = "0x4F2B0", Offset = "0x4E6B0")]
		Extension = 2,
		/// <summary>Refers to derivations by <see langword="Restriction" />.</summary>
		// Token: 0x04000BEA RID: 3050
		[Token(Token = "0x4000BEA")]
		[Attribute(Name = "XmlEnumAttribute", RVA = "0x4F340", Offset = "0x4E740")]
		Restriction = 4,
		/// <summary>Refers to derivations by <see langword="List" />.</summary>
		// Token: 0x04000BEB RID: 3051
		[Token(Token = "0x4000BEB")]
		[Attribute(Name = "XmlEnumAttribute", RVA = "0x4F3F0", Offset = "0x4E7F0")]
		List = 8,
		/// <summary>Refers to derivations by <see langword="Union" />.</summary>
		// Token: 0x04000BEC RID: 3052
		[Token(Token = "0x4000BEC")]
		[Attribute(Name = "XmlEnumAttribute", RVA = "0x4F460", Offset = "0x4E860")]
		Union = 16,
		/// <summary>
		///     <see langword="#all" />. Refers to all derivation methods.</summary>
		// Token: 0x04000BED RID: 3053
		[Token(Token = "0x4000BED")]
		[Attribute(Name = "XmlEnumAttribute", RVA = "0x4F510", Offset = "0x4E910")]
		All = 255,
		/// <summary>Accepts the default derivation method.</summary>
		// Token: 0x04000BEE RID: 3054
		[Token(Token = "0x4000BEE")]
		[XmlIgnore]
		None = 256
	}
}
