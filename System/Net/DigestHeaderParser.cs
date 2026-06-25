using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001BB RID: 443
	[Token(Token = "0x20001BB")]
	internal class DigestHeaderParser
	{
		// Token: 0x06000983 RID: 2435 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000983")]
		[Address(RVA = "0x604F40", Offset = "0x604340", VA = "0x10604F40")]
		public DigestHeaderParser(string header)
		{
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001AE")]
		public string Realm
		{
			[Token(Token = "0x6000984")]
			[Address(RVA = "0x605090", Offset = "0x604490", VA = "0x10605090")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001AF")]
		public string Opaque
		{
			[Token(Token = "0x6000985")]
			[Address(RVA = "0x605030", Offset = "0x604430", VA = "0x10605030")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B0")]
		public string Nonce
		{
			[Token(Token = "0x6000986")]
			[Address(RVA = "0x605000", Offset = "0x604400", VA = "0x10605000")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B1")]
		public string Algorithm
		{
			[Token(Token = "0x6000987")]
			[Address(RVA = "0x604FD0", Offset = "0x6043D0", VA = "0x10604FD0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B2")]
		public string QOP
		{
			[Token(Token = "0x6000988")]
			[Address(RVA = "0x605060", Offset = "0x604460", VA = "0x10605060")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x00005538 File Offset: 0x00003738
		[Token(Token = "0x6000989")]
		[Address(RVA = "0x604B40", Offset = "0x603F40", VA = "0x10604B40")]
		public bool Parse()
		{
			return default(bool);
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600098A")]
		[Address(RVA = "0x604D10", Offset = "0x604110", VA = "0x10604D10")]
		private void SkipWhitespace()
		{
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600098B")]
		[Address(RVA = "0x6048E0", Offset = "0x603CE0", VA = "0x106048E0")]
		private string GetKey()
		{
			return null;
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00005550 File Offset: 0x00003750
		[Token(Token = "0x600098C")]
		[Address(RVA = "0x604970", Offset = "0x603D70", VA = "0x10604970")]
		private bool GetKeywordAndValue(out string key, out string value)
		{
			return default(bool);
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600098D")]
		[Address(RVA = "0x604D70", Offset = "0x604170", VA = "0x10604D70")]
		static DigestHeaderParser()
		{
		}

		// Token: 0x04000697 RID: 1687
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000697")]
		private string header;

		// Token: 0x04000698 RID: 1688
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000698")]
		private int length;

		// Token: 0x04000699 RID: 1689
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000699")]
		private int pos;

		// Token: 0x0400069A RID: 1690
		[Token(Token = "0x400069A")]
		private static string[] keywords;

		// Token: 0x0400069B RID: 1691
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400069B")]
		private string[] values;
	}
}
