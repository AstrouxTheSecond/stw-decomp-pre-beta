using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000062 RID: 98
	[Token(Token = "0x2000062")]
	internal sealed class Operators
	{
		// Token: 0x060005BE RID: 1470 RVA: 0x000039BC File Offset: 0x00001BBC
		[Token(Token = "0x60005BE")]
		[Address(RVA = "0x4D52C0", Offset = "0x4D46C0", VA = "0x104D52C0")]
		internal static bool IsArithmetical(int op)
		{
			return default(bool);
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x000039D4 File Offset: 0x00001BD4
		[Token(Token = "0x60005BF")]
		[Address(RVA = "0x4D52F0", Offset = "0x4D46F0", VA = "0x104D52F0")]
		internal static bool IsLogical(int op)
		{
			return default(bool);
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x000039EC File Offset: 0x00001BEC
		[Token(Token = "0x60005C0")]
		[Address(RVA = "0x4D5320", Offset = "0x4D4720", VA = "0x104D5320")]
		internal static bool IsRelational(int op)
		{
			return default(bool);
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00003A04 File Offset: 0x00001C04
		[Token(Token = "0x60005C1")]
		[Address(RVA = "0x4D5340", Offset = "0x4D4740", VA = "0x104D5340")]
		internal static int Priority(int op)
		{
			return 0;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C2")]
		[Address(RVA = "0x4D53F0", Offset = "0x4D47F0", VA = "0x104D53F0")]
		internal static string ToString(int op)
		{
			return null;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60005C3")]
		[Address(RVA = "0x4D54A0", Offset = "0x4D48A0", VA = "0x104D54A0")]
		static Operators()
		{
		}

		// Token: 0x0400021B RID: 539
		[Token(Token = "0x400021B")]
		private static readonly int[] s_priority;

		// Token: 0x0400021C RID: 540
		[Token(Token = "0x400021C")]
		private static readonly string[] s_looks;
	}
}
