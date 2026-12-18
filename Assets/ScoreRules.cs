public abstract class ScoreRule
{
    public abstract int GetPoints();
}

public class NormalScoreRule : ScoreRule
{
    public override int GetPoints()
    {
        return 10;
    }
}

public class BonusScoreRule : ScoreRule
{
    public override int GetPoints()
    {
        return 25;
    }
}

public abstract class ScoreRuleFactory
{
    public abstract ScoreRule CreateRule();
}

public class NormalScoreFactory : ScoreRuleFactory
{
    public override ScoreRule CreateRule()
    {
        return new NormalScoreRule();
    }
}

public class BonusScoreFactory : ScoreRuleFactory
{
    public override ScoreRule CreateRule()
    {
        return new BonusScoreRule();
    }
}