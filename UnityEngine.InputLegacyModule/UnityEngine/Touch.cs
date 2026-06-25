using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x35A00", Offset = "0x34E00")]
	public struct Touch
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000001")]
		public int fingerId
		{
			[Token(Token = "0x6000001")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002068 File Offset: 0x00000268
		// (set) Token: 0x06000003 RID: 3 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000002")]
		public Vector2 position
		{
			[Token(Token = "0x6000002")]
			[Address(RVA = "0x106BA50", Offset = "0x106AE50", VA = "0x1106BA50")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x6000003")]
			[Address(RVA = "0x106BA80", Offset = "0x106AE80", VA = "0x1106BA80")]
			set
			{
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002080 File Offset: 0x00000280
		// (set) Token: 0x06000005 RID: 5 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000003")]
		public TouchPhase phase
		{
			[Token(Token = "0x6000004")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return TouchPhase.Began;
			}
			[Token(Token = "0x6000005")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002098 File Offset: 0x00000298
		[Token(Token = "0x17000004")]
		public TouchType type
		{
			[Token(Token = "0x6000006")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return TouchType.Direct;
			}
		}

		// Token: 0x0400000F RID: 15
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000F")]
		private int m_FingerId;

		// Token: 0x04000010 RID: 16
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000010")]
		private Vector2 m_Position;

		// Token: 0x04000011 RID: 17
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000011")]
		private Vector2 m_RawPosition;

		// Token: 0x04000012 RID: 18
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000012")]
		private Vector2 m_PositionDelta;

		// Token: 0x04000013 RID: 19
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000013")]
		private float m_TimeDelta;

		// Token: 0x04000014 RID: 20
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000014")]
		private int m_TapCount;

		// Token: 0x04000015 RID: 21
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000015")]
		private TouchPhase m_Phase;

		// Token: 0x04000016 RID: 22
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000016")]
		private TouchType m_Type;

		// Token: 0x04000017 RID: 23
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000017")]
		private float m_Pressure;

		// Token: 0x04000018 RID: 24
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000018")]
		private float m_maximumPossiblePressure;

		// Token: 0x04000019 RID: 25
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000019")]
		private float m_Radius;

		// Token: 0x0400001A RID: 26
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400001A")]
		private float m_RadiusVariance;

		// Token: 0x0400001B RID: 27
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400001B")]
		private float m_AltitudeAngle;

		// Token: 0x0400001C RID: 28
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400001C")]
		private float m_AzimuthAngle;
	}
}
