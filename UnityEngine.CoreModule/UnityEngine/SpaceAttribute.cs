using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000098 RID: 152
	[Token(Token = "0x2000098")]
	[AttributeUsage(AttributeTargets.Field)]
	public class SpaceAttribute : PropertyAttribute
	{
		// Token: 0x060004B7 RID: 1207 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004B7")]
		[Address(RVA = "0xCA34D0", Offset = "0xCA28D0", VA = "0x10CA34D0")]
		public SpaceAttribute()
		{
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004B8")]
		[Address(RVA = "0x588210", Offset = "0x587610", VA = "0x10588210")]
		public SpaceAttribute(float height)
		{
		}

		// Token: 0x04000350 RID: 848
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000350")]
		public readonly float height;
	}
}
