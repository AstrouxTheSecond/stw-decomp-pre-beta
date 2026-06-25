using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000BA RID: 186
	[Token(Token = "0x20000BA")]
	[UsedByNativeCode]
	[ExcludeFromPreset]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x13CF0", Offset = "0x130F0")]
	public sealed class GameObject : Object
	{
		// Token: 0x06000519 RID: 1305 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000519")]
		[Address(RVA = "0xA92E50", Offset = "0xA92250", VA = "0x10A92E50")]
		[FreeFunction]
		public static GameObject CreatePrimitive(PrimitiveType type)
		{
			return null;
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600051A")]
		[Address(RVA = "0xBE0B90", Offset = "0xBDFF90", VA = "0x10BE0B90")]
		public T GetComponent<T>()
		{
			return null;
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600051B")]
		[Address(RVA = "0xA92FA0", Offset = "0xA923A0", VA = "0x10A92FA0")]
		[FreeFunction]
		[Attribute(Name = "TypeInferenceRuleAttribute", RVA = "0x13DA0", Offset = "0x131A0")]
		public Component GetComponent(Type type)
		{
			return null;
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600051C")]
		[Address(RVA = "0xA92F10", Offset = "0xA92310", VA = "0x10A92F10")]
		[NativeWritableSelf]
		[FreeFunction]
		internal void GetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue)
		{
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600051D")]
		[Address(RVA = "0xA92F40", Offset = "0xA92340", VA = "0x10A92F40")]
		[FreeFunction]
		[Attribute(Name = "TypeInferenceRuleAttribute", RVA = "0x13F10", Offset = "0x13310")]
		public Component GetComponentInChildren(Type type, bool includeInactive)
		{
			return null;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600051E")]
		[Address(RVA = "0xBDE3C0", Offset = "0xBDD7C0", VA = "0x10BDE3C0")]
		[ExcludeFromDocs]
		public T GetComponentInChildren<T>()
		{
			return null;
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600051F")]
		[Address(RVA = "0xBE0AE0", Offset = "0xBDFEE0", VA = "0x10BE0AE0")]
		public T GetComponentInChildren<T>([Attribute(Name = "DefaultValueAttribute", RVA = "0x6C80", Offset = "0x6080")] bool includeInactive)
		{
			return null;
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000520")]
		[Address(RVA = "0xA92F70", Offset = "0xA92370", VA = "0x10A92F70")]
		[FreeFunction]
		[Attribute(Name = "TypeInferenceRuleAttribute", RVA = "0x13F90", Offset = "0x13390")]
		public Component GetComponentInParent(Type type)
		{
			return null;
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000521")]
		[Address(RVA = "0xA92FD0", Offset = "0xA923D0", VA = "0x10A92FD0")]
		[FreeFunction]
		private Array GetComponentsInternal(Type type, bool useSearchTypeAsArrayReturnType, bool recursive, bool includeInactive, bool reverse, object resultList)
		{
			return null;
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000522")]
		[Address(RVA = "0xBE0DA0", Offset = "0xBE01A0", VA = "0x10BE0DA0")]
		public T[] GetComponents<T>()
		{
			return null;
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000523")]
		[Address(RVA = "0x270870", Offset = "0x26FC70", VA = "0x10270870")]
		public void GetComponents<T>(List<T> results)
		{
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000524")]
		[Address(RVA = "0xBE0C20", Offset = "0xBE0020", VA = "0x10BE0C20")]
		public T[] GetComponentsInChildren<T>(bool includeInactive)
		{
			return null;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000525")]
		[Address(RVA = "0x270770", Offset = "0x26FB70", VA = "0x10270770")]
		public void GetComponentsInChildren<T>(bool includeInactive, List<T> results)
		{
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000526")]
		[Address(RVA = "0xBDE3C0", Offset = "0xBDD7C0", VA = "0x10BDE3C0")]
		public T[] GetComponentsInChildren<T>()
		{
			return null;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000527")]
		[Address(RVA = "0x2707F0", Offset = "0x26FBF0", VA = "0x102707F0")]
		public void GetComponentsInParent<T>(bool includeInactive, List<T> results)
		{
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000528")]
		[Address(RVA = "0xBE0CE0", Offset = "0xBE00E0", VA = "0x10BE0CE0")]
		public T[] GetComponentsInParent<T>(bool includeInactive)
		{
			return null;
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00005130 File Offset: 0x00003330
		[Token(Token = "0x6000529")]
		[Address(RVA = "0x4897E0", Offset = "0x488BE0", VA = "0x104897E0")]
		public bool TryGetComponent<T>(out T component)
		{
			return default(bool);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600052A")]
		[Address(RVA = "0xA930E0", Offset = "0xA924E0", VA = "0x10A930E0")]
		[NativeWritableSelf]
		[FreeFunction]
		internal void TryGetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue)
		{
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600052B")]
		[Address(RVA = "0xA92E80", Offset = "0xA92280", VA = "0x10A92E80")]
		public static GameObject FindWithTag(string tag)
		{
			return null;
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600052C")]
		[Address(RVA = "0xA93040", Offset = "0xA92440", VA = "0x10A93040")]
		public void SendMessage(string methodName, SendMessageOptions options)
		{
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600052D")]
		[Address(RVA = "0xA92E20", Offset = "0xA92220", VA = "0x10A92E20")]
		[FreeFunction]
		private Component Internal_AddComponentWithType(Type componentType)
		{
			return null;
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600052E")]
		[Address(RVA = "0xA92E20", Offset = "0xA92220", VA = "0x10A92E20")]
		[Attribute(Name = "TypeInferenceRuleAttribute", RVA = "0x12780", Offset = "0x11B80")]
		public Component AddComponent(Type componentType)
		{
			return null;
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600052F")]
		[Address(RVA = "0xBE0A10", Offset = "0xBDFE10", VA = "0x10BE0A10")]
		public T AddComponent<T>() where T : Component
		{
			return null;
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000120")]
		public Transform transform
		{
			[Token(Token = "0x6000530")]
			[Address(RVA = "0xA93410", Offset = "0xA92810", VA = "0x10A93410")]
			[FreeFunction]
			get
			{
				return null;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x00005148 File Offset: 0x00003348
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000121")]
		public int layer
		{
			[Token(Token = "0x6000531")]
			[Address(RVA = "0xA93340", Offset = "0xA92740", VA = "0x10A93340")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000532")]
			[Address(RVA = "0xA93440", Offset = "0xA92840", VA = "0x10A93440")]
			set
			{
			}
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000533")]
		[Address(RVA = "0xA930B0", Offset = "0xA924B0", VA = "0x10A930B0")]
		[NativeMethod]
		public void SetActive(bool value)
		{
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x00005160 File Offset: 0x00003360
		[Token(Token = "0x17000122")]
		public bool activeSelf
		{
			[Token(Token = "0x6000534")]
			[Address(RVA = "0xA93310", Offset = "0xA92710", VA = "0x10A93310")]
			[NativeMethod]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x00005178 File Offset: 0x00003378
		[Token(Token = "0x17000123")]
		public bool activeInHierarchy
		{
			[Token(Token = "0x6000535")]
			[Address(RVA = "0xA932E0", Offset = "0xA926E0", VA = "0x10A932E0")]
			[NativeMethod]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000537 RID: 1335 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000124")]
		public string tag
		{
			[Token(Token = "0x6000536")]
			[Address(RVA = "0xA933E0", Offset = "0xA927E0", VA = "0x10A933E0")]
			[FreeFunction]
			get
			{
				return null;
			}
			[Token(Token = "0x6000537")]
			[Address(RVA = "0xA93470", Offset = "0xA92870", VA = "0x10A93470")]
			[FreeFunction]
			set
			{
			}
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000538")]
		[Address(RVA = "0xA92E80", Offset = "0xA92280", VA = "0x10A92E80")]
		[FreeFunction]
		public static GameObject FindGameObjectWithTag(string tag)
		{
			return null;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000539")]
		[Address(RVA = "0xA92EB0", Offset = "0xA922B0", VA = "0x10A92EB0")]
		[FreeFunction]
		public static GameObject[] FindGameObjectsWithTag(string tag)
		{
			return null;
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600053A")]
		[Address(RVA = "0xA93070", Offset = "0xA92470", VA = "0x10A93070")]
		[FreeFunction]
		public void SendMessage(string methodName, [Attribute(Name = "DefaultValueAttribute", RVA = "0x14480", Offset = "0x13880")] object value, [Attribute(Name = "DefaultValueAttribute", RVA = "0x14500", Offset = "0x13900")] SendMessageOptions options)
		{
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600053B")]
		[Address(RVA = "0xA93260", Offset = "0xA92660", VA = "0x10A93260")]
		public GameObject(string name)
		{
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600053C")]
		[Address(RVA = "0xA931F0", Offset = "0xA925F0", VA = "0x10A931F0")]
		public GameObject()
		{
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600053D")]
		[Address(RVA = "0xA93110", Offset = "0xA92510", VA = "0x10A93110")]
		public GameObject(string name, params Type[] components)
		{
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600053E")]
		[Address(RVA = "0xA93010", Offset = "0xA92410", VA = "0x10A93010")]
		[FreeFunction]
		private static void Internal_CreateGameObject([Writable] GameObject self, string name)
		{
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600053F")]
		[Address(RVA = "0xA92EE0", Offset = "0xA922E0", VA = "0x10A92EE0")]
		[FreeFunction]
		public static GameObject Find(string name)
		{
			return null;
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x00005190 File Offset: 0x00003390
		[Token(Token = "0x17000125")]
		public Scene scene
		{
			[Token(Token = "0x6000540")]
			[Address(RVA = "0xA933A0", Offset = "0xA927A0", VA = "0x10A933A0")]
			[FreeFunction]
			get
			{
				return default(Scene);
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000126")]
		public GameObject gameObject
		{
			[Token(Token = "0x6000541")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000542")]
		[Address(RVA = "0xA93370", Offset = "0xA92770", VA = "0x10A93370")]
		private void get_scene_Injected(out Scene ret)
		{
		}
	}
}
