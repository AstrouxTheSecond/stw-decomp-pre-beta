using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000087 RID: 135
	[Token(Token = "0x2000087")]
	internal static class IPv4AddressHelper
	{
		// Token: 0x06000297 RID: 663 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000297")]
		[Address(RVA = "0x84A720", Offset = "0x849B20", VA = "0x1084A720")]
		internal static string ParseCanonicalName(string str, int start, int end, ref bool isLoopback)
		{
			return null;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00002EF8 File Offset: 0x000010F8
		[Token(Token = "0x6000298")]
		[Address(RVA = "0x84AAC0", Offset = "0x849EC0", VA = "0x1084AAC0")]
		internal static int ParseHostNumber(string str, int start, int end)
		{
			return 0;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00002F10 File Offset: 0x00001110
		[Token(Token = "0x6000299")]
		[Address(RVA = "0x84A600", Offset = "0x849A00", VA = "0x1084A600")]
		internal unsafe static bool IsValid(char* name, int start, ref int end, bool allowIPv6, bool notImplicitFile, bool unknownScheme)
		{
			return default(bool);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00002F28 File Offset: 0x00001128
		[Token(Token = "0x600029A")]
		[Address(RVA = "0x84A500", Offset = "0x849900", VA = "0x1084A500")]
		internal unsafe static bool IsValidCanonical(char* name, int start, ref int end, bool allowIPv6, bool notImplicitFile)
		{
			return default(bool);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00002F40 File Offset: 0x00001140
		[Token(Token = "0x600029B")]
		[Address(RVA = "0x84AB70", Offset = "0x849F70", VA = "0x1084AB70")]
		internal unsafe static long ParseNonCanonical(char* name, int start, ref int end, bool notImplicitFile)
		{
			return 0L;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00002F58 File Offset: 0x00001158
		[Token(Token = "0x600029C")]
		[Address(RVA = "0x84AF70", Offset = "0x84A370", VA = "0x1084AF70")]
		private unsafe static bool Parse(string name, byte* numbers, int start, int end)
		{
			return default(bool);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00002F70 File Offset: 0x00001170
		[Token(Token = "0x600029D")]
		[Address(RVA = "0x84AA40", Offset = "0x849E40", VA = "0x1084AA40")]
		private unsafe static bool ParseCanonical(string name, byte* numbers, int start, int end)
		{
			return default(bool);
		}
	}
}
