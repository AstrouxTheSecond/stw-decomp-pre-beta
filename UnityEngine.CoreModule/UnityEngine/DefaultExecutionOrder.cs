using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000AD RID: 173
	[Token(Token = "0x20000AD")]
	[UsedByNativeCode]
	public class DefaultExecutionOrder : Attribute
	{
		// Token: 0x060004ED RID: 1261 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004ED")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public DefaultExecutionOrder(int order)
		{
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x000050B8 File Offset: 0x000032B8
		[Token(Token = "0x17000118")]
		public int order
		{
			[Token(Token = "0x60004EE")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0400036D RID: 877
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400036D")]
		private int m_Order;
	}
}
