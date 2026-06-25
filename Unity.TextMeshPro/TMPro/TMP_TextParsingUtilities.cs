using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x02000086 RID: 134
	[Token(Token = "0x2000057")]
	public class TMP_TextParsingUtilities
	{
		// Token: 0x06000507 RID: 1287 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000495")]
		[Address(RVA = "0x316800", Offset = "0x315C00", VA = "0x10316800")]
		static TMP_TextParsingUtilities()
		{
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000138")]
		public static TMP_TextParsingUtilities instance
		{
			[Token(Token = "0x6000496")]
			[Address(RVA = "0x316850", Offset = "0x315C50", VA = "0x10316850")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00004140 File Offset: 0x00002340
		[Token(Token = "0x6000497")]
		[Address(RVA = "0x3165B0", Offset = "0x3159B0", VA = "0x103165B0")]
		public static int GetHashCode(string s)
		{
			return 0;
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00004158 File Offset: 0x00002358
		[Token(Token = "0x6000498")]
		[Address(RVA = "0x316560", Offset = "0x315960", VA = "0x10316560")]
		public static int GetHashCodeCaseSensitive(string s)
		{
			return 0;
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00004170 File Offset: 0x00002370
		[Token(Token = "0x6000499")]
		[Address(RVA = "0x3166E0", Offset = "0x315AE0", VA = "0x103166E0")]
		public static char ToLowerASCIIFast(char c)
		{
			return '\0';
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00004188 File Offset: 0x00002388
		[Token(Token = "0x600049A")]
		[Address(RVA = "0x316740", Offset = "0x315B40", VA = "0x10316740")]
		public static char ToUpperASCIIFast(char c)
		{
			return '\0';
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x000041A0 File Offset: 0x000023A0
		[Token(Token = "0x600049B")]
		[Address(RVA = "0x3167A0", Offset = "0x315BA0", VA = "0x103167A0")]
		public static uint ToUpperASCIIFast(uint c)
		{
			return 0U;
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x000041B8 File Offset: 0x000023B8
		[Token(Token = "0x600049C")]
		[Address(RVA = "0x316680", Offset = "0x315A80", VA = "0x10316680")]
		public static uint ToLowerASCIIFast(uint c)
		{
			return 0U;
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x000041D0 File Offset: 0x000023D0
		[Token(Token = "0x600049D")]
		[Address(RVA = "0x316640", Offset = "0x315A40", VA = "0x10316640")]
		public static bool IsHighSurrogate(uint c)
		{
			return default(bool);
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x000041E8 File Offset: 0x000023E8
		[Token(Token = "0x600049E")]
		[Address(RVA = "0x316660", Offset = "0x315A60", VA = "0x10316660")]
		public static bool IsLowSurrogate(uint c)
		{
			return default(bool);
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00004200 File Offset: 0x00002400
		[Token(Token = "0x600049F")]
		[Address(RVA = "0x316540", Offset = "0x315940", VA = "0x10316540")]
		internal static uint ConvertToUTF32(uint highSurrogate, uint lowSurrogate)
		{
			return 0U;
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A0")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public TMP_TextParsingUtilities()
		{
		}

		// Token: 0x040004E0 RID: 1248
		[Token(Token = "0x400044D")]
		private static readonly TMP_TextParsingUtilities s_Instance;

		// Token: 0x040004E1 RID: 1249
		[Token(Token = "0x400044E")]
		private const string k_LookupStringL = "-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@abcdefghijklmnopqrstuvwxyz[-]^_`abcdefghijklmnopqrstuvwxyz{|}~-";

		// Token: 0x040004E2 RID: 1250
		[Token(Token = "0x400044F")]
		private const string k_LookupStringU = "-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[-]^_`ABCDEFGHIJKLMNOPQRSTUVWXYZ{|}~-";
	}
}
