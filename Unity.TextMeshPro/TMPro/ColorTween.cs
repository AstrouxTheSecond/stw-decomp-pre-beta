using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Events;

namespace TMPro
{
	// Token: 0x02000015 RID: 21
	[Token(Token = "0x2000014")]
	internal struct ColorTween : ITweenValue
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00002388 File Offset: 0x00000588
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000D")]
		public Color startColor
		{
			[Token(Token = "0x6000059")]
			[Address(RVA = "0x2AFEB0", Offset = "0x2AF2B0", VA = "0x102AFEB0")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x600005A")]
			[Address(RVA = "0x2AFF00", Offset = "0x2AF300", VA = "0x102AFF00")]
			set
			{
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600005B RID: 91 RVA: 0x000023A0 File Offset: 0x000005A0
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000E")]
		public Color targetColor
		{
			[Token(Token = "0x600005B")]
			[Address(RVA = "0x2AFED0", Offset = "0x2AF2D0", VA = "0x102AFED0")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x600005C")]
			[Address(RVA = "0x2AFF10", Offset = "0x2AF310", VA = "0x102AFF10")]
			set
			{
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600005D RID: 93 RVA: 0x000023B8 File Offset: 0x000005B8
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000F")]
		public ColorTween.ColorTweenMode tweenMode
		{
			[Token(Token = "0x600005D")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return ColorTween.ColorTweenMode.All;
			}
			[Token(Token = "0x600005E")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600005F RID: 95 RVA: 0x000023D0 File Offset: 0x000005D0
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000010")]
		public float duration
		{
			[Token(Token = "0x600005F")]
			[Address(RVA = "0x19ACB0", Offset = "0x19A0B0", VA = "0x1019ACB0", Slot = "6")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000060")]
			[Address(RVA = "0x1AC4D0", Offset = "0x1AB8D0", VA = "0x101AC4D0")]
			set
			{
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000061 RID: 97 RVA: 0x000023E8 File Offset: 0x000005E8
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000011")]
		public bool ignoreTimeScale
		{
			[Token(Token = "0x6000061")]
			[Address(RVA = "0x2AFDC0", Offset = "0x2AF1C0", VA = "0x102AFDC0", Slot = "5")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000062")]
			[Address(RVA = "0x2AFEF0", Offset = "0x2AF2F0", VA = "0x102AFEF0")]
			set
			{
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000063")]
		[Address(RVA = "0x2AFDD0", Offset = "0x2AF1D0", VA = "0x102AFDD0", Slot = "4")]
		public void TweenValue(float floatPercentage)
		{
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000064")]
		[Address(RVA = "0x2AFD30", Offset = "0x2AF130", VA = "0x102AFD30")]
		public void AddOnChangedCallback(UnityAction<Color> callback)
		{
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002400 File Offset: 0x00000600
		[Token(Token = "0x6000065")]
		[Address(RVA = "0x2AFDC0", Offset = "0x2AF1C0", VA = "0x102AFDC0")]
		public bool GetIgnoreTimescale()
		{
			return default(bool);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002418 File Offset: 0x00000618
		[Token(Token = "0x6000066")]
		[Address(RVA = "0x19ACB0", Offset = "0x19A0B0", VA = "0x1019ACB0")]
		public float GetDuration()
		{
			return 0f;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002430 File Offset: 0x00000630
		[Token(Token = "0x6000067")]
		[Address(RVA = "0x2AFEA0", Offset = "0x2AF2A0", VA = "0x102AFEA0", Slot = "7")]
		public bool ValidTarget()
		{
			return default(bool);
		}

		// Token: 0x0400006B RID: 107
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005F")]
		private ColorTween.ColorTweenCallback m_Target;

		// Token: 0x0400006C RID: 108
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000060")]
		private Color m_StartColor;

		// Token: 0x0400006D RID: 109
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000061")]
		private Color m_TargetColor;

		// Token: 0x0400006E RID: 110
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000062")]
		private ColorTween.ColorTweenMode m_TweenMode;

		// Token: 0x0400006F RID: 111
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000063")]
		private float m_Duration;

		// Token: 0x04000070 RID: 112
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000064")]
		private bool m_IgnoreTimeScale;

		// Token: 0x02000016 RID: 22
		[Token(Token = "0x2000077")]
		public enum ColorTweenMode
		{
			// Token: 0x04000072 RID: 114
			[Token(Token = "0x400057C")]
			All,
			// Token: 0x04000073 RID: 115
			[Token(Token = "0x400057D")]
			RGB,
			// Token: 0x04000074 RID: 116
			[Token(Token = "0x400057E")]
			Alpha
		}

		// Token: 0x02000017 RID: 23
		[Token(Token = "0x2000078")]
		public class ColorTweenCallback : UnityEvent<Color>
		{
			// Token: 0x06000068 RID: 104 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005D2")]
			[Address(RVA = "0x2AFCF0", Offset = "0x2AF0F0", VA = "0x102AFCF0")]
			public ColorTweenCallback()
			{
			}
		}
	}
}
