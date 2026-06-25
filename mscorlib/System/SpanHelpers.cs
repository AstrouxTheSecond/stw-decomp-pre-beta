using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000078 RID: 120
	[Token(Token = "0x2000078")]
	internal static class SpanHelpers
	{
		// Token: 0x060002D5 RID: 725 RVA: 0x00003390 File Offset: 0x00001590
		[Token(Token = "0x60002D5")]
		[Address(RVA = "0x48AD30", Offset = "0x48A130", VA = "0x1048AD30")]
		public static bool IsReferenceOrContainsReferences<T>()
		{
			return default(bool);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x000033A8 File Offset: 0x000015A8
		[Token(Token = "0x60002D6")]
		[Address(RVA = "0xABB880", Offset = "0xABAC80", VA = "0x10ABB880")]
		private static bool IsReferenceOrContainsReferencesCore(Type type)
		{
			return default(bool);
		}

		// Token: 0x02000079 RID: 121
		[Token(Token = "0x2000079")]
		public static class PerTypeValues<T>
		{
			// Token: 0x060002D7 RID: 727 RVA: 0x000033C0 File Offset: 0x000015C0
			[Token(Token = "0x60002D7")]
			[Address(RVA = "0xB42490", Offset = "0xB41890", VA = "0x10B42490")]
			private static IntPtr MeasureArrayAdjustment()
			{
				return 0;
			}

			// Token: 0x060002D8 RID: 728 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60002D8")]
			[Address(RVA = "0xB42720", Offset = "0xB41B20", VA = "0x10B42720")]
			static PerTypeValues()
			{
			}

			// Token: 0x040001B8 RID: 440
			[Token(Token = "0x40001B8")]
			public static readonly bool IsReferenceOrContainsReferences;

			// Token: 0x040001B9 RID: 441
			[Token(Token = "0x40001B9")]
			public static readonly T[] EmptyArray;

			// Token: 0x040001BA RID: 442
			[Token(Token = "0x40001BA")]
			public static readonly IntPtr ArrayAdjustment;
		}
	}
}
