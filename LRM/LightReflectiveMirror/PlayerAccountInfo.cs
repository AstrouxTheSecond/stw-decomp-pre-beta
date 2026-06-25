using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using Mirror;

namespace LightReflectiveMirror
{
	// Token: 0x02000015 RID: 21
	[Token(Token = "0x2000015")]
	public class PlayerAccountInfo : NetworkBehaviour
	{
		// Token: 0x06000090 RID: 144 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000090")]
		[Address(RVA = "0xC24400", Offset = "0xC23800", VA = "0x10C24400")]
		private void Start()
		{
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000091")]
		[Address(RVA = "0xC24370", Offset = "0xC23770", VA = "0x10C24370")]
		public void SetPlayerInfoValues(string newPlayerName, int newGroupID, bool newIsModerator)
		{
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000092")]
		[Address(RVA = "0xC242F0", Offset = "0xC236F0", VA = "0x10C242F0")]
		public void SetPlayerData(int oldClientID, int clientID)
		{
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000093")]
		[Address(RVA = "0x2F5B20", Offset = "0x2F4F20", VA = "0x102F5B20")]
		public PlayerAccountInfo()
		{
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000094")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void MirrorProcessed()
		{
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00002268 File Offset: 0x00000468
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000C")]
		public int NetworkplayerClientID
		{
			[Token(Token = "0x6000095")]
			[Address(RVA = "0x1DD420", Offset = "0x1DC820", VA = "0x101DD420")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000096")]
			[Address(RVA = "0xC244C0", Offset = "0xC238C0", VA = "0x10C244C0")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000097")]
		[Address(RVA = "0xC242A0", Offset = "0xC236A0", VA = "0x10C242A0", Slot = "6")]
		public override void SerializeSyncVars(NetworkWriter writer, bool forceAll)
		{
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000098")]
		[Address(RVA = "0xC241E0", Offset = "0xC235E0", VA = "0x10C241E0", Slot = "7")]
		public override void DeserializeSyncVars(NetworkReader reader, bool initialState)
		{
		}

		// Token: 0x04000086 RID: 134
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000086")]
		public string playerName;

		// Token: 0x04000087 RID: 135
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000087")]
		public int groupID;

		// Token: 0x04000088 RID: 136
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000088")]
		public bool isModerator;

		// Token: 0x04000089 RID: 137
		[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000089")]
		[SyncVar]
		public int playerClientID;
	}
}
