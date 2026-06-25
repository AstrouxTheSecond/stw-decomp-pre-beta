using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000015 RID: 21
	[Token(Token = "0x2000015")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4EB40", Offset = "0x4DF40")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x4EB40", Offset = "0x4DF40")]
	public class NetworkRoomPlayer : NetworkBehaviour
	{
		// Token: 0x060000AE RID: 174 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x3004A0", Offset = "0x2FF8A0", VA = "0x103004A0")]
		public void Start()
		{
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x3000B0", Offset = "0x2FF4B0", VA = "0x103000B0", Slot = "16")]
		public virtual void OnDisable()
		{
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x2FF890", Offset = "0x2FEC90", VA = "0x102FF890")]
		[Command]
		public void CmdChangeReadyState(bool readyState)
		{
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "17")]
		public virtual void IndexChanged(int oldIndex, int newIndex)
		{
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B2")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "18")]
		public virtual void ReadyStateChanged(bool oldReadyState, bool newReadyState)
		{
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B3")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "19")]
		public virtual void OnClientEnterRoom()
		{
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B4")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "20")]
		public virtual void OnClientExitRoom()
		{
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B5")]
		[Address(RVA = "0x3001C0", Offset = "0x2FF5C0", VA = "0x103001C0", Slot = "21")]
		public virtual void OnGUI()
		{
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B6")]
		[Address(RVA = "0x2FFCB0", Offset = "0x2FF0B0", VA = "0x102FFCB0")]
		private void DrawPlayerReadyState()
		{
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B7")]
		[Address(RVA = "0x2FFB90", Offset = "0x2FEF90", VA = "0x102FFB90")]
		private void DrawPlayerReadyButton()
		{
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B8")]
		[Address(RVA = "0x3008D0", Offset = "0x2FFCD0", VA = "0x103008D0")]
		public NetworkRoomPlayer()
		{
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void MirrorProcessed()
		{
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00002208 File Offset: 0x00000408
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000007")]
		public bool NetworkreadyToBegin
		{
			[Token(Token = "0x60000BA")]
			[Address(RVA = "0x3008F0", Offset = "0x2FFCF0", VA = "0x103008F0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000BB")]
			[Address(RVA = "0x300A40", Offset = "0x2FFE40", VA = "0x10300A40")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00002220 File Offset: 0x00000420
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000008")]
		public int Networkindex
		{
			[Token(Token = "0x60000BC")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60000BD")]
			[Address(RVA = "0x300900", Offset = "0x2FFD00", VA = "0x10300900")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BE")]
		[Address(RVA = "0x3006A0", Offset = "0x2FFAA0", VA = "0x103006A0")]
		protected void UserCode_CmdChangeReadyState__Boolean(bool readyState)
		{
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BF")]
		[Address(RVA = "0x2FFE30", Offset = "0x2FF230", VA = "0x102FFE30")]
		protected static void InvokeUserCode_CmdChangeReadyState__Boolean(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C0")]
		[Address(RVA = "0x300820", Offset = "0x2FFC20", VA = "0x10300820")]
		static NetworkRoomPlayer()
		{
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C1")]
		[Address(RVA = "0x300410", Offset = "0x2FF810", VA = "0x10300410", Slot = "6")]
		public override void SerializeSyncVars(NetworkWriter writer, bool forceAll)
		{
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C2")]
		[Address(RVA = "0x2FF910", Offset = "0x2FED10", VA = "0x102FF910", Slot = "7")]
		public override void DeserializeSyncVars(NetworkReader reader, bool initialState)
		{
		}

		// Token: 0x04000041 RID: 65
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000041")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4EC30", Offset = "0x4E030")]
		public bool showRoomGUI;

		// Token: 0x04000042 RID: 66
		[Cpp2IlInjected.FieldOffset(Offset = "0x49")]
		[Token(Token = "0x4000042")]
		[SyncVar]
		[Attribute(Name = "HeaderAttribute", RVA = "0x4ECF0", Offset = "0x4E0F0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4ECF0", Offset = "0x4E0F0")]
		public bool readyToBegin;

		// Token: 0x04000043 RID: 67
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000043")]
		[SyncVar]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4EEC0", Offset = "0x4E2C0")]
		public int index;
	}
}
