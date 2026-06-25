using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000096 RID: 150
	[Token(Token = "0x2000096")]
	internal static class StyleSheetCache
	{
		// Token: 0x060002DF RID: 735 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DF")]
		[Address(RVA = "0x375BD0", Offset = "0x374FD0", VA = "0x10375BD0")]
		static StyleSheetCache()
		{
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00003348 File Offset: 0x00001548
		[Token(Token = "0x60002E0")]
		[Address(RVA = "0x375B00", Offset = "0x374F00", VA = "0x10375B00")]
		internal static StyleValue GetInitialValue(StylePropertyID propertyId)
		{
			return default(StyleValue);
		}

		// Token: 0x04000161 RID: 353
		[Token(Token = "0x4000161")]
		private static StyleSheetCache.SheetHandleKeyComparer s_Comparer;

		// Token: 0x04000162 RID: 354
		[Token(Token = "0x4000162")]
		private static Dictionary<StyleSheetCache.SheetHandleKey, int> s_EnumToIntCache;

		// Token: 0x04000163 RID: 355
		[Token(Token = "0x4000163")]
		private static Dictionary<StyleSheetCache.SheetHandleKey, StylePropertyID[]> s_RulePropertyIDsCache;

		// Token: 0x04000164 RID: 356
		[Token(Token = "0x4000164")]
		private static Dictionary<string, StylePropertyID> s_NameToIDCache;

		// Token: 0x04000165 RID: 357
		[Token(Token = "0x4000165")]
		private static StyleValue[] s_InitialStyleValues;

		// Token: 0x04000166 RID: 358
		[Token(Token = "0x4000166")]
		private static Dictionary<string, string> s_DeprecatedNames;

		// Token: 0x02000097 RID: 151
		[Token(Token = "0x2000097")]
		private struct SheetHandleKey
		{
			// Token: 0x04000167 RID: 359
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000167")]
			public readonly int sheetInstanceID;

			// Token: 0x04000168 RID: 360
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000168")]
			public readonly int index;
		}

		// Token: 0x02000098 RID: 152
		[Token(Token = "0x2000098")]
		private class SheetHandleKeyComparer : IEqualityComparer<StyleSheetCache.SheetHandleKey>
		{
			// Token: 0x060002E1 RID: 737 RVA: 0x00003360 File Offset: 0x00001560
			[Token(Token = "0x60002E1")]
			[Address(RVA = "0x374E40", Offset = "0x374240", VA = "0x10374E40", Slot = "4")]
			public bool Equals(StyleSheetCache.SheetHandleKey x, StyleSheetCache.SheetHandleKey y)
			{
				return default(bool);
			}

			// Token: 0x060002E2 RID: 738 RVA: 0x00003378 File Offset: 0x00001578
			[Token(Token = "0x60002E2")]
			[Address(RVA = "0x374E60", Offset = "0x374260", VA = "0x10374E60", Slot = "5")]
			public int GetHashCode(StyleSheetCache.SheetHandleKey key)
			{
				return 0;
			}

			// Token: 0x060002E3 RID: 739 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60002E3")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public SheetHandleKeyComparer()
			{
			}
		}
	}
}
