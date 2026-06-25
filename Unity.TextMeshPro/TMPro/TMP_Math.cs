using System;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000093 RID: 147
	[Token(Token = "0x2000063")]
	public static class TMP_Math
	{
		// Token: 0x0600057E RID: 1406 RVA: 0x000045F0 File Offset: 0x000027F0
		[Token(Token = "0x600050B")]
		[Address(RVA = "0x346CD0", Offset = "0x3460D0", VA = "0x10346CD0")]
		public static bool Approximately(float a, float b)
		{
			return default(bool);
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00004608 File Offset: 0x00002808
		[Token(Token = "0x600050C")]
		[Address(RVA = "0x346D10", Offset = "0x346110", VA = "0x10346D10")]
		public static int Mod(int a, int b)
		{
			return 0;
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600050D")]
		[Address(RVA = "0x346D30", Offset = "0x346130", VA = "0x10346D30")]
		static TMP_Math()
		{
		}

		// Token: 0x04000524 RID: 1316
		[Token(Token = "0x400048F")]
		public const float FLOAT_MAX = 32767f;

		// Token: 0x04000525 RID: 1317
		[Token(Token = "0x4000490")]
		public const float FLOAT_MIN = -32767f;

		// Token: 0x04000526 RID: 1318
		[Token(Token = "0x4000491")]
		public const int INT_MAX = 2147483647;

		// Token: 0x04000527 RID: 1319
		[Token(Token = "0x4000492")]
		public const int INT_MIN = -2147483647;

		// Token: 0x04000528 RID: 1320
		[Token(Token = "0x4000493")]
		public const float FLOAT_UNSET = -32767f;

		// Token: 0x04000529 RID: 1321
		[Token(Token = "0x4000494")]
		public const int INT_UNSET = -32767;

		// Token: 0x0400052A RID: 1322
		[Token(Token = "0x4000495")]
		public static Vector2 MAX_16BIT;

		// Token: 0x0400052B RID: 1323
		[Token(Token = "0x4000496")]
		public static Vector2 MIN_16BIT;
	}
}
