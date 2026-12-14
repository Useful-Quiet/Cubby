using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// ActiveForm can remain stale when focus moves to Explorer or another process.
// Check the actual foreground window, including the popup's own glass layer.
sealed class PopupDismissal : IDisposable
{
    readonly Form popup;
    readonly Func<Form> backdrop;
    readonly Func<bool> enabled;
    readonly Timer timer=new Timer { Interval=100 };
    public PopupDismissal(Form popup, Func<Form> backdrop, Func<bool> enabled)
    {
        this.popup=popup;this.backdrop=backdrop;this.enabled=enabled;
        popup.Shown+=(s,e)=>timer.Start();
        popup.Disposed+=(s,e)=>Dispose();
        timer.Tick+=(s,e)=>Check(GetForegroundWindow());
    }
    internal void Check(IntPtr foreground)
    {
        if(popup.IsDisposed||popup.Disposing||!popup.Visible||!enabled())return;
        if(ShouldDismiss(popup,backdrop(),foreground))popup.Close();
    }
    internal static bool ShouldDismiss(Form popup,Form backdrop,IntPtr foreground)
    {
        if(foreground==IntPtr.Zero)return false; // transient activation transition
        if(popup.IsHandleCreated&&popup.Handle==foreground)return false;
        if(backdrop!=null&&!backdrop.IsDisposed&&backdrop.IsHandleCreated&&backdrop.Handle==foreground)return false;
        return true;
    }
    public void Dispose(){timer.Stop();timer.Dispose();}
    [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
}
