public interface IEffectContainer
{
    void AddEffect(IActionEffect actionEffect);
    bool HasEffect<T>() where T : IActionEffect;
}