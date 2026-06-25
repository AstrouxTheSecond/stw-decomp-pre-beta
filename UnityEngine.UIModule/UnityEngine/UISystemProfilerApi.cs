using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x0200000A RID: 10
	[Token(Token = "0x200000A")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x48980", Offset = "0x47D80")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x48980", Offset = "0x47D80")]
	public static class UISystemProfilerApi
	{
		// Token: 0x06000060 RID: 96 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000060")]
		[Address(RVA = "0x1067CE0", Offset = "0x10670E0", VA = "0x11067CE0")]
		public static void BeginSample(UISystemProfilerApi.SampleType type)
		{
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000061")]
		[Address(RVA = "0x1067D10", Offset = "0x1067110", VA = "0x11067D10")]
		public static void EndSample(UISystemProfilerApi.SampleType type)
		{
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000062")]
		[Address(RVA = "0x1067CB0", Offset = "0x10670B0", VA = "0x11067CB0")]
		public static void AddMarker(string name, Object obj)
		{
		}

		// Token: 0x0200000B RID: 11
		[Token(Token = "0x200000B")]
		public enum SampleType
		{
			// Token: 0x04000011 RID: 17
			[Token(Token = "0x4000011")]
			Layout,
			// Token: 0x04000012 RID: 18
			[Token(Token = "0x4000012")]
			Render
		}
	}
}
