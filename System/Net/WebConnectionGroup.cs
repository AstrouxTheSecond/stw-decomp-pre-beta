using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001E2 RID: 482
	[Token(Token = "0x20001E2")]
	internal class WebConnectionGroup
	{
		// Token: 0x06000B31 RID: 2865 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B31")]
		[Address(RVA = "0x54C9E0", Offset = "0x54BDE0", VA = "0x1054C9E0")]
		public WebConnectionGroup(ServicePoint sPoint, string name)
		{
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000B32 RID: 2866 RVA: 0x00002053 File Offset: 0x00000253
		// (remove) Token: 0x06000B33 RID: 2867 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x14000001")]
		public event EventHandler ConnectionClosed
		{
			[Token(Token = "0x6000B32")]
			[Address(RVA = "0x54CA60", Offset = "0x54BE60", VA = "0x1054CA60")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000B33")]
			[Address(RVA = "0x54CAE0", Offset = "0x54BEE0", VA = "0x1054CAE0")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B34")]
		[Address(RVA = "0x54C140", Offset = "0x54B540", VA = "0x1054C140")]
		public WebConnection GetConnection(HttpWebRequest request, out bool created)
		{
			return null;
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B35")]
		[Address(RVA = "0x54C310", Offset = "0x54B710", VA = "0x1054C310")]
		private static void PrepareSharingNtlm(WebConnection cnc, HttpWebRequest request)
		{
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B36")]
		[Address(RVA = "0x54BFA0", Offset = "0x54B3A0", VA = "0x1054BFA0")]
		private WebConnectionGroup.ConnectionState FindIdleConnection()
		{
			return null;
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B37")]
		[Address(RVA = "0x54BE70", Offset = "0x54B270", VA = "0x1054BE70")]
		private WebConnection CreateOrReuseConnection(HttpWebRequest request, out bool created)
		{
			return null;
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000B38 RID: 2872 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700022C")]
		public string Name
		{
			[Token(Token = "0x6000B38")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700022D")]
		internal Queue Queue
		{
			[Token(Token = "0x6000B39")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x00005FA0 File Offset: 0x000041A0
		[Token(Token = "0x6000B3A")]
		[Address(RVA = "0x54C570", Offset = "0x54B970", VA = "0x1054C570")]
		internal bool TryRecycle(TimeSpan maxIdleTime, ref DateTime idleSince)
		{
			return default(bool);
		}

		// Token: 0x040007B8 RID: 1976
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40007B8")]
		private ServicePoint sPoint;

		// Token: 0x040007B9 RID: 1977
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40007B9")]
		private string name;

		// Token: 0x040007BA RID: 1978
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007BA")]
		private LinkedList<WebConnectionGroup.ConnectionState> connections;

		// Token: 0x040007BB RID: 1979
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40007BB")]
		private Queue queue;

		// Token: 0x040007BC RID: 1980
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007BC")]
		private bool closing;

		// Token: 0x040007BD RID: 1981
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40007BD")]
		[CompilerGenerated]
		private EventHandler ConnectionClosed;

		// Token: 0x020001E3 RID: 483
		[Token(Token = "0x20001E3")]
		private class ConnectionState : IWebConnectionState
		{
			// Token: 0x1700022E RID: 558
			// (get) Token: 0x06000B3B RID: 2875 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x06000B3C RID: 2876 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x1700022E")]
			public WebConnection Connection
			{
				[Token(Token = "0x6000B3B")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				[CompilerGenerated]
				get
				{
					return null;
				}
				[Token(Token = "0x6000B3C")]
				[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
				[CompilerGenerated]
				private set
				{
				}
			}

			// Token: 0x1700022F RID: 559
			// (get) Token: 0x06000B3D RID: 2877 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x06000B3E RID: 2878 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x1700022F")]
			public WebConnectionGroup Group
			{
				[Token(Token = "0x6000B3D")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[CompilerGenerated]
				get
				{
					return null;
				}
				[Token(Token = "0x6000B3E")]
				[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
				[CompilerGenerated]
				private set
				{
				}
			}

			// Token: 0x17000230 RID: 560
			// (get) Token: 0x06000B3F RID: 2879 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000230")]
			public ServicePoint ServicePoint
			{
				[Token(Token = "0x6000B3F")]
				[Address(RVA = "0x2AC150", Offset = "0x2AB550", VA = "0x102AC150", Slot = "7")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000231 RID: 561
			// (get) Token: 0x06000B40 RID: 2880 RVA: 0x00005FB8 File Offset: 0x000041B8
			[Token(Token = "0x17000231")]
			public bool Busy
			{
				[Token(Token = "0x6000B40")]
				[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0", Slot = "8")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x17000232 RID: 562
			// (get) Token: 0x06000B41 RID: 2881 RVA: 0x00005FD0 File Offset: 0x000041D0
			[Token(Token = "0x17000232")]
			public DateTime IdleSince
			{
				[Token(Token = "0x6000B41")]
				[Address(RVA = "0x546610", Offset = "0x545A10", VA = "0x10546610", Slot = "9")]
				get
				{
					return default(DateTime);
				}
			}

			// Token: 0x06000B42 RID: 2882 RVA: 0x00005FE8 File Offset: 0x000041E8
			[Token(Token = "0x6000B42")]
			[Address(RVA = "0x5462C0", Offset = "0x5456C0", VA = "0x105462C0", Slot = "5")]
			public bool TrySetBusy()
			{
				return default(bool);
			}

			// Token: 0x06000B43 RID: 2883 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B43")]
			[Address(RVA = "0x5461B0", Offset = "0x5455B0", VA = "0x105461B0", Slot = "6")]
			public void SetIdle()
			{
			}

			// Token: 0x06000B44 RID: 2884 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B44")]
			[Address(RVA = "0x546440", Offset = "0x545840", VA = "0x10546440")]
			public ConnectionState(WebConnectionGroup group)
			{
			}

			// Token: 0x040007BE RID: 1982
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40007BE")]
			[CompilerGenerated]
			private WebConnection <Connection>k__BackingField;

			// Token: 0x040007BF RID: 1983
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40007BF")]
			[CompilerGenerated]
			private WebConnectionGroup <Group>k__BackingField;

			// Token: 0x040007C0 RID: 1984
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40007C0")]
			private bool busy;

			// Token: 0x040007C1 RID: 1985
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40007C1")]
			private DateTime idleSince;
		}
	}
}
