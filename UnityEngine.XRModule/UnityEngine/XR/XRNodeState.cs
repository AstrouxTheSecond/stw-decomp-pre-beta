using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	[UsedByNativeCode]
	public struct XRNodeState
	{
		// Token: 0x17000001 RID: 1
		// (set) Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000001")]
		public ulong uniqueID
		{
			[Token(Token = "0x6000003")]
			[Address(RVA = "0x442D70", Offset = "0x442170", VA = "0x10442D70")]
			set
			{
			}
		}

		// Token: 0x17000002 RID: 2
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000002")]
		public XRNode nodeType
		{
			[Token(Token = "0x6000004")]
			[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
			set
			{
			}
		}

		// Token: 0x17000003 RID: 3
		// (set) Token: 0x06000005 RID: 5 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000003")]
		public bool tracked
		{
			[Token(Token = "0x6000005")]
			[Address(RVA = "0x1060C90", Offset = "0x1060090", VA = "0x11060C90")]
			set
			{
			}
		}

		// Token: 0x0400001C RID: 28
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001C")]
		private XRNode m_Type;

		// Token: 0x0400001D RID: 29
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400001D")]
		private AvailableTrackingData m_AvailableFields;

		// Token: 0x0400001E RID: 30
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400001E")]
		private Vector3 m_Position;

		// Token: 0x0400001F RID: 31
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400001F")]
		private Quaternion m_Rotation;

		// Token: 0x04000020 RID: 32
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000020")]
		private Vector3 m_Velocity;

		// Token: 0x04000021 RID: 33
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000021")]
		private Vector3 m_AngularVelocity;

		// Token: 0x04000022 RID: 34
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000022")]
		private Vector3 m_Acceleration;

		// Token: 0x04000023 RID: 35
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000023")]
		private Vector3 m_AngularAcceleration;

		// Token: 0x04000024 RID: 36
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000024")]
		private int m_Tracked;

		// Token: 0x04000025 RID: 37
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000025")]
		private ulong m_UniqueID;
	}
}
