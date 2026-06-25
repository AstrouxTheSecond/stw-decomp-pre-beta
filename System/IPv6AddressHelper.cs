using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000088 RID: 136
	[Token(Token = "0x2000088")]
	internal static class IPv6AddressHelper
	{
		// Token: 0x0600029E RID: 670 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029E")]
		[Address(RVA = "0x84BAC0", Offset = "0x84AEC0", VA = "0x1084BAC0")]
		internal static string ParseCanonicalName(string str, int start, ref bool isLoopback, ref string scopeId)
		{
			return null;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029F")]
		[Address(RVA = "0x84AFF0", Offset = "0x84A3F0", VA = "0x1084AFF0")]
		internal unsafe static string CreateCanonicalName(ushort* numbers)
		{
			return null;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00002F88 File Offset: 0x00001188
		[Token(Token = "0x60002A0")]
		[Address(RVA = "0x84B700", Offset = "0x84AB00", VA = "0x1084B700")]
		private unsafe static KeyValuePair<int, int> FindCompressionRange(ushort* numbers)
		{
			return default(KeyValuePair<int, int>);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00002FA0 File Offset: 0x000011A0
		[Token(Token = "0x60002A1")]
		[Address(RVA = "0x84BEE0", Offset = "0x84B2E0", VA = "0x1084BEE0")]
		private unsafe static bool ShouldHaveIpv4Embedded(ushort* numbers)
		{
			return default(bool);
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00002FB8 File Offset: 0x000011B8
		[Token(Token = "0x60002A2")]
		[Address(RVA = "0x84B820", Offset = "0x84AC20", VA = "0x1084B820")]
		private unsafe static bool InternalIsValid(char* name, int start, ref int end, bool validateStrictAddress)
		{
			return default(bool);
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00002FD0 File Offset: 0x000011D0
		[Token(Token = "0x60002A3")]
		[Address(RVA = "0x84BAA0", Offset = "0x84AEA0", VA = "0x1084BAA0")]
		internal unsafe static bool IsValid(char* name, int start, ref int end)
		{
			return default(bool);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00002FE8 File Offset: 0x000011E8
		[Token(Token = "0x60002A4")]
		[Address(RVA = "0x84BA80", Offset = "0x84AE80", VA = "0x1084BA80")]
		internal unsafe static bool IsValidStrict(char* name, int start, ref int end)
		{
			return default(bool);
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00003000 File Offset: 0x00001200
		[Token(Token = "0x60002A5")]
		[Address(RVA = "0x84BB50", Offset = "0x84AF50", VA = "0x1084BB50")]
		internal unsafe static bool Parse(string address, ushort* numbers, int start, ref string scopeId)
		{
			return default(bool);
		}
	}
}
