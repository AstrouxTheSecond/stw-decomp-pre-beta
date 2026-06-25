using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the W3C XML Schema Definition Language (XSD) schema types.</summary>
	// Token: 0x02000268 RID: 616
	[Token(Token = "0x2000268")]
	public enum XmlTypeCode
	{
		/// <summary>No type information.</summary>
		// Token: 0x04000CF5 RID: 3317
		[Token(Token = "0x4000CF5")]
		None,
		/// <summary>An item such as a node or atomic value.</summary>
		// Token: 0x04000CF6 RID: 3318
		[Token(Token = "0x4000CF6")]
		Item,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000CF7 RID: 3319
		[Token(Token = "0x4000CF7")]
		Node,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000CF8 RID: 3320
		[Token(Token = "0x4000CF8")]
		Document,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000CF9 RID: 3321
		[Token(Token = "0x4000CF9")]
		Element,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000CFA RID: 3322
		[Token(Token = "0x4000CFA")]
		Attribute,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000CFB RID: 3323
		[Token(Token = "0x4000CFB")]
		Namespace,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000CFC RID: 3324
		[Token(Token = "0x4000CFC")]
		ProcessingInstruction,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000CFD RID: 3325
		[Token(Token = "0x4000CFD")]
		Comment,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000CFE RID: 3326
		[Token(Token = "0x4000CFE")]
		Text,
		/// <summary>Any atomic value of a union.</summary>
		// Token: 0x04000CFF RID: 3327
		[Token(Token = "0x4000CFF")]
		AnyAtomicType,
		/// <summary>An untyped atomic value.</summary>
		// Token: 0x04000D00 RID: 3328
		[Token(Token = "0x4000D00")]
		UntypedAtomic,
		/// <summary>A W3C XML Schema <see langword="xs:string" /> type.</summary>
		// Token: 0x04000D01 RID: 3329
		[Token(Token = "0x4000D01")]
		String,
		/// <summary>A W3C XML Schema <see langword="xs:boolean" /> type.</summary>
		// Token: 0x04000D02 RID: 3330
		[Token(Token = "0x4000D02")]
		Boolean,
		/// <summary>A W3C XML Schema <see langword="xs:decimal" /> type.</summary>
		// Token: 0x04000D03 RID: 3331
		[Token(Token = "0x4000D03")]
		Decimal,
		/// <summary>A W3C XML Schema <see langword="xs:float" /> type.</summary>
		// Token: 0x04000D04 RID: 3332
		[Token(Token = "0x4000D04")]
		Float,
		/// <summary>A W3C XML Schema <see langword="xs:double" /> type.</summary>
		// Token: 0x04000D05 RID: 3333
		[Token(Token = "0x4000D05")]
		Double,
		/// <summary>A W3C XML Schema <see langword="xs:Duration" /> type.</summary>
		// Token: 0x04000D06 RID: 3334
		[Token(Token = "0x4000D06")]
		Duration,
		/// <summary>A W3C XML Schema <see langword="xs:dateTime" /> type.</summary>
		// Token: 0x04000D07 RID: 3335
		[Token(Token = "0x4000D07")]
		DateTime,
		/// <summary>A W3C XML Schema <see langword="xs:time" /> type.</summary>
		// Token: 0x04000D08 RID: 3336
		[Token(Token = "0x4000D08")]
		Time,
		/// <summary>A W3C XML Schema <see langword="xs:date" /> type.</summary>
		// Token: 0x04000D09 RID: 3337
		[Token(Token = "0x4000D09")]
		Date,
		/// <summary>A W3C XML Schema <see langword="xs:gYearMonth" /> type.</summary>
		// Token: 0x04000D0A RID: 3338
		[Token(Token = "0x4000D0A")]
		GYearMonth,
		/// <summary>A W3C XML Schema <see langword="xs:gYear" /> type.</summary>
		// Token: 0x04000D0B RID: 3339
		[Token(Token = "0x4000D0B")]
		GYear,
		/// <summary>A W3C XML Schema <see langword="xs:gMonthDay" /> type.</summary>
		// Token: 0x04000D0C RID: 3340
		[Token(Token = "0x4000D0C")]
		GMonthDay,
		/// <summary>A W3C XML Schema <see langword="xs:gDay" /> type.</summary>
		// Token: 0x04000D0D RID: 3341
		[Token(Token = "0x4000D0D")]
		GDay,
		/// <summary>A W3C XML Schema <see langword="xs:gMonth" /> type.</summary>
		// Token: 0x04000D0E RID: 3342
		[Token(Token = "0x4000D0E")]
		GMonth,
		/// <summary>A W3C XML Schema <see langword="xs:hexBinary" /> type.</summary>
		// Token: 0x04000D0F RID: 3343
		[Token(Token = "0x4000D0F")]
		HexBinary,
		/// <summary>A W3C XML Schema <see langword="xs:base64Binary" /> type.</summary>
		// Token: 0x04000D10 RID: 3344
		[Token(Token = "0x4000D10")]
		Base64Binary,
		/// <summary>A W3C XML Schema <see langword="xs:anyURI" /> type.</summary>
		// Token: 0x04000D11 RID: 3345
		[Token(Token = "0x4000D11")]
		AnyUri,
		/// <summary>A W3C XML Schema <see langword="xs:QName" /> type.</summary>
		// Token: 0x04000D12 RID: 3346
		[Token(Token = "0x4000D12")]
		QName,
		/// <summary>A W3C XML Schema <see langword="xs:NOTATION" /> type.</summary>
		// Token: 0x04000D13 RID: 3347
		[Token(Token = "0x4000D13")]
		Notation,
		/// <summary>A W3C XML Schema <see langword="xs:normalizedString" /> type.</summary>
		// Token: 0x04000D14 RID: 3348
		[Token(Token = "0x4000D14")]
		NormalizedString,
		/// <summary>A W3C XML Schema <see langword="xs:token" /> type.</summary>
		// Token: 0x04000D15 RID: 3349
		[Token(Token = "0x4000D15")]
		Token,
		/// <summary>A W3C XML Schema <see langword="xs:language" /> type.</summary>
		// Token: 0x04000D16 RID: 3350
		[Token(Token = "0x4000D16")]
		Language,
		/// <summary>A W3C XML Schema <see langword="xs:NMTOKEN" /> type.</summary>
		// Token: 0x04000D17 RID: 3351
		[Token(Token = "0x4000D17")]
		NmToken,
		/// <summary>A W3C XML Schema <see langword="xs:Name" /> type.</summary>
		// Token: 0x04000D18 RID: 3352
		[Token(Token = "0x4000D18")]
		Name,
		/// <summary>A W3C XML Schema <see langword="xs:NCName" /> type.</summary>
		// Token: 0x04000D19 RID: 3353
		[Token(Token = "0x4000D19")]
		NCName,
		/// <summary>A W3C XML Schema <see langword="xs:ID" /> type.</summary>
		// Token: 0x04000D1A RID: 3354
		[Token(Token = "0x4000D1A")]
		Id,
		/// <summary>A W3C XML Schema <see langword="xs:IDREF" /> type.</summary>
		// Token: 0x04000D1B RID: 3355
		[Token(Token = "0x4000D1B")]
		Idref,
		/// <summary>A W3C XML Schema <see langword="xs:ENTITY" /> type.</summary>
		// Token: 0x04000D1C RID: 3356
		[Token(Token = "0x4000D1C")]
		Entity,
		/// <summary>A W3C XML Schema <see langword="xs:integer" /> type.</summary>
		// Token: 0x04000D1D RID: 3357
		[Token(Token = "0x4000D1D")]
		Integer,
		/// <summary>A W3C XML Schema <see langword="xs:nonPositiveInteger" /> type.</summary>
		// Token: 0x04000D1E RID: 3358
		[Token(Token = "0x4000D1E")]
		NonPositiveInteger,
		/// <summary>A W3C XML Schema <see langword="xs:negativeInteger" /> type.</summary>
		// Token: 0x04000D1F RID: 3359
		[Token(Token = "0x4000D1F")]
		NegativeInteger,
		/// <summary>A W3C XML Schema <see langword="xs:long" /> type.</summary>
		// Token: 0x04000D20 RID: 3360
		[Token(Token = "0x4000D20")]
		Long,
		/// <summary>A W3C XML Schema <see langword="xs:int" /> type.</summary>
		// Token: 0x04000D21 RID: 3361
		[Token(Token = "0x4000D21")]
		Int,
		/// <summary>A W3C XML Schema <see langword="xs:short" /> type.</summary>
		// Token: 0x04000D22 RID: 3362
		[Token(Token = "0x4000D22")]
		Short,
		/// <summary>A W3C XML Schema <see langword="xs:byte" /> type.</summary>
		// Token: 0x04000D23 RID: 3363
		[Token(Token = "0x4000D23")]
		Byte,
		/// <summary>A W3C XML Schema <see langword="xs:nonNegativeInteger" /> type.</summary>
		// Token: 0x04000D24 RID: 3364
		[Token(Token = "0x4000D24")]
		NonNegativeInteger,
		/// <summary>A W3C XML Schema <see langword="xs:unsignedLong" /> type.</summary>
		// Token: 0x04000D25 RID: 3365
		[Token(Token = "0x4000D25")]
		UnsignedLong,
		/// <summary>A W3C XML Schema <see langword="xs:unsignedInt" /> type.</summary>
		// Token: 0x04000D26 RID: 3366
		[Token(Token = "0x4000D26")]
		UnsignedInt,
		/// <summary>A W3C XML Schema <see langword="xs:unsignedShort" /> type.</summary>
		// Token: 0x04000D27 RID: 3367
		[Token(Token = "0x4000D27")]
		UnsignedShort,
		/// <summary>A W3C XML Schema <see langword="xs:unsignedByte" /> type.</summary>
		// Token: 0x04000D28 RID: 3368
		[Token(Token = "0x4000D28")]
		UnsignedByte,
		/// <summary>A W3C XML Schema <see langword="xs:positiveInteger" /> type.</summary>
		// Token: 0x04000D29 RID: 3369
		[Token(Token = "0x4000D29")]
		PositiveInteger,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000D2A RID: 3370
		[Token(Token = "0x4000D2A")]
		YearMonthDuration,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000D2B RID: 3371
		[Token(Token = "0x4000D2B")]
		DayTimeDuration
	}
}
