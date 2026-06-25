using System;
using System.Runtime.CompilerServices;
using CodeStage.AntiCheat.Common;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Events;

namespace CodeStage.AntiCheat.Detectors
{
	// Token: 0x02000034 RID: 52
	[Token(Token = "0x2000028")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4EF10", Offset = "0x4E310")]
	public abstract class ACTkDetectorBase<T> : KeepAliveBehaviour<T> where T : ACTkDetectorBase<T>
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600037B RID: 891 RVA: 0x0000212A File Offset: 0x0000032A
		// (remove) Token: 0x0600037C RID: 892 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x14000004")]
		public event Action CheatDetected
		{
			[Token(Token = "0x600035C")]
			[Address(RVA = "0x86D990", Offset = "0x86CD90", VA = "0x1086D990")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x600035D")]
			[Address(RVA = "0x86DA10", Offset = "0x86CE10", VA = "0x1086DA10")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600037D RID: 893 RVA: 0x000050B4 File Offset: 0x000032B4
		// (set) Token: 0x0600037E RID: 894 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x1700002A")]
		public bool IsCheatDetected
		{
			[Token(Token = "0x600035E")]
			[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600035F")]
			[Address(RVA = "0x392370", Offset = "0x391770", VA = "0x10392370")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600037F RID: 895 RVA: 0x000050CC File Offset: 0x000032CC
		[Token(Token = "0x1700002B")]
		public bool IsStarted
		{
			[Token(Token = "0x6000360")]
			[Address(RVA = "0x2AA7F0", Offset = "0x2A9BF0", VA = "0x102AA7F0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000380 RID: 896 RVA: 0x000050E4 File Offset: 0x000032E4
		[Token(Token = "0x1700002C")]
		public bool IsRunning
		{
			[Token(Token = "0x6000361")]
			[Address(RVA = "0x39ED20", Offset = "0x39E120", VA = "0x1039ED20")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000362")]
		[Address(RVA = "0x86D8F0", Offset = "0x86CCF0", VA = "0x1086D8F0", Slot = "5")]
		protected override void Start()
		{
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000363")]
		[Address(RVA = "0x86D860", Offset = "0x86CC60", VA = "0x1086D860")]
		private void OnEnable()
		{
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000364")]
		[Address(RVA = "0x86D830", Offset = "0x86CC30", VA = "0x1086D830")]
		private void OnDisable()
		{
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000365")]
		[Address(RVA = "0x86D730", Offset = "0x86CB30", VA = "0x1086D730")]
		private void OnApplicationQuit()
		{
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000366")]
		[Address(RVA = "0x86D7F0", Offset = "0x86CBF0", VA = "0x1086D7F0", Slot = "6")]
		protected override void OnDestroy()
		{
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000367")]
		[Address(RVA = "0x86D760", Offset = "0x86CB60", VA = "0x1086D760", Slot = "11")]
		internal virtual void OnCheatingDetected()
		{
		}

		// Token: 0x06000387 RID: 903 RVA: 0x000050FC File Offset: 0x000032FC
		[Token(Token = "0x6000368")]
		[Address(RVA = "0x86D710", Offset = "0x86CB10", VA = "0x1086D710", Slot = "12")]
		protected virtual bool DetectorHasCallbacks()
		{
			return default(bool);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000369")]
		[Address(RVA = "0x86D940", Offset = "0x86CD40", VA = "0x1086D940", Slot = "13")]
		protected virtual void StopDetectionInternal()
		{
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600036A")]
		[Address(RVA = "0x86D890", Offset = "0x86CC90", VA = "0x1086D890", Slot = "14")]
		protected virtual void PauseDetector()
		{
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00005114 File Offset: 0x00003314
		[Token(Token = "0x600036B")]
		[Address(RVA = "0x86D8B0", Offset = "0x86CCB0", VA = "0x1086D8B0", Slot = "15")]
		protected virtual bool ResumeDetector()
		{
			return default(bool);
		}

		// Token: 0x0600038B RID: 907
		[Token(Token = "0x600036C")]
		[Address(Slot = "16")]
		protected abstract void StartDetectionAutomatically();

		// Token: 0x0600038C RID: 908 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600036D")]
		[Address(RVA = "0x86D960", Offset = "0x86CD60", VA = "0x1086D960")]
		protected ACTkDetectorBase()
		{
		}

		// Token: 0x040000E1 RID: 225
		[Token(Token = "0x40000AF")]
		protected const string MenuPath = "Code Stage/Anti-Cheat Toolkit/";

		// Token: 0x040000E2 RID: 226
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4EFD0", Offset = "0x4E3D0")]
		public bool autoStart;

		// Token: 0x040000E3 RID: 227
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B1")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4F060", Offset = "0x4E460")]
		public bool autoDispose;

		// Token: 0x040000E4 RID: 228
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B2")]
		[CompilerGenerated]
		private Action CheatDetected;

		// Token: 0x040000E5 RID: 229
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B3")]
		[CompilerGenerated]
		private bool <IsCheatDetected>k__BackingField;

		// Token: 0x040000E6 RID: 230
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B4")]
		[SerializeField]
		protected UnityEvent detectionEvent;

		// Token: 0x040000E7 RID: 231
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B5")]
		[SerializeField]
		protected bool detectionEventHasListener;

		// Token: 0x040000E8 RID: 232
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B6")]
		protected bool started;

		// Token: 0x040000E9 RID: 233
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B7")]
		protected bool isRunning;
	}
}
