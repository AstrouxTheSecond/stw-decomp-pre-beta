using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200013A RID: 314
	[Token(Token = "0x200013A")]
	internal enum ExceptionResource
	{
		// Token: 0x040004D4 RID: 1236
		[Token(Token = "0x40004D4")]
		Argument_ImplementIComparable,
		// Token: 0x040004D5 RID: 1237
		[Token(Token = "0x40004D5")]
		Argument_InvalidType,
		// Token: 0x040004D6 RID: 1238
		[Token(Token = "0x40004D6")]
		Argument_InvalidArgumentForComparison,
		// Token: 0x040004D7 RID: 1239
		[Token(Token = "0x40004D7")]
		Argument_InvalidRegistryKeyPermissionCheck,
		// Token: 0x040004D8 RID: 1240
		[Token(Token = "0x40004D8")]
		ArgumentOutOfRange_NeedNonNegNum,
		// Token: 0x040004D9 RID: 1241
		[Token(Token = "0x40004D9")]
		Arg_ArrayPlusOffTooSmall,
		// Token: 0x040004DA RID: 1242
		[Token(Token = "0x40004DA")]
		Arg_NonZeroLowerBound,
		// Token: 0x040004DB RID: 1243
		[Token(Token = "0x40004DB")]
		Arg_RankMultiDimNotSupported,
		// Token: 0x040004DC RID: 1244
		[Token(Token = "0x40004DC")]
		Arg_RegKeyDelHive,
		// Token: 0x040004DD RID: 1245
		[Token(Token = "0x40004DD")]
		Arg_RegKeyStrLenBug,
		// Token: 0x040004DE RID: 1246
		[Token(Token = "0x40004DE")]
		Arg_RegSetStrArrNull,
		// Token: 0x040004DF RID: 1247
		[Token(Token = "0x40004DF")]
		Arg_RegSetMismatchedKind,
		// Token: 0x040004E0 RID: 1248
		[Token(Token = "0x40004E0")]
		Arg_RegSubKeyAbsent,
		// Token: 0x040004E1 RID: 1249
		[Token(Token = "0x40004E1")]
		Arg_RegSubKeyValueAbsent,
		// Token: 0x040004E2 RID: 1250
		[Token(Token = "0x40004E2")]
		Argument_AddingDuplicate,
		// Token: 0x040004E3 RID: 1251
		[Token(Token = "0x40004E3")]
		Serialization_InvalidOnDeser,
		// Token: 0x040004E4 RID: 1252
		[Token(Token = "0x40004E4")]
		Serialization_MissingKeys,
		// Token: 0x040004E5 RID: 1253
		[Token(Token = "0x40004E5")]
		Serialization_NullKey,
		// Token: 0x040004E6 RID: 1254
		[Token(Token = "0x40004E6")]
		Argument_InvalidArrayType,
		// Token: 0x040004E7 RID: 1255
		[Token(Token = "0x40004E7")]
		NotSupported_KeyCollectionSet,
		// Token: 0x040004E8 RID: 1256
		[Token(Token = "0x40004E8")]
		NotSupported_ValueCollectionSet,
		// Token: 0x040004E9 RID: 1257
		[Token(Token = "0x40004E9")]
		ArgumentOutOfRange_SmallCapacity,
		// Token: 0x040004EA RID: 1258
		[Token(Token = "0x40004EA")]
		ArgumentOutOfRange_Index,
		// Token: 0x040004EB RID: 1259
		[Token(Token = "0x40004EB")]
		Argument_InvalidOffLen,
		// Token: 0x040004EC RID: 1260
		[Token(Token = "0x40004EC")]
		Argument_ItemNotExist,
		// Token: 0x040004ED RID: 1261
		[Token(Token = "0x40004ED")]
		ArgumentOutOfRange_Count,
		// Token: 0x040004EE RID: 1262
		[Token(Token = "0x40004EE")]
		ArgumentOutOfRange_InvalidThreshold,
		// Token: 0x040004EF RID: 1263
		[Token(Token = "0x40004EF")]
		ArgumentOutOfRange_ListInsert,
		// Token: 0x040004F0 RID: 1264
		[Token(Token = "0x40004F0")]
		NotSupported_ReadOnlyCollection,
		// Token: 0x040004F1 RID: 1265
		[Token(Token = "0x40004F1")]
		InvalidOperation_CannotRemoveFromStackOrQueue,
		// Token: 0x040004F2 RID: 1266
		[Token(Token = "0x40004F2")]
		InvalidOperation_EmptyQueue,
		// Token: 0x040004F3 RID: 1267
		[Token(Token = "0x40004F3")]
		InvalidOperation_EnumOpCantHappen,
		// Token: 0x040004F4 RID: 1268
		[Token(Token = "0x40004F4")]
		InvalidOperation_EnumFailedVersion,
		// Token: 0x040004F5 RID: 1269
		[Token(Token = "0x40004F5")]
		InvalidOperation_EmptyStack,
		// Token: 0x040004F6 RID: 1270
		[Token(Token = "0x40004F6")]
		ArgumentOutOfRange_BiggerThanCollection,
		// Token: 0x040004F7 RID: 1271
		[Token(Token = "0x40004F7")]
		InvalidOperation_EnumNotStarted,
		// Token: 0x040004F8 RID: 1272
		[Token(Token = "0x40004F8")]
		InvalidOperation_EnumEnded,
		// Token: 0x040004F9 RID: 1273
		[Token(Token = "0x40004F9")]
		NotSupported_SortedListNestedWrite,
		// Token: 0x040004FA RID: 1274
		[Token(Token = "0x40004FA")]
		InvalidOperation_NoValue,
		// Token: 0x040004FB RID: 1275
		[Token(Token = "0x40004FB")]
		InvalidOperation_RegRemoveSubKey,
		// Token: 0x040004FC RID: 1276
		[Token(Token = "0x40004FC")]
		Security_RegistryPermission,
		// Token: 0x040004FD RID: 1277
		[Token(Token = "0x40004FD")]
		UnauthorizedAccess_RegistryNoWrite,
		// Token: 0x040004FE RID: 1278
		[Token(Token = "0x40004FE")]
		ObjectDisposed_RegKeyClosed,
		// Token: 0x040004FF RID: 1279
		[Token(Token = "0x40004FF")]
		NotSupported_InComparableType,
		// Token: 0x04000500 RID: 1280
		[Token(Token = "0x4000500")]
		Argument_InvalidRegistryOptionsCheck,
		// Token: 0x04000501 RID: 1281
		[Token(Token = "0x4000501")]
		Argument_InvalidRegistryViewCheck
	}
}
