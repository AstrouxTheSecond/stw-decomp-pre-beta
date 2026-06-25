using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine.U2D
{
	// Token: 0x020000F7 RID: 247
	[Token(Token = "0x20000F7")]
	[NativeType]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x21740", Offset = "0x20B40")]
	public class SpriteAtlas : Object
	{
		// Token: 0x060006DC RID: 1756 RVA: 0x00005F28 File Offset: 0x00004128
		[Token(Token = "0x60006DC")]
		[Address(RVA = "0xCA3810", Offset = "0xCA2C10", VA = "0x10CA3810")]
		public bool CanBindTo([NotNull] Sprite sprite)
		{
			return default(bool);
		}
	}
}
