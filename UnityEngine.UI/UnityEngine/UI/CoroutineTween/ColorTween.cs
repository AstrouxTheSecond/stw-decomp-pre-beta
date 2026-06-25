using System;
using Cpp2IlInjected;
using UnityEngine.Events;

namespace UnityEngine.UI.CoroutineTween
{
	// Token: 0x0200008A RID: 138
	[Token(Token = "0x2000049")]
	internal struct ColorTween : ITweenValue
	{
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x00003F90 File Offset: 0x00002190
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000149")]
		public Color startColor
		{
			[Token(Token = "0x60004BC")]
			[Address(RVA = "0x2AFEB0", Offset = "0x2AF2B0", VA = "0x102AFEB0")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x60004BD")]
			[Address(RVA = "0x2AFF00", Offset = "0x2AF300", VA = "0x102AFF00")]
			set
			{
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x00003FA8 File Offset: 0x000021A8
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700014A")]
		public Color targetColor
		{
			[Token(Token = "0x60004BE")]
			[Address(RVA = "0x2AFED0", Offset = "0x2AF2D0", VA = "0x102AFED0")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x60004BF")]
			[Address(RVA = "0x2AFF10", Offset = "0x2AF310", VA = "0x102AFF10")]
			set
			{
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x00003FC0 File Offset: 0x000021C0
		// (set) Token: 0x06000540 RID: 1344 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700014B")]
		public ColorTween.ColorTweenMode tweenMode
		{
			[Token(Token = "0x60004C0")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return ColorTween.ColorTweenMode.All;
			}
			[Token(Token = "0x60004C1")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x00003FD8 File Offset: 0x000021D8
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700014C")]
		public float duration
		{
			[Token(Token = "0x60004C2")]
			[Address(RVA = "0x19ACB0", Offset = "0x19A0B0", VA = "0x1019ACB0", Slot = "6")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60004C3")]
			[Address(RVA = "0x1AC4D0", Offset = "0x1AB8D0", VA = "0x101AC4D0")]
			set
			{
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x00003FF0 File Offset: 0x000021F0
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700014D")]
		public bool ignoreTimeScale
		{
			[Token(Token = "0x60004C4")]
			[Address(RVA = "0x2AFDC0", Offset = "0x2AF1C0", VA = "0x102AFDC0", Slot = "5")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60004C5")]
			[Address(RVA = "0x2AFEF0", Offset = "0x2AF2F0", VA = "0x102AFEF0")]
			set
			{
			}
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004C6")]
		[Address(RVA = "0x48FD30", Offset = "0x48F130", VA = "0x1048FD30", Slot = "4")]
		public void TweenValue(float floatPercentage)
		{
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004C7")]
		[Address(RVA = "0x48FCA0", Offset = "0x48F0A0", VA = "0x1048FCA0")]
		public void AddOnChangedCallback(UnityAction<Color> callback)
		{
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00004008 File Offset: 0x00002208
		[Token(Token = "0x60004C8")]
		[Address(RVA = "0x2AFDC0", Offset = "0x2AF1C0", VA = "0x102AFDC0")]
		public bool GetIgnoreTimescale()
		{
			return default(bool);
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00004020 File Offset: 0x00002220
		[Token(Token = "0x60004C9")]
		[Address(RVA = "0x19ACB0", Offset = "0x19A0B0", VA = "0x1019ACB0")]
		public float GetDuration()
		{
			return 0f;
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00004038 File Offset: 0x00002238
		[Token(Token = "0x60004CA")]
		[Address(RVA = "0x2AFEA0", Offset = "0x2AF2A0", VA = "0x102AFEA0", Slot = "7")]
		public bool ValidTarget()
		{
			return default(bool);
		}

		// Token: 0x0400026B RID: 619
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000192")]
		private ColorTween.ColorTweenCallback m_Target;

		// Token: 0x0400026C RID: 620
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000193")]
		private Color m_StartColor;

		// Token: 0x0400026D RID: 621
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000194")]
		private Color m_TargetColor;

		// Token: 0x0400026E RID: 622
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000195")]
		private ColorTween.ColorTweenMode m_TweenMode;

		// Token: 0x0400026F RID: 623
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000196")]
		private float m_Duration;

		// Token: 0x04000270 RID: 624
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000197")]
		private bool m_IgnoreTimeScale;

		// Token: 0x0200008B RID: 139
		[Token(Token = "0x20000B5")]
		public enum ColorTweenMode
		{
			// Token: 0x04000272 RID: 626
			[Token(Token = "0x40002FF")]
			All,
			// Token: 0x04000273 RID: 627
			[Token(Token = "0x4000300")]
			RGB,
			// Token: 0x04000274 RID: 628
			[Token(Token = "0x4000301")]
			Alpha
		}

		// Token: 0x0200008C RID: 140
		[Token(Token = "0x20000B6")]
		public class ColorTweenCallback : UnityEvent<Color>
		{
			// Token: 0x0600054A RID: 1354 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006A1")]
			[Address(RVA = "0x48FC60", Offset = "0x48F060", VA = "0x1048FC60")]
			public ColorTweenCallback()
			{
			}
		}
	}
}
