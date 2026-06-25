using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005D0 RID: 1488
	[Token(Token = "0x20005D0")]
	internal static class EnumHelper<UnderlyingType>
	{
		// Token: 0x06002B58 RID: 11096 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B58")]
		[Address(RVA = "0xBDE8C0", Offset = "0xBDDCC0", VA = "0x10BDE8C0")]
		public static UnderlyingType Cast<ValueType>(ValueType value)
		{
			return null;
		}

		// Token: 0x06002B59 RID: 11097 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002B59")]
		[Address(RVA = "0xED7740", Offset = "0xED6B40", VA = "0x10ED7740")]
		static EnumHelper()
		{
		}

		// Token: 0x04001862 RID: 6242
		[Token(Token = "0x4001862")]
		private static readonly MethodInfo IdentityInfo;

		// Token: 0x020005D1 RID: 1489
		// (Invoke) Token: 0x06002B5B RID: 11099
		[Token(Token = "0x20005D1")]
		private delegate UnderlyingType Transformer<ValueType>(ValueType value);

		// Token: 0x020005D2 RID: 1490
		[Token(Token = "0x20005D2")]
		private static class Caster<ValueType>
		{
			// Token: 0x06002B5E RID: 11102 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6002B5E")]
			[Address(RVA = "0xC45BF0", Offset = "0xC44FF0", VA = "0x10C45BF0")]
			static Caster()
			{
			}

			// Token: 0x04001863 RID: 6243
			[Token(Token = "0x4001863")]
			public static readonly EnumHelper<UnderlyingType>.Transformer<ValueType> Instance;
		}
	}
}
