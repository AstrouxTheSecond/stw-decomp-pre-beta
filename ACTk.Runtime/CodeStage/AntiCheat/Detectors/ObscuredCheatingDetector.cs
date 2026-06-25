using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.Detectors
{
	// Token: 0x02000037 RID: 55
	[Token(Token = "0x200002A")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4F670", Offset = "0x4EA70")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x4F670", Offset = "0x4EA70")]
	public class ObscuredCheatingDetector : ACTkDetectorBase<ObscuredCheatingDetector>
	{
		// Token: 0x06000399 RID: 921 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000376")]
		[Address(RVA = "0x9119C0", Offset = "0x910DC0", VA = "0x109119C0")]
		public static ObscuredCheatingDetector AddToSceneOrGetExisting()
		{
			return null;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000377")]
		[Address(RVA = "0x911C70", Offset = "0x911070", VA = "0x10911C70")]
		public static ObscuredCheatingDetector StartDetection()
		{
			return null;
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000378")]
		[Address(RVA = "0x911D80", Offset = "0x911180", VA = "0x10911D80")]
		public static ObscuredCheatingDetector StartDetection(Action callback)
		{
			return null;
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000379")]
		[Address(RVA = "0x911DD0", Offset = "0x9111D0", VA = "0x10911DD0")]
		public static void StopDetection()
		{
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600037A")]
		[Address(RVA = "0x9119F0", Offset = "0x910DF0", VA = "0x109119F0")]
		public static void Dispose()
		{
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600039E RID: 926 RVA: 0x0000512C File Offset: 0x0000332C
		[Token(Token = "0x1700002D")]
		internal static bool ExistsAndIsRunning
		{
			[Token(Token = "0x600037B")]
			[Address(RVA = "0x911F10", Offset = "0x911310", VA = "0x10911F10")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600037C")]
		[Address(RVA = "0x911EB0", Offset = "0x9112B0", VA = "0x10911EB0")]
		private ObscuredCheatingDetector()
		{
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600037D")]
		[Address(RVA = "0x911B20", Offset = "0x910F20", VA = "0x10911B20")]
		private ObscuredCheatingDetector StartDetectionInternal(Action callback)
		{
			return null;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600037E")]
		[Address(RVA = "0x911B00", Offset = "0x910F00", VA = "0x10911B00", Slot = "16")]
		protected override void StartDetectionAutomatically()
		{
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600037F")]
		[Address(RVA = "0x911AD0", Offset = "0x910ED0", VA = "0x10911AD0", Slot = "10")]
		protected override string GetComponentName()
		{
			return null;
		}

		// Token: 0x040000EC RID: 236
		[Token(Token = "0x40000BA")]
		public const string ComponentName = "Obscured Cheating Detector";

		// Token: 0x040000ED RID: 237
		[Token(Token = "0x40000BB")]
		internal const string FinalLogPrefix = "[ACTk] Obscured Cheating Detector: ";

		// Token: 0x040000EE RID: 238
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000BC")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4F810", Offset = "0x4EC10")]
		public double doubleEpsilon;

		// Token: 0x040000EF RID: 239
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000BD")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4F870", Offset = "0x4EC70")]
		public float floatEpsilon;

		// Token: 0x040000F0 RID: 240
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000BE")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4F990", Offset = "0x4ED90")]
		public float vector2Epsilon;

		// Token: 0x040000F1 RID: 241
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000BF")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4FA80", Offset = "0x4EE80")]
		public float vector3Epsilon;

		// Token: 0x040000F2 RID: 242
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000C0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4FBA0", Offset = "0x4EFA0")]
		public float quaternionEpsilon;
	}
}
