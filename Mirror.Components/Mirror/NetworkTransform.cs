using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000019 RID: 25
	[Token(Token = "0x2000019")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x50BA0", Offset = "0x4FFA0")]
	public class NetworkTransform : NetworkTransformBase
	{
		// Token: 0x060000F9 RID: 249 RVA: 0x000022C8 File Offset: 0x000004C8
		[Token(Token = "0x60000F9")]
		[Address(RVA = "0x304F40", Offset = "0x304340", VA = "0x10304F40", Slot = "25")]
		protected virtual bool CompareSnapshots(TransformSnapshot currentSnapshot)
		{
			return default(bool);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FA")]
		[Address(RVA = "0x304E80", Offset = "0x304280", VA = "0x10304E80")]
		[Command]
		private void CmdClientToServerSync(Vector3? position, Quaternion? rotation, Vector3? scale)
		{
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FB")]
		[Address(RVA = "0x305420", Offset = "0x304820", VA = "0x10305420", Slot = "26")]
		protected virtual void OnClientToServerSync(Vector3? position, Quaternion? rotation, Vector3? scale)
		{
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FC")]
		[Address(RVA = "0x305920", Offset = "0x304D20", VA = "0x10305920")]
		[ClientRpc]
		private void RpcServerToClientSync(Vector3? position, Quaternion? rotation, Vector3? scale)
		{
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FD")]
		[Address(RVA = "0x305760", Offset = "0x304B60", VA = "0x10305760", Slot = "27")]
		protected virtual void OnServerToClientSync(Vector3? position, Quaternion? rotation, Vector3? scale)
		{
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FE")]
		[Address(RVA = "0x305690", Offset = "0x304A90", VA = "0x10305690", Slot = "4")]
		public override void OnSerialize(NetworkWriter writer, bool initialState)
		{
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FF")]
		[Address(RVA = "0x3055C0", Offset = "0x3049C0", VA = "0x103055C0", Slot = "5")]
		public override void OnDeserialize(NetworkReader reader, bool initialState)
		{
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000100")]
		[Address(RVA = "0x305ED0", Offset = "0x3052D0", VA = "0x10305ED0")]
		private void UpdateServer()
		{
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000101")]
		[Address(RVA = "0x3059E0", Offset = "0x304DE0", VA = "0x103059E0")]
		private void UpdateClient()
		{
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000102")]
		[Address(RVA = "0x306340", Offset = "0x305740", VA = "0x10306340")]
		private void Update()
		{
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000103")]
		[Address(RVA = "0x306540", Offset = "0x305940", VA = "0x10306540")]
		public NetworkTransform()
		{
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000104")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void MirrorProcessed()
		{
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000105")]
		[Address(RVA = "0x306380", Offset = "0x305780", VA = "0x10306380")]
		protected void UserCode_CmdClientToServerSync__Nullable`1__Nullable`1__Nullable(Vector3? position, Quaternion? rotation, Vector3? scale)
		{
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000106")]
		[Address(RVA = "0x305100", Offset = "0x304500", VA = "0x10305100")]
		protected static void InvokeUserCode_CmdClientToServerSync__Nullable`1__Nullable`1__Nullable(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000107")]
		[Address(RVA = "0x306410", Offset = "0x305810", VA = "0x10306410")]
		protected void UserCode_RpcServerToClientSync__Nullable`1__Nullable`1__Nullable(Vector3? position, Quaternion? rotation, Vector3? scale)
		{
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000108")]
		[Address(RVA = "0x3052D0", Offset = "0x3046D0", VA = "0x103052D0")]
		protected static void InvokeUserCode_RpcServerToClientSync__Nullable`1__Nullable`1__Nullable(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000109")]
		[Address(RVA = "0x306460", Offset = "0x305860", VA = "0x10306460")]
		static NetworkTransform()
		{
		}

		// Token: 0x0400006B RID: 107
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x400006B")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x50500", Offset = "0x4F900")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x50500", Offset = "0x4F900")]
		public bool onlySyncOnChange;

		// Token: 0x0400006C RID: 108
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x400006C")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x50CD0", Offset = "0x500D0")]
		public float bufferResetMultiplier;

		// Token: 0x0400006D RID: 109
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x400006D")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x50E20", Offset = "0x50220")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x50E20", Offset = "0x50220")]
		public float positionSensitivity;

		// Token: 0x0400006E RID: 110
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x400006E")]
		public float rotationSensitivity;

		// Token: 0x0400006F RID: 111
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x400006F")]
		public float scaleSensitivity;

		// Token: 0x04000070 RID: 112
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000070")]
		protected bool positionChanged;

		// Token: 0x04000071 RID: 113
		[FieldOffset(Offset = "0x85")]
		[Token(Token = "0x4000071")]
		protected bool rotationChanged;

		// Token: 0x04000072 RID: 114
		[FieldOffset(Offset = "0x86")]
		[Token(Token = "0x4000072")]
		protected bool scaleChanged;

		// Token: 0x04000073 RID: 115
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000073")]
		protected TransformSnapshot lastSnapshot;

		// Token: 0x04000074 RID: 116
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000074")]
		protected bool cachedSnapshotComparison;

		// Token: 0x04000075 RID: 117
		[FieldOffset(Offset = "0xC1")]
		[Token(Token = "0x4000075")]
		protected bool hasSentUnchangedPosition;

		// Token: 0x04000076 RID: 118
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x4000076")]
		private double lastClientSendTime;

		// Token: 0x04000077 RID: 119
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x4000077")]
		private double lastServerSendTime;
	}
}
