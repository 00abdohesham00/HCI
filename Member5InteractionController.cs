using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Connects the scene's dialogue buttons to Version A and Version B,
/// updates the robot expression, and provides restart/version switching.
/// </summary>
public sealed class Member5InteractionController : MonoBehaviour
{
    [SerializeField] private Sprite neutralSprite;
    [SerializeField] private Sprite confusedSprite;
    [SerializeField] private Sprite supportiveSprite;

    private Button[] choiceButtons;
    private TMP_Text[] choiceLabels;
    private TMP_Text robotDialogue;
    private TMP_Text switchLabel;
    private SpriteRenderer robotRenderer;
    private Dictionary<string, DialogueNode> currentNodes;
    private DialogueNode currentNode;
    private bool usingVersionB;

    private void Start()
    {
        choiceButtons = new[]
        {
            FindButton("ChoiceButton1"),
            FindButton("ChoiceButton2")
        };

        choiceLabels = new TMP_Text[choiceButtons.Length];
        for (var i = 0; i < choiceButtons.Length; i++)
        {
            var choiceIndex = i;
            if (choiceButtons[i] == null)
            {
                Debug.LogError("Member5InteractionController: ChoiceButton" + (i + 1) + " was not found.", this);
                continue;
            }

            choiceLabels[i] = choiceButtons[i].GetComponentInChildren<TMP_Text>(true);
            choiceButtons[i].onClick.AddListener(() => SelectChoice(choiceIndex));
        }

        robotDialogue = FindText("RobotSpeechBubble");
        robotRenderer = GameObject.Find("Robot")?.GetComponent<SpriteRenderer>();

        var switchButton = FindButton("NextButton");
        if (switchButton != null)
        {
            switchLabel = switchButton.GetComponentInChildren<TMP_Text>(true);
            switchButton.onClick.AddListener(ToggleVersion);
        }
        else
        {
            Debug.LogError("Member5InteractionController: NextButton was not found; version switching is unavailable.", this);
        }

        var restartButton = FindButton("RestartButton");
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartConversation);
        }
        else
        {
            Debug.LogError("Member5InteractionController: RestartButton was not found.", this);
        }

        if (robotDialogue == null)
        {
            Debug.LogError("Member5InteractionController: RobotSpeechBubble needs a TextMeshPro text component.", this);
        }

        if (robotRenderer == null)
        {
            Debug.LogError("Member5InteractionController: Robot needs a SpriteRenderer.", this);
        }

        usingVersionB = false;
        RestartConversation();
    }

    private static Button FindButton(string objectName)
    {
        var target = GameObject.Find(objectName);
        return target != null ? target.GetComponent<Button>() : null;
    }

    private static TMP_Text FindText(string objectName)
    {
        var target = GameObject.Find(objectName);
        return target != null ? target.GetComponent<TMP_Text>() : null;
    }

    private void ToggleVersion()
    {
        usingVersionB = !usingVersionB;
        RestartConversation();
    }

    private void RestartConversation()
    {
        currentNodes = usingVersionB ? VersionBScript.Build() : VersionAScript.Build();
        var startNodeId = usingVersionB ? VersionBScript.StartNodeId : VersionAScript.StartNodeId;
        if (!currentNodes.TryGetValue(startNodeId, out currentNode))
        {
            Debug.LogError("Member5InteractionController: Start node " + startNodeId + " was not found.", this);
            return;
        }

        if (switchLabel != null)
        {
            switchLabel.text = usingVersionB ? "Switch to Version A" : "Switch to Version B";
        }

        DisplayCurrentNode();
    }

    private void SelectChoice(int choiceIndex)
    {
        if (currentNode == null || currentNode.choices == null ||
            choiceIndex < 0 || choiceIndex >= currentNode.choices.Length)
        {
            return;
        }

        var nextNodeId = currentNode.choices[choiceIndex].nextNodeId;
        if (!currentNodes.TryGetValue(nextNodeId, out currentNode))
        {
            Debug.LogError("Member5InteractionController: Next node " + nextNodeId + " was not found.", this);
            return;
        }

        DisplayCurrentNode();
    }

    private void DisplayCurrentNode()
    {
        if (robotDialogue != null)
        {
            robotDialogue.text = currentNode.robotText;
        }

        UpdateRobotExpression(currentNode.expression);

        var choices = currentNode.choices ?? new DialogueChoice[0];
        for (var i = 0; i < choiceButtons.Length; i++)
        {
            var hasChoice = i < choices.Length && choices[i] != null;
            if (choiceButtons[i] == null)
            {
                continue;
            }

            choiceButtons[i].gameObject.SetActive(hasChoice);
            if (hasChoice && choiceLabels[i] != null)
            {
                choiceLabels[i].text = choices[i].text;
            }
        }
    }

    private void UpdateRobotExpression(RobotExpression expression)
    {
        if (robotRenderer == null)
        {
            return;
        }

        switch (expression)
        {
            case RobotExpression.Confused:
                robotRenderer.sprite = confusedSprite;
                break;
            case RobotExpression.Supportive:
                robotRenderer.sprite = supportiveSprite;
                break;
            default:
                robotRenderer.sprite = neutralSprite;
                break;
        }
    }
}
