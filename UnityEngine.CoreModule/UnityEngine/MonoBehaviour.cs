using System;
using System.Collections;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000BD RID: 189
	[Token(Token = "0x20000BD")]
	[ExtensionOfNativeClass]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x16B20", Offset = "0x15F20")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x16B20", Offset = "0x15F20")]
	public class MonoBehaviour : Behaviour
	{
		// Token: 0x0600054C RID: 1356 RVA: 0x00005220 File Offset: 0x00003420
		[Token(Token = "0x600054C")]
		[Address(RVA = "0xA23A40", Offset = "0xA22E40", VA = "0x10A23A40")]
		public bool IsInvoking()
		{
			return default(bool);
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600054D")]
		[Address(RVA = "0xA239E0", Offset = "0xA22DE0", VA = "0x10A239E0")]
		public void CancelInvoke()
		{
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600054E")]
		[Address(RVA = "0xA23B70", Offset = "0xA22F70", VA = "0x10A23B70")]
		public void Invoke(string methodName, float time)
		{
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600054F")]
		[Address(RVA = "0xA23AC0", Offset = "0xA22EC0", VA = "0x10A23AC0")]
		public void InvokeRepeating(string methodName, float time, float repeatRate)
		{
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000550")]
		[Address(RVA = "0xA239B0", Offset = "0xA22DB0", VA = "0x10A239B0")]
		public void CancelInvoke(string methodName)
		{
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00005238 File Offset: 0x00003438
		[Token(Token = "0x6000551")]
		[Address(RVA = "0xA23BB0", Offset = "0xA22FB0", VA = "0x10A23BB0")]
		public bool IsInvoking(string methodName)
		{
			return default(bool);
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000552")]
		[Address(RVA = "0xA23D40", Offset = "0xA23140", VA = "0x10A23D40")]
		[ExcludeFromDocs]
		public Coroutine StartCoroutine(string methodName)
		{
			return null;
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000553")]
		[Address(RVA = "0xA23E20", Offset = "0xA23220", VA = "0x10A23E20")]
		public Coroutine StartCoroutine(string methodName, [Attribute(Name = "DefaultValueAttribute", RVA = "0x14480", Offset = "0x13880")] object value)
		{
			return null;
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000554")]
		[Address(RVA = "0xA23C70", Offset = "0xA23070", VA = "0x10A23C70")]
		public Coroutine StartCoroutine(IEnumerator routine)
		{
			return null;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000555")]
		[Address(RVA = "0xA23C70", Offset = "0xA23070", VA = "0x10A23C70")]
		[Obsolete]
		public Coroutine StartCoroutine_Auto(IEnumerator routine)
		{
			return null;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000556")]
		[Address(RVA = "0xA23F90", Offset = "0xA23390", VA = "0x10A23F90")]
		public void StopCoroutine(IEnumerator routine)
		{
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000557")]
		[Address(RVA = "0xA24090", Offset = "0xA23490", VA = "0x10A24090")]
		public void StopCoroutine(Coroutine routine)
		{
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000558")]
		[Address(RVA = "0xA24060", Offset = "0xA23460", VA = "0x10A24060")]
		public void StopCoroutine(string methodName)
		{
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000559")]
		[Address(RVA = "0xA23F00", Offset = "0xA23300", VA = "0x10A23F00")]
		public void StopAllCoroutines()
		{
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x00005250 File Offset: 0x00003450
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000128")]
		public bool useGUILayout
		{
			[Token(Token = "0x600055A")]
			[Address(RVA = "0xA24170", Offset = "0xA23570", VA = "0x10A24170")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600055B")]
			[Address(RVA = "0xA241F0", Offset = "0xA235F0", VA = "0x10A241F0")]
			set
			{
			}
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600055C")]
		[Address(RVA = "0xA241A0", Offset = "0xA235A0", VA = "0x10A241A0")]
		public static void print(object message)
		{
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600055D")]
		[Address(RVA = "0xA239E0", Offset = "0xA22DE0", VA = "0x10A239E0")]
		[FreeFunction]
		private static void Internal_CancelInvokeAll(MonoBehaviour self)
		{
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00005268 File Offset: 0x00003468
		[Token(Token = "0x600055E")]
		[Address(RVA = "0xA23A40", Offset = "0xA22E40", VA = "0x10A23A40")]
		[FreeFunction]
		private static bool Internal_IsInvokingAll(MonoBehaviour self)
		{
			return default(bool);
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600055F")]
		[Address(RVA = "0xA23A70", Offset = "0xA22E70", VA = "0x10A23A70")]
		[FreeFunction]
		private static void InvokeDelayed(MonoBehaviour self, string methodName, float time, float repeatRate)
		{
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000560")]
		[Address(RVA = "0xA239B0", Offset = "0xA22DB0", VA = "0x10A239B0")]
		[FreeFunction]
		private static void CancelInvoke(MonoBehaviour self, string methodName)
		{
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00005280 File Offset: 0x00003480
		[Token(Token = "0x6000561")]
		[Address(RVA = "0xA23BB0", Offset = "0xA22FB0", VA = "0x10A23BB0")]
		[FreeFunction]
		private static bool IsInvoking(MonoBehaviour self, string methodName)
		{
			return default(bool);
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x00005298 File Offset: 0x00003498
		[Token(Token = "0x6000562")]
		[Address(RVA = "0xA23BE0", Offset = "0xA22FE0", VA = "0x10A23BE0")]
		[FreeFunction]
		private static bool IsObjectMonoBehaviour(Object obj)
		{
			return default(bool);
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000563")]
		[Address(RVA = "0xA23C40", Offset = "0xA23040", VA = "0x10A23C40")]
		private Coroutine StartCoroutineManaged(string methodName, object value)
		{
			return null;
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000564")]
		[Address(RVA = "0xA23C10", Offset = "0xA23010", VA = "0x10A23C10")]
		private Coroutine StartCoroutineManaged2(IEnumerator enumerator)
		{
			return null;
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000565")]
		[Address(RVA = "0xA23F60", Offset = "0xA23360", VA = "0x10A23F60")]
		private void StopCoroutineManaged(Coroutine routine)
		{
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000566")]
		[Address(RVA = "0xA23F30", Offset = "0xA23330", VA = "0x10A23F30")]
		private void StopCoroutineFromEnumeratorManaged(IEnumerator routine)
		{
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000567")]
		[Address(RVA = "0xA23A10", Offset = "0xA22E10", VA = "0x10A23A10")]
		internal string GetScriptClassName()
		{
			return null;
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000568")]
		[Address(RVA = "0xA24160", Offset = "0xA23560", VA = "0x10A24160")]
		public MonoBehaviour()
		{
		}
	}
}
