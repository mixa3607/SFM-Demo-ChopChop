using DG.Tweening;
using UnityEngine;

/// <summary>Marks a pickable world object that carries an ItemSO, read by InteractionManager on pickup and spun in place by DropReward.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-09T23-54-34-164Z-fa590f7a", Notes = 0)]
public class CollectableItem : MonoBehaviour
{
	[SerializeField]
	private ItemSO _currentItem;

	/// <summary>Visual child transform rotated continuously so the dropped item is easy to spot.</summary>
	[SerializeField]
	private GameObject _itemGO;

	private void Start()
	{
		AnimateItem();
	}

	public ItemSO GetItem()
	{
		return _currentItem;
	}

	public void SetItem(ItemSO newItem)
	{
		_currentItem = newItem;
	}

	/// <summary>Starts an infinite incremental Y rotation of 180 degrees every 5 seconds; no-op when no visual is assigned.</summary>
	public void AnimateItem()
	{
		if (_itemGO == null)
		{
			return;
		}
		_itemGO.transform.DORotate(Vector3.one * 180f, 5f).SetLoops(-1, LoopType.Incremental);
	}
}
