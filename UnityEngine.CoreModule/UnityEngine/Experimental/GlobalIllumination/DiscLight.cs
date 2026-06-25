using System;
using Cpp2IlInjected;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000213 RID: 531
	[Token(Token = "0x2000213")]
	public struct DiscLight
	{
		// Token: 0x0400064B RID: 1611
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400064B")]
		public int instanceID;

		// Token: 0x0400064C RID: 1612
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400064C")]
		public bool shadow;

		// Token: 0x0400064D RID: 1613
		[FieldOffset(Offset = "0x5")]
		[Token(Token = "0x400064D")]
		public LightMode mode;

		// Token: 0x0400064E RID: 1614
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400064E")]
		public Vector3 position;

		// Token: 0x0400064F RID: 1615
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400064F")]
		public Quaternion orientation;

		// Token: 0x04000650 RID: 1616
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000650")]
		public LinearColor color;

		// Token: 0x04000651 RID: 1617
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000651")]
		public LinearColor indirectColor;

		// Token: 0x04000652 RID: 1618
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000652")]
		public float range;

		// Token: 0x04000653 RID: 1619
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000653")]
		public float radius;

		// Token: 0x04000654 RID: 1620
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000654")]
		public FalloffType falloff;
	}
}
