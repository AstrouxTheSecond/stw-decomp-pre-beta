using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000011 RID: 17
	[Token(Token = "0x2000011")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4DBD0", Offset = "0x4CFD0")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x4DBD0", Offset = "0x4CFD0")]
	public class NetworkPingDisplay : MonoBehaviour
	{
		// Token: 0x0600007B RID: 123 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007B")]
		[Address(RVA = "0x2F7A70", Offset = "0x2F6E70", VA = "0x102F7A70")]
		private void OnGUI()
		{
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007C")]
		[Address(RVA = "0x2F7D60", Offset = "0x2F7160", VA = "0x102F7D60")]
		public NetworkPingDisplay()
		{
		}

		// Token: 0x04000030 RID: 48
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000030")]
		public Color color;

		// Token: 0x04000031 RID: 49
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000031")]
		public int padding;

		// Token: 0x04000032 RID: 50
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000032")]
		public int width;

		// Token: 0x04000033 RID: 51
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000033")]
		public int height;
	}
}
