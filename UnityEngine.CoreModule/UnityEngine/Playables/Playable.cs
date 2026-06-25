using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x020001FE RID: 510
	[Token(Token = "0x20001FE")]
	[RequiredByNativeCode]
	public struct Playable : IEquatable<Playable>
	{
		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060008E5 RID: 2277 RVA: 0x00006708 File Offset: 0x00004908
		[Token(Token = "0x170001C0")]
		public static Playable Null
		{
			[Token(Token = "0x60008E5")]
			[Address(RVA = "0xA27090", Offset = "0xA26490", VA = "0x10A27090")]
			get
			{
				return default(Playable);
			}
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008E6")]
		[Address(RVA = "0x649B60", Offset = "0x648F60", VA = "0x10649B60")]
		[VisibleToOtherModules]
		internal Playable(PlayableHandle handle)
		{
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x00006720 File Offset: 0x00004920
		[Token(Token = "0x60008E7")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310", Slot = "5")]
		public PlayableHandle GetHandle()
		{
			return default(PlayableHandle);
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x00006738 File Offset: 0x00004938
		[Token(Token = "0x60008E8")]
		[Address(RVA = "0xA26F40", Offset = "0xA26340", VA = "0x10A26F40", Slot = "4")]
		public bool Equals(Playable other)
		{
			return default(bool);
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60008E9")]
		[Address(RVA = "0xA26FF0", Offset = "0xA263F0", VA = "0x10A26FF0")]
		static Playable()
		{
		}

		// Token: 0x040005E7 RID: 1511
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005E7")]
		private PlayableHandle m_Handle;

		// Token: 0x040005E8 RID: 1512
		[Token(Token = "0x40005E8")]
		private static readonly Playable m_NullPlayable;
	}
}
