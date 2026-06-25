using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200003C RID: 60
	[Token(Token = "0x200003C")]
	[RequiredByNativeCode]
	[NativeType]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x47650", Offset = "0x46A50")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x47650", Offset = "0x46A50")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x47650", Offset = "0x46A50")]
	[Attribute(Name = "NativeClassAttribute", RVA = "0x47650", Offset = "0x46A50")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x47650", Offset = "0x46A50")]
	public struct Bounds : IEquatable<Bounds>
	{
		// Token: 0x06000105 RID: 261 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000105")]
		[Address(RVA = "0xA8CAC0", Offset = "0xA8BEC0", VA = "0x10A8CAC0")]
		public Bounds(Vector3 center, Vector3 size)
		{
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000027F0 File Offset: 0x000009F0
		[Token(Token = "0x6000106")]
		[Address(RVA = "0xA8C860", Offset = "0xA8BC60", VA = "0x10A8C860", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00002808 File Offset: 0x00000A08
		[Token(Token = "0x6000107")]
		[Address(RVA = "0xA8C760", Offset = "0xA8BB60", VA = "0x10A8C760", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00002820 File Offset: 0x00000A20
		[Token(Token = "0x6000108")]
		[Address(RVA = "0xA8C7E0", Offset = "0xA8BBE0", VA = "0x10A8C7E0", Slot = "4")]
		public bool Equals(Bounds other)
		{
			return default(bool);
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00002838 File Offset: 0x00000A38
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003A")]
		public Vector3 center
		{
			[Token(Token = "0x6000109")]
			[Address(RVA = "0xA2B590", Offset = "0xA2A990", VA = "0x10A2B590")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x600010A")]
			[Address(RVA = "0xA216C0", Offset = "0xA20AC0", VA = "0x10A216C0")]
			set
			{
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00002850 File Offset: 0x00000A50
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003B")]
		public Vector3 size
		{
			[Token(Token = "0x600010B")]
			[Address(RVA = "0xA8CCD0", Offset = "0xA8C0D0", VA = "0x10A8CCD0")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x600010C")]
			[Address(RVA = "0xA8CF40", Offset = "0xA8C340", VA = "0x10A8CF40")]
			set
			{
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00002868 File Offset: 0x00000A68
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003C")]
		public Vector3 extents
		{
			[Token(Token = "0x600010D")]
			[Address(RVA = "0x3B9460", Offset = "0x3B8860", VA = "0x103B9460")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x600010E")]
			[Address(RVA = "0xA8CF20", Offset = "0xA8C320", VA = "0x10A8CF20")]
			set
			{
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00002880 File Offset: 0x00000A80
		[Token(Token = "0x1700003D")]
		public Vector3 min
		{
			[Token(Token = "0x600010F")]
			[Address(RVA = "0xA8CC10", Offset = "0xA8C010", VA = "0x10A8CC10")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00002898 File Offset: 0x00000A98
		[Token(Token = "0x1700003E")]
		public Vector3 max
		{
			[Token(Token = "0x6000110")]
			[Address(RVA = "0xA8CB50", Offset = "0xA8BF50", VA = "0x10A8CB50")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000028B0 File Offset: 0x00000AB0
		[Token(Token = "0x6000111")]
		[Address(RVA = "0xA8CD80", Offset = "0xA8C180", VA = "0x10A8CD80")]
		public static bool operator ==(Bounds lhs, Bounds rhs)
		{
			return default(bool);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x000028C8 File Offset: 0x00000AC8
		[Token(Token = "0x6000112")]
		[Address(RVA = "0xA8CE50", Offset = "0xA8C250", VA = "0x10A8CE50")]
		public static bool operator !=(Bounds lhs, Bounds rhs)
		{
			return default(bool);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000113")]
		[Address(RVA = "0xA8C8B0", Offset = "0xA8BCB0", VA = "0x10A8C8B0")]
		public void SetMinMax(Vector3 min, Vector3 max)
		{
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000114")]
		[Address(RVA = "0xA8C640", Offset = "0xA8BA40", VA = "0x10A8C640")]
		public void Encapsulate(Vector3 point)
		{
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000115")]
		[Address(RVA = "0xA8C9A0", Offset = "0xA8BDA0", VA = "0x10A8C9A0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000081 RID: 129
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000081")]
		private Vector3 m_Center;

		// Token: 0x04000082 RID: 130
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000082")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x478B0", Offset = "0x46CB0")]
		private Vector3 m_Extents;
	}
}
