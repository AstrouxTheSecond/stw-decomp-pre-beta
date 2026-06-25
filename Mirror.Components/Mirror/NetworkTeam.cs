using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x0200000C RID: 12
	[Token(Token = "0x200000C")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4C6B0", Offset = "0x4BAB0")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x4C6B0", Offset = "0x4BAB0")]
	public class NetworkTeam : NetworkBehaviour
	{
		// Token: 0x0600002D RID: 45 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002D")]
		[Address(RVA = "0x3019D0", Offset = "0x300DD0", VA = "0x103019D0")]
		public NetworkTeam()
		{
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void MirrorProcessed()
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000020FA File Offset: 0x000002FA
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000002")]
		public string NetworkteamId
		{
			[Token(Token = "0x600002F")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000030")]
			[Address(RVA = "0x301AC0", Offset = "0x300EC0", VA = "0x10301AC0")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002100 File Offset: 0x00000300
		// (set) Token: 0x06000032 RID: 50 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000003")]
		public bool NetworkforceShown
		{
			[Token(Token = "0x6000031")]
			[Address(RVA = "0x301A20", Offset = "0x300E20", VA = "0x10301A20")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000032")]
			[Address(RVA = "0x301A30", Offset = "0x300E30", VA = "0x10301A30")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x301940", Offset = "0x300D40", VA = "0x10301940", Slot = "6")]
		public override void SerializeSyncVars(NetworkWriter writer, bool forceAll)
		{
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000034")]
		[Address(RVA = "0x3018A0", Offset = "0x300CA0", VA = "0x103018A0", Slot = "7")]
		public override void DeserializeSyncVars(NetworkReader reader, bool initialState)
		{
		}

		// Token: 0x0400001F RID: 31
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400001F")]
		[SyncVar]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4C7A0", Offset = "0x4BBA0")]
		public string teamId;

		// Token: 0x04000020 RID: 32
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000020")]
		[SyncVar]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4C840", Offset = "0x4BC40")]
		public bool forceShown;
	}
}
