using System;
using Cpp2IlInjected;

namespace System.Numerics
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	internal static class BigIntegerCalculator
	{
		// Token: 0x0600003D RID: 61 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x1018510", Offset = "0x1017910", VA = "0x11018510")]
		public static uint[] Add(uint[] left, uint right)
		{
			return null;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003E")]
		[Address(RVA = "0x1018380", Offset = "0x1017780", VA = "0x11018380")]
		public static uint[] Add(uint[] left, uint[] right)
		{
			return null;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600003F")]
		[Address(RVA = "0x1018460", Offset = "0x1017860", VA = "0x11018460")]
		private unsafe static void Add(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength)
		{
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000040")]
		[Address(RVA = "0x10182F0", Offset = "0x10176F0", VA = "0x110182F0")]
		private unsafe static void AddSelf(uint* left, int leftLength, uint* right, int rightLength)
		{
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000041")]
		[Address(RVA = "0x1019140", Offset = "0x1018540", VA = "0x11019140")]
		public static uint[] Subtract(uint[] left, uint right)
		{
			return null;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000042")]
		[Address(RVA = "0x1019230", Offset = "0x1018630", VA = "0x11019230")]
		public static uint[] Subtract(uint[] left, uint[] right)
		{
			return null;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000043")]
		[Address(RVA = "0x1019090", Offset = "0x1018490", VA = "0x11019090")]
		private unsafe static void Subtract(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength)
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002490 File Offset: 0x00000690
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x1018620", Offset = "0x1017A20", VA = "0x11018620")]
		public static int Compare(uint[] left, uint[] right)
		{
			return 0;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000045")]
		[Address(RVA = "0x1018EF0", Offset = "0x10182F0", VA = "0x11018EF0")]
		public static uint[] Square(uint[] value)
		{
			return null;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x1018C20", Offset = "0x1018020", VA = "0x11018C20")]
		private unsafe static void Square(uint* value, int valueLength, uint* bits, int bitsLength)
		{
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000047")]
		[Address(RVA = "0x1018A60", Offset = "0x1017E60", VA = "0x11018A60")]
		public static uint[] Multiply(uint[] left, uint right)
		{
			return null;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000048")]
		[Address(RVA = "0x1018B30", Offset = "0x1017F30", VA = "0x11018B30")]
		public static uint[] Multiply(uint[] left, uint[] right)
		{
			return null;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000049")]
		[Address(RVA = "0x10186C0", Offset = "0x1017AC0", VA = "0x110186C0")]
		private unsafe static void Multiply(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength)
		{
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600004A")]
		[Address(RVA = "0x1018FA0", Offset = "0x10183A0", VA = "0x11018FA0")]
		private unsafe static void SubtractCore(uint* left, int leftLength, uint* right, int rightLength, uint* core, int coreLength)
		{
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600004B")]
		[Address(RVA = "0x10193A0", Offset = "0x10187A0", VA = "0x110193A0")]
		static BigIntegerCalculator()
		{
		}

		// Token: 0x0400000C RID: 12
		[Token(Token = "0x400000C")]
		private static int ReducerThreshold;

		// Token: 0x0400000D RID: 13
		[Token(Token = "0x400000D")]
		private static int SquareThreshold;

		// Token: 0x0400000E RID: 14
		[Token(Token = "0x400000E")]
		private static int AllocationThreshold;

		// Token: 0x0400000F RID: 15
		[Token(Token = "0x400000F")]
		private static int MultiplyThreshold;
	}
}
