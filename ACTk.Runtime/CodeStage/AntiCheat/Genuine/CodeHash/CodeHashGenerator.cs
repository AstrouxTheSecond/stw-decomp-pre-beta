using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CodeStage.AntiCheat.Common;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.Genuine.CodeHash
{
	// Token: 0x0200002A RID: 42
	[Token(Token = "0x200001F")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x41840", Offset = "0x40C40")]
	public class CodeHashGenerator : KeepAliveBehaviour<CodeHashGenerator>, ICodeHashGenerator
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600033F RID: 831 RVA: 0x0000212A File Offset: 0x0000032A
		// (remove) Token: 0x06000340 RID: 832 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x14000003")]
		public static event HashGeneratorResultHandler HashGenerated
		{
			[Token(Token = "0x6000326")]
			[Address(RVA = "0x90F760", Offset = "0x90EB60", VA = "0x1090F760")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000327")]
			[Address(RVA = "0x90F800", Offset = "0x90EC00", VA = "0x1090F800")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000341 RID: 833 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000342 RID: 834 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x1700001D")]
		public HashGeneratorResult LastResult
		{
			[Token(Token = "0x6000328")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "11")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000329")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000500C File Offset: 0x0000320C
		[Token(Token = "0x600032A")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
		public static bool IsTargetPlatformCompatible()
		{
			return default(bool);
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600032B")]
		[Address(RVA = "0x90F100", Offset = "0x90E500", VA = "0x1090F100")]
		public static CodeHashGenerator AddToSceneOrGetExisting()
		{
			return null;
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600032C")]
		[Address(RVA = "0x90F180", Offset = "0x90E580", VA = "0x1090F180")]
		public static ICodeHashGenerator Generate()
		{
			return null;
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00005024 File Offset: 0x00003224
		[Token(Token = "0x1700001E")]
		public bool IsBusy
		{
			[Token(Token = "0x600032D")]
			[Address(RVA = "0x90F7E0", Offset = "0x90EBE0", VA = "0x1090F7E0", Slot = "12")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600032E")]
		[Address(RVA = "0x90F3A0", Offset = "0x90E7A0", VA = "0x1090F3A0")]
		internal static FileFilter[] GetFileFiltersAndroid(bool il2Cpp)
		{
			return null;
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600032F")]
		[Address(RVA = "0x90F5F0", Offset = "0x90E9F0", VA = "0x1090F5F0")]
		internal static FileFilter[] GetFileFiltersStandaloneWindows(bool il2Cpp)
		{
			return null;
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000330")]
		[Address(RVA = "0x90F180", Offset = "0x90E580", VA = "0x1090F180", Slot = "13")]
		ICodeHashGenerator ICodeHashGenerator.Generate()
		{
			return null;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000331")]
		[Address(RVA = "0x90F6B0", Offset = "0x90EAB0", VA = "0x1090F6B0", Slot = "6")]
		protected override void OnDestroy()
		{
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000332")]
		[Address(RVA = "0x90F370", Offset = "0x90E770", VA = "0x1090F370", Slot = "10")]
		protected override string GetComponentName()
		{
			return null;
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000333")]
		[Address(RVA = "0x90F290", Offset = "0x90E690", VA = "0x1090F290")]
		private ICodeHashGenerator GenerateInternal()
		{
			return null;
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000334")]
		[Address(RVA = "0x90F130", Offset = "0x90E530", VA = "0x1090F130")]
		private IEnumerator CalculationAwaiter()
		{
			return null;
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000335")]
		[Address(RVA = "0x90F700", Offset = "0x90EB00", VA = "0x1090F700")]
		public CodeHashGenerator()
		{
		}

		// Token: 0x040000CB RID: 203
		[Token(Token = "0x400009C")]
		[CompilerGenerated]
		private static HashGeneratorResultHandler HashGenerated;

		// Token: 0x040000CC RID: 204
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400009D")]
		[CompilerGenerated]
		private HashGeneratorResult <LastResult>k__BackingField;

		// Token: 0x040000CD RID: 205
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400009E")]
		private readonly WaitForSeconds cachedWaitForSeconds;

		// Token: 0x040000CE RID: 206
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400009F")]
		private BaseWorker currentWorker;

		// Token: 0x0200002B RID: 43
		[Token(Token = "0x2000040")]
		[CompilerGenerated]
		private sealed class <CalculationAwaiter>d__20 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x0600034F RID: 847 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x6000419")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <CalculationAwaiter>d__20(int <>1__state)
			{
			}

			// Token: 0x06000350 RID: 848 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x600041A")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000351 RID: 849 RVA: 0x0000503C File Offset: 0x0000323C
			[Token(Token = "0x600041B")]
			[Address(RVA = "0x91A1B0", Offset = "0x9195B0", VA = "0x1091A1B0", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x06000352 RID: 850 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000038")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x600041C")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000353 RID: 851 RVA: 0x0000212A File Offset: 0x0000032A
			[Token(Token = "0x600041D")]
			[Address(RVA = "0x91A240", Offset = "0x919640", VA = "0x1091A240", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x06000354 RID: 852 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000039")]
			object IEnumerator.Current
			{
				[Token(Token = "0x600041E")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x040000CF RID: 207
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000165")]
			private int <>1__state;

			// Token: 0x040000D0 RID: 208
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000166")]
			private object <>2__current;

			// Token: 0x040000D1 RID: 209
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000167")]
			public CodeHashGenerator <>4__this;
		}
	}
}
