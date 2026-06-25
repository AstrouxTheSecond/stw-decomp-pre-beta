using System;
using System.Text;
using Cpp2IlInjected;

namespace CodeStage.AdvancedFPSCounter.Utils
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	internal static class CachedNumbers
	{
		// Token: 0x06000051 RID: 81 RVA: 0x000021B6 File Offset: 0x000003B6
		[Token(Token = "0x6000051")]
		[Address(RVA = "0xE8B750", Offset = "0xE8AB50", VA = "0x10E8B750")]
		private static string ToStringLookup(long value, bool useFloatDigits = false)
		{
			return null;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000021B6 File Offset: 0x000003B6
		[Token(Token = "0x6000052")]
		[Address(RVA = "0xE8B4C0", Offset = "0xE8A8C0", VA = "0x10E8B4C0")]
		internal static StringBuilder AppendLookup(this StringBuilder text, int value)
		{
			return null;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000021B6 File Offset: 0x000003B6
		[Token(Token = "0x6000053")]
		[Address(RVA = "0xE8B530", Offset = "0xE8A930", VA = "0x10E8B530")]
		internal static StringBuilder AppendLookup(this StringBuilder text, long value)
		{
			return null;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000021B6 File Offset: 0x000003B6
		[Token(Token = "0x6000054")]
		[Address(RVA = "0xE8B5A0", Offset = "0xE8A9A0", VA = "0x10E8B5A0")]
		internal static StringBuilder AppendLookup(this StringBuilder text, float value)
		{
			return null;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0000207E File Offset: 0x0000027E
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000055")]
		[Address(RVA = "0xE8B8E0", Offset = "0xE8ACE0", VA = "0x10E8B8E0")]
		static CachedNumbers()
		{
		}

		// Token: 0x04000039 RID: 57
		[Token(Token = "0x4000039")]
		private const int IntMax = 1000;

		// Token: 0x0400003A RID: 58
		[Token(Token = "0x400003A")]
		private static readonly string[] cachedFloatDigits;

		// Token: 0x0400003B RID: 59
		[Token(Token = "0x400003B")]
		private static readonly string[] cachedIntegers;
	}
}
