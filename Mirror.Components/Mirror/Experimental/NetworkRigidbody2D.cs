using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror.Experimental
{
	// Token: 0x02000021 RID: 33
	[Token(Token = "0x2000021")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x54300", Offset = "0x53700")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x54300", Offset = "0x53700")]
	public class NetworkRigidbody2D : NetworkBehaviour
	{
		// Token: 0x06000173 RID: 371 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000173")]
		[Address(RVA = "0x2F92E0", Offset = "0x2F86E0", VA = "0x102F92E0")]
		private void OnValidate()
		{
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00002448 File Offset: 0x00000648
		[Token(Token = "0x17000018")]
		private bool IgnoreSync
		{
			[Token(Token = "0x6000174")]
			[Address(RVA = "0x2FA6E0", Offset = "0x2F9AE0", VA = "0x102FA6E0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000175 RID: 373 RVA: 0x00002460 File Offset: 0x00000660
		[Token(Token = "0x17000019")]
		private bool ClientWithAuthority
		{
			[Token(Token = "0x6000175")]
			[Address(RVA = "0x2FA6C0", Offset = "0x2F9AC0", VA = "0x102FA6C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000176")]
		[Address(RVA = "0x2F9350", Offset = "0x2F8750", VA = "0x102F9350")]
		private void OnVelocityChanged(Vector2 _, Vector2 newValue)
		{
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000177")]
		[Address(RVA = "0x2F91F0", Offset = "0x2F85F0", VA = "0x102F91F0")]
		private void OnAngularVelocityChanged(float _, float newValue)
		{
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000178")]
		[Address(RVA = "0x2F9290", Offset = "0x2F8690", VA = "0x102F9290")]
		private void OnIsKinematicChanged(bool _, bool newValue)
		{
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000179")]
		[Address(RVA = "0x2F9240", Offset = "0x2F8640", VA = "0x102F9240")]
		private void OnGravityScaleChanged(float _, float newValue)
		{
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017A")]
		[Address(RVA = "0x2F93A0", Offset = "0x2F87A0", VA = "0x102F93A0")]
		private void OnuDragChanged(float _, float newValue)
		{
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017B")]
		[Address(RVA = "0x2F91A0", Offset = "0x2F85A0", VA = "0x102F91A0")]
		private void OnAngularDragChanged(float _, float newValue)
		{
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017C")]
		[Address(RVA = "0x2FA160", Offset = "0x2F9560", VA = "0x102FA160")]
		internal void Update()
		{
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017D")]
		[Address(RVA = "0x2F8900", Offset = "0x2F7D00", VA = "0x102F8900")]
		internal void FixedUpdate()
		{
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017E")]
		[Address(RVA = "0x2F9E40", Offset = "0x2F9240", VA = "0x102F9E40")]
		[Server]
		private void SyncToClients()
		{
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017F")]
		[Address(RVA = "0x2F9860", Offset = "0x2F8C60", VA = "0x102F9860")]
		[Client]
		private void SendToServer()
		{
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000180")]
		[Address(RVA = "0x2F9940", Offset = "0x2F8D40", VA = "0x102F9940")]
		[Client]
		private void SendVelocity()
		{
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000181")]
		[Address(RVA = "0x2F93F0", Offset = "0x2F87F0", VA = "0x102F93F0")]
		[Client]
		private void SendRigidBodySettings()
		{
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000182")]
		[Address(RVA = "0x2F80E0", Offset = "0x2F74E0", VA = "0x102F80E0")]
		[Command]
		private void CmdSendVelocity(Vector2 velocity)
		{
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000183")]
		[Address(RVA = "0x2F8050", Offset = "0x2F7450", VA = "0x102F8050")]
		[Command]
		private void CmdSendVelocityAndAngular(Vector2 velocity, float angularVelocity)
		{
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000184")]
		[Address(RVA = "0x2F7FD0", Offset = "0x2F73D0", VA = "0x102F7FD0")]
		[Command]
		private void CmdSendIsKinematic(bool isKinematic)
		{
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000185")]
		[Address(RVA = "0x2F7E20", Offset = "0x2F7220", VA = "0x102F7E20")]
		[Command]
		private void CmdChangeGravityScale(float gravityScale)
		{
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000186")]
		[Address(RVA = "0x2F7F40", Offset = "0x2F7340", VA = "0x102F7F40")]
		[Command]
		private void CmdSendDrag(float drag)
		{
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000187")]
		[Address(RVA = "0x2F7EB0", Offset = "0x2F72B0", VA = "0x102F7EB0")]
		[Command]
		private void CmdSendAngularDrag(float angularDrag)
		{
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000188")]
		[Address(RVA = "0x2FA650", Offset = "0x2F9A50", VA = "0x102FA650")]
		public NetworkRigidbody2D()
		{
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000189")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void MirrorProcessed()
		{
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00002478 File Offset: 0x00000678
		// (set) Token: 0x0600018B RID: 395 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001A")]
		public Vector2 Networkvelocity
		{
			[Token(Token = "0x600018A")]
			[Address(RVA = "0x2FA770", Offset = "0x2F9B70", VA = "0x102FA770")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x600018B")]
			[Address(RVA = "0x2FA9D0", Offset = "0x2F9DD0", VA = "0x102FA9D0")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00002490 File Offset: 0x00000690
		// (set) Token: 0x0600018D RID: 397 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001B")]
		public float NetworkangularVelocity
		{
			[Token(Token = "0x600018C")]
			[Address(RVA = "0x2FA730", Offset = "0x2F9B30", VA = "0x102FA730")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600018D")]
			[Address(RVA = "0x2FA810", Offset = "0x2F9C10", VA = "0x102FA810")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600018E RID: 398 RVA: 0x000024A8 File Offset: 0x000006A8
		// (set) Token: 0x0600018F RID: 399 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001C")]
		public bool NetworkisKinematic
		{
			[Token(Token = "0x600018E")]
			[Address(RVA = "0x2FA760", Offset = "0x2F9B60", VA = "0x102FA760")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600018F")]
			[Address(RVA = "0x2FA960", Offset = "0x2F9D60", VA = "0x102FA960")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000190 RID: 400 RVA: 0x000024C0 File Offset: 0x000006C0
		// (set) Token: 0x06000191 RID: 401 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001D")]
		public float NetworkgravityScale
		{
			[Token(Token = "0x6000190")]
			[Address(RVA = "0x2FA750", Offset = "0x2F9B50", VA = "0x102FA750")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000191")]
			[Address(RVA = "0x2FA8F0", Offset = "0x2F9CF0", VA = "0x102FA8F0")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000192 RID: 402 RVA: 0x000024D8 File Offset: 0x000006D8
		// (set) Token: 0x06000193 RID: 403 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001E")]
		public float Networkdrag
		{
			[Token(Token = "0x6000192")]
			[Address(RVA = "0x2FA740", Offset = "0x2F9B40", VA = "0x102FA740")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000193")]
			[Address(RVA = "0x2FA880", Offset = "0x2F9C80", VA = "0x102FA880")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000194 RID: 404 RVA: 0x000024F0 File Offset: 0x000006F0
		// (set) Token: 0x06000195 RID: 405 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001F")]
		public float NetworkangularDrag
		{
			[Token(Token = "0x6000194")]
			[Address(RVA = "0x2FA720", Offset = "0x2F9B20", VA = "0x102FA720")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000195")]
			[Address(RVA = "0x2FA7A0", Offset = "0x2F9BA0", VA = "0x102FA7A0")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000196")]
		[Address(RVA = "0x2FA430", Offset = "0x2F9830", VA = "0x102FA430")]
		protected void UserCode_CmdSendVelocity__Vector2(Vector2 velocity)
		{
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000197")]
		[Address(RVA = "0x2F9060", Offset = "0x2F8460", VA = "0x102F9060")]
		protected static void InvokeUserCode_CmdSendVelocity__Vector2(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000198")]
		[Address(RVA = "0x2FA3B0", Offset = "0x2F97B0", VA = "0x102FA3B0")]
		protected void UserCode_CmdSendVelocityAndAngular__Vector2__Single(Vector2 velocity, float angularVelocity)
		{
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000199")]
		[Address(RVA = "0x2F8ED0", Offset = "0x2F82D0", VA = "0x102F8ED0")]
		protected static void InvokeUserCode_CmdSendVelocityAndAngular__Vector2__Single(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019A")]
		[Address(RVA = "0x2FA370", Offset = "0x2F9770", VA = "0x102FA370")]
		protected void UserCode_CmdSendIsKinematic__Boolean(bool isKinematic)
		{
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019B")]
		[Address(RVA = "0x2F8D90", Offset = "0x2F8190", VA = "0x102F8D90")]
		protected static void InvokeUserCode_CmdSendIsKinematic__Boolean(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019C")]
		[Address(RVA = "0x2FA280", Offset = "0x2F9680", VA = "0x102FA280")]
		protected void UserCode_CmdChangeGravityScale__Single(float gravityScale)
		{
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019D")]
		[Address(RVA = "0x2F89A0", Offset = "0x2F7DA0", VA = "0x102F89A0")]
		protected static void InvokeUserCode_CmdChangeGravityScale__Single(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019E")]
		[Address(RVA = "0x2FA320", Offset = "0x2F9720", VA = "0x102FA320")]
		protected void UserCode_CmdSendDrag__Single(float drag)
		{
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019F")]
		[Address(RVA = "0x2F8C40", Offset = "0x2F8040", VA = "0x102F8C40")]
		protected static void InvokeUserCode_CmdSendDrag__Single(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A0")]
		[Address(RVA = "0x2FA2D0", Offset = "0x2F96D0", VA = "0x102FA2D0")]
		protected void UserCode_CmdSendAngularDrag__Single(float angularDrag)
		{
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A1")]
		[Address(RVA = "0x2F8AF0", Offset = "0x2F7EF0", VA = "0x102F8AF0")]
		protected static void InvokeUserCode_CmdSendAngularDrag__Single(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A2")]
		[Address(RVA = "0x2FA470", Offset = "0x2F9870", VA = "0x102FA470")]
		static NetworkRigidbody2D()
		{
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A3")]
		[Address(RVA = "0x2F9CB0", Offset = "0x2F90B0", VA = "0x102F9CB0", Slot = "6")]
		public override void SerializeSyncVars(NetworkWriter writer, bool forceAll)
		{
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A4")]
		[Address(RVA = "0x2F8160", Offset = "0x2F7560", VA = "0x102F8160", Slot = "7")]
		public override void DeserializeSyncVars(NetworkReader reader, bool initialState)
		{
		}

		// Token: 0x040000B2 RID: 178
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40000B2")]
		[SerializeField]
		[Attribute(Name = "HeaderAttribute", RVA = "0x51A40", Offset = "0x50E40")]
		internal Rigidbody2D target;

		// Token: 0x040000B3 RID: 179
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40000B3")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52310", Offset = "0x51710")]
		public bool clientAuthority;

		// Token: 0x040000B4 RID: 180
		[Cpp2IlInjected.FieldOffset(Offset = "0x4D")]
		[Token(Token = "0x40000B4")]
		[SerializeField]
		[Attribute(Name = "HeaderAttribute", RVA = "0x523A0", Offset = "0x517A0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x523A0", Offset = "0x517A0")]
		private bool syncVelocity;

		// Token: 0x040000B5 RID: 181
		[Cpp2IlInjected.FieldOffset(Offset = "0x4E")]
		[Token(Token = "0x40000B5")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52550", Offset = "0x51950")]
		private bool clearVelocity;

		// Token: 0x040000B6 RID: 182
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40000B6")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52670", Offset = "0x51A70")]
		private float velocitySensitivity;

		// Token: 0x040000B7 RID: 183
		[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40000B7")]
		[SerializeField]
		[Attribute(Name = "HeaderAttribute", RVA = "0x52800", Offset = "0x51C00")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52800", Offset = "0x51C00")]
		private bool syncAngularVelocity;

		// Token: 0x040000B8 RID: 184
		[Cpp2IlInjected.FieldOffset(Offset = "0x55")]
		[Token(Token = "0x40000B8")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x529B0", Offset = "0x51DB0")]
		private bool clearAngularVelocity;

		// Token: 0x040000B9 RID: 185
		[Cpp2IlInjected.FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40000B9")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52670", Offset = "0x51A70")]
		private float angularVelocitySensitivity;

		// Token: 0x040000BA RID: 186
		[Cpp2IlInjected.FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40000BA")]
		private readonly NetworkRigidbody2D.ClientSyncState previousValue;

		// Token: 0x040000BB RID: 187
		[Cpp2IlInjected.FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40000BB")]
		[SyncVar]
		private Vector2 velocity;

		// Token: 0x040000BC RID: 188
		[Cpp2IlInjected.FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40000BC")]
		[SyncVar]
		private float angularVelocity;

		// Token: 0x040000BD RID: 189
		[Cpp2IlInjected.FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40000BD")]
		[SyncVar]
		private bool isKinematic;

		// Token: 0x040000BE RID: 190
		[Cpp2IlInjected.FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40000BE")]
		[SyncVar]
		private float gravityScale;

		// Token: 0x040000BF RID: 191
		[Cpp2IlInjected.FieldOffset(Offset = "0x74")]
		[Token(Token = "0x40000BF")]
		[SyncVar]
		private float drag;

		// Token: 0x040000C0 RID: 192
		[Cpp2IlInjected.FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40000C0")]
		[SyncVar]
		private float angularDrag;

		// Token: 0x02000022 RID: 34
		[Token(Token = "0x2000022")]
		public class ClientSyncState
		{
			// Token: 0x060001A5 RID: 421 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001A5")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public ClientSyncState()
			{
			}

			// Token: 0x040000C1 RID: 193
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40000C1")]
			public float nextSyncTime;

			// Token: 0x040000C2 RID: 194
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40000C2")]
			public Vector2 velocity;

			// Token: 0x040000C3 RID: 195
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40000C3")]
			public float angularVelocity;

			// Token: 0x040000C4 RID: 196
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40000C4")]
			public bool isKinematic;

			// Token: 0x040000C5 RID: 197
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40000C5")]
			public float gravityScale;

			// Token: 0x040000C6 RID: 198
			[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
			[Token(Token = "0x40000C6")]
			public float drag;

			// Token: 0x040000C7 RID: 199
			[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
			[Token(Token = "0x40000C7")]
			public float angularDrag;
		}
	}
}
