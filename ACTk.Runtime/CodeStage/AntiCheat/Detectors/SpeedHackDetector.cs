using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.Detectors
{
	// Token: 0x02000038 RID: 56
	[Token(Token = "0x200002B")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4FCD0", Offset = "0x4F0D0")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x4FCD0", Offset = "0x4F0D0")]
	public class SpeedHackDetector : ACTkDetectorBase<SpeedHackDetector>
	{
		// Token: 0x060003A3 RID: 931 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000380")]
		[Address(RVA = "0x917030", Offset = "0x916430", VA = "0x10917030")]
		public static SpeedHackDetector AddToSceneOrGetExisting()
		{
			return null;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000381")]
		[Address(RVA = "0x917620", Offset = "0x916A20", VA = "0x10917620")]
		public static SpeedHackDetector StartDetection()
		{
			return null;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000382")]
		[Address(RVA = "0x917510", Offset = "0x916910", VA = "0x10917510")]
		public static SpeedHackDetector StartDetection(Action callback)
		{
			return null;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000383")]
		[Address(RVA = "0x9173B0", Offset = "0x9167B0", VA = "0x109173B0")]
		public static SpeedHackDetector StartDetection(Action callback, float interval)
		{
			return null;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000384")]
		[Address(RVA = "0x917480", Offset = "0x916880", VA = "0x10917480")]
		public static SpeedHackDetector StartDetection(Action callback, float interval, byte maxFalsePositives)
		{
			return null;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000385")]
		[Address(RVA = "0x917810", Offset = "0x916C10", VA = "0x10917810")]
		public static SpeedHackDetector StartDetection(Action callback, float interval, byte maxFalsePositives, int coolDown)
		{
			return null;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000386")]
		[Address(RVA = "0x917870", Offset = "0x916C70", VA = "0x10917870")]
		public static void StopDetection()
		{
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000387")]
		[Address(RVA = "0x917060", Offset = "0x916460", VA = "0x10917060")]
		public static void Dispose()
		{
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000388")]
		[Address(RVA = "0x917B30", Offset = "0x916F30", VA = "0x10917B30")]
		private SpeedHackDetector()
		{
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000389")]
		[Address(RVA = "0x917170", Offset = "0x916570", VA = "0x10917170")]
		private void OnApplicationPause(bool pause)
		{
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600038A")]
		[Address(RVA = "0x917950", Offset = "0x916D50", VA = "0x10917950")]
		private void Update()
		{
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600038B")]
		[Address(RVA = "0x917220", Offset = "0x916620", VA = "0x10917220")]
		private SpeedHackDetector StartDetectionInternal(Action callback, float checkInterval, byte falsePositives, int shotsTillCooldown)
		{
			return null;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600038C")]
		[Address(RVA = "0x9171F0", Offset = "0x9165F0", VA = "0x109171F0", Slot = "16")]
		protected override void StartDetectionAutomatically()
		{
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600038D")]
		[Address(RVA = "0x917140", Offset = "0x916540", VA = "0x10917140", Slot = "10")]
		protected override string GetComponentName()
		{
			return null;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600038E")]
		[Address(RVA = "0x9171B0", Offset = "0x9165B0", VA = "0x109171B0")]
		private void ResetLastTicks()
		{
		}

		// Token: 0x040000F3 RID: 243
		[Token(Token = "0x40000C1")]
		public const string ComponentName = "Speed Hack Detector";

		// Token: 0x040000F4 RID: 244
		[Token(Token = "0x40000C2")]
		internal const string FinalLogPrefix = "[ACTk] Speed Hack Detector: ";

		// Token: 0x040000F5 RID: 245
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000C3")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4FEE0", Offset = "0x4F2E0")]
		public float interval;

		// Token: 0x040000F6 RID: 246
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000C4")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4FFB0", Offset = "0x4F3B0")]
		[Attribute(Name = "RangeAttribute", RVA = "0x4FFB0", Offset = "0x4F3B0")]
		public float threshold;

		// Token: 0x040000F7 RID: 247
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000C5")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x50160", Offset = "0x4F560")]
		public byte maxFalsePositives;

		// Token: 0x040000F8 RID: 248
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000C6")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x50210", Offset = "0x4F610")]
		public int coolDown;

		// Token: 0x040000F9 RID: 249
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000C7")]
		private byte currentFalsePositives;

		// Token: 0x040000FA RID: 250
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000C8")]
		private int currentCooldownShots;

		// Token: 0x040000FB RID: 251
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000C9")]
		private long previousReliableTicks;

		// Token: 0x040000FC RID: 252
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40000CA")]
		private long previousVulnerableEnvironmentTicks;

		// Token: 0x040000FD RID: 253
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40000CB")]
		private long previousVulnerableRealtimeTicks;
	}
}
