using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	[RequiredByNativeCode]
	[RequireComponent(typeof(Transform))]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x10610", Offset = "0xFA10")]
	public class Collider : Component
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000011")]
		public Rigidbody attachedRigidbody
		{
			[Token(Token = "0x6000026")]
			[Address(RVA = "0x1062E30", Offset = "0x1062230", VA = "0x11062E30")]
			[NativeMethod]
			get
			{
				return null;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000027 RID: 39 RVA: 0x0000215C File Offset: 0x0000035C
		[Token(Token = "0x17000012")]
		public Bounds bounds
		{
			[Token(Token = "0x6000027")]
			[Address(RVA = "0x1062E90", Offset = "0x1062290", VA = "0x11062E90")]
			get
			{
				return default(Bounds);
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002174 File Offset: 0x00000374
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x1062D50", Offset = "0x1062150", VA = "0x11062D50")]
		private RaycastHit Raycast(Ray ray, float maxDistance, ref bool hasHit)
		{
			return default(RaycastHit);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x0000218C File Offset: 0x0000038C
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x1062DA0", Offset = "0x10621A0", VA = "0x11062DA0")]
		public bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance)
		{
			return default(bool);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600002A")]
		[Address(RVA = "0x1062E60", Offset = "0x1062260", VA = "0x11062E60")]
		private void get_bounds_Injected(out Bounds ret)
		{
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600002B")]
		[Address(RVA = "0x1062D10", Offset = "0x1062110", VA = "0x11062D10")]
		private void Raycast_Injected(ref Ray ray, float maxDistance, ref bool hasHit, out RaycastHit ret)
		{
		}
	}
}
