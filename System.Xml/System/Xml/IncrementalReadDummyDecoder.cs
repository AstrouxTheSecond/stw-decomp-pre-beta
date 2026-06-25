using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x0200004A RID: 74
	[Token(Token = "0x200004A")]
	internal class IncrementalReadDummyDecoder : IncrementalReadDecoder
	{
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000217 RID: 535 RVA: 0x00002FB8 File Offset: 0x000011B8
		[Token(Token = "0x17000090")]
		internal override bool IsFull
		{
			[Token(Token = "0x6000217")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00002FD0 File Offset: 0x000011D0
		[Token(Token = "0x6000218")]
		[Address(RVA = "0x3D1010", Offset = "0x3D0410", VA = "0x103D1010", Slot = "5")]
		internal override int Decode(char[] chars, int startPos, int len)
		{
			return 0;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000219")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public IncrementalReadDummyDecoder()
		{
		}
	}
}
