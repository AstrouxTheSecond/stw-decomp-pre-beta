using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>Defines the different language versions of the Gregorian calendar.</summary>
	// Token: 0x020002C6 RID: 710
	[Token(Token = "0x20002C6")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum GregorianCalendarTypes
	{
		/// <summary>Refers to the localized version of the Gregorian calendar, based on the language of the <see cref="T:System.Globalization.CultureInfo" /> that uses the <see cref="T:System.Globalization.DateTimeFormatInfo" />.</summary>
		// Token: 0x04000DD0 RID: 3536
		[Token(Token = "0x4000DD0")]
		Localized = 1,
		/// <summary>Refers to the U.S. English version of the Gregorian calendar.</summary>
		// Token: 0x04000DD1 RID: 3537
		[Token(Token = "0x4000DD1")]
		USEnglish,
		/// <summary>Refers to the Middle East French version of the Gregorian calendar.</summary>
		// Token: 0x04000DD2 RID: 3538
		[Token(Token = "0x4000DD2")]
		MiddleEastFrench = 9,
		/// <summary>Refers to the Arabic version of the Gregorian calendar.</summary>
		// Token: 0x04000DD3 RID: 3539
		[Token(Token = "0x4000DD3")]
		Arabic,
		/// <summary>Refers to the transliterated English version of the Gregorian calendar.</summary>
		// Token: 0x04000DD4 RID: 3540
		[Token(Token = "0x4000DD4")]
		TransliteratedEnglish,
		/// <summary>Refers to the transliterated French version of the Gregorian calendar.</summary>
		// Token: 0x04000DD5 RID: 3541
		[Token(Token = "0x4000DD5")]
		TransliteratedFrench
	}
}
