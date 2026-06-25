using System;
using Cpp2IlInjected;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000212 RID: 530
	[Token(Token = "0x2000212")]
	public struct RectangleLight
	{
		// Token: 0x04000640 RID: 1600
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000640")]
		public int instanceID;

		// Token: 0x04000641 RID: 1601
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000641")]
		public bool shadow;

		// Token: 0x04000642 RID: 1602
		[FieldOffset(Offset = "0x5")]
		[Token(Token = "0x4000642")]
		public LightMode mode;

		// Token: 0x04000643 RID: 1603
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000643")]
		public Vector3 position;

		// Token: 0x04000644 RID: 1604
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000644")]
		public Quaternion orientation;

		// Token: 0x04000645 RID: 1605
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000645")]
		public LinearColor color;

		// Token: 0x04000646 RID: 1606
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000646")]
		public LinearColor indirectColor;

		// Token: 0x04000647 RID: 1607
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000647")]
		public float range;

		// Token: 0x04000648 RID: 1608
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000648")]
		public float width;

		// Token: 0x04000649 RID: 1609
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000649")]
		public float height;

		// Token: 0x0400064A RID: 1610
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400064A")]
		public FalloffType falloff;
	}
}
