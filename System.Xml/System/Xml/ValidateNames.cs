using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000DA RID: 218
	[Token(Token = "0x20000DA")]
	internal static class ValidateNames
	{
		// Token: 0x06000AF2 RID: 2802 RVA: 0x00005FB8 File Offset: 0x000041B8
		[Token(Token = "0x6000AF2")]
		[Address(RVA = "0x37DC40", Offset = "0x37D040", VA = "0x1037DC40")]
		internal static int ParseNmtoken(string s, int offset)
		{
			return 0;
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00005FD0 File Offset: 0x000041D0
		[Token(Token = "0x6000AF3")]
		[Address(RVA = "0x37DB90", Offset = "0x37CF90", VA = "0x1037DB90")]
		internal static int ParseNmtokenNoNamespaces(string s, int offset)
		{
			return 0;
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00005FE8 File Offset: 0x000041E8
		[Token(Token = "0x6000AF4")]
		[Address(RVA = "0x37DA60", Offset = "0x37CE60", VA = "0x1037DA60")]
		internal static int ParseNameNoNamespaces(string s, int offset)
		{
			return 0;
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x00006000 File Offset: 0x00004200
		[Token(Token = "0x6000AF5")]
		[Address(RVA = "0x37D8A0", Offset = "0x37CCA0", VA = "0x1037D8A0")]
		internal static bool IsNameNoNamespaces(string s)
		{
			return default(bool);
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x00006018 File Offset: 0x00004218
		[Token(Token = "0x6000AF6")]
		[Address(RVA = "0x37D910", Offset = "0x37CD10", VA = "0x1037D910")]
		internal static int ParseNCName(string s, int offset)
		{
			return 0;
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x00006030 File Offset: 0x00004230
		[Token(Token = "0x6000AF7")]
		[Address(RVA = "0x37DA10", Offset = "0x37CE10", VA = "0x1037DA10")]
		internal static int ParseNCName(string s)
		{
			return 0;
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00006048 File Offset: 0x00004248
		[Token(Token = "0x6000AF8")]
		[Address(RVA = "0x37DDB0", Offset = "0x37D1B0", VA = "0x1037DDB0")]
		internal static int ParseQName(string s, int offset, out int colonOffset)
		{
			return 0;
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AF9")]
		[Address(RVA = "0x37DCD0", Offset = "0x37D0D0", VA = "0x1037DCD0")]
		internal static void ParseQNameThrow(string s, out string prefix, out string localName)
		{
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AFA")]
		[Address(RVA = "0x37DF60", Offset = "0x37D360", VA = "0x1037DF60")]
		internal static void ThrowInvalidName(string s, int offsetStartChar, int offsetBadChar)
		{
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AFB")]
		[Address(RVA = "0x37D710", Offset = "0x37CB10", VA = "0x1037D710")]
		internal static Exception GetInvalidNameException(string s, int offsetStartChar, int offsetBadChar)
		{
			return null;
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AFC")]
		[Address(RVA = "0x37DE80", Offset = "0x37D280", VA = "0x1037DE80")]
		internal static void SplitQName(string name, out string prefix, out string lname)
		{
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000AFD")]
		[Address(RVA = "0x37E0D0", Offset = "0x37D4D0", VA = "0x1037E0D0")]
		static ValidateNames()
		{
		}

		// Token: 0x040005FE RID: 1534
		[Token(Token = "0x40005FE")]
		private static XmlCharType xmlCharType;
	}
}
