using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000012 RID: 18
	[Token(Token = "0x2000012")]
	[DisallowMultipleComponent]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x1B4F0", Offset = "0x1A8F0")]
	public abstract class InterestManagement : MonoBehaviour
	{
		// Token: 0x0600001A RID: 26 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x62E070", Offset = "0x62D470", VA = "0x1062E070", Slot = "4")]
		protected virtual void Awake()
		{
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		[ServerCallback]
		public virtual void Reset()
		{
		}

		// Token: 0x0600001C RID: 28
		[Token(Token = "0x600001C")]
		[Address(Slot = "6")]
		public abstract bool OnCheckObserver(NetworkIdentity identity, NetworkConnectionToClient newObserver);

		// Token: 0x0600001D RID: 29
		[Token(Token = "0x600001D")]
		[Address(Slot = "7")]
		public abstract void OnRebuildObservers(NetworkIdentity identity, HashSet<NetworkConnectionToClient> newObservers);

		// Token: 0x0600001E RID: 30 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x62E280", Offset = "0x62D680", VA = "0x1062E280")]
		[ServerCallback]
		protected void RebuildAll()
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x62E3F0", Offset = "0x62D7F0", VA = "0x1062E3F0", Slot = "8")]
		[ServerCallback]
		public virtual void SetHostVisibility(NetworkIdentity identity, bool visible)
		{
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "9")]
		[ServerCallback]
		public virtual void OnSpawned(NetworkIdentity identity)
		{
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "10")]
		[ServerCallback]
		public virtual void OnDestroyed(NetworkIdentity identity)
		{
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		protected InterestManagement()
		{
		}
	}
}
