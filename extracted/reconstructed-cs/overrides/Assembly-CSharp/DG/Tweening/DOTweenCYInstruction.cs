using UnityEngine;

namespace DG.Tweening;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-10T00-12-33-796Z-d2e7afed", Notes = 1)]
public static class DOTweenCYInstruction
{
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

	public class WaitForElapsedLoops : CustomYieldInstruction
	{
		private readonly Tween t;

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

	public class WaitForPosition : CustomYieldInstruction
	{
		private readonly Tween t;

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
