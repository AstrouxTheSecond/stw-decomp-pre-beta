using System;
using Cpp2IlInjected;
using UnityEngine;

namespace LightReflectiveMirror
{
	// Token: 0x02000016 RID: 22
	[Token(Token = "0x2000016")]
	public class PlayerAccountInfoOffline : MonoBehaviour
	{
		// Token: 0x06000099 RID: 153 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000099")]
		[Address(RVA = "0xC24170", Offset = "0xC23570", VA = "0x10C24170")]
		private void Start()
		{
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009A")]
		[Address(RVA = "0xC240E0", Offset = "0xC234E0", VA = "0x10C240E0")]
		public void SetPlayerInfoValues(string newPlayerName, int newGroupID, bool newIsModerator)
		{
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009B")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		public PlayerAccountInfoOffline()
		{
		}

		// Token: 0x0400008A RID: 138
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400008A")]
		public string playerName;

		// Token: 0x0400008B RID: 139
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400008B")]
		public int groupID;

		// Token: 0x0400008C RID: 140
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400008C")]
		public bool isModerator;

		// Token: 0x0400008D RID: 141
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400008D")]
		public int playerClientID;
	}
}
