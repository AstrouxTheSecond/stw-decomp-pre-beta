using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x020000C8 RID: 200
	[Token(Token = "0x20000C8")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x17610", Offset = "0x16A10")]
	public class TextAsset : Object
	{
		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700012B")]
		public string text
		{
			[Token(Token = "0x6000580")]
			[Address(RVA = "0xCA5650", Offset = "0xCA4A50", VA = "0x10CA5650")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000581")]
		[Address(RVA = "0xCA5650", Offset = "0xCA4A50", VA = "0x10CA5650", Slot = "3")]
		public override string ToString()
		{
			return null;
		}
	}
}
