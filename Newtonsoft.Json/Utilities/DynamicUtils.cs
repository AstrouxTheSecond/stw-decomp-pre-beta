using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000048 RID: 72
	[Token(Token = "0x2000048")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x1CE30", Offset = "0x1C230")]
	[Attribute(Name = "NullableAttribute", RVA = "0x1CE30", Offset = "0x1C230")]
	internal static class DynamicUtils
	{
		// Token: 0x0600017D RID: 381 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600017D")]
		[Address(RVA = "0x43BBD0", Offset = "0x43AFD0", VA = "0x1043BBD0")]
		public static IEnumerable<string> GetDynamicMemberNames(this IDynamicMetaObjectProvider dynamicProvider)
		{
			return null;
		}

		// Token: 0x02000049 RID: 73
		[Token(Token = "0x2000049")]
		[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
		internal static class BinderWrapper
		{
			// Token: 0x0600017E RID: 382 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600017E")]
			[Address(RVA = "0x438130", Offset = "0x437530", VA = "0x10438130")]
			private static void Init()
			{
			}

			// Token: 0x0600017F RID: 383 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x600017F")]
			[Address(RVA = "0x437D00", Offset = "0x437100", VA = "0x10437D00")]
			private static object CreateSharpArgumentInfoArray(params int[] values)
			{
				return null;
			}

			// Token: 0x06000180 RID: 384 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000180")]
			[Address(RVA = "0x437830", Offset = "0x436C30", VA = "0x10437830")]
			private static void CreateMemberCalls()
			{
			}

			// Token: 0x06000181 RID: 385 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x6000181")]
			[Address(RVA = "0x437F50", Offset = "0x437350", VA = "0x10437F50")]
			public static CallSiteBinder GetMember(string name, Type context)
			{
				return null;
			}

			// Token: 0x06000182 RID: 386 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x6000182")]
			[Address(RVA = "0x4382B0", Offset = "0x4376B0", VA = "0x104382B0")]
			public static CallSiteBinder SetMember(string name, Type context)
			{
				return null;
			}

			// Token: 0x0400015B RID: 347
			[Token(Token = "0x400015B")]
			[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
			private static object _getCSharpArgumentInfoArray;

			// Token: 0x0400015C RID: 348
			[Token(Token = "0x400015C")]
			[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
			private static object _setCSharpArgumentInfoArray;

			// Token: 0x0400015D RID: 349
			[Token(Token = "0x400015D")]
			[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
			private static MethodCall<object, object> _getMemberCall;

			// Token: 0x0400015E RID: 350
			[Token(Token = "0x400015E")]
			[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
			private static MethodCall<object, object> _setMemberCall;

			// Token: 0x0400015F RID: 351
			[Token(Token = "0x400015F")]
			private static bool _init;
		}
	}
}
