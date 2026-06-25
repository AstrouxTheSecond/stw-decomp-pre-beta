using System;
using Cpp2IlInjected;
using UnityEngine;

// Token: 0x0200003B RID: 59
[Token(Token = "0x200003B")]
public class MapData : MonoBehaviour
{
	// Token: 0x060007DD RID: 2013 RVA: 0x0003D194 File Offset: 0x0003B394
	[Token(Token = "0x60007DD")]
	[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
	public MapData()
	{
	}

	// Token: 0x040001F4 RID: 500
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40001F4")]
	public MapData.NJEELABEGLC skyType;

	// Token: 0x040001F5 RID: 501
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001F5")]
	public Color skyColor;

	// Token: 0x0200003C RID: 60
	[Token(Token = "0x200003C")]
	public enum NJEELABEGLC
	{
		// Token: 0x040001F7 RID: 503
		[Token(Token = "0x40001F7")]
		SKYBOX,
		// Token: 0x040001F8 RID: 504
		[Token(Token = "0x40001F8")]
		COLOR
	}
}
