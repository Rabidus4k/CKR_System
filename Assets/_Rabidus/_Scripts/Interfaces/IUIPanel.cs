public interface IUIPanel
{
    UIPanelType Id { get; }
    bool IsShown { get; }
    void ShowPanel(object sender = null);
    void HidePanel(object sender = null);
}