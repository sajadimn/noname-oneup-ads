using System;

public class AdPaidImpressionGate
{
    private readonly Action onImpression;
    private bool impressionPending;
    private bool paid;
    private bool fired;

    public AdPaidImpressionGate(Action onImpression)
    {
        this.onImpression = onImpression;
    }

    public void Impression()
    {
        if (paid)
            Fire();
        else
            impressionPending = true;
    }

    public void Paid()
    {
        paid = true;
        if (impressionPending)
            Fire();
    }

    public void Closed()
    {
        if (impressionPending)
            Fire();
    }

    private void Fire()
    {
        if (fired)
            return;
        fired = true;
        impressionPending = false;
        onImpression?.Invoke();
    }
}
