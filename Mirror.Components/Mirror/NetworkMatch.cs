using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4C060", Offset = "0x4B460")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x4C060", Offset = "0x4B460")]
	public class NetworkMatch : NetworkBehaviour
	{
		// Token: 0x06000018 RID: 24 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x2F5B20", Offset = "0x2F4F20", VA = "0x102F5B20")]
		public NetworkMatch()
		{
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000019")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void MirrorProcessed()
		{
		}

		// Token: 0x04000010 RID: 16
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000010")]
		public Guid matchId;
	}
}
