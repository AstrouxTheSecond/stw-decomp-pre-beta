using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x02000251 RID: 593
	[Token(Token = "0x2000251")]
	internal struct MonoPropertyInfo
	{
		// Token: 0x060014A8 RID: 5288 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60014A8")]
		[Address(RVA = "0xB05E70", Offset = "0xB05270", VA = "0x10B05E70")]
		internal static void get_property_info(MonoProperty prop, ref MonoPropertyInfo info, PInfo req_info)
		{
		}

		// Token: 0x060014A9 RID: 5289 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014A9")]
		[Address(RVA = "0xB05E50", Offset = "0xB05250", VA = "0x10B05E50")]
		internal static Type[] GetTypeModifiers(MonoProperty prop, bool optional)
		{
			return null;
		}

		// Token: 0x060014AA RID: 5290 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014AA")]
		[Address(RVA = "0x3574A0", Offset = "0x3568A0", VA = "0x103574A0")]
		internal static object get_default_value(MonoProperty prop)
		{
			return null;
		}

		// Token: 0x04000B37 RID: 2871
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000B37")]
		public Type parent;

		// Token: 0x04000B38 RID: 2872
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000B38")]
		public Type declaring_type;

		// Token: 0x04000B39 RID: 2873
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B39")]
		public string name;

		// Token: 0x04000B3A RID: 2874
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000B3A")]
		public MethodInfo get_method;

		// Token: 0x04000B3B RID: 2875
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B3B")]
		public MethodInfo set_method;

		// Token: 0x04000B3C RID: 2876
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000B3C")]
		public PropertyAttributes attrs;
	}
}
