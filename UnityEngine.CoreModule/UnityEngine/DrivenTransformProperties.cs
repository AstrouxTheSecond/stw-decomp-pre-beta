using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x020000E8 RID: 232
	[Token(Token = "0x20000E8")]
	[Flags]
	public enum DrivenTransformProperties
	{
		// Token: 0x040003C0 RID: 960
		[Token(Token = "0x40003C0")]
		None = 0,
		// Token: 0x040003C1 RID: 961
		[Token(Token = "0x40003C1")]
		All = -1,
		// Token: 0x040003C2 RID: 962
		[Token(Token = "0x40003C2")]
		AnchoredPositionX = 2,
		// Token: 0x040003C3 RID: 963
		[Token(Token = "0x40003C3")]
		AnchoredPositionY = 4,
		// Token: 0x040003C4 RID: 964
		[Token(Token = "0x40003C4")]
		AnchoredPositionZ = 8,
		// Token: 0x040003C5 RID: 965
		[Token(Token = "0x40003C5")]
		Rotation = 16,
		// Token: 0x040003C6 RID: 966
		[Token(Token = "0x40003C6")]
		ScaleX = 32,
		// Token: 0x040003C7 RID: 967
		[Token(Token = "0x40003C7")]
		ScaleY = 64,
		// Token: 0x040003C8 RID: 968
		[Token(Token = "0x40003C8")]
		ScaleZ = 128,
		// Token: 0x040003C9 RID: 969
		[Token(Token = "0x40003C9")]
		AnchorMinX = 256,
		// Token: 0x040003CA RID: 970
		[Token(Token = "0x40003CA")]
		AnchorMinY = 512,
		// Token: 0x040003CB RID: 971
		[Token(Token = "0x40003CB")]
		AnchorMaxX = 1024,
		// Token: 0x040003CC RID: 972
		[Token(Token = "0x40003CC")]
		AnchorMaxY = 2048,
		// Token: 0x040003CD RID: 973
		[Token(Token = "0x40003CD")]
		SizeDeltaX = 4096,
		// Token: 0x040003CE RID: 974
		[Token(Token = "0x40003CE")]
		SizeDeltaY = 8192,
		// Token: 0x040003CF RID: 975
		[Token(Token = "0x40003CF")]
		PivotX = 16384,
		// Token: 0x040003D0 RID: 976
		[Token(Token = "0x40003D0")]
		PivotY = 32768,
		// Token: 0x040003D1 RID: 977
		[Token(Token = "0x40003D1")]
		AnchoredPosition = 6,
		// Token: 0x040003D2 RID: 978
		[Token(Token = "0x40003D2")]
		AnchoredPosition3D = 14,
		// Token: 0x040003D3 RID: 979
		[Token(Token = "0x40003D3")]
		Scale = 224,
		// Token: 0x040003D4 RID: 980
		[Token(Token = "0x40003D4")]
		AnchorMin = 768,
		// Token: 0x040003D5 RID: 981
		[Token(Token = "0x40003D5")]
		AnchorMax = 3072,
		// Token: 0x040003D6 RID: 982
		[Token(Token = "0x40003D6")]
		Anchors = 3840,
		// Token: 0x040003D7 RID: 983
		[Token(Token = "0x40003D7")]
		SizeDelta = 12288,
		// Token: 0x040003D8 RID: 984
		[Token(Token = "0x40003D8")]
		Pivot = 49152
	}
}
