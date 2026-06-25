using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000614 RID: 1556
	[Token(Token = "0x2000614")]
	internal enum TraceLoggingDataType
	{
		// Token: 0x040018A1 RID: 6305
		[Token(Token = "0x40018A1")]
		Nil,
		// Token: 0x040018A2 RID: 6306
		[Token(Token = "0x40018A2")]
		Utf16String,
		// Token: 0x040018A3 RID: 6307
		[Token(Token = "0x40018A3")]
		MbcsString,
		// Token: 0x040018A4 RID: 6308
		[Token(Token = "0x40018A4")]
		Int8,
		// Token: 0x040018A5 RID: 6309
		[Token(Token = "0x40018A5")]
		UInt8,
		// Token: 0x040018A6 RID: 6310
		[Token(Token = "0x40018A6")]
		Int16,
		// Token: 0x040018A7 RID: 6311
		[Token(Token = "0x40018A7")]
		UInt16,
		// Token: 0x040018A8 RID: 6312
		[Token(Token = "0x40018A8")]
		Int32,
		// Token: 0x040018A9 RID: 6313
		[Token(Token = "0x40018A9")]
		UInt32,
		// Token: 0x040018AA RID: 6314
		[Token(Token = "0x40018AA")]
		Int64,
		// Token: 0x040018AB RID: 6315
		[Token(Token = "0x40018AB")]
		UInt64,
		// Token: 0x040018AC RID: 6316
		[Token(Token = "0x40018AC")]
		Float,
		// Token: 0x040018AD RID: 6317
		[Token(Token = "0x40018AD")]
		Double,
		// Token: 0x040018AE RID: 6318
		[Token(Token = "0x40018AE")]
		Boolean32,
		// Token: 0x040018AF RID: 6319
		[Token(Token = "0x40018AF")]
		Binary,
		// Token: 0x040018B0 RID: 6320
		[Token(Token = "0x40018B0")]
		Guid,
		// Token: 0x040018B1 RID: 6321
		[Token(Token = "0x40018B1")]
		FileTime = 17,
		// Token: 0x040018B2 RID: 6322
		[Token(Token = "0x40018B2")]
		SystemTime,
		// Token: 0x040018B3 RID: 6323
		[Token(Token = "0x40018B3")]
		HexInt32 = 20,
		// Token: 0x040018B4 RID: 6324
		[Token(Token = "0x40018B4")]
		HexInt64,
		// Token: 0x040018B5 RID: 6325
		[Token(Token = "0x40018B5")]
		CountedUtf16String,
		// Token: 0x040018B6 RID: 6326
		[Token(Token = "0x40018B6")]
		CountedMbcsString,
		// Token: 0x040018B7 RID: 6327
		[Token(Token = "0x40018B7")]
		Struct,
		// Token: 0x040018B8 RID: 6328
		[Token(Token = "0x40018B8")]
		Char16 = 518,
		// Token: 0x040018B9 RID: 6329
		[Token(Token = "0x40018B9")]
		Char8 = 516,
		// Token: 0x040018BA RID: 6330
		[Token(Token = "0x40018BA")]
		Boolean8 = 772,
		// Token: 0x040018BB RID: 6331
		[Token(Token = "0x40018BB")]
		HexInt8 = 1028,
		// Token: 0x040018BC RID: 6332
		[Token(Token = "0x40018BC")]
		HexInt16 = 1030,
		// Token: 0x040018BD RID: 6333
		[Token(Token = "0x40018BD")]
		Utf16Xml = 2817,
		// Token: 0x040018BE RID: 6334
		[Token(Token = "0x40018BE")]
		MbcsXml,
		// Token: 0x040018BF RID: 6335
		[Token(Token = "0x40018BF")]
		CountedUtf16Xml = 2838,
		// Token: 0x040018C0 RID: 6336
		[Token(Token = "0x40018C0")]
		CountedMbcsXml,
		// Token: 0x040018C1 RID: 6337
		[Token(Token = "0x40018C1")]
		Utf16Json = 3073,
		// Token: 0x040018C2 RID: 6338
		[Token(Token = "0x40018C2")]
		MbcsJson,
		// Token: 0x040018C3 RID: 6339
		[Token(Token = "0x40018C3")]
		CountedUtf16Json = 3094,
		// Token: 0x040018C4 RID: 6340
		[Token(Token = "0x40018C4")]
		CountedMbcsJson,
		// Token: 0x040018C5 RID: 6341
		[Token(Token = "0x40018C5")]
		HResult = 3847
	}
}
