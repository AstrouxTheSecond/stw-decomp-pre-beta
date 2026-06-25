using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror.Experimental
{
	// Token: 0x0200001F RID: 31
	[Token(Token = "0x200001F")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x52140", Offset = "0x51540")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x52140", Offset = "0x51540")]
	public class NetworkRigidbody : NetworkBehaviour
	{
		// Token: 0x06000140 RID: 320 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000140")]
		[Address(RVA = "0x2FBFE0", Offset = "0x2FB3E0", VA = "0x102FBFE0")]
		private void OnValidate()
		{
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00002388 File Offset: 0x00000588
		[Token(Token = "0x17000010")]
		private bool IgnoreSync
		{
			[Token(Token = "0x6000141")]
			[Address(RVA = "0x2FA6E0", Offset = "0x2F9AE0", VA = "0x102FA6E0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000142 RID: 322 RVA: 0x000023A0 File Offset: 0x000005A0
		[Token(Token = "0x17000011")]
		private bool ClientWithAuthority
		{
			[Token(Token = "0x6000142")]
			[Address(RVA = "0x2FA6C0", Offset = "0x2F9AC0", VA = "0x102FA6C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000143")]
		[Address(RVA = "0x2FC050", Offset = "0x2FB450", VA = "0x102FC050")]
		private void OnVelocityChanged(Vector3 _, Vector3 newValue)
		{
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000144")]
		[Address(RVA = "0x2FBEE0", Offset = "0x2FB2E0", VA = "0x102FBEE0")]
		private void OnAngularVelocityChanged(Vector3 _, Vector3 newValue)
		{
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000145")]
		[Address(RVA = "0x2FBF40", Offset = "0x2FB340", VA = "0x102FBF40")]
		private void OnIsKinematicChanged(bool _, bool newValue)
		{
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000146")]
		[Address(RVA = "0x2FBF90", Offset = "0x2FB390", VA = "0x102FBF90")]
		private void OnUseGravityChanged(bool _, bool newValue)
		{
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000147")]
		[Address(RVA = "0x2FC0B0", Offset = "0x2FB4B0", VA = "0x102FC0B0")]
		private void OnuDragChanged(float _, float newValue)
		{
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000148")]
		[Address(RVA = "0x2FBE90", Offset = "0x2FB290", VA = "0x102FBE90")]
		private void OnAngularDragChanged(float _, float newValue)
		{
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000149")]
		[Address(RVA = "0x2FD000", Offset = "0x2FC400", VA = "0x102FD000")]
		internal void Update()
		{
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014A")]
		[Address(RVA = "0x2FB510", Offset = "0x2FA910", VA = "0x102FB510")]
		internal void FixedUpdate()
		{
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014B")]
		[Address(RVA = "0x2FCC20", Offset = "0x2FC020", VA = "0x102FCC20")]
		[Server]
		private void SyncToClients()
		{
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014C")]
		[Address(RVA = "0x2FC540", Offset = "0x2FB940", VA = "0x102FC540")]
		[Client]
		private void SendToServer()
		{
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014D")]
		[Address(RVA = "0x2FC620", Offset = "0x2FBA20", VA = "0x102FC620")]
		[Client]
		private void SendVelocity()
		{
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014E")]
		[Address(RVA = "0x2FC100", Offset = "0x2FB500", VA = "0x102FC100")]
		[Client]
		private void SendRigidBodySettings()
		{
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014F")]
		[Address(RVA = "0x2FAE00", Offset = "0x2FA200", VA = "0x102FAE00")]
		[Command]
		private void CmdSendVelocity(Vector3 velocity)
		{
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000150")]
		[Address(RVA = "0x2FAD50", Offset = "0x2FA150", VA = "0x102FAD50")]
		[Command]
		private void CmdSendVelocityAndAngular(Vector3 velocity, Vector3 angularVelocity)
		{
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000151")]
		[Address(RVA = "0x2FAC50", Offset = "0x2FA050", VA = "0x102FAC50")]
		[Command]
		private void CmdSendIsKinematic(bool isKinematic)
		{
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000152")]
		[Address(RVA = "0x2FACD0", Offset = "0x2FA0D0", VA = "0x102FACD0")]
		[Command]
		private void CmdSendUseGravity(bool useGravity)
		{
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000153")]
		[Address(RVA = "0x2FABC0", Offset = "0x2F9FC0", VA = "0x102FABC0")]
		[Command]
		private void CmdSendDrag(float drag)
		{
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000154")]
		[Address(RVA = "0x2FAB30", Offset = "0x2F9F30", VA = "0x102FAB30")]
		[Command]
		private void CmdSendAngularDrag(float angularDrag)
		{
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000155")]
		[Address(RVA = "0x2FD530", Offset = "0x2FC930", VA = "0x102FD530")]
		public NetworkRigidbody()
		{
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000156")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void MirrorProcessed()
		{
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000157 RID: 343 RVA: 0x000023B8 File Offset: 0x000005B8
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000012")]
		public Vector3 Networkvelocity
		{
			[Token(Token = "0x6000157")]
			[Address(RVA = "0x2F77A0", Offset = "0x2F6BA0", VA = "0x102F77A0")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x6000158")]
			[Address(RVA = "0x2FD800", Offset = "0x2FCC00", VA = "0x102FD800")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000159 RID: 345 RVA: 0x000023D0 File Offset: 0x000005D0
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000013")]
		public Vector3 NetworkangularVelocity
		{
			[Token(Token = "0x6000159")]
			[Address(RVA = "0x2F7780", Offset = "0x2F6B80", VA = "0x102F7780")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x600015A")]
			[Address(RVA = "0x2FD630", Offset = "0x2FCA30", VA = "0x102FD630")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600015B RID: 347 RVA: 0x000023E8 File Offset: 0x000005E8
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000014")]
		public bool NetworkisKinematic
		{
			[Token(Token = "0x600015B")]
			[Address(RVA = "0x2DE110", Offset = "0x2DD510", VA = "0x102DE110")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600015C")]
			[Address(RVA = "0x2FD720", Offset = "0x2FCB20", VA = "0x102FD720")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00002400 File Offset: 0x00000600
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000015")]
		public bool NetworkuseGravity
		{
			[Token(Token = "0x600015D")]
			[Address(RVA = "0x2DD170", Offset = "0x2DC570", VA = "0x102DD170")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600015E")]
			[Address(RVA = "0x2FD790", Offset = "0x2FCB90", VA = "0x102FD790")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00002418 File Offset: 0x00000618
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000016")]
		public float Networkdrag
		{
			[Token(Token = "0x600015F")]
			[Address(RVA = "0x1A2900", Offset = "0x1A1D00", VA = "0x101A2900")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000160")]
			[Address(RVA = "0x2FD6B0", Offset = "0x2FCAB0", VA = "0x102FD6B0")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00002430 File Offset: 0x00000630
		// (set) Token: 0x06000162 RID: 354 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000017")]
		public float NetworkangularDrag
		{
			[Token(Token = "0x6000161")]
			[Address(RVA = "0x2FD5A0", Offset = "0x2FC9A0", VA = "0x102FD5A0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000162")]
			[Address(RVA = "0x2FD5B0", Offset = "0x2FC9B0", VA = "0x102FD5B0")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000163")]
		[Address(RVA = "0x2FD2F0", Offset = "0x2FC6F0", VA = "0x102FD2F0")]
		protected void UserCode_CmdSendVelocity__Vector3(Vector3 velocity)
		{
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000164")]
		[Address(RVA = "0x2FBD10", Offset = "0x2FB110", VA = "0x102FBD10")]
		protected static void InvokeUserCode_CmdSendVelocity__Vector3(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000165")]
		[Address(RVA = "0x2FD240", Offset = "0x2FC640", VA = "0x102FD240")]
		protected void UserCode_CmdSendVelocityAndAngular__Vector3__Vector3(Vector3 velocity, Vector3 angularVelocity)
		{
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000166")]
		[Address(RVA = "0x2FBB30", Offset = "0x2FAF30", VA = "0x102FBB30")]
		protected static void InvokeUserCode_CmdSendVelocityAndAngular__Vector3__Vector3(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000167")]
		[Address(RVA = "0x2FD1C0", Offset = "0x2FC5C0", VA = "0x102FD1C0")]
		protected void UserCode_CmdSendIsKinematic__Boolean(bool isKinematic)
		{
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000168")]
		[Address(RVA = "0x2FB8B0", Offset = "0x2FACB0", VA = "0x102FB8B0")]
		protected static void InvokeUserCode_CmdSendIsKinematic__Boolean(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000169")]
		[Address(RVA = "0x2FD200", Offset = "0x2FC600", VA = "0x102FD200")]
		protected void UserCode_CmdSendUseGravity__Boolean(bool useGravity)
		{
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016A")]
		[Address(RVA = "0x2FB9F0", Offset = "0x2FADF0", VA = "0x102FB9F0")]
		protected static void InvokeUserCode_CmdSendUseGravity__Boolean(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016B")]
		[Address(RVA = "0x2FD170", Offset = "0x2FC570", VA = "0x102FD170")]
		protected void UserCode_CmdSendDrag__Single(float drag)
		{
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016C")]
		[Address(RVA = "0x2FB760", Offset = "0x2FAB60", VA = "0x102FB760")]
		protected static void InvokeUserCode_CmdSendDrag__Single(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016D")]
		[Address(RVA = "0x2FD120", Offset = "0x2FC520", VA = "0x102FD120")]
		protected void UserCode_CmdSendAngularDrag__Single(float angularDrag)
		{
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016E")]
		[Address(RVA = "0x2FB610", Offset = "0x2FAA10", VA = "0x102FB610")]
		protected static void InvokeUserCode_CmdSendAngularDrag__Single(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016F")]
		[Address(RVA = "0x2FD350", Offset = "0x2FC750", VA = "0x102FD350")]
		static NetworkRigidbody()
		{
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000170")]
		[Address(RVA = "0x2FCA90", Offset = "0x2FBE90", VA = "0x102FCA90", Slot = "6")]
		public override void SerializeSyncVars(NetworkWriter writer, bool forceAll)
		{
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000171")]
		[Address(RVA = "0x2FAE90", Offset = "0x2FA290", VA = "0x102FAE90", Slot = "7")]
		public override void DeserializeSyncVars(NetworkReader reader, bool initialState)
		{
		}

		// Token: 0x0400009C RID: 156
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400009C")]
		[SerializeField]
		[Attribute(Name = "HeaderAttribute", RVA = "0x51A40", Offset = "0x50E40")]
		internal Rigidbody target;

		// Token: 0x0400009D RID: 157
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400009D")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52310", Offset = "0x51710")]
		public bool clientAuthority;

		// Token: 0x0400009E RID: 158
		[Cpp2IlInjected.FieldOffset(Offset = "0x4D")]
		[Token(Token = "0x400009E")]
		[SerializeField]
		[Attribute(Name = "HeaderAttribute", RVA = "0x523A0", Offset = "0x517A0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x523A0", Offset = "0x517A0")]
		private bool syncVelocity;

		// Token: 0x0400009F RID: 159
		[Cpp2IlInjected.FieldOffset(Offset = "0x4E")]
		[Token(Token = "0x400009F")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52550", Offset = "0x51950")]
		private bool clearVelocity;

		// Token: 0x040000A0 RID: 160
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40000A0")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52670", Offset = "0x51A70")]
		private float velocitySensitivity;

		// Token: 0x040000A1 RID: 161
		[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40000A1")]
		[SerializeField]
		[Attribute(Name = "HeaderAttribute", RVA = "0x52800", Offset = "0x51C00")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52800", Offset = "0x51C00")]
		private bool syncAngularVelocity;

		// Token: 0x040000A2 RID: 162
		[Cpp2IlInjected.FieldOffset(Offset = "0x55")]
		[Token(Token = "0x40000A2")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x529B0", Offset = "0x51DB0")]
		private bool clearAngularVelocity;

		// Token: 0x040000A3 RID: 163
		[Cpp2IlInjected.FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40000A3")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52670", Offset = "0x51A70")]
		private float angularVelocitySensitivity;

		// Token: 0x040000A4 RID: 164
		[Cpp2IlInjected.FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40000A4")]
		private readonly NetworkRigidbody.ClientSyncState previousValue;

		// Token: 0x040000A5 RID: 165
		[Cpp2IlInjected.FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40000A5")]
		[SyncVar]
		private Vector3 velocity;

		// Token: 0x040000A6 RID: 166
		[Cpp2IlInjected.FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40000A6")]
		[SyncVar]
		private Vector3 angularVelocity;

		// Token: 0x040000A7 RID: 167
		[Cpp2IlInjected.FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40000A7")]
		[SyncVar]
		private bool isKinematic;

		// Token: 0x040000A8 RID: 168
		[Cpp2IlInjected.FieldOffset(Offset = "0x79")]
		[Token(Token = "0x40000A8")]
		[SyncVar]
		private bool useGravity;

		// Token: 0x040000A9 RID: 169
		[Cpp2IlInjected.FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x40000A9")]
		[SyncVar]
		private float drag;

		// Token: 0x040000AA RID: 170
		[Cpp2IlInjected.FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40000AA")]
		[SyncVar]
		private float angularDrag;

		// Token: 0x02000020 RID: 32
		[Token(Token = "0x2000020")]
		public class ClientSyncState
		{
			// Token: 0x06000172 RID: 370 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000172")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public ClientSyncState()
			{
			}

			// Token: 0x040000AB RID: 171
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40000AB")]
			public double nextSyncTime;

			// Token: 0x040000AC RID: 172
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40000AC")]
			public Vector3 velocity;

			// Token: 0x040000AD RID: 173
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40000AD")]
			public Vector3 angularVelocity;

			// Token: 0x040000AE RID: 174
			[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
			[Token(Token = "0x40000AE")]
			public bool isKinematic;

			// Token: 0x040000AF RID: 175
			[Cpp2IlInjected.FieldOffset(Offset = "0x29")]
			[Token(Token = "0x40000AF")]
			public bool useGravity;

			// Token: 0x040000B0 RID: 176
			[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x40000B0")]
			public float drag;

			// Token: 0x040000B1 RID: 177
			[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
			[Token(Token = "0x40000B1")]
			public float angularDrag;
		}
	}
}
