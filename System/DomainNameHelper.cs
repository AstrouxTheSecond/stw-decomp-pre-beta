using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000086 RID: 134
	[Token(Token = "0x2000086")]
	internal class DomainNameHelper
	{
		// Token: 0x0600028C RID: 652 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600028C")]
		[Address(RVA = "0x849170", Offset = "0x848570", VA = "0x10849170")]
		internal static string ParseCanonicalName(string str, int start, int end, ref bool loopback)
		{
			return null;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00002E68 File Offset: 0x00001068
		[Token(Token = "0x600028D")]
		[Address(RVA = "0x849050", Offset = "0x848450", VA = "0x10849050")]
		internal unsafe static bool IsValid(char* name, ushort pos, ref int returnedEnd, ref bool notCanonical, bool notImplicitFile)
		{
			return default(bool);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00002E80 File Offset: 0x00001080
		[Token(Token = "0x600028E")]
		[Address(RVA = "0x848E80", Offset = "0x848280", VA = "0x10848E80")]
		internal unsafe static bool IsValidByIri(char* name, ushort pos, ref int returnedEnd, ref bool notCanonical, bool notImplicitFile)
		{
			return default(bool);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600028F")]
		[Address(RVA = "0x8489A0", Offset = "0x847DA0", VA = "0x108489A0")]
		internal unsafe static string IdnEquivalent(char* hostname, int start, int end, ref bool allAscii, ref bool atLeastOneValidIdn)
		{
			return null;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000290")]
		[Address(RVA = "0x848BD0", Offset = "0x847FD0", VA = "0x10848BD0")]
		internal unsafe static string IdnEquivalent(char* hostname, int start, int end, ref bool allAscii, ref string bidiStrippedHost)
		{
			return null;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00002E98 File Offset: 0x00001098
		[Token(Token = "0x6000291")]
		[Address(RVA = "0x848DD0", Offset = "0x8481D0", VA = "0x10848DD0")]
		private static bool IsIdnAce(string input, int index)
		{
			return default(bool);
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00002EB0 File Offset: 0x000010B0
		[Token(Token = "0x6000292")]
		[Address(RVA = "0x848E50", Offset = "0x848250", VA = "0x10848E50")]
		private unsafe static bool IsIdnAce(char* input, int index)
		{
			return default(bool);
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000293")]
		[Address(RVA = "0x8492B0", Offset = "0x8486B0", VA = "0x108492B0")]
		internal unsafe static string UnicodeEquivalent(string idnHost, char* hostname, int start, int end)
		{
			return null;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000294")]
		[Address(RVA = "0x8493C0", Offset = "0x8487C0", VA = "0x108493C0")]
		internal unsafe static string UnicodeEquivalent(char* hostname, int start, int end, ref bool allAscii, ref bool atLeastOneValidIdn)
		{
			return null;
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00002EC8 File Offset: 0x000010C8
		[Token(Token = "0x6000295")]
		[Address(RVA = "0x848D90", Offset = "0x848190", VA = "0x10848D90")]
		private static bool IsASCIILetterOrDigit(char character, ref bool notCanonical)
		{
			return default(bool);
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00002EE0 File Offset: 0x000010E0
		[Token(Token = "0x6000296")]
		[Address(RVA = "0x849000", Offset = "0x848400", VA = "0x10849000")]
		private static bool IsValidDomainLabelCharacter(char character, ref bool notCanonical)
		{
			return default(bool);
		}
	}
}
