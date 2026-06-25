using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000041 RID: 65
	[Token(Token = "0x2000041")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x47DD0", Offset = "0x471D0")]
	[Serializable]
	[StructLayout(0)]
	public class RectOffset
	{
		// Token: 0x0600014D RID: 333 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014D")]
		[Address(RVA = "0xA2BC00", Offset = "0xA2B000", VA = "0x10A2BC00")]
		public RectOffset()
		{
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014E")]
		[Address(RVA = "0x5F80F0", Offset = "0x5F74F0", VA = "0x105F80F0")]
		[VisibleToOtherModules]
		internal RectOffset(object sourceStyle, IntPtr source)
		{
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014F")]
		[Address(RVA = "0xA2B810", Offset = "0xA2AC10", VA = "0x10A2B810", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000150")]
		[Address(RVA = "0xA2B9D0", Offset = "0xA2ADD0", VA = "0x10A2B9D0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000151")]
		[Address(RVA = "0xA2B7A0", Offset = "0xA2ABA0", VA = "0x10A2B7A0")]
		private void Destroy()
		{
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00002C10 File Offset: 0x00000E10
		[Token(Token = "0x6000152")]
		[Address(RVA = "0xA2B910", Offset = "0xA2AD10", VA = "0x10A2B910")]
		[ThreadAndSerializationSafe]
		private static IntPtr InternalCreate()
		{
			return 0;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000153")]
		[Address(RVA = "0xA2B930", Offset = "0xA2AD30", VA = "0x10A2B930")]
		[ThreadAndSerializationSafe]
		private static void InternalDestroy(IntPtr ptr)
		{
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00002C28 File Offset: 0x00000E28
		// (set) Token: 0x06000155 RID: 341 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000053")]
		[NativeProperty]
		public int left
		{
			[Token(Token = "0x6000154")]
			[Address(RVA = "0xA2BCA0", Offset = "0xA2B0A0", VA = "0x10A2BCA0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000155")]
			[Address(RVA = "0xA2BD90", Offset = "0xA2B190", VA = "0x10A2BD90")]
			set
			{
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00002C40 File Offset: 0x00000E40
		// (set) Token: 0x06000157 RID: 343 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000054")]
		[NativeProperty]
		public int right
		{
			[Token(Token = "0x6000156")]
			[Address(RVA = "0xA2BCD0", Offset = "0xA2B0D0", VA = "0x10A2BCD0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000157")]
			[Address(RVA = "0xA2BDC0", Offset = "0xA2B1C0", VA = "0x10A2BDC0")]
			set
			{
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00002C58 File Offset: 0x00000E58
		// (set) Token: 0x06000159 RID: 345 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000055")]
		[NativeProperty]
		public int top
		{
			[Token(Token = "0x6000158")]
			[Address(RVA = "0xA2BD00", Offset = "0xA2B100", VA = "0x10A2BD00")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000159")]
			[Address(RVA = "0xA2BDF0", Offset = "0xA2B1F0", VA = "0x10A2BDF0")]
			set
			{
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600015A RID: 346 RVA: 0x00002C70 File Offset: 0x00000E70
		// (set) Token: 0x0600015B RID: 347 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000056")]
		[NativeProperty]
		public int bottom
		{
			[Token(Token = "0x600015A")]
			[Address(RVA = "0xA2BC40", Offset = "0xA2B040", VA = "0x10A2BC40")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600015B")]
			[Address(RVA = "0xA2BD60", Offset = "0xA2B160", VA = "0x10A2BD60")]
			set
			{
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600015C RID: 348 RVA: 0x00002C88 File Offset: 0x00000E88
		[Token(Token = "0x17000057")]
		public int horizontal
		{
			[Token(Token = "0x600015C")]
			[Address(RVA = "0xA2BC70", Offset = "0xA2B070", VA = "0x10A2BC70")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00002CA0 File Offset: 0x00000EA0
		[Token(Token = "0x17000058")]
		public int vertical
		{
			[Token(Token = "0x600015D")]
			[Address(RVA = "0xA2BD30", Offset = "0xA2B130", VA = "0x10A2BD30")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00002CB8 File Offset: 0x00000EB8
		[Token(Token = "0x600015E")]
		[Address(RVA = "0xA2B990", Offset = "0xA2AD90", VA = "0x10A2B990")]
		public Rect Remove(Rect rect)
		{
			return default(Rect);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015F")]
		[Address(RVA = "0xA2B960", Offset = "0xA2AD60", VA = "0x10A2B960")]
		private void Remove_Injected(ref Rect rect, out Rect ret)
		{
		}

		// Token: 0x04000090 RID: 144
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000090")]
		[VisibleToOtherModules]
		[NonSerialized]
		internal IntPtr m_Ptr;

		// Token: 0x04000091 RID: 145
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000091")]
		private readonly object m_SourceStyle;
	}
}
