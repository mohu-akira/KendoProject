using UnityEngine;
using UnityEngine.UI;

public class TitleUIManager : MonoBehaviour
{

	[SerializeField] private GameObject operationImage;
	[SerializeField] private GameObject ruleImage;
	[SerializeField] private GameObject ruleImage1;
	[SerializeField] private GameObject ruleImage2;
	[SerializeField] private GameObject FadeAnimationObject;

	private void Start()
	{
		Instantiate(FadeAnimationObject);
		operationImage.SetActive(false);
		ruleImage.SetActive(false);
		ruleImage1.SetActive(false);
		ruleImage2.SetActive(false);
	}

	public void OpenOperationImage()
	{
		operationImage.SetActive(true);
	}
	
	public void OpenRuleImage()
	{
		ruleImage.SetActive(true);
		ruleImage1.SetActive(true);
		ruleImage2.SetActive(false);
	}

	public void CloseOperationImage()
	{
		operationImage.SetActive(false);
	}

	public void CloseRuleImage()
	{
		ruleImage.SetActive(false);
		ruleImage1.SetActive(false);
		ruleImage2.SetActive(false);
	}

	public void RuleImage1Switch()
	{
		ruleImage1.SetActive(true);
		ruleImage2.SetActive(false);
	}

	public void RuleImage2Switch()
	{
		ruleImage2.SetActive(true);
		ruleImage1.SetActive(false);
	}

}
