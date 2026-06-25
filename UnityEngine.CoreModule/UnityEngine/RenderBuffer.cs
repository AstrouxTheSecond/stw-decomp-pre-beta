using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000049 RID: 73
	[Token(Token = "0x2000049")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4A630", Offset = "0x49A30")]
	public struct RenderBuffer
	{
		// Token: 0x0400009E RID: 158
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400009E")]
		internal int m_RenderTextureInstanceID;

		// Token: 0x0400009F RID: 159
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400009F")]
		internal IntPtr m_BufferPtr;
	}
}
