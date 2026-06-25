using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace Unity.Collections.LowLevel.Unsafe
{
	// Token: 0x02000022 RID: 34
	[Token(Token = "0x2000022")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x3F840", Offset = "0x3EC40")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x3F840", Offset = "0x3EC40")]
	public static class UnsafeUtility
	{
		// Token: 0x06000029 RID: 41 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000029")]
		[Address(RVA = "0xA9D580", Offset = "0xA9C980", VA = "0x10A9D580")]
		[ThreadSafe]
		public unsafe static void Free(void* memory, Allocator allocator)
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002A")]
		[Address(RVA = "0xA9D8F0", Offset = "0xA9CCF0", VA = "0x10A9D8F0")]
		[ThreadSafe]
		public unsafe static void MemCpy(void* destination, void* source, long size)
		{
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002130 File Offset: 0x00000330
		[Token(Token = "0x600002B")]
		[Address(RVA = "0xA9D930", Offset = "0xA9CD30", VA = "0x10A9D930")]
		[ThreadSafe]
		public static int SizeOf(Type type)
		{
			return 0;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002148 File Offset: 0x00000348
		[Token(Token = "0x600002C")]
		[Address(RVA = "0xA9D8C0", Offset = "0xA9CCC0", VA = "0x10A9D8C0")]
		[ThreadSafe]
		public static bool IsBlittable(Type type)
		{
			return default(bool);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002160 File Offset: 0x00000360
		[Token(Token = "0x600002D")]
		[Address(RVA = "0xA9D860", Offset = "0xA9CC60", VA = "0x10A9D860")]
		private static bool IsBlittableValueType(Type t)
		{
			return default(bool);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600002E")]
		[Address(RVA = "0xA9D610", Offset = "0xA9CA10", VA = "0x10A9D610")]
		private static string GetReasonForTypeNonBlittableImpl(Type t, string name)
		{
			return null;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002178 File Offset: 0x00000378
		[Token(Token = "0x600002F")]
		[Address(RVA = "0xA9D7D0", Offset = "0xA9CBD0", VA = "0x10A9D7D0")]
		internal static bool IsArrayBlittable(Array arr)
		{
			return default(bool);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000030")]
		[Address(RVA = "0xA9D5B0", Offset = "0xA9C9B0", VA = "0x10A9D5B0")]
		internal static string GetReasonForArrayNonBlittable(Array arr)
		{
			return null;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000031")]
		[Address(RVA = "0xBE2610", Offset = "0xBE1A10", VA = "0x10BE2610")]
		public unsafe static T ReadArrayElement<T>(void* source, int index)
		{
			return null;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x279820", Offset = "0x278C20", VA = "0x10279820")]
		public unsafe static void WriteArrayElement<T>(void* destination, int index, T value)
		{
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002190 File Offset: 0x00000390
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x5AB8D0", Offset = "0x5AACD0", VA = "0x105AB8D0")]
		public static int EnumToInt<T>(T enumValue) where T : struct, IConvertible
		{
			return 0;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000034")]
		[Address(RVA = "0x2797F0", Offset = "0x278BF0", VA = "0x102797F0")]
		private static void InternalEnumToInt<T>(ref T enumValue, ref int intValue)
		{
		}
	}
}
