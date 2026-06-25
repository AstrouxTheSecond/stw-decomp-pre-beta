using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Text
{
	// Token: 0x020001E3 RID: 483
	[Token(Token = "0x20001E3")]
	internal static class EncodingHelper
	{
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600120E RID: 4622 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001C2")]
		internal static Encoding UTF8Unmarked
		{
			[Token(Token = "0x600120E")]
			[Address(RVA = "0xB88930", Offset = "0xB87D30", VA = "0x10B88930")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600120F RID: 4623 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600120F")]
		[Address(RVA = "0xB88420", Offset = "0xB87820", VA = "0x10B88420")]
		internal static string InternalCodePage(ref int code_page)
		{
			return null;
		}

		// Token: 0x06001210 RID: 4624 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001210")]
		[Address(RVA = "0xB88230", Offset = "0xB87630", VA = "0x10B88230")]
		internal static Encoding GetDefaultEncoding()
		{
			return null;
		}

		// Token: 0x06001211 RID: 4625 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001211")]
		[Address(RVA = "0xB88430", Offset = "0xB87830", VA = "0x10B88430")]
		internal static object InvokeI18N(string name, params object[] args)
		{
			return null;
		}

		// Token: 0x06001212 RID: 4626 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001212")]
		[Address(RVA = "0xB888E0", Offset = "0xB87CE0", VA = "0x10B888E0")]
		static EncodingHelper()
		{
		}

		// Token: 0x0400097C RID: 2428
		[Token(Token = "0x400097C")]
		private static Encoding utf8EncodingWithoutMarkers;

		// Token: 0x0400097D RID: 2429
		[Token(Token = "0x400097D")]
		private static readonly object lockobj;

		// Token: 0x0400097E RID: 2430
		[Token(Token = "0x400097E")]
		private static Assembly i18nAssembly;

		// Token: 0x0400097F RID: 2431
		[Token(Token = "0x400097F")]
		private static bool i18nDisabled;
	}
}
