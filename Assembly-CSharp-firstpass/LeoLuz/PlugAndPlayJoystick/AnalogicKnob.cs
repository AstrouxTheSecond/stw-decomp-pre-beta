using System;
using Cpp2IlInjected;
using LeoLuz.PropertyAttributes;
using UnityEngine;
using UnityEngine.UI;

namespace LeoLuz.PlugAndPlayJoystick
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	public class AnalogicKnob : ButtonBase
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600003E")]
		[Address(RVA = "0x103D670", Offset = "0x103CA70", VA = "0x1103D670", Slot = "4")]
		public override void Start()
		{
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600003F")]
		[Address(RVA = "0x103D600", Offset = "0x103CA00", VA = "0x1103D600")]
		private void RecalculateLayout()
		{
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000040")]
		[Address(RVA = "0x103E810", Offset = "0x103DC10", VA = "0x1103E810")]
		private void Update()
		{
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000242C File Offset: 0x0000062C
		[Token(Token = "0x6000041")]
		[Address(RVA = "0x103D450", Offset = "0x103C850", VA = "0x1103D450")]
		private bool CheckBoxArea(Vector2 pos)
		{
			return default(bool);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002444 File Offset: 0x00000644
		[Token(Token = "0x6000042")]
		[Address(RVA = "0x103D490", Offset = "0x103C890", VA = "0x1103D490")]
		private bool CheckCircleArea(Vector2 pos)
		{
			return default(bool);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000043")]
		[Address(RVA = "0x103E130", Offset = "0x103D530", VA = "0x1103E130")]
		private void TouchBegan(Vector2 TouchPosition)
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x103E560", Offset = "0x103D960", VA = "0x1103E560")]
		private void TouchMove(Vector3 position)
		{
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000045")]
		[Address(RVA = "0x103E430", Offset = "0x103D830", VA = "0x1103E430")]
		private void TouchEnd()
		{
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0000245C File Offset: 0x0000065C
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x103D520", Offset = "0x103C920", VA = "0x1103D520")]
		private int GetAnalogFingerIDInsideArea()
		{
			return 0;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002474 File Offset: 0x00000674
		[Token(Token = "0x6000047")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0")]
		private int GetAnalogTouchFingerIDInsideArea(int id)
		{
			return 0;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000048")]
		[Address(RVA = "0x103EF20", Offset = "0x103E320", VA = "0x1103EF20")]
		public AnalogicKnob()
		{
		}

		// Token: 0x04000006 RID: 6
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000006")]
		[Attribute(Name = "InputAxesListDropdownAttribute", RVA = "0x1B5C0", Offset = "0x1A9C0")]
		public string HorizontalAxis;

		// Token: 0x04000007 RID: 7
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000007")]
		[Attribute(Name = "InputAxesListDropdownAttribute", RVA = "0x1B5C0", Offset = "0x1A9C0")]
		public string VerticalAxis;

		// Token: 0x04000008 RID: 8
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000008")]
		public AnalogicKnob.ClampMode clampMode;

		// Token: 0x04000009 RID: 9
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000009")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x1B6E0", Offset = "0x1AAE0")]
		public float TurnLimit;

		// Token: 0x0400000A RID: 10
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400000A")]
		private float _MaxDistance;

		// Token: 0x0400000B RID: 11
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400000B")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x1B710", Offset = "0x1AB10")]
		public float ReturnSpeed;

		// Token: 0x0400000C RID: 12
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400000C")]
		public bool autoHide;

		// Token: 0x0400000D RID: 13
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400000D")]
		public float fadeInDuration;

		// Token: 0x0400000E RID: 14
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400000E")]
		public float fadeOutDuration;

		// Token: 0x0400000F RID: 15
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400000F")]
		public float StartFadeOutDuration;

		// Token: 0x04000010 RID: 16
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000010")]
		public Image KnobBackground;

		// Token: 0x04000011 RID: 17
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000011")]
		public bool knobBackgroundFollowKnob;

		// Token: 0x04000012 RID: 18
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000012")]
		[HideInInspector]
		public Bounds AnchoredAreaBounds;

		// Token: 0x04000013 RID: 19
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000013")]
		[HideInInspector]
		public Bounds NormalizedAnchoredAreaBounds;

		// Token: 0x04000014 RID: 20
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000014")]
		[HideInInspector]
		public Vector2 MinScreenAreaBounds;

		// Token: 0x04000015 RID: 21
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000015")]
		[HideInInspector]
		public Vector2 MaxScreenAreaBounds;

		// Token: 0x04000016 RID: 22
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000016")]
		[HideInInspector]
		public Vector2 ScreenCenterAreaBounds;

		// Token: 0x04000017 RID: 23
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000017")]
		[HideInInspector]
		public float ScreenRadiusAreaBounds;

		// Token: 0x04000018 RID: 24
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000018")]
		private RectTransform rectTransform;

		// Token: 0x04000019 RID: 25
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000019")]
		private Image imageUI;

		// Token: 0x0400001A RID: 26
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x400001A")]
		private Vector2 StartPosition;

		// Token: 0x0400001B RID: 27
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x400001B")]
		private Vector2 CurrentKnobPosition;

		// Token: 0x0400001C RID: 28
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x400001C")]
		private Vector2 RawAxis;

		// Token: 0x0400001D RID: 29
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x400001D")]
		[ReadOnlyInPlayMode]
		public Vector2 NormalizedAxis;

		// Token: 0x0400001E RID: 30
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x400001E")]
		private Vector2 ScreenPixels;

		// Token: 0x0400001F RID: 31
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x400001F")]
		private Vector2 CanvasSize;

		// Token: 0x04000020 RID: 32
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000020")]
		private Vector3 canvasInitialPoint;

		// Token: 0x04000021 RID: 33
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x4000021")]
		private float CanvasScale;

		// Token: 0x04000022 RID: 34
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x4000022")]
		private Vector2 ScreenToAnchorPositionConversionConstant;

		// Token: 0x04000023 RID: 35
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x4000023")]
		private float ScreenUnitsToWorldUnitsConversionConstant;

		// Token: 0x04000024 RID: 36
		[FieldOffset(Offset = "0xDC")]
		[Token(Token = "0x4000024")]
		private Vector2 AnalogicStartPosition;

		// Token: 0x04000025 RID: 37
		[FieldOffset(Offset = "0xE4")]
		[Token(Token = "0x4000025")]
		private Vector2 AnalogicStartAnchoredPosition;

		// Token: 0x04000026 RID: 38
		[FieldOffset(Offset = "0xEC")]
		[Token(Token = "0x4000026")]
		private Touch AnalogTouch;

		// Token: 0x04000027 RID: 39
		[FieldOffset(Offset = "0x130")]
		[Token(Token = "0x4000027")]
		private int InsideAreaFingerId;

		// Token: 0x04000028 RID: 40
		[FieldOffset(Offset = "0x134")]
		[Token(Token = "0x4000028")]
		private bool Released;

		// Token: 0x04000029 RID: 41
		[FieldOffset(Offset = "0x138")]
		[Token(Token = "0x4000029")]
		private Vector2 lastFrameNormalizedAxis;

		// Token: 0x0400002A RID: 42
		[FieldOffset(Offset = "0x140")]
		[Token(Token = "0x400002A")]
		private AnalogicKnob.method IsInsideArea;

		// Token: 0x0400002B RID: 43
		[FieldOffset(Offset = "0x144")]
		[Token(Token = "0x400002B")]
		private DeviceOrientation _devOrientation;

		// Token: 0x02000004 RID: 4
		[Token(Token = "0x2000019")]
		public enum ClampMode
		{
			// Token: 0x0400002D RID: 45
			[Token(Token = "0x400004B")]
			Box,
			// Token: 0x0400002E RID: 46
			[Token(Token = "0x400004C")]
			Circle
		}

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x0600004A RID: 74
		[Token(Token = "0x200001A")]
		private delegate bool method(Vector2 position);
	}
}
