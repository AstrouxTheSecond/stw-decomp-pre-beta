using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	// Token: 0x0200045F RID: 1119
	[Token(Token = "0x200045F")]
	internal class ChannelData
	{
		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x060023A2 RID: 9122 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004D3")]
		internal ArrayList ServerProviders
		{
			[Token(Token = "0x60023A2")]
			[Address(RVA = "0x68DE00", Offset = "0x68D200", VA = "0x1068DE00")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x060023A3 RID: 9123 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004D4")]
		public ArrayList ClientProviders
		{
			[Token(Token = "0x60023A3")]
			[Address(RVA = "0x68DD60", Offset = "0x68D160", VA = "0x1068DD60")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x060023A4 RID: 9124 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004D5")]
		public Hashtable CustomProperties
		{
			[Token(Token = "0x60023A4")]
			[Address(RVA = "0x68DDB0", Offset = "0x68D1B0", VA = "0x1068DDB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060023A5 RID: 9125 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023A5")]
		[Address(RVA = "0x68D610", Offset = "0x68CA10", VA = "0x1068D610")]
		public void CopyFrom(ChannelData other)
		{
		}

		// Token: 0x060023A6 RID: 9126 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023A6")]
		[Address(RVA = "0x68DCE0", Offset = "0x68D0E0", VA = "0x1068DCE0")]
		public ChannelData()
		{
		}

		// Token: 0x04001522 RID: 5410
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001522")]
		internal string Ref;

		// Token: 0x04001523 RID: 5411
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001523")]
		internal string Type;

		// Token: 0x04001524 RID: 5412
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001524")]
		internal string Id;

		// Token: 0x04001525 RID: 5413
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001525")]
		internal string DelayLoadAsClientChannel;

		// Token: 0x04001526 RID: 5414
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001526")]
		private ArrayList _serverProviders;

		// Token: 0x04001527 RID: 5415
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001527")]
		private ArrayList _clientProviders;

		// Token: 0x04001528 RID: 5416
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001528")]
		private Hashtable _customProperties;
	}
}
