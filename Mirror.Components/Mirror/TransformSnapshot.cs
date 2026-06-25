using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x0200001B RID: 27
	[Token(Token = "0x200001B")]
	public struct TransformSnapshot : Snapshot
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600010C RID: 268 RVA: 0x000022E0 File Offset: 0x000004E0
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000A")]
		public double remoteTime
		{
			[Token(Token = "0x600010C")]
			[Address(RVA = "0x3D8D00", Offset = "0x3D8100", VA = "0x103D8D00", Slot = "4")]
			[CompilerGenerated]
			get
			{
				return 0.0;
			}
			[Token(Token = "0x600010D")]
			[Address(RVA = "0x619B50", Offset = "0x618F50", VA = "0x10619B50", Slot = "5")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600010E RID: 270 RVA: 0x000022F8 File Offset: 0x000004F8
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000B")]
		public double localTime
		{
			[Token(Token = "0x600010E")]
			[Address(RVA = "0x62A680", Offset = "0x629A80", VA = "0x1062A680", Slot = "6")]
			[CompilerGenerated]
			get
			{
				return 0.0;
			}
			[Token(Token = "0x600010F")]
			[Address(RVA = "0x62A690", Offset = "0x629A90", VA = "0x1062A690", Slot = "7")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000110")]
		[Address(RVA = "0x1034100", Offset = "0x1033500", VA = "0x11034100")]
		public TransformSnapshot(double remoteTime, double localTime, Vector3 position, Quaternion rotation, Vector3 scale)
		{
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00002310 File Offset: 0x00000510
		[Token(Token = "0x6000111")]
		[Address(RVA = "0x1033F90", Offset = "0x1033390", VA = "0x11033F90")]
		public static TransformSnapshot Interpolate(TransformSnapshot from, TransformSnapshot to, double t)
		{
			return default(TransformSnapshot);
		}

		// Token: 0x04000078 RID: 120
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000078")]
		[CompilerGenerated]
		private double <remoteTime>k__BackingField;

		// Token: 0x04000079 RID: 121
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000079")]
		[CompilerGenerated]
		private double <localTime>k__BackingField;

		// Token: 0x0400007A RID: 122
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400007A")]
		public Vector3 position;

		// Token: 0x0400007B RID: 123
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400007B")]
		public Quaternion rotation;

		// Token: 0x0400007C RID: 124
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400007C")]
		public Vector3 scale;
	}
}
