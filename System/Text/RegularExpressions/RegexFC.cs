using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	// Token: 0x0200009F RID: 159
	[Token(Token = "0x200009F")]
	internal sealed class RegexFC
	{
		// Token: 0x06000337 RID: 823 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000337")]
		[Address(RVA = "0x940110", Offset = "0x93F510", VA = "0x10940110")]
		internal RegexFC(bool nullable)
		{
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000338")]
		[Address(RVA = "0x940040", Offset = "0x93F440", VA = "0x10940040")]
		internal RegexFC(char ch, bool not, bool nullable, bool caseInsensitive)
		{
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000339")]
		[Address(RVA = "0x940170", Offset = "0x93F570", VA = "0x10940170")]
		internal RegexFC(string charClass, bool nullable, bool caseInsensitive)
		{
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00003450 File Offset: 0x00001650
		[Token(Token = "0x600033A")]
		[Address(RVA = "0x93FF80", Offset = "0x93F380", VA = "0x1093FF80")]
		internal bool AddFC(RegexFC fc, bool concatenate)
		{
			return default(bool);
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033B")]
		[Address(RVA = "0x940000", Offset = "0x93F400", VA = "0x10940000")]
		internal string GetFirstChars(CultureInfo culture)
		{
			return null;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00003468 File Offset: 0x00001668
		[Token(Token = "0x600033C")]
		[Address(RVA = "0x640380", Offset = "0x63F780", VA = "0x10640380")]
		internal bool IsCaseInsensitive()
		{
			return default(bool);
		}

		// Token: 0x04000298 RID: 664
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000298")]
		internal RegexCharClass _cc;

		// Token: 0x04000299 RID: 665
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000299")]
		internal bool _nullable;

		// Token: 0x0400029A RID: 666
		[FieldOffset(Offset = "0xD")]
		[Token(Token = "0x400029A")]
		internal bool _caseInsensitive;
	}
}
