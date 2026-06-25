using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x0200018A RID: 394
	[Token(Token = "0x200018A")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal class HeaderInfoTable
	{
		// Token: 0x0600087F RID: 2175 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600087F")]
		[Address(RVA = "0x60F550", Offset = "0x60E950", VA = "0x1060F550")]
		private static string[] ParseSingleValue(string value)
		{
			return null;
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000880")]
		[Address(RVA = "0x60F3B0", Offset = "0x60E7B0", VA = "0x1060F3B0")]
		private static string[] ParseMultiValue(string value)
		{
			return null;
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000881")]
		[Address(RVA = "0x60F5E0", Offset = "0x60E9E0", VA = "0x1060F5E0")]
		static HeaderInfoTable()
		{
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700016D")]
		internal HeaderInfo Item
		{
			[Token(Token = "0x6000882")]
			[Address(RVA = "0x611080", Offset = "0x610480", VA = "0x10611080")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000883")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public HeaderInfoTable()
		{
		}

		// Token: 0x040005DD RID: 1501
		[Token(Token = "0x40005DD")]
		private static Hashtable HeaderHashTable;

		// Token: 0x040005DE RID: 1502
		[Token(Token = "0x40005DE")]
		private static HeaderInfo UnknownHeaderInfo;

		// Token: 0x040005DF RID: 1503
		[Token(Token = "0x40005DF")]
		private static HeaderParser SingleParser;

		// Token: 0x040005E0 RID: 1504
		[Token(Token = "0x40005E0")]
		private static HeaderParser MultiParser;
	}
}
