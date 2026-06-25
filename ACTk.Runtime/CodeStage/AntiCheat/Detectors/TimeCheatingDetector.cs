using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Networking;

namespace CodeStage.AntiCheat.Detectors
{
	// Token: 0x02000039 RID: 57
	[Token(Token = "0x200002C")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x502F0", Offset = "0x4F6F0")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x502F0", Offset = "0x4F6F0")]
	public class TimeCheatingDetector : ACTkDetectorBase<TimeCheatingDetector>
	{
		// Token: 0x060003B2 RID: 946 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600038F")]
		[Address(RVA = "0x918CF0", Offset = "0x9180F0", VA = "0x10918CF0", Slot = "10")]
		protected override string GetComponentName()
		{
			return null;
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060003B3 RID: 947 RVA: 0x0000212A File Offset: 0x0000032A
		// (remove) Token: 0x060003B4 RID: 948 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x14000005")]
		public event TimeCheatingDetector.TimeCheatingDetectorEventHandler CheatChecked
		{
			[Token(Token = "0x6000390")]
			[Address(RVA = "0x919E30", Offset = "0x919230", VA = "0x10919E30")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000391")]
			[Address(RVA = "0x919FB0", Offset = "0x9193B0", VA = "0x10919FB0")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x1700002E")]
		public string RequestUrl
		{
			[Token(Token = "0x6000392")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000393")]
			[Address(RVA = "0x91A130", Offset = "0x919530", VA = "0x1091A130")]
			set
			{
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x00005144 File Offset: 0x00003344
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x1700002F")]
		public TimeCheatingDetector.ErrorKind LastError
		{
			[Token(Token = "0x6000394")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0")]
			[CompilerGenerated]
			get
			{
				return TimeCheatingDetector.ErrorKind.NoError;
			}
			[Token(Token = "0x6000395")]
			[Address(RVA = "0x1DBE50", Offset = "0x1DB250", VA = "0x101DBE50")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x0000515C File Offset: 0x0000335C
		// (set) Token: 0x060003BA RID: 954 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000030")]
		public TimeCheatingDetector.CheckResult LastResult
		{
			[Token(Token = "0x6000396")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
			[CompilerGenerated]
			get
			{
				return TimeCheatingDetector.CheckResult.Unknown;
			}
			[Token(Token = "0x6000397")]
			[Address(RVA = "0x1DD4C0", Offset = "0x1DC8C0", VA = "0x101DD4C0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060003BB RID: 955 RVA: 0x00005174 File Offset: 0x00003374
		// (set) Token: 0x060003BC RID: 956 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000031")]
		public bool IsCheckingForCheat
		{
			[Token(Token = "0x6000398")]
			[Address(RVA = "0x1F1EF0", Offset = "0x1F12F0", VA = "0x101F1EF0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000399")]
			[Address(RVA = "0x267AD0", Offset = "0x266ED0", VA = "0x10267AD0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600039A")]
		[Address(RVA = "0x9191D0", Offset = "0x9185D0", VA = "0x109191D0")]
		private void OnApplicationPause(bool pauseStatus)
		{
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600039B")]
		[Address(RVA = "0x919C00", Offset = "0x919000", VA = "0x10919C00")]
		private void Update()
		{
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600039C")]
		[Address(RVA = "0x918780", Offset = "0x917B80", VA = "0x10918780")]
		public static TimeCheatingDetector AddToSceneOrGetExisting()
		{
			return null;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600039D")]
		[Address(RVA = "0x919460", Offset = "0x918860", VA = "0x10919460")]
		public static TimeCheatingDetector StartDetection([Optional] TimeCheatingDetector.TimeCheatingDetectorEventHandler cheatCheckedEventHandler)
		{
			return null;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600039E")]
		[Address(RVA = "0x919670", Offset = "0x918A70", VA = "0x10919670")]
		public static TimeCheatingDetector StartDetection(float intervalMinutes, [Optional] TimeCheatingDetector.TimeCheatingDetectorEventHandler cheatCheckedEventHandler)
		{
			return null;
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600039F")]
		[Address(RVA = "0x919720", Offset = "0x918B20", VA = "0x10919720")]
		public static void StopDetection()
		{
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003A0")]
		[Address(RVA = "0x918850", Offset = "0x917C50", VA = "0x10918850")]
		public static void Dispose()
		{
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A1")]
		[Address(RVA = "0x918DA0", Offset = "0x9181A0", VA = "0x10918DA0")]
		public static IEnumerator GetOnlineTimeCoroutine(string url, TimeCheatingDetector.OnlineTimeCallback callback, TimeCheatingDetector.RequestMethod method = TimeCheatingDetector.RequestMethod.Head)
		{
			return null;
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A2")]
		[Address(RVA = "0x918E00", Offset = "0x918200", VA = "0x10918E00")]
		public static IEnumerator GetOnlineTimeCoroutine(Uri uri, TimeCheatingDetector.OnlineTimeCallback callback, TimeCheatingDetector.RequestMethod method = TimeCheatingDetector.RequestMethod.Head)
		{
			return null;
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A3")]
		[Address(RVA = "0x918F30", Offset = "0x918330", VA = "0x10918F30")]
		public static Task<TimeCheatingDetector.OnlineTimeResult> GetOnlineTimeTask(string url, TimeCheatingDetector.RequestMethod method = TimeCheatingDetector.RequestMethod.Head)
		{
			return null;
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A4")]
		[Address(RVA = "0x918E60", Offset = "0x918260", VA = "0x10918E60")]
		public static Task<TimeCheatingDetector.OnlineTimeResult> GetOnlineTimeTask(Uri uri, TimeCheatingDetector.RequestMethod method = TimeCheatingDetector.RequestMethod.Head)
		{
			return null;
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A5")]
		[Address(RVA = "0x919000", Offset = "0x918400", VA = "0x10919000")]
		private static UnityWebRequest GetWebRequest(Uri uri, TimeCheatingDetector.RequestMethod method)
		{
			return null;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003A6")]
		[Address(RVA = "0x918930", Offset = "0x917D30", VA = "0x10918930")]
		private static void FillRequestResult(UnityWebRequest request, ref TimeCheatingDetector.OnlineTimeResult result)
		{
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A7")]
		[Address(RVA = "0x919C90", Offset = "0x919090", VA = "0x10919C90")]
		private static Uri UrlToUri(string url)
		{
			return null;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0000518C File Offset: 0x0000338C
		[Token(Token = "0x60003A8")]
		[Address(RVA = "0x919800", Offset = "0x918C00", VA = "0x10919800")]
		private static bool TryGetDate(string source, out DateTime date)
		{
			return default(bool);
		}

		// Token: 0x060003CC RID: 972 RVA: 0x000051A4 File Offset: 0x000033A4
		[Token(Token = "0x60003A9")]
		[Address(RVA = "0x918C10", Offset = "0x918010", VA = "0x10918C10")]
		public bool ForceCheck()
		{
			return default(bool);
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003AA")]
		[Address(RVA = "0x918B10", Offset = "0x917F10", VA = "0x10918B10")]
		public IEnumerator ForceCheckEnumerator()
		{
			return null;
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003AB")]
		[Address(RVA = "0x918B60", Offset = "0x917F60", VA = "0x10918B60")]
		public Task<TimeCheatingDetector.CheckResult> ForceCheckTask()
		{
			return null;
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003AC")]
		[Address(RVA = "0x919360", Offset = "0x918760", VA = "0x10919360")]
		private TimeCheatingDetector StartDetectionInternal(float checkInterval, [Optional] TimeCheatingDetector.TimeCheatingDetectorEventHandler cheatCheckedEventHandler)
		{
			return null;
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x000051BC File Offset: 0x000033BC
		[Token(Token = "0x60003AD")]
		[Address(RVA = "0x919130", Offset = "0x918530", VA = "0x10919130", Slot = "8")]
		protected override bool Init(TimeCheatingDetector instance, string detectorName)
		{
			return default(bool);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003AE")]
		[Address(RVA = "0x919340", Offset = "0x918740", VA = "0x10919340", Slot = "16")]
		protected override void StartDetectionAutomatically()
		{
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x000051D4 File Offset: 0x000033D4
		[Token(Token = "0x60003AF")]
		[Address(RVA = "0x918800", Offset = "0x917C00", VA = "0x10918800", Slot = "12")]
		protected override bool DetectorHasCallbacks()
		{
			return default(bool);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003B0")]
		[Address(RVA = "0x919240", Offset = "0x918640", VA = "0x10919240", Slot = "14")]
		protected override void PauseDetector()
		{
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003B1")]
		[Address(RVA = "0x9196D0", Offset = "0x918AD0", VA = "0x109196D0", Slot = "13")]
		protected override void StopDetectionInternal()
		{
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B2")]
		[Address(RVA = "0x9187B0", Offset = "0x917BB0", VA = "0x109187B0")]
		private IEnumerator CheckForCheat()
		{
			return null;
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003B3")]
		[Address(RVA = "0x919280", Offset = "0x918680", VA = "0x10919280")]
		private void ReportCheckResult()
		{
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003B4")]
		[Address(RVA = "0x919210", Offset = "0x918610", VA = "0x10919210")]
		private void OnOnlineTimeReceived(TimeCheatingDetector.OnlineTimeResult result)
		{
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x000051EC File Offset: 0x000033EC
		[Token(Token = "0x60003B5")]
		[Address(RVA = "0x918D20", Offset = "0x918120", VA = "0x10918D20")]
		private double GetLocalSecondsUtc()
		{
			return 0.0;
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060003D9 RID: 985 RVA: 0x0000212A File Offset: 0x0000032A
		// (remove) Token: 0x060003DA RID: 986 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x14000006")]
		public event Action<TimeCheatingDetector.ErrorKind> Error
		{
			[Token(Token = "0x60003B6")]
			[Address(RVA = "0x919F30", Offset = "0x919330", VA = "0x10919F30")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x60003B7")]
			[Address(RVA = "0x91A0B0", Offset = "0x9194B0", VA = "0x1091A0B0")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060003DB RID: 987 RVA: 0x0000212A File Offset: 0x0000032A
		// (remove) Token: 0x060003DC RID: 988 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x14000007")]
		public event Action CheckPassed
		{
			[Token(Token = "0x60003B8")]
			[Address(RVA = "0x919EB0", Offset = "0x9192B0", VA = "0x10919EB0")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x60003B9")]
			[Address(RVA = "0x91A030", Offset = "0x919430", VA = "0x1091A030")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00005204 File Offset: 0x00003404
		[Token(Token = "0x60003BA")]
		[Address(RVA = "0x918FF0", Offset = "0x9183F0", VA = "0x10918FF0")]
		[Obsolete]
		public static double GetOnlineTime(string server)
		{
			return 0.0;
		}

		// Token: 0x060003DE RID: 990 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003BB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetErrorCallback(Action<TimeCheatingDetector.ErrorKind> errorCallback)
		{
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003BC")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void StartDetection(Action detectionCallback, int interval)
		{
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003BD")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void StartDetection(Action detectionCallback, Action<TimeCheatingDetector.ErrorKind> errorCallback, int interval)
		{
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003BE")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void StartDetection(float interval, Action detectionCallback, Action<TimeCheatingDetector.ErrorKind> errorCallback, Action checkPassedCallback)
		{
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60003BF")]
		[Address(RVA = "0x919D90", Offset = "0x919190", VA = "0x10919D90")]
		public TimeCheatingDetector()
		{
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0000212A File Offset: 0x0000032A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60003C0")]
		[Address(RVA = "0x919D40", Offset = "0x919140", VA = "0x10919D40")]
		static TimeCheatingDetector()
		{
		}

		// Token: 0x040000FE RID: 254
		[Token(Token = "0x40000CC")]
		public const string ComponentName = "Time Cheating Detector";

		// Token: 0x040000FF RID: 255
		[Token(Token = "0x40000CD")]
		private const string FinalLogPrefix = "[ACTk] Time Cheating Detector: ";

		// Token: 0x04000100 RID: 256
		[Token(Token = "0x40000CE")]
		private const int DefaultTimeoutSeconds = 10;

		// Token: 0x04000101 RID: 257
		[Token(Token = "0x40000CF")]
		private static readonly WaitForEndOfFrame CachedEndOfFrame;

		// Token: 0x04000102 RID: 258
		[Token(Token = "0x40000D0")]
		private static bool gettingOnlineTime;

		// Token: 0x04000103 RID: 259
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000D1")]
		[CompilerGenerated]
		private TimeCheatingDetector.TimeCheatingDetectorEventHandler CheatChecked;

		// Token: 0x04000104 RID: 260
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000D2")]
		[SerializeField]
		[Attribute(Name = "HeaderAttribute", RVA = "0x504A0", Offset = "0x4F8A0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x504A0", Offset = "0x4F8A0")]
		private string requestUrl;

		// Token: 0x04000105 RID: 261
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000D3")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x50610", Offset = "0x4FA10")]
		public TimeCheatingDetector.RequestMethod requestMethod;

		// Token: 0x04000106 RID: 262
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000D4")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x50750", Offset = "0x4FB50")]
		public int timeoutSeconds;

		// Token: 0x04000107 RID: 263
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000D5")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x507B0", Offset = "0x4FBB0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x507B0", Offset = "0x4FBB0")]
		[Attribute(Name = "RangeAttribute", RVA = "0x507B0", Offset = "0x4FBB0")]
		public float interval;

		// Token: 0x04000108 RID: 264
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000D6")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x50A80", Offset = "0x4FE80")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x50A80", Offset = "0x4FE80")]
		[Attribute(Name = "RangeAttribute", RVA = "0x50A80", Offset = "0x4FE80")]
		public int realCheatThreshold;

		// Token: 0x04000109 RID: 265
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000D7")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x50B50", Offset = "0x4FF50")]
		[Attribute(Name = "RangeAttribute", RVA = "0x50B50", Offset = "0x4FF50")]
		public int wrongTimeThreshold;

		// Token: 0x0400010A RID: 266
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40000D8")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x50C00", Offset = "0x50000")]
		public bool ignoreSetCorrectTime;

		// Token: 0x0400010B RID: 267
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40000D9")]
		[CompilerGenerated]
		private TimeCheatingDetector.ErrorKind <LastError>k__BackingField;

		// Token: 0x0400010C RID: 268
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40000DA")]
		[CompilerGenerated]
		private TimeCheatingDetector.CheckResult <LastResult>k__BackingField;

		// Token: 0x0400010D RID: 269
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40000DB")]
		[CompilerGenerated]
		private bool <IsCheckingForCheat>k__BackingField;

		// Token: 0x0400010E RID: 270
		[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40000DC")]
		private readonly string onlineOfflineDifferencePrefsKey;

		// Token: 0x0400010F RID: 271
		[Cpp2IlInjected.FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40000DD")]
		private Uri cachedUri;

		// Token: 0x04000110 RID: 272
		[Cpp2IlInjected.FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40000DE")]
		private TimeCheatingDetector.TimeCheatingDetectorEventHandler cheatChecked;

		// Token: 0x04000111 RID: 273
		[Cpp2IlInjected.FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40000DF")]
		private float timeElapsed;

		// Token: 0x04000112 RID: 274
		[Cpp2IlInjected.FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40000E0")]
		private bool updateAfterPause;

		// Token: 0x04000113 RID: 275
		[Cpp2IlInjected.FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40000E1")]
		private double lastOnlineSecondsUtc;

		// Token: 0x04000114 RID: 276
		[Cpp2IlInjected.FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40000E2")]
		[CompilerGenerated]
		private Action<TimeCheatingDetector.ErrorKind> Error;

		// Token: 0x04000115 RID: 277
		[Cpp2IlInjected.FieldOffset(Offset = "0x74")]
		[Token(Token = "0x40000E3")]
		[CompilerGenerated]
		private Action CheckPassed;

		// Token: 0x04000116 RID: 278
		[Cpp2IlInjected.FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40000E4")]
		[Obsolete]
		[NonSerialized]
		public int threshold;

		// Token: 0x04000117 RID: 279
		[Cpp2IlInjected.FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x40000E5")]
		[Obsolete]
		[NonSerialized]
		public string timeServer;

		// Token: 0x0200003A RID: 58
		// (Invoke) Token: 0x060003E5 RID: 997
		[Token(Token = "0x2000042")]
		public delegate void OnlineTimeCallback(TimeCheatingDetector.OnlineTimeResult result);

		// Token: 0x0200003B RID: 59
		// (Invoke) Token: 0x060003E9 RID: 1001
		[Token(Token = "0x2000043")]
		public delegate void TimeCheatingDetectorEventHandler(TimeCheatingDetector.CheckResult result, TimeCheatingDetector.ErrorKind error);

		// Token: 0x0200003C RID: 60
		[Token(Token = "0x2000044")]
		public struct OnlineTimeResult
		{
			// Token: 0x17000034 RID: 52
			// (get) Token: 0x060003EC RID: 1004 RVA: 0x0000521C File Offset: 0x0000341C
			[Token(Token = "0x1700003A")]
			public bool Success
			{
				[Token(Token = "0x600042B")]
				[Address(RVA = "0x916F40", Offset = "0x916340", VA = "0x10916F40")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x060003ED RID: 1005 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700003B")]
			public string Error
			{
				[Token(Token = "0x600042C")]
				[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000036 RID: 54
			// (get) Token: 0x060003EE RID: 1006 RVA: 0x00005234 File Offset: 0x00003434
			[Token(Token = "0x1700003C")]
			public long ErrorResponseCode
			{
				[Token(Token = "0x600042D")]
				[Address(RVA = "0x35D5F0", Offset = "0x35C9F0", VA = "0x1035D5F0")]
				get
				{
					return 0L;
				}
			}

			// Token: 0x17000037 RID: 55
			// (get) Token: 0x060003EF RID: 1007 RVA: 0x0000524C File Offset: 0x0000344C
			[Token(Token = "0x1700003D")]
			public double OnlineSecondsUtc
			{
				[Token(Token = "0x600042E")]
				[Address(RVA = "0x62DBC0", Offset = "0x62CFC0", VA = "0x1062DBC0")]
				get
				{
					return 0.0;
				}
			}

			// Token: 0x17000038 RID: 56
			// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00005264 File Offset: 0x00003464
			[Token(Token = "0x1700003E")]
			public DateTime OnlineDateTimeUtc
			{
				[Token(Token = "0x600042F")]
				[Address(RVA = "0x546610", Offset = "0x545A10", VA = "0x10546610")]
				get
				{
					return default(DateTime);
				}
			}

			// Token: 0x060003F1 RID: 1009 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000430")]
			[Address(RVA = "0x916D30", Offset = "0x916130", VA = "0x10916D30")]
			internal void SetTime(double secondsUtc, DateTime dateTimeUtc)
			{
			}

			// Token: 0x060003F2 RID: 1010 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000431")]
			[Address(RVA = "0x916D00", Offset = "0x916100", VA = "0x10916D00")]
			internal void SetError(string errorText, long responseCode = -1L)
			{
			}

			// Token: 0x060003F3 RID: 1011 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000432")]
			[Address(RVA = "0x916D70", Offset = "0x916170", VA = "0x10916D70", Slot = "3")]
			public override string ToString()
			{
				return null;
			}

			// Token: 0x04000118 RID: 280
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000168")]
			[Obsolete]
			public bool success;

			// Token: 0x04000119 RID: 281
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000169")]
			[Obsolete]
			public string error;

			// Token: 0x0400011A RID: 282
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400016A")]
			[Obsolete]
			public long errorResponseCode;

			// Token: 0x0400011B RID: 283
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400016B")]
			[Obsolete]
			public double onlineSecondsUtc;

			// Token: 0x0400011C RID: 284
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400016C")]
			[Obsolete]
			public DateTime onlineDateTimeUtc;
		}

		// Token: 0x0200003D RID: 61
		[Token(Token = "0x2000045")]
		public enum CheckResult
		{
			// Token: 0x0400011E RID: 286
			[Token(Token = "0x400016E")]
			Unknown,
			// Token: 0x0400011F RID: 287
			[Token(Token = "0x400016F")]
			CheckPassed = 5,
			// Token: 0x04000120 RID: 288
			[Token(Token = "0x4000170")]
			WrongTimeDetected = 10,
			// Token: 0x04000121 RID: 289
			[Token(Token = "0x4000171")]
			CheatDetected = 15,
			// Token: 0x04000122 RID: 290
			[Token(Token = "0x4000172")]
			Error = 100
		}

		// Token: 0x0200003E RID: 62
		[Token(Token = "0x2000046")]
		public enum ErrorKind
		{
			// Token: 0x04000124 RID: 292
			[Token(Token = "0x4000174")]
			NoError,
			// Token: 0x04000125 RID: 293
			[Token(Token = "0x4000175")]
			IncorrectUri = 3,
			// Token: 0x04000126 RID: 294
			[Token(Token = "0x4000176")]
			OnlineTimeError = 5,
			// Token: 0x04000127 RID: 295
			[Token(Token = "0x4000177")]
			NotStarted = 10,
			// Token: 0x04000128 RID: 296
			[Token(Token = "0x4000178")]
			AlreadyCheckingForCheat = 15,
			// Token: 0x04000129 RID: 297
			[Token(Token = "0x4000179")]
			Unknown = 100
		}

		// Token: 0x0200003F RID: 63
		[Token(Token = "0x2000047")]
		public enum RequestMethod
		{
			// Token: 0x0400012B RID: 299
			[Token(Token = "0x400017B")]
			Head,
			// Token: 0x0400012C RID: 300
			[Token(Token = "0x400017C")]
			Get
		}

		// Token: 0x02000040 RID: 64
		[Token(Token = "0x2000048")]
		[CompilerGenerated]
		private sealed class <GetOnlineTimeCoroutine>d__50 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x060003F4 RID: 1012 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000433")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <GetOnlineTimeCoroutine>d__50(int <>1__state)
			{
			}

			// Token: 0x060003F5 RID: 1013 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000434")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060003F6 RID: 1014 RVA: 0x0000527C File Offset: 0x0000347C
			[Token(Token = "0x6000435")]
			[Address(RVA = "0x91B0A0", Offset = "0x91A4A0", VA = "0x1091B0A0", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000039 RID: 57
			// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700003F")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x6000436")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x060003F8 RID: 1016 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000437")]
			[Address(RVA = "0x91B130", Offset = "0x91A530", VA = "0x1091B130", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x1700003A RID: 58
			// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000040")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000438")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0400012D RID: 301
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400017D")]
			private int <>1__state;

			// Token: 0x0400012E RID: 302
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400017E")]
			private object <>2__current;

			// Token: 0x0400012F RID: 303
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400017F")]
			public string url;

			// Token: 0x04000130 RID: 304
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000180")]
			public TimeCheatingDetector.OnlineTimeCallback callback;

			// Token: 0x04000131 RID: 305
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000181")]
			public TimeCheatingDetector.RequestMethod method;
		}

		// Token: 0x02000041 RID: 65
		[Token(Token = "0x2000049")]
		[CompilerGenerated]
		private sealed class <GetOnlineTimeCoroutine>d__51 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x060003FA RID: 1018 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000439")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <GetOnlineTimeCoroutine>d__51(int <>1__state)
			{
			}

			// Token: 0x060003FB RID: 1019 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x600043A")]
			[Address(RVA = "0x91B440", Offset = "0x91A840", VA = "0x1091B440", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060003FC RID: 1020 RVA: 0x00005294 File Offset: 0x00003494
			[Token(Token = "0x600043B")]
			[Address(RVA = "0x91B180", Offset = "0x91A580", VA = "0x1091B180", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x060003FD RID: 1021 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x600043C")]
			[Address(RVA = "0x91B4B0", Offset = "0x91A8B0", VA = "0x1091B4B0")]
			private void <>m__Finally1()
			{
			}

			// Token: 0x1700003B RID: 59
			// (get) Token: 0x060003FE RID: 1022 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000041")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x600043D")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x060003FF RID: 1023 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x600043E")]
			[Address(RVA = "0x91B3F0", Offset = "0x91A7F0", VA = "0x1091B3F0", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x1700003C RID: 60
			// (get) Token: 0x06000400 RID: 1024 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000042")]
			object IEnumerator.Current
			{
				[Token(Token = "0x600043F")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x04000132 RID: 306
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000182")]
			private int <>1__state;

			// Token: 0x04000133 RID: 307
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000183")]
			private object <>2__current;

			// Token: 0x04000134 RID: 308
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000184")]
			public Uri uri;

			// Token: 0x04000135 RID: 309
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000185")]
			public TimeCheatingDetector.RequestMethod method;

			// Token: 0x04000136 RID: 310
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000186")]
			public TimeCheatingDetector.OnlineTimeCallback callback;

			// Token: 0x04000137 RID: 311
			[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000187")]
			private TimeCheatingDetector.OnlineTimeResult <result>5__2;

			// Token: 0x04000138 RID: 312
			[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
			[Token(Token = "0x4000188")]
			private UnityWebRequest <wr>5__3;
		}

		// Token: 0x02000042 RID: 66
		[Token(Token = "0x200004A")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <GetOnlineTimeTask>d__52 : IAsyncStateMachine
		{
			// Token: 0x06000401 RID: 1025 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000440")]
			[Address(RVA = "0x91B500", Offset = "0x91A900", VA = "0x1091B500", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x06000402 RID: 1026 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000441")]
			[Address(RVA = "0x91B7A0", Offset = "0x91ABA0", VA = "0x1091B7A0", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x04000139 RID: 313
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000189")]
			public int <>1__state;

			// Token: 0x0400013A RID: 314
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400018A")]
			public AsyncTaskMethodBuilder<TimeCheatingDetector.OnlineTimeResult> <>t__builder;

			// Token: 0x0400013B RID: 315
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400018B")]
			public string url;

			// Token: 0x0400013C RID: 316
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400018C")]
			public TimeCheatingDetector.RequestMethod method;

			// Token: 0x0400013D RID: 317
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400018D")]
			private TaskAwaiter<TimeCheatingDetector.OnlineTimeResult> <>u__1;
		}

		// Token: 0x02000043 RID: 67
		[Token(Token = "0x200004B")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <GetOnlineTimeTask>d__53 : IAsyncStateMachine
		{
			// Token: 0x06000403 RID: 1027 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000442")]
			[Address(RVA = "0x91B7E0", Offset = "0x91ABE0", VA = "0x1091B7E0", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x06000404 RID: 1028 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000443")]
			[Address(RVA = "0x91BC40", Offset = "0x91B040", VA = "0x1091BC40", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x0400013E RID: 318
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400018E")]
			public int <>1__state;

			// Token: 0x0400013F RID: 319
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400018F")]
			public AsyncTaskMethodBuilder<TimeCheatingDetector.OnlineTimeResult> <>t__builder;

			// Token: 0x04000140 RID: 320
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000190")]
			public Uri uri;

			// Token: 0x04000141 RID: 321
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000191")]
			public TimeCheatingDetector.RequestMethod method;

			// Token: 0x04000142 RID: 322
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000192")]
			private TimeCheatingDetector.OnlineTimeResult <result>5__2;

			// Token: 0x04000143 RID: 323
			[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
			[Token(Token = "0x4000193")]
			private TaskAwaiter <>u__1;

			// Token: 0x04000144 RID: 324
			[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
			[Token(Token = "0x4000194")]
			private UnityWebRequest <wr>5__3;

			// Token: 0x04000145 RID: 325
			[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
			[Token(Token = "0x4000195")]
			private UnityWebRequestAsyncOperation <asyncOperation>5__4;
		}

		// Token: 0x02000044 RID: 68
		[Token(Token = "0x200004C")]
		[CompilerGenerated]
		private sealed class <ForceCheckEnumerator>d__59 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x06000405 RID: 1029 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000444")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <ForceCheckEnumerator>d__59(int <>1__state)
			{
			}

			// Token: 0x06000406 RID: 1030 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000445")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000407 RID: 1031 RVA: 0x000052AC File Offset: 0x000034AC
			[Token(Token = "0x6000446")]
			[Address(RVA = "0x91AB70", Offset = "0x919F70", VA = "0x1091AB70", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x1700003D RID: 61
			// (get) Token: 0x06000408 RID: 1032 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000043")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x6000447")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000409 RID: 1033 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000448")]
			[Address(RVA = "0x91ACD0", Offset = "0x91A0D0", VA = "0x1091ACD0", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x1700003E RID: 62
			// (get) Token: 0x0600040A RID: 1034 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000044")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000449")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x04000146 RID: 326
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000196")]
			private int <>1__state;

			// Token: 0x04000147 RID: 327
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000197")]
			private object <>2__current;

			// Token: 0x04000148 RID: 328
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000198")]
			public TimeCheatingDetector <>4__this;
		}

		// Token: 0x02000045 RID: 69
		[Token(Token = "0x200004D")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <ForceCheckTask>d__60 : IAsyncStateMachine
		{
			// Token: 0x0600040B RID: 1035 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x600044A")]
			[Address(RVA = "0x91AD20", Offset = "0x91A120", VA = "0x1091AD20", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x0600040C RID: 1036 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x600044B")]
			[Address(RVA = "0x91B060", Offset = "0x91A460", VA = "0x1091B060", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x04000149 RID: 329
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000199")]
			public int <>1__state;

			// Token: 0x0400014A RID: 330
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400019A")]
			public AsyncTaskMethodBuilder<TimeCheatingDetector.CheckResult> <>t__builder;

			// Token: 0x0400014B RID: 331
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400019B")]
			public TimeCheatingDetector <>4__this;

			// Token: 0x0400014C RID: 332
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400019C")]
			private TaskAwaiter <>u__1;
		}

		// Token: 0x02000046 RID: 70
		[Token(Token = "0x200004E")]
		[CompilerGenerated]
		private sealed class <CheckForCheat>d__67 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x0600040D RID: 1037 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x600044C")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <CheckForCheat>d__67(int <>1__state)
			{
			}

			// Token: 0x0600040E RID: 1038 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x600044D")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600040F RID: 1039 RVA: 0x000052C4 File Offset: 0x000034C4
			[Token(Token = "0x600044E")]
			[Address(RVA = "0x91A800", Offset = "0x919C00", VA = "0x1091A800", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x1700003F RID: 63
			// (get) Token: 0x06000410 RID: 1040 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000045")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x600044F")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000411 RID: 1041 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000450")]
			[Address(RVA = "0x91AB20", Offset = "0x919F20", VA = "0x1091AB20", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000040 RID: 64
			// (get) Token: 0x06000412 RID: 1042 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000046")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000451")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0400014D RID: 333
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400019D")]
			private int <>1__state;

			// Token: 0x0400014E RID: 334
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400019E")]
			private object <>2__current;

			// Token: 0x0400014F RID: 335
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400019F")]
			public TimeCheatingDetector <>4__this;
		}
	}
}
