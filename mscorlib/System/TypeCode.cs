using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Specifies the type of an object.</summary>
	// Token: 0x02000198 RID: 408
	[Token(Token = "0x2000198")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum TypeCode
	{
		/// <summary>A null reference.</summary>
		// Token: 0x0400084C RID: 2124
		[Token(Token = "0x400084C")]
		Empty,
		/// <summary>A general type representing any reference or value type not explicitly represented by another <see langword="TypeCode" />.</summary>
		// Token: 0x0400084D RID: 2125
		[Token(Token = "0x400084D")]
		Object,
		/// <summary>A database null (column) value.</summary>
		// Token: 0x0400084E RID: 2126
		[Token(Token = "0x400084E")]
		DBNull,
		/// <summary>A simple type representing Boolean values of <see langword="true" /> or <see langword="false" />.</summary>
		// Token: 0x0400084F RID: 2127
		[Token(Token = "0x400084F")]
		Boolean,
		/// <summary>An integral type representing unsigned 16-bit integers with values between 0 and 65535. The set of possible values for the <see cref="F:System.TypeCode.Char" /> type corresponds to the Unicode character set.</summary>
		// Token: 0x04000850 RID: 2128
		[Token(Token = "0x4000850")]
		Char,
		/// <summary>An integral type representing signed 8-bit integers with values between -128 and 127.</summary>
		// Token: 0x04000851 RID: 2129
		[Token(Token = "0x4000851")]
		SByte,
		/// <summary>An integral type representing unsigned 8-bit integers with values between 0 and 255.</summary>
		// Token: 0x04000852 RID: 2130
		[Token(Token = "0x4000852")]
		Byte,
		/// <summary>An integral type representing signed 16-bit integers with values between -32768 and 32767.</summary>
		// Token: 0x04000853 RID: 2131
		[Token(Token = "0x4000853")]
		Int16,
		/// <summary>An integral type representing unsigned 16-bit integers with values between 0 and 65535.</summary>
		// Token: 0x04000854 RID: 2132
		[Token(Token = "0x4000854")]
		UInt16,
		/// <summary>An integral type representing signed 32-bit integers with values between -2147483648 and 2147483647.</summary>
		// Token: 0x04000855 RID: 2133
		[Token(Token = "0x4000855")]
		Int32,
		/// <summary>An integral type representing unsigned 32-bit integers with values between 0 and 4294967295.</summary>
		// Token: 0x04000856 RID: 2134
		[Token(Token = "0x4000856")]
		UInt32,
		/// <summary>An integral type representing signed 64-bit integers with values between -9223372036854775808 and 9223372036854775807.</summary>
		// Token: 0x04000857 RID: 2135
		[Token(Token = "0x4000857")]
		Int64,
		/// <summary>An integral type representing unsigned 64-bit integers with values between 0 and 18446744073709551615.</summary>
		// Token: 0x04000858 RID: 2136
		[Token(Token = "0x4000858")]
		UInt64,
		/// <summary>A floating point type representing values ranging from approximately 1.5 x 10 -45 to 3.4 x 10 38 with a precision of 7 digits.</summary>
		// Token: 0x04000859 RID: 2137
		[Token(Token = "0x4000859")]
		Single,
		/// <summary>A floating point type representing values ranging from approximately 5.0 x 10 -324 to 1.7 x 10 308 with a precision of 15-16 digits.</summary>
		// Token: 0x0400085A RID: 2138
		[Token(Token = "0x400085A")]
		Double,
		/// <summary>A simple type representing values ranging from 1.0 x 10 -28 to approximately 7.9 x 10 28 with 28-29 significant digits.</summary>
		// Token: 0x0400085B RID: 2139
		[Token(Token = "0x400085B")]
		Decimal,
		/// <summary>A type representing a date and time value.</summary>
		// Token: 0x0400085C RID: 2140
		[Token(Token = "0x400085C")]
		DateTime,
		/// <summary>A sealed class type representing Unicode character strings.</summary>
		// Token: 0x0400085D RID: 2141
		[Token(Token = "0x400085D")]
		String = 18
	}
}
