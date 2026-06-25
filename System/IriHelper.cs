using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000073 RID: 115
	[Token(Token = "0x2000073")]
	internal static class IriHelper
	{
		// Token: 0x060001EB RID: 491 RVA: 0x00002808 File Offset: 0x00000A08
		[Token(Token = "0x60001EB")]
		[Address(RVA = "0x84C3F0", Offset = "0x84B7F0", VA = "0x1084C3F0")]
		internal static bool CheckIriUnicodeRange(char unicode, bool isQuery)
		{
			return default(bool);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00002820 File Offset: 0x00000A20
		[Token(Token = "0x60001EC")]
		[Address(RVA = "0x84C030", Offset = "0x84B430", VA = "0x1084C030")]
		internal static bool CheckIriUnicodeRange(char highSurr, char lowSurr, ref bool surrogatePair, bool isQuery)
		{
			return default(bool);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00002838 File Offset: 0x00000A38
		[Token(Token = "0x60001ED")]
		[Address(RVA = "0x84C460", Offset = "0x84B860", VA = "0x1084C460")]
		internal static bool CheckIsReserved(char ch, UriComponents component)
		{
			return default(bool);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EE")]
		[Address(RVA = "0x84C570", Offset = "0x84B970", VA = "0x1084C570")]
		internal unsafe static string EscapeUnescapeIri(char* pInput, int start, int end, UriComponents component)
		{
			return null;
		}
	}
}
