using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000017 RID: 23
	[Token(Token = "0x2000017")]
	public abstract class NetworkTransformBase : NetworkBehaviour
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00002238 File Offset: 0x00000438
		[Token(Token = "0x17000009")]
		protected bool IsClientWithAuthority
		{
			[Token(Token = "0x60000D0")]
			[Address(RVA = "0x3030C0", Offset = "0x3024C0", VA = "0x103030C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "16")]
		protected virtual void Awake()
		{
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D2")]
		[Address(RVA = "0x302A00", Offset = "0x301E00", VA = "0x10302A00", Slot = "17")]
		protected virtual void OnValidate()
		{
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00002250 File Offset: 0x00000450
		[Token(Token = "0x60000D3")]
		[Address(RVA = "0x3021C0", Offset = "0x3015C0", VA = "0x103021C0", Slot = "18")]
		protected virtual TransformSnapshot Construct()
		{
			return default(TransformSnapshot);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D4")]
		[Address(RVA = "0x301C30", Offset = "0x301030", VA = "0x10301C30")]
		protected void AddSnapshot(SortedList<double, TransformSnapshot> snapshots, double timeStamp, Vector3? position, Quaternion? rotation, Vector3? scale)
		{
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D5")]
		[Address(RVA = "0x301FF0", Offset = "0x3013F0", VA = "0x10301FF0", Slot = "19")]
		protected virtual void Apply(TransformSnapshot interpolated)
		{
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D6")]
		[Address(RVA = "0x3029B0", Offset = "0x301DB0", VA = "0x103029B0", Slot = "20")]
		protected virtual void OnTeleport(Vector3 destination)
		{
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D7")]
		[Address(RVA = "0x302940", Offset = "0x301D40", VA = "0x10302940", Slot = "21")]
		protected virtual void OnTeleport(Vector3 destination, Quaternion rotation)
		{
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D8")]
		[Address(RVA = "0x302BE0", Offset = "0x301FE0", VA = "0x10302BE0")]
		[ClientRpc]
		public void RpcTeleport(Vector3 destination)
		{
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D9")]
		[Address(RVA = "0x302B30", Offset = "0x301F30", VA = "0x10302B30")]
		[ClientRpc]
		public void RpcTeleport(Vector3 destination, Quaternion rotation)
		{
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DA")]
		[Address(RVA = "0x302130", Offset = "0x301530", VA = "0x10302130")]
		[Command]
		public void CmdTeleport(Vector3 destination)
		{
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DB")]
		[Address(RVA = "0x302080", Offset = "0x301480", VA = "0x10302080")]
		[Command]
		public void CmdTeleport(Vector3 destination, Quaternion rotation)
		{
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DC")]
		[Address(RVA = "0x302AD0", Offset = "0x301ED0", VA = "0x10302AD0", Slot = "22")]
		public virtual void Reset()
		{
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DD")]
		[Address(RVA = "0x302920", Offset = "0x301D20", VA = "0x10302920", Slot = "23")]
		protected virtual void OnDisable()
		{
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DE")]
		[Address(RVA = "0x302920", Offset = "0x301D20", VA = "0x10302920", Slot = "24")]
		protected virtual void OnEnable()
		{
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DF")]
		[Address(RVA = "0x303000", Offset = "0x302400", VA = "0x10303000")]
		protected NetworkTransformBase()
		{
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E0")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void MirrorProcessed()
		{
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E1")]
		[Address(RVA = "0x302E60", Offset = "0x302260", VA = "0x10302E60")]
		protected void UserCode_RpcTeleport__Vector3(Vector3 destination)
		{
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E2")]
		[Address(RVA = "0x302820", Offset = "0x301C20", VA = "0x10302820")]
		protected static void InvokeUserCode_RpcTeleport__Vector3(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E3")]
		[Address(RVA = "0x302E20", Offset = "0x302220", VA = "0x10302E20")]
		protected void UserCode_RpcTeleport__Vector3__Quaternion(Vector3 destination, Quaternion rotation)
		{
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E4")]
		[Address(RVA = "0x3026F0", Offset = "0x301AF0", VA = "0x103026F0")]
		protected static void InvokeUserCode_RpcTeleport__Vector3__Quaternion(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E5")]
		[Address(RVA = "0x302D60", Offset = "0x302160", VA = "0x10302D60")]
		protected void UserCode_CmdTeleport__Vector3(Vector3 destination)
		{
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E6")]
		[Address(RVA = "0x302510", Offset = "0x301910", VA = "0x10302510")]
		protected static void InvokeUserCode_CmdTeleport__Vector3(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E7")]
		[Address(RVA = "0x302C70", Offset = "0x302070", VA = "0x10302C70")]
		protected void UserCode_CmdTeleport__Vector3__Quaternion(Vector3 destination, Quaternion rotation)
		{
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E8")]
		[Address(RVA = "0x3022F0", Offset = "0x3016F0", VA = "0x103022F0")]
		protected static void InvokeUserCode_CmdTeleport__Vector3__Quaternion(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E9")]
		[Address(RVA = "0x302EA0", Offset = "0x3022A0", VA = "0x10302EA0")]
		static NetworkTransformBase()
		{
		}

		// Token: 0x04000055 RID: 85
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000055")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x4FBD0", Offset = "0x4EFD0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4FBD0", Offset = "0x4EFD0")]
		public Transform target;

		// Token: 0x04000056 RID: 86
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000056")]
		[Obsolete]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x4FDA0", Offset = "0x4F1A0")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x4FDA0", Offset = "0x4F1A0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4FDA0", Offset = "0x4F1A0")]
		public bool clientAuthority;

		// Token: 0x04000057 RID: 87
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000057")]
		public readonly SortedList<double, TransformSnapshot> clientSnapshots;

		// Token: 0x04000058 RID: 88
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000058")]
		public readonly SortedList<double, TransformSnapshot> serverSnapshots;

		// Token: 0x04000059 RID: 89
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000059")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x4FF80", Offset = "0x4F380")]
		public bool syncPosition;

		// Token: 0x0400005A RID: 90
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005A")]
		public bool syncRotation;

		// Token: 0x0400005B RID: 91
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005B")]
		public bool syncScale;

		// Token: 0x0400005C RID: 92
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005C")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x224B0", Offset = "0x218B0")]
		public bool showGizmos;

		// Token: 0x0400005D RID: 93
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005D")]
		public bool showOverlay;

		// Token: 0x0400005E RID: 94
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400005E")]
		public Color overlayColor;
	}
}
