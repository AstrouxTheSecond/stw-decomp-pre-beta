using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Specifies the culture, case, and sort rules to be used by certain overloads of the <see cref="M:System.String.Compare(System.String,System.String)" /> and <see cref="M:System.String.Equals(System.Object)" /> methods.</summary>
	// Token: 0x0200018C RID: 396
	[Token(Token = "0x200018C")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum StringComparison
	{
		/// <summary>Compare strings using culture-sensitive sort rules and the current culture.</summary>
		// Token: 0x04000659 RID: 1625
		[Token(Token = "0x4000659")]
		CurrentCulture,
		/// <summary>Compare strings using culture-sensitive sort rules, the current culture, and ignoring the case of the strings being compared.</summary>
		// Token: 0x0400065A RID: 1626
		[Token(Token = "0x400065A")]
		CurrentCultureIgnoreCase,
		/// <summary>Compare strings using culture-sensitive sort rules and the invariant culture.</summary>
		// Token: 0x0400065B RID: 1627
		[Token(Token = "0x400065B")]
		InvariantCulture,
		/// <summary>Compare strings using culture-sensitive sort rules, the invariant culture, and ignoring the case of the strings being compared.</summary>
		// Token: 0x0400065C RID: 1628
		[Token(Token = "0x400065C")]
		InvariantCultureIgnoreCase,
		/// <summary>Compare strings using ordinal (binary) sort rules.</summary>
		// Token: 0x0400065D RID: 1629
		[Token(Token = "0x400065D")]
		Ordinal,
		/// <summary>Compare strings using ordinal (binary) sort rules and ignoring the case of the strings being compared.</summary>
		// Token: 0x0400065E RID: 1630
		[Token(Token = "0x400065E")]
		OrdinalIgnoreCase
	}
}
