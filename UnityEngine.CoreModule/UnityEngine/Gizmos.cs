using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000042 RID: 66
	[Token(Token = "0x2000042")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x48570", Offset = "0x47970")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x48570", Offset = "0x47970")]
	public sealed class Gizmos
	{
		// Token: 0x06000160 RID: 352 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000160")]
		[Address(RVA = "0xA934E0", Offset = "0xA928E0", VA = "0x10A934E0")]
		[NativeThrows]
		public static void DrawIcon(Vector3 center, string name, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2560", Offset = "0x1960")] bool allowScaling)
		{
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000161")]
		[Address(RVA = "0xA93540", Offset = "0xA92940", VA = "0x10A93540")]
		[NativeThrows]
		public static void DrawIcon(Vector3 center, string name, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2560", Offset = "0x1960")] bool allowScaling, [Attribute(Name = "DefaultValueAttribute", RVA = "0x48780", Offset = "0x47B80")] Color tint)
		{
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000162")]
		[Address(RVA = "0xA934A0", Offset = "0xA928A0", VA = "0x10A934A0")]
		private static void DrawIcon_Injected(ref Vector3 center, string name, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2560", Offset = "0x1960")] bool allowScaling, [Attribute(Name = "DefaultValueAttribute", RVA = "0x48780", Offset = "0x47B80")] ref Color tint)
		{
		}
	}
}
