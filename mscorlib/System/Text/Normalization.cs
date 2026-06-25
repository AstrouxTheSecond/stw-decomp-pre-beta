using System;
using Cpp2IlInjected;

namespace System.Text
{
	// Token: 0x020001E2 RID: 482
	[Token(Token = "0x20001E2")]
	internal class Normalization
	{
		// Token: 0x060011F7 RID: 4599 RVA: 0x0000E1C0 File Offset: 0x0000C3C0
		[Token(Token = "0x60011F7")]
		[Address(RVA = "0xB8C280", Offset = "0xB8B680", VA = "0x10B8C280")]
		private static uint PropValue(int cp)
		{
			return 0U;
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x0000E1D8 File Offset: 0x0000C3D8
		[Token(Token = "0x60011F8")]
		[Address(RVA = "0xB8B030", Offset = "0xB8A430", VA = "0x10B8B030")]
		private static int CharMapIdx(int cp)
		{
			return 0;
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x0000E1F0 File Offset: 0x0000C3F0
		[Token(Token = "0x60011F9")]
		[Address(RVA = "0xB8BEA0", Offset = "0xB8B2A0", VA = "0x10B8BEA0")]
		private static byte GetCombiningClass(int c)
		{
			return 0;
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x0000E208 File Offset: 0x0000C408
		[Token(Token = "0x60011FA")]
		[Address(RVA = "0xB8BF30", Offset = "0xB8B330", VA = "0x10B8BF30")]
		private static int GetPrimaryCompositeFromMapIndex(int src)
		{
			return 0;
		}

		// Token: 0x060011FB RID: 4603 RVA: 0x0000E220 File Offset: 0x0000C420
		[Token(Token = "0x60011FB")]
		[Address(RVA = "0xB8BFD0", Offset = "0xB8B3D0", VA = "0x10B8BFD0")]
		private static int GetPrimaryCompositeHelperIndex(int cp)
		{
			return 0;
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60011FC")]
		[Address(RVA = "0xB8B480", Offset = "0xB8A880", VA = "0x10B8B480")]
		private static string Compose(string source, int checkType)
		{
			return null;
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60011FD")]
		[Address(RVA = "0xB8B370", Offset = "0xB8A770", VA = "0x10B8B370")]
		private static StringBuilder Combine(string source, int start, int checkType)
		{
			return null;
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011FE")]
		[Address(RVA = "0xB8B280", Offset = "0xB8A680", VA = "0x10B8B280")]
		private static void Combine(StringBuilder sb, int i, int checkType)
		{
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x0000E238 File Offset: 0x0000C438
		[Token(Token = "0x60011FF")]
		[Address(RVA = "0xB8B0B0", Offset = "0xB8A4B0", VA = "0x10B8B0B0")]
		private static int CombineHangul(StringBuilder sb, string s, int current)
		{
			return 0;
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x0000E250 File Offset: 0x0000C450
		[Token(Token = "0x6001200")]
		[Address(RVA = "0xB8B9E0", Offset = "0xB8ADE0", VA = "0x10B8B9E0")]
		private static int Fetch(StringBuilder sb, string s, int i)
		{
			return 0;
		}

		// Token: 0x06001201 RID: 4609 RVA: 0x0000E268 File Offset: 0x0000C468
		[Token(Token = "0x6001201")]
		[Address(RVA = "0xB8C6F0", Offset = "0xB8BAF0", VA = "0x10B8C6F0")]
		private static int TryComposeWithPreviousStarter(StringBuilder sb, string s, int current)
		{
			return 0;
		}

		// Token: 0x06001202 RID: 4610 RVA: 0x0000E280 File Offset: 0x0000C480
		[Token(Token = "0x6001202")]
		[Address(RVA = "0xB8CA50", Offset = "0xB8BE50", VA = "0x10B8CA50")]
		private static int TryCompose(int i, int starter, int candidate)
		{
			return 0;
		}

		// Token: 0x06001203 RID: 4611 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001203")]
		[Address(RVA = "0xB8B840", Offset = "0xB8AC40", VA = "0x10B8B840")]
		private static string Decompose(string source, int checkType)
		{
			return null;
		}

		// Token: 0x06001204 RID: 4612 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001204")]
		[Address(RVA = "0xB8B8C0", Offset = "0xB8ACC0", VA = "0x10B8B8C0")]
		private static void Decompose(string source, ref StringBuilder sb, int checkType)
		{
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001205")]
		[Address(RVA = "0xB8C470", Offset = "0xB8B870", VA = "0x10B8C470")]
		private static void ReorderCanonical(string src, ref StringBuilder sb, int start)
		{
		}

		// Token: 0x06001206 RID: 4614 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001206")]
		[Address(RVA = "0xB8B660", Offset = "0xB8AA60", VA = "0x10B8B660")]
		private static void DecomposeChar(ref StringBuilder sb, ref int[] buf, string s, int i, int checkType, ref int start)
		{
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x0000E298 File Offset: 0x0000C498
		[Token(Token = "0x6001207")]
		[Address(RVA = "0xB8C300", Offset = "0xB8B700", VA = "0x10B8C300")]
		public static NormalizationCheck QuickCheck(char c, int type)
		{
			return NormalizationCheck.Yes;
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x0000E2B0 File Offset: 0x0000C4B0
		[Token(Token = "0x6001208")]
		[Address(RVA = "0xB8BA20", Offset = "0xB8AE20", VA = "0x10B8BA20")]
		private static int GetCanonicalHangul(int s, int[] buf, int bufIdx)
		{
			return 0;
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x0000E2C8 File Offset: 0x0000C4C8
		[Token(Token = "0x6001209")]
		[Address(RVA = "0xB8BB50", Offset = "0xB8AF50", VA = "0x10B8BB50")]
		private static int GetCanonical(int c, int[] buf, int bufIdx, int checkType)
		{
			return 0;
		}

		// Token: 0x0600120A RID: 4618 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600120A")]
		[Address(RVA = "0xB8C170", Offset = "0xB8B570", VA = "0x10B8C170")]
		public static string Normalize(string source, NormalizationForm normalizationForm)
		{
			return null;
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600120B")]
		[Address(RVA = "0xB8C070", Offset = "0xB8B470", VA = "0x10B8C070")]
		public static string Normalize(string source, int type)
		{
			return null;
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600120C")]
		[Address(RVA = "0xB8CD50", Offset = "0xB8C150", VA = "0x10B8CD50")]
		private static void load_normalization_resource(out IntPtr props, out IntPtr mappedChars, out IntPtr charMapIndex, out IntPtr helperIndex, out IntPtr mapIdxToComposite, out IntPtr combiningClass)
		{
		}

		// Token: 0x0600120D RID: 4621 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600120D")]
		[Address(RVA = "0xB8CB80", Offset = "0xB8BF80", VA = "0x10B8CB80")]
		static Normalization()
		{
		}

		// Token: 0x04000974 RID: 2420
		[Token(Token = "0x4000974")]
		private unsafe static byte* props;

		// Token: 0x04000975 RID: 2421
		[Token(Token = "0x4000975")]
		private unsafe static int* mappedChars;

		// Token: 0x04000976 RID: 2422
		[Token(Token = "0x4000976")]
		private unsafe static short* charMapIndex;

		// Token: 0x04000977 RID: 2423
		[Token(Token = "0x4000977")]
		private unsafe static short* helperIndex;

		// Token: 0x04000978 RID: 2424
		[Token(Token = "0x4000978")]
		private unsafe static ushort* mapIdxToComposite;

		// Token: 0x04000979 RID: 2425
		[Token(Token = "0x4000979")]
		private unsafe static byte* combiningClass;

		// Token: 0x0400097A RID: 2426
		[Token(Token = "0x400097A")]
		private static object forLock;

		// Token: 0x0400097B RID: 2427
		[Token(Token = "0x400097B")]
		public static readonly bool isReady;
	}
}
