using System;
using Cpp2IlInjected;
using UnityEngine.Events;

namespace UnityEngine.UI.CoroutineTween
{
	// Token: 0x0200008D RID: 141
	[Token(Token = "0x200004A")]
	internal struct FloatTween : ITweenValue
	{
		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x00004050 File Offset: 0x00002250
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700014E")]
		public float startValue
		{
			[Token(Token = "0x60004CB")]
			[Address(RVA = "0x1A63E0", Offset = "0x1A57E0", VA = "0x101A63E0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60004CC")]
			[Address(RVA = "0x1A6620", Offset = "0x1A5A20", VA = "0x101A6620")]
			set
			{
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x00004068 File Offset: 0x00002268
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700014F")]
		public float targetValue
		{
			[Token(Token = "0x60004CD")]
			[Address(RVA = "0x1A63F0", Offset = "0x1A57F0", VA = "0x101A63F0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60004CE")]
			[Address(RVA = "0x1A6640", Offset = "0x1A5A40", VA = "0x101A6640")]
			set
			{
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x00004080 File Offset: 0x00002280
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000150")]
		public float duration
		{
			[Token(Token = "0x60004CF")]
			[Address(RVA = "0x1A63C0", Offset = "0x1A57C0", VA = "0x101A63C0", Slot = "6")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60004D0")]
			[Address(RVA = "0x1A65C0", Offset = "0x1A59C0", VA = "0x101A65C0")]
			set
			{
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x00004098 File Offset: 0x00002298
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000151")]
		public bool ignoreTimeScale
		{
			[Token(Token = "0x60004D1")]
			[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0", Slot = "5")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60004D2")]
			[Address(RVA = "0x2B08A0", Offset = "0x2AFCA0", VA = "0x102B08A0")]
			set
			{
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004D3")]
		[Address(RVA = "0x49A360", Offset = "0x499760", VA = "0x1049A360", Slot = "4")]
		public void TweenValue(float floatPercentage)
		{
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004D4")]
		[Address(RVA = "0x49A2D0", Offset = "0x4996D0", VA = "0x1049A2D0")]
		public void AddOnChangedCallback(UnityAction<float> callback)
		{
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x000040B0 File Offset: 0x000022B0
		[Token(Token = "0x60004D5")]
		[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0")]
		public bool GetIgnoreTimescale()
		{
			return default(bool);
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x000040C8 File Offset: 0x000022C8
		[Token(Token = "0x60004D6")]
		[Address(RVA = "0x1A63C0", Offset = "0x1A57C0", VA = "0x101A63C0")]
		public float GetDuration()
		{
			return 0f;
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x000040E0 File Offset: 0x000022E0
		[Token(Token = "0x60004D7")]
		[Address(RVA = "0x2AFEA0", Offset = "0x2AF2A0", VA = "0x102AFEA0", Slot = "7")]
		public bool ValidTarget()
		{
			return default(bool);
		}

		// Token: 0x04000275 RID: 629
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000198")]
		private FloatTween.FloatTweenCallback m_Target;

		// Token: 0x04000276 RID: 630
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000199")]
		private float m_StartValue;

		// Token: 0x04000277 RID: 631
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400019A")]
		private float m_TargetValue;

		// Token: 0x04000278 RID: 632
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400019B")]
		private float m_Duration;

		// Token: 0x04000279 RID: 633
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400019C")]
		private bool m_IgnoreTimeScale;

		// Token: 0x0200008E RID: 142
		[Token(Token = "0x20000B7")]
		public class FloatTweenCallback : UnityEvent<float>
		{
			// Token: 0x06000558 RID: 1368 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006A2")]
			[Address(RVA = "0x49A290", Offset = "0x499690", VA = "0x1049A290")]
			public FloatTweenCallback()
			{
			}
		}
	}
}
