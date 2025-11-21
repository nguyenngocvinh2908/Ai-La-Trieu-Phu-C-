namespace AiLaTrieuPhu.BUS.Lifelines
{
    public abstract class LifelineBase
    {
        public bool IsUsed { get; private set; } = false;

        protected void MarkAsUsed()
        {
            IsUsed = true;
        }

        public void Reset()
        {
            IsUsed = false;
        }
    }
}