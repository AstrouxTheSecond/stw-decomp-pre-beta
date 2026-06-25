using System;
using Cpp2IlInjected;
using UnityEngine.Events;

namespace TMPro
{
	// Token: 0x02000018 RID: 24
	[Token(Token = "0x2000015")]
	internal struct FloatTween : ITweenValue
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00002448 File Offset: 0x00000648
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000012")]
		public float startValue
		{
			[Token(Token = "0x6000068")]
			[Address(RVA = "0x1A63E0", Offset = "0x1A57E0", VA = "0x101A63E0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000069")]
			[Address(RVA = "0x1A6620", Offset = "0x1A5A20", VA = "0x101A6620")]
			set
			{
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002460 File Offset: 0x00000660
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000013")]
		public float targetValue
		{
			[Token(Token = "0x600006A")]
			[Address(RVA = "0x1A63F0", Offset = "0x1A57F0", VA = "0x101A63F0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600006B")]
			[Address(RVA = "0x1A6640", Offset = "0x1A5A40", VA = "0x101A6640")]
			set
			{
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00002478 File Offset: 0x00000678
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000014")]
		public float duration
		{
			[Token(Token = "0x600006C")]
			[Address(RVA = "0x1A63C0", Offset = "0x1A57C0", VA = "0x101A63C0", Slot = "6")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600006D")]
			[Address(RVA = "0x1A65C0", Offset = "0x1A59C0", VA = "0x101A65C0")]
			set
			{
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00002490 File Offset: 0x00000690
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000015")]
		public bool ignoreTimeScale
		{
			[Token(Token = "0x600006E")]
			[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0", Slot = "5")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600006F")]
			[Address(RVA = "0x2B08A0", Offset = "0x2AFCA0", VA = "0x102B08A0")]
			set
			{
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000070")]
		[Address(RVA = "0x2B07E0", Offset = "0x2AFBE0", VA = "0x102B07E0", Slot = "4")]
		public void TweenValue(float floatPercentage)
		{
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000071")]
		[Address(RVA = "0x2B0750", Offset = "0x2AFB50", VA = "0x102B0750")]
		public void AddOnChangedCallback(UnityAction<float> callback)
		{
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000024A8 File Offset: 0x000006A8
		[Token(Token = "0x6000072")]
		[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0")]
		public bool GetIgnoreTimescale()
		{
			return default(bool);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000024C0 File Offset: 0x000006C0
		[Token(Token = "0x6000073")]
		[Address(RVA = "0x1A63C0", Offset = "0x1A57C0", VA = "0x101A63C0")]
		public float GetDuration()
		{
			return 0f;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000024D8 File Offset: 0x000006D8
		[Token(Token = "0x6000074")]
		[Address(RVA = "0x2AFEA0", Offset = "0x2AF2A0", VA = "0x102AFEA0", Slot = "7")]
		public bool ValidTarget()
		{
			return default(bool);
		}

		// Token: 0x04000075 RID: 117
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000065")]
		private FloatTween.FloatTweenCallback m_Target;

		// Token: 0x04000076 RID: 118
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000066")]
		private float m_StartValue;

		// Token: 0x04000077 RID: 119
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000067")]
		private float m_TargetValue;

		// Token: 0x04000078 RID: 120
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000068")]
		private float m_Duration;

		// Token: 0x04000079 RID: 121
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000069")]
		private bool m_IgnoreTimeScale;

		// Token: 0x02000019 RID: 25
		[Token(Token = "0x2000079")]
		public class FloatTweenCallback : UnityEvent<float>
		{
			// Token: 0x06000076 RID: 118 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005D3")]
			[Address(RVA = "0x2B0710", Offset = "0x2AFB10", VA = "0x102B0710")]
			public FloatTweenCallback()
			{
			}
		}
	}
}
