using System;
using Cpp2IlInjected;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000210 RID: 528
	[Token(Token = "0x2000210")]
	public struct PointLight
	{
		// Token: 0x0400062A RID: 1578
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400062A")]
		public int instanceID;

		// Token: 0x0400062B RID: 1579
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400062B")]
		public bool shadow;

		// Token: 0x0400062C RID: 1580
		[FieldOffset(Offset = "0x5")]
		[Token(Token = "0x400062C")]
		public LightMode mode;

		// Token: 0x0400062D RID: 1581
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400062D")]
		public Vector3 position;

		// Token: 0x0400062E RID: 1582
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400062E")]
		public LinearColor color;

		// Token: 0x0400062F RID: 1583
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400062F")]
		public LinearColor indirectColor;

		// Token: 0x04000630 RID: 1584
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000630")]
		public float range;

		// Token: 0x04000631 RID: 1585
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000631")]
		public float sphereRadius;

		// Token: 0x04000632 RID: 1586
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000632")]
		public FalloffType falloff;
	}
}
