using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Runs one assigned experimental condition, renders the dialogue, and logs anonymous interaction events.
/// Attach to GameManager. Assign expression sprites in the Inspector.
/// </summary>
public sealed class Member4InteractionController : MonoBehaviour
{
    [Header("Study condition")]
    [SerializeField] private bool startWithVersionB = true;
    [SerializeField] private bool allowConditionSwitching = false;

    [Header("Robot expressions")]
    [SerializeField] private Sprite neutralSprite;
    [SerializeField] private Sprite confusedSprite;
    [SerializeField] private Sprite supportiveSprite;

    private Button[] choiceButtons;
    private TMP_Text[] choiceLabels;
    private TMP_Text robotDialogue;
    private Button conditionButton;
    private TMP_Text conditionButtonLabel;
    private SpriteRenderer robotRenderer;
    private StudySessionLogger logger;
    private Dictionary<string, DialogueNode> currentNodes;
    private DialogueNode currentNode;
    private bool usingVersionB;

    private void Start()
    {
        choiceButtons = new[] { FindButton("ChoiceButton1"), FindButton("ChoiceButton2") };
        choiceLabels = new TMP_Text[choiceButtons.Length];
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            int index = i;
            if (choiceButtons[i] == null) { Debug.LogError("Missing ChoiceButton" + (i + 1), this); continue; }
            choiceLabels[i] = choiceButtons[i].GetComponentInChildren<TMP_Text>(true);
            choiceButtons[i].onClick.AddListener(delegate { SelectChoice(index); });
        }

        robotDialogue = FindText("RobotSpeechBubble");
        GameObject robot = GameObject.Find("Robot");
        robotRenderer = robot != null ? robot.GetComponent<SpriteRenderer>() : null;
        logger = GetComponent<StudySessionLogger>();
        if (logger == null) logger = gameObject.AddComponent<StudySessionLogger>();

        conditionButton = FindButton("NextButton");
        if (conditionButton != null)
        {
            conditionButtonLabel = conditionButton.GetComponentInChildren<TMP_Text>(true);
            conditionButton.onClick.AddListener(ToggleCondition);
        }

        Button restart = FindButton("RestartButton");
        if (restart != null) restart.onClick.AddListener(RestartConversation);

        usingVersionB = startWithVersionB;
        if (!allowConditionSwitching && conditionButton != null) conditionButton.gameObject.SetActive(false);
        RestartConversation();
    }

    private static Button FindButton(string objectName)
    {
        GameObject target = GameObject.Find(objectName);
        return target != null ? target.GetComponent<Button>() : null;
    }

    private static TMP_Text FindText(string objectName)
    {
        GameObject target = GameObject.Find(objectName);
        return target != null ? target.GetComponent<TMP_Text>() : null;
    }

    private void ToggleCondition()
    {
        if (!allowConditionSwitching) return;
        usingVersionB = !usingVersionB;
        RestartConversation();
    }

    public void RestartConversation()
    {
        if (logger != null) logger.EndSession("restart");
        currentNodes = usingVersionB ? VersionBScript.Build() : VersionAScript.Build();
        string startId = usingVersionB ? VersionBScript.StartNodeId : VersionAScript.StartNodeId;
        if (!currentNodes.TryGetValue(startId, out currentNode))
        {
            Debug.LogError("Missing start dialogue node: " + startId, this);
            return;
        }

        if (conditionButtonLabel != null)
            conditionButtonLabel.text = usingVersionB ? "Version B" : "Version A";

        logger.BeginSession(usingVersionB ? "B_improved" : "A_baseline");
        DisplayCurrentNode();
    }

    private void SelectChoice(int choiceIndex)
    {
        if (currentNode == null || currentNode.choices == null ||
            choiceIndex < 0 || choiceIndex >= currentNode.choices.Length) return;

        DialogueChoice selected = currentNode.choices[choiceIndex];
        string previousNodeId = currentNode.id;
        logger.LogEvent("choice_selected", previousNodeId, selected.text);

        DialogueNode next;
        if (!currentNodes.TryGetValue(selected.nextNodeId, out next))
        {
            Debug.LogError("Dialogue node not found: " + selected.nextNodeId, this);
            logger.LogEvent("invalid_transition", previousNodeId, selected.nextNodeId);
            return;
        }
        currentNode = next;
        logger.LogEvent("node_displayed", currentNode.id, "");
        if (currentNode.choices == null || currentNode.choices.Length == 0)
            logger.EndSession("completed");
        DisplayCurrentNode();
    }

    private void DisplayCurrentNode()
    {
        if (currentNode == null) return;
        if (robotDialogue != null) robotDialogue.text = currentNode.robotText;
        UpdateRobotExpression(currentNode.expression);
        DialogueChoice[] choices = currentNode.choices ?? new DialogueChoice[0];
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            bool visible = i < choices.Length && choices[i] != null;
            if (choiceButtons[i] == null) continue;
            choiceButtons[i].gameObject.SetActive(visible);
            if (visible && choiceLabels[i] != null) choiceLabels[i].text = choices[i].text;
        }
    }

    private void UpdateRobotExpression(RobotExpression expression)
    {
        if (robotRenderer == null) return;
        switch (expression)
        {
            case RobotExpression.Confused: robotRenderer.sprite = confusedSprite; break;
            case RobotExpression.Supportive: robotRenderer.sprite = supportiveSprite; break;
            default: robotRenderer.sprite = neutralSprite; break;
        }
    }
}
