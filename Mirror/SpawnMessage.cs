using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x0200001E RID: 30
	[Token(Token = "0x200001E")]
	public struct SpawnMessage : NetworkMessage
	{
		// Token: 0x04000023 RID: 35
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000023")]
		public uint netId;

		// Token: 0x04000024 RID: 36
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000024")]
		public bool isLocalPlayer;

		// Token: 0x04000025 RID: 37
		[FieldOffset(Offset = "0x5")]
		[Token(Token = "0x4000025")]
		public bool isOwner;

		// Token: 0x04000026 RID: 38
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000026")]
		public ulong sceneId;

		// Token: 0x04000027 RID: 39
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000027")]
		public uint assetId;

		// Token: 0x04000028 RID: 40
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000028")]
		public Vector3 position;

		// Token: 0x04000029 RID: 41
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000029")]
		public Quaternion rotation;

		// Token: 0x0400002A RID: 42
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400002A")]
		public Vector3 scale;

		// Token: 0x0400002B RID: 43
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400002B")]
		public ArraySegment<byte> payload;
	}
}
