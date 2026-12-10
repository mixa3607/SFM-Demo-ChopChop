using UnityEngine;

namespace DG.Tweening
{
	/// <summary>Coroutine yields that block via keepWaiting until a Tween reaches a given lifecycle state; each mirrors the matching AsyncWaitFor* helper in DOTweenModuleUnityVersion.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-12-33-796Z-d2e7afed", Notes = 1)]
	public static class DOTweenCYInstruction
	{
		/// <summary>Keeps waiting until the tween is inactive or has fully completed.</summary>
		public class WaitForCompletion : CustomYieldInstruction
		{
			private readonly Tween t;
	
			public override bool keepWaiting
			{
				get
				{
					Tween tween = t;
					if (!tween.active)
					{
						return false;
					}
					return !tween.IsComplete();
				}
			}
	
			public WaitForCompletion(Tween tween)
			{
				t = tween;
			}
		}
	
		/// <summary>Keeps waiting until the tween has played once and its virtual position has rewound to zero.</summary>
		public class WaitForRewind : CustomYieldInstruction
		{
			private readonly Tween t;
	
			public override bool keepWaiting
			{
				get
				{
					Tween tween = t;
					if (!tween.active)
					{
						return false;
					}
					if (!tween.playedOnce)
					{
						return true;
					}
					return (tween.CompletedLoops() + 1) * tween.position > 0f;
				}
			}
	
			public WaitForRewind(Tween tween)
			{
				t = tween;
			}
		}
	
		/// <summary>Keeps waiting while the tween remains active, i.e. until it is killed.</summary>
		public class WaitForKill : CustomYieldInstruction
		{
			private readonly Tween t;
	
			public override bool keepWaiting
			{
				get
				{
					Tween tween = t;
					return tween.active;
				}
			}
	
			public WaitForKill(Tween tween)
			{
				t = tween;
			}
		}
	
		/// <summary>Keeps waiting until the tween has completed the requested number of loops.</summary>
		public class WaitForElapsedLoops : CustomYieldInstruction
		{
			private readonly Tween t;
	
			/// <summary>Number of completed loops the yield must reach before releasing.</summary>
			private readonly int elapsedLoops;
	
			public override bool keepWaiting
			{
				get
				{
					Tween tween = t;
					if (!tween.active)
					{
						return false;
					}
					return tween.CompletedLoops() < elapsedLoops;
				}
			}
	
			public WaitForElapsedLoops(Tween tween, int elapsedLoops)
			{
				t = tween;
				this.elapsedLoops = elapsedLoops;
			}
		}
	
		/// <summary>Keeps waiting until the tween's cumulative virtual position passes the requested value.</summary>
		public class WaitForPosition : CustomYieldInstruction
		{
			private readonly Tween t;
	
			/// <summary>Cumulative tween position (loop count plus fractional progress) to wait past.</summary>
			private readonly float position;
	
			public override bool keepWaiting
			{
				get
				{
					Tween tween = t;
					if (!tween.active)
					{
						return false;
					}
					return position > (tween.CompletedLoops() + 1) * tween.position;
				}
			}
	
			public WaitForPosition(Tween tween, float position)
			{
				t = tween;
				this.position = position;
			}
		}
	
		/// <summary>Keeps waiting until the tween has started playing at least once.</summary>
		public class WaitForStart : CustomYieldInstruction
		{
			private readonly Tween t;
	
			public override bool keepWaiting
			{
				get
				{
					Tween tween = t;
					if (!tween.active)
					{
						return false;
					}
					return !tween.playedOnce;
				}
			}
	
			public WaitForStart(Tween tween)
			{
				t = tween;
			}
		}
	}
	
}