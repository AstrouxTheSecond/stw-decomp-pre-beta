using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.Detectors
{
	// Token: 0x02000035 RID: 53
	[Token(Token = "0x2000029")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4F570", Offset = "0x4E970")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x4F570", Offset = "0x4E970")]
	public class InjectionDetector : ACTkDetectorBase<InjectionDetector>
	{
		// Token: 0x0600038D RID: 909 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600036E")]
		[Address(RVA = "0x910250", Offset = "0x90F650", VA = "0x10910250")]
		public static InjectionDetector AddToSceneOrGetExisting()
		{
			return null;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600036F")]
		[Address(RVA = "0x910370", Offset = "0x90F770", VA = "0x10910370")]
		public static void StartDetection()
		{
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000370")]
		[Address(RVA = "0x9103C0", Offset = "0x90F7C0", VA = "0x109103C0")]
		public static void StartDetection(Action<string> callback)
		{
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000371")]
		[Address(RVA = "0x910410", Offset = "0x90F810", VA = "0x10910410")]
		public static void StopDetection()
		{
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000372")]
		[Address(RVA = "0x9102A0", Offset = "0x90F6A0", VA = "0x109102A0")]
		public static void Dispose()
		{
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000373")]
		[Address(RVA = "0x910320", Offset = "0x90F720", VA = "0x10910320", Slot = "16")]
		protected override void StartDetectionAutomatically()
		{
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000374")]
		[Address(RVA = "0x9102F0", Offset = "0x90F6F0", VA = "0x109102F0", Slot = "10")]
		protected override string GetComponentName()
		{
			return null;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000375")]
		[Address(RVA = "0x910460", Offset = "0x90F860", VA = "0x10910460")]
		public InjectionDetector()
		{
		}

		// Token: 0x040000EA RID: 234
		[Token(Token = "0x40000B8")]
		public const string ComponentName = "Injection Detector";

		// Token: 0x040000EB RID: 235
		[Token(Token = "0x40000B9")]
		internal const string FinalLogPrefix = "[ACTk] Injection Detector: ";

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x06000396 RID: 918
		[Token(Token = "0x2000041")]
		public delegate void InjectionDetectedEventHandler(string reason);
	}
}
