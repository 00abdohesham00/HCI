using System.Collections.Generic;


public static class VersionAScript
{
    public const string StartNodeId = "A1";

    public static Dictionary<string, DialogueNode> Build()
    {
        var nodes = new Dictionary<string, DialogueNode>();

        
        Add(nodes, new DialogueNode("A1",
            "Hello. I am your lab assistant. What do you need?",
            RobotExpression.Neutral,
            new DialogueChoice("I don't get this analysis, I'm so stupid.", "A2")));

        
        Add(nodes, new DialogueNode("A2",
            "Anger detected. You are angry. Please calm down. " +
            "Anger will not help you finish your assignment.",
            RobotExpression.Neutral,
            new DialogueChoice("I'm not angry, I'm just stressed about the deadline.", "A3"),
            new DialogueChoice("Please just help me with the analysis.", "A3")));

        
        Add(nodes, new DialogueNode("A3",
            "I understand your anger. Here is everything: load the dataset, " +
            "clean missing values, calculate mean, median and standard deviation, " +
            "plot histograms, run a correlation test, then write your summary.",
            RobotExpression.Supportive,
            new DialogueChoice("That is too much at once. I don't know where to start.", "A4"),
            new DialogueChoice("Why do you keep saying I'm angry?", "A4")));

        
        Add(nodes, new DialogueNode("A4",
            "Your anger is affecting your progress. Please read the steps again.",
            RobotExpression.Neutral,
            new DialogueChoice("This isn't helping. I'm done.", "A5")));

        
        Add(nodes, new DialogueNode("A5",
            "Session ended. Emotion log saved: user anger.",
            RobotExpression.Neutral)); 

        return nodes;
    }

    private static void Add(Dictionary<string, DialogueNode> d, DialogueNode n)
    {
        d[n.id] = n;
    }
}