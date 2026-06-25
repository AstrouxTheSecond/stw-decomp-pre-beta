using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x0200004E RID: 78
	[Token(Token = "0x200004E")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x4C950", Offset = "0x4BD50")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4C950", Offset = "0x4BD50")]
	public sealed class LightmapSettings : Object
	{
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006A")]
		public static LightmapData[] lightmaps
		{
			[Token(Token = "0x60001A5")]
			[Address(RVA = "0xA94E50", Offset = "0xA94250", VA = "0x10A94E50")]
			[FreeFunction]
			get
			{
				return null;
			}
			[Token(Token = "0x60001A6")]
			[Address(RVA = "0xA94E70", Offset = "0xA94270", VA = "0x10A94E70")]
			[FreeFunction]
			set
			{
			}
		}
	}
}
