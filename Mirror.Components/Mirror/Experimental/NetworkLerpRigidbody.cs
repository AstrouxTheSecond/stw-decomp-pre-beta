using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror.Experimental
{
	// Token: 0x0200001E RID: 30
	[Token(Token = "0x200001E")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x518C0", Offset = "0x50CC0")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x518C0", Offset = "0x50CC0")]
	public class NetworkLerpRigidbody : NetworkBehaviour
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00002328 File Offset: 0x00000528
		[Token(Token = "0x1700000C")]
		private bool IgnoreSync
		{
			[Token(Token = "0x600012D")]
			[Address(RVA = "0x2F7740", Offset = "0x2F6B40", VA = "0x102F7740")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00002340 File Offset: 0x00000540
		[Token(Token = "0x1700000D")]
		private bool ClientWithAuthority
		{
			[Token(Token = "0x600012E")]
			[Address(RVA = "0x2F7720", Offset = "0x2F6B20", VA = "0x102F7720")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012F")]
		[Address(RVA = "0x2F7080", Offset = "0x2F6480", VA = "0x102F7080")]
		private void OnValidate()
		{
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000130")]
		[Address(RVA = "0x2F7390", Offset = "0x2F6790", VA = "0x102F7390")]
		private void Update()
		{
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000131")]
		[Address(RVA = "0x2F7310", Offset = "0x2F6710", VA = "0x102F7310")]
		private void SyncToClients()
		{
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000132")]
		[Address(RVA = "0x2F70F0", Offset = "0x2F64F0", VA = "0x102F70F0")]
		private void SendToServer()
		{
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000133")]
		[Address(RVA = "0x2F6AB0", Offset = "0x2F5EB0", VA = "0x102F6AB0")]
		[Command]
		private void CmdSendState(Vector3 velocity, Vector3 position)
		{
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000134")]
		[Address(RVA = "0x2F6C40", Offset = "0x2F6040", VA = "0x102F6C40")]
		private void FixedUpdate()
		{
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000135")]
		[Address(RVA = "0x2F76F0", Offset = "0x2F6AF0", VA = "0x102F76F0")]
		public NetworkLerpRigidbody()
		{
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000136")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void MirrorProcessed()
		{
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000137 RID: 311 RVA: 0x00002358 File Offset: 0x00000558
		// (set) Token: 0x06000138 RID: 312 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000E")]
		public Vector3 NetworktargetVelocity
		{
			[Token(Token = "0x6000137")]
			[Address(RVA = "0x2F77A0", Offset = "0x2F6BA0", VA = "0x102F77A0")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x6000138")]
			[Address(RVA = "0x2F7870", Offset = "0x2F6C70", VA = "0x102F7870")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00002370 File Offset: 0x00000570
		// (set) Token: 0x0600013A RID: 314 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000F")]
		public Vector3 NetworktargetPosition
		{
			[Token(Token = "0x6000139")]
			[Address(RVA = "0x2F7780", Offset = "0x2F6B80", VA = "0x102F7780")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x600013A")]
			[Address(RVA = "0x2F77C0", Offset = "0x2F6BC0", VA = "0x102F77C0")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600013B")]
		[Address(RVA = "0x2F75A0", Offset = "0x2F69A0", VA = "0x102F75A0")]
		protected void UserCode_CmdSendState__Vector3__Vector3(Vector3 velocity, Vector3 position)
		{
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600013C")]
		[Address(RVA = "0x2F6EB0", Offset = "0x2F62B0", VA = "0x102F6EB0")]
		protected static void InvokeUserCode_CmdSendState__Vector3__Vector3(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600013D")]
		[Address(RVA = "0x2F7640", Offset = "0x2F6A40", VA = "0x102F7640")]
		static NetworkLerpRigidbody()
		{
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600013E")]
		[Address(RVA = "0x2F7260", Offset = "0x2F6660", VA = "0x102F7260", Slot = "6")]
		public override void SerializeSyncVars(NetworkWriter writer, bool forceAll)
		{
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600013F")]
		[Address(RVA = "0x2F6B60", Offset = "0x2F5F60", VA = "0x102F6B60", Slot = "7")]
		public override void DeserializeSyncVars(NetworkReader reader, bool initialState)
		{
		}

		// Token: 0x04000095 RID: 149
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000095")]
		[SerializeField]
		[Attribute(Name = "HeaderAttribute", RVA = "0x51A40", Offset = "0x50E40")]
		internal Rigidbody target;

		// Token: 0x04000096 RID: 150
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000096")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x51B90", Offset = "0x50F90")]
		private float lerpVelocityAmount;

		// Token: 0x04000097 RID: 151
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000097")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x51CD0", Offset = "0x510D0")]
		private float lerpPositionAmount;

		// Token: 0x04000098 RID: 152
		[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000098")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x51DF0", Offset = "0x511F0")]
		private bool clientAuthority;

		// Token: 0x04000099 RID: 153
		[Cpp2IlInjected.FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000099")]
		private double nextSyncTime;

		// Token: 0x0400009A RID: 154
		[Cpp2IlInjected.FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400009A")]
		[SyncVar]
		private Vector3 targetVelocity;

		// Token: 0x0400009B RID: 155
		[Cpp2IlInjected.FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x400009B")]
		[SyncVar]
		private Vector3 targetPosition;
	}
}
