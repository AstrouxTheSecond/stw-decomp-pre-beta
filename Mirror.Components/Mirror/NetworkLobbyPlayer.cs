using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000010 RID: 16
	[Token(Token = "0x2000010")]
	[DisallowMultipleComponent]
	[Obsolete]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4D8D0", Offset = "0x4CCD0")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x4D8D0", Offset = "0x4CCD0")]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x4D8D0", Offset = "0x4CCD0")]
	public class NetworkLobbyPlayer : NetworkRoomPlayer
	{
		// Token: 0x06000079 RID: 121 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000079")]
		[Address(RVA = "0x2F79C0", Offset = "0x2F6DC0", VA = "0x102F79C0")]
		public NetworkLobbyPlayer()
		{
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007A")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void MirrorProcessed()
		{
		}
	}
}
