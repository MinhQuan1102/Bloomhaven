public interface IBonusWithCondition
{
    bool CanApply(ActionContext context);
    void Apply(ActionContext context);
    string GetCardDesc();
    bool IsOptional();
}