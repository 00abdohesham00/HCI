using System.Collections.Generic;

/// <summary>
/// Improved dialogue flow for Version B. This is a simulated prototype only;
/// it does not connect to an AI or backend service.
/// </summary>
public static class VersionBScript
{
    public const string StartNodeId = "B1";

    public static Dictionary<string, DialogueNode> Build()
    {
        var nodes = new Dictionary<string, DialogueNode>();

        Add(nodes, new DialogueNode("B1",
            "Hi Lina. This sounds frustrating. Would you like help working through the analysis one step at a time?",
            RobotExpression.Supportive,
            new DialogueChoice("Yes, please help me.", "B2"),
            new DialogueChoice("Not right now.", "B3")));

        Add(nodes, new DialogueNode("B2",
            "I won't assume how you feel. Are you stressed about the deadline, or is something else making this difficult?",
            RobotExpression.Neutral,
            new DialogueChoice("I'm stressed about the deadline.", "B4"),
            new DialogueChoice("Something else is bothering me.", "B4")));

        Add(nodes, new DialogueNode("B3",
            "That's okay. You can choose when to get help. Would you like to try one small step on your own?",
            RobotExpression.Supportive,
            new DialogueChoice("Yes, show me one step.", "B4"),
            new DialogueChoice("No, I'll stop for now.", "B9")));

        Add(nodes, new DialogueNode("B4",
            "Let's begin with just one step: open the dataset for your analysis. Tell me when it is open.",
            RobotExpression.Neutral,
            new DialogueChoice("I've opened it.", "B5"),
            new DialogueChoice("I need a hint.", "B6")));

        Add(nodes, new DialogueNode("B5",
            "Good. Now look at the column headings and identify the column you need to analyze.",
            RobotExpression.Supportive,
            new DialogueChoice("I found the column.", "B7"),
            new DialogueChoice("I need a hint.", "B6")));

        Add(nodes, new DialogueNode("B6",
            "Start by opening the dataset file your instructor provided. Then read the column names across the top. We can take the next step after that.",
            RobotExpression.Confused,
            new DialogueChoice("I found the column.", "B7"),
            new DialogueChoice("Start over.", "B1")));

        Add(nodes, new DialogueNode("B7",
            "Nice work. Check that column for blank or missing values. We can continue one step at a time.",
            RobotExpression.Supportive,
            new DialogueChoice("Continue to the next step.", "B8"),
            new DialogueChoice("I want to stop here.", "B9")));

        Add(nodes, new DialogueNode("B8",
            "Step complete. Next, you can calculate a summary such as the mean for that column. Your progress is saved for this demo session.",
            RobotExpression.Supportive,
            new DialogueChoice("Restart the conversation.", "B1"),
            new DialogueChoice("Finish for now.", "B9")));

        Add(nodes, new DialogueNode("B9",
            "Session ended. You can restart whenever you are ready.",
            RobotExpression.Neutral));

        return nodes;
    }

    private static void Add(Dictionary<string, DialogueNode> nodes, DialogueNode node)
    {
        nodes[node.id] = node;
    }
}
