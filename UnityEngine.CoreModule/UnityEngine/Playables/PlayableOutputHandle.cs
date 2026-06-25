using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x02000206 RID: 518
	[Token(Token = "0x2000206")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x34590", Offset = "0x33990")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x34590", Offset = "0x33990")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x34590", Offset = "0x33990")]
	public struct PlayableOutputHandle : IEquatable<PlayableOutputHandle>
	{
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x00006870 File Offset: 0x00004A70
		[Token(Token = "0x170001C4")]
		public static PlayableOutputHandle Null
		{
			[Token(Token = "0x600090F")]
			[Address(RVA = "0xA26D30", Offset = "0xA26130", VA = "0x10A26D30")]
			get
			{
				return default(PlayableOutputHandle);
			}
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x00006888 File Offset: 0x00004A88
		[Token(Token = "0x6000910")]
		[Address(RVA = "0xA269B0", Offset = "0xA25DB0", VA = "0x10A269B0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x000068A0 File Offset: 0x00004AA0
		[Token(Token = "0x6000911")]
		[Address(RVA = "0xA26D80", Offset = "0xA26180", VA = "0x10A26D80")]
		public static bool operator ==(PlayableOutputHandle lhs, PlayableOutputHandle rhs)
		{
			return default(bool);
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x000068B8 File Offset: 0x00004AB8
		[Token(Token = "0x6000912")]
		[Address(RVA = "0xA26C90", Offset = "0xA26090", VA = "0x10A26C90", Slot = "0")]
		public override bool Equals(object p)
		{
			return default(bool);
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x000068D0 File Offset: 0x00004AD0
		[Token(Token = "0x6000913")]
		[Address(RVA = "0xA26C10", Offset = "0xA26010", VA = "0x10A26C10", Slot = "4")]
		public bool Equals(PlayableOutputHandle other)
		{
			return default(bool);
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x000068E8 File Offset: 0x00004AE8
		[Token(Token = "0x6000914")]
		[Address(RVA = "0xA26890", Offset = "0xA25C90", VA = "0x10A26890")]
		internal static bool CompareVersion(PlayableOutputHandle lhs, PlayableOutputHandle rhs)
		{
			return default(bool);
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000915")]
		[Address(RVA = "0xA26D00", Offset = "0xA26100", VA = "0x10A26D00")]
		static PlayableOutputHandle()
		{
		}

		// Token: 0x040005F6 RID: 1526
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005F6")]
		internal IntPtr m_Handle;

		// Token: 0x040005F7 RID: 1527
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40005F7")]
		internal uint m_Version;

		// Token: 0x040005F8 RID: 1528
		[Token(Token = "0x40005F8")]
		private static readonly PlayableOutputHandle m_Null;
	}
}
