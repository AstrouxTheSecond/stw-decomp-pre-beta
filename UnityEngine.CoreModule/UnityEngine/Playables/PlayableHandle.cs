using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x02000204 RID: 516
	[Token(Token = "0x2000204")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x34190", Offset = "0x33590")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x34190", Offset = "0x33590")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x34190", Offset = "0x33590")]
	public struct PlayableHandle : IEquatable<PlayableHandle>
	{
		// Token: 0x060008FF RID: 2303 RVA: 0x00006768 File Offset: 0x00004968
		[Token(Token = "0x60008FF")]
		[Address(RVA = "0x489BF0", Offset = "0x488FF0", VA = "0x10489BF0")]
		[VisibleToOtherModules]
		internal bool IsPlayableOfType<T>()
		{
			return default(bool);
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x00006780 File Offset: 0x00004980
		[Token(Token = "0x170001C3")]
		public static PlayableHandle Null
		{
			[Token(Token = "0x6000900")]
			[Address(RVA = "0xA26B50", Offset = "0xA25F50", VA = "0x10A26B50")]
			get
			{
				return default(PlayableHandle);
			}
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x00006798 File Offset: 0x00004998
		[Token(Token = "0x6000901")]
		[Address(RVA = "0xA26BA0", Offset = "0xA25FA0", VA = "0x10A26BA0")]
		public static bool operator ==(PlayableHandle x, PlayableHandle y)
		{
			return default(bool);
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x000067B0 File Offset: 0x000049B0
		[Token(Token = "0x6000902")]
		[Address(RVA = "0xA268C0", Offset = "0xA25CC0", VA = "0x10A268C0", Slot = "0")]
		public override bool Equals(object p)
		{
			return default(bool);
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x000067C8 File Offset: 0x000049C8
		[Token(Token = "0x6000903")]
		[Address(RVA = "0xA26930", Offset = "0xA25D30", VA = "0x10A26930", Slot = "4")]
		public bool Equals(PlayableHandle other)
		{
			return default(bool);
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x000067E0 File Offset: 0x000049E0
		[Token(Token = "0x6000904")]
		[Address(RVA = "0xA269B0", Offset = "0xA25DB0", VA = "0x10A269B0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x000067F8 File Offset: 0x000049F8
		[Token(Token = "0x6000905")]
		[Address(RVA = "0xA26890", Offset = "0xA25C90", VA = "0x10A26890")]
		internal static bool CompareVersion(PlayableHandle lhs, PlayableHandle rhs)
		{
			return default(bool);
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x00006810 File Offset: 0x00004A10
		[Token(Token = "0x6000906")]
		[Address(RVA = "0xA26AB0", Offset = "0xA25EB0", VA = "0x10A26AB0")]
		[VisibleToOtherModules]
		internal bool IsValid()
		{
			return default(bool);
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000907")]
		[Address(RVA = "0xA26A10", Offset = "0xA25E10", VA = "0x10A26A10")]
		[VisibleToOtherModules]
		[FreeFunction]
		internal Type GetPlayableType()
		{
			return null;
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000908")]
		[Address(RVA = "0xA26B20", Offset = "0xA25F20", VA = "0x10A26B20")]
		static PlayableHandle()
		{
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x00006828 File Offset: 0x00004A28
		[Token(Token = "0x6000909")]
		[Address(RVA = "0xA26A80", Offset = "0xA25E80", VA = "0x10A26A80")]
		private static bool IsValid_Injected(ref PlayableHandle _unity_self)
		{
			return default(bool);
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600090A")]
		[Address(RVA = "0xA269E0", Offset = "0xA25DE0", VA = "0x10A269E0")]
		private static Type GetPlayableType_Injected(ref PlayableHandle _unity_self)
		{
			return null;
		}

		// Token: 0x040005F1 RID: 1521
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005F1")]
		internal IntPtr m_Handle;

		// Token: 0x040005F2 RID: 1522
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40005F2")]
		internal uint m_Version;

		// Token: 0x040005F3 RID: 1523
		[Token(Token = "0x40005F3")]
		private static readonly PlayableHandle m_Null;
	}
}
