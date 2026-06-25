using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000449 RID: 1097
	[Token(Token = "0x2000449")]
	internal sealed class ParseRecord
	{
		// Token: 0x06002318 RID: 8984 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002318")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal ParseRecord()
		{
		}

		// Token: 0x06002319 RID: 8985 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002319")]
		[Address(RVA = "0x66D630", Offset = "0x66CA30", VA = "0x1066D630")]
		internal void Init()
		{
		}

		// Token: 0x0600231A RID: 8986 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600231A")]
		[Address(RVA = "0x66D790", Offset = "0x66CB90", VA = "0x1066D790")]
		static ParseRecord()
		{
		}

		// Token: 0x040014A0 RID: 5280
		[Token(Token = "0x40014A0")]
		internal static int parseRecordIdCount;

		// Token: 0x040014A1 RID: 5281
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40014A1")]
		internal InternalParseTypeE PRparseTypeEnum;

		// Token: 0x040014A2 RID: 5282
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40014A2")]
		internal InternalObjectTypeE PRobjectTypeEnum;

		// Token: 0x040014A3 RID: 5283
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40014A3")]
		internal InternalArrayTypeE PRarrayTypeEnum;

		// Token: 0x040014A4 RID: 5284
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40014A4")]
		internal InternalMemberTypeE PRmemberTypeEnum;

		// Token: 0x040014A5 RID: 5285
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40014A5")]
		internal InternalMemberValueE PRmemberValueEnum;

		// Token: 0x040014A6 RID: 5286
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40014A6")]
		internal InternalObjectPositionE PRobjectPositionEnum;

		// Token: 0x040014A7 RID: 5287
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40014A7")]
		internal string PRname;

		// Token: 0x040014A8 RID: 5288
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40014A8")]
		internal string PRvalue;

		// Token: 0x040014A9 RID: 5289
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40014A9")]
		internal object PRvarValue;

		// Token: 0x040014AA RID: 5290
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40014AA")]
		internal string PRkeyDt;

		// Token: 0x040014AB RID: 5291
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40014AB")]
		internal Type PRdtType;

		// Token: 0x040014AC RID: 5292
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40014AC")]
		internal InternalPrimitiveTypeE PRdtTypeCode;

		// Token: 0x040014AD RID: 5293
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40014AD")]
		internal bool PRisEnum;

		// Token: 0x040014AE RID: 5294
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40014AE")]
		internal long PRobjectId;

		// Token: 0x040014AF RID: 5295
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40014AF")]
		internal long PRidRef;

		// Token: 0x040014B0 RID: 5296
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40014B0")]
		internal string PRarrayElementTypeString;

		// Token: 0x040014B1 RID: 5297
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40014B1")]
		internal Type PRarrayElementType;

		// Token: 0x040014B2 RID: 5298
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40014B2")]
		internal bool PRisArrayVariant;

		// Token: 0x040014B3 RID: 5299
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40014B3")]
		internal InternalPrimitiveTypeE PRarrayElementTypeCode;

		// Token: 0x040014B4 RID: 5300
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40014B4")]
		internal int PRrank;

		// Token: 0x040014B5 RID: 5301
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40014B5")]
		internal int[] PRlengthA;

		// Token: 0x040014B6 RID: 5302
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40014B6")]
		internal int[] PRpositionA;

		// Token: 0x040014B7 RID: 5303
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40014B7")]
		internal int[] PRlowerBoundA;

		// Token: 0x040014B8 RID: 5304
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40014B8")]
		internal int[] PRupperBoundA;

		// Token: 0x040014B9 RID: 5305
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x40014B9")]
		internal int[] PRindexMap;

		// Token: 0x040014BA RID: 5306
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40014BA")]
		internal int PRmemberIndex;

		// Token: 0x040014BB RID: 5307
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x40014BB")]
		internal int PRlinearlength;

		// Token: 0x040014BC RID: 5308
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40014BC")]
		internal int[] PRrectangularMap;

		// Token: 0x040014BD RID: 5309
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x40014BD")]
		internal bool PRisLowerBound;

		// Token: 0x040014BE RID: 5310
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x40014BE")]
		internal long PRtopId;

		// Token: 0x040014BF RID: 5311
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x40014BF")]
		internal long PRheaderId;

		// Token: 0x040014C0 RID: 5312
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40014C0")]
		internal ReadObjectInfo PRobjectInfo;

		// Token: 0x040014C1 RID: 5313
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x40014C1")]
		internal bool PRisValueTypeFixup;

		// Token: 0x040014C2 RID: 5314
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40014C2")]
		internal object PRnewObj;

		// Token: 0x040014C3 RID: 5315
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x40014C3")]
		internal object[] PRobjectA;

		// Token: 0x040014C4 RID: 5316
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x40014C4")]
		internal PrimitiveArray PRprimitiveArray;

		// Token: 0x040014C5 RID: 5317
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x40014C5")]
		internal bool PRisRegistered;

		// Token: 0x040014C6 RID: 5318
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x40014C6")]
		internal object[] PRmemberData;

		// Token: 0x040014C7 RID: 5319
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x40014C7")]
		internal SerializationInfo PRsi;

		// Token: 0x040014C8 RID: 5320
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x40014C8")]
		internal int PRnullCount;
	}
}
