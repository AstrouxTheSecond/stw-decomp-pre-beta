using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x146D0", Offset = "0x13AD0")]
	public static class ImageConversion
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x1073290", Offset = "0x1072690", VA = "0x11073290")]
		[NativeMethod]
		public static bool LoadImage([NotNull] this Texture2D tex, byte[] data, bool markNonReadable)
		{
			return default(bool);
		}
	}
}
