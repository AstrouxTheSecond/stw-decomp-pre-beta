using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x020000A6 RID: 166
	[Token(Token = "0x20000A6")]
	public sealed class AddComponentMenu : Attribute
	{
		// Token: 0x060004E3 RID: 1251 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E3")]
		[Address(RVA = "0xA89E40", Offset = "0xA89240", VA = "0x10A89E40")]
		public AddComponentMenu(string menuName)
		{
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E4")]
		[Address(RVA = "0x1CA790", Offset = "0x1C9B90", VA = "0x101CA790")]
		public AddComponentMenu(string menuName, int order)
		{
		}

		// Token: 0x04000367 RID: 871
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000367")]
		private string m_AddComponentMenu;

		// Token: 0x04000368 RID: 872
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000368")]
		private int m_Ordering;
	}
}
