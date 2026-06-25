using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000078 RID: 120
	[Token(Token = "0x2000059")]
	public static class Compression
	{
		// Token: 0x0600039A RID: 922 RVA: 0x00003498 File Offset: 0x00001698
		[Token(Token = "0x6000353")]
		[Address(RVA = "0x62D770", Offset = "0x62CB70", VA = "0x1062D770")]
		public static bool ScaleToLong(float value, float precision, out long result)
		{
			return default(bool);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x000034B0 File Offset: 0x000016B0
		[Token(Token = "0x6000354")]
		[Address(RVA = "0x62D6F0", Offset = "0x62CAF0", VA = "0x1062D6F0")]
		public static bool ScaleToLong(Vector3 value, float precision, out long x, out long y, out long z)
		{
			return default(bool);
		}

		// Token: 0x0600039C RID: 924 RVA: 0x000034C8 File Offset: 0x000016C8
		[Token(Token = "0x6000355")]
		[Address(RVA = "0x62D8F0", Offset = "0x62CCF0", VA = "0x1062D8F0")]
		public static bool ScaleToLong(Vector3 value, float precision, out Vector3Long quantized)
		{
			return default(bool);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x000034E0 File Offset: 0x000016E0
		[Token(Token = "0x6000356")]
		[Address(RVA = "0x62D5F0", Offset = "0x62C9F0", VA = "0x1062D5F0")]
		public static float ScaleToFloat(long value, float precision)
		{
			return 0f;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x000034F8 File Offset: 0x000016F8
		[Token(Token = "0x6000357")]
		[Address(RVA = "0x62D670", Offset = "0x62CA70", VA = "0x1062D670")]
		public static Vector3 ScaleToFloat(long x, long y, long z, float precision)
		{
			return default(Vector3);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00003510 File Offset: 0x00001710
		[Token(Token = "0x6000358")]
		[Address(RVA = "0x2EE110", Offset = "0x2ED510", VA = "0x102EE110")]
		public static Vector3 ScaleToFloat(Vector3Long value, float precision)
		{
			return default(Vector3);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00003528 File Offset: 0x00001728
		[Token(Token = "0x6000359")]
		[Address(RVA = "0x62D5B0", Offset = "0x62C9B0", VA = "0x1062D5B0")]
		public static ushort ScaleFloatToUShort(float value, float minValue, float maxValue, ushort minTarget, ushort maxTarget)
		{
			return 0;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00003540 File Offset: 0x00001740
		[Token(Token = "0x600035A")]
		[Address(RVA = "0x62D9D0", Offset = "0x62CDD0", VA = "0x1062D9D0")]
		public static float ScaleUShortToFloat(ushort value, ushort minValue, ushort maxValue, float minTarget, float maxTarget)
		{
			return 0f;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00003558 File Offset: 0x00001758
		[Token(Token = "0x600035B")]
		[Address(RVA = "0x62D280", Offset = "0x62C680", VA = "0x1062D280")]
		public static int LargestAbsoluteComponentIndex(Vector4 value, out float largestAbs, out Vector3 withoutLargest)
		{
			return 0;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00003570 File Offset: 0x00001770
		[Token(Token = "0x600035C")]
		[Address(RVA = "0x62D480", Offset = "0x62C880", VA = "0x1062D480")]
		private static float QuaternionElement(Quaternion q, int element)
		{
			return 0f;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00003588 File Offset: 0x00001788
		[Token(Token = "0x600035D")]
		[Address(RVA = "0x62C770", Offset = "0x62BB70", VA = "0x1062C770")]
		public static uint CompressQuaternion(Quaternion q)
		{
			return 0U;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x000035A0 File Offset: 0x000017A0
		[Token(Token = "0x600035E")]
		[Address(RVA = "0x62D4C0", Offset = "0x62C8C0", VA = "0x1062D4C0")]
		private static Quaternion QuaternionNormalizeSafe(Quaternion value)
		{
			return default(Quaternion);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x000035B8 File Offset: 0x000017B8
		[Token(Token = "0x600035F")]
		[Address(RVA = "0x62CCF0", Offset = "0x62C0F0", VA = "0x1062CCF0")]
		public static Quaternion DecompressQuaternion(uint data)
		{
			return default(Quaternion);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000360")]
		[Address(RVA = "0x62C920", Offset = "0x62BD20", VA = "0x1062C920")]
		public static void CompressVarUInt(NetworkWriter writer, ulong value)
		{
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000361")]
		[Address(RVA = "0x62C8F0", Offset = "0x62BCF0", VA = "0x1062C8F0")]
		public static void CompressVarInt(NetworkWriter writer, long i)
		{
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x000035D0 File Offset: 0x000017D0
		[Token(Token = "0x6000362")]
		[Address(RVA = "0x62CFE0", Offset = "0x62C3E0", VA = "0x1062CFE0")]
		public static ulong DecompressVarUInt(NetworkReader reader)
		{
			return 0UL;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x000035E8 File Offset: 0x000017E8
		[Token(Token = "0x6000363")]
		[Address(RVA = "0x62CFB0", Offset = "0x62C3B0", VA = "0x1062CFB0")]
		public static long DecompressVarInt(NetworkReader reader)
		{
			return 0L;
		}

		// Token: 0x0400014C RID: 332
		[Token(Token = "0x4000108")]
		private const float QuaternionMinRange = -0.707107f;

		// Token: 0x0400014D RID: 333
		[Token(Token = "0x4000109")]
		private const float QuaternionMaxRange = 0.707107f;

		// Token: 0x0400014E RID: 334
		[Token(Token = "0x400010A")]
		private const ushort TenBitsMax = 1023;
	}
}
