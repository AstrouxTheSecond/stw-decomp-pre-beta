using System;
using Cpp2IlInjected;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x02000091 RID: 145
	[Token(Token = "0x2000091")]
	internal static class StyleValueExtensions
	{
		// Token: 0x060002D1 RID: 721 RVA: 0x000032B8 File Offset: 0x000014B8
		[Token(Token = "0x60002D1")]
		[Address(RVA = "0xBE23A0", Offset = "0xBE17A0", VA = "0x10BE23A0")]
		internal static StyleEnum<T> ToStyleEnum<T>(this StyleInt styleInt, T value) where T : struct, IConvertible
		{
			return default(StyleEnum<T>);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x000032D0 File Offset: 0x000014D0
		[Token(Token = "0x60002D2")]
		[Address(RVA = "0x377A20", Offset = "0x376E20", VA = "0x10377A20")]
		internal static StyleLength ToStyleLength(this StyleValue styleValue)
		{
			return default(StyleLength);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x000032E8 File Offset: 0x000014E8
		[Token(Token = "0x60002D3")]
		[Address(RVA = "0x3779F0", Offset = "0x376DF0", VA = "0x103779F0")]
		internal static StyleFloat ToStyleFloat(this StyleValue styleValue)
		{
			return default(StyleFloat);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60002D4")]
		[Address(RVA = "0x5A99F0", Offset = "0x5A8DF0", VA = "0x105A99F0")]
		internal static string DebugString<T>(this IStyleValue<T> styleValue)
		{
			return null;
		}
	}
}
