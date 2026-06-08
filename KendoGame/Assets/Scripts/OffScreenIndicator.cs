using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class OffScreenIndicator : MonoBehaviour
{
	private Transform target = default;
	[SerializeField] private Image arrow = default;
	private Camera mainCamera;
	private RectTransform rectTransform;

	private void Start()
	{
		mainCamera = Camera.main;
		rectTransform = GetComponent<RectTransform>();
	}

	private void LateUpdate()
	{
		if(target == null)
		{
			Destroy(gameObject);
			return;
		}


		float canvasScale = transform.root.localScale.z;
		//画面の大きさ×0.5で半分の画面の真ん中を計算
		var center = 0.5f * new Vector3(Screen.width, Screen.height - 100);
		//画面中心を原点としてターゲットのスクリーン座標を求める
		var pos = mainCamera.WorldToScreenPoint(target.position) - center;
		//pos.z（ターゲットまでの距離）がゼロより小さい場合（カメラの後ろの場合）
		if(pos.z < 0f)
		{
			//ｘとｙの符号を逆にして、計算の反転を防ぐ（ターゲットがカメラの後ろにいると計算が反転するから）
			pos.x = -pos.x;
			pos.y = -pos.y;
			if(Mathf.Approximately(pos.y, 0f))
			{
				pos.y = -center.y;
			}
		}
		//ＵＩの大きさの半分を取得
		var halfSize = 0.5f * canvasScale * rectTransform.sizeDelta;
		//画面の端に対して、ターゲットが何倍はみ出しているかを計算したものが変数d
		float d = Mathf.Max(
			Mathf.Abs(pos.x / (center.x - halfSize.x)),
			Mathf.Abs(pos.y / (center.y - halfSize.y))
			);
		//変数ｄが１以下だと画面内、2なら画面外（画面から二倍遠い）
		bool isOffscreen = (pos.z < 0f || d > 1f);
		if(isOffscreen)
		{
			pos.x /= d;
			pos.y /= d;
		}
		//矢印の位置
		rectTransform.anchoredPosition = pos / canvasScale;
		//画面外なら矢印を表示、画面内なら非表示
		arrow.enabled = isOffscreen;
		//Atan2でｘとｙの座標から角度を計算
		//Rad2Degでラジアン（角度）を度数（°）に変換
		if(isOffscreen)
		{
			arrow.rectTransform.eulerAngles = new Vector3(0f, 0f, Mathf.Atan2(pos.y, pos.x) * Mathf.Rad2Deg);
		}
	}

	public void SetTarget(Transform newTarget)
	{
		target = newTarget;
	}

}
