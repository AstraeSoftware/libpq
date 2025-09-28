using MelonLoader;

namespace libpq;

public class Test : MelonMod
{
    public override void OnInitializeMelon()
    {
        LoggerInstance.Msg("oh hello");
    }
}
