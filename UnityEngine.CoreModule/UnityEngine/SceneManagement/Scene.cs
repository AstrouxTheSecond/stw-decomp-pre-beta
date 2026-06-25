using System;
using Cpp2IlInjected;

namespace UnityEngine.SceneManagement
{
	// Token: 0x0200013A RID: 314
	[Token(Token = "0x200013A")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x24F90", Offset = "0x24390")]
	[Serializable]
	public struct Scene
	{
		// Token: 0x060007D4 RID: 2004 RVA: 0x00006138 File Offset: 0x00004338
		[Token(Token = "0x60007D4")]
		[Address(RVA = "0xA316E0", Offset = "0xA30AE0", VA = "0x10A316E0")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x25030", Offset = "0x24430")]
		private static bool IsValidInternal(int sceneHandle)
		{
			return default(bool);
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007D5")]
		[Address(RVA = "0xA316B0", Offset = "0xA30AB0", VA = "0x10A316B0")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x25030", Offset = "0x24430")]
		private static string GetPathInternal(int sceneHandle)
		{
			return null;
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007D6")]
		[Address(RVA = "0xA31680", Offset = "0xA30A80", VA = "0x10A31680")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x25030", Offset = "0x24430")]
		private static string GetNameInternal(int sceneHandle)
		{
			return null;
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x00006150 File Offset: 0x00004350
		[Token(Token = "0x60007D7")]
		[Address(RVA = "0xA31650", Offset = "0xA30A50", VA = "0x10A31650")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x25030", Offset = "0x24430")]
		private static int GetBuildIndexInternal(int sceneHandle)
		{
			return 0;
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x00006168 File Offset: 0x00004368
		[Token(Token = "0x17000196")]
		public int handle
		{
			[Token(Token = "0x60007D8")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x00006180 File Offset: 0x00004380
		[Token(Token = "0x60007D9")]
		[Address(RVA = "0xA31710", Offset = "0xA30B10", VA = "0x10A31710")]
		public bool IsValid()
		{
			return default(bool);
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000197")]
		public string path
		{
			[Token(Token = "0x60007DA")]
			[Address(RVA = "0xA317A0", Offset = "0xA30BA0", VA = "0x10A317A0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060007DB RID: 2011 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000198")]
		public string name
		{
			[Token(Token = "0x60007DB")]
			[Address(RVA = "0xA31770", Offset = "0xA30B70", VA = "0x10A31770")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060007DC RID: 2012 RVA: 0x00006198 File Offset: 0x00004398
		[Token(Token = "0x17000199")]
		public int buildIndex
		{
			[Token(Token = "0x60007DC")]
			[Address(RVA = "0xA31740", Offset = "0xA30B40", VA = "0x10A31740")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x000061B0 File Offset: 0x000043B0
		[Token(Token = "0x60007DD")]
		[Address(RVA = "0x2C3090", Offset = "0x2C2490", VA = "0x102C3090")]
		public static bool operator ==(Scene lhs, Scene rhs)
		{
			return default(bool);
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x000061C8 File Offset: 0x000043C8
		[Token(Token = "0x60007DE")]
		[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x000061E0 File Offset: 0x000043E0
		[Token(Token = "0x60007DF")]
		[Address(RVA = "0xA315E0", Offset = "0xA309E0", VA = "0x10A315E0", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x0400046C RID: 1132
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400046C")]
		[SerializeField]
		private int m_Handle;
	}
}
