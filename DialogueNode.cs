using System;

public enum RobotExpression { Neutral, Confused, Supportive }

[Serializable]
public class DialogueChoice
{
    public string text;        
    public string nextNodeId;  

    public DialogueChoice(string text, string nextNodeId)
    {
        this.text = text;
        this.nextNodeId = nextNodeId;
    }
}

[Serializable]
public class DialogueNode
{
    public string id;                 
    public string robotText;          
    public RobotExpression expression;
    public DialogueChoice[] choices;  

    public DialogueNode(string id, string robotText,
                        RobotExpression expression,
                        params DialogueChoice[] choices)
    {
        this.id = id;
        this.robotText = robotText;
        this.expression = expression;
        this.choices = choices;
    }
}