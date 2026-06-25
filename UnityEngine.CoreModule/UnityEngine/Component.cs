using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000B3 RID: 179
	[Token(Token = "0x20000B3")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x114A0", Offset = "0x108A0")]
	[Attribute(Name = "NativeClassAttribute", RVA = "0x114A0", Offset = "0x108A0")]
	public class Component : Object
	{
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700011B")]
		public Transform transform
		{
			[Token(Token = "0x60004F5")]
			[Address(RVA = "0xA8F980", Offset = "0xA8ED80", VA = "0x10A8F980")]
			[FreeFunction]
			get
			{
				return null;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700011C")]
		public GameObject gameObject
		{
			[Token(Token = "0x60004F6")]
			[Address(RVA = "0xA8F8F0", Offset = "0xA8ECF0", VA = "0x10A8F8F0")]
			[FreeFunction]
			get
			{
				return null;
			}
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004F7")]
		[Address(RVA = "0xA8F860", Offset = "0xA8EC60", VA = "0x10A8F860")]
		[Attribute(Name = "TypeInferenceRuleAttribute", RVA = "0x12780", Offset = "0x11B80")]
		public Component GetComponent(Type type)
		{
			return null;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F8")]
		[Address(RVA = "0xA8F770", Offset = "0xA8EB70", VA = "0x10A8F770")]
		[FreeFunction]
		internal void GetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue)
		{
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004F9")]
		[Address(RVA = "0xBDE330", Offset = "0xBDD730", VA = "0x10BDE330")]
		public T GetComponent<T>()
		{
			return null;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00005100 File Offset: 0x00003300
		[Token(Token = "0x60004FA")]
		[Address(RVA = "0x4881A0", Offset = "0x4875A0", VA = "0x104881A0")]
		public bool TryGetComponent<T>(out T component)
		{
			return default(bool);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004FB")]
		[Address(RVA = "0xA8F7A0", Offset = "0xA8EBA0", VA = "0x10A8F7A0")]
		[Attribute(Name = "TypeInferenceRuleAttribute", RVA = "0x12780", Offset = "0x11B80")]
		public Component GetComponentInChildren(Type t, bool includeInactive)
		{
			return null;
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004FC")]
		[Address(RVA = "0xBDE1D0", Offset = "0xBDD5D0", VA = "0x10BDE1D0")]
		[ExcludeFromDocs]
		public T GetComponentInChildren<T>()
		{
			return null;
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004FD")]
		[Address(RVA = "0x4881A0", Offset = "0x4875A0", VA = "0x104881A0")]
		public T[] GetComponentsInChildren<T>(bool includeInactive)
		{
			return null;
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004FE")]
		[Address(RVA = "0x270080", Offset = "0x26F480", VA = "0x10270080")]
		public void GetComponentsInChildren<T>(bool includeInactive, List<T> result)
		{
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004FF")]
		[Address(RVA = "0xBDE3C0", Offset = "0xBDD7C0", VA = "0x10BDE3C0")]
		public T[] GetComponentsInChildren<T>()
		{
			return null;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000500")]
		[Address(RVA = "0x2700C0", Offset = "0x26F4C0", VA = "0x102700C0")]
		public void GetComponentsInChildren<T>(List<T> results)
		{
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000501")]
		[Address(RVA = "0xA8F800", Offset = "0xA8EC00", VA = "0x10A8F800")]
		[Attribute(Name = "TypeInferenceRuleAttribute", RVA = "0x12780", Offset = "0x11B80")]
		public Component GetComponentInParent(Type t)
		{
			return null;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000502")]
		[Address(RVA = "0xBDE280", Offset = "0xBDD680", VA = "0x10BDE280")]
		public T GetComponentInParent<T>()
		{
			return null;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000503")]
		[Address(RVA = "0x4881A0", Offset = "0x4875A0", VA = "0x104881A0")]
		public T[] GetComponentsInParent<T>(bool includeInactive)
		{
			return null;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000504")]
		[Address(RVA = "0x270080", Offset = "0x26F480", VA = "0x10270080")]
		public void GetComponentsInParent<T>(bool includeInactive, List<T> results)
		{
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000505")]
		[Address(RVA = "0xBDE3C0", Offset = "0xBDD7C0", VA = "0x10BDE3C0")]
		public T[] GetComponentsInParent<T>()
		{
			return null;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000506")]
		[Address(RVA = "0xA8F8C0", Offset = "0xA8ECC0", VA = "0x10A8F8C0")]
		[FreeFunction]
		private void GetComponentsForListInternal(Type searchType, object resultList)
		{
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000507")]
		[Address(RVA = "0xA8F8C0", Offset = "0xA8ECC0", VA = "0x10A8F8C0")]
		public void GetComponents(Type type, List<Component> results)
		{
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000508")]
		[Address(RVA = "0x2700F0", Offset = "0x26F4F0", VA = "0x102700F0")]
		public void GetComponents<T>(List<T> results)
		{
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600050A RID: 1290 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700011D")]
		public string tag
		{
			[Token(Token = "0x6000509")]
			[Address(RVA = "0xA8F920", Offset = "0xA8ED20", VA = "0x10A8F920")]
			get
			{
				return null;
			}
			[Token(Token = "0x600050A")]
			[Address(RVA = "0xA8F9B0", Offset = "0xA8EDB0", VA = "0x10A8F9B0")]
			set
			{
			}
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600050B")]
		[Address(RVA = "0xBDE3F0", Offset = "0xBDD7F0", VA = "0x10BDE3F0")]
		public T[] GetComponents<T>()
		{
			return null;
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600050C")]
		[Address(RVA = "0xA8C430", Offset = "0xA8B830", VA = "0x10A8C430")]
		public Component()
		{
		}
	}
}
