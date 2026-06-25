using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Calcatz.WorldSpaceCanvasUI
{
	// Token: 0x02000117 RID: 279
	[Token(Token = "0x2000117")]
	[ExecuteInEditMode]
	[RequireComponent(typeof(RectTransform))]
	public class WorldSpaceUIElement : MonoBehaviour
	{
		// Token: 0x06003077 RID: 12407 RVA: 0x00118464 File Offset: 0x00116664
		[Token(Token = "0x6003077")]
		[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
		public WorldSpaceUIElement.ProximityBasedScaler HLIKPMGPGCM()
		{
			return this.m_scaler;
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600309B RID: 12443 RVA: 0x00118C28 File Offset: 0x00116E28
		// (set) Token: 0x06003078 RID: 12408 RVA: 0x00118478 File Offset: 0x00116678
		[Token(Token = "0x17000161")]
		public bool ECKGJPIOCKH
		{
			[Token(Token = "0x600309B")]
			[Address(RVA = "0x29FC10", Offset = "0x29F010", VA = "0x1029FC10")]
			get
			{
				return this.m_DisableIfBehindCamera;
			}
			[Token(Token = "0x6003078")]
			[Address(RVA = "0xCC9080", Offset = "0xCC8480", VA = "0x10CC9080")]
			set
			{
				this.m_DisableIfBehindCamera = value;
			}
		}

		// Token: 0x06003079 RID: 12409 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003079")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void OnValidate()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600307A RID: 12410 RVA: 0x0011848C File Offset: 0x0011668C
		[Token(Token = "0x600307A")]
		[Address(RVA = "0xCC87A0", Offset = "0xCC7BA0", VA = "0x10CC87A0")]
		private void AOGOOHCJHEL()
		{
			if (this.m_AlwaysUpdateUIPosition)
			{
				this.EGFBMBHBIML();
			}
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06003085 RID: 12421 RVA: 0x0011868C File Offset: 0x0011688C
		// (set) Token: 0x0600307B RID: 12411 RVA: 0x001184C0 File Offset: 0x001166C0
		[Token(Token = "0x17000162")]
		public bool LGFLAEBDDLL
		{
			[Token(Token = "0x6003085")]
			[Address(RVA = "0x29FC00", Offset = "0x29F000", VA = "0x1029FC00")]
			get
			{
				return this.m_EnableProximityBasedScaling;
			}
			[Token(Token = "0x600307B")]
			[Address(RVA = "0x29FC80", Offset = "0x29F080", VA = "0x1029FC80")]
			set
			{
				this.m_EnableProximityBasedScaling = value;
			}
		}

		// Token: 0x0600307C RID: 12412 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600307C")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void EMKFLDKIENL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600307D RID: 12413 RVA: 0x001184D4 File Offset: 0x001166D4
		[Token(Token = "0x600307D")]
		[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
		public Transform FLAOFGFPFAI()
		{
			return this.m_WorldSpaceTargetObject;
		}

		// Token: 0x0600307E RID: 12414 RVA: 0x001184E8 File Offset: 0x001166E8
		[Token(Token = "0x600307E")]
		[Address(RVA = "0x29FC70", Offset = "0x29F070", VA = "0x1029FC70")]
		public bool PIKFAJKAEPO()
		{
			return this.m_AlwaysUpdateUIPosition;
		}

		// Token: 0x0600307F RID: 12415 RVA: 0x001184FC File Offset: 0x001166FC
		[Token(Token = "0x600307F")]
		[Address(RVA = "0x29FC10", Offset = "0x29F010", VA = "0x1029FC10")]
		public bool NCPEIKOJJEB()
		{
			return this.m_DisableIfBehindCamera;
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060030B3 RID: 12467 RVA: 0x0011917C File Offset: 0x0011737C
		// (set) Token: 0x06003080 RID: 12416 RVA: 0x00118510 File Offset: 0x00116710
		[Token(Token = "0x17000160")]
		public bool JLEKNDGOPJC
		{
			[Token(Token = "0x60030B3")]
			[Address(RVA = "0x29FC70", Offset = "0x29F070", VA = "0x1029FC70")]
			get
			{
				return this.m_AlwaysUpdateUIPosition;
			}
			[Token(Token = "0x6003080")]
			[Address(RVA = "0x366740", Offset = "0x365B40", VA = "0x10366740")]
			set
			{
				this.m_AlwaysUpdateUIPosition = value;
			}
		}

		// Token: 0x06003081 RID: 12417 RVA: 0x00118524 File Offset: 0x00116724
		[Token(Token = "0x6003081")]
		[Address(RVA = "0xCCA1A0", Offset = "0xCC95A0", VA = "0x10CCA1A0")]
		public WorldSpaceUIElement()
		{
		}

		// Token: 0x06003082 RID: 12418 RVA: 0x00118538 File Offset: 0x00116738
		[Token(Token = "0x6003082")]
		[Address(RVA = "0xCC9A60", Offset = "0xCC8E60", VA = "0x10CC9A60")]
		private void NJAFMKDIMHP()
		{
			Transform transform = base.transform;
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			float z = transform.position.z;
			worldSpaceTargetObject.m_CachedPtr = (IntPtr)z;
			Transform transform2 = base.transform;
			Quaternion rotation = this.AIMJJKFJLDH.m_Camera.transform.rotation;
			Vector3 position = this.AIMJJKFJLDH.m_Camera.transform.position;
			float z2 = base.transform.position.z;
			Vector3 vector;
			float z3 = vector.z;
			float worldSpaceScaleFactor = this.m_scaler.worldSpaceScaleFactor;
			float fieldOfView = this.AIMJJKFJLDH.m_Camera.fieldOfView;
			Transform transform3 = base.transform;
			WorldSpaceUIElement.ProximityBasedScaler scaler = this.m_scaler;
			Vector2 a;
			float z4 = (a * z2).z;
			scaler.nearestDistance = z4;
		}

		// Token: 0x06003083 RID: 12419 RVA: 0x00118610 File Offset: 0x00116810
		[Token(Token = "0x6003083")]
		[Address(RVA = "0xCC8D40", Offset = "0xCC8140", VA = "0x10CC8D40")]
		private void GBKPMBMDKEG()
		{
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			bool flag;
			if (flag)
			{
				string name = base.name;
				Debug.LogWarning("_LIGHTING_ON" + name + "_TimeX");
			}
			this.EGFBMBHBIML();
		}

		// Token: 0x06003084 RID: 12420 RVA: 0x0011864C File Offset: 0x0011684C
		[Token(Token = "0x6003084")]
		[Address(RVA = "0xCC9090", Offset = "0xCC8490", VA = "0x10CC9090")]
		private void JFCFMAJDMKM()
		{
			WorldSpaceCanvasUI canvas = this.AIMJJKFJLDH;
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			float z = this.offset.z;
			bool disableIfBehindCamera = this.m_DisableIfBehindCamera;
			Vector3 vector;
			float z2 = vector.z;
		}

		// Token: 0x06003086 RID: 12422 RVA: 0x001186A0 File Offset: 0x001168A0
		[Token(Token = "0x6003086")]
		[Address(RVA = "0xCC8900", Offset = "0xCC7D00", VA = "0x10CC8900")]
		public void BJFHCDEJPIN(float DINAEPNOOBE, float FBLJHEDAIMD, float LEJBHNIEANJ, float PCKABJBMOMG)
		{
			WorldSpaceUIElement.ProximityBasedScaler scaler4;
			for (;;)
			{
				WorldSpaceUIElement.ProximityBasedScaler scaler = this.m_scaler;
				if (scaler != 0)
				{
					scaler.farthestDistance = DINAEPNOOBE;
					WorldSpaceUIElement.ProximityBasedScaler scaler2 = this.m_scaler;
					if (scaler2 != 0)
					{
						scaler2.nearestDistance = FBLJHEDAIMD;
						WorldSpaceUIElement.ProximityBasedScaler scaler3 = this.m_scaler;
						if (scaler3 != 0)
						{
							scaler3.minScale = LEJBHNIEANJ;
							scaler4 = this.m_scaler;
							if (scaler4 != 0)
							{
								break;
							}
						}
					}
				}
			}
			scaler4.maxScale = PCKABJBMOMG;
		}

		// Token: 0x06003087 RID: 12423 RVA: 0x001186F8 File Offset: 0x001168F8
		[Token(Token = "0x6003087")]
		[Address(RVA = "0xCC8DF0", Offset = "0xCC81F0", VA = "0x10CC8DF0")]
		public Canvas GEMILDIGGLJ()
		{
			Canvas jogghfcjlki = this.JOGGHFCJLKI;
			bool flag;
			if (flag)
			{
				WorldSpaceCanvasUI canvas = this.AIMJJKFJLDH;
				bool flag2;
				if (flag2)
				{
					Canvas component = this.AIMJJKFJLDH.GetComponent<Canvas>();
					this.JOGGHFCJLKI = component;
					return component;
				}
				Canvas componentInParent = base.GetComponentInParent<Canvas>();
				this.JOGGHFCJLKI = componentInParent;
			}
			return this.JOGGHFCJLKI;
		}

		// Token: 0x06003088 RID: 12424 RVA: 0x00118750 File Offset: 0x00116950
		[Token(Token = "0x6003088")]
		[Address(RVA = "0xCC9DC0", Offset = "0xCC91C0", VA = "0x10CC9DC0")]
		private void PCDGKLFLPNG()
		{
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			bool flag;
			if (flag)
			{
				string name = base.name;
				Debug.LogWarning("_Distortion" + name + "_MainTex2");
			}
			this.UpdateUIPosition();
		}

		// Token: 0x06003089 RID: 12425 RVA: 0x0011878C File Offset: 0x0011698C
		[Token(Token = "0x6003089")]
		[Address(RVA = "0x29FC70", Offset = "0x29F070", VA = "0x1029FC70")]
		public bool POINKNPOEIL()
		{
			return this.m_AlwaysUpdateUIPosition;
		}

		// Token: 0x0600308A RID: 12426 RVA: 0x001187A0 File Offset: 0x001169A0
		[Token(Token = "0x600308A")]
		[Address(RVA = "0xCC95B0", Offset = "0xCC89B0", VA = "0x10CC95B0")]
		private void MIGCPAOOJJP()
		{
			Transform transform = base.transform;
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			float z = transform.position.z;
			worldSpaceTargetObject.m_CachedPtr = (IntPtr)z;
			Transform transform2 = base.transform;
			Camera camera = this.AIMJJKFJLDH.m_Camera;
			Quaternion rotation = camera.transform.rotation;
			Vector3 position = this.MJEFPLNOCAG().m_Camera.transform.position;
			float z2 = base.transform.position.z;
			Vector3 vector;
			float z3 = vector.z;
			float worldSpaceScaleFactor = this.m_scaler.worldSpaceScaleFactor;
			float fieldOfView = this.AIMJJKFJLDH.m_Camera.fieldOfView;
			Transform transform3 = base.transform;
			WorldSpaceUIElement.ProximityBasedScaler scaler = this.m_scaler;
			if (scaler.nearestDistance < this)
			{
				float farthestDistance = scaler.farthestDistance;
				float minScale = scaler.minScale;
				if (this < farthestDistance)
				{
				}
			}
			float maxScale = scaler.maxScale;
			Vector2 a;
			float z4 = (a * z2).z;
			camera.m_CachedPtr = (IntPtr)z4;
		}

		// Token: 0x0600308B RID: 12427 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600308B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void BEIJLJJLFFO()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x0600308C RID: 12428 RVA: 0x001188A8 File Offset: 0x00116AA8
		[Token(Token = "0x600308C")]
		[Address(RVA = "0xCC8900", Offset = "0xCC7D00", VA = "0x10CC8900")]
		public void NCOPCIFFBOK(float DINAEPNOOBE, float FBLJHEDAIMD, float LEJBHNIEANJ, float PCKABJBMOMG)
		{
			WorldSpaceUIElement.ProximityBasedScaler scaler4;
			for (;;)
			{
				WorldSpaceUIElement.ProximityBasedScaler scaler = this.m_scaler;
				if (scaler != 0)
				{
					scaler.farthestDistance = DINAEPNOOBE;
					WorldSpaceUIElement.ProximityBasedScaler scaler2 = this.m_scaler;
					if (scaler2 != 0)
					{
						scaler2.nearestDistance = FBLJHEDAIMD;
						WorldSpaceUIElement.ProximityBasedScaler scaler3 = this.m_scaler;
						if (scaler3 != 0)
						{
							scaler3.minScale = LEJBHNIEANJ;
							scaler4 = this.m_scaler;
							if (scaler4 != 0)
							{
								break;
							}
						}
					}
				}
			}
			scaler4.maxScale = PCKABJBMOMG;
		}

		// Token: 0x0600308D RID: 12429 RVA: 0x00118900 File Offset: 0x00116B00
		[Token(Token = "0x600308D")]
		[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
		public Transform NCKCCHJKBID()
		{
			return this.m_WorldSpaceTargetObject;
		}

		// Token: 0x0600308E RID: 12430 RVA: 0x00118914 File Offset: 0x00116B14
		[Token(Token = "0x600308E")]
		[Address(RVA = "0xCC8900", Offset = "0xCC7D00", VA = "0x10CC8900")]
		public void ONOPKIMPEJL(float DINAEPNOOBE, float FBLJHEDAIMD, float LEJBHNIEANJ, float PCKABJBMOMG)
		{
			WorldSpaceUIElement.ProximityBasedScaler scaler4;
			for (;;)
			{
				WorldSpaceUIElement.ProximityBasedScaler scaler = this.m_scaler;
				if (scaler != 0)
				{
					scaler.farthestDistance = DINAEPNOOBE;
					WorldSpaceUIElement.ProximityBasedScaler scaler2 = this.m_scaler;
					if (scaler2 != 0)
					{
						scaler2.nearestDistance = FBLJHEDAIMD;
						WorldSpaceUIElement.ProximityBasedScaler scaler3 = this.m_scaler;
						if (scaler3 != 0)
						{
							scaler3.minScale = LEJBHNIEANJ;
							scaler4 = this.m_scaler;
							if (scaler4 != 0)
							{
								break;
							}
						}
					}
				}
			}
			scaler4.maxScale = PCKABJBMOMG;
		}

		// Token: 0x0600308F RID: 12431 RVA: 0x0011896C File Offset: 0x00116B6C
		[Token(Token = "0x600308F")]
		[Address(RVA = "0xCC8900", Offset = "0xCC7D00", VA = "0x10CC8900")]
		public void GCBFHDGHIOF(float DINAEPNOOBE, float FBLJHEDAIMD, float LEJBHNIEANJ, float PCKABJBMOMG)
		{
			WorldSpaceUIElement.ProximityBasedScaler scaler4;
			for (;;)
			{
				WorldSpaceUIElement.ProximityBasedScaler scaler = this.m_scaler;
				if (scaler != 0)
				{
					scaler.farthestDistance = DINAEPNOOBE;
					WorldSpaceUIElement.ProximityBasedScaler scaler2 = this.m_scaler;
					if (scaler2 != 0)
					{
						scaler2.nearestDistance = FBLJHEDAIMD;
						WorldSpaceUIElement.ProximityBasedScaler scaler3 = this.m_scaler;
						if (scaler3 != 0)
						{
							scaler3.minScale = LEJBHNIEANJ;
							scaler4 = this.m_scaler;
							if (scaler4 != 0)
							{
								break;
							}
						}
					}
				}
			}
			scaler4.maxScale = PCKABJBMOMG;
		}

		// Token: 0x06003090 RID: 12432 RVA: 0x001189C4 File Offset: 0x00116BC4
		[Token(Token = "0x6003090")]
		[Address(RVA = "0xCCA0F0", Offset = "0xCC94F0", VA = "0x10CCA0F0")]
		private void Update()
		{
			if (this.m_AlwaysUpdateUIPosition)
			{
				this.UpdateUIPosition();
			}
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}

		// Token: 0x06003091 RID: 12433 RVA: 0x001189F8 File Offset: 0x00116BF8
		[Token(Token = "0x6003091")]
		[Address(RVA = "0xCC8900", Offset = "0xCC7D00", VA = "0x10CC8900")]
		public void SetScaler(float DINAEPNOOBE, float FBLJHEDAIMD, float LEJBHNIEANJ, float PCKABJBMOMG)
		{
			WorldSpaceUIElement.ProximityBasedScaler scaler4;
			for (;;)
			{
				WorldSpaceUIElement.ProximityBasedScaler scaler = this.m_scaler;
				if (scaler != 0)
				{
					scaler.farthestDistance = DINAEPNOOBE;
					WorldSpaceUIElement.ProximityBasedScaler scaler2 = this.m_scaler;
					if (scaler2 != 0)
					{
						scaler2.nearestDistance = FBLJHEDAIMD;
						WorldSpaceUIElement.ProximityBasedScaler scaler3 = this.m_scaler;
						if (scaler3 != 0)
						{
							scaler3.minScale = LEJBHNIEANJ;
							scaler4 = this.m_scaler;
							if (scaler4 != 0)
							{
								break;
							}
						}
					}
				}
			}
			scaler4.maxScale = PCKABJBMOMG;
		}

		// Token: 0x06003092 RID: 12434 RVA: 0x00118A50 File Offset: 0x00116C50
		[Token(Token = "0x6003092")]
		[Address(RVA = "0xCC9500", Offset = "0xCC8900", VA = "0x10CC9500")]
		private void MCJKLLFPKJE()
		{
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			bool flag;
			if (flag)
			{
				string name = base.name;
				Debug.LogWarning("No waypoints have been assigned to 'MovingPlatform'!" + name + "g");
			}
			this.EGFBMBHBIML();
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060030A6 RID: 12454 RVA: 0x00118EB0 File Offset: 0x001170B0
		// (set) Token: 0x06003093 RID: 12435 RVA: 0x00118A8C File Offset: 0x00116C8C
		[Token(Token = "0x1700015F")]
		public Transform PEBMDJCLFLP
		{
			[Token(Token = "0x60030A6")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return this.m_WorldSpaceTargetObject;
			}
			[Token(Token = "0x6003093")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
				this.m_WorldSpaceTargetObject = value;
			}
		}

		// Token: 0x06003094 RID: 12436 RVA: 0x00118AA0 File Offset: 0x00116CA0
		[Token(Token = "0x6003094")]
		[Address(RVA = "0x29FC70", Offset = "0x29F070", VA = "0x1029FC70")]
		public bool ELIBLPDPLHC()
		{
			return this.m_AlwaysUpdateUIPosition;
		}

		// Token: 0x06003095 RID: 12437 RVA: 0x00118AB4 File Offset: 0x00116CB4
		[Token(Token = "0x6003095")]
		[Address(RVA = "0xCC9370", Offset = "0xCC8770", VA = "0x10CC9370")]
		private void LBCJJLBBILI()
		{
			if (this.m_AlwaysUpdateUIPosition)
			{
				this.EGFBMBHBIML();
			}
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}

		// Token: 0x06003096 RID: 12438 RVA: 0x00118AE8 File Offset: 0x00116CE8
		[Token(Token = "0x6003096")]
		[Address(RVA = "0x29FC80", Offset = "0x29F080", VA = "0x1029FC80")]
		public void PLKOONJNJIJ(bool JEHJNPJOLCO)
		{
			this.m_EnableProximityBasedScaling = JEHJNPJOLCO;
		}

		// Token: 0x06003097 RID: 12439 RVA: 0x00118AFC File Offset: 0x00116CFC
		[Token(Token = "0x6003097")]
		[Address(RVA = "0xCC8F80", Offset = "0xCC8380", VA = "0x10CC8F80")]
		private void HLCPBEFLCFJ()
		{
			WorldSpaceCanvasUI canvas = this.AIMJJKFJLDH;
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			float z = this.offset.z;
			bool disableIfBehindCamera = this.m_DisableIfBehindCamera;
			Vector3 vector;
			float z2 = vector.z;
		}

		// Token: 0x06003098 RID: 12440 RVA: 0x00118B3C File Offset: 0x00116D3C
		[Token(Token = "0x6003098")]
		[Address(RVA = "0xCC8900", Offset = "0xCC7D00", VA = "0x10CC8900")]
		public void LDEKDFNBMII(float DINAEPNOOBE, float FBLJHEDAIMD, float LEJBHNIEANJ, float PCKABJBMOMG)
		{
			WorldSpaceUIElement.ProximityBasedScaler scaler4;
			for (;;)
			{
				WorldSpaceUIElement.ProximityBasedScaler scaler = this.m_scaler;
				if (scaler != 0)
				{
					scaler.farthestDistance = DINAEPNOOBE;
					WorldSpaceUIElement.ProximityBasedScaler scaler2 = this.m_scaler;
					if (scaler2 != 0)
					{
						scaler2.nearestDistance = FBLJHEDAIMD;
						WorldSpaceUIElement.ProximityBasedScaler scaler3 = this.m_scaler;
						if (scaler3 != 0)
						{
							scaler3.minScale = LEJBHNIEANJ;
							scaler4 = this.m_scaler;
							if (scaler4 != 0)
							{
								break;
							}
						}
					}
				}
			}
			scaler4.maxScale = PCKABJBMOMG;
		}

		// Token: 0x06003099 RID: 12441 RVA: 0x00118B94 File Offset: 0x00116D94
		[Token(Token = "0x6003099")]
		[Address(RVA = "0xCC8ED0", Offset = "0xCC82D0", VA = "0x10CC8ED0")]
		private void GHAFCICCBDI()
		{
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			bool flag;
			if (flag)
			{
				string name = base.name;
				Debug.LogWarning("_Unlit" + name + "_SWS_RENDERTEX_POS");
			}
			this.EGFBMBHBIML();
		}

		// Token: 0x0600309A RID: 12442 RVA: 0x00118BD0 File Offset: 0x00116DD0
		[Token(Token = "0x600309A")]
		[Address(RVA = "0xCC8900", Offset = "0xCC7D00", VA = "0x10CC8900")]
		public void FIKKEEGDKLK(float DINAEPNOOBE, float FBLJHEDAIMD, float LEJBHNIEANJ, float PCKABJBMOMG)
		{
			WorldSpaceUIElement.ProximityBasedScaler scaler4;
			for (;;)
			{
				WorldSpaceUIElement.ProximityBasedScaler scaler = this.m_scaler;
				if (scaler != 0)
				{
					scaler.farthestDistance = DINAEPNOOBE;
					WorldSpaceUIElement.ProximityBasedScaler scaler2 = this.m_scaler;
					if (scaler2 != 0)
					{
						scaler2.nearestDistance = FBLJHEDAIMD;
						WorldSpaceUIElement.ProximityBasedScaler scaler3 = this.m_scaler;
						if (scaler3 != 0)
						{
							scaler3.minScale = LEJBHNIEANJ;
							scaler4 = this.m_scaler;
							if (scaler4 != 0)
							{
								break;
							}
						}
					}
				}
			}
			scaler4.maxScale = PCKABJBMOMG;
		}

		// Token: 0x0600309C RID: 12444 RVA: 0x00118C3C File Offset: 0x00116E3C
		[Token(Token = "0x600309C")]
		[Address(RVA = "0x29FC00", Offset = "0x29F000", VA = "0x1029FC00")]
		public bool LODBIAADHKM()
		{
			return this.m_EnableProximityBasedScaling;
		}

		// Token: 0x0600309D RID: 12445 RVA: 0x00118C50 File Offset: 0x00116E50
		[Token(Token = "0x600309D")]
		[Address(RVA = "0xCC8C90", Offset = "0xCC8090", VA = "0x10CC8C90")]
		private void FFCBLLCCPLP()
		{
			if (this.m_AlwaysUpdateUIPosition)
			{
				this.EGFBMBHBIML();
			}
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			bool flag;
			if (flag)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}

		// Token: 0x0600309E RID: 12446 RVA: 0x00118C84 File Offset: 0x00116E84
		[Token(Token = "0x600309E")]
		[Address(RVA = "0xCC9190", Offset = "0xCC8590", VA = "0x10CC9190")]
		public Canvas KEOBLEIMMIA()
		{
			Canvas jogghfcjlki = this.JOGGHFCJLKI;
			bool flag;
			if (flag)
			{
				WorldSpaceCanvasUI canvas = this.AIMJJKFJLDH;
				bool flag2;
				if (flag2)
				{
					Canvas component = this.MJEFPLNOCAG().GetComponent<Canvas>();
					this.JOGGHFCJLKI = component;
					return component;
				}
				Canvas componentInParent = base.GetComponentInParent<Canvas>();
				this.JOGGHFCJLKI = componentInParent;
			}
			return this.JOGGHFCJLKI;
		}

		// Token: 0x0600309F RID: 12447 RVA: 0x00118CDC File Offset: 0x00116EDC
		[Token(Token = "0x600309F")]
		[Address(RVA = "0xCC8900", Offset = "0xCC7D00", VA = "0x10CC8900")]
		public void DIMIEIPBDJG(float DINAEPNOOBE, float FBLJHEDAIMD, float LEJBHNIEANJ, float PCKABJBMOMG)
		{
			WorldSpaceUIElement.ProximityBasedScaler scaler4;
			for (;;)
			{
				WorldSpaceUIElement.ProximityBasedScaler scaler = this.m_scaler;
				if (scaler != 0)
				{
					scaler.farthestDistance = DINAEPNOOBE;
					WorldSpaceUIElement.ProximityBasedScaler scaler2 = this.m_scaler;
					if (scaler2 != 0)
					{
						scaler2.nearestDistance = FBLJHEDAIMD;
						WorldSpaceUIElement.ProximityBasedScaler scaler3 = this.m_scaler;
						if (scaler3 != 0)
						{
							scaler3.minScale = LEJBHNIEANJ;
							scaler4 = this.m_scaler;
							if (scaler4 != 0)
							{
								break;
							}
						}
					}
				}
			}
			scaler4.maxScale = PCKABJBMOMG;
		}

		// Token: 0x060030A0 RID: 12448 RVA: 0x00118D34 File Offset: 0x00116F34
		[Token(Token = "0x60030A0")]
		[Address(RVA = "0x366740", Offset = "0x365B40", VA = "0x10366740")]
		public void ALBKPEJECIF(bool JEHJNPJOLCO)
		{
			this.m_AlwaysUpdateUIPosition = JEHJNPJOLCO;
		}

		// Token: 0x060030A1 RID: 12449 RVA: 0x00118D48 File Offset: 0x00116F48
		[Token(Token = "0x60030A1")]
		[Address(RVA = "0xCC9270", Offset = "0xCC8670", VA = "0x10CC9270")]
		private void KHDPBCHFLDP()
		{
			WorldSpaceCanvasUI canvas = this.AIMJJKFJLDH;
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			float z = this.offset.z;
			bool disableIfBehindCamera = this.m_DisableIfBehindCamera;
			Vector3 vector;
			float z2 = vector.z;
		}

		// Token: 0x060030A2 RID: 12450 RVA: 0x00118D88 File Offset: 0x00116F88
		[Token(Token = "0x60030A2")]
		[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
		public void NOALPJKCFOK(Transform JEHJNPJOLCO)
		{
			this.m_WorldSpaceTargetObject = JEHJNPJOLCO;
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060030A3 RID: 12451 RVA: 0x00118D9C File Offset: 0x00116F9C
		[Token(Token = "0x17000163")]
		public WorldSpaceUIElement.ProximityBasedScaler FLCDOCKOLAG
		{
			[Token(Token = "0x60030A3")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return this.m_scaler;
			}
		}

		// Token: 0x060030A4 RID: 12452 RVA: 0x00118DB0 File Offset: 0x00116FB0
		[Token(Token = "0x60030A4")]
		[Address(RVA = "0xCC9E70", Offset = "0xCC9270", VA = "0x10CC9E70")]
		public void UpdateUIPosition()
		{
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			bool flag;
			if (flag)
			{
				WorldSpaceCanvasUI canvas = this.AIMJJKFJLDH;
				bool flag2;
				if (flag2)
				{
					Canvas jogghfcjlki = this.JOGGHFCJLKI;
					bool flag3;
					if (flag3)
					{
						WorldSpaceCanvasUI canvas2 = this.AIMJJKFJLDH;
						bool flag4;
						if (!flag4)
						{
							Canvas componentInParent = base.GetComponentInParent<Canvas>();
						}
						Canvas component = this.AIMJJKFJLDH.GetComponent<Canvas>();
						this.JOGGHFCJLKI = component;
					}
					if (this.JOGGHFCJLKI.renderMode == RenderMode.WorldSpace)
					{
						this.NJAFMKDIMHP();
						return;
					}
					WorldSpaceCanvasUI canvas3 = this.AIMJJKFJLDH;
					Transform worldSpaceTargetObject2 = this.m_WorldSpaceTargetObject;
					float z = this.offset.z;
					bool disableIfBehindCamera = this.m_DisableIfBehindCamera;
					Vector3 vector;
					float z2 = vector.z;
				}
			}
		}

		// Token: 0x060030A5 RID: 12453 RVA: 0x00118E58 File Offset: 0x00117058
		[Token(Token = "0x60030A5")]
		[Address(RVA = "0xCC9420", Offset = "0xCC8820", VA = "0x10CC9420")]
		public Canvas MBAFMODMKCE()
		{
			Canvas jogghfcjlki = this.JOGGHFCJLKI;
			bool flag;
			if (flag)
			{
				WorldSpaceCanvasUI canvas = this.AIMJJKFJLDH;
				bool flag2;
				if (flag2)
				{
					Canvas component = this.AIMJJKFJLDH.GetComponent<Canvas>();
					this.JOGGHFCJLKI = component;
					return component;
				}
				Canvas componentInParent = base.GetComponentInParent<Canvas>();
				this.JOGGHFCJLKI = componentInParent;
			}
			return this.JOGGHFCJLKI;
		}

		// Token: 0x060030A7 RID: 12455 RVA: 0x00118EC4 File Offset: 0x001170C4
		[Token(Token = "0x60030A7")]
		[Address(RVA = "0xCC86F0", Offset = "0xCC7AF0", VA = "0x10CC86F0")]
		private void ALLNCALKCLL()
		{
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			bool flag;
			if (flag)
			{
				string name = base.name;
				Debug.LogWarning("Respawning in " + name + "_Glossiness");
			}
			this.EGFBMBHBIML();
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060030A8 RID: 12456 RVA: 0x00118F00 File Offset: 0x00117100
		[Token(Token = "0x17000164")]
		public Canvas IAHEICBGIGG
		{
			[Token(Token = "0x60030A8")]
			[Address(RVA = "0xCCA1C0", Offset = "0xCC95C0", VA = "0x10CCA1C0")]
			get
			{
				Canvas jogghfcjlki = this.JOGGHFCJLKI;
				bool flag;
				if (flag)
				{
					WorldSpaceCanvasUI canvas = this.AIMJJKFJLDH;
					bool flag2;
					if (flag2)
					{
						Canvas component = this.AIMJJKFJLDH.GetComponent<Canvas>();
						this.JOGGHFCJLKI = component;
						return component;
					}
					Canvas componentInParent = base.GetComponentInParent<Canvas>();
					this.JOGGHFCJLKI = componentInParent;
				}
				return this.JOGGHFCJLKI;
			}
		}

		// Token: 0x060030A9 RID: 12457 RVA: 0x00118F58 File Offset: 0x00117158
		[Token(Token = "0x60030A9")]
		[Address(RVA = "0xCC9080", Offset = "0xCC8480", VA = "0x10CC9080")]
		public void HLILGCNEHMM(bool JEHJNPJOLCO)
		{
			this.m_DisableIfBehindCamera = JEHJNPJOLCO;
		}

		// Token: 0x060030AA RID: 12458 RVA: 0x00118F6C File Offset: 0x0011716C
		[Token(Token = "0x60030AA")]
		[Address(RVA = "0xCC8960", Offset = "0xCC7D60", VA = "0x10CC8960")]
		private void CPPJMDDKPJH()
		{
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			bool flag;
			if (flag)
			{
				string name = base.name;
				Debug.LogWarning("No camera has been assigned to this controller!" + name + "_Vignetting");
			}
			this.UpdateUIPosition();
		}

		// Token: 0x060030AB RID: 12459 RVA: 0x00118FA8 File Offset: 0x001171A8
		[Token(Token = "0x60030AB")]
		[Address(RVA = "0xCC8A10", Offset = "0xCC7E10", VA = "0x10CC8A10")]
		public void EGFBMBHBIML()
		{
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			bool flag;
			if (flag)
			{
				WorldSpaceCanvasUI worldSpaceCanvasUI = this.MJEFPLNOCAG();
				bool flag2;
				if (flag2)
				{
					Canvas jogghfcjlki = this.JOGGHFCJLKI;
					bool flag3;
					if (flag3)
					{
						WorldSpaceCanvasUI canvas = this.AIMJJKFJLDH;
						bool flag4;
						if (!flag4)
						{
							Canvas componentInParent = base.GetComponentInParent<Canvas>();
						}
						Canvas component = this.MJEFPLNOCAG().GetComponent<Canvas>();
						this.JOGGHFCJLKI = component;
					}
					if (this.JOGGHFCJLKI.renderMode == (RenderMode)4)
					{
						this.MIGCPAOOJJP();
						return;
					}
					WorldSpaceCanvasUI canvas2 = this.AIMJJKFJLDH;
					Transform worldSpaceTargetObject2 = this.m_WorldSpaceTargetObject;
					float z = this.offset.z;
					bool disableIfBehindCamera = this.m_DisableIfBehindCamera;
					Vector3 vector;
					float z2 = vector.z;
				}
			}
		}

		// Token: 0x060030AC RID: 12460 RVA: 0x00119050 File Offset: 0x00117250
		[Token(Token = "0x60030AC")]
		[Address(RVA = "0x366740", Offset = "0x365B40", VA = "0x10366740")]
		public void LJMJJPFBCNJ(bool JEHJNPJOLCO)
		{
			this.m_AlwaysUpdateUIPosition = JEHJNPJOLCO;
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060030AD RID: 12461 RVA: 0x00119064 File Offset: 0x00117264
		[Token(Token = "0x1700015E")]
		public WorldSpaceCanvasUI AIMJJKFJLDH
		{
			[Token(Token = "0x60030AD")]
			[Address(RVA = "0xCCA2A0", Offset = "0xCC96A0", VA = "0x10CCA2A0")]
			get
			{
				WorldSpaceCanvasUI canvas = this.m_canvas;
				bool flag;
				if (flag)
				{
					WorldSpaceCanvasUI componentInParent = base.GetComponentInParent<WorldSpaceCanvasUI>();
					this.m_canvas = componentInParent;
					bool flag2;
					if (flag2)
					{
						Debug.LogError("There is no WorldToScreenCanvas component attached in the root canvas.", this);
					}
				}
				return this.m_canvas;
			}
		}

		// Token: 0x060030AE RID: 12462 RVA: 0x001190A0 File Offset: 0x001172A0
		[Token(Token = "0x60030AE")]
		[Address(RVA = "0xCC8850", Offset = "0xCC7C50", VA = "0x10CC8850")]
		private void Awake()
		{
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			bool flag;
			if (flag)
			{
				string name = base.name;
				Debug.LogWarning("World Space Target for object " + name + " is null.");
			}
			this.UpdateUIPosition();
		}

		// Token: 0x060030AF RID: 12463 RVA: 0x001190DC File Offset: 0x001172DC
		[Token(Token = "0x60030AF")]
		[Address(RVA = "0x29FC70", Offset = "0x29F070", VA = "0x1029FC70")]
		public bool IGBCPLKFMDF()
		{
			return this.m_AlwaysUpdateUIPosition;
		}

		// Token: 0x060030B0 RID: 12464 RVA: 0x001190F0 File Offset: 0x001172F0
		[Token(Token = "0x60030B0")]
		[Address(RVA = "0xCC9990", Offset = "0xCC8D90", VA = "0x10CC9990")]
		public WorldSpaceCanvasUI MJEFPLNOCAG()
		{
			WorldSpaceCanvasUI canvas = this.m_canvas;
			bool flag;
			if (flag)
			{
				WorldSpaceCanvasUI componentInParent = base.GetComponentInParent<WorldSpaceCanvasUI>();
				this.m_canvas = componentInParent;
				bool flag2;
				if (flag2)
				{
					Debug.LogError("_Value", this);
				}
			}
			return this.m_canvas;
		}

		// Token: 0x060030B1 RID: 12465 RVA: 0x0011912C File Offset: 0x0011732C
		[Token(Token = "0x60030B1")]
		[Address(RVA = "0x366740", Offset = "0x365B40", VA = "0x10366740")]
		public void OBFKCLLNCBO(bool JEHJNPJOLCO)
		{
			this.m_AlwaysUpdateUIPosition = JEHJNPJOLCO;
		}

		// Token: 0x060030B2 RID: 12466 RVA: 0x00119140 File Offset: 0x00117340
		[Token(Token = "0x60030B2")]
		[Address(RVA = "0xCC9D10", Offset = "0xCC9110", VA = "0x10CC9D10")]
		private void NJMOOHAAPAM()
		{
			Transform worldSpaceTargetObject = this.m_WorldSpaceTargetObject;
			bool flag;
			if (flag)
			{
				string name = base.name;
				Debug.LogWarning("_TimeX" + name + "Command ToggleSandboxAccessForOthers called on client.");
			}
			this.EGFBMBHBIML();
		}

		// Token: 0x060030B4 RID: 12468 RVA: 0x00119190 File Offset: 0x00117390
		[Token(Token = "0x60030B4")]
		[Address(RVA = "0x29FC00", Offset = "0x29F000", VA = "0x1029FC00")]
		public bool GGHFFLHADGA()
		{
			return this.m_EnableProximityBasedScaling;
		}

		// Token: 0x040007F4 RID: 2036
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40007F4")]
		[SerializeField]
		private WorldSpaceCanvasUI m_canvas;

		// Token: 0x040007F5 RID: 2037
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007F5")]
		[SerializeField]
		private Transform m_WorldSpaceTargetObject;

		// Token: 0x040007F6 RID: 2038
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40007F6")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x48890", Offset = "0x47C90")]
		private bool m_AlwaysUpdateUIPosition = true;

		// Token: 0x040007F7 RID: 2039
		[FieldOffset(Offset = "0x15")]
		[Token(Token = "0x40007F7")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x48910", Offset = "0x47D10")]
		private bool m_DisableIfBehindCamera;

		// Token: 0x040007F8 RID: 2040
		[FieldOffset(Offset = "0x16")]
		[Token(Token = "0x40007F8")]
		[SerializeField]
		[HideInInspector]
		private bool m_EnableProximityBasedScaling;

		// Token: 0x040007F9 RID: 2041
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007F9")]
		[SerializeField]
		[HideInInspector]
		private WorldSpaceUIElement.ProximityBasedScaler m_scaler;

		// Token: 0x040007FA RID: 2042
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40007FA")]
		private Canvas JOGGHFCJLKI;

		// Token: 0x040007FB RID: 2043
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40007FB")]
		public Vector3 offset;

		// Token: 0x02000118 RID: 280
		[Token(Token = "0x2000118")]
		[Serializable]
		public class ProximityBasedScaler
		{
			// Token: 0x060030B5 RID: 12469 RVA: 0x001191A4 File Offset: 0x001173A4
			[Token(Token = "0x60030B5")]
			[Address(RVA = "0xCC0670", Offset = "0xCBFA70", VA = "0x10CC0670")]
			public Vector2 KPNDCNBGFKN(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030B6 RID: 12470 RVA: 0x00119214 File Offset: 0x00117414
			[Token(Token = "0x60030B6")]
			[Address(RVA = "0xCBF980", Offset = "0xCBED80", VA = "0x10CBF980")]
			public Vector2 ELOGLLDNOKM(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030B7 RID: 12471 RVA: 0x00119284 File Offset: 0x00117484
			[Token(Token = "0x60030B7")]
			[Address(RVA = "0xCBF0E0", Offset = "0xCBE4E0", VA = "0x10CBF0E0")]
			public Vector2 DIJEJALDFEO(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030B8 RID: 12472 RVA: 0x001192F4 File Offset: 0x001174F4
			[Token(Token = "0x60030B8")]
			[Address(RVA = "0xCC1360", Offset = "0xCC0760", VA = "0x10CC1360")]
			public Vector2 NFLCGNIDGDO(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030B9 RID: 12473 RVA: 0x00119364 File Offset: 0x00117564
			[Token(Token = "0x60030B9")]
			[Address(RVA = "0xCC1D70", Offset = "0xCC1170", VA = "0x10CC1D70")]
			public ProximityBasedScaler()
			{
				Vector2 one = Vector2.one;
				this.initialScale = one;
				this.initialScale.y = one;
				this.worldSpaceScaleFactor = 0.0001f;
			}

			// Token: 0x060030BA RID: 12474 RVA: 0x001193C4 File Offset: 0x001175C4
			[Token(Token = "0x60030BA")]
			[Address(RVA = "0xCC1920", Offset = "0xCC0D20", VA = "0x10CC1920")]
			public Vector2 OLHDIEKNOLJ(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030BB RID: 12475 RVA: 0x00119434 File Offset: 0x00117634
			[Token(Token = "0x60030BB")]
			[Address(RVA = "0xCC0AC0", Offset = "0xCBFEC0", VA = "0x10CC0AC0")]
			public Vector2 LNDLAHBFAMA(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030BC RID: 12476 RVA: 0x001194A4 File Offset: 0x001176A4
			[Token(Token = "0x60030BC")]
			[Address(RVA = "0xCC1080", Offset = "0xCC0480", VA = "0x10CC1080")]
			public Vector2 MMLDOEMBOEI(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030BD RID: 12477 RVA: 0x00119514 File Offset: 0x00117714
			[Token(Token = "0x60030BD")]
			[Address(RVA = "0xCBE840", Offset = "0xCBDC40", VA = "0x10CBE840")]
			public Vector2 BCFHCICELCD(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030BE RID: 12478 RVA: 0x00119584 File Offset: 0x00117784
			[Token(Token = "0x60030BE")]
			[Address(RVA = "0xCC0500", Offset = "0xCBF900", VA = "0x10CC0500")]
			public Vector2 IKOIBNIGMOE(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030BF RID: 12479 RVA: 0x001195F4 File Offset: 0x001177F4
			[Token(Token = "0x60030BF")]
			[Address(RVA = "0xCC07E0", Offset = "0xCBFBE0", VA = "0x10CC07E0")]
			public Vector2 LGIAEGMGFGA(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030C0 RID: 12480 RVA: 0x00119664 File Offset: 0x00117864
			[Token(Token = "0x60030C0")]
			[Address(RVA = "0xCC0950", Offset = "0xCBFD50", VA = "0x10CC0950")]
			public Vector2 LLEBMBLFKIK(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030C1 RID: 12481 RVA: 0x001196D4 File Offset: 0x001178D4
			[Token(Token = "0x60030C1")]
			[Address(RVA = "0xCBEC90", Offset = "0xCBE090", VA = "0x10CBEC90")]
			public Vector2 BJLLGKHONLD(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030C2 RID: 12482 RVA: 0x00119744 File Offset: 0x00117944
			[Token(Token = "0x60030C2")]
			[Address(RVA = "0xCBFC60", Offset = "0xCBF060", VA = "0x10CBFC60")]
			public Vector2 FGHJLHMKJBH(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030C3 RID: 12483 RVA: 0x001197B4 File Offset: 0x001179B4
			[Token(Token = "0x60030C3")]
			[Address(RVA = "0xCBFF40", Offset = "0xCBF340", VA = "0x10CBFF40")]
			public Vector2 HAOJKGPAFKP(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030C4 RID: 12484 RVA: 0x00119824 File Offset: 0x00117A24
			[Token(Token = "0x60030C4")]
			[Address(RVA = "0xCBE6D0", Offset = "0xCBDAD0", VA = "0x10CBE6D0")]
			public Vector2 ABMPFOPGOPN(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030C5 RID: 12485 RVA: 0x00119894 File Offset: 0x00117A94
			[Token(Token = "0x60030C5")]
			[Address(RVA = "0xCBEF70", Offset = "0xCBE370", VA = "0x10CBEF70")]
			public Vector2 CKIJDJJJCPL(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030C6 RID: 12486 RVA: 0x00119904 File Offset: 0x00117B04
			[Token(Token = "0x60030C6")]
			[Address(RVA = "0xCC1C00", Offset = "0xCC1000", VA = "0x10CC1C00")]
			public Vector2 PMIMDOCBCFP(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030C7 RID: 12487 RVA: 0x00119974 File Offset: 0x00117B74
			[Token(Token = "0x60030C7")]
			[Address(RVA = "0xCC0390", Offset = "0xCBF790", VA = "0x10CC0390")]
			public Vector2 IHPMCJKGNFE(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030C8 RID: 12488 RVA: 0x001199E4 File Offset: 0x00117BE4
			[Token(Token = "0x60030C8")]
			[Address(RVA = "0xCBFAF0", Offset = "0xCBEEF0", VA = "0x10CBFAF0")]
			public Vector2 FAIBPIDGFMB(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030C9 RID: 12489 RVA: 0x00119A54 File Offset: 0x00117C54
			[Token(Token = "0x60030C9")]
			[Address(RVA = "0xCBE9B0", Offset = "0xCBDDB0", VA = "0x10CBE9B0")]
			public Vector2 BIDLFIBJLFL(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030CA RID: 12490 RVA: 0x00119AC4 File Offset: 0x00117CC4
			[Token(Token = "0x60030CA")]
			[Address(RVA = "0xCC1A90", Offset = "0xCC0E90", VA = "0x10CC1A90")]
			public Vector2 PENJGDFFENI(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030CB RID: 12491 RVA: 0x00119B34 File Offset: 0x00117D34
			[Token(Token = "0x60030CB")]
			[Address(RVA = "0xCBF810", Offset = "0xCBEC10", VA = "0x10CBF810")]
			public Vector2 EKFKKIIGLEJ(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030CC RID: 12492 RVA: 0x00119BA4 File Offset: 0x00117DA4
			[Token(Token = "0x60030CC")]
			[Address(RVA = "0xCC00B0", Offset = "0xCBF4B0", VA = "0x10CC00B0")]
			public Vector2 HELOHAPGNFJ(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030CD RID: 12493 RVA: 0x00119C14 File Offset: 0x00117E14
			[Token(Token = "0x60030CD")]
			[Address(RVA = "0xCC11F0", Offset = "0xCC05F0", VA = "0x10CC11F0")]
			public Vector2 NEDHAACCACA(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030CE RID: 12494 RVA: 0x00119C84 File Offset: 0x00117E84
			[Token(Token = "0x60030CE")]
			[Address(RVA = "0xCC14D0", Offset = "0xCC08D0", VA = "0x10CC14D0")]
			public Vector2 NLDCHJBNFAI(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030CF RID: 12495 RVA: 0x00119CF4 File Offset: 0x00117EF4
			[Token(Token = "0x60030CF")]
			[Address(RVA = "0xCBF6A0", Offset = "0xCBEAA0", VA = "0x10CBF6A0")]
			public Vector2 EIJCJDJMPJD(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030D0 RID: 12496 RVA: 0x00119D64 File Offset: 0x00117F64
			[Token(Token = "0x60030D0")]
			[Address(RVA = "0xCC0DA0", Offset = "0xCC01A0", VA = "0x10CC0DA0")]
			public Vector2 MIABOMHFOEO(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030D1 RID: 12497 RVA: 0x00119DD4 File Offset: 0x00117FD4
			[Token(Token = "0x60030D1")]
			[Address(RVA = "0xCC1640", Offset = "0xCC0A40", VA = "0x10CC1640")]
			public Vector2 NLLKIDOOHDG(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030D2 RID: 12498 RVA: 0x00119E44 File Offset: 0x00118044
			[Token(Token = "0x60030D2")]
			[Address(RVA = "0xCBEE00", Offset = "0xCBE200", VA = "0x10CBEE00")]
			public Vector2 BLMJCJCEAEH(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030D3 RID: 12499 RVA: 0x00119EB4 File Offset: 0x001180B4
			[Token(Token = "0x60030D3")]
			[Address(RVA = "0xCC17B0", Offset = "0xCC0BB0", VA = "0x10CC17B0")]
			public Vector2 NPJDHLJHFIJ(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030D4 RID: 12500 RVA: 0x00119F24 File Offset: 0x00118124
			[Token(Token = "0x60030D4")]
			[Address(RVA = "0xCC0C30", Offset = "0xCC0030", VA = "0x10CC0C30")]
			public Vector2 MFJIJALBGGI(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030D5 RID: 12501 RVA: 0x00119F94 File Offset: 0x00118194
			[Token(Token = "0x60030D5")]
			[Address(RVA = "0xCBEB20", Offset = "0xCBDF20", VA = "0x10CBEB20")]
			public Vector2 BIKMJHDGPPM(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030D6 RID: 12502 RVA: 0x0011A004 File Offset: 0x00118204
			[Token(Token = "0x60030D6")]
			[Address(RVA = "0xCC0220", Offset = "0xCBF620", VA = "0x10CC0220")]
			public Vector2 HHFPLOEBPMI(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030D7 RID: 12503 RVA: 0x0011A074 File Offset: 0x00118274
			[Token(Token = "0x60030D7")]
			[Address(RVA = "0xCBFDD0", Offset = "0xCBF1D0", VA = "0x10CBFDD0")]
			public Vector2 GGNLDAAPPCA(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030D8 RID: 12504 RVA: 0x0011A0E4 File Offset: 0x001182E4
			[Token(Token = "0x60030D8")]
			[Address(RVA = "0xCBF3C0", Offset = "0xCBE7C0", VA = "0x10CBF3C0")]
			public Vector2 DMAAGAKPPGJ(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030D9 RID: 12505 RVA: 0x0011A154 File Offset: 0x00118354
			[Token(Token = "0x60030D9")]
			[Address(RVA = "0xCC0F10", Offset = "0xCC0310", VA = "0x10CC0F10")]
			public Vector2 MJCCBLIKGEO(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030DA RID: 12506 RVA: 0x0011A1C4 File Offset: 0x001183C4
			[Token(Token = "0x60030DA")]
			[Address(RVA = "0xCBF250", Offset = "0xCBE650", VA = "0x10CBF250")]
			public Vector2 DKDLIEIIPKM(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x060030DB RID: 12507 RVA: 0x0011A234 File Offset: 0x00118434
			[Token(Token = "0x60030DB")]
			[Address(RVA = "0xCBF530", Offset = "0xCBE930", VA = "0x10CBF530")]
			public Vector2 EAAOJDBFKCM(float HIGIHCBGPHB)
			{
				if (this.nearestDistance >= HIGIHCBGPHB)
				{
					float num = this.maxScale;
					Vector2 a = this.initialScale;
					return 0f * a;
				}
				float num2 = this.farthestDistance;
				float num3 = this.minScale;
				if (HIGIHCBGPHB < num2)
				{
					Vector2 a2 = this.initialScale;
					return 0f * a2;
				}
				Vector2 a3 = this.initialScale;
				return 0f * a3;
			}

			// Token: 0x040007FC RID: 2044
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40007FC")]
			public float nearestDistance = 10f;

			// Token: 0x040007FD RID: 2045
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40007FD")]
			public float farthestDistance = 30f;

			// Token: 0x040007FE RID: 2046
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40007FE")]
			public float minScale = 0.4f;

			// Token: 0x040007FF RID: 2047
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40007FF")]
			public float maxScale = 1f;

			// Token: 0x04000800 RID: 2048
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000800")]
			public Vector2 initialScale;

			// Token: 0x04000801 RID: 2049
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000801")]
			public float worldSpaceScaleFactor;
		}
	}
}
