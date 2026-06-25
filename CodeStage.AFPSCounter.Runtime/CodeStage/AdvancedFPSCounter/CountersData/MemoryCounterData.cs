using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AdvancedFPSCounter.CountersData
{
	// Token: 0x02000012 RID: 18
	[Token(Token = "0x2000011")]
	[Serializable]
	public class MemoryCounterData : UpdatableCounterData
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000102 RID: 258 RVA: 0x0000275C File Offset: 0x0000095C
		// (set) Token: 0x06000103 RID: 259 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000048")]
		public bool Precise
		{
			[Token(Token = "0x60000FC")]
			[Address(RVA = "0x37B3A0", Offset = "0x37A7A0", VA = "0x1037B3A0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000FD")]
			[Address(RVA = "0xE97AE0", Offset = "0xE96EE0", VA = "0x10E97AE0")]
			set
			{
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00002774 File Offset: 0x00000974
		// (set) Token: 0x06000105 RID: 261 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000049")]
		public bool Total
		{
			[Token(Token = "0x60000FE")]
			[Address(RVA = "0x689170", Offset = "0x688570", VA = "0x10689170")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000FF")]
			[Address(RVA = "0xE9BDF0", Offset = "0xE9B1F0", VA = "0x10E9BDF0")]
			set
			{
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000106 RID: 262 RVA: 0x0000278C File Offset: 0x0000098C
		// (set) Token: 0x06000107 RID: 263 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700004A")]
		public bool Allocated
		{
			[Token(Token = "0x6000100")]
			[Address(RVA = "0x802A50", Offset = "0x801E50", VA = "0x10802A50")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000101")]
			[Address(RVA = "0xE9BCE0", Offset = "0xE9B0E0", VA = "0x10E9BCE0")]
			set
			{
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000108 RID: 264 RVA: 0x000027A4 File Offset: 0x000009A4
		// (set) Token: 0x06000109 RID: 265 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700004B")]
		public bool MonoUsage
		{
			[Token(Token = "0x6000102")]
			[Address(RVA = "0x802A40", Offset = "0x801E40", VA = "0x10802A40")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000103")]
			[Address(RVA = "0xE9BDA0", Offset = "0xE9B1A0", VA = "0x10E9BDA0")]
			set
			{
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600010A RID: 266 RVA: 0x000027BC File Offset: 0x000009BC
		// (set) Token: 0x0600010B RID: 267 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700004C")]
		public bool Gfx
		{
			[Token(Token = "0x6000104")]
			[Address(RVA = "0x4A2000", Offset = "0x4A1400", VA = "0x104A2000")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000105")]
			[Address(RVA = "0xE9BD30", Offset = "0xE9B130", VA = "0x10E9BD30")]
			set
			{
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600010C RID: 268 RVA: 0x000027D4 File Offset: 0x000009D4
		// (set) Token: 0x0600010D RID: 269 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700004D")]
		public long LastTotalValue
		{
			[Token(Token = "0x6000106")]
			[Address(RVA = "0xE9BCD0", Offset = "0xE9B0D0", VA = "0x10E9BCD0")]
			[CompilerGenerated]
			get
			{
				return 0L;
			}
			[Token(Token = "0x6000107")]
			[Address(RVA = "0xE9BD80", Offset = "0xE9B180", VA = "0x10E9BD80")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600010E RID: 270 RVA: 0x000027EC File Offset: 0x000009EC
		// (set) Token: 0x0600010F RID: 271 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700004E")]
		public long LastAllocatedValue
		{
			[Token(Token = "0x6000108")]
			[Address(RVA = "0xE9BCA0", Offset = "0xE9B0A0", VA = "0x10E9BCA0")]
			[CompilerGenerated]
			get
			{
				return 0L;
			}
			[Token(Token = "0x6000109")]
			[Address(RVA = "0x442E20", Offset = "0x442220", VA = "0x10442E20")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00002804 File Offset: 0x00000A04
		// (set) Token: 0x06000111 RID: 273 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700004F")]
		public long LastMonoValue
		{
			[Token(Token = "0x600010A")]
			[Address(RVA = "0xE9BCC0", Offset = "0xE9B0C0", VA = "0x10E9BCC0")]
			[CompilerGenerated]
			get
			{
				return 0L;
			}
			[Token(Token = "0x600010B")]
			[Address(RVA = "0x442D70", Offset = "0x442170", VA = "0x10442D70")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000112 RID: 274 RVA: 0x0000281C File Offset: 0x00000A1C
		// (set) Token: 0x06000113 RID: 275 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000050")]
		public long LastGfxValue
		{
			[Token(Token = "0x600010C")]
			[Address(RVA = "0xE9BCB0", Offset = "0xE9B0B0", VA = "0x10E9BCB0")]
			[CompilerGenerated]
			get
			{
				return 0L;
			}
			[Token(Token = "0x600010D")]
			[Address(RVA = "0x442F40", Offset = "0x442340", VA = "0x10442F40")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600010E")]
		[Address(RVA = "0xE9BC20", Offset = "0xE9B020", VA = "0x10E9BC20")]
		internal MemoryCounterData()
		{
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600010F")]
		[Address(RVA = "0xE9B6E0", Offset = "0xE9AAE0", VA = "0x10E9B6E0", Slot = "5")]
		internal override void UpdateValue(bool force)
		{
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000110")]
		[Address(RVA = "0xE9B330", Offset = "0xE9A730", VA = "0x10E9B330", Slot = "9")]
		protected override void PerformActivationActions()
		{
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000111")]
		[Address(RVA = "0xE9B620", Offset = "0xE9AA20", VA = "0x10E9B620", Slot = "10")]
		protected override void PerformDeActivationActions()
		{
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000021B6 File Offset: 0x000003B6
		[Token(Token = "0x6000112")]
		[Address(RVA = "0xE9B690", Offset = "0xE9AA90", VA = "0x10E9B690", Slot = "13")]
		protected override IEnumerator UpdateCounter()
		{
			return null;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00002834 File Offset: 0x00000A34
		[Token(Token = "0x6000113")]
		[Address(RVA = "0xE9B300", Offset = "0xE9A700", VA = "0x10E9B300", Slot = "11")]
		protected override bool HasData()
		{
			return default(bool);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000114")]
		[Address(RVA = "0xE9B2A0", Offset = "0xE9A6A0", VA = "0x10E9B2A0", Slot = "12")]
		protected override void CacheCurrentColor()
		{
		}

		// Token: 0x040000BE RID: 190
		[Token(Token = "0x40000B9")]
		public const long MemoryDivider = 1048576L;

		// Token: 0x040000BF RID: 191
		[Token(Token = "0x40000BA")]
		private const string TextStart = "<color=#{0}>";

		// Token: 0x040000C0 RID: 192
		[Token(Token = "0x40000BB")]
		private const string LineStartTotal = "MEM TOTAL: ";

		// Token: 0x040000C1 RID: 193
		[Token(Token = "0x40000BC")]
		private const string LineStartAllocated = "MEM ALLOC: ";

		// Token: 0x040000C2 RID: 194
		[Token(Token = "0x40000BD")]
		private const string LineStartMono = "MEM MONO: ";

		// Token: 0x040000C3 RID: 195
		[Token(Token = "0x40000BE")]
		private const string LineEnd = " MB";

		// Token: 0x040000C4 RID: 196
		[Token(Token = "0x40000BF")]
		private const string TextEnd = "</color>";

		// Token: 0x040000C5 RID: 197
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000C0")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x47610", Offset = "0x46A10")]
		private bool precise;

		// Token: 0x040000C6 RID: 198
		[FieldOffset(Offset = "0x3D")]
		[Token(Token = "0x40000C1")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x47730", Offset = "0x46B30")]
		private bool total;

		// Token: 0x040000C7 RID: 199
		[FieldOffset(Offset = "0x3E")]
		[Token(Token = "0x40000C2")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x47770", Offset = "0x46B70")]
		private bool allocated;

		// Token: 0x040000C8 RID: 200
		[FieldOffset(Offset = "0x3F")]
		[Token(Token = "0x40000C3")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x477F0", Offset = "0x46BF0")]
		private bool monoUsage;

		// Token: 0x040000C9 RID: 201
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000C4")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x47910", Offset = "0x46D10")]
		private bool gfx;

		// Token: 0x040000CA RID: 202
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40000C5")]
		[CompilerGenerated]
		private long <LastTotalValue>k__BackingField;

		// Token: 0x040000CB RID: 203
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40000C6")]
		[CompilerGenerated]
		private long <LastAllocatedValue>k__BackingField;

		// Token: 0x040000CC RID: 204
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40000C7")]
		[CompilerGenerated]
		private long <LastMonoValue>k__BackingField;

		// Token: 0x040000CD RID: 205
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40000C8")]
		[CompilerGenerated]
		private long <LastGfxValue>k__BackingField;

		// Token: 0x02000013 RID: 19
		[Token(Token = "0x2000013")]
		[CompilerGenerated]
		private sealed class <UpdateCounter>d__47 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x0600011B RID: 283 RVA: 0x0000207E File Offset: 0x0000027E
			[Token(Token = "0x600011B")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <UpdateCounter>d__47(int <>1__state)
			{
			}

			// Token: 0x0600011C RID: 284 RVA: 0x0000207E File Offset: 0x0000027E
			[Token(Token = "0x600011C")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600011D RID: 285 RVA: 0x0000284C File Offset: 0x00000A4C
			[Token(Token = "0x600011D")]
			[Address(RVA = "0xE9C0A0", Offset = "0xE9B4A0", VA = "0x10E9C0A0", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000053 RID: 83
			// (get) Token: 0x0600011E RID: 286 RVA: 0x000021B6 File Offset: 0x000003B6
			[Token(Token = "0x17000053")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x600011E")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0600011F RID: 287 RVA: 0x0000207E File Offset: 0x0000027E
			[Token(Token = "0x600011F")]
			[Address(RVA = "0xE9C140", Offset = "0xE9B540", VA = "0x10E9C140", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000054 RID: 84
			// (get) Token: 0x06000120 RID: 288 RVA: 0x000021B6 File Offset: 0x000003B6
			[Token(Token = "0x17000054")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000120")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x040000CE RID: 206
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40000CE")]
			private int <>1__state;

			// Token: 0x040000CF RID: 207
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40000CF")]
			private object <>2__current;

			// Token: 0x040000D0 RID: 208
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40000D0")]
			public MemoryCounterData <>4__this;

			// Token: 0x040000D1 RID: 209
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40000D1")]
			private float <previousUpdateTime>5__2;
		}
	}
}
