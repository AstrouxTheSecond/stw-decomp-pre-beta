using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace XFrameEffect
{
	// Token: 0x0200010D RID: 269
	[Token(Token = "0x200010D")]
	[RequireComponent(typeof(Canvas))]
	public class GraphicRaycasterProxy : GraphicRaycaster
	{
		// Token: 0x06002E23 RID: 11811 RVA: 0x0010B4BC File Offset: 0x001096BC
		[Token(Token = "0x6002E23")]
		[Address(RVA = "0xC282A0", Offset = "0xC276A0", VA = "0x10C282A0", Slot = "22")]
		protected virtual void ELHCBCFCJHB()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = true;
			}
			base.OnDisable();
		}

		// Token: 0x06002E24 RID: 11812 RVA: 0x0010B51C File Offset: 0x0010971C
		[Token(Token = "0x6002E24")]
		[Address(RVA = "0xC28010", Offset = "0xC27410", VA = "0x10C28010", Slot = "23")]
		public virtual void EGGAGNHPCIL(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E25 RID: 11813 RVA: 0x0010B5B4 File Offset: 0x001097B4
		[Token(Token = "0x6002E25")]
		[Address(RVA = "0xC2DE70", Offset = "0xC2D270", VA = "0x10C2DE70", Slot = "24")]
		protected virtual void POAPDPBHNNK()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E26 RID: 11814 RVA: 0x0010B61C File Offset: 0x0010981C
		[Token(Token = "0x6002E26")]
		[Address(RVA = "0xC2AA80", Offset = "0xC29E80", VA = "0x10C2AA80", Slot = "25")]
		public virtual void KBLKOFKGIBH(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E27 RID: 11815 RVA: 0x0010B6B4 File Offset: 0x001098B4
		[Token(Token = "0x6002E27")]
		[Address(RVA = "0xC283E0", Offset = "0xC277E0", VA = "0x10C283E0", Slot = "26")]
		public virtual void FBNKNGIHDDK(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E28 RID: 11816 RVA: 0x0010B74C File Offset: 0x0010994C
		[Token(Token = "0x6002E28")]
		[Address(RVA = "0xC29940", Offset = "0xC28D40", VA = "0x10C29940", Slot = "27")]
		protected virtual void HKDOOFNALNH()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002E29 RID: 11817 RVA: 0x0010B7B4 File Offset: 0x001099B4
		[Token(Token = "0x6002E29")]
		[Address(RVA = "0xC2B7E0", Offset = "0xC2ABE0", VA = "0x10C2B7E0", Slot = "28")]
		protected virtual void LJDKMIAKMMH()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = true;
			}
			base.OnDisable();
		}

		// Token: 0x06002E2A RID: 11818 RVA: 0x0010B814 File Offset: 0x00109A14
		[Token(Token = "0x6002E2A")]
		[Address(RVA = "0xC29DD0", Offset = "0xC291D0", VA = "0x10C29DD0", Slot = "29")]
		protected virtual void IEPGBPPLGBA()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E2B RID: 11819 RVA: 0x0010B87C File Offset: 0x00109A7C
		[Token(Token = "0x6002E2B")]
		[Address(RVA = "0xC2CFC0", Offset = "0xC2C3C0", VA = "0x10C2CFC0", Slot = "30")]
		protected virtual void OKFOJOKBKCK()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E2C RID: 11820 RVA: 0x0010B8E4 File Offset: 0x00109AE4
		[Token(Token = "0x6002E2C")]
		[Address(RVA = "0xC25E40", Offset = "0xC25240", VA = "0x10C25E40", Slot = "31")]
		protected virtual void AEDPGOFJKOD()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002E2D RID: 11821 RVA: 0x0010B94C File Offset: 0x00109B4C
		[Token(Token = "0x6002E2D")]
		[Address(RVA = "0xC2DC80", Offset = "0xC2D080", VA = "0x10C2DC80", Slot = "32")]
		protected virtual void PKCDHGGFFFA()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = true;
			}
			base.OnDisable();
		}

		// Token: 0x06002E2E RID: 11822 RVA: 0x0010B9AC File Offset: 0x00109BAC
		[Token(Token = "0x6002E2E")]
		[Address(RVA = "0xC2A580", Offset = "0xC29980", VA = "0x10C2A580", Slot = "33")]
		protected virtual void JKPGHJNBPGC()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = true;
			}
			base.OnDisable();
		}

		// Token: 0x06002E2F RID: 11823 RVA: 0x0010BA0C File Offset: 0x00109C0C
		[Token(Token = "0x6002E2F")]
		[Address(RVA = "0xC28920", Offset = "0xC27D20", VA = "0x10C28920", Slot = "34")]
		protected virtual void FMCFKNPHFFM()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E30 RID: 11824 RVA: 0x0010BA74 File Offset: 0x00109C74
		[Token(Token = "0x6002E30")]
		[Address(RVA = "0xC2CC90", Offset = "0xC2C090", VA = "0x10C2CC90", Slot = "35")]
		public virtual void OEIHJDIGOHM(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E31 RID: 11825 RVA: 0x0010BB0C File Offset: 0x00109D0C
		[Token(Token = "0x6002E31")]
		[Address(RVA = "0xC29F20", Offset = "0xC29320", VA = "0x10C29F20", Slot = "36")]
		protected virtual void IIEOIOMKLGB()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E32 RID: 11826 RVA: 0x0010BB74 File Offset: 0x00109D74
		[Token(Token = "0x6002E32")]
		[Address(RVA = "0xC25D90", Offset = "0xC25190", VA = "0x10C25D90", Slot = "37")]
		protected virtual void ADHFMJNBCDF()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002E33 RID: 11827 RVA: 0x0010BBDC File Offset: 0x00109DDC
		[Token(Token = "0x6002E33")]
		[Address(RVA = "0xC28BB0", Offset = "0xC27FB0", VA = "0x10C28BB0", Slot = "38")]
		public virtual void FMPKFPPJHMO(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E34 RID: 11828 RVA: 0x0010BC74 File Offset: 0x00109E74
		[Token(Token = "0x6002E34")]
		[Address(RVA = "0xC2D430", Offset = "0xC2C830", VA = "0x10C2D430", Slot = "7")]
		protected override void OnDisable()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = true;
			}
			base.OnDisable();
		}

		// Token: 0x06002E35 RID: 11829 RVA: 0x0010BCD4 File Offset: 0x00109ED4
		[Token(Token = "0x6002E35")]
		[Address(RVA = "0xC2AF00", Offset = "0xC2A300", VA = "0x10C2AF00", Slot = "39")]
		protected virtual void KJFEEIDKEFM()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E36 RID: 11830 RVA: 0x0010BD3C File Offset: 0x00109F3C
		[Token(Token = "0x6002E36")]
		[Address(RVA = "0xC29420", Offset = "0xC28820", VA = "0x10C29420", Slot = "40")]
		protected virtual void HGABMFBJHHA()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E37 RID: 11831 RVA: 0x0010BDA4 File Offset: 0x00109FA4
		[Token(Token = "0x6002E37")]
		[Address(RVA = "0xC2BC40", Offset = "0xC2B040", VA = "0x10C2BC40", Slot = "41")]
		public virtual void LONNBALBOEJ(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E38 RID: 11832 RVA: 0x0010BE3C File Offset: 0x0010A03C
		[Token(Token = "0x6002E38")]
		[Address(RVA = "0xC2AD10", Offset = "0xC2A110", VA = "0x10C2AD10", Slot = "42")]
		protected virtual void KHKCMGCFDIK()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E39 RID: 11833 RVA: 0x0010BE9C File Offset: 0x0010A09C
		[Token(Token = "0x6002E39")]
		[Address(RVA = "0xC2D070", Offset = "0xC2C470", VA = "0x10C2D070", Slot = "43")]
		public virtual void OMLBCNNNAAK(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E3A RID: 11834 RVA: 0x0010BF34 File Offset: 0x0010A134
		[Token(Token = "0x6002E3A")]
		[Address(RVA = "0xC272B0", Offset = "0xC266B0", VA = "0x10C272B0", Slot = "44")]
		public virtual void CGCKHMLHGDM(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E3B RID: 11835 RVA: 0x0010BFCC File Offset: 0x0010A1CC
		[Token(Token = "0x6002E3B")]
		[Address(RVA = "0xC287C0", Offset = "0xC27BC0", VA = "0x10C287C0", Slot = "45")]
		protected virtual void FHGDJGBDLIL()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002E3C RID: 11836 RVA: 0x0010C034 File Offset: 0x0010A234
		[Token(Token = "0x6002E3C")]
		[Address(RVA = "0xC2DDC0", Offset = "0xC2D1C0", VA = "0x10C2DDC0", Slot = "46")]
		protected virtual void PMLFDCIOEAC()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002E3D RID: 11837 RVA: 0x0010C09C File Offset: 0x0010A29C
		[Token(Token = "0x6002E3D")]
		[Address(RVA = "0xC264A0", Offset = "0xC258A0", VA = "0x10C264A0", Slot = "47")]
		protected virtual void BFNKKJCFHEN()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E3E RID: 11838 RVA: 0x0010C104 File Offset: 0x0010A304
		[Token(Token = "0x6002E3E")]
		[Address(RVA = "0xC2B880", Offset = "0xC2AC80", VA = "0x10C2B880", Slot = "48")]
		public virtual void LKICJDLCPHJ(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E3F RID: 11839 RVA: 0x0010C19C File Offset: 0x0010A39C
		[Token(Token = "0x6002E3F")]
		[Address(RVA = "0xC26E40", Offset = "0xC26240", VA = "0x10C26E40", Slot = "49")]
		public virtual void CCPJHHAAMGC(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E40 RID: 11840 RVA: 0x0010C234 File Offset: 0x0010A434
		[Token(Token = "0x6002E40")]
		[Address(RVA = "0xC2D9F0", Offset = "0xC2CDF0", VA = "0x10C2D9F0", Slot = "50")]
		public virtual void PHPJCCHFBMO(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E41 RID: 11841 RVA: 0x0010C2CC File Offset: 0x0010A4CC
		[Token(Token = "0x6002E41")]
		[Address(RVA = "0xC275D0", Offset = "0xC269D0", VA = "0x10C275D0", Slot = "51")]
		protected virtual void CLCCEMILBGN()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E42 RID: 11842 RVA: 0x0010C334 File Offset: 0x0010A534
		[Token(Token = "0x6002E42")]
		[Address(RVA = "0xC2DFC0", Offset = "0xC2D3C0", VA = "0x10C2DFC0", Slot = "17")]
		public override void Raycast(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E43 RID: 11843 RVA: 0x0010C3CC File Offset: 0x0010A5CC
		[Token(Token = "0x6002E43")]
		[Address(RVA = "0xC2D810", Offset = "0xC2CC10", VA = "0x10C2D810", Slot = "52")]
		public virtual void PFLHNJCKBMD(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E44 RID: 11844 RVA: 0x0010C464 File Offset: 0x0010A664
		[Token(Token = "0x6002E44")]
		[Address(RVA = "0xC27720", Offset = "0xC26B20", VA = "0x10C27720", Slot = "53")]
		public virtual void DCGPDDMCNIF(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E45 RID: 11845 RVA: 0x0010C4FC File Offset: 0x0010A6FC
		[Token(Token = "0x6002E45")]
		[Address(RVA = "0xC2BED0", Offset = "0xC2B2D0", VA = "0x10C2BED0", Slot = "54")]
		protected virtual void MCBCLFHKODB()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E46 RID: 11846 RVA: 0x0010C564 File Offset: 0x0010A764
		[Token(Token = "0x6002E46")]
		[Address(RVA = "0xC26B10", Offset = "0xC25F10", VA = "0x10C26B10", Slot = "55")]
		public virtual void BNKNIHGHNPH(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E47 RID: 11847 RVA: 0x0010C5FC File Offset: 0x0010A7FC
		[Token(Token = "0x6002E47")]
		[Address(RVA = "0xC267E0", Offset = "0xC25BE0", VA = "0x10C267E0", Slot = "56")]
		public virtual void BJBCMHFJGBH(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E48 RID: 11848 RVA: 0x0010C694 File Offset: 0x0010A894
		[Token(Token = "0x6002E48")]
		[Address(RVA = "0xC29760", Offset = "0xC28B60", VA = "0x10C29760", Slot = "57")]
		public virtual void HIPGIDAHBPO(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E49 RID: 11849 RVA: 0x0010C72C File Offset: 0x0010A92C
		[Token(Token = "0x6002E49")]
		[Address(RVA = "0xC2A620", Offset = "0xC29A20", VA = "0x10C2A620", Slot = "58")]
		public virtual void JLGOAOKEIBD(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E4A RID: 11850 RVA: 0x0010C7C4 File Offset: 0x0010A9C4
		[Token(Token = "0x6002E4A")]
		[Address(RVA = "0xC26DA0", Offset = "0xC261A0", VA = "0x10C26DA0", Slot = "59")]
		protected virtual void BPENGEBLIKI()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E4B RID: 11851 RVA: 0x0010C824 File Offset: 0x0010AA24
		[Token(Token = "0x6002E4B")]
		[Address(RVA = "0xC2CE70", Offset = "0xC2C270", VA = "0x10C2CE70", Slot = "60")]
		protected virtual void OFIAINIOACF()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E4C RID: 11852 RVA: 0x0010C884 File Offset: 0x0010AA84
		[Token(Token = "0x6002E4C")]
		[Address(RVA = "0xC285C0", Offset = "0xC279C0", VA = "0x10C285C0", Slot = "61")]
		protected virtual void FCFOPBMOEFG()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002E4D RID: 11853 RVA: 0x0010C8EC File Offset: 0x0010AAEC
		[Token(Token = "0x6002E4D")]
		[Address(RVA = "0xC29FD0", Offset = "0xC293D0", VA = "0x10C29FD0", Slot = "62")]
		public virtual void IMHJBJNCNCA(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E4E RID: 11854 RVA: 0x0010C984 File Offset: 0x0010AB84
		[Token(Token = "0x6002E4E")]
		[Address(RVA = "0xC28870", Offset = "0xC27C70", VA = "0x10C28870", Slot = "63")]
		protected virtual void FLIFPFMFAON()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E4F RID: 11855 RVA: 0x0010C9EC File Offset: 0x0010ABEC
		[Token(Token = "0x6002E4F")]
		[Address(RVA = "0xC28EE0", Offset = "0xC282E0", VA = "0x10C28EE0", Slot = "64")]
		protected virtual void GDBDAAACCIH()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002E50 RID: 11856 RVA: 0x0010CA54 File Offset: 0x0010AC54
		[Token(Token = "0x6002E50")]
		[Address(RVA = "0xC296B0", Offset = "0xC28AB0", VA = "0x10C296B0", Slot = "65")]
		protected virtual void HHIKBEJEBFC()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E51 RID: 11857 RVA: 0x0010CABC File Offset: 0x0010ACBC
		[Token(Token = "0x6002E51")]
		[Address(RVA = "0xC26350", Offset = "0xC25750", VA = "0x10C26350", Slot = "66")]
		protected virtual void AOPHBJCKKLH()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = true;
			}
			base.OnDisable();
		}

		// Token: 0x06002E52 RID: 11858 RVA: 0x0010CB1C File Offset: 0x0010AD1C
		[Token(Token = "0x6002E52")]
		[Address(RVA = "0xC2DD20", Offset = "0xC2D120", VA = "0x10C2DD20", Slot = "67")]
		protected virtual void PMIBCENEDON()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E53 RID: 11859 RVA: 0x0010CB7C File Offset: 0x0010AD7C
		[Token(Token = "0x6002E53")]
		[Address(RVA = "0xC2A4D0", Offset = "0xC298D0", VA = "0x10C2A4D0", Slot = "68")]
		protected virtual void JGAHKMOCLFO()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E54 RID: 11860 RVA: 0x0010CBE4 File Offset: 0x0010ADE4
		[Token(Token = "0x6002E54")]
		[Address(RVA = "0xC25F90", Offset = "0xC25390", VA = "0x10C25F90", Slot = "69")]
		public virtual void AKHEOEFCOJM(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E55 RID: 11861 RVA: 0x0010CC7C File Offset: 0x0010AE7C
		[Token(Token = "0x6002E55")]
		[Address(RVA = "0xC2D4D0", Offset = "0xC2C8D0", VA = "0x10C2D4D0", Slot = "5")]
		protected override void OnEnable()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002E56 RID: 11862 RVA: 0x0010CCE4 File Offset: 0x0010AEE4
		[Token(Token = "0x6002E56")]
		[Address(RVA = "0xC27200", Offset = "0xC26600", VA = "0x10C27200", Slot = "70")]
		protected virtual void CFEAPDLFPDI()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E57 RID: 11863 RVA: 0x0010CD4C File Offset: 0x0010AF4C
		[Token(Token = "0x6002E57")]
		[Address(RVA = "0xC279B0", Offset = "0xC26DB0", VA = "0x10C279B0", Slot = "71")]
		protected virtual void DFDPIPLDHMP()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E58 RID: 11864 RVA: 0x0010CDB4 File Offset: 0x0010AFB4
		[Token(Token = "0x6002E58")]
		[Address(RVA = "0xC29030", Offset = "0xC28430", VA = "0x10C29030", Slot = "72")]
		protected virtual void GMKNCIGKFNN()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E59 RID: 11865 RVA: 0x0010CE1C File Offset: 0x0010B01C
		[Token(Token = "0x6002E59")]
		[Address(RVA = "0xC27900", Offset = "0xC26D00", VA = "0x10C27900", Slot = "73")]
		protected virtual void DEGAJFDEINH()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002E5A RID: 11866 RVA: 0x0010CE84 File Offset: 0x0010B084
		[Token(Token = "0x6002E5A")]
		[Address(RVA = "0xC27C40", Offset = "0xC27040", VA = "0x10C27C40", Slot = "74")]
		protected virtual void DNPEPPOMPCF()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E5B RID: 11867 RVA: 0x0010CEE4 File Offset: 0x0010B0E4
		[Token(Token = "0x6002E5B")]
		[Address(RVA = "0xC2D580", Offset = "0xC2C980", VA = "0x10C2D580", Slot = "75")]
		public virtual void PCJEOKEOAKK(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E5C RID: 11868 RVA: 0x0010CF7C File Offset: 0x0010B17C
		[Token(Token = "0x6002E5C")]
		[Address(RVA = "0xC2BF80", Offset = "0xC2B380", VA = "0x10C2BF80", Slot = "76")]
		protected virtual void MCPEJCCLCOJ()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = true;
			}
			base.OnDisable();
		}

		// Token: 0x06002E5D RID: 11869 RVA: 0x0010CFDC File Offset: 0x0010B1DC
		[Token(Token = "0x6002E5D")]
		[Address(RVA = "0xC290E0", Offset = "0xC284E0", VA = "0x10C290E0", Slot = "77")]
		protected virtual void GOIBDLDAIOF()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = true;
			}
			base.OnDisable();
		}

		// Token: 0x06002E5E RID: 11870 RVA: 0x0010D03C File Offset: 0x0010B23C
		[Token(Token = "0x6002E5E")]
		[Address(RVA = "0xC289D0", Offset = "0xC27DD0", VA = "0x10C289D0", Slot = "78")]
		public virtual void FMGEIDHMLJM(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E5F RID: 11871 RVA: 0x0010D0D4 File Offset: 0x0010B2D4
		[Token(Token = "0x6002E5F")]
		[Address(RVA = "0xC2A9E0", Offset = "0xC29DE0", VA = "0x10C2A9E0", Slot = "79")]
		protected virtual void JPILGBFLAHE()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E60 RID: 11872 RVA: 0x0010D134 File Offset: 0x0010B334
		[Token(Token = "0x6002E60")]
		[Address(RVA = "0xC2C9F0", Offset = "0xC2BDF0", VA = "0x10C2C9F0", Slot = "80")]
		protected virtual void NEFMIPCAHGI()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = true;
			}
			base.OnDisable();
		}

		// Token: 0x06002E61 RID: 11873 RVA: 0x0010D194 File Offset: 0x0010B394
		[Token(Token = "0x6002E61")]
		[Address(RVA = "0xC28E30", Offset = "0xC28230", VA = "0x10C28E30", Slot = "81")]
		protected virtual void GBGIPGIDFCJ()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E62 RID: 11874 RVA: 0x0010D1FC File Offset: 0x0010B3FC
		[Token(Token = "0x6002E62")]
		[Address(RVA = "0xC2B6A0", Offset = "0xC2AAA0", VA = "0x10C2B6A0", Slot = "82")]
		protected virtual void LIJCNPCFCKH()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = true;
			}
			base.OnDisable();
		}

		// Token: 0x06002E63 RID: 11875 RVA: 0x0010D25C File Offset: 0x0010B45C
		[Token(Token = "0x6002E63")]
		[Address(RVA = "0xC28670", Offset = "0xC27A70", VA = "0x10C28670", Slot = "83")]
		protected virtual void FGJMAKDIEAG()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = true;
			}
			base.OnDisable();
		}

		// Token: 0x06002E64 RID: 11876 RVA: 0x0010D2BC File Offset: 0x0010B4BC
		[Token(Token = "0x6002E64")]
		[Address(RVA = "0xC2A1B0", Offset = "0xC295B0", VA = "0x10C2A1B0", Slot = "84")]
		protected virtual void JBBBKDNKIOA()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E65 RID: 11877 RVA: 0x0010D31C File Offset: 0x0010B51C
		[Token(Token = "0x6002E65")]
		[Address(RVA = "0xC25EF0", Offset = "0xC252F0", VA = "0x10C25EF0", Slot = "85")]
		protected virtual void AFHAAPHBCBC()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E66 RID: 11878 RVA: 0x0010D37C File Offset: 0x0010B57C
		[Token(Token = "0x6002E66")]
		[Address(RVA = "0xC2DBD0", Offset = "0xC2CFD0", VA = "0x10C2DBD0", Slot = "86")]
		protected virtual void PIKDEEINBAI()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002E67 RID: 11879 RVA: 0x0010D3E4 File Offset: 0x0010B5E4
		[Token(Token = "0x6002E67")]
		[Address(RVA = "0xC26170", Offset = "0xC25570", VA = "0x10C26170", Slot = "87")]
		public virtual void AOKCMBKADAE(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E68 RID: 11880 RVA: 0x0010D47C File Offset: 0x0010B67C
		[Token(Token = "0x6002E68")]
		[Address(RVA = "0xC2C750", Offset = "0xC2BB50", VA = "0x10C2C750", Slot = "88")]
		protected virtual void MPJHJOFDAII()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = true;
			}
			base.OnDisable();
		}

		// Token: 0x06002E69 RID: 11881 RVA: 0x0010D4DC File Offset: 0x0010B6DC
		[Token(Token = "0x6002E69")]
		[Address(RVA = "0xC2C360", Offset = "0xC2B760", VA = "0x10C2C360", Slot = "89")]
		protected virtual void MICDHENNAMK()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E6A RID: 11882 RVA: 0x0010D544 File Offset: 0x0010B744
		[Token(Token = "0x6002E6A")]
		[Address(RVA = "0xC299F0", Offset = "0xC28DF0", VA = "0x10C299F0", Slot = "90")]
		protected virtual void HKIMNJMJPFD()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = true;
			}
			base.OnDisable();
		}

		// Token: 0x06002E6B RID: 11883 RVA: 0x0010D5A4 File Offset: 0x0010B7A4
		[Token(Token = "0x6002E6B")]
		[Address(RVA = "0xC2DF20", Offset = "0xC2D320", VA = "0x10C2DF20", Slot = "91")]
		protected virtual void PPPLNJCEDBM()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E6C RID: 11884 RVA: 0x0010D604 File Offset: 0x0010B804
		[Token(Token = "0x6002E6C")]
		[Address(RVA = "0xC29E80", Offset = "0xC29280", VA = "0x10C29E80", Slot = "92")]
		protected virtual void IFPHAKBMAGM()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E6D RID: 11885 RVA: 0x0010D664 File Offset: 0x0010B864
		[Token(Token = "0x6002E6D")]
		[Address(RVA = "0xC2B740", Offset = "0xC2AB40", VA = "0x10C2B740", Slot = "93")]
		protected virtual void LJCJBNIBJEM()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = true;
			}
			base.OnDisable();
		}

		// Token: 0x06002E6E RID: 11886 RVA: 0x0010D6C4 File Offset: 0x0010B8C4
		[Token(Token = "0x6002E6E")]
		[Address(RVA = "0xC27490", Offset = "0xC26890", VA = "0x10C27490", Slot = "94")]
		protected virtual void CJPBECFLKOC()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E6F RID: 11887 RVA: 0x0010D724 File Offset: 0x0010B924
		[Token(Token = "0x6002E6F")]
		[Address(RVA = "0xC2A800", Offset = "0xC29C00", VA = "0x10C2A800", Slot = "95")]
		public virtual void JNNHJLDBMKO(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E70 RID: 11888 RVA: 0x0010D7BC File Offset: 0x0010B9BC
		[Token(Token = "0x6002E70")]
		[Address(RVA = "0xC29380", Offset = "0xC28780", VA = "0x10C29380", Slot = "96")]
		protected virtual void HEGMLIOLPJC()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E71 RID: 11889 RVA: 0x0010D81C File Offset: 0x0010BA1C
		[Token(Token = "0x6002E71")]
		[Address(RVA = "0xC27CE0", Offset = "0xC270E0", VA = "0x10C27CE0", Slot = "97")]
		public virtual void EFMBOOMGBCP(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E72 RID: 11890 RVA: 0x0010D8B4 File Offset: 0x0010BAB4
		[Token(Token = "0x6002E72")]
		[Address(RVA = "0xC281F0", Offset = "0xC275F0", VA = "0x10C281F0", Slot = "98")]
		protected virtual void EJCFOMDGFJD()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E73 RID: 11891 RVA: 0x0010D91C File Offset: 0x0010BB1C
		[Token(Token = "0x6002E73")]
		[Address(RVA = "0xC2D250", Offset = "0xC2C650", VA = "0x10C2D250", Slot = "99")]
		public virtual void OPHGKMKKKAB(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E74 RID: 11892 RVA: 0x0010D9B4 File Offset: 0x0010BBB4
		[Token(Token = "0x6002E74")]
		[Address(RVA = "0xC2C180", Offset = "0xC2B580", VA = "0x10C2C180", Slot = "100")]
		public virtual void MHJPIOFBDOK(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E75 RID: 11893 RVA: 0x0010DA4C File Offset: 0x0010BC4C
		[Token(Token = "0x6002E75")]
		[Address(RVA = "0xC2AC60", Offset = "0xC2A060", VA = "0x10C2AC60", Slot = "101")]
		protected virtual void KHJHOMJALAJ()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002E76 RID: 11894 RVA: 0x0010DAB4 File Offset: 0x0010BCB4
		[Token(Token = "0x6002E76")]
		[Address(RVA = "0xC28340", Offset = "0xC27740", VA = "0x10C28340", Slot = "102")]
		protected virtual void ENIFNJECOLD()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = true;
			}
			base.OnDisable();
		}

		// Token: 0x06002E77 RID: 11895 RVA: 0x0010DB14 File Offset: 0x0010BD14
		[Token(Token = "0x6002E77")]
		[Address(RVA = "0xC2CA90", Offset = "0xC2BE90", VA = "0x10C2CA90", Slot = "103")]
		protected virtual void NGFGANNNIDF()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = true;
			}
			base.OnDisable();
		}

		// Token: 0x06002E78 RID: 11896 RVA: 0x0010DB74 File Offset: 0x0010BD74
		[Token(Token = "0x6002E78")]
		[Address(RVA = "0xC29230", Offset = "0xC28630", VA = "0x10C29230", Slot = "104")]
		protected virtual void HDJGIBLBKFG()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E79 RID: 11897 RVA: 0x0010DBD4 File Offset: 0x0010BDD4
		[Token(Token = "0x6002E79")]
		[Address(RVA = "0xC29B40", Offset = "0xC28F40", VA = "0x10C29B40", Slot = "105")]
		protected virtual void HPKDADGKNNB()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E7A RID: 11898 RVA: 0x0010DC3C File Offset: 0x0010BE3C
		[Token(Token = "0x6002E7A")]
		[Address(RVA = "0xC2E1A0", Offset = "0xC2D5A0", VA = "0x10C2E1A0")]
		public GraphicRaycasterProxy()
		{
		}

		// Token: 0x06002E7B RID: 11899 RVA: 0x0010DC4C File Offset: 0x0010BE4C
		[Token(Token = "0x6002E7B")]
		[Address(RVA = "0xC2B600", Offset = "0xC2AA00", VA = "0x10C2B600", Slot = "106")]
		protected virtual void LEENPAJEGPH()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E7C RID: 11900 RVA: 0x0010DCAC File Offset: 0x0010BEAC
		[Token(Token = "0x6002E7C")]
		[Address(RVA = "0xC294D0", Offset = "0xC288D0", VA = "0x10C294D0", Slot = "107")]
		public virtual void HHIJGIPHAEA(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E7D RID: 11901 RVA: 0x0010DD44 File Offset: 0x0010BF44
		[Token(Token = "0x6002E7D")]
		[Address(RVA = "0xC27A60", Offset = "0xC26E60", VA = "0x10C27A60", Slot = "108")]
		public virtual void DKIMJMJEFEH(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E7E RID: 11902 RVA: 0x0010DDDC File Offset: 0x0010BFDC
		[Token(Token = "0x6002E7E")]
		[Address(RVA = "0xC29BF0", Offset = "0xC28FF0", VA = "0x10C29BF0", Slot = "109")]
		public virtual void IACMOJFPIFJ(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E7F RID: 11903 RVA: 0x0010DE74 File Offset: 0x0010C074
		[Token(Token = "0x6002E7F")]
		[Address(RVA = "0xC2ADB0", Offset = "0xC2A1B0", VA = "0x10C2ADB0", Slot = "110")]
		protected virtual void KHNMOPMMHEO()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E80 RID: 11904 RVA: 0x0010DED4 File Offset: 0x0010C0D4
		[Token(Token = "0x6002E80")]
		[Address(RVA = "0xC27680", Offset = "0xC26A80", VA = "0x10C27680", Slot = "111")]
		protected virtual void CMOGJBHONCD()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E81 RID: 11905 RVA: 0x0010DF34 File Offset: 0x0010C134
		[Token(Token = "0x6002E81")]
		[Address(RVA = "0xC2C4C0", Offset = "0xC2B8C0", VA = "0x10C2C4C0", Slot = "112")]
		public virtual void MNGHLGALILA(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E82 RID: 11906 RVA: 0x0010DFCC File Offset: 0x0010C1CC
		[Token(Token = "0x6002E82")]
		[Address(RVA = "0xC26550", Offset = "0xC25950", VA = "0x10C26550", Slot = "113")]
		protected virtual void BHIGEDFEIKG()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E83 RID: 11907 RVA: 0x0010E034 File Offset: 0x0010C234
		[Token(Token = "0x6002E83")]
		[Address(RVA = "0xC2C950", Offset = "0xC2BD50", VA = "0x10C2C950", Slot = "114")]
		protected virtual void NDMONICNBCH()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E84 RID: 11908 RVA: 0x0010E094 File Offset: 0x0010C294
		[Token(Token = "0x6002E84")]
		[Address(RVA = "0xC26A60", Offset = "0xC25E60", VA = "0x10C26A60", Slot = "115")]
		protected virtual void BLHPOKCMGGD()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E85 RID: 11909 RVA: 0x0010E0FC File Offset: 0x0010C2FC
		[Token(Token = "0x6002E85")]
		[Address(RVA = "0xC2BA60", Offset = "0xC2AE60", VA = "0x10C2BA60", Slot = "116")]
		public virtual void LLCCJOAJLKJ(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E86 RID: 11910 RVA: 0x0010E194 File Offset: 0x0010C394
		[Token(Token = "0x6002E86")]
		[Address(RVA = "0xC29A90", Offset = "0xC28E90", VA = "0x10C29A90", Slot = "117")]
		protected virtual void HKKDEJLIADL()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E87 RID: 11911 RVA: 0x0010E1FC File Offset: 0x0010C3FC
		[Token(Token = "0x6002E87")]
		[Address(RVA = "0xC2C7F0", Offset = "0xC2BBF0", VA = "0x10C2C7F0", Slot = "118")]
		protected virtual void NAOOKOIFMJI()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002E88 RID: 11912 RVA: 0x0010E264 File Offset: 0x0010C464
		[Token(Token = "0x6002E88")]
		[Address(RVA = "0xC2CB30", Offset = "0xC2BF30", VA = "0x10C2CB30", Slot = "119")]
		protected virtual void NILCDGAHOJG()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002E89 RID: 11913 RVA: 0x0010E2CC File Offset: 0x0010C4CC
		[Token(Token = "0x6002E89")]
		[Address(RVA = "0xC28D90", Offset = "0xC28190", VA = "0x10C28D90", Slot = "120")]
		protected virtual void GBCLHFOOMEF()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = true;
			}
			base.OnDisable();
		}

		// Token: 0x06002E8A RID: 11914 RVA: 0x0010E32C File Offset: 0x0010C52C
		[Token(Token = "0x6002E8A")]
		[Address(RVA = "0xC2BE20", Offset = "0xC2B220", VA = "0x10C2BE20", Slot = "121")]
		protected virtual void MABDONLOGFO()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E8B RID: 11915 RVA: 0x0010E394 File Offset: 0x0010C594
		[Token(Token = "0x6002E8B")]
		[Address(RVA = "0xC2AE50", Offset = "0xC2A250", VA = "0x10C2AE50", Slot = "122")]
		protected virtual void KIAOFMIIEDN()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E8C RID: 11916 RVA: 0x0010E3FC File Offset: 0x0010C5FC
		[Token(Token = "0x6002E8C")]
		[Address(RVA = "0xC269C0", Offset = "0xC25DC0", VA = "0x10C269C0", Slot = "123")]
		protected virtual void BJJOLJONGOM()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E8D RID: 11917 RVA: 0x0010E45C File Offset: 0x0010C65C
		[Token(Token = "0x6002E8D")]
		[Address(RVA = "0xC25CF0", Offset = "0xC250F0", VA = "0x10C25CF0", Slot = "124")]
		protected virtual void ABFNDADBOPH()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002E8E RID: 11918 RVA: 0x0010E4BC File Offset: 0x0010C6BC
		[Token(Token = "0x6002E8E")]
		[Address(RVA = "0xC2CBE0", Offset = "0xC2BFE0", VA = "0x10C2CBE0", Slot = "125")]
		protected virtual void NIOGAANBDPN()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002E8F RID: 11919 RVA: 0x0010E524 File Offset: 0x0010C724
		[Token(Token = "0x6002E8F")]
		[Address(RVA = "0xC2B420", Offset = "0xC2A820", VA = "0x10C2B420", Slot = "126")]
		public virtual void LDCCEFGGFDG(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E90 RID: 11920 RVA: 0x0010E5BC File Offset: 0x0010C7BC
		[Token(Token = "0x6002E90")]
		[Address(RVA = "0xC263F0", Offset = "0xC257F0", VA = "0x10C263F0", Slot = "127")]
		protected virtual void BFAKFEHBNNE()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002E91 RID: 11921 RVA: 0x0010E624 File Offset: 0x0010C824
		[Token(Token = "0x6002E91")]
		[Address(RVA = "0xC26CF0", Offset = "0xC260F0", VA = "0x10C26CF0", Slot = "128")]
		protected virtual void BPEFDNCCIIJ()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E92 RID: 11922 RVA: 0x0010E68C File Offset: 0x0010C88C
		[Token(Token = "0x6002E92")]
		[Address(RVA = "0xC28710", Offset = "0xC27B10", VA = "0x10C28710", Slot = "129")]
		protected virtual void FHAMLGAHJEJ()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E93 RID: 11923 RVA: 0x0010E6F4 File Offset: 0x0010C8F4
		[Token(Token = "0x6002E93")]
		[Address(RVA = "0xBE0E60", Offset = "0xBE0260", VA = "0x10BE0E60")]
		private T MCPLCOEILAM<T>() where T : Component
		{
			int num = 0;
			bool flag;
			if (!flag)
			{
				num++;
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002E94 RID: 11924 RVA: 0x0010E71C File Offset: 0x0010C91C
		[Token(Token = "0x6002E94")]
		[Address(RVA = "0xC2B240", Offset = "0xC2A640", VA = "0x10C2B240", Slot = "130")]
		public virtual void KNNNIJAJCIM(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E95 RID: 11925 RVA: 0x0010E7B4 File Offset: 0x0010C9B4
		[Token(Token = "0x6002E95")]
		[Address(RVA = "0xC2C6A0", Offset = "0xC2BAA0", VA = "0x10C2C6A0", Slot = "131")]
		protected virtual void MNHEHMNHBJE()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E96 RID: 11926 RVA: 0x0010E81C File Offset: 0x0010CA1C
		[Token(Token = "0x6002E96")]
		[Address(RVA = "0xC2AFB0", Offset = "0xC2A3B0", VA = "0x10C2AFB0", Slot = "132")]
		protected virtual void KKHNLLALDDE()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002E97 RID: 11927 RVA: 0x0010E884 File Offset: 0x0010CA84
		[Token(Token = "0x6002E97")]
		[Address(RVA = "0xC27020", Offset = "0xC26420", VA = "0x10C27020", Slot = "133")]
		public virtual void CEKLEMMHGHK(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E98 RID: 11928 RVA: 0x0010E91C File Offset: 0x0010CB1C
		[Token(Token = "0x6002E98")]
		[Address(RVA = "0xC2A430", Offset = "0xC29830", VA = "0x10C2A430", Slot = "134")]
		protected virtual void JDJOBPNCFJO()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = true;
			}
			base.OnDisable();
		}

		// Token: 0x06002E99 RID: 11929 RVA: 0x0010E97C File Offset: 0x0010CB7C
		[Token(Token = "0x6002E99")]
		[Address(RVA = "0xC2B060", Offset = "0xC2A460", VA = "0x10C2B060", Slot = "135")]
		public virtual void KKLECBDIFGA(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceOverlay)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002E9A RID: 11930 RVA: 0x0010EA14 File Offset: 0x0010CC14
		[Token(Token = "0x6002E9A")]
		[Address(RVA = "0xC292D0", Offset = "0xC286D0", VA = "0x10C292D0", Slot = "136")]
		protected virtual void HDLBGJIELEM()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002E9B RID: 11931 RVA: 0x0010EA7C File Offset: 0x0010CC7C
		[Token(Token = "0x6002E9B")]
		[Address(RVA = "0xC27F60", Offset = "0xC27360", VA = "0x10C27F60", Slot = "137")]
		protected virtual void EGFKMBKIFCJ()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E9C RID: 11932 RVA: 0x0010EAE4 File Offset: 0x0010CCE4
		[Token(Token = "0x6002E9C")]
		[Address(RVA = "0xC2C0D0", Offset = "0xC2B4D0", VA = "0x10C2C0D0", Slot = "138")]
		protected virtual void MHEALECLJDI()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E9D RID: 11933 RVA: 0x0010EB4C File Offset: 0x0010CD4C
		[Token(Token = "0x6002E9D")]
		[Address(RVA = "0xC2D760", Offset = "0xC2CB60", VA = "0x10C2D760", Slot = "139")]
		protected virtual void PEEKIGIEONK()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002E9E RID: 11934 RVA: 0x0010EBB4 File Offset: 0x0010CDB4
		[Token(Token = "0x6002E9E")]
		[Address(RVA = "0xC29180", Offset = "0xC28580", VA = "0x10C29180", Slot = "140")]
		protected virtual void HCGPEEOAHHK()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002E9F RID: 11935 RVA: 0x0010EC1C File Offset: 0x0010CE1C
		[Token(Token = "0x6002E9F")]
		[Address(RVA = "0xC27530", Offset = "0xC26930", VA = "0x10C27530", Slot = "141")]
		protected virtual void CKGEJLJMCCH()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002EA0 RID: 11936 RVA: 0x0010EC7C File Offset: 0x0010CE7C
		[Token(Token = "0x6002EA0")]
		[Address(RVA = "0xC26600", Offset = "0xC25A00", VA = "0x10C26600", Slot = "142")]
		public virtual void BIHHCNJIIEN(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002EA1 RID: 11937 RVA: 0x0010ED14 File Offset: 0x0010CF14
		[Token(Token = "0x6002EA1")]
		[Address(RVA = "0xC2CF10", Offset = "0xC2C310", VA = "0x10C2CF10", Slot = "143")]
		protected virtual void OJMKAABJMGK()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002EA2 RID: 11938 RVA: 0x0010ED7C File Offset: 0x0010CF7C
		[Token(Token = "0x6002EA2")]
		[Address(RVA = "0xC2C8A0", Offset = "0xC2BCA0", VA = "0x10C2C8A0", Slot = "144")]
		protected virtual void NBKLBFEPOCK()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002EA3 RID: 11939 RVA: 0x0010EDE4 File Offset: 0x0010CFE4
		[Token(Token = "0x6002EA3")]
		[Address(RVA = "0xC2C020", Offset = "0xC2B420", VA = "0x10C2C020", Slot = "145")]
		protected virtual void MDMHNILAHAO()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = false;
			}
			base.OnEnable();
		}

		// Token: 0x06002EA4 RID: 11940 RVA: 0x0010EE4C File Offset: 0x0010D04C
		[Token(Token = "0x6002EA4")]
		[Address(RVA = "0xC2A250", Offset = "0xC29650", VA = "0x10C2A250", Slot = "146")]
		public virtual void JCALOMMEPKE(PointerEventData EKCADHIJILD, List<RaycastResult> NPDPJALDBAO)
		{
			if (this.AIMJJKFJLDH.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				XFrameManager xframeManager = this.xframe;
				bool flag;
				if (flag)
				{
					if (this.AIMJJKFJLDH.renderMode == RenderMode.ScreenSpaceCamera)
					{
						Camera worldCamera = this.AIMJJKFJLDH.worldCamera;
						bool flag2;
						if (flag2)
						{
							XFrameManager xframeManager2 = this.xframe;
							Canvas aimjjkfjldh = this.AIMJJKFJLDH;
						}
					}
					XFrameManager xframeManager3 = this.xframe;
					float y = EKCADHIJILD.<position>k__BackingField.y;
					Vector3 vector;
					float z = vector.z;
					Vector2 vector2;
					Vector2 <position>k__BackingField = vector2;
					EKCADHIJILD.<position>k__BackingField = <position>k__BackingField;
					float y2 = y;
					EKCADHIJILD.<position>k__BackingField.y = y2;
				}
			}
		}

		// Token: 0x06002EA5 RID: 11941 RVA: 0x0010EEE4 File Offset: 0x0010D0E4
		[Token(Token = "0x6002EA5")]
		[Address(RVA = "0xC2C410", Offset = "0xC2B810", VA = "0x10C2C410", Slot = "147")]
		protected virtual void MMBCHNLPODI()
		{
			Canvas component = base.GetComponent<Canvas>();
			this.AIMJJKFJLDH = component;
			GraphicRaycaster bnnmibkfodi = this.MCPLCOEILAM<GraphicRaycaster>();
			this.BNNMIBKFODI = bnnmibkfodi;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = bnnmibkfodi2.m_BlockingObjects;
				this.m_BlockingObjects = blockingObjects;
				bool ignoreReversedGraphics = bnnmibkfodi2.m_IgnoreReversedGraphics;
				this.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				bnnmibkfodi2.enabled = true;
			}
			base.OnEnable();
		}

		// Token: 0x06002EA6 RID: 11942 RVA: 0x0010EF4C File Offset: 0x0010D14C
		[Token(Token = "0x6002EA6")]
		[Address(RVA = "0xC28F90", Offset = "0xC28390", VA = "0x10C28F90", Slot = "148")]
		protected virtual void GGBOEMLOABA()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x06002EA7 RID: 11943 RVA: 0x0010EFAC File Offset: 0x0010D1AC
		[Token(Token = "0x6002EA7")]
		[Address(RVA = "0xC27EC0", Offset = "0xC272C0", VA = "0x10C27EC0", Slot = "149")]
		protected virtual void EFMJLBFIHEH()
		{
			GraphicRaycaster bnnmibkfodi = this.BNNMIBKFODI;
			bool flag;
			if (flag)
			{
				GraphicRaycaster bnnmibkfodi2 = this.BNNMIBKFODI;
				GraphicRaycaster.BlockingObjects blockingObjects = this.m_BlockingObjects;
				bnnmibkfodi2.m_BlockingObjects = blockingObjects;
				GraphicRaycaster bnnmibkfodi3 = this.BNNMIBKFODI;
				bool ignoreReversedGraphics = this.m_IgnoreReversedGraphics;
				bnnmibkfodi3.m_IgnoreReversedGraphics = ignoreReversedGraphics;
				this.BNNMIBKFODI.enabled = false;
			}
			base.OnDisable();
		}

		// Token: 0x04000789 RID: 1929
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000789")]
		[NonSerialized]
		public XFrameManager xframe;

		// Token: 0x0400078A RID: 1930
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400078A")]
		private Canvas AIMJJKFJLDH;

		// Token: 0x0400078B RID: 1931
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400078B")]
		private GraphicRaycaster BNNMIBKFODI;
	}
}
