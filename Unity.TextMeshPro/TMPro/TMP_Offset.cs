using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x0200000D RID: 13
	[Token(Token = "0x200000D")]
	public struct TMP_Offset
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000021C0 File Offset: 0x000003C0
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000004")]
		public float left
		{
			[Token(Token = "0x6000034")]
			[Address(RVA = "0x1A63D0", Offset = "0x1A57D0", VA = "0x101A63D0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000035")]
			[Address(RVA = "0x1A6600", Offset = "0x1A5A00", VA = "0x101A6600")]
			set
			{
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000021D8 File Offset: 0x000003D8
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000005")]
		public float right
		{
			[Token(Token = "0x6000036")]
			[Address(RVA = "0x1A63E0", Offset = "0x1A57E0", VA = "0x101A63E0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000037")]
			[Address(RVA = "0x1A6620", Offset = "0x1A5A20", VA = "0x101A6620")]
			set
			{
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000021F0 File Offset: 0x000003F0
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000006")]
		public float top
		{
			[Token(Token = "0x6000038")]
			[Address(RVA = "0x1A63F0", Offset = "0x1A57F0", VA = "0x101A63F0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000039")]
			[Address(RVA = "0x1A6640", Offset = "0x1A5A40", VA = "0x101A6640")]
			set
			{
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002208 File Offset: 0x00000408
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000007")]
		public float bottom
		{
			[Token(Token = "0x600003A")]
			[Address(RVA = "0x1A63C0", Offset = "0x1A57C0", VA = "0x101A63C0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600003B")]
			[Address(RVA = "0x1A65C0", Offset = "0x1A59C0", VA = "0x101A65C0")]
			set
			{
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002220 File Offset: 0x00000420
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000008")]
		public float horizontal
		{
			[Token(Token = "0x600003C")]
			[Address(RVA = "0x1A63D0", Offset = "0x1A57D0", VA = "0x101A63D0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600003D")]
			[Address(RVA = "0x1A65E0", Offset = "0x1A59E0", VA = "0x101A65E0")]
			set
			{
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002238 File Offset: 0x00000438
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000009")]
		public float vertical
		{
			[Token(Token = "0x600003E")]
			[Address(RVA = "0x1A63F0", Offset = "0x1A57F0", VA = "0x101A63F0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600003F")]
			[Address(RVA = "0x1A6660", Offset = "0x1A5A60", VA = "0x101A6660")]
			set
			{
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002250 File Offset: 0x00000450
		[Token(Token = "0x1700000A")]
		public static TMP_Offset zero
		{
			[Token(Token = "0x6000040")]
			[Address(RVA = "0x1A6400", Offset = "0x1A5800", VA = "0x101A6400")]
			get
			{
				return default(TMP_Offset);
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000041")]
		[Address(RVA = "0x1A6360", Offset = "0x1A5760", VA = "0x101A6360")]
		public TMP_Offset(float left, float right, float top, float bottom)
		{
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000042")]
		[Address(RVA = "0x1A6390", Offset = "0x1A5790", VA = "0x101A6390")]
		public TMP_Offset(float horizontal, float vertical)
		{
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002268 File Offset: 0x00000468
		[Token(Token = "0x6000043")]
		[Address(RVA = "0x1A64C0", Offset = "0x1A58C0", VA = "0x101A64C0")]
		public static bool operator ==(TMP_Offset lhs, TMP_Offset rhs)
		{
			return default(bool);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002280 File Offset: 0x00000480
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x1A6510", Offset = "0x1A5910", VA = "0x101A6510")]
		public static bool operator !=(TMP_Offset lhs, TMP_Offset rhs)
		{
			return default(bool);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002298 File Offset: 0x00000498
		[Token(Token = "0x6000045")]
		[Address(RVA = "0x1A65A0", Offset = "0x1A59A0", VA = "0x101A65A0")]
		public static TMP_Offset operator *(TMP_Offset a, float b)
		{
			return default(TMP_Offset);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000022B0 File Offset: 0x000004B0
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x1A62B0", Offset = "0x1A56B0", VA = "0x101A62B0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000022C8 File Offset: 0x000004C8
		[Token(Token = "0x6000047")]
		[Address(RVA = "0x1A6250", Offset = "0x1A5650", VA = "0x101A6250", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000022E0 File Offset: 0x000004E0
		[Token(Token = "0x6000048")]
		[Address(RVA = "0x1A61D0", Offset = "0x1A55D0", VA = "0x101A61D0")]
		public bool Equals(TMP_Offset other)
		{
			return default(bool);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000049")]
		[Address(RVA = "0x1A6310", Offset = "0x1A5710", VA = "0x101A6310")]
		static TMP_Offset()
		{
		}

		// Token: 0x04000023 RID: 35
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000023")]
		private float m_Left;

		// Token: 0x04000024 RID: 36
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000024")]
		private float m_Right;

		// Token: 0x04000025 RID: 37
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000025")]
		private float m_Top;

		// Token: 0x04000026 RID: 38
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000026")]
		private float m_Bottom;

		// Token: 0x04000027 RID: 39
		[Token(Token = "0x4000027")]
		private static readonly TMP_Offset k_ZeroOffset;
	}
}
