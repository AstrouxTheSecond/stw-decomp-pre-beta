using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200003F RID: 63
	[Token(Token = "0x200003F")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x47A20", Offset = "0x46E20")]
	public struct Rect : IEquatable<Rect>
	{
		// Token: 0x0600011F RID: 287 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011F")]
		[Address(RVA = "0x1A6360", Offset = "0x1A5760", VA = "0x101A6360")]
		public Rect(float x, float y, float width, float height)
		{
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000120")]
		[Address(RVA = "0x1A6360", Offset = "0x1A5760", VA = "0x101A6360")]
		public Rect(Vector2 position, Vector2 size)
		{
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000121")]
		[Address(RVA = "0x335630", Offset = "0x334A30", VA = "0x10335630")]
		public Rect(Rect source)
		{
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00002940 File Offset: 0x00000B40
		[Token(Token = "0x17000041")]
		public static Rect zero
		{
			[Token(Token = "0x6000122")]
			[Address(RVA = "0xA2DA90", Offset = "0xA2CE90", VA = "0x10A2DA90")]
			get
			{
				return default(Rect);
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00002958 File Offset: 0x00000B58
		[Token(Token = "0x6000123")]
		[Address(RVA = "0xA2D540", Offset = "0xA2C940", VA = "0x10A2D540")]
		public static Rect MinMaxRect(float xmin, float ymin, float xmax, float ymax)
		{
			return default(Rect);
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00002970 File Offset: 0x00000B70
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000042")]
		public float x
		{
			[Token(Token = "0x6000124")]
			[Address(RVA = "0x1A63D0", Offset = "0x1A57D0", VA = "0x101A63D0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000125")]
			[Address(RVA = "0x1A6600", Offset = "0x1A5A00", VA = "0x101A6600")]
			set
			{
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00002988 File Offset: 0x00000B88
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000043")]
		public float y
		{
			[Token(Token = "0x6000126")]
			[Address(RVA = "0x1A63E0", Offset = "0x1A57E0", VA = "0x101A63E0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000127")]
			[Address(RVA = "0x1A6620", Offset = "0x1A5A20", VA = "0x101A6620")]
			set
			{
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000128 RID: 296 RVA: 0x000029A0 File Offset: 0x00000BA0
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000044")]
		public Vector2 position
		{
			[Token(Token = "0x6000128")]
			[Address(RVA = "0xA2D9E0", Offset = "0xA2CDE0", VA = "0x10A2D9E0")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x6000129")]
			[Address(RVA = "0xA2DB50", Offset = "0xA2CF50", VA = "0x10A2DB50")]
			set
			{
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600012A RID: 298 RVA: 0x000029B8 File Offset: 0x00000BB8
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000045")]
		public Vector2 center
		{
			[Token(Token = "0x600012A")]
			[Address(RVA = "0xA2D930", Offset = "0xA2CD30", VA = "0x10A2D930")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x600012B")]
			[Address(RVA = "0xA2DB10", Offset = "0xA2CF10", VA = "0x10A2DB10")]
			set
			{
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600012C RID: 300 RVA: 0x000029D0 File Offset: 0x00000BD0
		[Token(Token = "0x17000046")]
		public Vector2 min
		{
			[Token(Token = "0x600012C")]
			[Address(RVA = "0xA2D9E0", Offset = "0xA2CDE0", VA = "0x10A2D9E0")]
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600012D RID: 301 RVA: 0x000029E8 File Offset: 0x00000BE8
		[Token(Token = "0x17000047")]
		public Vector2 max
		{
			[Token(Token = "0x600012D")]
			[Address(RVA = "0xA2D990", Offset = "0xA2CD90", VA = "0x10A2D990")]
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00002A00 File Offset: 0x00000C00
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000048")]
		public float width
		{
			[Token(Token = "0x600012E")]
			[Address(RVA = "0x1A63F0", Offset = "0x1A57F0", VA = "0x101A63F0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600012F")]
			[Address(RVA = "0x1A6640", Offset = "0x1A5A40", VA = "0x101A6640")]
			set
			{
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00002A18 File Offset: 0x00000C18
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000049")]
		public float height
		{
			[Token(Token = "0x6000130")]
			[Address(RVA = "0x1A63C0", Offset = "0x1A57C0", VA = "0x101A63C0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000131")]
			[Address(RVA = "0x1A65C0", Offset = "0x1A59C0", VA = "0x101A65C0")]
			set
			{
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00002A30 File Offset: 0x00000C30
		// (set) Token: 0x06000133 RID: 307 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004A")]
		public Vector2 size
		{
			[Token(Token = "0x6000132")]
			[Address(RVA = "0xA2DA20", Offset = "0xA2CE20", VA = "0x10A2DA20")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x6000133")]
			[Address(RVA = "0xA2DB70", Offset = "0xA2CF70", VA = "0x10A2DB70")]
			set
			{
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00002A48 File Offset: 0x00000C48
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004B")]
		public float xMin
		{
			[Token(Token = "0x6000134")]
			[Address(RVA = "0x1A63D0", Offset = "0x1A57D0", VA = "0x101A63D0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000135")]
			[Address(RVA = "0xA2DBB0", Offset = "0xA2CFB0", VA = "0x10A2DBB0")]
			set
			{
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00002A60 File Offset: 0x00000C60
		// (set) Token: 0x06000137 RID: 311 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004C")]
		public float yMin
		{
			[Token(Token = "0x6000136")]
			[Address(RVA = "0x1A63E0", Offset = "0x1A57E0", VA = "0x101A63E0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000137")]
			[Address(RVA = "0xA2DC00", Offset = "0xA2D000", VA = "0x10A2DC00")]
			set
			{
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00002A78 File Offset: 0x00000C78
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004D")]
		public float xMax
		{
			[Token(Token = "0x6000138")]
			[Address(RVA = "0xA2DA70", Offset = "0xA2CE70", VA = "0x10A2DA70")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000139")]
			[Address(RVA = "0xA2DB90", Offset = "0xA2CF90", VA = "0x10A2DB90")]
			set
			{
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00002A90 File Offset: 0x00000C90
		// (set) Token: 0x0600013B RID: 315 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004E")]
		public float yMax
		{
			[Token(Token = "0x600013A")]
			[Address(RVA = "0xA2DA80", Offset = "0xA2CE80", VA = "0x10A2DA80")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600013B")]
			[Address(RVA = "0xA2DBE0", Offset = "0xA2CFE0", VA = "0x10A2DBE0")]
			set
			{
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00002AA8 File Offset: 0x00000CA8
		[Token(Token = "0x600013C")]
		[Address(RVA = "0xA2D350", Offset = "0xA2C750", VA = "0x10A2D350")]
		public bool Contains(Vector2 point)
		{
			return default(bool);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00002AC0 File Offset: 0x00000CC0
		[Token(Token = "0x600013D")]
		[Address(RVA = "0xA2D350", Offset = "0xA2C750", VA = "0x10A2D350")]
		public bool Contains(Vector3 point)
		{
			return default(bool);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00002AD8 File Offset: 0x00000CD8
		[Token(Token = "0x600013E")]
		[Address(RVA = "0xA2D580", Offset = "0xA2C980", VA = "0x10A2D580")]
		private static Rect OrderMinMax(Rect rect)
		{
			return default(Rect);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00002AF0 File Offset: 0x00000CF0
		[Token(Token = "0x600013F")]
		[Address(RVA = "0xA2D5E0", Offset = "0xA2C9E0", VA = "0x10A2D5E0")]
		public bool Overlaps(Rect other)
		{
			return default(bool);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00002B08 File Offset: 0x00000D08
		[Token(Token = "0x6000140")]
		[Address(RVA = "0xA2D640", Offset = "0xA2CA40", VA = "0x10A2D640")]
		public bool Overlaps(Rect other, bool allowInverse)
		{
			return default(bool);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00002B20 File Offset: 0x00000D20
		[Token(Token = "0x6000141")]
		[Address(RVA = "0xA2DAC0", Offset = "0xA2CEC0", VA = "0x10A2DAC0")]
		public static bool operator !=(Rect lhs, Rect rhs)
		{
			return default(bool);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00002B38 File Offset: 0x00000D38
		[Token(Token = "0x6000142")]
		[Address(RVA = "0x1A64C0", Offset = "0x1A58C0", VA = "0x101A64C0")]
		public static bool operator ==(Rect lhs, Rect rhs)
		{
			return default(bool);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00002B50 File Offset: 0x00000D50
		[Token(Token = "0x6000143")]
		[Address(RVA = "0xA2D4C0", Offset = "0xA2C8C0", VA = "0x10A2D4C0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00002B68 File Offset: 0x00000D68
		[Token(Token = "0x6000144")]
		[Address(RVA = "0xA2D390", Offset = "0xA2C790", VA = "0x10A2D390", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00002B80 File Offset: 0x00000D80
		[Token(Token = "0x6000145")]
		[Address(RVA = "0xA2D410", Offset = "0xA2C810", VA = "0x10A2D410", Slot = "4")]
		public bool Equals(Rect other)
		{
			return default(bool);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000146")]
		[Address(RVA = "0xA2D760", Offset = "0xA2CB60", VA = "0x10A2D760", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000088 RID: 136
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000088")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x47BA0", Offset = "0x46FA0")]
		private float m_XMin;

		// Token: 0x04000089 RID: 137
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000089")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x47C00", Offset = "0x47000")]
		private float m_YMin;

		// Token: 0x0400008A RID: 138
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400008A")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x47CE0", Offset = "0x470E0")]
		private float m_Width;

		// Token: 0x0400008B RID: 139
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400008B")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x47D60", Offset = "0x47160")]
		private float m_Height;
	}
}
