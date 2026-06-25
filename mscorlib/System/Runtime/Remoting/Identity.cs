using System;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	// Token: 0x02000459 RID: 1113
	[Token(Token = "0x2000459")]
	internal abstract class Identity
	{
		// Token: 0x06002350 RID: 9040 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002350")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public Identity(string objectUri)
		{
		}

		// Token: 0x06002351 RID: 9041
		[Token(Token = "0x6002351")]
		[Address(Slot = "4")]
		public abstract ObjRef CreateObjRef(Type requestedType);

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06002352 RID: 9042 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002353 RID: 9043 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004C2")]
		public IMessageSink ChannelSink
		{
			[Token(Token = "0x6002352")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002353")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06002354 RID: 9044 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004C3")]
		public IMessageSink EnvoySink
		{
			[Token(Token = "0x6002354")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06002355 RID: 9045 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002356 RID: 9046 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004C4")]
		public string ObjectUri
		{
			[Token(Token = "0x6002355")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002356")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06002357 RID: 9047 RVA: 0x00014A60 File Offset: 0x00012C60
		[Token(Token = "0x170004C5")]
		public bool IsConnected
		{
			[Token(Token = "0x6002357")]
			[Address(RVA = "0x5E7890", Offset = "0x5E6C90", VA = "0x105E7890")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06002358 RID: 9048 RVA: 0x00014A78 File Offset: 0x00012C78
		// (set) Token: 0x06002359 RID: 9049 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004C6")]
		public bool Disposed
		{
			[Token(Token = "0x6002358")]
			[Address(RVA = "0x1F1EE0", Offset = "0x1F12E0", VA = "0x101F1EE0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6002359")]
			[Address(RVA = "0x5DB400", Offset = "0x5DA800", VA = "0x105DB400")]
			set
			{
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x0600235A RID: 9050 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004C7")]
		public DynamicPropertyCollection ClientDynamicProperties
		{
			[Token(Token = "0x600235A")]
			[Address(RVA = "0x5F0140", Offset = "0x5EF540", VA = "0x105F0140")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x0600235B RID: 9051 RVA: 0x00014A90 File Offset: 0x00012C90
		[Token(Token = "0x170004C8")]
		public bool HasServerDynamicSinks
		{
			[Token(Token = "0x600235B")]
			[Address(RVA = "0x5F0190", Offset = "0x5EF590", VA = "0x105F0190")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600235C RID: 9052 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600235C")]
		[Address(RVA = "0x5F00A0", Offset = "0x5EF4A0", VA = "0x105F00A0")]
		public void NotifyClientDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async)
		{
		}

		// Token: 0x0600235D RID: 9053 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600235D")]
		[Address(RVA = "0x5F00F0", Offset = "0x5EF4F0", VA = "0x105F00F0")]
		public void NotifyServerDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async)
		{
		}

		// Token: 0x040014FC RID: 5372
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40014FC")]
		protected string _objectUri;

		// Token: 0x040014FD RID: 5373
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40014FD")]
		protected IMessageSink _channelSink;

		// Token: 0x040014FE RID: 5374
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40014FE")]
		protected IMessageSink _envoySink;

		// Token: 0x040014FF RID: 5375
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40014FF")]
		private DynamicPropertyCollection _clientDynamicProperties;

		// Token: 0x04001500 RID: 5376
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001500")]
		private DynamicPropertyCollection _serverDynamicProperties;

		// Token: 0x04001501 RID: 5377
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001501")]
		protected ObjRef _objRef;

		// Token: 0x04001502 RID: 5378
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001502")]
		private bool _disposed;
	}
}
