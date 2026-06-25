using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace LeoLuz.Extensions
{
	// Token: 0x02000013 RID: 19
	[Token(Token = "0x2000010")]
	public static class UIExtensions
	{
		// Token: 0x0600007B RID: 123 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000077")]
		[Address(RVA = "0x1042200", Offset = "0x1041600", VA = "0x11042200")]
		public static WaitForSecondsRealtime FadeIn(this Graphic obj, float duration)
		{
			return null;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000078")]
		[Address(RVA = "0x10420A0", Offset = "0x10414A0", VA = "0x110420A0")]
		public static IEnumerator FadeInCo(Graphic obj, float duration)
		{
			return null;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000079")]
		[Address(RVA = "0x1042320", Offset = "0x1041720", VA = "0x11042320")]
		public static WaitForSecondsRealtime FadeOut(this Graphic obj, float duration, bool disableOnExit = false)
		{
			return null;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600007A")]
		[Address(RVA = "0x10422C0", Offset = "0x10416C0", VA = "0x110422C0")]
		public static IEnumerator FadeOutCo(Graphic obj, float duration, bool disableOnExit)
		{
			return null;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600007B")]
		[Address(RVA = "0x10427B0", Offset = "0x1041BB0", VA = "0x110427B0")]
		public static void SetAlpha(this Graphic obj, float alpha)
		{
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600007C")]
		[Address(RVA = "0x1042100", Offset = "0x1041500", VA = "0x11042100")]
		public static WaitForSecondsRealtime FadeIn(this CanvasGroup obj, float duration)
		{
			return null;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600007D")]
		[Address(RVA = "0x1042040", Offset = "0x1041440", VA = "0x11042040")]
		public static IEnumerator FadeInCo(CanvasGroup obj, float duration)
		{
			return null;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600007E")]
		[Address(RVA = "0x1042580", Offset = "0x1041980", VA = "0x11042580")]
		public static WaitForSecondsRealtime Pulse(this CanvasGroup obj, float size, float duration)
		{
			return null;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600007F")]
		[Address(RVA = "0x1042450", Offset = "0x1041850", VA = "0x11042450")]
		public static WaitForSecondsRealtime Pulse(this RectTransform obj, float PulseSize, float duration)
		{
			return null;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000080")]
		[Address(RVA = "0x10426B0", Offset = "0x1041AB0", VA = "0x110426B0")]
		public static WaitForSecondsRealtime Pulse(this RectTransform obj, Vector3 startSize, float PulseSize, float duration)
		{
			return null;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000081")]
		[Address(RVA = "0x10423E0", Offset = "0x10417E0", VA = "0x110423E0")]
		private static IEnumerator PulseCo(Transform obj, Vector3 startSize, float size, float duration)
		{
			return null;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000082")]
		[Address(RVA = "0x1042820", Offset = "0x1041C20", VA = "0x11042820")]
		public static WaitForSecondsRealtime SlideFromTo(this RectTransform obj, Vector2 From, Vector2 to, float duration)
		{
			return null;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000083")]
		[Address(RVA = "0x1042920", Offset = "0x1041D20", VA = "0x11042920")]
		public static IEnumerator SlideInCo(RectTransform rectTransform, Vector2 From, Vector2 to, float duration)
		{
			return null;
		}

		// Token: 0x02000014 RID: 20
		[Token(Token = "0x200001C")]
		[CompilerGenerated]
		private sealed class <FadeInCo>d__1 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x06000088 RID: 136 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000092")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <FadeInCo>d__1(int <>1__state)
			{
			}

			// Token: 0x06000089 RID: 137 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000093")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600008A RID: 138 RVA: 0x0000254C File Offset: 0x0000074C
			[Token(Token = "0x6000094")]
			[Address(RVA = "0x10410D0", Offset = "0x10404D0", VA = "0x110410D0", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x0600008B RID: 139 RVA: 0x00002096 File Offset: 0x00000296
			[Token(Token = "0x1700001E")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x6000095")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0600008C RID: 140 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000096")]
			[Address(RVA = "0x1041210", Offset = "0x1040610", VA = "0x11041210", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x0600008D RID: 141 RVA: 0x00002096 File Offset: 0x00000296
			[Token(Token = "0x1700001F")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000097")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0400004C RID: 76
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000050")]
			private int <>1__state;

			// Token: 0x0400004D RID: 77
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000051")]
			private object <>2__current;

			// Token: 0x0400004E RID: 78
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000052")]
			public Graphic obj;

			// Token: 0x0400004F RID: 79
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000053")]
			public float duration;

			// Token: 0x04000050 RID: 80
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000054")]
			private float <t>5__2;

			// Token: 0x04000051 RID: 81
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000055")]
			private Color <transColor>5__3;
		}

		// Token: 0x02000015 RID: 21
		[Token(Token = "0x200001D")]
		[CompilerGenerated]
		private sealed class <FadeOutCo>d__3 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x0600008E RID: 142 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000098")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <FadeOutCo>d__3(int <>1__state)
			{
			}

			// Token: 0x0600008F RID: 143 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000099")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000090 RID: 144 RVA: 0x00002564 File Offset: 0x00000764
			[Token(Token = "0x600009A")]
			[Address(RVA = "0x10413B0", Offset = "0x10407B0", VA = "0x110413B0", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x06000091 RID: 145 RVA: 0x00002096 File Offset: 0x00000296
			[Token(Token = "0x17000020")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x600009B")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000092 RID: 146 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x600009C")]
			[Address(RVA = "0x1041510", Offset = "0x1040910", VA = "0x11041510", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x06000093 RID: 147 RVA: 0x00002096 File Offset: 0x00000296
			[Token(Token = "0x17000021")]
			object IEnumerator.Current
			{
				[Token(Token = "0x600009D")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x04000052 RID: 82
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000056")]
			private int <>1__state;

			// Token: 0x04000053 RID: 83
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000057")]
			private object <>2__current;

			// Token: 0x04000054 RID: 84
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000058")]
			public float duration;

			// Token: 0x04000055 RID: 85
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000059")]
			public Graphic obj;

			// Token: 0x04000056 RID: 86
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400005A")]
			public bool disableOnExit;

			// Token: 0x04000057 RID: 87
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x400005B")]
			private float <t>5__2;

			// Token: 0x04000058 RID: 88
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400005C")]
			private Color <transColor>5__3;
		}

		// Token: 0x02000016 RID: 22
		[Token(Token = "0x200001E")]
		[CompilerGenerated]
		private sealed class <FadeInCo>d__6 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x06000094 RID: 148 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x600009E")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <FadeInCo>d__6(int <>1__state)
			{
			}

			// Token: 0x06000095 RID: 149 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x600009F")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000096 RID: 150 RVA: 0x0000257C File Offset: 0x0000077C
			[Token(Token = "0x60000A0")]
			[Address(RVA = "0x1041260", Offset = "0x1040660", VA = "0x11041260", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x06000097 RID: 151 RVA: 0x00002096 File Offset: 0x00000296
			[Token(Token = "0x17000022")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x60000A1")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000098 RID: 152 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x60000A2")]
			[Address(RVA = "0x1041360", Offset = "0x1040760", VA = "0x11041360", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x06000099 RID: 153 RVA: 0x00002096 File Offset: 0x00000296
			[Token(Token = "0x17000023")]
			object IEnumerator.Current
			{
				[Token(Token = "0x60000A3")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x04000059 RID: 89
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400005D")]
			private int <>1__state;

			// Token: 0x0400005A RID: 90
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400005E")]
			private object <>2__current;

			// Token: 0x0400005B RID: 91
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400005F")]
			public CanvasGroup obj;

			// Token: 0x0400005C RID: 92
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000060")]
			public float duration;

			// Token: 0x0400005D RID: 93
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000061")]
			private float <t>5__2;
		}

		// Token: 0x02000017 RID: 23
		[Token(Token = "0x200001F")]
		[CompilerGenerated]
		private sealed class <PulseCo>d__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x0600009A RID: 154 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x60000A4")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <PulseCo>d__10(int <>1__state)
			{
			}

			// Token: 0x0600009B RID: 155 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x60000A5")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600009C RID: 156 RVA: 0x00002594 File Offset: 0x00000794
			[Token(Token = "0x60000A6")]
			[Address(RVA = "0x1041560", Offset = "0x1040960", VA = "0x11041560", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x0600009D RID: 157 RVA: 0x00002096 File Offset: 0x00000296
			[Token(Token = "0x17000024")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x60000A7")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0600009E RID: 158 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x60000A8")]
			[Address(RVA = "0x10418C0", Offset = "0x1040CC0", VA = "0x110418C0", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x0600009F RID: 159 RVA: 0x00002096 File Offset: 0x00000296
			[Token(Token = "0x17000025")]
			object IEnumerator.Current
			{
				[Token(Token = "0x60000A9")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0400005E RID: 94
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000062")]
			private int <>1__state;

			// Token: 0x0400005F RID: 95
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000063")]
			private object <>2__current;

			// Token: 0x04000060 RID: 96
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000064")]
			public Transform obj;

			// Token: 0x04000061 RID: 97
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000065")]
			public Vector3 startSize;

			// Token: 0x04000062 RID: 98
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000066")]
			public float size;

			// Token: 0x04000063 RID: 99
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000067")]
			public float duration;

			// Token: 0x04000064 RID: 100
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000068")]
			private float <t>5__2;
		}

		// Token: 0x02000018 RID: 24
		[Token(Token = "0x2000020")]
		[CompilerGenerated]
		private sealed class <SlideInCo>d__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x060000A0 RID: 160 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x60000AA")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <SlideInCo>d__12(int <>1__state)
			{
			}

			// Token: 0x060000A1 RID: 161 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x60000AB")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060000A2 RID: 162 RVA: 0x000025AC File Offset: 0x000007AC
			[Token(Token = "0x60000AC")]
			[Address(RVA = "0x1041910", Offset = "0x1040D10", VA = "0x11041910", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000026 RID: 38
			// (get) Token: 0x060000A3 RID: 163 RVA: 0x00002096 File Offset: 0x00000296
			[Token(Token = "0x17000026")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x60000AD")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x060000A4 RID: 164 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x60000AE")]
			[Address(RVA = "0x1041B30", Offset = "0x1040F30", VA = "0x11041B30", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x060000A5 RID: 165 RVA: 0x00002096 File Offset: 0x00000296
			[Token(Token = "0x17000027")]
			object IEnumerator.Current
			{
				[Token(Token = "0x60000AF")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x04000065 RID: 101
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000069")]
			private int <>1__state;

			// Token: 0x04000066 RID: 102
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400006A")]
			private object <>2__current;

			// Token: 0x04000067 RID: 103
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400006B")]
			public RectTransform rectTransform;

			// Token: 0x04000068 RID: 104
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400006C")]
			public Vector2 From;

			// Token: 0x04000069 RID: 105
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x400006D")]
			public Vector2 to;

			// Token: 0x0400006A RID: 106
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x400006E")]
			public float duration;

			// Token: 0x0400006B RID: 107
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x400006F")]
			private float <t>5__2;
		}
	}
}
