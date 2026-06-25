using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x02000242 RID: 578
	[Token(Token = "0x2000242")]
	internal struct MonoEventInfo
	{
		// Token: 0x06001407 RID: 5127 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001407")]
		[Address(RVA = "0xB04190", Offset = "0xB03590", VA = "0x10B04190")]
		private static void get_event_info(MonoEvent ev, out MonoEventInfo info)
		{
		}

		// Token: 0x06001408 RID: 5128 RVA: 0x0000ECD0 File Offset: 0x0000CED0
		[Token(Token = "0x6001408")]
		[Address(RVA = "0xB04160", Offset = "0xB03560", VA = "0x10B04160")]
		internal static MonoEventInfo GetEventInfo(MonoEvent ev)
		{
			return default(MonoEventInfo);
		}

		// Token: 0x04000B1D RID: 2845
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000B1D")]
		public Type declaring_type;

		// Token: 0x04000B1E RID: 2846
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000B1E")]
		public Type reflected_type;

		// Token: 0x04000B1F RID: 2847
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B1F")]
		public string name;

		// Token: 0x04000B20 RID: 2848
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000B20")]
		public MethodInfo add_method;

		// Token: 0x04000B21 RID: 2849
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B21")]
		public MethodInfo remove_method;

		// Token: 0x04000B22 RID: 2850
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000B22")]
		public MethodInfo raise_method;

		// Token: 0x04000B23 RID: 2851
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B23")]
		public EventAttributes attrs;

		// Token: 0x04000B24 RID: 2852
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000B24")]
		public MethodInfo[] other_methods;
	}
}
