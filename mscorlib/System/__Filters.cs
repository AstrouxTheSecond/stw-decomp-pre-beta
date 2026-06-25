using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200008C RID: 140
	[Token(Token = "0x200008C")]
	[Serializable]
	internal class __Filters
	{
		// Token: 0x060003FE RID: 1022 RVA: 0x00003D80 File Offset: 0x00001F80
		[Token(Token = "0x60003FE")]
		[Address(RVA = "0xFFD450", Offset = "0xFFC850", VA = "0x10FFD450", Slot = "4")]
		internal virtual bool FilterAttribute(MemberInfo m, object filterCriteria)
		{
			return default(bool);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00003D98 File Offset: 0x00001F98
		[Token(Token = "0x60003FF")]
		[Address(RVA = "0xFFD910", Offset = "0xFFCD10", VA = "0x10FFD910", Slot = "5")]
		internal virtual bool FilterName(MemberInfo m, object filterCriteria)
		{
			return default(bool);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00003DB0 File Offset: 0x00001FB0
		[Token(Token = "0x6000400")]
		[Address(RVA = "0xFFD7A0", Offset = "0xFFCBA0", VA = "0x10FFD7A0", Slot = "6")]
		internal virtual bool FilterIgnoreCase(MemberInfo m, object filterCriteria)
		{
			return default(bool);
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000401")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public __Filters()
		{
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000402")]
		[Address(RVA = "0xFFDA70", Offset = "0xFFCE70", VA = "0x10FFDA70")]
		static __Filters()
		{
		}

		// Token: 0x040001D6 RID: 470
		[Token(Token = "0x40001D6")]
		internal static readonly __Filters Instance;
	}
}
