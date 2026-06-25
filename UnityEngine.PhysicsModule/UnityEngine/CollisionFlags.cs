using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	public enum CollisionFlags
	{
		// Token: 0x04000010 RID: 16
		[Token(Token = "0x4000010")]
		None,
		// Token: 0x04000011 RID: 17
		[Token(Token = "0x4000011")]
		Sides,
		// Token: 0x04000012 RID: 18
		[Token(Token = "0x4000012")]
		Above,
		// Token: 0x04000013 RID: 19
		[Token(Token = "0x4000013")]
		Below = 4,
		// Token: 0x04000014 RID: 20
		[Token(Token = "0x4000014")]
		CollidedSides = 1,
		// Token: 0x04000015 RID: 21
		[Token(Token = "0x4000015")]
		CollidedAbove,
		// Token: 0x04000016 RID: 22
		[Token(Token = "0x4000016")]
		CollidedBelow = 4
	}
}
